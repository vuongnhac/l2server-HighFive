using System.Xml.Linq;
using HighFiveQuests;
using static Wire;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>Maps of the towns, thrones, signboards and the flag poles of the fortresses (Java StaticObject).</summary>
internal sealed class StaticObject:Creature
{
    internal const int MAP=0,THRONE=1,SIGN=2,POLE=3,REACH=150;
    const int GOLEM_TOMB=24230101;
    readonly int id;
    readonly string name;
    readonly (string Texture,int X,int Y) map;
    int mesh;
    internal readonly int Type;
    internal StaticObject(XElement e)
    {
        int I(string key)=>(int?)e.Attribute(key)??0;
        ObjectId=GameWorld.Current.NextId();id=I("id");name=(string)e.Attribute("name")!;Type=I("type");X=I("x");Y=I("y");Z=I("z");map=("town_map."+(string?)e.Attribute("texture"),I("map_x"),I("map_y"));
    }
    public override int getId()=>id;
    public override int getLevel()=>1;
    public override string getName()=>name;
    public override double BaseStat(string stat)=>stat=="maxHp"?1:0;
    public override double getCollisionRadius()=>0;
    public override bool isMovementDisabled()=>true;
    internal override void ReduceHp(double amount,Creature? attacker,Skill? skill,bool overTime){}
    public int getMeshIndex()=>mesh;
    public void setMeshIndex(int v){if(mesh==v)return;mesh=v;GameWorld.Current.Reshow(this);}
    internal override IEnumerable<byte[]> Appearance(Player viewer){yield return Packet((int)ServerPackets.STATIC_OBJECT,id,ObjectId,0,1,mesh,0,0,0,0,0,0);}
    /// <summary>A second click from close by.</summary>
    internal void Use(Player p)
    {
        if(Type==MAP)p.Post(Packet((int)ServerPackets.SHOW_TOWN_MAP,map.Texture,map.X,map.Y));
        else if(Type==SIGN)
        {
            var html=new NpcHtmlMessage(ObjectId);html.setFile(p,"data/html/signboard/"+(id==GOLEM_TOMB?"tomb_of_crystalgolem":"pvp_signboard")+".htm");p.sendPacket(html);
        }
    }
    /// <summary>The lord's clan may sit on the throne of the castle, one at a time.</summary>
    internal bool Seats(Player p)=>Type==THRONE&&p.InstanceId==InstanceId&&p.isInsideRadius2D(this,REACH)&&p.getClanId()>0&&CastleManager.getInstance().Near(X,Y,Z)?.getOwnerId()==p.getClanId()
        &&!GameWorld.Current.Everyone.Any(o=>o.Sitting&&o.Throne==id&&o.isInsideRadius2D(this,REACH));
}
internal sealed class StaticObjectData
{
    public static StaticObjectData getInstance()=>GameWorld.Current.Service<StaticObjectData>();
    readonly StaticObject[] all=[..XElement.Load(DataFile.At("StaticObjects.xml")).Elements("object").Select(e=>new StaticObject(e))];
    public StaticObjectData(){foreach(var o in all)GameWorld.Current.Add(o);}
    public IReadOnlyList<StaticObject> getStaticObjects()=>all;
    internal StaticObject? Pole(string fort)=>Array.Find(all,o=>o.Type==StaticObject.POLE&&o.getName().StartsWith(fort,StringComparison.Ordinal));
}
/// <summary>The flags a clan leader carries to the pole to win a fortress (Java FortSiegeManager and CombatFlag).</summary>
internal sealed class FortFlags(Fort fort)
{
    sealed class Banner{internal Location At=null!;internal DroppedItem? Lying;internal Player? Bearer;}
    readonly List<Banner> all=[];
    internal static Fort? FortOf(WorldObject o)=>FortManager.getInstance().Near(o.X,o.Y,o.Z);
    static bool Bears(Player p)=>p.P.Bag.ContainsKey(ItemDesk.COMBAT_FLAG);
    /// <summary>The last barracks has fallen: the flags appear.</summary>
    internal void Raise()
    {
        Clear();
        foreach(var r in ResidenceData.FortSiege[fort.getResidenceId()].Where(r=>r[1]=="Flag"))
        {
            var b=new Banner{At=new(ResidenceData.I(r[2]),ResidenceData.I(r[3]),ResidenceData.I(r[4]))};all.Add(b);Lie(b);
        }
    }
    static void Lie(Banner b){b.Bearer=null;b.Lying=new DroppedItem(b.At,ItemDesk.COMBAT_FLAG);}
    internal void Clear()
    {
        foreach(var b in all){b.Lying?.decayMe();if(b.Bearer is {} p)Strip(p);}
        all.Clear();
    }
    static void Strip(Player p)
    {
        if(p.P.Bag.Any(ItemDesk.COMBAT_FLAG) is not {} flag)return;
        if(flag.Worn)ItemDesk.TakeOff(p,flag.Slot,false);
        p.P.Bag.Remove(ItemDesk.COMBAT_FLAG);p.WearSkills();p.Changed();
    }
    static bool MayTake(Player p,out Fort? at)
    {
        at=FortOf(p);
        if(Bears(p))return false;
        if(!p.isClanLeader()){p.sendMessage("The flag can only be picked up by a clan leader.");return false;}
        if(at==null||!at.getSiege().checkIsAttacker(p.getClan()))return false;
        if(!at.getSiege().isInProgress()){p.sendPacket(new SystemMessage(M.THE_FORTRESS_BATTLE_OF_S1_HAS_FINISHED).addCastleId(at.getResidenceId()));return false;}
        if(p.isMounted()){p.sendPacket(M.YOU_DO_NOT_MEET_THE_REQUIRED_CONDITION_TO_EQUIP_THAT_ITEM);return false;}
        return true;
    }
    internal static bool Take(Player p,DroppedItem flag)
    {
        if(!MayTake(p,out var at)||at!.getSiege().Flags.all.Find(b=>b.Lying==flag) is not {} banner)return false;
        p.broadcastPacket(new RawPacket(Packet((int)ServerPackets.GET_ITEM,p.ObjectId,flag.ObjectId,flag.X,flag.Y,flag.Z)));
        flag.decayMe();banner.Lying=null;banner.Bearer=p;
        ItemDesk.Force(p,p.P.Bag.Add(ItemDesk.COMBAT_FLAG,1));
        p.sendPacket(new SystemMessage(M.YOU_HAVE_EQUIPPED_YOUR_S1).addItemName(ItemDesk.COMBAT_FLAG));
        at.getSiege().Announce(new SystemMessage(M.C1_HAS_ACQUIRED_THE_FLAG).addString(p.getName()));
        return true;
    }
    /// <summary>The bearer died, left the battlefield or the game. The flag returns to where it stood while the battle lasts.</summary>
    internal static bool Lost(Player p)
    {
        if(!Bears(p))return false;
        Strip(p);
        foreach(var f in FortManager.getInstance().getForts())
            if(f.getSiege().Flags.all.Find(b=>b.Bearer==p) is {} banner){if(f.getSiege().isInProgress())Lie(banner);else banner.Bearer=null;}
        return true;
    }
    /// <summary>OpCheckFlag: the skill that shows the flag on the pole.</summary>
    internal static bool MayShow(Player p,Skill skill,WorldObject target)
    {
        bool able=!p.isAlikeDead()&&!p.isCursedWeaponEquipped()&&p.isClanLeader();
        if(FortOf(p) is not {} at||!at.getSiege().isInProgress()||!at.getSiege().checkIsAttacker(p.getClan()))return false;
        if(at.Pole!=target){p.sendPacket(M.INVALID_TARGET);return false;}
        if(p.calculateDistance3D(target)>200){p.sendPacket(M.THE_DISTANCE_IS_TOO_FAR_AND_SO_THE_CASTING_HAS_BEEN_STOPPED);return false;}
        return able;
    }
}
