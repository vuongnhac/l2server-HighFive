using System.Text.Json.Serialization;
using HighFiveQuests;
using static Wire;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>One letter, kept in the world save together with what is attached to it.</summary>
internal sealed class Letter
{
    public int Id {get;set;}
    public int From {get;set;}
    public int To {get;set;}
    public string Subject {get;set;}="";
    public string Text {get;set;}="";
    /// <summary>Unix milliseconds.</summary>
    public long Expires {get;set;}
    /// <summary>Adena the receiver pays for the attachments.</summary>
    public long Price {get;set;}
    public Bag Goods {get;set;}=new();
    public bool Unread {get;set;}=true;
    public bool Returned {get;set;}
    /// <summary>1 news, 2 the server, 3 Alegria (MessageSenderType). 0 for a player.</summary>
    public int Kind {get;set;}
    public bool GoneForSender {get;set;}
    public bool GoneForReceiver {get;set;}
    [JsonIgnore] internal bool Loaded=>Goods.Items.Count>0;
}
/// <summary>Letters and parcels between characters.</summary>
internal static class Mail
{
    const int BOX=240,FEE=100,FEE_PER_ITEM=1000,MOST=8,NAME=16,SUBJECT=50,TEXT=1000,DELETED=0,READ=1,REJECTED=2;
    const long LIFE=360*3600000L,LIFE_PAID=12*3600000L,PAUSE=10000;
    static List<Letter> All=>GameWorld.Current.Save.Mail;
    static Letter? Find(int id)=>All.Find(l=>l.Id==id);
    static Letter[] Inbox(int id)=>All.Where(l=>l.To==id&&!l.GoneForReceiver).ToArray();
    static Letter[] Outbox(int id)=>All.Where(l=>l.From==id&&!l.GoneForSender).ToArray();
    static string Sender(Letter l)=>l.Kind!=0?"****":Name(l.From);
    static string Name(int id)=>People.NameOf(id)??"";
    static bool Say(Player p,M id){p.sendPacket(id);return true;}
    static bool Safe(Player p)=>p.isInsideZone(ZoneId.PEACE);
    static void State(Player p,bool received,int how,params int[] ids)=>p.Post(WorldPackets.Extended(ServerPackets.EX_CHANGE_POST_STATE,[received?1:0,ids.Length,..ids.SelectMany(i=>new object[]{i,how})]));
    static void Notice(Player p,bool fresh)=>p.Post(WorldPackets.Extended(ServerPackets.EX_NOTICE_POST_ARRIVED,fresh?1:0));
    internal static void Entered(Player p){if(All.Exists(l=>l.To==p.ObjectId&&l.Unread&&!l.GoneForReceiver))Notice(p,false);}

