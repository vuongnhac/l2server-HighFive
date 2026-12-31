using HighFiveWorld;
using QPlayer=HighFiveQuests.Player;

/// <summary>A character without a socket, for driving the shared world from tests on a simulated clock.</summary>
internal sealed class TestSession:IWorldSession
{
    internal readonly QPlayer Q;
    internal Player World=null!;
    internal int Defeats,Moves;
    internal readonly List<int> Quests=[];
    readonly Template stats;
    int hp;
    public TestSession(string name,int id,int level,int job=0,HighFiveQuests.Progress? progress=null)
    {
        Q=new(progress??new HighFiveQuests.Progress{Xp=Realm.Data.ExpForLevel(level)},job,id){Name=name};
        stats=Realm.Jobs[job];hp=MaxHp;Mp=MaxMp;
    }
    internal double Attack=0;
    /// <summary>Test characters of high level get the endurance equipment would give them.</summary>
    internal int Toughness=0;
    public void Attach(Player p)=>World=p;
    internal readonly List<string> Companions=[];
    public void Companion(Summon s,string what,Creature? by)=>Companions.Add(what);
    public Creature? Prey()=>null;
    public IEnumerable<Creature> Field(WorldObject around,int range)=>[];
    public void Used(Skill skill,Creature on){}
    public int Hp{get=>hp;set{hp=value;Q.Hp=value;}}
    public int Mp{get;set;}
    public int MaxHp=>stats.Pool("hp",Q.getLevel())+Toughness;
    public int MaxMp=>stats.Pool("mp",Q.getLevel());
    public double BaseStat(string stat)=>stat switch{"pAtk"=>stats.Stat("PAtk")+7+Q.getLevel()+Attack,"mAtk"=>stats.Stat("MAtk")+Q.getLevel()+Attack,"pDef" or "mDef"=>50+Q.getLevel()*3,"pAtkSpd"=>stats.Stat("PAtkSpd"),"mAtkSpd"=>333,"runSpd"=>120,"walkSpd"=>60,"maxCp"=>stats.Pool("cp",Q.getLevel()),"accCombat" or "rEvas"=>Math.Sqrt(stats.Stat("DEX"))*6+Q.getLevel(),"critRate"=>40,"mCritRate"=>10,"STR" or "DEX" or "CON" or "INT" or "WIT" or "MEN"=>stats.Stat(stat),_=>0};
    public bool Moving {get;set;}
    public bool Revive(){if(hp>0)return false;Hp=(int)(MaxHp*PlayerConfig.RESPAWN_RESTORE_HP);return true;}
    public void Teleport(HighFiveQuests.Location to)=>Moves++;
    public void Reappear(){}
    public void Shift(HighFiveQuests.Location to)=>World.Place(to.X,to.Y,to.Z);
    public void Halt(){}
    public int Reach=>2500;
    internal string Page="";
    internal int PageOwner;
    public void Dialog(NpcHtmlMessage page){Page=page.Html;PageOwner=page.Npc;Q.Outbox.Enqueue(page.Encode());}
    public Hero Self=>new(Q.getObjectId(),Q.Name,0,stats.Job,0,0,0,World.X,World.Y,World.Z){Progress=Q.P};
    public byte[]? Portrait(HighFiveWorld.Npc? image=null)=>Wire.Packet((int)ServerPackets.CHAR_INFO,Q.Position.X,Q.Position.Y,Q.Position.Z,0,Q.getObjectId(),Q.Name);
    internal int QuestHits,QuestCasts;
    public void QuestAttack(Npc npc,int damage,bool summon,Skill? skill)=>QuestHits++;
    public void QuestSkill(Npc npc,Skill skill,bool aimed)=>QuestCasts++;
    public void Defeated(Creature? by)=>Defeats++;
    public void Changed(){}
    public void QuestKill(Npc npc,bool summon)=>Quests.Add(npc.getId());
    /// <summary>Takes everything the server wrote so far.</summary>
    internal List<byte[]> Read(){var all=Q.Outbox.ToList();Q.Outbox.Clear();return all;}
}
/// <summary>One shared world on a clock that only moves when a test says so.</summary>
internal sealed class TestWorld
{
    internal readonly GameWorld W;
    long clock;
    static int ids=0x10100000;
    internal TestWorld(Func<Type,bool>? only=null,WorldSave? save=null,DateTimeOffset? at=null)
    {
        GameWorld.Strict=true;clock=1_000_000;
        W=new GameWorld(clock,(at??DateTimeOffset.UtcNow).ToUnixTimeMilliseconds(),save);
        W.Start(only);
    }
    internal static TestWorld With(params Type[] scripts)=>new(scripts.Contains);
    internal void Run(long ms,int step=250)
    {
        for(long end=clock+ms;clock<end;){clock=Math.Min(end,clock+step);W.Tick(clock);}
    }
    internal bool Until(Func<bool> done,long limit,int step=250)
    {
        for(long end=clock+limit;clock<end&&!done();)Run(step,step);
        return done();
    }
    internal T Script<T>() where T:WorldScript=>W.Scripts.Values.OfType<T>().Single();
    internal TestSession Join(string name,int level,IPositionable at,int job=0,HighFiveQuests.Progress? progress=null)
    {
        W.Activate();
        var s=new TestSession(name,ids+=100,level,job,progress);
        s.Q.Position=new(at.getX(),at.getY(),at.getZ());s.Q.Hp=s.Hp;s.Q.MaxHp=s.MaxHp;s.Q.Clans=W.Clans;
        W.Join(s.Q,s);return s;
    }
    internal static HighFiveQuests.Party Party(params TestSession[] members)
    {
        var party=new HighFiveQuests.Party(members[0].Q,0);
        foreach(var m in members){if(!party.Members.Contains(m.Q))party.Members.Add(m.Q);m.Q.Group=party;}
        return party;
    }
    internal List<Npc> Npcs(int id)=>W.Objects.Values.OfType<Npc>().Where(n=>n.getId()==id&&n.Present).ToList();
    internal Npc Npc(int id)=>Npcs(id).FirstOrDefault()??throw new InvalidDataException("NPC "+id+" is not in the world");
}
internal static class WorldChecks
{
    internal static void Check(bool ok,string what){if(!ok)throw new InvalidDataException(what);}
    public static void Overlap()
    {
        var w=new GameWorld(1000,DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()).Start();
        var ids=w.Events.Claimed;
        Console.WriteLine(ids.Count+" claimed ids");
        foreach(var q in HighFiveQuests.Quest.All.Concat(HighFiveQuests.NpcScript.Dialogs))
        {
            string part="";
            void Add(string name,IEnumerable<int> set){var hit=set.Where(ids.Contains).ToArray();if(hit.Length>0)part+=$" {name}:{hit.Length}/{set.Count()}[{string.Join(',',hit.Take(6))}]";}
            Add("start",q.Starts);Add("talk",q.Talk);Add("first",q.First);Add("kill",q.Kills);Add("attack",q.Attacks);Add("spawn",q.Spawns);Add("skill",q.SkillSeen);Add("sight",q.Sight);Add("near",q.Proximity);
            if(part!="")Console.WriteLine((q is HighFiveQuests.NpcScript?"NPC ":"")+q.Name+part);
        }
    }
    public static void Smoke()
    {
        var clock=System.Diagnostics.Stopwatch.StartNew();
        GameWorld.Strict=false;
        var w=new GameWorld(1000,DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()).Start();
        Console.WriteLine($"started in {clock.ElapsedMilliseconds} ms: {w.Scripts.Count} scripts, {w.Objects.Count} objects, {GameWorld.Failures} failures");
        long at=1000;
        for(int i=0;i<4*60*10;i++)w.Tick(at+=250);
        Console.WriteLine($"10 minutes in {clock.ElapsedMilliseconds} ms, {GameWorld.Failures} failures");
        var before=w.Objects.Values.GroupBy(o=>(o.GetType().Name,o.getId())).ToDictionary(g=>g.Key,g=>g.Count());
        for(int i=0;i<60*4;i++)w.Tick(at+=60000);
        foreach(var g in w.Objects.Values.GroupBy(o=>(o.GetType().Name,o.getId())).Select(g=>(g.Key,Now:g.Count(),Was:before.GetValueOrDefault(g.Key),Live:g.Count(o=>o.Present))).Where(g=>g.Now-g.Was>3).OrderByDescending(g=>g.Now-g.Was).Take(25))Console.WriteLine($"  {g.Key} {g.Was} -> {g.Now}, present {g.Live}");
        Console.WriteLine(string.Join(' ',w.Scripts.Keys.Order()));
        Console.WriteLine($"4 hours in {clock.ElapsedMilliseconds} ms, {GameWorld.Failures} failures, {w.Objects.Count} objects");
        foreach(string line in WorldLog.Recent.Select(l=>l.Split('\n')[0]).Distinct().Take(80))Console.WriteLine("  "+line);
    }
}
