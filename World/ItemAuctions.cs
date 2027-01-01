using System.Xml.Linq;
using HighFiveQuests;
using M=SystemMessageId;
namespace HighFiveWorld;

internal enum AuctionState {CREATED,STARTED,FINISHED}
internal sealed class ItemBid{public int Who {get;set;} public long Amount {get;set;} internal bool Cancelled=>Amount<=0;}
internal sealed class ItemAuctionRecord
{
    public int Id {get;set;}
    public int Broker {get;set;}
    public int Lot {get;set;}
    public long Start {get;set;}
    public long End {get;set;}
    public AuctionState State {get;set;}
    /// <summary>How often a late bid has moved the end: by five minutes, then by three.</summary>
    public int Extended {get;set;}
    public int LastBidder {get;set;}
    public List<ItemBid> Bids {get;set;}=[];
    /// <summary>The first of the highest bids: an equal one that comes later does not win.</summary>
    internal ItemBid? Best=>Bids.Where(b=>!b.Cancelled).MaxBy(b=>b.Amount);
    internal ItemBid? Of(int who)=>Bids.Find(b=>b.Who==who);
}
/// <summary>The item brokers sell rare goods to the highest bidder (ItemAuctionManager and its instances).</summary>
internal sealed class ItemAuctions
{
    const long MINUTE=60000,DAY=86400000,CEILING=100_000_000_000;
    static int KEPT_DAYS=>GeneralConfig.ALT_ITEM_AUCTION_EXPIRED_AFTER;
    internal sealed record Lot(int Id,int Item,long Count,long Floor,int Minutes,int Enchant);
    internal sealed class Broker(XElement e)
    {
        internal readonly int Id=(int)e.Attribute("id")!;
        // 1 is Monday and 7 Sunday, or else one auction every so many days.
        readonly int weekday=(int?)e.Attribute("day_of_week")??0,interval=(int?)e.Attribute("interval")??0,hour=(int)e.Attribute("hour_of_day")!,minute=(int?)e.Attribute("minute_of_hour")??0;
        internal readonly Lot[] Lots=e.Elements("item").Select(i=>new Lot((int)i.Attribute("auctionItemId")!,(int)i.Attribute("itemId")!,(long)i.Attribute("itemCount")!,(long)i.Attribute("auctionInitBid")!,
            (int)i.Attribute("auctionLength")!,(int?)i.Element("extra")?.Attribute("enchant_level") is >0 and int plus?plus:ItemData.getInstance().getTemplate((int)i.Attribute("itemId")!)?.StartEnchant??0)).Where(l=>l.Minutes>0&&ItemData.getInstance().getTemplate(l.Item)!=null).ToArray();
        internal ItemAuctionRecord? Current,Next;
        internal ScheduledFuture? Clock;
        internal long After(long millis)
        {
            var from=DateTimeOffset.FromUnixTimeMilliseconds(millis).LocalDateTime;var at=from.Date.AddHours(hour).AddMinutes(minute);
            if(weekday>0)while((int)at.DayOfWeek!=weekday%7||at<from)at=at.AddDays(1);
            else if(at<from)at=at.AddDays(Math.Max(1,interval));
            return new DateTimeOffset(at).ToUnixTimeMilliseconds();
        }
    }
    static readonly Lazy<XElement> source=new(()=>XElement.Load(DataFile.At("ItemAuctions.xml")));
    static long Now=>GameWorld.Millis;
    static List<ItemAuctionRecord> Book=>GameWorld.Current.Save.ItemAuctions;
    static void Changed()=>GameWorld.Current.SaveRequested=true;
    internal static ItemAuctions Own=>GameWorld.Current.Service<ItemAuctions>();
    readonly Dictionary<int,Broker> brokers=source.Value.Elements("instance").Select(e=>new Broker(e)).Where(b=>b.Lots.Length>0).ToDictionary(b=>b.Id);
    internal IEnumerable<int> Brokers=>brokers.Keys;
    public ItemAuctions()
    {
        Book.RemoveAll(a=>!brokers.TryGetValue(a.Broker,out var b)||!b.Lots.Any(l=>l.Id==a.Lot)||a.State==AuctionState.FINISHED&&a.Start<Now-KEPT_DAYS*DAY);
        foreach(var b in brokers.Values)Settle(b);
    }
    internal Broker? Of(int npc)=>brokers.GetValueOrDefault(npc);
    static Lot LotOf(Broker b,ItemAuctionRecord a)=>b.Lots.First(l=>l.Id==a.Lot);
    static ItemStack Make(Lot l)=>new(){Id=l.Item,Count=l.Count,Enchant=l.Enchant};
    static ItemAuctionRecord Create(Broker b,long after)
    {
        var lot=b.Lots[Rnd.get(b.Lots.Length)];long at=b.After(after);
        var made=new ItemAuctionRecord{Id=++GameWorld.Current.Save.LastItemAuction,Broker=b.Id,Lot=lot.Id,Start=at,End=at+lot.Minutes*MINUTE};
        Book.Add(made);Changed();return made;
    }
    /// <summary>Works out which auction is on and which comes next, and waits for whatever happens first.</summary>
    void Settle(Broker b)
    {
        var all=Book.Where(a=>a.Broker==b.Id).OrderByDescending(a=>a.Start).ToArray();ItemAuctionRecord? current=null,next=null;
        switch(all)
        {
            case []:next=Create(b,Now+MINUTE);break;
            case [{State:AuctionState.CREATED} one] when one.Start>=Now+MINUTE:next=one;break;
            case [{State:AuctionState.STARTED} one]:current=one;next=Create(b,Math.Max(one.End+10*MINUTE,Now+MINUTE));break;
            case [var one]:current=one;next=Create(b,Now+MINUTE);break;
            default:
                current=all.FirstOrDefault(a=>a.State==AuctionState.STARTED||a.Start<=Now);
                next=all.FirstOrDefault(a=>a.Start>Now&&a!=current)??Create(b,Now+MINUTE);break;
        }
        b.Current=current;b.Next=next;
        var due=current is {State:not AuctionState.FINISHED}?current:next;
        b.Clock?.cancel(false);b.Clock=ThreadPool.schedule(()=>Turn(b,due),Math.Max(0,(due.State==AuctionState.STARTED?due.End:due.Start)-Now));
    }
    void Turn(Broker b,ItemAuctionRecord a)
    {
        if(a.State==AuctionState.CREATED)a.State=AuctionState.STARTED;
        else if(a.End>Now){b.Clock=ThreadPool.schedule(()=>Turn(b,a),a.End-Now);return;}
        else{a.State=AuctionState.FINISHED;Close(b,a);}
        Changed();Settle(b);
    }
    static void Tell(ItemAuctionRecord a,SystemMessage text){foreach(var bid in a.Bids)World.getPlayer(bid.Who)?.sendPacket(text);}
    static void Close(Broker b,ItemAuctionRecord a)
    {
        Tell(a,new SystemMessage(M.S1_S_AUCTION_HAS_ENDED).addInt(a.Id));
        if(a.Best is {} best)
        {
            var won=LotOf(b,a);
            if(People.ProgressOf(best.Who) is {} winner){var made=winner.Warehouse.Add(won.Item,won.Count);if(won.Enchant>0)made.Enchant=won.Enchant;if(People.Playing(best.Who)==null)GameWorld.Current.Realm?.Keep();}
            World.getPlayer(best.Who)?.sendPacket(M.YOU_HAVE_BID_THE_HIGHEST_PRICE_AND_HAVE_WON_THE_ITEM_THE_ITEM_CAN_BE_FOUND_IN_YOUR_PERSONAL_WAREHOUSE);
        }
        a.Bids.RemoveAll(x=>x.Cancelled);
    }
    internal bool Bid(Player p,int broker,long amount)
    {
        bool No(M why){p.sendPacket(why);return false;}
        if(amount<0||amount>Inventory.MAX_ADENA||Of(broker) is not {Current:{} a} b)return false;
        if(amount<LotOf(b,a).Floor)return No(M.YOUR_BID_PRICE_MUST_BE_HIGHER_THAN_THE_MINIMUM_PRICE_CURRENTLY_BEING_BID);
        if(amount>CEILING)return No(M.BIDDING_IS_NOT_ALLOWED_BECAUSE_THE_MAXIMUM_BIDDING_PRICE_EXCEEDS_100_BILLION);
        if(a.State!=AuctionState.STARTED)return false;
        var best=a.Best;var own=a.Of(p.ObjectId);
        if(best!=null&&amount<best.Amount)return No(M.YOUR_BID_MUST_BE_HIGHER_THAN_THE_CURRENT_HIGHEST_BID);
        // Who bids again pays only the difference.
        long price=own is {Cancelled:false}?amount-own.Amount:amount;
        if(price<0||!p.reduceAdena(ItemProcessType.FEE,price,p,false))return No(M.YOU_DO_NOT_HAVE_ENOUGH_ADENA_FOR_THIS_BID);
        if(own==null)a.Bids.Add(own=new(){Who=p.ObjectId});
        own.Amount=amount;
        if(best!=null&&best!=own&&amount>best.Amount)World.getPlayer(best.Who)?.sendPacket(M.YOU_HAVE_BEEN_OUTBID);
        if(a.End-Now<=10*MINUTE)
        {
            if(a.Extended==0){a.Extended=1;a.End+=5*MINUTE;Tell(a,new SystemMessage(M.BIDDER_EXISTS_THE_AUCTION_TIME_HAS_BEEN_EXTENDED_BY_5_MINUTES));}
            else if(a.Extended==1)
            {
                if(a.LastBidder!=p.ObjectId){a.Extended=2;a.End+=3*MINUTE;Tell(a,new SystemMessage(M.BIDDER_EXISTS_AUCTION_TIME_HAS_BEEN_EXTENDED_BY_3_MINUTES));}
                a.LastBidder=p.ObjectId;
            }
            // Should the settings say so, every new bidder moves the end further.
            else if(GeneralConfig.ALT_ITEM_AUCTION_TIME_EXTENDS_ON_BID>0&&a.LastBidder!=p.ObjectId){a.LastBidder=p.ObjectId;a.End+=GeneralConfig.ALT_ITEM_AUCTION_TIME_EXTENDS_ON_BID;}
        }
        p.sendPacket(new SystemMessage(M.YOU_HAVE_SUBMITTED_A_BID_FOR_THE_AUCTION_OF_S1).addLong(amount));Changed();return true;
    }
    /// <summary>Gives back the money of a bid that has been topped.</summary>
    bool Cancel(Player p,ItemAuctionRecord a)
    {
        if(a.State==AuctionState.CREATED||a.State==AuctionState.FINISHED&&a.Start<Now-KEPT_DAYS*DAY)return false;
        if(a.Of(p.ObjectId) is not {Cancelled:false} own)return false;
        if(own==a.Best)
        {
            if(a.State==AuctionState.FINISHED)return false;
            p.sendPacket(M.YOU_CURRENTLY_HAVE_THE_HIGHEST_BID_BUT_THE_RESERVE_HAS_NOT_BEEN_MET);return true;
        }
        p.addAdena(ItemProcessType.REFUND,own.Amount,p,true);own.Amount=-1;if(a.State==AuctionState.FINISHED)a.Bids.Remove(own);
        p.sendPacket(M.YOU_HAVE_CANCELED_YOUR_BID);Changed();return true;
    }
    internal bool Link(Player p,Npc npc,string order)
    {
        if(Of(npc.getId()) is not {} b)return false;
        if(!GeneralConfig.ALT_ITEM_AUCTION_ENABLED){p.sendPacket(M.IT_IS_NOT_AN_AUCTION_PERIOD);return true;}
        switch(order.ToLowerInvariant())
        {
            case "show":
                if(b.Current==null)
                {
                    p.sendPacket(M.IT_IS_NOT_AN_AUCTION_PERIOD);
                    if(b.Next!=null)p.sendMessage($"The next auction will begin on the {DateTimeOffset.FromUnixTimeMilliseconds(b.Next.Start).LocalDateTime.ToString("HH:mm:ss dd.MM.yyyy",System.Globalization.CultureInfo.InvariantCulture)}.");
                    return true;
                }
                return Show(p,b.Id,false);
            case "cancel":
                bool any=false;foreach(var a in Book.Where(a=>a.Broker==b.Id&&a.State!=AuctionState.CREATED).ToArray())any|=Cancel(p,a);
                if(!any)p.sendPacket(M.THERE_ARE_NO_OFFERINGS_I_OWN_OR_I_MADE_A_BID_FOR);
                return true;
        }
        return false;
    }
    internal bool Show(Player p,int broker,bool again)
    {
        if(Of(broker) is not {Current:{} a} b)return false;
        var lot=LotOf(b,a);
        List<object> f=[(byte)(again?0:1),b.Id,a.Best?.Amount??lot.Floor,a.State==AuctionState.STARTED?(int)(Math.Max(0,a.End-Now)/1000):0,..WorldPackets.Entry(Make(lot))];
        if(b.Next is {} next){var then=LotOf(b,next);f.AddRange([then.Floor,(int)(next.Start/1000),..WorldPackets.Entry(Make(then))]);}
        p.Post(WorldPackets.Extended(ServerPackets.EX_ITEM_AUCTION_INFO,[..f]));return true;
    }
}