    // Windows
    internal static bool Received(Player p)
    {
        var box=Inbox(p.ObjectId);
        p.Post(WorldPackets.Extended(ServerPackets.EX_SHOW_RECEIVED_POST_LIST,[(int)(GameWorld.Millis/1000),box.Length,..box.SelectMany(l=>new object[]{l.Id,l.Subject,Sender(l),Flag(l.Price>0),(int)(l.Expires/1000),
            Flag(l.Unread),1,Flag(l.Loaded),Flag(l.Returned),l.Kind,0})]));return true;
    }
    internal static bool Sent(Player p)
    {
        var box=Outbox(p.ObjectId);
        p.Post(WorldPackets.Extended(ServerPackets.EX_SHOW_SENT_POST_LIST,[(int)(GameWorld.Millis/1000),box.Length,..box.SelectMany(l=>new object[]{l.Id,l.Subject,Name(l.To),Flag(l.Price>0),(int)(l.Expires/1000),
            Flag(l.Unread),1,Flag(l.Loaded)})]));return true;
    }
    static int Flag(bool v)=>v?1:0;
    static object[] Attached(Letter l)=>[l.Goods.Items.Count,..l.Goods.Items.SelectMany(i=>(object[])[..WorldPackets.Entry(i),i.Oid])];
    static bool Far(Player p,Letter l)
    {
        if(Safe(p)||!l.Loaded)return false;
        return Say(p,M.YOU_CANNOT_RECEIVE_OR_SEND_MAIL_WITH_ATTACHED_ITEMS_IN_NON_PEACE_ZONE_REGIONS);
    }
    internal static bool Open(Player p,int id)
    {
        if(Find(id) is not {} l||l.To!=p.ObjectId||l.GoneForReceiver)return false;
        if(Far(p,l))return true;
        p.Post(WorldPackets.Extended(ServerPackets.EX_REPLY_RECEIVED_POST,[l.Id,Flag(l.Price>0),0,Sender(l),l.Subject,l.Text,..Attached(l),l.Price,Flag(l.Loaded),l.Kind]));
        State(p,true,READ,id);l.Unread=false;return true;
    }
    internal static bool OpenSent(Player p,int id)
    {
        if(Find(id) is not {} l||l.From!=p.ObjectId||l.GoneForSender)return false;
        if(Far(p,l))return true;
        object[] head=[l.Id,Flag(l.Price>0),Name(l.To),l.Subject,l.Text,..Attached(l),l.Price];
        p.Post(WorldPackets.Extended(ServerPackets.EX_REPLY_SENT_POST,l.Loaded?[..head,0]:head));return true;
    }
    internal static bool Choices(Player p)
    {
        if(!Safe(p))return Say(p,M.YOU_CANNOT_RECEIVE_OR_SEND_MAIL_WITH_ATTACHED_ITEMS_IN_NON_PEACE_ZONE_REGIONS);
        var goods=ItemDesk.Available(p,true,false).ToArray();
        p.Post(WorldPackets.Extended(ServerPackets.EX_REPLY_POST_ITEM_LIST,[goods.Length,..goods.SelectMany(i=>WorldPackets.Entry(i))]));return true;
    }
    internal static bool Delete(Player p,int[] ids,bool received)
    {
        if(ids.Length==0)return false;
        if(!Safe(p))return Say(p,M.YOU_CANNOT_RECEIVE_OR_SEND_MAIL_WITH_ATTACHED_ITEMS_IN_NON_PEACE_ZONE_REGIONS);
        var gone=new List<int>();
        foreach(int id in ids.Distinct())
        {
            if(Find(id) is {} l)
            {
                if((received?l.To:l.From)!=p.ObjectId)return false;
                if(l.Loaded)continue;
                if(received)l.GoneForReceiver=true;else l.GoneForSender=true;
                if(l.GoneForReceiver&&l.GoneForSender)All.Remove(l);
            }
            gone.Add(id);
        }
        if(gone.Count>0){State(p,received,DELETED,[..gone]);p.store();}
        return true;
    }

