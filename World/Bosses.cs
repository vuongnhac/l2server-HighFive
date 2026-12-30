using System.Globalization;
namespace HighFiveWorld;

/// <summary>Saved position, vitals, status and respawn time of a grand boss, plus who may re-enter its lair.</summary>
internal sealed class BossRecord
{
    public int X {get;set;}
    public int Y {get;set;}
    public int Z {get;set;}
    public int Heading {get;set;}
    public long RespawnTime {get;set;}
    public double Hp {get;set;}
    public double Mp {get;set;}
    public int Status {get;set;}
}
internal sealed class GrandBossManager
{
    public static GrandBossManager getInstance()=>GameWorld.Current.Service<GrandBossManager>();
    static Dictionary<int,BossRecord> Saved=>GameWorld.Current.Save.Bosses;
    readonly Dictionary<int,Npc> bosses=[];
    readonly Dictionary<int,StatSet> info=[];
    public GrandBossManager()
    {
        foreach(var row in ResidenceData.Rows("grandbosses.tsv"))
        {
            int id=int.Parse(row[0]);
            if(!Saved.ContainsKey(id))
                Saved[id]=new(){X=int.Parse(row[1]),Y=int.Parse(row[2]),Z=int.Parse(row[3]),Heading=int.Parse(row[4]),
                    Hp=double.Parse(row[5],CultureInfo.InvariantCulture),Mp=double.Parse(row[6],CultureInfo.InvariantCulture)};
        }
        foreach(var (id,r) in Saved)
            info[id]=new StatSet().set("loc_x",r.X).set("loc_y",r.Y).set("loc_z",r.Z).set("heading",r.Heading).set("respawn_time",r.RespawnTime).set("currentHP",r.Hp).set("currentMP",r.Mp);
        foreach(var (zone,ids) in GameWorld.Current.Save.Lairs)
            if(ZoneManager.getInstance().getZoneById<BossZone>(zone) is {} lair)lair.Restore(ids);
        ThreadPool.scheduleAtFixedRate(()=>storeMe(),300000,300000);
    }
    public int getStatus(int id)=>Saved.GetValueOrDefault(id)?.Status??-1;
    public void setStatus(int id,int status)
    {
        if(!Saved.TryGetValue(id,out var r))Saved[id]=r=new();
        r.Status=status;GameWorld.Current.SaveRequested=true;
    }
    public StatSet? getStatSet(int id)=>info.GetValueOrDefault(id);
    public void setStatSet(int id,StatSet set){info[id]=set;Capture(id);GameWorld.Current.SaveRequested=true;}
    void Capture(int id)
    {
        if(!Saved.TryGetValue(id,out var r))Saved[id]=r=new();
        if(info.TryGetValue(id,out var set))r.RespawnTime=set.getLong("respawn_time",0);
        if(!bosses.TryGetValue(id,out var boss))return;
        (r.X,r.Y,r.Z,r.Heading)=(boss.X,boss.Y,boss.Z,boss.Heading);
        (r.Hp,r.Mp)=boss.isDead()?(boss.getMaxHp(),boss.getMaxMp()):(boss.getCurrentHp(),boss.getCurrentMp());
    }
    public void addBoss(Npc? boss){if(boss!=null)bosses[boss.getId()]=boss;}
    public Npc? getBoss(int id)=>bosses.GetValueOrDefault(id);
    static IEnumerable<BossZone> Lairs=>ZoneManager.getInstance().All.OfType<BossZone>();
    public BossZone? getZone(int id)=>ZoneManager.getInstance().getZoneById<BossZone>(id);
    public BossZone? getZone(int x,int y,int z)=>Lairs.FirstOrDefault(l=>l.isInsideZone(x,y,z));
    public BossZone? getZone(IPositionable at)=>getZone(at.getX(),at.getY(),at.getZ());
    /// <summary>Writes living bosses and admitted players into the save, periodically and at shutdown.</summary>
    public bool storeMe()
    {
        foreach(int id in Saved.Keys.ToArray())Capture(id);
        var save=GameWorld.Current.Save.Lairs;save.Clear();
        foreach(var lair in Lairs)if(lair.getPlayersAllowed().Count>0)save[lair.getId()]=[..lair.getPlayersAllowed()];
        GameWorld.Current.SaveRequested=true;return true;
    }
}
