using HighFiveQuests;
using static Wire;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>A warehouse whose window is open.</summary>
/// <param name="Kind">The number the client knows it by: 1 private or freight, 4 clan.</param>
internal sealed record Depot(Bag Goods,int Kind,int Room,Clan? Clan=null,bool Freight=false)
{
    internal const int FEE=30;
    const int REACH=250;
    static bool Near(Player p)=>p.Folk is {T.Kind:"Warehouse"} n&&n.Present&&n.canInteract(p);
    static bool May(Player p,ItemStack i,bool clan)=>i.T is {Depositable:true}&&(!clan||ItemDesk.Tradeable(i)&&i.Mana<0);

    // Links of the warehouse keeper
    internal static bool Link(Player p,Npc npc,string verb)
    {
        if(npc.T.Kind!="Warehouse"&&!(npc.T.Kind is "ClanHallManager" or "FortManager"&&verb is "withdrawc" or "depositc")||ItemDesk.Occupied(p)||p.Desk.Enchanting)return false;
        switch(verb)
        {
            case "withdrawp" or "depositp":
                p.Desk.Depot=new(p.P.Warehouse,1,p.getWareHouseLimit());
                if(verb=="withdrawp")ShowGoods(p);else ShowBag(p);
                return true;
            case "withdrawc" or "depositc":
                if(p.getClan() is not {} clan){p.sendPacket(M.YOU_DO_NOT_HAVE_THE_RIGHT_TO_USE_THE_CLAN_WAREHOUSE);return true;}
                if(clan.Level<1){p.sendPacket(M.ONLY_CLANS_OF_CLAN_LEVEL_1_OR_HIGHER_CAN_USE_A_CLAN_WAREHOUSE);return true;}
                p.Desk.Depot=new(clan.Vault,4,PlayerConfig.WAREHOUSE_SLOTS_CLAN,clan);
                if(verb=="withdrawc")ShowGoods(p);else ShowBag(p);
                return true;
            case "package_withdraw":
                p.Desk.Depot=new(p.P.Freight,1,p.getFreightLimit(),null,true);
                if(p.P.Freight.Items.Count==0)p.sendPacket(M.YOU_HAVE_NOT_DEPOSITED_ANY_ITEMS_IN_YOUR_WAREHOUSE);else ShowGoods(p);
                return true;
            case "package_deposit":
                var others=People.Siblings(p);
                if(others.Length==0){p.sendPacket(M.THAT_CHARACTER_DOES_NOT_EXIST);return true;}
                p.Post(Packet((int)ServerPackets.PACKAGE_TO_LIST,[others.Length,..others.SelectMany(o=>new object[]{o.Id,o.Name})]));return true;
        }
        return false;
    }
    const int MOST=300,MONEY=4;
    /// <summary>The page with the kinds of goods, where the settings want one instead of everything at once.</summary>
    internal static bool Choose(Player p,Npc npc,bool clan)
    {
        if(!(clan?WarehouseSortingConfig.ENABLE_WAREHOUSESORTING_CLAN:WarehouseSortingConfig.ENABLE_WAREHOUSESORTING_PRIVATE)||npc.T.Kind!="Warehouse")return false;
        npc.showChatWindow(p,$"data/html/mods/WhSorted{(clan?"C":"P")}.htm");return true;
    }
    static bool OfKind(ItemStack i,string kind)
    {
        if(i.T is not {} t)return false;
        string what=t.EtcType;bool weapon=t.isWeapon(),armor=t.isArmor()||t.getType2() is 1 or 2,etc=!weapon&&!armor,amulet=t.getName().StartsWith("Amulet",StringComparison.OrdinalIgnoreCase);
        return t.getType2()==MONEY||kind switch
        {
            "WEAPON"=>weapon||etc&&what=="ARROW","ARMOR"=>armor,"ETCITEM"=>etc,"MATERIAL"=>etc&&what=="MATERIAL","RECIPE"=>etc&&what=="RECIPE","AMULETT"=>etc&&amulet,"SPELLBOOK"=>etc&&!amulet&&SkillTreeData.getInstance().Books.Contains(i.Id),
            "CONSUMABLE"=>etc&&what is "SCROLL" or "SHOT","SHOT"=>etc&&what=="SHOT","SCROLL"=>etc&&what=="SCROLL","SEED"=>etc&&what=="SEED","OTHER"=>etc&&what is not ("MATERIAL" or "RECIPE" or "SCROLL" or "SHOT"),_=>true
        };
    }
    /// <summary>Goods of one kind, money first, by name unless another order is asked for (SortedWareHouseWithdrawalList).</summary>
    internal static IEnumerable<ItemStack> Sorted(IEnumerable<ItemStack> goods,string kind,string order)
    {
        var rows=goods.Where(i=>OfKind(i,kind)).Take(MOST).OrderBy(i=>i.T!.getType2()==MONEY?0:1);
        string Name(ItemStack i)=>i.T!.getName();
        rows=order switch
        {
            "Z2A"=>rows.ThenByDescending(Name,StringComparer.Ordinal),"GRADE" when kind is "WEAPON" or "ARMOR" or "ETCITEM" or "ALL"=>rows.ThenBy(i=>i.T!.GradeLevel),"LEVEL" when kind=="RECIPE"=>rows.ThenBy(i=>Crafting.ByScroll(i.Id)?.Level??0),
            "TYPE"=>rows.ThenBy(i=>i.T!.EtcType,StringComparer.Ordinal),"WEAR"=>rows.ThenBy(i=>i.T!.getBodyPart()),_=>rows
        };
        return rows.ThenBy(Name,StringComparer.Ordinal);
    }
    internal static bool Sorted(Player p,Npc npc,bool clan,string rest)
    {
        var f=rest.Split(' ',StringSplitOptions.RemoveEmptyEntries);
        p.Desk.Order=(f.Length>0?f[0].ToUpperInvariant():"ALL",f.Length>1?f[1].ToUpperInvariant():"A2Z");
        try{return Link(p,npc,clan?"withdrawc":"withdrawp");}finally{p.Desk.Order=null;}
    }
    static void ShowGoods(Player p)
    {
        var d=p.Desk.Depot!;
        if(d.Goods.Items.Count==0){p.sendPacket(M.YOU_HAVE_NOT_DEPOSITED_ANY_ITEMS_IN_YOUR_WAREHOUSE);p.sendPacket(ActionFailed.STATIC_PACKET);return;}
        List(p,ServerPackets.WAREHOUSE_WITHDRAW_LIST,d.Kind,p.Desk.Order is var (kind,order)?Sorted(d.Goods.Items,kind,order):d.Goods.Items);
    }
    static void ShowBag(Player p)
    {
        var d=p.Desk.Depot!;bool clan=d.Clan!=null;
        List(p,ServerPackets.WAREHOUSE_DEPOSIT_LIST,d.Kind,ItemDesk.Available(p,true,!clan,i=>May(p,i,clan)));
    }
    static void List(Player p,ServerPackets op,int kind,IEnumerable<ItemStack> goods)
    {
        var all=goods.ToArray();
        p.Post(Packet((int)op,[(short)kind,p.getAdena(),(short)all.Length,..all.SelectMany(i=>(object[])[..WorldPackets.Entry(i),i.Oid])]));
    }