    // Sending
    /// <summary>A letter from the server, with something in it.</summary>
    internal static void Gift(int kind,int to,string subject,string text,int item,long count){var l=Post(-1,to,subject,text,LIFE);l.Kind=kind;l.GoneForSender=true;l.Goods.Add(item,count);}
    static Letter Post(int from,int to,string subject,string text,long life)
    {
        var save=GameWorld.Current.Save;
        var l=new Letter{Id=++save.LastMail,From=from,To=to,Subject=subject,Text=text,Expires=GameWorld.Millis+life};
        All.Add(l);if(People.Playing(to) is {} p)Notice(p,true);
        return l;
    }
    internal static bool Send(Player p,string to,bool paid,string subject,string text,(int Oid,long Count)[] rows,long price)
    {
        if(rows.Any(r=>r.Oid<1||r.Count<1)||price<0||price>Inventory.MAX_ADENA)return false;
        if(!GeneralConfig.ALLOW_ATTACHMENTS){rows=[];paid=false;price=0;}
        if(Penalties.Jailed(p)&&(GeneralConfig.JAIL_DISABLE_CHAT||GeneralConfig.JAIL_DISABLE_TRANSACTION&&rows.Length>0))return Say(p,M.YOU_CANNOT_FORWARD_IN_A_NON_PEACE_ZONE_LOCATION);
        if(rows.Length>0&&!Safe(p))return Say(p,M.YOU_CANNOT_FORWARD_IN_A_NON_PEACE_ZONE_LOCATION);
        if(Barter.Of(p)!=null)return Say(p,M.YOU_CANNOT_FORWARD_DURING_AN_EXCHANGE);
        if(p.Desk.Enchanting)return Say(p,M.YOU_CANNOT_FORWARD_DURING_AN_ITEM_ENHANCEMENT_OR_ATTRIBUTE_ENHANCEMENT);
        if(p.Stall!=null)return Say(p,M.YOU_CANNOT_FORWARD_BECAUSE_THE_PRIVATE_SHOP_OR_WORKSHOP_IS_IN_PROGRESS);
        if(to.Length>NAME)return Say(p,M.THE_ALLOWED_LENGTH_FOR_RECIPIENT_EXCEEDED);
        if(subject.Length>SUBJECT)return Say(p,M.THE_ALLOWED_LENGTH_FOR_A_TITLE_EXCEEDED);
        if(text.Length>TEXT)return Say(p,M.THE_ALLOWED_LENGTH_FOR_A_TITLE_EXCEEDED_2);
        if(rows.Length>MOST)return Say(p,M.ITEM_SELECTION_IS_POSSIBLE_UP_TO_8);
        if(paid&&price==0)return Say(p,M.WHEN_NOT_ENTERING_THE_AMOUNT_FOR_THE_PAYMENT_REQUEST_YOU_CANNOT_SEND_ANY_MAIL);
        if(paid&&rows.Length==0)return Say(p,M.IT_S_A_PAYMENT_REQUEST_TRANSACTION_PLEASE_ATTACH_THE_ITEM);
        if(People.Find(to) is not {} who)return Say(p,M.WHEN_THE_RECIPIENT_DOESN_T_EXIST_OR_THE_CHARACTER_HAS_BEEN_DELETED_SENDING_MAIL_IS_NOT_POSSIBLE);
        if(who.Id==p.ObjectId)return Say(p,M.YOU_CANNOT_SEND_A_MAIL_TO_YOURSELF);
        if(People.ProgressOf(who.Id)?.Blocked.Contains(p.ObjectId)==true){p.sendPacket(new SystemMessage(M.C1_HAS_BLOCKED_YOU_YOU_CANNOT_SEND_MAIL_TO_C1).addString(who.Name));return true;}
        if(Outbox(p.ObjectId).Length>=BOX||Inbox(who.Id).Length>=BOX)return Say(p,M.THE_MAIL_LIMIT_240_HAS_BEEN_EXCEEDED_AND_THIS_CANNOT_BE_FORWARDED);
        if(GameWorld.Now<p.Desk.NextLetter)return Say(p,M.THE_PREVIOUS_MAIL_WAS_FORWARDED_LESS_THAN_1_MINUTE_AGO_AND_THIS_CANNOT_BE_FORWARDED);
        long fee=FEE+(long)rows.Length*FEE_PER_ITEM,adena=p.getAdena();var goods=new List<(ItemStack Item,long Count)>();
        foreach(var (oid,count) in rows)
        {
            if(ItemDesk.Pick(p,oid,count) is not {} i||!ItemDesk.Tradeable(i)||i.Worn||i.T!.IsQuestItem||goods.Any(g=>g.Item==i))
                return Say(p,M.THE_ITEM_THAT_YOU_RE_TRYING_TO_SEND_CANNOT_BE_FORWARDED_BECAUSE_IT_ISN_T_PROPER);
            if(i.Id==57)adena-=count;
            goods.Add((i,count));
        }
        if(adena<fee||!p.reduceAdena(ItemProcessType.FEE,fee,null,false))return Say(p,M.YOU_CANNOT_FORWARD_BECAUSE_YOU_DON_T_HAVE_ENOUGH_ADENA);
        p.Desk.NextLetter=GameWorld.Now+PAUSE;
        var letter=Post(p.ObjectId,who.Id,subject,text,paid?LIFE_PAID:LIFE);letter.Price=price;
        foreach(var (i,count) in goods)p.P.Bag.Move(i.Oid,count,letter.Goods);
        p.Changed();p.store();
        p.Post(WorldPackets.Extended(ServerPackets.EX_NOTICE_POST_SENT,1));return Say(p,M.MAIL_SUCCESSFULLY_SENT);
    }

