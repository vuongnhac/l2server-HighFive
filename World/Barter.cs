using HighFiveQuests;
using static Wire;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>A question one player put to another that is still open.</summary>
internal sealed record Ask(Player From,string About,long Until);
/// <summary>Two characters trading face to face. Nothing changes hands before both have confirmed the same offer.</summary>
internal sealed class Barter
{
    const int REACH=150,PATIENCE=15000;
    sealed class Side(Player who)
    {
        internal readonly Player Who=who;
        internal readonly List<(ItemStack Item,long Count)> Goods=[];
        internal bool Agreed;
    }
    readonly Side one,two;
    bool over;
    Barter(Player a,Player b){one=new(a);two=new(b);}
    static Barter? Current(Player p)=>p.getScript<Barter>();
    internal static Player? Of(Player p)=>Current(p) is {} b?b.Other(p).Who:null;
    Side Mine(Player p)=>one.Who==p?one:two;
    Side Other(Player p)=>one.Who==p?two:one;

    // Asking
    internal static bool Asked(Player p)=>p.getScript<Ask>() is {} a&&a.Until>GameWorld.Now;
    static bool Waiting(Player p)=>GameWorld.Current.Everyone.Any(o=>o.getScript<Ask>() is {} a&&a.From==p&&a.Until>GameWorld.Now);
    internal static bool Busy(Player p)=>Current(p)!=null||Asked(p)||Waiting(p);
    internal static void Put(Player from,Player to,string about)=>to.addScript(new Ask(from,about,GameWorld.Now+PATIENCE));
    /// <summary>Takes the open question about something, if its author is still there and it is not too late.</summary>
    internal static Player? Take(Player p,string about,out bool late)
    {
        late=false;
        if(p.getScript<Ask>() is not {} ask||ask.About!=about)return null;
        p.removeRequest<Ask>();late=ask.Until<=GameWorld.Now;
        return ask.From.Present?ask.From:null;
    }
    internal static bool Request(Player p,int id)
    {
        if(GameWorld.Current.Objects.GetValueOrDefault(id) is not {} thing||thing.InstanceId!=p.InstanceId)return false;
        if(thing==p){p.sendPacket(M.THAT_IS_AN_INCORRECT_TARGET);return false;}
        if(thing is not Player to){p.sendPacket(M.INVALID_TARGET);return false;}
        if(GeneralConfig.JAIL_DISABLE_TRANSACTION&&(Penalties.Jailed(p)||Penalties.Jailed(to))){p.sendMessage("You cannot trade while you are in Jail.");return false;}
        if(!PlayerConfig.ALT_GAME_KARMA_PLAYER_CAN_TRADE&&(p.getKarma()>0||to.getKarma()>0)){p.sendMessage(p.getKarma()>0?"You cannot trade while you are in a chaotic state.":"You cannot request a trade while your target is in a chaotic state.");return false;}
        if(to.NoTrade){p.sendMessage("That person is in trade refusal mode.");return false;}
        if(p.InOlympiad||to.InOlympiad){p.sendMessage("A user currently participating in the Olympiad cannot accept or request a trade.");return false;}
        if(p.Stall!=null||to.Stall!=null){p.sendPacket(M.WHILE_OPERATING_A_PRIVATE_STORE_OR_WORKSHOP_YOU_CANNOT_DISCARD_DESTROY_OR_TRADE_AN_ITEM);return false;}
        if(Busy(p)){p.sendPacket(M.YOU_ARE_ALREADY_TRADING_WITH_SOMEONE);return false;}
        if(Busy(to)){p.sendPacket(new SystemMessage(M.C1_IS_ALREADY_TRADING_WITH_ANOTHER_PERSON_PLEASE_TRY_AGAIN_LATER).addString(to.getName()));return false;}
        // Differs from Java: hiding, which the staff does on arrival, blocks everything; that alone keeps nobody of the staff from trading.
        if(p.P.BlockAll&&!p.isGM()){p.sendPacket(M.YOU_CANNOT_EXCHANGE_WHILE_BLOCKING_EVERYTHING);return false;}
        if(to.P.BlockAll&&!(to.isGM()&&to.Hiding)){p.sendPacket(new SystemMessage(M.S1_IS_BLOCKING_EVERYTHING).addString(to.getName()));return false;}
        if(to.P.Blocked.Contains(p.ObjectId)){p.sendPacket(new SystemMessage(M.S1_HAS_PLACED_YOU_ON_HIS_HER_IGNORE_LIST).addString(to.getName()));return false;}
        if(p.calculateDistance3D(to)>REACH){p.sendPacket(M.YOUR_TARGET_IS_OUT_OF_RANGE);return false;}
        Put(p,to,"trade");
        to.Post(Packet((int)ServerPackets.TRADE_REQUEST,p.ObjectId));
        p.sendPacket(new SystemMessage(M.YOU_HAVE_REQUESTED_A_TRADE_WITH_C1).addString(to.getName()));
        if(p.isGM()&&p.isInvisible())Access.Note(p,"You are invisible. If the other side gets no trade window, use //hide off first.");
        return true;
    }
    static void Done(Player p,int how)=>p.Post(Packet((int)ServerPackets.TRADE_DONE,how));
    internal static bool Answer(Player p,int yes)
    {
        if(Take(p,"trade",out bool late) is not {} from){Done(p,0);p.sendPacket(M.THAT_PLAYER_IS_NOT_ONLINE);return true;}
        if(yes!=1||late||Current(p)!=null||Current(from)!=null||p.Stall!=null||from.Stall!=null){from.sendPacket(new SystemMessage(M.C1_HAS_DENIED_YOUR_REQUEST_TO_TRADE).addString(p.getName()));return true;}
        var barter=new Barter(p,from);
        foreach(var (who,with) in new[]{(p,from),(from,p)})
        {
            who.addScript(barter);who.Desk.EndEnchant();
            who.sendPacket(new SystemMessage(M.YOU_BEGIN_TRADING_WITH_C1).addPcName(with));
            var goods=ItemDesk.Available(who,true,Unbound(who)).ToArray();
            who.Post(Packet((int)ServerPackets.TRADE_START,[with.ObjectId,(short)goods.Length,..goods.SelectMany(i=>WorldPackets.Entry(i))]));
        }
        return true;
    }

