using HighFiveQuests;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>A store whose owner has left: what is on offer, under which title and since when (unix milliseconds).</summary>
internal sealed class TraderRecord
{
    public int Id {get;set;}
    public long Since {get;set;}
    public int Type {get;set;}
    public string Title {get;set;}="";
    /// <summary>The item (object id when selling), kind or recipe with its count and price.</summary>
    public List<TraderRow> Rows {get;set;}=[];
}
internal sealed record TraderRow(int Id,long Count,long Price);

/// <summary>Stores and workshops that stay open when their owner leaves the game (OfflineTraderTable).</summary>
internal static class OfflineTrade
{
    /// <summary>How a sale of blessings is written down.</summary>
    const int BLESSINGS=9;
    static List<TraderRecord> All=>GameWorld.Current.Save.OfflineTraders;
    static bool Trades(Player p)=>p.Stall?.Type is Stall.SELL or Stall.BUY or Stall.PACKAGE;
    internal static bool Open(Player p)=>Trades(p)||p.Stall?.Type==Stall.CRAFT;
    /// <summary>Whether the store may go on without its owner.</summary>
    internal static bool Stays(Player p)
    {
        if(p.Detached||p.isInOlympiadMode()||p.isRegisteredOnEvent()||Penalties.Jailed(p)||p.Vessel!=null)return false;
        if(OfflineTradeConfig.OFFLINE_MODE_IN_PEACE_ZONE&&!p.isInsideZone(ZoneId.PEACE))return false;
        return Trades(p)&&OfflineTradeConfig.OFFLINE_TRADE_ENABLE||p.Stall?.Type==Stall.CRAFT&&OfflineTradeConfig.OFFLINE_CRAFT_ENABLE;
    }
    /// <summary>The owner is gone, the store remains.</summary>
    internal static void Begin(Player p)
    {
        p.Detached=true;p.Q.Group?.Leave(p.Q);
        if(OlympiadManager.getInstance().isRegistered(p))OlympiadManager.getInstance().unRegisterNoble(p);
        PetCalls.Part(p);Paint(p);GameWorld.Current.Clans.Away(p.Q);
        if(p.StoreSince==0)p.StoreSince=GameWorld.Millis;
        if(OfflineTradeConfig.STORE_OFFLINE_TRADE_IN_REALTIME)Record(p);
    }
    static void Paint(Player p)
    {
        if(OfflineTradeConfig.OFFLINE_SET_NAME_COLOR)p.Shade=OfflineTradeConfig.OFFLINE_NAME_COLOR;
        Mark(p,OfflineTradeConfig.OFFLINE_ABNORMAL_EFFECTS);p.Changed();
    }
    internal static void Mark(Player p,string[] marks)
    {
        if(marks.Length>0&&AbnormalVisualEffect.Masks.TryGetValue(marks[Rnd.get(marks.Length)],out int mask))p.Effects.Painted|=mask;
    }
    static void Record(Player p)
    {
        Forget(p.ObjectId);if(!Open(p))return;
        var s=p.Shelf;int type=p.Stall!.Buffs?BLESSINGS:p.Stall.Type;
        All.Add(new(){Id=p.ObjectId,Since=p.StoreSince,Type=type,Title=type switch{Stall.BUY=>s.BuyTitle,Stall.CRAFT=>s.CraftTitle,_=>s.SellTitle},
            Rows=type switch
            {
                Stall.CRAFT=>[..s.Crafts.Select(c=>new TraderRow(c.Key,0,c.Value))],
                BLESSINGS=>[..s.Buffs.Select(b=>new TraderRow(b.Skill,1,b.Price))],
                Stall.BUY=>[..s.Buys.Select(o=>new TraderRow(o.Item.Id,o.Count,o.Price))],
                _=>[..s.Sells.Select(o=>new TraderRow(o.Item.Oid,o.Count,o.Price))]
            }});
        GameWorld.Current.SaveRequested=true;
    }
    internal static void Forget(int id){if(All.RemoveAll(r=>r.Id==id)>0)GameWorld.Current.SaveRequested=true;}
    /// <summary>Goods changed hands.</summary>
    internal static void Traded(Player p){if(p.Detached&&OfflineTradeConfig.STORE_OFFLINE_TRADE_IN_REALTIME)Record(p);}
    /// <summary>The store closed. An owner who is away leaves for good then.</summary>
    internal static void Closed(Player p)
    {
        if(!p.Detached||p.Hunts)return;
        Forget(p.ObjectId);if(OfflineTradeConfig.OFFLINE_DISCONNECT_FINISHED)p.Kicked=true;
    }
    /// <summary>Whether blows do nothing to somebody. Whoever sells everything at once is not covered, as in Java.</summary>
    internal static bool Untouched(Player p)=>p.Detached&&OfflineTradeConfig.OFFLINE_MODE_NO_DAMAGE&&p.Stall?.Type is Stall.SELL or Stall.BUY or Stall.CRAFT;
    /// <summary>The server ends: without saving on every deal the stores are written down now.</summary>
    internal static void Shut(IEnumerable<Player> away)
    {
        if(OfflineTradeConfig.STORE_OFFLINE_TRADE_IN_REALTIME)return;
        All.Clear();if(OfflineTradeConfig.RESTORE_OFFLINERS)foreach(var p in away)if(!p.Hunts)Record(p);
    }
    /// <summary>The stores to open again when the server starts.</summary>
    internal static int[] Waiting()
    {
        if(!OfflineTradeConfig.OFFLINE_TRADE_ENABLE&&!OfflineTradeConfig.OFFLINE_CRAFT_ENABLE||!OfflineTradeConfig.RESTORE_OFFLINERS)return [];
        long oldest=GameWorld.Millis-OfflineTradeConfig.OFFLINE_MAX_DAYS*86_400_000L;
        if(OfflineTradeConfig.OFFLINE_MAX_DAYS>0&&All.RemoveAll(r=>r.Since<=oldest)>0)GameWorld.Current.SaveRequested=true;
        return [..All.Select(r=>r.Id)];
    }
    /// <summary>Opens the store somebody left behind. False when nothing of it is left.</summary>
    internal static bool Restore(Player p)
    {
        if(All.Find(r=>r.Id==p.ObjectId) is not {} row)return false;
        var s=p.Shelf;
        foreach(var (id,count,price) in row.Rows)
            switch(row.Type)
            {
                case Stall.CRAFT:if(p.P.Recipes.Contains(id))s.Crafts[id]=price;break;
                case BLESSINGS:if(SellBuffsConfig.SELLBUFF_ENABLED&&p.getKnownSkill(id)!=null)s.Buffs.Add((id,price));break;
                case Stall.BUY:s.Buys.Add(new(new ItemStack{Id=id,Count=count},count,price));break;
                default:if(p.P.Bag.Find(id) is {} item&&count>0)s.Sells.Add(new(item,Math.Min(count,item.Count),price));break;
            }
        if(s.Crafts.Count+s.Buys.Count+s.Sells.Count+s.Buffs.Count==0){Forget(p.ObjectId);return false;}
        switch(row.Type){case Stall.BUY:s.BuyTitle=row.Title;break;case Stall.CRAFT:s.CraftTitle=row.Title;break;default:s.SellTitle=row.Title;s.Package=row.Type==Stall.PACKAGE;break;}
        p.Detached=true;p.StoreSince=row.Since;p.SitDown();p.Stall=new(row.Type==BLESSINGS?Stall.PACKAGE:row.Type){Buffs=row.Type==BLESSINGS};Paint(p);return true;
    }
    /// <summary>The .offline command.</summary>
    internal static bool Ask(Player p)
    {
        if(!OfflineTradeConfig.ENABLE_OFFLINE_COMMAND||!OfflineTradeConfig.OFFLINE_TRADE_ENABLE&&!OfflineTradeConfig.OFFLINE_CRAFT_ENABLE)return true;
        bool Ready()
        {
            if(!Open(p)){p.sendPacket(M.PRIVATE_STORE_ALREADY_CLOSED);p.sendPacket(ActionFailed.STATIC_PACKET);return false;}
            if(p.InstanceId==0&&p.Vessel==null&&!Farewell.Refuses(p,false))return true;
            p.sendPacket(ActionFailed.STATIC_PACKET);return false;
        }
        if(!Ready())return false;
        p.Ask(new SystemMessage(M.S1_3).addString("Do you wish to exit and continue trading?"),0,0,yes=>{if(yes&&Ready())p.Quits=true;});
        return true;
    }
}
