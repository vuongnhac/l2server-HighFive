using HighFiveWorld;
using System.Text.Json;

/// <summary>
/// Behaviour of the scripts that share one world, each checked against the numbers in its Java source.
/// `world-test shard shards` runs a part, so that several processes can share the work.
/// </summary>
internal static partial class WorldPortChecks
{
    sealed record Case(string Script,string What,Action Run);
    static readonly List<Case> cases=[];
    static void Add(string script,string what,Action run)=>cases.Add(new(script,what,run));

    internal static int Run(int part,int parts,string only="")
    {
        Bosses();Terrains();Fields();Dungeons();Areas();Services();Bridge();Items();Clans();Sieges();SkillWork();Pets();Parties();Ships();Olympics();Pages();Admins();Extra();Casts();Effects();OutlawRules();RewardRules();Knobs();Switches();Features();Stories();Frost();Depths();Caverns();Residences();Tunings();Limits();Wars();Omens();Waters();Rifts();HallWars();Games();Pits();Hired();Customs();Feasts();Orders();Backstage();Keeping();Skirmishes();Impostors();RealLands();
        // The places of these checks are made up: open ground, unless a check brings its own or takes the real files (RealLand).
        GeoEngine.Usual="no-geodata";GeoEngine.Use(null);
        int failures=0,index=0;
        foreach(var c in cases)
        {
            if(index++%parts!=part||only!=""&&!only.Split(',').Contains(c.Script))continue;
            try{c.Run();Console.WriteLine($"PASS {c.Script}: {c.What}");}
            catch(Exception e)
            {
                failures++;
                var x=e;while(x is System.Reflection.TargetInvocationException or AggregateException or TypeInitializationException&&x.InnerException!=null)x=x.InnerException;
                Console.WriteLine($"FAIL {c.Script}: {c.What}\n     {x.GetType().Name}: {x.Message}\n     "+string.Join("\n     ",(x.StackTrace??"").Split('\n').Take(6).Select(l=>l.Trim())));
            }
        }
        if(failures>0)Console.WriteLine($"{failures} failed");
        return failures;
    }
    static void Check(bool ok,string what){if(!ok)throw new InvalidDataException(what);}
    static void Same<T>(T expected,T actual,string what)=>Check(EqualityComparer<T>.Default.Equals(expected,actual),$"{what}: expected {expected}, got {actual}");
    static HighFiveWorld.Location At(int x,int y,int z)=>new(x,y,z);
    /// <summary>What a restart keeps: the save goes through the same JSON as on disk.</summary>
    static WorldSave Saved(TestWorld t)
    {
        t.W.Activate();t.W.Close();
        return JsonSerializer.Deserialize<WorldSave>(JsonSerializer.Serialize(t.W.Save))!;
    }
    static TestWorld Restart(TestWorld t,params Type[] scripts)
    {
        var save=Saved(t);
        return new(scripts.Contains,save,DateTimeOffset.FromUnixTimeMilliseconds(GameWorld.Millis));
    }
    static void Hit(TestWorld t,Npc n,TestSession s,double damage,Skill? skill=null){t.W.Activate();n.reduceCurrentHp(damage,s.World,skill);}
    /// <summary>Kills and lets the script hear of it, which takes a while unless it asked for less.</summary>
    static void Kill(TestWorld t,Npc n,TestSession s,bool wait=true)
    {
        t.W.Activate();n.setInvul(false);
        n.reduceCurrentHp(n.getCurrentHp()+n.getMaxHp(),s.World,null);
        Check(n.isDead(),$"{n.getId()} did not die");
        if(wait)t.Run(Math.Max(1,n.KillDelay));
    }
    /// <summary>Speaks to a unit the way the client does: the event returns a page or acts.</summary>
    static string? Ask(TestWorld t,string e,Npc? n,TestSession s,WorldScript? script=null)
    {
        t.W.Activate();s.Page="";
        script??=Sole(t);
        script.notifyEvent(e,n!,s.World);return s.Page;
    }
    static WorldScript Sole(TestWorld t)=>t.W.Scripts.Values.Single(s=>s is not SubClassSkills);
    static TestSession[] Squad(TestWorld t,int count,int level,IPositionable at)
    {
        var all=Enumerable.Range(0,count).Select(i=>t.Join("Member"+i,level,at)).ToArray();
        foreach(var s in all){s.Toughness=900_000_000;s.Hp=s.MaxHp;}
        return all;
    }
    static void Leagues(TestSession[] all){Channel([..all.Chunk(9).Select(p=>TestWorld.Party(p))]);}
    static WorldInstance Inside(TestSession s){var w=s.World.getWorldInstance();Check(w!=null,s.Q.Name+" is not in an instance");return w!;}
    static Npc[] Living(WorldInstance w,params int[] ids)=>[..w.getNpcs().Where(n=>!n.isDead()&&n.Present&&(ids.Length==0||ids.Contains(n.getId())))];
    /// <summary>Kills every living unit of the given kinds at once.</summary>
    static int Clear(TestWorld t,WorldInstance w,TestSession s,params int[] ids)
    {
        var all=Living(w,ids);foreach(var n in all)Kill(t,n,s,false);
        t.Run(5_100);return all.Length;
    }
    static void Talk(TestWorld t,Npc n,TestSession s,WorldScript? script=null){t.W.Activate();s.Page="";(script??Sole(t)).notifyTalk(n,s.World);}
    static int Boss(TestWorld t,int id){t.W.Activate();return GrandBossManager.getInstance().getStatus(id);}
    static bool Near(WorldObject o,int x,int y,int range=200)=>Math.Abs(o.getX()-x)<=range&&Math.Abs(o.getY()-y)<=range;
    static long Bag(TestSession s,int item)=>s.Q.P.Bag.GetValueOrDefault(item);
    static HighFiveQuests.CommandChannel Channel(params HighFiveQuests.Party[] parties){var c=new HighFiveQuests.CommandChannel();foreach(var p in parties)c.Join(p);return c;}
    static bool Told(TestSession s,ServerPackets op)=>s.Q.Outbox.Any(p=>p.Length>0&&p[0]==(byte)op);
    static int Drops(TestWorld t,int item)=>t.W.Objects.Values.OfType<DroppedItem>().Count(d=>d.Present&&d.getId()==item);
}