    /// <summary>The staff may hand over what is bound to others (GMTradeRestrictedItems).</summary>
    static bool Unbound(Player p)=>GeneralConfig.GM_TRADE_RESTRICTED_ITEMS&&p.isGM();
    static bool Passes(Player p,ItemStack i)=>ItemDesk.Tradeable(i)||Unbound(p);

    // Haggling
    internal static bool Add(Player p,int oid,long count)
    {
        if(count<1||Current(p) is not {} b)return false;
        var mine=b.Mine(p);var other=b.Other(p);
        if(!other.Who.Present){p.sendPacket(M.THAT_PLAYER_IS_NOT_ONLINE);Cancel(p);return false;}
        if(mine.Agreed||other.Agreed){p.sendPacket(M.YOU_MAY_NO_LONGER_ADJUST_ITEMS_IN_THE_TRADE_BECAUSE_THE_TRADE_HAS_BEEN_CONFIRMED);return false;}
        if(ItemDesk.Pick(p,oid,1) is not {} i){p.sendPacket(M.NOTHING_HAPPENED);return false;}
        if(!Passes(p,i)||i.Worn||i.T!.IsQuestItem||count>i.Count||mine.Goods.Any(g=>g.Item==i))return false;
        mine.Goods.Add((i,count));
        byte[] Line(ServerPackets op,params object[] head)=>Packet((int)op,[..head,..WorldPackets.TradeEntry(i,count)]);
        p.Post(Line(ServerPackets.TRADE_OWN_ADD,(short)1));
        p.Post(Line(ServerPackets.TRADE_UPDATE,(short)1,(short)(i.Count>count&&i.T.isStackable()?3:2)));
        other.Who.Post(Line(ServerPackets.TRADE_OTHER_ADD,(short)1));return true;
    }
    internal static bool Finish(Player p,int yes)
    {
        if(Current(p) is not {over:false} b)return false;
        var mine=b.Mine(p);var other=b.Other(p);
        if(yes!=1){Cancel(p);return true;}
        if(!other.Who.Present){Cancel(p);p.sendPacket(M.THAT_PLAYER_IS_NOT_ONLINE);return true;}
        if(p.Desk.Enchanting||other.Who.Desk.Enchanting)return false;
        if(p.InstanceId!=other.Who.InstanceId||p.calculateDistance3D(other.Who)>REACH){Cancel(p);return true;}
        if(mine.Agreed)return true;
        mine.Agreed=true;
        if(!other.Agreed)
        {
            other.Who.sendPacket(new SystemMessage(M.C1_HAS_CONFIRMED_THE_TRADE).addPcName(p));
            other.Who.Post(Packet((int)ServerPackets.TRADE_PRESS_OTHER_OK));return true;
        }
        b.Exchange();return true;
    }
    static bool Sound(Side s)=>s.Goods.All(g=>ItemDesk.Pick(s.Who,g.Item.Oid,g.Count)==g.Item&&!g.Item.Worn&&Passes(s.Who,g.Item));
    void Exchange()
    {
        var both=new[]{(From:one,To:two),(From:two,To:one)};
        if(!Sound(one)||!Sound(two)){Cancel(one.Who);return;}
        M? wrong=null;
        foreach(var (from,to) in both)
            if(!to.Who.getInventory().validateWeight(from.Goods.Sum(g=>g.Item.T!.getWeight()*g.Count)))wrong??=M.YOU_HAVE_EXCEEDED_THE_WEIGHT_LIMIT;
        foreach(var (from,to) in both)
            if(!to.Who.getInventory().validateCapacity(ItemDesk.Places(to.Who.P.Bag,from.Goods)))wrong??=M.YOUR_INVENTORY_IS_FULL;
        foreach(var (from,to) in both)
            if(from.Goods.Any(g=>g.Count>(g.Item.Id==57?Inventory.MAX_ADENA:long.MaxValue)-to.Who.P.Bag.GetValueOrDefault(g.Item.Id)))wrong??=M.YOU_HAVE_EXCEEDED_THE_QUANTITY_THAT_CAN_BE_INPUTTED;
        if(wrong==null)
        {
            // Everything leaves both bags before anything arrives, so nothing just received can be passed on.
            var moved=both.Select(s=>(s.To,Goods:s.From.Goods.Select(g=>s.From.Who.P.Bag.Take(g.Item,g.Count)!).ToArray())).ToArray();
            foreach(var (to,goods) in moved)foreach(var i in goods)to.Who.P.Bag.Put(i);
        }
        over=true;
        foreach(var side in new[]{one,two})
        {
            var who=side.Who;who.removeRequest<Barter>();
            if(wrong is {} id)who.sendPacket(id);
            Done(who,1);
            if(wrong==null)who.sendPacket(M.YOUR_TRADE_WAS_SUCCESSFUL);
            who.Changed();
        }
    }
    /// <summary>Ends the trade for both. Used when either walks away, logs out or changes its mind.</summary>
    internal static void Cancel(Player p)
    {
        if(Current(p) is not {} b)return;
        b.over=true;
        foreach(var (who,by) in new[]{(b.one.Who,b.two.Who),(b.two.Who,b.one.Who)})
        {
            who.removeRequest<Barter>();Done(who,0);
            who.sendPacket(new SystemMessage(M.C1_HAS_CANCELLED_THE_TRADE).addPcName(by));
        }
    }
}
