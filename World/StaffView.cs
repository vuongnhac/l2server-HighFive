namespace HighFiveWorld;
using HighFiveQuests;
using static Wire;
using M=SystemMessageId;
/// <summary>What the client of the staff shows about somebody else (RequestGMCommand and the GMView packets).</summary>
internal static class StaffView
{
    const int STATUS=1,CLAN=2,SKILLS=3,QUESTS=4,INVENTORY=5,WAREHOUSE=6;
    internal static bool Show(Player gm,string name,int what)
    {
        if(!gm.isGM()||!Access.Of(gm).Views)return false;
        var p=World.getPlayer(name);
        if(p==null)
        {
            if(what!=WAREHOUSE||GameWorld.Current.Clans.Named(name) is not {} owner)return false;
            gm.Post(Stock(owner.getLeaderName(),owner.Vault));return true;
        }
        switch(what)
        {
            case STATUS:gm.Post(Status(p));gm.Post(Dyes(p));break;
            case CLAN:if(p.getClan() is {} c)gm.Post(Clan(p,c));break;
            case SKILLS:gm.Post(Skills(p));break;
            case QUESTS:gm.Post(Quests(p));break;
            case INVENTORY:gm.Post(Bag(p.getName(),p.P.Bag.Items,p.getInventoryLimit()));gm.Post(Dyes(p));break;
            case WAREHOUSE:gm.Post(Stock(p.getName(),p.P.Warehouse));break;
            default:return false;
        }
        return true;
    }
    static byte[] Dyes(Player p)
    {
        // The same list as in the symbol window, under another number.
        var body=Henna.Info(p.P,p.getClassId(),p.getPlayerClass().level());body[0]=(byte)ServerPackets.GM_HENNA_INFO;return body;
    }
    internal static byte[] Bag(string name,IReadOnlyList<ItemStack> items,int places)
        =>Packet((int)ServerPackets.GM_VIEW_ITEM_LIST,[name,places,(short)1,(short)items.Count,..items.SelectMany(i=>WorldPackets.Entry(i))]);
    static byte[] Stock(string name,Bag store)
        =>Packet((int)ServerPackets.GM_VIEW_WAREHOUSE_WITHDRAW_LIST,[name,store.GetValueOrDefault(57),(short)store.Items.Count,..store.Items.SelectMany(i=>(object[])[..WorldPackets.Entry(i),i.Oid])]);
    static byte[] Quests(Player p)
    {
        var open=p.P.Stages.Where(s=>s.Value>0&&s.Key>0&&!Quest.All.Any(q=>q.Custom&&q.Id==s.Key)).ToArray();
        return Packet((int)ServerPackets.GM_VIEW_QUEST_INFO,[p.getName(),(short)open.Length,..open.SelectMany(s=>new object[]{s.Key,s.Value})]);
    }
    static byte[] Skills(Player p)
    {
        bool shamed=p.getClan()?.Reputation<0;
        var all=p.getAllSkills().OrderBy(s=>s.getId()).ToArray();
        return Packet((int)ServerPackets.GM_VIEW_SKILL_INFO,[p.getName(),all.Length,..all.SelectMany(s=>new object[]{s.isPassive()?1:0,s.Rank,s.getId(),shamed&&s.getId() is >=PledgeSkills.FIRST and <=PledgeSkills.LAST,EnchantRoutes.Of(s.getId())!=null})]);
    }
    internal static byte[] Clan(Player p,Clan c)
    {
        var clans=GameWorld.Current.Clans;var members=clans.Members(c);
        return Packet((int)ServerPackets.GM_VIEW_PLEDGE_INFO,[p.getName(),c.Id,0,c.Name,c.getLeaderName(),c.CrestId,c.Level,c.Castle,c.Hideout,c.Fort,0,c.Reputation,0,0,c.AllyId,c.AllianceName??"",c.AllyCrestId,clans.AtWar(c)?1:0,0,
            members.Length,..members.SelectMany(m=>new object[]{m.Name,m.P.Level,m.Class,m.Sex,Realm.Jobs[m.Job].Race,m.Online?m.Id:0,m.P.Sponsor!=0?1:0})]);
    }
    static byte[] Status(Player p)
    {
        var h=p.Session.Self;var clan=p.getClan();var sheet=new GearSheet(p.P,Realm.Jobs[h.Job],p.Effects.Modify);
        int V(string stat)=>Java.Int(sheet.Total(stat));
        int run=(int)sheet.BarePace("runSpd"),walk=(int)sheet.BarePace("walkSpd");var haste=sheet.Haste(p.getRunSpeed(),p.getPAtkSpd());var (element,power)=sheet.Attack;
        return Packet((int)ServerPackets.GM_VIEW_CHARACTER_INFO,[p.X,p.Y,p.Z,p.Heading,p.ObjectId,p.getName(),Realm.Jobs[h.Job].Race,h.Sex,p.getClassId(),p.getLevel(),p.getExp(),h.Ratio,
            V("STR"),V("DEX"),V("CON"),V("INT"),V("WIT"),V("MEN"),p.getMaxHp(),(int)p.getCurrentHp(),p.getMaxMp(),(int)p.getCurrentMp(),p.getSp(),(int)Math.Min(int.MaxValue,p.P.Bag.Weight),p.getMaxLoad(),p.getPkKills(),
            ..WorldPackets.Worn(h).Cast<object>(),GearSheet.Talismans(p.P),GearSheet.Cloak(p.P)?1:0,
            p.getPAtk(),p.getPAtkSpd(),p.getPDef(),V("rEvas"),V("accCombat"),V("critRate"),p.getMAtk(),p.getMAtkSpd(),p.getPAtkSpd(),p.getMDef(),p.getPvpFlag(),p.getKarma(),
            run,walk,50,50,run,walk,run,walk,haste.Move,haste.Attack,p.getCollisionRadius(),p.getCollisionHeight(),h.Hair,h.Color,h.Face,p.isGM()?1:0,p.P.Title,clan?.Id??0,clan?.CrestId??0,clan?.AllyId??0,
            (byte)p.getMountType(),(byte)(p.Stall?.Type??0),p.P.Learned.ContainsKey(248),p.getPkKills(),p.getPvpKills(),(short)p.P.EsteemLeft,(short)p.P.Esteem,p.getClassId(),0,p.getMaxCp(),p.getMaxCp(),!p.Walking,(byte)(321&255),PledgeSkills.ClassOf(p.Q),
            p.isNoble(),p.isHero(),p.P.NameColor,p.P.TitleColor,(short)(element<0?-2:element),(short)power,WorldPackets.Resists(sheet),p.getFame(),20000]);
    }
}