    // Requests
    static bool Ready(Player p,out Depot depot)
    {
        depot=p.Desk.Depot!;
        if(!PlayerConfig.ALT_GAME_KARMA_PLAYER_CAN_USE_WAREHOUSE&&p.getKarma()>0||depot==null||ItemDesk.Occupied(p)||p.Desk.Enchanting)return false;
        return Near(p);
    }
    internal static bool Deposit(Player p,(int Oid,long Count)[] rows)
    {
        if(rows.Length==0||rows.Any(r=>r.Oid<1||r.Count<0)||!Ready(p,out var d)||d.Freight)return false;
        bool clan=d.Clan!=null;
        if(clan&&p.getClan()!=d.Clan)return false;
        long fee=(long)rows.Length*FEE,adena=p.getAdena();
        var goods=new List<(ItemStack Item,long Count)>();
        foreach(var (oid,count) in rows)
        {
            if(ItemDesk.Pick(p,oid,count) is not {} i||count<1||goods.Any(g=>g.Item==i)||i.Worn)return false;
            if(!May(p,i,clan))continue;
            if(i.Id==57)adena-=count;
            goods.Add((i,count));
        }
        if(d.Goods.Items.Count+ItemDesk.Places(d.Goods,goods)>d.Room){p.sendPacket(M.YOU_HAVE_EXCEEDED_THE_QUANTITY_THAT_CAN_BE_INPUTTED);return false;}
        if(adena<fee||!p.reduceAdena(ItemProcessType.FEE,fee,p.Folk,false)){p.sendPacket(M.YOU_DO_NOT_HAVE_ENOUGH_ADENA);return false;}
        foreach(var (i,count) in goods)p.P.Bag.Move(i.Oid,count,d.Goods);
        p.Changed();return true;
    }
    internal static bool Withdraw(Player p,(int Oid,long Count)[] rows)
    {
        if(rows.Length==0||rows.Any(r=>r.Oid<1||r.Count<1)||rows.DistinctBy(r=>r.Oid).Count()!=rows.Length||!Ready(p,out var d))return false;
        if(d.Clan!=null&&PlayerConfig.ALT_MEMBERS_CAN_WITHDRAW_FROM_CLANWH&&p.getClan()==d.Clan){if(!p.hasAccess(ClanAccess.ACCESS_WAREHOUSE))return false;}
        else if(d.Clan!=null&&(p.getClan()!=d.Clan||!p.isClanLeader()))
        {
            p.sendPacket(M.ITEMS_LEFT_AT_THE_CLAN_HALL_WAREHOUSE_CAN_ONLY_BE_RETRIEVED_BY_THE_CLAN_LEADER_DO_YOU_WANT_TO_CONTINUE);return false;
        }
        var goods=new List<(ItemStack Item,long Count)>();
        foreach(var (oid,count) in rows)
        {
            if(d.Goods.Find(oid) is not {} i||i.Count<count)return false;
            goods.Add((i,count));
        }
        if(!ItemDesk.Fits(p,goods))return false;
        foreach(var (i,count) in goods)d.Goods.Move(i.Oid,count,p.P.Bag);
        p.Changed();return true;
    }

