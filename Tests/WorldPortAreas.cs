using HighFiveWorld;

internal static partial class WorldPortChecks
{
    static Npc Put(TestWorld t,int id,IPositionable at,int dx=0,int dy=0){t.W.Activate();return WorldScript.addSpawn(id,new HighFiveWorld.Location(at.getX()+dx,at.getY()+dy,at.getZ()),false,0)!;}
    /// <summary>A player's cast as every script around sees it.</summary>
    static void Cast(TestWorld t,TestSession s,Npc on,int skill,int level=1){t.W.Activate();s.World.setTarget(on);SkillCaster.triggerCast(s.World,on,SkillData.getInstance().getSkill(skill,level));}
    static bool Open(int door)=>DoorData.getInstance().getDoor(door)!.isOpen();
    static void Fire(TestWorld t,string timer,Npc? n,TestSession? s=null){t.W.Activate();t.W.Scripts.Values.Single().onTimerEvent(timer,n!,s?.World!);}
    static bool Timer(TestWorld t,string name,Npc? n=null)=>t.W.Scripts.Values.Single().hasScriptTimer(name,n);
    /// <summary>Repeats a chance until it succeeds. The limit leaves less than one failure in a million for the odds in the script.</summary>
    static void Lucky(int limit,string what,Func<int,bool> attempt){for(int i=0;i<limit;i++)if(attempt(i))return;throw new InvalidDataException(what);}
    /// <summary>A character of any profession; the body is that of the starting class it comes from.</summary>
    static TestSession Lone(TestWorld t,int level,IPositionable at,int job=0){t.W.Activate();var root=(HighFiveQuests.PlayerClass)job;while(root.getParent() is {} up)root=up;var s=t.Join("Lone"+level+"x"+job,level,at,(int)root,new(){Xp=Realm.Data.ExpForLevel(level),Profession=(int)root==job?null:job});s.Toughness=900_000_000;s.Hp=s.MaxHp;return s;}
    static readonly HighFiveWorld.Location Field=At(-80000,150000,-3000);