    // Attachments
    /// <summary>Empties the parcel into the bag of whoever opens it.</summary>
    static void Unpack(Player p,Letter l)
    {
        foreach(var i in l.Goods.Items.ToArray())
        {
            long count=i.Count;l.Goods.Move(i.Oid,count,p.P.Bag);
            p.sendPacket(new SystemMessage(M.YOU_HAVE_ACQUIRED_S2_S1).addItemName(i.Id).addLong(count));
        }
        p.Changed();p.store();
    }
    static bool Room(Player p,Letter l)
    {
        var goods=l.Goods.Items.Select(i=>(i,i.Count)).ToArray();
        return p.getInventory().validateCapacity(ItemDesk.Places(p.P.Bag,goods))&&p.getInventory().validateWeight(l.Goods.Weight);
    }
    internal static bool Take(Player p,int id)
    {
        if(!Safe(p))return Say(p,M.YOU_CANNOT_RECEIVE_IN_A_NON_PEACE_ZONE_LOCATION);
        if(Barter.Of(p)!=null)return Say(p,M.YOU_CANNOT_RECEIVE_DURING_AN_EXCHANGE);
        if(p.Desk.Enchanting)return Say(p,M.YOU_CANNOT_RECEIVE_DURING_AN_ITEM_ENHANCEMENT_OR_ATTRIBUTE_ENHANCEMENT);
        if(p.Stall!=null)return Say(p,M.YOU_CANNOT_RECEIVE_BECAUSE_THE_PRIVATE_SHOP_OR_WORKSHOP_IS_IN_PROGRESS);
        if(Find(id) is not {Loaded:true} l||l.To!=p.ObjectId||l.GoneForReceiver)return false;
        if(!Room(p,l))return Say(p,M.YOU_COULD_NOT_RECEIVE_BECAUSE_YOUR_INVENTORY_IS_FULL);
        long price=l.Price;
        if(price>0&&!p.reduceAdena(ItemProcessType.FEE,price,null,true))return Say(p,M.YOU_CANNOT_RECEIVE_BECAUSE_YOU_DON_T_HAVE_ENOUGH_ADENA);
        var sender=People.Playing(l.From);
        if(price>0)
        {
            People.ProgressOf(l.From)?.Grant(57,price);
            if(sender!=null){sender.Changed();sender.sendPacket(new SystemMessage(M.S2_HAS_MADE_A_PAYMENT_OF_S1_ADENA_PER_YOUR_PAYMENT_REQUEST_MAIL).addLong(price).addString(p.getName()));}
        }
        else sender?.sendPacket(new SystemMessage(M.S1_ACQUIRED_THE_ATTACHED_ITEM_TO_YOUR_MAIL).addString(p.getName()));
        Unpack(p,l);State(p,true,READ,id);p.sendPacket(M.MAIL_SUCCESSFULLY_RECEIVED);return Received(p);
    }
    internal static bool Reject(Player p,int id)
    {
        if(!Safe(p))return Say(p,M.YOU_CANNOT_RECEIVE_OR_SEND_MAIL_WITH_ATTACHED_ITEMS_IN_NON_PEACE_ZONE_REGIONS);
        if(Find(id) is not {Loaded:true} l||l.To!=p.ObjectId||l.GoneForReceiver)return false;
        var back=Post(l.From,l.From,"","",LIFE);back.Returned=back.GoneForSender=true;
        (back.Goods,l.Goods)=(l.Goods,back.Goods);p.store();
        p.sendPacket(M.MAIL_SUCCESSFULLY_RETURNED);State(p,true,REJECTED,id);
        People.Playing(l.From)?.sendPacket(new SystemMessage(M.S1_RETURNED_THE_MAIL).addString(p.getName()));return true;
    }
    internal static bool Cancel(Player p,int id)
    {
        if(Find(id) is not {} l||l.From!=p.ObjectId||l.GoneForSender)return false;
        if(!Safe(p))return Say(p,M.YOU_CANNOT_CANCEL_IN_A_NON_PEACE_ZONE_LOCATION);
        if(Barter.Of(p)!=null)return Say(p,M.YOU_CANNOT_CANCEL_DURING_AN_EXCHANGE);
        if(p.Desk.Enchanting)return Say(p,M.YOU_CANNOT_CANCEL_DURING_AN_ITEM_ENHANCEMENT_OR_ATTRIBUTE_ENHANCEMENT);
        if(p.Stall!=null)return Say(p,M.YOU_CANNOT_CANCEL_BECAUSE_THE_PRIVATE_SHOP_OR_WORKSHOP_IS_IN_PROGRESS);
        if(!l.Loaded)return Say(p,M.YOU_CANNOT_CANCEL_SENT_MAIL_SINCE_THE_RECIPIENT_RECEIVED_IT);
        if(!Room(p,l))return Say(p,M.YOU_COULD_NOT_CANCEL_RECEIPT_BECAUSE_YOUR_INVENTORY_IS_FULL);
        All.Remove(l);Unpack(p,l);
        if(People.Playing(l.To) is {} other){other.sendPacket(new SystemMessage(M.S1_CANCELED_THE_SENT_MAIL).addString(p.getName()));State(other,true,DELETED,id);}
        State(p,false,DELETED,id);return Say(p,M.MAIL_SUCCESSFULLY_CANCELLED);
    }
    /// <summary>Letters past their date disappear; what nobody fetched goes to the sender's warehouse.</summary>
    internal static void Sweep()
    {
        long now=GameWorld.Millis;
        foreach(var l in All.Where(l=>now>l.Expires).ToArray())
        {
            All.Remove(l);
            if(!l.Loaded)continue;
            if(People.ProgressOf(l.From) is {} home)foreach(var i in l.Goods.Items.ToArray())l.Goods.Move(i.Oid,i.Count,home.Warehouse);
            foreach(int id in new[]{l.From,l.To}.Distinct())People.Playing(id)?.sendPacket(M.THE_MAIL_WAS_RETURNED_DUE_TO_THE_EXCEEDED_WAITING_TIME);
            GameWorld.Current.SaveRequested=true;
        }
    }

