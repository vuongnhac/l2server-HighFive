using HighFiveWorld;

/// <summary>Ordinary monsters: one set of them for everyone, with the scripts that move them run once.</summary>
internal static partial class WorldPortChecks
{
    static bool Beastly(int id)=>Zone.Types[id].Kind is "Monster" or "RaidBoss" or "GrandBoss" or "Chest" or "FriendlyMob" or "Guard";
    /// <summary>A spawned unit of this species that players may reach in the open world.</summary>
    static Npc Wild(TestWorld t,int id)=>t.Npcs(id).FirstOrDefault(n=>n.InstanceId==0&&!n.isDead())??throw new InvalidDataException("no "+id+" in the field");
    static void Meet(TestWorld t,params Seat[] all){t.Run(500);foreach(var s in all)s.Turn();}
    static void Fields()
    {
        Add("Fields","two characters meet the same ordinary monster, share its wounds and its one corpse, and it comes back",()=>
        {
            var t=new TestWorld();var imp=Wild(t,20004);var a=new Seat(t,"Anna",9,imp);var b=new Seat(t,"Bert",9,imp);Meet(t,a,b);
            Check(a.World.Visible.ContainsKey(imp)&&b.World.Visible.ContainsKey(imp),"both see it");
            foreach(var s in new[]{a,b})Check(!s.Game.OwnField.Any(m=>Beastly(m.T.Id)),"nobody has monsters of their own: "+string.Join(',',s.Game.OwnField.Where(m=>Beastly(m.T.Id)).Select(m=>m.T.Id).Take(5)));
            a.Game.Actor.P.Stages[265]=1;long shackles=0;int deaths=0;var home=imp.Point!;long before=a.Game.Actor.P.Xp,other=b.Game.Actor.P.Xp;
            t.W.Activate();imp.reduceCurrentHp(3,b.World,null);double left=imp.getCurrentHp();Check(left<imp.getMaxHp(),"wounded once");
            a.Packets.Clear();b.Packets.Clear();Check(Seat.Fight(t,[a],imp,()=>imp.isDead(),200),"dies");Meet(t,a,b);
            foreach(var s in new[]{a,b})Same(1,s.Packets.Count(p=>p[0]==0&&BitConverter.ToInt32(p,1)==imp.getObjectId()),"one death for each onlooker");
            Check(a.Game.Actor.P.Xp>before,"experience for the killer");Check(b.Game.Actor.P.Xp>=other,"and none taken from the helper");
            // Half of them carry shackles, so a dozen without any would mean the quest never hears of them.
            for(int i=0;i<40&&shackles==0;i++)
            {
                if(t.Until(()=>t.Npcs(20004).Any(n=>!n.isDead()),200_000,1000)){var next=Wild(t,20004);t.W.Activate();a.Walk(next);next.reduceCurrentHp(1e6,a.World,null);deaths++;Meet(t,a);}
                shackles=a.Game.Actor.P.Bag.GetValueOrDefault(1368);
            }
            Check(shackles is 1,$"quest item after {deaths} imps: {shackles}");Same(0L,b.Game.Actor.P.Bag.GetValueOrDefault(1368),"not for someone without the quest");
            Check(t.Until(()=>home.getLastSpawn() is {} n&&n.Present&&!n.isDead(),400_000,1000),"respawns");
        });
        Add("Fields","the tutorial gremlin leaves its blue gemstone at once",()=>
        {
            var t=new TestWorld();var gremlin=Wild(t,18342);var a=new Seat(t,"Newt",1,gremlin);Meet(t,a);
            // The guide has explained the lesson.
            a.Game.Actor.getQuestState("Q00255_Tutorial")!.setMemoStateEx(1,0);
            t.W.Activate();gremlin.reduceCurrentHp(1e6,a.World,null);Check(gremlin.isDead(),"dies");t.Run(100,50);a.Turn();
            Check(a.Game.Actor.P.Bag.GetValueOrDefault(6353)>0||t.W.Objects.Values.OfType<DroppedItem>().Any(d=>d.getId()==6353),"gemstone within a tenth of a second");
        });
        Add("Fields","a new level is celebrated once, before everybody's eyes",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Lev",5,Giran);var b=new Seat(t,"Wit",5,Giran);Meet(t,a,b);a.Packets.Clear();b.Packets.Clear();
            int Shown(Seat s)=>s.Packets.Count(p=>p[0]==(byte)ServerPackets.SOCIAL_ACTION&&BitConverter.ToInt32(p,1)==a.World.ObjectId&&BitConverter.ToInt32(p,5)==2122);
            a.World.setCurrentCp(0);t.W.Activate();a.World.addExpAndSp(Realm.Data.ExpForLevel(6)-a.Game.Actor.P.Xp+1,0);for(int i=0;i<6;i++)Meet(t,a,b);
            Same(6,a.World.getLevel(),"level");Same((1,1),(Shown(a),Shown(b)),"shown to both");
            Check(a.Packets.Any(p=>p[0]==(byte)ServerPackets.SYSTEM_MESSAGE&&BitConverter.ToInt32(p,1)==(int)SystemMessageId.YOUR_LEVEL_HAS_INCREASED),"message");Check(a.World.getCurrentCp()>=a.World.getMaxCp()-1,"combat points filled");
        });
        Add("Fields","whoever has a fixed place in the data stands exactly there",()=>
        {
            var t=new TestWorld();var there=t.W.Objects.Values.OfType<Npc>().Where(n=>n.InstanceId==0&&n.Point!=null).Select(n=>(n.getId(),n.Point!.getX(),n.Point.getY(),n.Point.getZ(),n.X,n.Y,n.Z)).ToArray();
            var common=t.W.StaticSpawns;var own=Zone.Cells.Values.SelectMany(c=>c).Where(s=>!common.Contains(s.Id)).ToArray();
            var stand=there.Select(n=>(Id:n.Item1,X:n.Item2,Y:n.Item3,Z:n.Item4)).Concat(own.Select(s=>(Id:s.Type.Id,s.X,s.Y,s.Z))).ToLookup(n=>n);
            var lost=new List<string>();var wanted=new Dictionary<(int Id,int X,int Y,int Z),int>();
            foreach(string file in Directory.GetFiles(Path.Combine(AppContext.BaseDirectory,"Data","spawns"),"*.xml",SearchOption.AllDirectories).Where(f=>!f.Contains("custom")))
            foreach(var area in System.Xml.Linq.XElement.Load(file).Elements("spawn").Where(e=>(string?)e.Attribute("name")!="FakePlayers"&&(string?)e.Attribute("spawnByDefault")!="false"))
            foreach(var e in area.Elements("npc").Where(e=>e.Attribute("x")!=null&&((int?)e.Attribute("count")??1)==1))
            {
                var at=(Id:(int)e.Attribute("id")!,X:(int)e.Attribute("x")!,Y:(int)e.Attribute("y")!,Z:(int)e.Attribute("z")!);
                wanted[at]=wanted.GetValueOrDefault(at)+1;
            }
            foreach(var (at,n) in wanted)if(stand[at].Count()!=n)lost.Add($"{at} x{stand[at].Count()} for {n}");
            var strayed=there.Where(n=>Zone.Types[n.Item1].Kind is not("Monster" or "RaidBoss" or "GrandBoss" or "Chest")&&(n.Item2,n.Item3,n.Item4)!=(n.X,n.Y,n.Z)).ToArray();
            Check(wanted.Count>5000&&lost.Count==0,$"{lost.Count} of {wanted.Count}: "+string.Join("; ",lost.Take(25)));
            Check(strayed.Length==0,$"{strayed.Length} stand elsewhere: "+string.Join("; ",strayed.Take(15)));
        });
        Add("Fields","no monster is shown twice or lost anywhere in the world",()=>
        {
            var t=new TestWorld();var ids=t.W.StaticSpawns;var a=new Seat(t,"Gil",80,Giran);int places=0,seen=0;
            foreach(var n in t.W.Objects.Values.OfType<Npc>().Where(n=>n.InstanceId==0&&n.Present&&Beastly(n.getId())).GroupBy(n=>(n.getX()>>14,n.getY()>>14)).Select(g=>g.First()).ToArray())
            {
                a.Walk(n);t.Run(250);places++;var own=a.Game.OwnField.Where(m=>Beastly(m.T.Id)).ToArray();
                Check(own.Length==0,$"own monsters at {n.getX()},{n.getY()}: {string.Join(',',own.Select(m=>m.T.Id).Distinct().Take(8))}");
                seen+=a.World.Visible.Keys.OfType<Npc>().Count();
            }
            Check(places>100&&seen>places,$"{places} places, {seen} units");
        });
        Add("Fields","a script everybody shares hears of a blow once",()=>
        {
            var t=new TestWorld();var shaman=t.Npcs(21258).FirstOrDefault()??Put(t,21258,Field);var a=new Seat(t,"Ina",80,shaman);Meet(t,a);
            int tigers=t.Npcs(21259).Count;Check(Seat.Fight(t,[a],shaman,()=>!shaman.Present,40),"changes shape");Meet(t,a);
            Same(tigers+1,t.Npcs(21259).Count,"tigers");Check(!a.Game.OwnField.Any(m=>m.T.Id==21259),"and no private one");
        });
        Add("Fields","raid bosses stand once, whoever comes to look",()=>
        {
            var t=new TestWorld();
            foreach(int id in new[]{29001,29006,29014})
            {
                Same(1,t.Npcs(id).Count,"boss "+id);var boss=t.Npc(id);var a=new Seat(t,"Ola"+id,80,boss);var b=new Seat(t,"Pia"+id,80,boss);
                for(int i=0;i<8;i++)Meet(t,a,b);
                Check(a.World.Visible.ContainsKey(boss)&&b.World.Visible.ContainsKey(boss),"both see "+id);
                Check(!a.Game.OwnField.Concat(b.Game.OwnField).Any(m=>m.T.Id==id),"no private "+id);Same(1,t.Npcs(id).Count,"still one "+id);a.Quit();b.Quit();
            }
        });
        Add("Fields","night creatures take over from those of the day and leave again",()=>
        {
            // A game day lasts four hours, and night is its first quarter.
            long day=4*3600_000,at=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            TestWorld t=new(null,null,DateTimeOffset.FromUnixTimeMilliseconds(at));t.W.Activate();
            var spawns=SpawnData.getInstance().getSpawns().SelectMany(s=>s.getGroups()).ToArray();
            int Out(bool phase)=>spawns.Where(g=>g.Phase==phase).SelectMany(g=>g.getSpawns()).SelectMany(s=>s.getSpawnedNpcs()).Count(n=>n.Present);
            bool Night()=>GameTimeTaskManager.getInstance().isNight();
            for(int turn=0;turn<2;turn++)
            {
                bool now=Night();Check(Out(now)>0,$"those of the {(now?"night":"day")} are out");Same(0,Out(!now),"the others are not");
                Check(t.Until(()=>Night()!=now,day,60_000),"time passes");t.Run(3_000);t.W.Activate();
                Same(0,Out(now),"gone");Check(Out(!now)>0,"replaced");
            }
        });
        Add("Fields","the plasma collector works on creatures everybody sees",()=>
        {
            var t=new TestWorld();var a=new Seat(t,"Rune",80,Giran);a.Game.Actor.P.Grant(15487,1);var item=a.Game.Actor.P.Bag.Any(15487)!;
            Check(t.W.Scripts.ContainsKey("Maguen"),"shared script");a.Packets.Clear();a.Send(ClientPackets.USE_ITEM,item.Oid,0);t.Run(250);a.Turn();
            Check(a.Packets.Any(p=>p[0]==72&&BitConverter.ToInt32(p,9)==9060),"the machine is used in the shared world");
        });
        Add("CastleDungeon","only a party of the castle's clan enters, three leaders follow each other, and the way is shut for four hours",()=>
        {
            var t=TestWorld.With(typeof(CastleDungeon));var warden=t.Npc(36403);var a=t.Join("Lord",80,warden);var b=t.Join("Aide",80,warden);a.Toughness=b.Toughness=1_000_000;
            var script=t.Script<CastleDungeon>();string? Talk(TestSession s){t.W.Activate();return script.onTalk(warden,s.World);}
            Same("36403-01.html",Talk(a),"alone");TestWorld.Party(a,b);Same("36403-02.html",Talk(a),"strangers");
            Lord(t,a,1);Same("36403-05.html",Talk(a),"a lord whose forts have not settled their allegiance");
            foreach(int f in new[]{101,102})FortManager.getInstance().getFortById(f)!.setFortState(1,0);
            Same("36403-02.html",Talk(a),"a stranger in the party");TestWorld.Party(a);
            Check(Talk(a)==null&&a.World.getWorldInstance()?.getTemplateId()==13,"enters");var w=a.World.getWorldInstance()!;
            int[][] leaders=[[25546,25549,25552],[25553,25554,25557,25560],[25563,25566,25569]];
            foreach(var row in leaders)
            {
                bool Here(Npc n)=>n.InstanceId==w.getId()&&row.Contains(n.getId())&&n.Present&&!n.isDead();
                t.Run(110_000);Check(!t.W.Objects.Values.OfType<Npc>().Any(Here),"two minutes of quiet");t.Run(12_000);
                var boss=t.W.Objects.Values.OfType<Npc>().Single(Here);Kill(t,boss,a);
            }
            Check(InstanceManager.getInstance().getInstanceTime(a.World,13)-GameWorld.Millis is >13_000_000 and <=14_400_000,"four hours from entering");
            t.Run(6*60_000);Check(InstanceManager.getInstance().getInstance(w.getId())==null,"the dungeon closes");Same(0,a.World.getInstanceId(),"back outside");Same("36403-03.html",Talk(a),"too early to return");
        });
    }
}
