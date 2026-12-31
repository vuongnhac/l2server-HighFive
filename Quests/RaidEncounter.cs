namespace HighFiveQuests;

internal abstract class RaidEncounter : NpcScript
{
    readonly int id,hours,spread;
    readonly string key;
    protected readonly Location nest;
    protected readonly List<Npc> followers=[];
    readonly List<(int type,long due)> missing=[];
    internal Npc? boss;
    protected RaidEncounter(int id,Location nest,int hours,int spread)
    {
        this.id=id;this.nest=nest;this.hours=hours;this.spread=spread;
        key="boss/"+id;addAttackId(id);addKillId(id);
    }
    public override void Initialize()=>startScriptTimer("raid",1000,true);
    protected virtual Location Choose()=>nest;
    protected virtual void Spawned(Npc n){}
    protected virtual void Update(Npc n){}
    protected virtual void Died(Npc n){}
    protected void Save(Npc n)
    {
        var p=n.getLocation();var g=Scene.Globals;
        g.set(key+"/x",p.X);g.set(key+"/y",p.Y);g.set(key+"/z",p.Z);
        g.set(key+"/hp",(long)n.getCurrentHp());g.set(key+"/mp",n.getCurrentMp());
    }
    protected void Pack(Npc n)
    {
        foreach(var (type,count) in n.Body!.T.Pack(Random.Shared))
            for(int i=0;i<count;i++)followers.Add(addMinion(n,type));
    }
    void Clear()
    {
        foreach(var m in followers)m.deleteMe();
        followers.Clear();missing.Clear();
        boss?.deleteMe();boss=null;
    }
    public override void onTimerEvent(string evt,Npc npc,Player player)
    {
        if(evt!="raid")return;
        var g=Scene.Globals;
        if(g.getLong(key)==1)
        {
            Clear();
            if(g.getLong(key+"/until")>DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())return;
            g.set(key,0);
        }
        if(Scene.InstanceId!=0||Scene.Viewer is not {} p)return;
        if(boss==null||boss.Removed)
        {
            Clear();
            var restore=g.getLong(key+"/hp")>0;
            Location point=restore?new((int)g[key+"/x"],(int)g[key+"/y"],(int)g[key+"/z"]):Choose();
            if(LocationUtil.Distance(point,p.Position,true)>6000)return;
            var n=addSpawn(id,point);
            if(n.Body==null)return;
            boss=n;
            if(restore)n.setCurrentHpMp((int)g[key+"/hp"],(int)g[key+"/mp"]);
            Pack(n);Spawned(n);
        }
        if(boss.isDead())return;
        foreach(var dead in followers.Where(m=>m.Removed||m.isDead()).ToArray())
        {
            followers.Remove(dead);
            missing.Add((dead.getId(),Scene.Now+(dead.getId()==29003?10000:360000)));
        }
        foreach(var entry in missing.Where(e=>e.due<=Scene.Now).ToArray())
        {
            followers.Add(addMinion(boss,entry.type));missing.Remove(entry);
        }
        Update(boss);Save(boss);
    }
    public override void onKill(Npc n,Player p,bool summon)
    {
        if(n!=boss||Scene.Globals.getLong(key)==1)return;
        Scene.Globals.set(key,1);Scene.Globals.set(key+"/hp",0);
        Scene.Globals.set(key+"/until",DateTimeOffset.UtcNow.AddHours(hours).AddMilliseconds(Random.Shared.Next(-spread*3600000,spread*3600000+1)).ToUnixTimeMilliseconds());
        Died(n);boss=null;Clear();
    }
    public override void onAttack(Npc n,Player p,int damage,bool summon,Skill? skill)
    {
        if(n==boss)Save(n);
    }
}