    // Parcels for other characters of the same account
    internal static bool Sendable(Player p,int to)
    {
        var goods=ItemDesk.Available(p,true,true,i=>i.T is {Freightable:true}).ToArray();
        p.Post(Packet((int)ServerPackets.PACKAGE_SENDABLE_LIST,[to,p.getAdena(),goods.Length,..goods.SelectMany(i=>(object[])[..WorldPackets.Entry(i),i.Oid])]));return true;
    }
    internal static bool Send(Player p,int to,(int Oid,long Count)[] rows)
    {
        if(!PlayerConfig.ALT_GAME_KARMA_PLAYER_CAN_USE_WAREHOUSE&&p.getKarma()>0||rows.Length==0||rows.Any(r=>r.Oid<1||r.Count<1)||ItemDesk.Occupied(p)||!Near(p)||People.Siblings(p).All(o=>o.Id!=to)||People.ProgressOf(to) is not {} other)return false;
        long fee=(long)rows.Length*PlayerConfig.ALT_FREIGHT_PRICE,adena=p.getAdena();
        var goods=new List<(ItemStack Item,long Count)>();
        foreach(var (oid,count) in rows)
        {
            if(ItemDesk.Pick(p,oid,count) is not {} i||i.T is not {Freightable:true}||i.Worn||goods.Any(g=>g.Item==i))return false;
            if(i.Id==57)adena-=count;
            goods.Add((i,count));
        }
        if(other.Freight.Items.Count+ItemDesk.Places(other.Freight,goods)>PlayerConfig.ALT_FREIGHT_SLOTS){p.sendPacket(M.YOU_HAVE_EXCEEDED_THE_QUANTITY_THAT_CAN_BE_INPUTTED);return false;}
        if(adena<fee||!p.reduceAdena(ItemProcessType.FEE,fee,p.Folk,false)){p.sendPacket(M.YOU_DO_NOT_HAVE_ENOUGH_ADENA);return false;}
        foreach(var (i,count) in goods)p.P.Bag.Move(i.Oid,count,other.Freight);
        p.Changed();p.store();return true;
    }
}
/// <summary>Characters by name and id, whether they are playing or not.</summary>
internal static class People
{
    static IEnumerable<Player> Online=>GameWorld.Current.Everyone;
    internal static Player? Playing(string name)=>Online.FirstOrDefault(p=>p.getName().Equals(name,StringComparison.OrdinalIgnoreCase));
    internal static Player? Playing(int id)=>GameWorld.Current.Objects.GetValueOrDefault(id) as Player;
    internal static (int Id,string Name)? Find(string name)
    {
        if(Playing(name) is {} p)return (p.ObjectId,p.getName());
        return GameWorld.Current.Realm?.Everyone.FirstOrDefault(h=>h.Name.Equals(name,StringComparison.OrdinalIgnoreCase)) is {} h?(h.Id,h.Name):null;
    }
    internal static string? NameOf(int id)=>Playing(id)?.getName()??GameWorld.Current.Realm?.Everyone.FirstOrDefault(h=>h.Id==id)?.Name;
    internal static Progress? ProgressOf(int id)=>Playing(id)?.P??GameWorld.Current.Realm?.Everyone.FirstOrDefault(h=>h.Id==id)?.Progress;
    /// <summary>The other characters of the same account.</summary>
    internal static (int Id,string Name)[] Siblings(Player p)=>GameWorld.Current.Realm?.AccountOf(p.ObjectId).Where(h=>h.Id!=p.ObjectId).Select(h=>(h.Id,h.Name)).ToArray()??[];
}
