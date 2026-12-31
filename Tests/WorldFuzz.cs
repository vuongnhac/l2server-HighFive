using HighFiveWorld;
using System.Text.RegularExpressions;

/// <summary>
/// Calls every registered callback and every event name of each shared script on live units.
/// It proves that nothing throws, not that the outcome is right; behaviour is checked in WorldPortChecks.
/// </summary>
internal static class WorldFuzz
{
    /// <summary>Calls the sweep makes without the surroundings the script needs. Java fails on them the same way, and the world only logs it.</summary>
    static readonly (string Script,string Where,string Why)[] OutOfPlace=
    [
        ("MercenaryCaptain","event strider","the page always adds a number"),
        ("CastleChamberlain","event HP","the page always adds a level"),("CastleChamberlain","event MP","the page always adds a level"),
        ("CastleChamberlain","event XP","the page always adds a level"),("CastleChamberlain","event TP","the page always adds a level"),
        ("CastleChamberlain","event BF","the page always adds a skill"),
        ("CastleAmbassador","","an envoy outside its fortress has no castle"),
        ("ScarletVanHalisha","","lives only inside the tomb"),
        ("FourSepulchers","","chest opened outside a sepulcher"),
        ("Beleth","after event SPAWN","a step of the cinematic without the steps before it"),
    ];
    internal static int Run(int part,int parts,bool print)
    {
        int failures=0,calls=0,index=0,expected=0;
        foreach(var type in GameWorld.ScriptTypes)
        {
            if(index++%parts!=part)continue;
            var problems=new Dictionary<string,string>();
            TestWorld t;
            try{t=TestWorld.With(type);}
            catch(Exception e){Console.WriteLine($"{type.Name} START {Brief(e)}");failures++;continue;}
            GameWorld.Strict=true;
            var script=t.W.Scripts.Values.First(s=>s.GetType()==type);
            var hooks=t.W.Events.Of(script).ToArray();
            string file=Directory.EnumerateFiles("Ports",type.Name+".cs",SearchOption.AllDirectories).FirstOrDefault()??"";
            var events=File.Exists(file)?Regex.Matches(File.ReadAllText(file),"case \"([^\"]+)\"|equals\\(\"([^\"]+)\"\\)|startsWith\\(\"([^\"]+)\"\\)|@event == \"([^\"]+)\"").Select(m=>m.Groups.Cast<Group>().Skip(1).First(g=>g.Success).Value).Distinct().ToArray():[];
            var at=new HighFiveWorld.Location(83400,148600,-3400);
            var team=new List<TestSession>();
            for(int i=0;i<4;i++)
            {
                var s=t.Join("Fuzz"+i,85,at,new[]{0,10,18,53}[i]);s.Toughness=5_000_000;s.Hp=s.MaxHp;s.Attack=3000;
                foreach(int item in new[]{57,5575,8784})s.Q.P.Bag[item]=1_000_000;
                team.Add(s);
            }
            TestWorld.Party([..team]);
            var p=team[0].World;
            void Try(string what,Action run)
            {
                calls++;
                try{t.W.Activate();run();}
                catch(Exception e){var x=e is System.Reflection.TargetInvocationException?e.InnerException!:e;problems.TryAdd(Brief(x),what);}
            }
            Npc Unit(int id)
            {
                var n=t.Npcs(id).FirstOrDefault(n=>!n.isDead());
                if(n!=null&&n.InstanceId==0){foreach(var s in team)s.World.setXYZ(n.X+20,n.Y,n.Z);return n;}
                return WorldScript.addSpawn(id,p.getLocation(),false,0,false,p.InstanceId)!;
            }
            foreach(var (hook,id) in hooks)
            {
                if(hook is Hook.ENTER_ZONE or Hook.EXIT_ZONE)
                {
                    if(ZoneManager.getInstance().getZoneById(id) is {} z)Try(hook+" "+id,()=>{if(hook==Hook.ENTER_ZONE)script.onEnterZone(p,z);else script.onExitZone(p,z);});
                    continue;
                }
                if(!Zone.Types.ContainsKey(id)){problems.TryAdd($"unknown npc {id}",hook.ToString());continue;}
                Npc? n=null;
                Try("SPAWN "+id,()=>n=Unit(id));
                if(n==null)continue;
                var skill=SkillData.getInstance().getSkill(1177,1)!;
                Try(hook+" "+id,()=>
                {
                    switch(hook)
                    {
                        case Hook.START or Hook.TALK:script.notifyTalk(n,p);break;
                        case Hook.FIRST_TALK:script.notifyFirstTalk(n,p);break;
                        case Hook.KILL:n.reduceCurrentHp(n.getMaxHp()*2.0,p,null);if(!n.isDead())script.onKill(n,p,false);break;
                        case Hook.ATTACK:script.onAttack(n,p,100,false,null);if(!n.Removed)script.onAttack(n,p,100,false,skill);break;
                        case Hook.SPAWN:script.onSpawn(n);break;
                        case Hook.SKILL_SEE:script.onSkillSee(n,p,skill,[n],false);break;
                        case Hook.SPELL_FINISHED:foreach(var s in n.getAllSkills().DefaultIfEmpty(skill))if(!n.Removed)script.onSpellFinished(n,p,s);break;
                        case Hook.FACTION_CALL:script.onFactionCall(n,n,p,false);break;
                        case Hook.AGGRO_RANGE_ENTER:script.onAggroRangeEnter(n,p,false);break;
                        case Hook.CREATURE_SEE:script.onCreatureSee(n,p);break;
                        case Hook.MOVE_FINISHED:script.onMoveFinished(n);break;
                        case Hook.NODE_ARRIVED:script.onNodeArrived(n);break;
                        case Hook.ROUTE_FINISHED:script.onRouteFinished(n);break;
                        case Hook.NPC_HATE:script.onNpcHate(n,p,false);break;
                        case Hook.TELEPORT:script.onTeleport(n);break;
                    }
                });
                Try("after "+hook+" "+id,()=>t.Run(1000,500));
            }
            var talkers=hooks.Where(h=>h.Hook is Hook.TALK or Hook.FIRST_TALK or Hook.START).Select(h=>h.Id).Distinct().Take(3).ToArray();
            foreach(string e in events)
            {
                foreach(int id in talkers)Try($"event {e} at {id}",()=>script.notifyEvent(e,Unit(id),p));
                Try("after event "+e,()=>t.Run(500,500));
            }
            Try("one hour later",()=>t.Run(3_600_000,20000));
            foreach(var s in team)Try("leave",()=>t.W.Leave(s.World));
            Try("empty",()=>t.Run(60000,5000));
            foreach(var (text,where) in problems.ToArray())if(OutOfPlace.Any(o=>o.Script==type.Name&&where.StartsWith(o.Where))){expected++;problems.Remove(text);}
            foreach(var (text,where) in problems)Console.WriteLine($"{type.Name} [{where}] {text}");
            failures+=problems.Count;
        }
        if(print)Console.WriteLine($"{(failures==0?"PASS":"FOUND "+failures)} {calls} calls, {expected} out of place");
        return failures;
    }
    static string Brief(Exception e)=>$"{e.GetType().Name}: {e.Message.Split('\n')[0]} "+string.Join(" < ",(e.StackTrace??"").Split('\n').Where(l=>!l.Contains("at System.")).Take(4).Select(l=>Regex.Replace(l.Trim(),@"^at (?:HighFiveWorld\.)?|\(.*?\)(?= in|$)| in .*[\\/]","" ).Replace(".cs:line ",":")));
}