    // Address book
    const int CONTACTS=100;
    internal static bool AddContact(Player p,string name)
    {
        var list=p.P.Contacts;M? why=null;
        if(list.Contains(name,StringComparer.OrdinalIgnoreCase))why=M.THE_NAME_ALREADY_EXISTS_ON_THE_ADDED_LIST;
        else if(name.Equals(p.getName(),StringComparison.OrdinalIgnoreCase))why=M.YOU_CANNOT_ADD_YOUR_OWN_NAME;
        else if(list.Count>=CONTACTS)why=M.THE_MAXIMUM_NUMBER_OF_NAMES_100_HAS_BEEN_REACHED_YOU_CANNOT_REGISTER_ANY_MORE;
        var found=People.Find(name);
        if(why is {} id)p.sendPacket(id);
        else if(found==null)p.sendPacket(new SystemMessage(M.THE_NAME_S1_DOESN_T_EXIST_PLEASE_TRY_ANOTHER_NAME).addString(name));
        else{list.Add(found.Value.Name);p.sendPacket(new SystemMessage(M.S1_WAS_SUCCESSFULLY_ADDED_TO_YOUR_CONTACT_LIST).addString(name));p.Changed();}
        p.Post(WorldPackets.Extended(ServerPackets.EX_CONFIRM_ADDING_POST_FRIEND,name,Flag(why==null&&found!=null)));return true;
    }
    internal static bool RemoveContact(Player p,string name)
    {
        if(p.P.Contacts.RemoveAll(n=>n.Equals(name,StringComparison.OrdinalIgnoreCase))==0){p.sendPacket(M.THE_NAME_IS_NOT_CURRENTLY_REGISTERED);return true;}
        p.sendPacket(new SystemMessage(M.S1_WAS_SUCCESSFULLY_DELETED_FROM_YOUR_CONTACT_LIST).addString(name));p.Changed();return true;
    }
    internal static bool Contacts(Player p){p.Post(WorldPackets.Extended(ServerPackets.EX_RECEIVE_SHOW_POST_FRIEND,[p.P.Contacts.Count,..p.P.Contacts]));return true;}
}