    static void Areas()
    {
        Add("BeastFarm","growth by spice, taming, refused food",()=>
        {
            var t=TestWorld.With(typeof(BeastFarm));var a=Lone(t,80,Field);
            var young=Put(t,18873,Field,50);Cast(t,a,young,9049);Check(!young.Present,"the young beast grows");var grown=t.Npc(18874);Check(grown.getHating(a.World)>0,"hates its feeder");
            Lucky(60,"second growth",_=>{var g=t.Npcs(18874).FirstOrDefault();if(g==null)return t.Npcs(18876).Count==1;Cast(t,a,g,9050);Check(t.Npcs(18874).Count==1,"wrong spice changes nothing");Cast(t,a,g,9049);return t.Npcs(18876).Count==1;});
            bool tamed=false,old=false;
            Lucky(400,"both ends of the third growth",_=>{var b=Put(t,18876,Field,50);Cast(t,a,b,9049);if(!b.Present){tamed|=t.Npcs(18869).Count>0;old|=t.Npcs(18878).Count>0;foreach(var n in t.Npcs(18869))n.deleteMe();}b.deleteMe();return tamed&&old;});
            var full=t.Npcs(18878)[0];Cast(t,a,full,9049);Check(full.Present&&Drops(t,15474)==1,"a grown beast spits the spice out");
            Lucky(200,"blessed spice tames at once",_=>{var b=Put(t,18880,Field,50);Cast(t,a,b,9051);b.deleteMe();return t.Npcs(18870).Count>0;});
            var pet=(TamedBeast)t.Npcs(18870)[0];Check(pet.getName().Contains("Alpine Cougar"),"name "+pet.getName());
        });
        Add("DenOfEvil","eyes, debuff level, death lowers it, ten idle minutes destroy the camp",()=>
        {
            var t=TestWorld.With(typeof(DenOfEvil));t.Run(1000);var camps=t.Npcs(32656);Check(camps.Count>0,"controllers");
            int Eyes()=>new[]{18812,18813,18814}.Sum(i=>t.Npcs(i).Count(n=>!n.isDead()));
            Same(4*camps.Count,Eyes(),"four eyes per camp");
            var camp=camps[0];var zone=ZoneManager.getInstance().getZoneByName<EffectZone>(camp.getParameters().getString("my_area",""))!;
            int Sum()=>zone.getSkillLevel(6150)+zone.getSkillLevel(6152)+zone.getSkillLevel(6154);
            Same(4,Sum(),"levels of the camp");
            var eye=new[]{18812,18813,18814}.SelectMany(t.Npcs).MinBy(n=>n.calculateDistance2D(camp))!;var a=Lone(t,80,eye);
            t.Run(60_000);Check(new[]{6150,6152,6154}.Any(a.World.isAffectedBySkill),"visitors are cursed");
            Kill(t,eye,a,false);Same(3,Sum(),"death lowers the level");Same(4*camps.Count-1,Eyes(),"one eye less");t.Run(21_000);Same(4,Sum(),"eye returns within 20 s");
            int before=a.Q.Outbox.Count;t.Run(11*60_000,1000);
            Check(t.Script<DenOfEvil>()!=null&&a.World.isAffectedBySkill(6149),"Kasha's betrayal");t.Run(21_000);Same(4,Sum(),"camp fills again");
        });
        Add("DragonValleyParades","hourly roll, column, delay, hatchlings, end of the route",()=>
        {
            var t=TestWorld.With(typeof(DragonValleyParades));var w=t.Npcs(32723).First(n=>n.getSpawn()!.getX()==90459);Check(w.isInvisible()&&Timer(t,"ROLL",w),"watcher waits");
            t.Run(75*60_000+1000,1000);Check(Timer(t,"ROLL",w),"rolls every hour");
            foreach(var n in t.W.Objects.Values.OfType<Npc>().Where(n=>n.getId()!=32723).ToArray())n.deleteMe();
            int All()=>t.W.Objects.Values.OfType<Npc>().Count(n=>n.Present&&n.getId()!=32723);
            Lucky(300,"one in fourteen",_=>{Fire(t,"EVENT",w);return All()>0;});
            int column=All();Check(column>=20,"column of "+column);var first=t.Npcs(18971).Concat(t.Npcs(22837)).First();Check(first.isInvisible(),"hidden before its turn");
            t.Run(200);Check(t.W.Objects.Values.OfType<Npc>().Any(n=>n.Present&&n.getId()!=32723&&!n.isInvisible()&&n.isRunning()),"first one shows after 100 ms");
            var mother=Put(t,22835,w);mother.getVariables().set("ROUTE","dragonvalley_2321_01_01");Fire(t,"SHOW",mother);Same(2,mother.getMinionList().getSpawnedMinionCount(),"two hatchlings");
            Check(t.Until(()=>All()==0,40*60_000,1000),"everyone leaves at the end: "+string.Join(',',t.W.Objects.Values.OfType<Npc>().Where(n=>n.Present&&n.getId()!=32723).GroupBy(n=>n.getId()).Select(g=>g.Key+"x"+g.Count())));
        });
        Add("HandysBlockCheckerEvent","registration, votes, round, boxes, end and reward",()=>
        {
            var t=TestWorld.With(typeof(HandysBlockCheckerEvent));var m=t.Npc(32521);var all=Squad(t,5,60,m);var h=HandysBlockCheckerManager.getInstance();
            void First(TestSession s){t.W.Activate();t.Script<HandysBlockCheckerEvent>().notifyFirstTalk(m,s.World);}
            foreach(var s in all[..4])First(s);var hold=HandysBlockCheckerManager.getInstance().getHolder(0);Same(2,hold.getRedTeamSize(),"red");Same(2,hold.getBlueTeamSize(),"blue");
            First(all[0]);Same(4,hold.getAllPlayers().size(),"no second registration");
            t.W.Activate();for(int i=0;i<3;i++)HandysBlockCheckerManager.getInstance().increaseArenaVotes(0);t.Run(500);
            Check(HandysBlockCheckerManager.getInstance().arenaIsBeingUsed(0),"arena in use");Same(16,t.Npcs(18672).Count,"first boxes");Same(1,t.Npcs(18676).Count,"girl");
            First(all[4]);Same(4,HandysBlockCheckerManager.getInstance().getHolder(0).getAllPlayers().size(),"nobody joins a running match");
            Check(all[..4].All(s=>s.World.getBlockCheckerArena()==0),"arena of players");Check(all[0].World.isAffectedBySkill(6035)!=all[0].World.isAffectedBySkill(6036),"team shape");
            t.Run(9_000);Same(0,t.Npcs(18676).Count,"girl leaves");t.Run(52_000);Same(36,t.Npcs(18672).Count,"second round");t.Run(60_000);Same(50,t.Npcs(18672).Count,"third round");
            var red=hold.getRedPlayers()[0];var box=t.Npcs(18672).First();int points=hold.getEvent().getRedPoints();for(int i=0;i<12;i++){box.setRed(false);box.changeColor(red,hold,0);}Same(points+12,hold.getEvent().getRedPoints(),"red points");
            t.Run(190_000);Same(0,t.Npcs(18672).Count,"arena cleared");Check(!HandysBlockCheckerManager.getInstance().arenaIsBeingUsed(0),"arena free");Check(all[..4].All(s=>s.World.getBlockCheckerArena()==-1),"players released");
            Same(10L,all[..4].Sum(s=>Bag(s,13067)),"2 coins for ten points and 8 for the best of the winners");
        });
        Add("Parade","eight in the morning of the game day, five routes, clean up",()=>
        {
            var t=TestWorld.With(typeof(Parade));Same(0,t.Npcs(32379).Count,"no parade");
            Check(t.Until(()=>t.Npcs(32379).Count>0,4*3600_000+10_000,1000),"parade starts");int clock=GameTimeTaskManager.getInstance().getGameTime()/60;Same(8,clock,"game hour");
            Same(10,t.Npcs(32379).Count,"two in the first row of five routes");var one=t.Npcs(32379)[0];int x=one.getX(),y=one.getY();t.Run(5_000);Check(one.isRunning()&&!Near(one,x,y,100),$"they march {one.isRunning()} {x},{y} {one.getX()},{one.getY()} {one.isMoving()} {one.Present}");
            t.Run(430_000,500);Same(0,t.W.Objects.Values.OfType<Npc>().Count(n=>n.Present&&n.getId() is >=32379 and <=32423),"clean after seven minutes");
            Check(t.Until(()=>t.Npcs(32379).Count>0,3600_000,1000),"again each hour");
        });
        Add("TalentShow","host, singers, circus, talents, finale",()=>
        {
            var t=TestWorld.With(typeof(TalentShow));Same(0,t.Npcs(32433).Count,"no show");Check(t.Until(()=>t.Npcs(32433).Count>0,26*3600_000,5000),"host arrives");
            var host=t.Npc(32433);Check(t.Until(()=>t.Npcs(32431).Count==1,300_000),"singer");Same(6,t.Npcs(32432).Count,"dancers");
            Check(t.Until(()=>t.Npcs(32442).Count>0,600_000),"circus");Same(0,t.Npcs(32431).Count,"singer gone");
            foreach(int i in new[]{32439,32440,32441})Check(t.Until(()=>t.Npcs(i).Count>0,600_000),"talent "+i);
            Check(t.Until(()=>t.Npcs(32433).Count==0,900_000),"host leaves");t.Run(300_000);Same(0,t.W.Objects.Values.OfType<Npc>().Count(n=>n.Present&&n.getId() is >=32431 and <=32446),"stage is empty");
            Check(t.Until(()=>t.Npcs(32433).Count>0,4*3600_000,1000),"next show");
        });
        Add("MucrokianWar","slayer herb, alarm of the machines, herbs for mages, awakening",()=>
        {
            var t=TestWorld.With(typeof(MucrokianWar));var a=Lone(t,82,Field);var mage=Lone(t,82,Field,10);
            var wet=Put(t,22654,Field);Check(wet.isAffectedBySkill(6141),"swamp's wish");
            var m=Put(t,22650,Field,60);SkillData.getInstance().getSkill(2900,1)!.applyEffects(a.World,a.World);Check(a.World.isAffectedBySkill(2900),"slayer");Hit(t,m,a,1);Check(m.isDead(),"slayer kills at one blow");
            var machine=Put(t,18805,Field,100);var guard=Put(t,22656,Field,300);
            Lucky(300,"machine calls its guardians",_=>{machine.getVariables().set("ALERTED",0);Hit(t,machine,mage,1);return guard.getHating(mage.World)>0;});
            Lucky(200,"herb for a mage",_=>{var n=Put(t,22651,Field,30);t.Script<MucrokianWar>().onKill(n,mage.World,false);n.deleteMe();return Drops(t,8603)>0;});
            var plain=Lone(t,82,Field,0);int n=Drops(t,8603)+Drops(t,8604)+Drops(t,8605)+Drops(t,8613);for(int i=0;i<50;i++){var k=Put(t,22651,Field,30);t.Script<MucrokianWar>().onKill(k,plain.World,false);k.deleteMe();}Same(n,Drops(t,8603)+Drops(t,8604)+Drops(t,8605)+Drops(t,8613),"none for a fighter");
            int before=t.Npcs(22655).Count;Lucky(100,"a broken machine wakes one",_=>{Kill(t,Put(t,18805,Field,30),plain,false);return t.Npcs(22655).Count>before;});
        });
        Add("Alexandria","price, both agathion kinds, extra item, refusal",()=>
        {
            var t=TestWorld.With(typeof(Alexandria));var n=t.Npc(30098);var a=Lone(t,40,n);
            var price=new Dictionary<int,long>{{57,7500000},{5094,50},{6471,25},{9814,4},{9815,3},{9816,5},{9817,5}};
            Ask(t,"littleDevil",n,a);Check(Enumerable.Range(10321,6).All(i=>Bag(a,i)==0),"nothing without the price");
            foreach(var (i,c) in price)a.Q.P.Grant(i,c-(i==9817?1:0));Ask(t,"littleDevil",n,a);Same(50L,Bag(a,5094),"incomplete price is kept");a.Q.P.Grant(9817,1);
            for(int i=0;i<60;i++){Ask(t,i%2==0?"littleDevil":"littleAngel",n,a);Same(0L,Bag(a,5094),"paid");Same(0L,Bag(a,57),"adena");foreach(var (k,c) in price)a.Q.P.Grant(k,c);}
            Same(30L,Enumerable.Range(10321,6).Sum(i=>Bag(a,i)),"devils");Same(30L,Enumerable.Range(10315,6).Sum(i=>Bag(a,i)),"angels");Same(Bag(a,10321)+Bag(a,10315),Bag(a,10408),"extra item with the common ones");
        });
        Add("Knoriks","four courses, hidden start, reveal, still ones vanish, three at most",()=>
        {
            var t=TestWorld.With(typeof(Knoriks));var seen=new HashSet<Npc>();bool hidden=true;for(int i=0;i<110;i++){t.Run(100);foreach(var n in t.Npcs(22857))if(seen.Add(n))hidden&=n.isInvisible();}Same(4,seen.Count,"one per course within ten seconds");Check(hidden,"hidden at first");
            Check(t.Until(()=>t.Npcs(22857).Any(n=>!n.isInvisible()),25*60_000,1000),"reveals on the way");
            var k=t.Npcs(22857).First(n=>!n.isInvisible());var a=Lone(t,85,k);Lucky(60,"dark storm",_=>{k.setScriptValue(0);k.abortCast();Hit(t,k,a,1);return k.getScriptValue()==1;});
            Kill(t,k,a);Check(!t.Npcs(22857).Contains(k)||k.isDead(),"dead");foreach(var n in t.Npcs(22857).Where(n=>!n.isDead()).ToArray()){n.setImmobilized(true);n.stopMove(null);}
            t.Run(125_000,1000);Same(0,t.Npcs(22857).Count(n=>!n.isDead()),"those who stand still for a minute vanish");
            t.Until(()=>t.Npcs(22857).Count(n=>!n.isDead())>=4,31*60_000,1000);Check(t.Npcs(22857).Count(n=>!n.isDead())>=4,"next wave after half an hour");
        });
        Add("EnergySeeds","closed seed, opening, harvest, surprise monsters, respawn, closing",()=>
        {
            var t=TestWorld.With(typeof(EnergySeeds));t.Run(1000);int[] seeds=[18678,18679,18680,18681,18682,18683];
            Npc[] Sod()=>[..seeds.SelectMany(t.Npcs).Where(n=>n.getZ()<-11000&&n.getY()>200000&&n.getX()<-230000)];
            Same(0,Sod().Length,"Destruction is closed");Check(seeds.SelectMany(t.Npcs).Any(),"Annihilation always grows");
            var a=Lone(t,84,Field);a.World.setXYZ(-245790,220320,-12104);t.Run(300);Check(Near(a.World,-248717,250260),"thrown out of the closed seed");
            t.W.Activate();for(int i=0;i<20&&SeedOfDestructionManager.getInstance().getSoDState()!=2;i++)SeedOfDestructionManager.getInstance().increaseSoDTiatKilled();Same(2,SeedOfDestructionManager.getInstance().getSoDState(),"open");
            t.Run(6000);Check(Sod().Length>=90,"crystals of Destruction: "+Sod().Length);Check(Open(12240003),"doors open");a.World.setXYZ(-245790,220320,-12104);t.Run(300);Check(Near(a.World,-245790,220320),"may stay");
            var n=Sod()[0];int count=Sod().Length;a.World.setXYZ(n.getX(),n.getY(),n.getZ());long had=Enumerable.Range(14015,6).Sum(i=>Bag(a,i));Cast(t,a,n,5780);Check(!n.Present,"harvested");Check(Enumerable.Range(14015,6).Sum(i=>Bag(a,i))-had is 1 or 2,"energy");
            t.Run(7*60_000,1000);Same(count-1,Sod().Length,"not back before eight minutes");t.Run(5*60_000,1000);Same(count,Sod().Length,"back within eleven");
            int[] surprise=[22746,22747,22748,22749,22754,22755,22756,22760,22761,22762];
            Lucky(80,"surprise in Annihilation",_=>{var c=seeds.SelectMany(t.Npcs).First(x=>x.getX()>-230000&&x.getZ()<-9500&&x.getY()<190000);a.World.setXYZ(c.getX(),c.getY(),c.getZ());Cast(t,a,c,5780);return surprise.SelectMany(t.Npcs).Any(m=>m.getHating(a.World)>0);});
            t.W.Activate();t.Script<EnergySeeds>().notifyEvent("StopSoDAi",null!,null!);Same(0,Sod().Length,"closed again");Check(!Open(12240003),"doors shut");
        });
        Add("SeedOfAnnihilation","weekly blessing, furnaces, herbs, transform, exits, restart",()=>
        {
            var monday=new DateTimeOffset(new DateTime(2026,12,28,12,58,0));var t=new TestWorld(x=>x==typeof(SeedOfAnnihilation),null,monday);
            t.Run(125_000,1000);var f=t.Npcs(18928);Same(6,f.Count,"furnaces");
            int[] zones=[..new[]{"Seed of Annihilation 1","Seed of Annihilation 2","Seed of Annihilation 3"}.Select(z=>{var e=ZoneManager.getInstance().getZoneByName<EffectZone>(z)!;return e.getSkillLevel(6443)>0?1:e.getSkillLevel(6444)>0?2:e.getSkillLevel(6442)>0?3:0;})];
            Check(zones.All(z=>z>0)&&zones.Distinct().Count()==3,"each region has its own blessing: "+string.Join(',',zones));
            long next=t.W.Save.Variables.TryGetValue("SeedNextStatusChange",out var v)?long.Parse(v):0;Same(new DateTimeOffset(new DateTime(2027,1,4,13,0,0)).ToUnixTimeMilliseconds(),next,"next Monday at 13:00");
            int region=Array.IndexOf(zones,3);int elite=new[]{22750,22757,22763}[region];var a=Lone(t,84,Field);
            var e1=Put(t,elite,Field);Same(3,e1.getMinionList().getSpawnedMinionCount(),"escort");
            Lucky(100,"herbs where the blessing is the third",_=>{var n=Put(t,elite,Field);t.Script<SeedOfAnnihilation>().onKill(n,a.World,false);n.deleteMe();return Drops(t,8603)>0&&Drops(t,8604)>0;});
            t.W.Activate();t.Script<SeedOfAnnihilation>().onEnterZone(a.World,ZoneManager.getInstance().getZoneById(60002)!);Check(Near(a.World,-213175,182648),"way out");
            var npc=t.Npc(32739);Ask(t,"transform",npc,a);Check(a.World.isAffectedBySkill(6408)&&a.World.isAffectedBySkill(6649),"disguise");
            var u=Restart(t,typeof(SeedOfAnnihilation));u.W.Activate();Check(new[]{6443,6444,6442}[zones[0]-1] is var s&&ZoneManager.getInstance().getZoneByName<EffectZone>("Seed of Annihilation 1")!.getSkillLevel(s)==1,"blessing survives a restart");
        });
        Add("AnomicFoundry","walkers, limits, greater evil, laborer's alarm",()=>
        {
            var t=TestWorld.With(typeof(AnomicFoundry));HellboundEngine.getInstance().setLevel(9);t.Run(61_000,1000);Same(0,t.Npcs(22398).Count,"island below 10");
            HellboundEngine.getInstance().setLevel(10);t=TestWorld.With(typeof(AnomicFoundry));t.W.Activate();HellboundEngine.getInstance().setLevel(10);t.Run(62_000,1000);
            Check(t.Npcs(22398).Count==1,"first walker after a minute: "+t.Npcs(22398).Count);var w=t.Npcs(22398)[0];
            t.W.Activate();w.teleToLocation(w.getX(),w.getY(),w.getZ());t.Run(300);Check(!w.Present,"a walker who arrives vanishes");Check(t.Npcs(22398).Any(n=>n.getSpawn()!.getX()==28486),"and joins the second hall");
            var second=t.Npcs(22398).First(n=>n.getSpawn()!.getX()==28486);t.W.Activate();second.teleToLocation(second.getX(),second.getY(),second.getZ());Check(t.Until(()=>t.Npcs(22399).Any(n=>n.getSpawn()!.getX()==28684),300_000,1000),"greater evil comes out");
            var lab=t.Npcs(22396)[0];var a=Lone(t,84,lab);var help=WorldScript.addSpawn(22397,lab)!;SpawnTable.getInstance().addSpawn(help.getSpawn()!);help.setXYZ(lab.getX()+200,lab.getY(),lab.getZ());Lucky(200,"laborer calls the foreman",_=>{Hit(t,lab,a,1);return help.getHating(a.World)>0;});
            int cap=0;for(int i=0;i<90;i++){t.Run(60_000,2000);cap=Math.Max(cap,new[]{27883,26142,27335}.Max(x=>t.Npcs(22398).Count(n=>!n.isDead()&&n.getSpawn()!.getX()==x)));}Check(cap<=5,"five per line at most: "+cap);
        });
        Add("TowerOfNaia","outer lock, way in, room, spores and Epidos",()=>
        {
            var t=TestWorld.With(typeof(TowerOfNaia));var c=t.Npc(18492);var all=Squad(t,2,84,c);var a=all[0];var script=t.Script<TowerOfNaia>();TestWorld.Party(all);
            var gate=t.Npc(18491);Same("18492-01.htm",script.onFirstTalk(c,a.World),"locked");
            Hit(t,gate,a,gate.getMaxHp()*.35);t.W.Activate();var minions=gate.getMinionList();while(gate.getCurrentHp()>gate.getMaxHp()*.35)Hit(t,gate,a,gate.getMaxHp()*.05);Check(gate.getMinionList().getSpawnedMinionCount()>=1,"guards of the wall");
            gate.setCurrentHp(gate.getMaxHp()*.05);Ask(t,"teleport",c,a);Check(Near(a.World,-47271,246098,400)&&Near(all[1].World,-47271,246098,400),"party inside");Same("18492-02.htm",script.onFirstTalk(c,a.World),"wall is gone");
            t.Run(1_201_000,1000);Same(1,t.Npcs(18491).Count,"wall returns after twenty minutes");
            var m=t.Npc(18494);foreach(var s in all)s.World.Place(m.getX()+20,m.getY(),m.getZ());Check(Open(18250001)&&!Open(18250002),"room is open");Ask(t,"go",m,a);Check(!Open(18250001),"door closes behind");
            t.W.Activate();var room=t.W.Objects.Values.OfType<Npc>().Where(n=>n.Present&&!n.isDead()&&n.getSpawn()!=null&&n.getId() is 18490 or 22393 or 22394 or 22395 or >=22411 and <=22413 or >=22439 and <=22442).ToArray();Check(room.Length>0,"guards of the room");
            foreach(var n in room)Kill(t,n,a,false);t.Run(5_100);Check(Open(18250002),"way on opens");t.Run(300_000,1000);Check(Near(a.World,16110,243841,400)&&Open(18250001)&&!Open(18250002),"room resets after five minutes");
            var elpy=t.Npc(25604);foreach(var s in all)s.World.Place(elpy.getX(),elpy.getY(),elpy.getZ());Check(Open(18250025),"core open");Kill(t,elpy,a);Same(10,t.Npcs(25613).Count,"ten spores");Check(!Open(18250025),"core closed");
            Npc[] Spores(int id)=>[..t.Npcs(id).Where(n=>!n.isDead())];
            int[] epidos=[25610,25609,25612,25611];
            var win=typeof(TowerOfNaia).GetField("_winIndex",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Instance)!;int won=-1;
            // The winning element is only remembered between the merge and the birth of the Epidos, so it is read after every step.
            for(int i=0;i<1500&&won<0;i++){var fire=Spores(25605).Take(4).ToArray();if(fire.Length==0)fire=[..Spores(25613).Concat(Spores(25607)).Concat(Spores(25608)).Take(2)];if(fire.Length==0)fire=Spores(25606);foreach(var n in fire){Kill(t,n,a,false);won=(int)win.GetValue(script)!;if(won>=0)break;}for(int k=0;k<5&&won<0;k++){t.Run(1_010,1010);won=(int)win.GetValue(script)!;}}
            Check(won>=0,"an element wins");Check(t.Until(()=>epidos.Any(e=>t.Npcs(e).Count>0),120_000,1000),"Epidos appears");
            Check(won>=0&&epidos.Select(e=>t.Npcs(e).Count).SequenceEqual(Enumerable.Range(0,4).Select(e=>e==won?1:0)),$"element {won} brings its own Epidos: "+string.Join(',',epidos.Select(e=>t.Npcs(e).Count)));Same(0,Spores(25605).Length,"spores merged");
        });
        Add("TullyWorkshop","entry, doors, device, death of Tully, countdown, seventh floor",()=>
        {
            var t=TestWorld.With(typeof(TullyWorkshop));t.Run(1000);var dorian=t.Npc(32373);var all=Squad(t,2,84,dorian);var a=all[0];var script=t.Script<TullyWorkshop>();
            Ask(t,"enter",dorian,a);Check(Near(a.World,dorian.getX(),dorian.getY()),"party only");TestWorld.Party(all);Ask(t,"enter",dorian,a);Check(all.All(s=>Near(s.World,-13400,272827,100)),"party enters");
            var man=t.Npc(18446);Same("doorman-01.htm",script.onFirstTalk(man,a.World),"doorman");Ask(t,"open",man,a);Check(Open(19260003),"opens");t.Run(121_000,1000);Check(!Open(19260003),"closes after two minutes");
            var cube=t.Npc(32753);foreach(var s in all)s.World.Place(cube.getX(),cube.getY(),cube.getZ());Ask(t,"up",cube,a);Check(all.All(s=>Near(s.World,-12700,273340)),"lift");
            Same(1,t.Npcs(25602).Count,"seventh floor");
            var tully=t.Npc(25544);foreach(var s in all)s.World.Place(tully.getX(),tully.getY(),tully.getZ());tully.setXYZ(-12557,273901,-9000);Kill(t,tully,a);Check(Open(19260051)&&Open(19260052),"doors of the workshop");Check(t.Npcs(32371).Count>=1,"contraptions: "+t.Npcs(32371).Count);
            var dev=t.Npcs(32371).First();Same("32371-01.htm",script.onFirstTalk(dev,a.World),"device");Lucky(100,"device yields",_=>{foreach(var d in t.Npcs(32371)){Ask(t,"touch_device",d,a);if(script.onFirstTalk(d,a.World)=="32371-02.htm"){dev=d;return true;}}t.Run(61_000,1000);return false;});
            Ask(t,"take_reward",dev,a);Same(1L,Enumerable.Range(10427,5).Sum(i=>Bag(a,i)),"one part");Ask(t,"take_reward",dev,a);Same(1L,Enumerable.Range(10427,5).Sum(i=>Bag(a,i)),"only one");
            var zone=ZoneManager.getInstance().getZoneById(200011)!;Check(t.Until(()=>zone.isEnabled()&&t.Npcs(32371).Count==0,20*60_000,1000),"explosion");t.Run(301_000,1000);Check(!zone.isEnabled(),"zone calms down after five minutes");
            foreach(int id in new[]{25600,25601,25602})Kill(t,t.Npc(id),a);Same(0,t.Npcs(25600).Count(n=>!n.isDead()),"followers");t.Run(61_000,1000);Check(t.Npcs(32467).Any(n=>Near(n,12527,279714)),"cube after a minute");t.Run(721_000,1000);Same(1,t.Npcs(25602).Count(n=>!n.isDead()),"followers return");
        });
        Add("ImperialTombRooms","unique, random, serial and seer rooms",()=>
        {
            var t=TestWorld.With(typeof(ImperialTombRooms));t.Run(1000);var a=Lone(t,80,Field);int Crew(string g)=>SpawnData.getInstance().getSpawnGroupByName(g)!.getSpawns().Sum(e=>e.getSpawnedNpcs().Count(n=>!n.isDead()));
            Same(0,Crew("godard14_05_02"),"second maker sleeps");var scarab=t.Npcs(21399).First(n=>n.getSpawn()!.getNpcSpawnTemplate()?.getSpawnTemplate().getName()?.EndsWith("_05")==true);Kill(t,scarab,a);Check(Crew("godard14_05_02")>0,"unique room fills");
            var seer=t.Npcs(21434).First(n=>n.getSpawn()!.getNpcSpawnTemplate()?.getSpawnTemplate().getName()?.EndsWith("_18")==true);Same(0,Crew("godard14_18_01"),"seer keeps them away");Kill(t,seer,a);Same(12,Crew("godard14_18_01"),"seer's fall lets them in");
            Check(t.Until(()=>Crew("godard14_18_01")==0,16*60_000,1000),"seer returns and they leave");
            t.W.Activate();var g=SpawnData.getInstance().getSpawnGroupByName("godard14_12_01")!;if(Crew("godard14_12_01")==0)g.spawnAll();Check(Crew("godard14_12_01")>0,"serial room");
            int turns=0;while(Crew("godard14_12_02")==0&&turns<12){var ids=SpawnData.getInstance().getSpawnGroupByName("godard14_12_01")!.getSpawns().SelectMany(e=>e.getSpawnedNpcs()).Where(n=>!n.isDead()&&n.getId() is 21401 or 21406 or 21407 or 21416 or 21417 or 21424 or 21432).ToArray();if(ids.Length==0){t.Run(5000);turns++;continue;}Kill(t,ids[0],a);t.Run(41_000,1000);turns++;}
            Same(8,turns,"seven repeats, then the second maker");
        });
        Add("DarkWaterDragon","shades, second wave, Fafurion and its detractors, rescue",()=>
        {
            var t=TestWorld.With(typeof(DarkWaterDragon));var d=Put(t,22267,Field);var a=Lone(t,84,Field);int Shades()=>t.Npcs(22268).Concat(t.Npcs(22269)).Count(n=>Near(n,Field.getX(),Field.getY(),3000));
            Hit(t,d,a,1);Same(5,Shades(),"five shades");Hit(t,d,a,1);Same(5,Shades(),"once");Hit(t,d,a,d.getMaxHp()*.6);Hit(t,d,a,1);Same(10,Shades(),"second five below half");
            foreach(var n in t.Npcs(22268).Concat(t.Npcs(22269)))n.deleteMe();Kill(t,d,a);var f=t.Npc(18482);int Foes()=>t.Npcs(22270).Count(n=>!n.isDead())+t.Npcs(22271).Count(n=>!n.isDead());Same(4,Foes(),"detractors");
            // The game data gives the reward (18485) no drop table, so a rare item stands in for it to show who is paid and when.
            var prize=NpcData.getInstance().getTemplate(18485)!;var table=prize.Drops;Same(0,table.Length,"the data has no reward");prize.Drops=[new(100,[new Loot(5575,1,1,100)])];try{
            double hp=f.getCurrentHp();t.Run(3_100);Same(0,Drops(t,5575),"not before");Check(f.getCurrentHp()<=hp-499,"poison");for(int i=0;i<125&&f.Present;i++){f.setCurrentHp(f.getMaxHp());foreach(var n in t.Npcs(22270).Concat(t.Npcs(22271)))n.deleteMe();t.Run(1000);}
            Check(!f.Present,"leaves after two minutes");Same(1,Drops(t,5575),"and rewards its saviour");}finally{prize.Drops=table;}
        });
        Add("MonasteryOfSilence","drill dummy, armed visitors, insulted knights, captain's help, silent watch",()=>
        {
            var t=TestWorld.With(typeof(MonasteryOfSilence));t.Run(1000);var a=Lone(t,85,Field);var dummy=t.Npcs(18912)[0]!;Check(dummy.isInvul(),"dummy cannot be hurt");
            /* The ten knights of the hall appear anywhere in it, so one is put beside the dummy. */Put(t,18909,dummy,60);Check(t.Until(()=>t.Npcs(18909).Any(k=>t.Npcs(18912).Any(d=>k.getHating(d)>0)),60_000),"knights train on the dummies every thirty seconds");
            var guide=Put(t,22790,Field,100);t.Run(13_000);Check(guide.getHating(a.World)>0,"a drawn weapon is noticed");
            var cap=Put(t,18910,Field,50);cap.setCurrentHp(cap.getMaxHp()*.4);int before=t.Npcs(18909).Count;Lucky(120,"captain calls a knight",_=>{Hit(t,cap,a,1);cap.setCurrentHp(cap.getMaxHp()*.4);return t.Npcs(18909).Count==before+1;});
            Check(cap.isScriptValue(1),"only once");for(int i=0;i<60;i++)Hit(t,cap,a,1);Same(before+1,t.Npcs(18909).Count,"one knight");
            var monk=Put(t,22793,Field,80);Hit(t,monk,a,1);if(monk.getMostHated()==a.World)Check(monk.isScriptValue(1),"watch begins");
            var div=Put(t,22794,Field,60);div.asAttackable()!.clearAggroList();Cast(t,a,div,28,1);Check(div.getHating(a.World)>0,"provocation answered");
        });
        Add("AndreasVanHalter","sixteen balcony guards, ritual, fight, fall, five-hour reset",()=>
        {
            var t=TestWorld.With(typeof(AndreasVanHalter));t.Run(1000);var boss=t.Npc(29062);var a=Lone(t,85,boss);Check(Open(19160014)&&Open(19160015)&&!Open(19160016),"doors at rest");
            for(int i=0;i<15;i++)Kill(t,Put(t,22176,boss,300),a,false);t.Run(5_100);Same(0,t.Npcs(32051).Count,"fifteen are not enough");Kill(t,Put(t,22189,boss,300),a);
            Same(4,t.Npcs(32051).Count(n=>n.Present),"gatekeepers: "+t.Npcs(32051).Count);Check(!Open(19160014)&&Open(19160016),"doors change");Same(1,t.Npcs(32038).Count,"offering");t.Run(3_100);Check(boss.isImmobilized(),"ritual");t.Run(700);Same(0,t.Npcs(32038).Count,"offering is gone");
            t.Run(25_000);Check(!boss.isImmobilized(),"fight begins");boss.setXYZ(boss.getX(),boss.getY(),-10600);Hit(t,boss,a,1);Check(boss.getZ()>-10500,"put back from below the floor");
            Kill(t,boss,a);Same(0,t.Npcs(32051).Count,"cleaned");Check(Open(19160014)&&!Open(19160016),"doors at rest again");
            var u=TestWorld.With(typeof(AndreasVanHalter));u.Run(1000);var b=u.Npc(29062);var x=Lone(u,85,b);for(int i=0;i<16;i++)Kill(u,Put(u,22176,b,300),x,false);u.Run(5_100);Same(4,u.Npcs(32051).Count,"second hall");u.W.Activate();b.asAttackable()!.clearAggroList();Check(u.Until(()=>u.Npcs(32051).Count==0,6*3600_000,5000),"raid resets after five idle hours");
        });
        Add("PaganChapels","second maker after the first boss, high priest guards the chapel",()=>
        {
            var t=TestWorld.With(typeof(PaganChapels));t.Run(1000);var a=Lone(t,85,Field);int Crew(string g)=>SpawnData.getInstance().getSpawnGroupByName(g)!.getSpawns().Sum(e=>e.getSpawnedNpcs().Count(n=>!n.isDead()));
            string Room(Npc n)=>n.getSpawn()!.getNpcSpawnTemplate()?.getSpawnTemplate().getName()??"";string Group(Npc n)=>n.getSpawn()!.getNpcSpawnTemplate()?.getGroup().getName()??"";
            Same(0,Crew("rune14_1916_39m2"),"empty while the priest lives");Kill(t,t.Npcs(22155).First(n=>Room(n)=="rune14_1916_39"),a);Same(5,Crew("rune14_1916_39m2"),"chapel fills");Same(1,Crew("rune14_1916_39m1_victim"),"sacrifice");
            Check(t.Until(()=>Crew("rune14_1916_39m2")==0,200_000,1000),"priest returns and it empties");
            var first=t.Npcs(22146).First(n=>Group(n).EndsWith("m1"));string next=Group(first)[..^2]+"m2";int had=Crew(next);Kill(t,first,a);Check(Crew(next)>had,"second maker "+next);
        });
        Add("PlainsOfLizardman","mushroom, frog, plant, summoner, blessings of the fallen",()=>
        {
            var t=TestWorld.With(typeof(PlainsOfLizardman));var a=Lone(t,84,Field);var m=Put(t,18864,Field,50);var near=Put(t,22773,Field,500);Hit(t,m,a,1);Check(m.isInvul()&&near.isMoving(),"mushroom lures the magicians");
            near.setXYZ(m.getX()+50,m.getY(),m.getZ());near.stopMove(null);t.Run(4_100);Check(m.isDead()&&near.getHating(a.World)>0,"bursts and sets them on the player");
            {a.Hp=1000;var n=Put(t,18868,Field,30);Hit(t,n,a,1);t.Run(6_000);Check(a.Hp>a.MaxHp/4,"energy plant heals a third");}
            Lucky(40,"sticky mushroom roots",_=>{var n=Put(t,18865,Field,30);Hit(t,n,a,1);return t.Until(()=>a.World.isAffectedBySkill(6428),3000);});
            foreach(var (id,buff) in new[]{(18866,6429)}){var n=Put(t,id,Field,30);Hit(t,n,a,1);Check(n.isDead(),id+" bursts");t.Run(6_000);Check(a.World.isAffectedBySkill(buff),$"{id} leaves {buff}");}
            var s=Put(t,22774,Field,60);s.setCurrentHp(s.getMaxHp()*.5);int scouts=t.Npcs(22768).Count;Hit(t,s,a,1);Same(scouts+2,t.Npcs(22768).Count,"two scouts");Hit(t,s,a,1);Same(scouts+2,t.Npcs(22768).Count,"once");
            Lucky(60,"blessing of the fallen",_=>{Kill(t,Put(t,22769,Field,30),a);a.Hp=a.MaxHp/2;t.Run(1500);return a.Hp>a.MaxHp*.6;});
        });
        Add("PrimevalIsle","tyrannosaurs, ancient egg, sprigants, wild dinosaurs, life stone",()=>
        {
            var t=TestWorld.With(typeof(PrimevalIsle));var a=Lone(t,84,Field);var rex=Put(t,22215,Field,200);Check(t.Until(()=>rex.isScriptValue(1),20_000),"rex notices");t.Run(6_500);Check(rex.isScriptValue(0)||rex.getHating(a.World)>0,"and attacks after six seconds");rex.deleteMe();
            Lucky(200,"egg calls its guardians",_=>{var egg=Put(t,18344,Field,60);var w=Put(t,22226,Field,120);Hit(t,egg,a,1);bool ok=w.getHating(a.World)>0;egg.deleteMe();w.deleteMe();return ok;});
            var sprig=Put(t,18345,Field,40);Check(t.Until(()=>a.World.isAffectedBySkill(5085),20*60_000),"anesthesia, cast every fifteen seconds, takes hold in the end");sprig.deleteMe();
            Lucky(300,"life stone",_=>{var egg=Put(t,18344,Field,60);t.Script<PrimevalIsle>().onKill(egg,a.World,false);egg.deleteMe();return Bag(a,14828)>0;});
            var d=Put(t,22198,Field,60);d.setCurrentHp(d.getMaxHp()*.25);Hit(t,d,a,1);Same(1,d.getVariables().getInt("SELFBUFF_USED"),"rage below thirty percent");Same(2,d.getVariables().getInt("SKILL_MULTIPLER"),"fiercer below half");
        });
        Add("SelMahumDrill","drill, sergeant's death, alarm, return home",()=>
        {
            var t=TestWorld.With(typeof(SelMahumDrill));t.Run(1000);var chief=t.Npcs(22775).First(n=>n.getSpawn()!.getX()==88347);var a=Lone(t,84,At(chief.getX()+50,chief.getY(),chief.getZ()));a.Toughness=900_000_000;
            var squad=t.Npcs(22782).Where(n=>n.isInMySpawnGroup(chief)).ToArray();Check(squad.Length>5,"recruits");
            Check(t.Until(()=>squad.Any(n=>n.getVariables().getInt("SOCIAL_ACTION_REMAINED_COUNT")>0),10*60_000,500),"recruits follow the drill");
            Kill(t,chief,a);Check(squad.All(n=>n.getVariables().getInt("BUSY_STATE")==1),"panic");Check(squad.Any(n=>n.isMoving()),"they scatter");t.Run(5_100);Check(squad.All(n=>n.getVariables().getInt("BUSY_STATE")==0),"calm after five seconds");
            a.World.setXYZ(Field.getX(),Field.getY(),Field.getZ());foreach(var n in squad)n.asAttackable()!.clearAggroList();Check(t.Until(()=>squad.All(n=>n.staysInSpawnLoc()),300_000,1000),"back in rank");
        });
        Add("SelMahumSquad","chef, campfire, dinner, feast, spoiled soup",()=>
        {
            var t=TestWorld.With(typeof(SelMahumSquad));t.Run(1000);var chef=t.Npcs(18908)[0];var a=Lone(t,84,Field);
            chef.getAI().setIntentionAttack(a.World);a.World.setXYZ(chef.getX()+30,chef.getY(),chef.getZ());Hit(t,chef,a,1);Same(1,chef.getVariables().getInt("BUSY_STATE"),"chef busy");t.Run(1500);
            var quick=t.Script<SelMahumSquad>();t.Run(61_000);int had=Drops(t,15492);quick.onKill(chef,a.World,false);Same(had,Drops(t,15492),"nothing after a minute");var other=t.Npcs(18908)[1];quick.onKill(other,a.World,false);Same(had+1,Drops(t,15492),"recipe for a quick kill");
            var fire=t.Npcs(18927)[0];quick.cancelScriptTimer("fire",fire);a.World.setXYZ(Field.getX(),Field.getY(),Field.getZ());var lead=Put(t,22786,fire,300);Check(lead.isRandomWalkingEnabled(),"leader wanders");
            t.W.Activate();fire.broadcastEvent("SCE_CAMPFIRE_START",600,null);Check(!lead.isRandomWalkingEnabled()&&lead.isMoving(),"goes to the fire");Check(t.Until(()=>lead.getDisplayEffect()==2,30_000),"sleeps by the fire");Same(15280,lead.getRightHandItem(),"weapon put away");
            t.W.Activate();fire.broadcastEvent("SCE_CAMPFIRE_END",600,null);Check(lead.isRandomWalkingEnabled(),"wakes");Same(15281,lead.getRightHandItem(),"weapon in hand");t.Run(4_000);lead.setXYZ(fire.getX()+300,fire.getY(),fire.getZ());lead.stopMove(null);
            var cook=Put(t,18908,fire,100);t.W.Activate();cook.broadcastEvent("SCE_DINNER_CHECK",300,null);var stove=t.Npcs(18933).MinBy(n=>n.calculateDistance2D(fire))!;t.Run(2_300);Check(!lead.isRandomWalkingEnabled(),"dinner call");
            Check(t.Until(()=>lead.getDisplayEffect()==1,30_000),"eats");a.World.setXYZ(stove.getX(),stove.getY(),stove.getZ());Cast(t,a,stove,9075);Same(a.World.getObjectId(),lead.getVariables().getInt("FULL_BARREL_REWARDING_PLAYER"),"spoiled soup");
        });
        Add("SilentValley","guards, treasure chest, curse, sack, clean up",()=>
        {
            var t=TestWorld.With(typeof(SilentValley));var a=Lone(t,84,Field);Lucky(12000,"one death in five hundred brings guards",_=>{var n=Put(t,20965,Field,200);t.Script<SilentValley>().onKill(n,a.World,false);n.deleteMe();return t.Npcs(18695).Count>0;});
            Same(3,t.Npcs(18694).Count,"three guards and their captain");t.Run(2_000);Check(t.Npcs(18694).All(n=>n.getHating(a.World)>0),"guards attack who they see");t.Run(9_000);var chest=t.Npc(18693);Check(chest.isInvul(),"chest");
            Hit(t,chest,a,1);Check(chest.isScriptValue(1),"curse");t.Run(5_000);Check(a.World.isAffectedBySkill(6033),"betrayal");
            Lucky(300,"sack",_=>{Hit(t,chest,a,1);return Drops(t,13799)==1;});Check(chest.isDead(),"chest is spent");t.Run(61_000);Same(0,t.Npcs(18694).Count(n=>!n.isDead()),"guards leave in a minute");
            Put(t,18693,Field,60);var g=Put(t,18694,Field,90);t.Run(301_000,1000);Check(g.isDead()||!g.Present,"an untouched chest vanishes after five minutes");
        });
        Add("StakatoNest","nurse and baby, male and female, devouring, chief from a cocoon",()=>
        {
            var t=TestWorld.With(typeof(StakatoNest));t.Run(1000);var a=Lone(t,84,Field);
            Npc With(int id,int minion){var n=Put(t,id,Field,100);t.W.Activate();if(!n.hasMinions())MinionList.spawnMinion(n,minion);return n;}
            var nurse=With(22630,22632);Kill(t,nurse,a);Same(3,t.Npcs(22629).Count(n=>Near(n,Field.getX(),Field.getY(),900)),"three captains for a nurse");
            nurse=With(22630,22632);foreach(var b in nurse.getMinionList().getSpawnedMinions().ToArray())Kill(t,b,a);t.Run(5_100);Check(!nurse.Present&&t.Npcs(22631).Any(n=>n.getHating(a.World)>0),"angry nurse");
            var male=With(22621,22620);Kill(t,male,a);Same(3,t.Npcs(22619).Count(n=>Near(n,Field.getX(),Field.getY(),900)),"three guards for a male");
            male=With(22621,22620);foreach(var b in male.getMinionList().getSpawnedMinions().ToArray())Kill(t,b,a);t.Run(5_100);Check(!male.Present&&t.Npcs(22622).Any(n=>n.getHating(a.World)>0),"angry male");
            var lead=With(22625,22626);lead.setCurrentHp(lead.getMaxHp()*.2);int mates=lead.getMinionList().getSpawnedMinionCount();Lucky(200,"leader devours a follower",_=>{Hit(t,lead,a,1);return lead.getMinionList().getSpawnedMinionCount()<mates;});Check(lead.getCurrentHp()>lead.getMaxHp()*.25,"and heals");
            var cocoon=Put(t,18793,Field,40);Cast(t,a,cocoon,2905);var chief=t.Npcs(25667).First(n=>Near(n,Field.getX()+40,Field.getY()));var mate=Lone(t,83,Field);TestWorld.Party(a,mate);Kill(t,chief,a);Check(new[]{a,mate}.All(s=>Bag(s,14833)+Bag(s,14834)==1),"a cocoon for each member");
        });
    }
}
