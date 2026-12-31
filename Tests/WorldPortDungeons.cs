using HighFiveWorld;

internal static partial class WorldPortChecks
{
    static void Suffering(Type type,int quest,int template)
    {
        var t=TestWorld.With(type);var mouth=t.Npc(32537);var all=Squad(t,3,80,mouth);var a=all[0];
        Talk(t,mouth,a);Same(0,a.World.InstanceId,"no party");
        TestWorld.Party(all);Talk(t,mouth,a);Same(0,a.World.InstanceId,"no quest");
        foreach(var s in all)s.Q.P.Stages[quest]=1;
        Talk(t,mouth,all[1]);Same(0,all[1].World.InstanceId,"only the leader");
        Talk(t,mouth,a);var w=Inside(a);Check(all.All(s=>s.World.InstanceId==w.getId()),"the party enters");Same(template,w.getTemplateId(),"template");
        int[] pack=[22509,22510,22511,22512,22513,22514,22515,18704];
        for(int room=1;room<=5;room++)
        {
            Same(room,w.getStatus(),"room "+room);Same(1,Living(w,18704).Length,"one tumor");
            Clear(t,w,a,[..pack.Where(i=>i!=18704)]);Same(room,w.getStatus(),"the tumor holds the room");
            Clear(t,w,a,18704);Same(room,w.getNpcs(32531).Count,"dead tumors");
        }
        var k=w.getNpc(25665)!;var l=w.getNpc(25666)!;foreach(var s in all)s.World.setXYZ(k.getX()+80,k.getY(),k.getZ());
        Check(t.W.Save.Reenter.Count==0,"no penalty before the twins are touched");
        Hit(t,k,a,100);Check(InstanceManager.getInstance().getInstanceTime(a.World,template)>GameWorld.Millis+23*3600000L,"24 hour penalty");
        t.Run(5_000);Hit(t,k,a,k.getCurrentHp()+10);Check(k.isDead()&&!l.isDead(),"one twin falls");
        t.Run(20_500);Check(!k.isDead(),"and is called back after 20 seconds");Check(l.isInvul(),"while the other cannot be hurt");
        // The distance check every ten seconds ends that protection early when both stand together, as in Java.
        for(int i=0;i<7;i++){Hit(t,l,a,10);t.Run(10_000);}Check(!l.isInvul(),"later it can");
        Check(Living(w,22509,22510,22511,22512,22513).Length>0,"guards of the twins");
        l.setXYZ(l.getX()+900,l.getY(),l.getZ());t.Run(10_500,250);
        if(!LocationUtil.checkIfInRange(500,k,l,false))Check(k.isInvul()&&l.isInvul(),"apart they are safe");
        l.setXYZ(k.getX()+60,k.getY(),k.getZ());t.Until(()=>!k.isInvul()&&!l.isInvul(),12_000);
        Hit(t,k,a,k.getCurrentHp()+10);Hit(t,l,all[1],l.getCurrentHp()+10);t.Run(5_100);
        Check(k.isDead()&&l.isDead(),"both dead");Same(7,w.getStatus(),"finished");Same(1,w.getNpcs(32530).Count,"Tepios");
        Same(13777,w.getParameters().getInt("tag"),"best time prize");
        t.Run(5*60_000+2000,1000);Check(all.All(s=>s.World.InstanceId==0),"closed after five minutes");
        Talk(t,mouth,a);Same(0,a.World.InstanceId,"penalty");
        var u=Restart(t,type);u.W.Activate();Same(3,u.W.Save.Reenter.Values.Sum(v=>v.Count),"penalties survive a restart");
    }
    static void Dungeons()
    {
        Add("HallOfSufferingAttack","five rooms, twins, resurrection, prize, penalty",()=>Suffering(typeof(HallOfSufferingAttack),694,115));
        Add("HallOfSufferingDefence","five rooms, twins, resurrection, prize, penalty",()=>Suffering(typeof(HallOfSufferingDefence),695,116));
        Add("HallOfErosionAttack","channel, tumors, revival, coffins, Cohemenes, twice in a row",()=>
        {
            var t=TestWorld.With(typeof(HallOfErosionAttack));
            for(int run=1;run<=2;run++)
            {
                var mouth=t.Npc(32537);var all=Squad(t,18,80,mouth);var a=all[0];
                foreach(var s in all[1..])s.Q.P.Stages[696]=1;Leagues(all);
                Talk(t,mouth,a);Same(0,a.World.InstanceId,"quest of everybody");a.Q.P.Stages[696]=1;
                Talk(t,mouth,all[9]);Same(0,all[9].World.InstanceId,"only the channel leader");
                Talk(t,mouth,a);var w=Inside(a);Check(all.All(s=>s.World.InstanceId==w.getId()),"18 inside");
                var tumors=Living(w,18708);Check(tumors.Length>=4,"tumors "+tumors.Length);int drops=Drops(t,13797);
                Kill(t,tumors[0],a);Same(1,w.getNpcs(32535).Count,"a dead tumor");Check(Drops(t,13797)>drops,"tumor stones");
                a.Q.P.Grant(13797,1);Ask(t,"warp",w.getNpcs(32535)[0],a);Same(0L,Bag(a,13797),"the crack costs a stone");
                Check(a.World.calculateDistance2D(w.getNpcs(32535)[0])<300,"through the crack");
                t.Run(21_000);Same(4,Living(w,18710).Length,"coffins after 20 seconds in run "+run);
                t.Run(165_000);Same(tumors.Length,Living(w,18708).Length,"revived after three minutes in run "+run);
                Clear(t,w,a,18708);var c=Living(w,25634);Same(1,c.Length,"Cohemenes comes");
                Hit(t,c[0],a,10);Check(InstanceManager.getInstance().getInstanceTime(a.World,119)>GameWorld.Millis,"penalty");
                int kills=t.W.Infinity.getCurrentStage();
                Kill(t,c[0],a);Same("1",a.World.getQuestState("Q00696_ConquerTheHallOfErosion")?.get("cohemenes"),"quest mark");
                t.Run(301_000,1000);Check(all.All(s=>s.World.InstanceId==0),"closed");foreach(var s in all)t.W.Leave(s.World);
            }
        });
        Add("HallOfErosionDefence","dead tumors, coffins, revival, soul wagon, success and failure, twice",()=>
        {
            var t=TestWorld.With(typeof(HallOfErosionDefence));
            for(int run=1;run<=2;run++)
            {
                var mouth=t.Npc(32537);var all=Squad(t,18,80,mouth);var a=all[0];foreach(var s in all)s.Q.P.Stages[697]=1;Leagues(all);
                Talk(t,mouth,a);var w=Inside(a);Same(120,w.getTemplateId(),"template");
                int dead=w.getNpcs(32535).Count;Check(dead>0,"dead tumors");t.Run(1_500);Check(Living(w,18709).Length>=4,"coffins");
                Check(Living(w,32541).Length>0,"seed of life");
                t.Run(180_000,500);int live=Living(w,18708).Length;Check(live>0,"tumors revive after three minutes in run "+run);
                foreach(var n in Living(w,18708).Take(4))Kill(t,n,a);Same(live>=4?1:0,Living(w,25636).Length,"soul wagon after the fourth");
                if(run==1)
                {
                    t.Run(20*60_000,1000);Check(a.World.getQuestState("Q00697_DefendTheHallOfErosion")?.getInt("defenceDone")==1,"held for 20 minutes");
                }
                else
                {
                    var seed=Living(w,32541)[0];seed.setInvul(false);t.W.Activate();seed.doDie(Living(w,18708,18709,22516,22520,22522,22524).FirstOrDefault()??w.getNpcs().First(n=>n!=seed));
                    t.Run(1000);Check(a.World.getQuestState("Q00697_DefendTheHallOfErosion")?.getInt("defenceDone")!=1&&Living(w).Length==0,"a fallen seed loses the hall");
                }
                t.Run(301_000,1000);Check(all.All(s=>s.World.InstanceId==0),"closed");foreach(var s in all)t.W.Leave(s.World);
            }
        });
        Add("HeartInfinityAttack","opening, tumors, hounds, Ekimus, twice in a row",()=>
        {
            var t=TestWorld.With(typeof(HeartInfinityAttack));
            for(int run=1;run<=2;run++)
            {
                var gaze=t.Npc(32539);var all=Squad(t,18,80,gaze);var a=all[0];Leagues(all);
                Talk(t,gaze,a);var w=Inside(a);Same(121,w.getTemplateId(),"template");
                var gate=w.getNpc(32536)!;foreach(var s in all)s.World.setXYZ(gate.getX(),gate.getY(),gate.getZ());
                Ask(t,"warpechmus",gate,a);Check(Near(a.World,-179548,209584,300),"moved in");
                Check(w.getNpc(29150)==null,"not yet");t.Run(83_500);var boss=w.getNpc(29150);Check(boss!=null,"Ekimus after the film in run "+run);
                var tumors=Living(w,18708);Check(tumors.Length>=6&&tumors.All(n=>n.getCurrentHp()<=n.getMaxHp()*.51),"tumors at half life");
                Check(w.getDoor(14240102)!.isOpen(),"door");var hounds=Living(w,29151);Same(2,hounds.Length,"hounds");
                Hit(t,boss!,a,100);Check(hounds.All(h=>h.isAttackingNow()||h.getTarget()!=null||h.asAttackable()!.getMostHated()!=null),"hounds join");
                Clear(t,w,a,18708);Check(hounds.All(h=>h.isInvul()),"cut off from the tumors");
                t.Run(181_000,500);Check(Living(w,18708).Length>=tumors.Length,"tumors revive in run "+run);Check(hounds.All(h=>!h.isInvul()),"hounds under control again");
                Kill(t,boss!,a);Same(0,Living(w).Length,"cleared");
                t.Run(301_000,1000);Check(all.All(s=>s.World.InstanceId==0),"closed");foreach(var s in all)t.W.Leave(s.World);
            }
            var last=Squad(t,18,80,t.Npc(32539));Leagues(last);Talk(t,t.Npc(32539),last[0]);var x=Inside(last[0]);
            var door=x.getNpc(32536)!;Ask(t,"warpechmus",door,last[0]);t.Run(83_000);t.Run(26*60_000,1000);Same(0,Living(x).Length,"25 minutes without a kill lose the heart");
        });
        Add("HeartInfinityDefence","start, coffins, tumors, wagons, 30 minutes held, twice",()=>
        {
            var t=TestWorld.With(typeof(HeartInfinityDefence));
            for(int run=1;run<=2;run++)
            {
                var gaze=t.Npc(32539);var all=Squad(t,18,80,gaze);var a=all[0];foreach(var s in all)s.Q.P.Stages[697]=1;Leagues(all);
                Talk(t,gaze,a);var w=Inside(a);Same(122,w.getTemplateId(),"template");
                t.Run(20_500);Same(1,w.getNpcs(29161).Count,"sleeping Ekimus");int dead=w.getNpcs(32535).Count;Check(dead>0,"dead tumors");Check(w.getDoor(14240102)!.isOpen(),"door");
                t.Run(61_000);Check(Living(w,18709).Length>=dead,"coffins");Check(Living(w,22523).Length>=1,"wagons");
                t.Run(121_000);var live=Living(w,18708);Check(live.Length>0,"tumors alive in run "+run);
                Kill(t,live[0],a);t.Run(181_000);Check(Living(w,18708).Length>=live.Length,"revived");
                t.Run(25*60_000,1000);Check(Living(w).Length==0,"over");
                t.Run(301_000,1000);Check(all.All(s=>s.World.InstanceId==0),"closed");foreach(var s in all)t.W.Leave(s.World);
            }
        });
        Add("SeedOfDestruction","36 players, stages by kills and devices, Tiat, state of the seed, penalty",()=>
        {
            var t=TestWorld.With(typeof(SeedOfDestruction));t.W.Activate();var gate=t.Npc(32526);
            var all=Squad(t,36,82,gate);var a=all[0];Leagues(all[..27]);Talk(t,gate,a);Same(0,a.World.InstanceId,"27 are too few");
            foreach(var s in all)s.Q.Group=null;Leagues(all);Talk(t,gate,all[9]);Same(0,all[9].World.InstanceId,"only the channel leader");
            Talk(t,gate,a);var w=Inside(a);Check(all.All(s=>s.World.InstanceId==w.getId()),"36 inside");Same(1,w.getStatus(),"entrance");
            foreach(var s in all)s.World.setInvul(true);
            var first=Living(w).Where(n=>n.isAttackable()).ToArray();
            var must=w.getParameters().getMap<bool>("npcList").keySet().ToArray();foreach(var n in must)Kill(t,n,a,false);t.Run(5_100);
            Same(2,w.getStatus(),"square");Check(w.getDoor(12240001)!.isOpen(),"entrance doors");
            var stone=Living(w,18776)[0];int before=Living(w).Length;Hit(t,stone,a,10);Same(4,w.getStatus(),"obelisk attacked");Check(Living(w).Length>before,"a second wave");
            Kill(t,stone,a);Same(5,w.getStatus(),"corridor");Check(w.getDoor(12240003)!.isOpen(),"square doors");
            var devices=Living(w,18777);Same(3,devices.Length,"three devices");foreach(var n in devices)Kill(t,n,a);Same(6,w.getStatus(),"fortress");
            Check(w.getDoor(12240027)!.isOpen(),"scout passage");var throne=Living(w,18778);Check(throne.Length>=2,"throne devices");
            foreach(var n in throne.Take(2))Kill(t,n,a);Same(7,w.getStatus(),"throne");Check(w.getDoor(12240031)!.isOpen(),"throne door");
            t.W.Activate();a.World.teleToLocation(At(-250900,211650,-11900),w);t.Run(1000);
            Check(w.getNpc(29163)==null,"film first");t.Run(56_000);var tiat=w.getNpc(29163);Check(tiat!=null,"Tiat");Same(4,Living(w,29162).Length,"four guards");
            var guard=Living(w,29162)[0];Kill(t,guard,a);Same(4,Living(w,29162).Length,"a fallen guard is replaced");
            Hit(t,tiat!,a,tiat!.getMaxHp()*.6);Hit(t,tiat,a,10);var portals=Living(w,18696);Check(portals.Length>0,"portals at half life");
            Hit(t,tiat,a,10);Same(portals.Length,Living(w,18696).Length,"only once");
            int crowd=Living(w).Length;t.Run(31_000);Check(Living(w).Length>crowd,"portals send troops");
            Kill(t,tiat,a);Same(8,w.getStatus(),"won");t.Run(1000);Same(0,Living(w).Length,"cleared");
            t.Run(301_000,1000);Check(all.All(s=>s.World.InstanceId==0),"closed after five minutes");
            t.W.Activate();Check(InstanceManager.getInstance().getInstanceTime(a.World,110)>GameWorld.Millis,"penalty until Wednesday or Saturday");
        });
        Add("UrbanArea","level and trust, natives, Amaskari called, key, tombstone",()=>
        {
            var t=TestWorld.With(typeof(UrbanArea));t.W.Activate();HellboundEngine.getInstance().setLevel(10);t.Run(6_000);var kanaf=t.Npc(32346);var all=Squad(t,3,80,kanaf);var a=all[0];
            HellboundEngine.getInstance().setLevel(9);Talk(t,kanaf,a);Same(0,a.World.InstanceId,"island below 10");
            HellboundEngine.getInstance().setLevel(10);Talk(t,kanaf,a);Same(0,a.World.InstanceId,"no party");
            TestWorld.Party(all);Talk(t,kanaf,a);var w=Inside(a);Check(all.All(s=>s.World.InstanceId==w.getId()),"party inside");Same(1,Living(w,22449).Length,"Amaskari");
            var native=Living(w,32358)[0];t.W.Activate();Same("32358-01.htm",t.Script<UrbanArea>().onFirstTalk(native,a.World),"chained");
            int trust=HellboundEngine.getInstance().getTrust();Ask(t,"break_chains",native,a);Check(HellboundEngine.getInstance().getTrust()>trust,"trust of the island");
            Same("32358-02.htm",t.Script<UrbanArea>().onFirstTalk(native,a.World),"free");t.Run(3_500);Check(!native.Present,"runs away");
            var guard=Living(w,22359)[0];var ama=Living(w,22449)[0];bool called=false;
            // One call in forty is heard and the dungeon lasts thirty minutes, so many calls are made before each wait.
            for(int i=0;i<8&&!called;i++){t.W.Activate();ama.setXYZ(guard.getX()+500,guard.getY(),guard.getZ());for(int k=0;k<100;k++){guard.setBusy(false);guard.setScriptValue(0);Hit(t,guard,a,1);guard.setCurrentHp(guard.getMaxHp());}t.Run(24_000,1000);if(ama.calculateDistance2D(guard)<450)ama.setXYZ(guard.getX()+500,guard.getY(),guard.getZ());t.Run(1_100,100);called=ama.calculateDistance2D(guard)<200;}
            Check(called,"Amaskari answers a call");
            var tomb=Living(w,32343)[0];foreach(var s in all)s.World.setXYZ(tomb.getX()+50,tomb.getY(),tomb.getZ());
            Talk(t,tomb,a);Check(a.World.InstanceId>0&&!tomb.isBusy(),"needs the key");a.Q.P.Grant(9714,1);Talk(t,tomb,a);Check(tomb.isBusy()&&Bag(a,9714)==0,"key used");
            a.Q.P.Grant(9714,1);Talk(t,tomb,a);Same(1L,Bag(a,9714),"only once");t.Run(301_000,1000);Check(all.All(s=>s.World.InstanceId==0),"closed");
        });
        Add("FourSepulchers","hour of entry, goblet quest, keys, doors, waves, boss, expulsion, second hour",()=>
        {
            var hour=new DateTimeOffset(2026,1,10,12,30,0,TimeSpan.Zero);
            var t=new TestWorld(x=>x==typeof(FourSepulchers),null,hour);var guide=t.Npc(31921);
            var all=Squad(t,4,78,guide);var a=all[0];
            void Enter(bool wanted,string why){foreach(var s in all)s.World.Place(guide.getX()+60,guide.getY(),guide.getZ());Ask(t,"ENTER",guide,a);Check(wanted==(a.World.getX()>181300&&a.World.getX()<182000&&Math.Abs(a.World.getY()+85587)<200),why);}
            foreach(var s in all)s.Q.P.Stages[620]=1;
            Enter(false,"no party");TestWorld.Party(all);Enter(false,"12:30 is not the hour");
            t.Run(26*60_000,1000);Enter(false,"no pass");foreach(var s in all)s.Q.P.Grant(7075,2);
            for(int run=1;run<=2;run++)
            {
                Enter(true,"entry before the full hour, run "+run);Same((long)run,Bag(a,7261),"used pass");
                foreach(var s in all[1..])s.World.Place(a.World.getX(),a.World.getY(),a.World.getZ());
                t.Until(()=>t.Npcs(31468).Count>0,6*60_000,1000);Same(1,t.Npcs(31468).Count,"mysterious chest, run "+run);
                t.W.Activate();var script=t.Script<FourSepulchers>();
                void Slay(){foreach(var n in t.W.Objects.Values.OfType<Npc>().Where(n=>n.Present&&!n.isDead()&&n.isAttackable()&&!n.isInvul()&&n.calculateDistance2D(a.World)<3000).ToArray())if(!n.isDead())Kill(t,n,a,false);t.Run(5_100);}
                for(int wave=1;wave<=5;wave++)
                {
                    var chest=t.Npcs(31468).FirstOrDefault();Check(chest!=null,$"chest of wave {wave}, run {run}");
                    a.World.setXYZ(chest!.getX()+100,chest.getY(),chest.getZ());t.W.Activate();script.notifyFirstTalk(chest,a.World);
                    if(wave==5)break;
                    for(int i=0;i<40&&t.Npcs(31467).Count==0;i++)Slay();
                    t.W.Activate();script.notifyFirstTalk(t.Npcs(31467)[0],a.World);Same(1L,Bag(a,7260),"chapel key of wave "+wave);foreach(var k in t.Npcs(31467))k.deleteMe();
                    var g=new[]{31925,31926,31927,31928,31929}.Select(i=>t.Npcs(i).FirstOrDefault()).Where(n=>n!=null).MinBy(n=>n!.calculateDistance2D(a.World))!;
                    Ask(t,"OPEN_GATE",g,a);Same(0L,Bag(a,7260),"key used at "+g.getId());
                    Check(new[]{25150012,25150013,25150014,25150015,25150016}.Any(d=>DoorData.getInstance().getDoor(d)!.isOpen()),"door opens");
                    t.Run(16_000);
                }
                t.Run(8_000);var guards=t.Npcs(18232);Check(guards.Count>0&&guards.All(n=>n.isInvul()||n.isAffectedBySkill(4616)),$"statues are stone: {guards.Count}, {string.Join(',',guards.Select(n=>n.isCastingNow()))}");
                t.Run(5*60_000,1000);
                for(int i=0;i<30&&t.Npcs(31467).Count==0;i++)Slay();
                Check(t.Npcs(31467).Count>0,"key of the sixth wave");t.W.Activate();script.notifyFirstTalk(t.Npcs(31467)[0],a.World);foreach(var k in t.Npcs(31467))k.deleteMe();
                var last=t.Npc(31929);Ask(t,"OPEN_GATE",last,a);var lord=t.Npc(25346);a.World.setXYZ(lord.getX()+100,lord.getY(),lord.getZ());foreach(var s in all[1..])s.World.setXYZ(lord.getX()+100,lord.getY(),lord.getZ());
                Kill(t,lord,a);Same(1,t.Npcs(31452).Count,"teleporter");Check(t.Npcs(18256).Count>=58,"reward chests");int coins=Drops(t,57);Kill(t,t.Npcs(18256).First(n=>!n.isDead()),a);Check(Drops(t,57)>coins,"chests hold adena");
                t.Npc(31452).deleteMe();
                Check(all.All(s=>Bag(s,7256)==1),"goblet of the first sepulcher, run "+run);foreach(var s in all)s.Q.P.Grant(7256,-Bag(s,7256));
                t.Until(()=>GameWorld.Millis/60000%60==51,60*60_000,1000);Check(!ZoneManager.getInstance().getZoneById(200221)!.getPlayersInside().Any(),"expelled at minute 50");
                t.Until(()=>GameWorld.Millis/60000%60==56,60*60_000,1000);
            }
        });
    }
}
