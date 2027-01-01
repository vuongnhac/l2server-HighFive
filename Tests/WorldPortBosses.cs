using HighFiveWorld;

internal static partial class WorldPortChecks
{
    static void Bosses()
    {
        Add("Antharas","entry, channel rules, wake after 20 minutes, minions, shared HP, death, cube, respawn",()=>
        {
            var t=TestWorld.With(typeof(Antharas));var heart=t.Npc(13001);
            var door=new HighFiveWorld.Location(heart.getX(),heart.getY(),heart.getZ());
            var a=t.Join("Alpha",85,door);var b=t.Join("Beta",85,door);var c=t.Join("Gamma",85,door);var d=t.Join("Delta",85,door);
            foreach(var s in new[]{a,b,c,d}){s.Toughness=50_000_000;s.Hp=s.MaxHp;}
            Check(Ask(t,"ENTER",heart,a)!.Length>0&&!Near(a.World,180000,114800,1500),"no stone, no entry");
            Same(0,Boss(t,29068),"asleep");
            Channel(TestWorld.Party(a,b),TestWorld.Party(c,d));
            b.Q.P.Grant(3865,1);
            Ask(t,"ENTER",heart,b);Check(!Near(b.World,180000,114800,1500),"only the channel leader may enter");
            a.Q.P.Grant(3865,1);Ask(t,"ENTER",heart,a);
            foreach(var s in new[]{a,b,c,d})Check(s.World.getX() is >=179700 and <=180400&&s.World.getY() is >=113800 and <=115900,s.Q.Name+" moved to the nest");
            Same(1L,Bag(a,3865),"the stone is not used up");
            Same(1,Boss(t,29068),"waiting");
            var boss=t.Npc(29068);
            t.Run(19*60_000+50_000,1000);Same(1,Boss(t,29068),"still waiting");
            t.Run(15_000);Same(2,Boss(t,29068),"awake after 20 minutes");Check(Near(boss,181323,114850,400),"at the nest");
            Check(Ask(t,"ENTER",heart,c)!.Length>0,"closed while the fight lasts");
            t.Run(40_000);Check(!boss.isCoreAIDisabled(),"cinematic over");
            Same(0,t.Npcs(29069).Count,"no minion yet");
            // The dragon's fear makes people run, and whoever strikes from outside the nest is sent to Giran.
            for(int i=0;i<6;i++){a.World.Place(180000,114800,-7709);t.Run(500);Hit(t,boss,a,1000);t.Run(59_500,500);}a.World.Place(180000,114800,-7709);c.World.Place(180000,114900,-7709);t.Run(500);
            Check(t.Npcs(29069).Count==1&&t.Npcs(29190).Count==1,"a Behemoth and a Tarasque after five minutes");
            double before=boss.getCurrentHp();Hit(t,boss,a,5000);Hit(t,boss,c,7000);
            Check(Math.Abs(before-boss.getCurrentHp()-12000)<1,"two parties hurt one boss");
            Check(Told(a,ServerPackets.STATUS_UPDATE)&&Told(d,ServerPackets.STATUS_UPDATE)||a.World.getTarget()!=boss,"HP reaches both");
            foreach(var s in new[]{b,c,d})s.World.Place(boss.getX()+150,boss.getY(),boss.getZ());a.World.Place(boss.getX()+100,boss.getY(),boss.getZ());
            long exp=b.Q.P.Xp,far=d.Q.P.Xp;
            Kill(t,boss,a);
            Same(3,Boss(t,29068),"dead");Same(1,t.Npcs(31859).Count,"exit cube");Same(0,t.Npcs(29069).Count,"minions gone");
            Check(b.Q.P.Xp>exp&&d.Q.P.Xp>far,"the whole channel earns");
            Check(!boss.doDie(a.World)&&t.Npcs(31859).Count==1,"no second death, no second reward");
            Ask(t,"EXIT",t.Npc(31859),b);Check(b.World.getX() is >=79800 and <=80400,"exit to Giran");
            t.Run(901_000,1000);Check(a.World.getX() is >=79800 and <=80400,"nest cleared after 15 minutes");Same(0,t.Npcs(31859).Count,"cube gone");
            long wait=GrandBossManager.getInstance().getStatSet(29068)!.getLong("respawn_time")-GameWorld.Millis;
            Check(wait>95.5*3600000&&wait<144*3600000,"respawn in 120 ± 24 hours");
            t=Restart(t,typeof(Antharas));Same(3,Boss(t,29068),"still dead after a restart");Same(0,t.Npcs(29068).Count,"no boss after a restart");
            t.Run(wait+120_000,60_000);Same(0,Boss(t,29068),"back");Same(1,t.Npcs(29068).Count,"one boss");
        });
        Add("Antharas","15 minutes without an attack send everybody out; a fight survives a restart",()=>
        {
            var t=TestWorld.With(typeof(Antharas));var a=t.Join("Alpha",85,At(180000,114800,-7709));a.Toughness=500_000_000;a.Hp=a.MaxHp;
            t.W.Activate();t.Script<Antharas>().notifyEvent("SPAWN_ANTHARAS",null!,null!);t.Run(60_000);
            var boss=t.Npc(29068);Hit(t,boss,a,1_000_000);double hp=boss.getCurrentHp();
            var u=Restart(t,typeof(Antharas));Same(2,Boss(u,29068),"fight restored");
            Check(Math.Abs(u.Npc(29068).getCurrentHp()-hp)<hp*.01,"HP restored");
            t.W.Activate();a.World.Place(180000,114800,-7709);
            t.Until(()=>Boss(t,29068)==0,40*60_000,1000);
            Same(0,Boss(t,29068),"asleep again");Check(!Near(a.World,180000,114800,4000),"thrown out");
        });
        Add("Baium","fabric, wake, gift kill, archangels, death, statue, respawn and restart",()=>
        {
            var t=TestWorld.With(typeof(Baium));var vortex=t.Npc(31862);
            var a=t.Join("Alpha",80,vortex);var b=t.Join("Beta",80,At(114077,15882,10078));
            Ask(t,"ENTER",vortex,a);Check(Near(a.World,vortex.getX(),vortex.getY(),1),"no fabric, no entry");
            a.Q.P.Grant(4295,1);Ask(t,"ENTER",vortex,a);Check(Near(a.World,114077,15882,1),"inside");Same(0L,Bag(a,4295),"fabric used");
            b.Toughness=100_000_000;b.Hp=b.MaxHp;
            var stone=t.Npc(29025);Ask(t,"WAKE_UP",stone,a);Ask(t,"WAKE_UP",stone,b);
            Same(1,t.Npcs(29020).Count,"one Baium for two callers");Same(0,t.Npcs(29025).Count,"statue gone");Same(2,Boss(t,29020),"fight");
            var boss=t.Npc(29020);
            t.Run(26_100,100);Check(Near(a.World,115910,17337,60),"the waker is pulled over");
            t.Run(9_000);Check(a.World.isDead(),"and killed by Baium's gift");
            t.Run(5_000);Same(5,t.Npcs(29021).Count,"five archangels");Check(!boss.isCoreAIDisabled(),"Baium fights");
            t.Run(20_000);Check(t.Npcs(29021).Any(n=>n.getTarget()!=null),"archangels choose a target");
            b.World.Place(115500,16900,10078);Hit(t,boss,b,2000);
            Ask(t,"ENTER",vortex,b);Check(!Near(b.World,114077,15882,1),"closed during the fight");
            var fight=Restart(t,typeof(Baium));Same(5,fight.Npcs(29021).Count,"archangels after a restart");Same(1,fight.Npcs(29020).Count,"Baium after a restart");
            Kill(t,boss,b);Same(3,Boss(t,29020),"dead");Same(1,t.Npcs(31842).Count,"cube");
            t.Run(6_000);
            t.Run(901_000,1000);Check(!Near(b.World,115500,16900,3000),"cleared");Same(0,t.Npcs(29021).Count,"no archangel left");
            var dead=Restart(t,typeof(Baium));Same(0,dead.Npcs(29025).Count,"no statue while dead");
            t.Run(124*3600_000L,60_000);Same(0,Boss(t,29020),"alive");Same(1,t.Npcs(29025).Count,"statue back");
        });
        Add("Baium","30 idle minutes put Baium back to sleep",()=>
        {
            var t=TestWorld.With(typeof(Baium));var b=t.Join("Beta",80,At(114077,15882,10078));b.Toughness=500_000_000;b.Hp=b.MaxHp;
            Ask(t,"WAKE_UP",t.Npc(29025),b);t.Run(45_000);t.W.Leave(b.World);
            t.Until(()=>Boss(t,29020)==0,40*60_000,1000);Same(0,Boss(t,29020),"asleep");Same(1,t.Npcs(29025).Count,"statue");Same(0,t.Npcs(29020).Count,"Baium gone");
        });
        Add("Valakas","dormant, wait, cinematic, skills, death, cubes, respawn, restart",()=>
        {
            var save=new WorldSave();save.Bosses[29028]=new(){Status=1,X=-105200,Y=-253104,Z=-15264,Hp=1e9,Mp=1e6};
            var t=new TestWorld(x=>x==typeof(Valakas),save);var boss=t.Npc(29028);
            Check(boss.isInvul()&&Near(boss,220963,-104895),"hidden");
            var a=t.Join("Alpha",85,At(212852,-114842,-1632));a.Toughness=500_000_000;a.Hp=a.MaxHp;
            BossZone lair=ZoneManager.getInstance().getZoneById<BossZone>(12010)!;lair.allowPlayerEntry(a.World,3600);
            t.Run(29*60_000,1000);Check(Near(boss,220963,-104895),"waits half an hour");
            t.Run(62_000);Check(Near(boss,212852,-114842,1500),"in the lair");
            t.Run(27_000);Same(2,Boss(t,29028),"fighting");Check(!boss.isInvul(),"can be hurt");
            Hit(t,boss,a,boss.getMaxHp()*.8);
            t.Until(()=>boss.isAffectedBySkill(4691),70_000);Check(boss.isAffectedBySkill(4691),"regeneration buff");
            Same(4,boss.getEffectList().getBuffInfoBySkillId(4691)!.getSkill().getLevel(),"level by HP");
            Check(t.Until(()=>boss.isCastingNow(),60_000),"casts");
            Kill(t,boss,a);Same(3,Boss(t,29028),"dead");t.Run(17_000);
            Same(15,t.Npcs(31759).Count,"fifteen cubes");
            long until=GrandBossManager.getInstance().getStatSet(29028)!.getLong("respawn_time")-GameWorld.Millis;
            Check(until>95*3600000L&&until<145*3600000L,"respawn time");
            t.Run(901_000,1000);Check(!Near(a.World,212852,-114842,4000),"lair emptied");
            t=Restart(t,typeof(Valakas));Same(0,t.Npcs(29028).Count,"stays dead");
            t.Run(until+60_000,60_000);Same(1,t.Npcs(29028).Count,"returns");Same(0,Boss(t,29028),"dormant");
        });
        Add("Valakas","the staff walks into the lair and strikes from anywhere, players do not",()=>
        {
            foreach(bool staff in new[]{false,true})foreach(bool lair in new[]{true,false})
            {
                string who=(staff?"staff ":"player ")+(lair?"in the lair":"outside");
                var save=new WorldSave();save.Bosses[29028]=new(){Status=0,X=-105200,Y=-253104,Z=-15264,Hp=1e9,Mp=1e6};
                var t=new TestWorld(x=>x==typeof(Valakas),save);var boss=t.Npc(29028);
                var a=t.Join("Alpha",85,lair?At(boss.X+100,boss.Y,boss.Z):At(150037,-57255,-2976),0,new HighFiveQuests.Progress{Xp=Realm.Data.ExpForLevel(85),AccessLevel=staff?100:0});
                t.Run(1000);Same(staff&&lair,Near(a.World,boss.X,boss.Y),who+": beside the boss");
                Kill(t,boss,a);t.Run(20_000);
                Same(!staff,a.World.isDead(),who+": dead");Same(3,Boss(t,29028),who+": boss dead");
            }
        });
        Add("Beleth","zone starts the fight, 32 clones, five rounds, the real one, ring once",()=>
        {
            var save=new WorldSave();save.Bosses[29118]=new(){Status=0,Hp=1,Mp=1};
            var t=new TestWorld(x=>x==typeof(Beleth),save);
            t.W.Activate();GrandBossManager.getInstance().setStatus(29118,1);
            var a=t.Join("Alpha",85,At(16323,213059,-9357));var b=t.Join("Beta",85,At(16323,212900,-9357));
            foreach(var s in new[]{a,b}){s.Toughness=500_000_000;s.Hp=s.MaxHp;}
            TestWorld.Party(a,b);
            t.Run(1000);Same(2,Boss(t,29118),"fight begins on entry");
            t.Run(300_000,1000);Check(a.World.isImmobilized(),"held during the show");
            t.Run(80_000);Check(!a.World.isImmobilized(),"released");Same(0,t.Npcs(29119).Count,"stage cleared");
            t.Run(62_000);Same(32,t.Npcs(29119).Count,"32 clones");
            for(int round=1;round<=5;round++)
            {
                int allowed=(int)typeof(Beleth).GetField("_allowedObjId",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(t.Script<Beleth>())!;
                var wrong=t.Npcs(29119).First(n=>n.ObjectId!=allowed);Kill(t,wrong,a);Check(t.Npcs(29119).Count>=31,"a wrong clone changes nothing");
                Kill(t,t.Npcs(29119).First(n=>n.ObjectId==allowed),a);
                Check(t.Npcs(29119).Count(n=>!n.isDead())==0,"the right one clears the round "+round);
                t.Run(61_000);if(round<5)Same(32,t.Npcs(29119).Count(n=>!n.isDead()),"next round "+round);
            }
            var real=t.Npc(29118);Kill(t,real,b);Same(3,Boss(t,29118),"dead");
            t.Run(30_000);var coffin=t.Npc(32470);
            t.W.Activate();var script=t.Script<Beleth>();
            script.notifyTalk(coffin,b.World);Same(0L,Bag(b,10314),"only the party leader");
            script.notifyTalk(coffin,a.World);script.notifyTalk(coffin,a.World);Same(1L,Bag(a,10314),"one ring");
            t.Run(10_000);Check(!a.World.isImmobilized(),"free again");
            t=Restart(t,typeof(Beleth));Same(3,Boss(t,29118),"dead after a restart");
            t.Run(145*3600_000L,60_000);Same(0,Boss(t,29118),"unlocked");
        });
        Add("DrChaos","paranoia, golem, idle return, death, restart",()=>
        {
            var t=TestWorld.With(typeof(DrChaos));var doc=t.Npc(32033);var a=t.Join("Alpha",80,doc);a.Toughness=50_000_000;a.Hp=a.MaxHp;
            t.W.Activate();t.Script<DrChaos>().notifyFirstTalk(doc,a.World);Check(a.Page.Contains("Doctor Chaos"),"speaks");
            t.Run(29_000);Same(1,Boss(t,25512),"angry within 30 seconds of company");
            t.Run(18_000);var golem=t.Npc(25512);Same(0,t.Npcs(32033).Count,"in the machine");
            Hit(t,golem,a,5000);double hp=golem.getCurrentHp();
            var again=Restart(t,typeof(DrChaos));Check(Math.Abs(again.Npc(25512).getCurrentHp()-hp)<hp*.02,"golem restored");
            again.Run(32*60_000,1000);Same(1,again.Npcs(32033).Count,"idle golem turns back");Same(0,Boss(again,25512),"normal");Same(0,again.Npcs(25512).Count,"golem gone");
            Kill(t,golem,a);Same(2,Boss(t,25512),"dead");long wait=GrandBossManager.getInstance().getStatSet(25512)!.getLong("respawn_time")-GameWorld.Millis;
            Check(wait>=12*3600000L-1&&wait<=60*3600000L,"36 ± 24 hours");
            t=Restart(t,typeof(DrChaos));Same(0,t.Npcs(32033).Count,"absent while dead");
            t.Run(wait+60_000,60_000);Same(1,t.Npcs(32033).Count,"back");
        });
        Add("Sailren","party of the leader, waves, cinematic, cube, cooldown over a restart, timeout",()=>
        {
            var t=TestWorld.With(typeof(Sailren));var statue=t.Npc(32109);
            var a=t.Join("Alpha",80,statue);var b=t.Join("Beta",80,statue);foreach(var s in new[]{a,b}){s.Toughness=50_000_000;s.Hp=s.MaxHp;}
            a.Q.P.Grant(8784,2);Ask(t,"ENTER",statue,a);Same(2L,Bag(a,8784),"alone: refused");
            TestWorld.Party(a,b);Ask(t,"ENTER",statue,b);Same(2L,Bag(a,8784),"member: refused");
            Ask(t,"ENTER",statue,a);Same(1L,Bag(a,8784),"one Gazkh");Check(Near(a.World,27549,-6638)&&Near(b.World,27549,-6638),"both inside");
            t.Run(59_000);
            List<Npc> Here(int id)=>[..t.Npcs(id).Where(n=>!n.isDead()&&Near(n,27400,-6700,900))];
            Same(0,Here(22218).Count,"a minute of peace");t.Run(2_000);Same(3,Here(22218).Count,"three velociraptors");
            foreach(var n in Here(22218))Kill(t,n,a);Same(1,Here(22199).Count,"a pterosaur");
            Kill(t,Here(22199)[0],b);Kill(t,Here(22217)[0],a);t.Run(179_000);Same(0,t.Npcs(29065).Count,"three minutes");
            t.Run(2_000);var boss=t.Npc(29065);Check(boss.isInvul(),"untouchable during the cinematic");t.Run(25_000);Check(!boss.isInvul(),"then not");
            Kill(t,boss,a);Same(1,t.Npcs(32107).Count,"cube");statue=t.Npc(32109);
            Ask(t,"ENTER",statue,a);Same(1L,Bag(a,8784),"closed for an hour");
            var next=Restart(t,typeof(Sailren));t.Run(301_000,1000);Check(!Near(a.World,27549,-6638,1500),"thrown out after five minutes");
            t=next;statue=t.Npc(32109);a=t.Join("Alpha",80,statue);b=t.Join("Beta",80,statue);TestWorld.Party(a,b);a.Q.P.Grant(8784,1);
            Ask(t,"ENTER",statue,a);Same(1L,Bag(a,8784),"still closed after a restart");
            t.Run(3_601_000,1000);Ask(t,"ENTER",statue,a);Same(0L,Bag(a,8784),"open after an hour");
            t.Until(()=>!Near(a.World,27549,-6638,1500),20*60_000,1000);Check(!Near(a.World,27549,-6638,1500),"10 idle minutes end the raid");
        });
        Add("SeerUgoros","pass, attack, weeds heal, kill reward by weeds, expulsion, return",()=>
        {
            var t=TestWorld.With(typeof(SeerUgoros));t.Run(61_000);var boss=t.Npc(18863);var gate=t.Npc(32740);
            var a=t.Join("Alpha",82,gate);a.Toughness=5_000_000;a.Hp=a.MaxHp;
            Ask(t,"teleportInside",gate,a);Check(!Near(a.World,95984,85692,50),"no pass");
            a.Q.P.Grant(15496,1);a.Q.P.Stages[288]=1;Ask(t,"teleportInside",gate,a);
            Check(Near(a.World,95984,85692,50)&&Bag(a,15496)==0,"inside for one pass");
            t.Run(4_000);Check(boss.getTarget()!=null,"attacks");
            t.Run(6_000);Kill(t,boss,a);t.Run(51_000);Check(Near(a.World,94763,83562,50),"expelled");
            Check(Bag(a,15497)+Bag(a,15498)==1,"one lizard scale");
            t.Run(10_000);Same(1,t.Npcs(18863).Count(n=>!n.isDead()),"returns after a minute");
        });
        Add("LastImperialTomb","channel of nine, rooms, Frintezza, two forms, portraits, exit",()=>
        {
            var t=new TestWorld(x=>x==typeof(LastImperialTomb)||x==typeof(ScarletVanHalisha));var guide=t.Npc(32011);
            var all=Enumerable.Range(0,9).Select(i=>t.Join("Raider"+i,85,guide)).ToArray();
            foreach(var s in all){s.Toughness=900_000_000;s.Hp=s.MaxHp;}
            var tomb=t.Script<LastImperialTomb>();var lead=all[0];
            void Talk(TestSession s){t.W.Activate();tomb.notifyTalk(guide,s.World);}
            Talk(lead);Same(0,lead.World.InstanceId,"no party");
            var first=TestWorld.Party(all[..5]);Talk(lead);Same(0,lead.World.InstanceId,"no channel");
            Channel(first,TestWorld.Party(all[5..]));Talk(lead);Same(0,lead.World.InstanceId,"no scroll");
            lead.Q.P.Grant(8073,1);all[3].Q.P.Grant(8556,4);Talk(all[5]);Same(0,all[5].World.InstanceId,"only the channel leader");
            Talk(lead);int id=lead.World.InstanceId;Check(id>0&&all.All(s=>s.World.InstanceId==id),"nine in one tomb");
            Same(0L,Bag(lead,8073),"scroll used");Same(0L,Bag(all[3],8556),"old dewdrops taken");
            var world=lead.World.getWorldInstance()!;
            Kill(t,world.getNpc(18328)!,lead);Same(1,world.getStatus(),"alarm");Check(world.getDoor(17130051)!.isOpen(),"doors open");
            Npc[] Left(params int[] ids){t.W.Activate();return[..world.getAliveNpcs(ids).Where(n=>!n.isDead())];}
            void Room(int next,params int[] ids){for(int i=0;i<200&&world.getStatus()<next;i++)foreach(var n in Left(ids))if(!n.isDead())Kill(t,n,all[i%9]);Same(next,world.getStatus(),"room "+next);}
            Check(Left(18329,18330,18331,18332,18333).Length>10,"first room");
            Room(2,18329,18330,18331,18332,18333);Room(3,18339);Room(4,18334,18335,18336,18337,18338);
            lead.World.setXYZ(-87773,-151624,-9168);t.Run(599_000,1000);Check(world.getNpc(29045)==null,"ten minutes");
            t.Run(100_000);Check(world.getNpc(29045)!=null&&world.getNpc(29046)!=null,"Frintezza and Halisha");
            Same(4,Left(29048,29049).Length,"portraits");
            t.Until(()=>!world.getNpc(29046)!.isInvul(),20_000);Check(!world.getDoor(17130051)!.isOpen(),"doors shut");
            int demons=Left(29050,29051).Length;Check(demons>=4,"demons");t.Run(45_000);Check(Left(29050,29051).Length>demons||demons>=24,"portraits call more");
            foreach(var n in Left(29048,29049))Kill(t,n,lead);int most=Left(29050,29051).Length;t.Run(45_000);Same(most,Left(29050,29051).Length,"no portrait, no new demon");
            var form=world.getNpc(29046)!;foreach(var s in all)s.World.setXYZ(form.getX()+200,form.getY(),form.getZ());
            Hit(t,form,lead,form.getMaxHp()*.5);Hit(t,form,lead,10);t.Run(2_000);Check(form.isScriptValue(1),"first change");
            Hit(t,form,all[6],form.getMaxHp()*.4);Hit(t,form,all[6],10);t.Run(50_000);var second=world.getNpc(29047);Check(second!=null&&world.getNpc(29046)==null,"second form");
            Check(!second!.isInvul(),"fights again");t.Run(5_000);
            Kill(t,second,lead);t.Run(9_000);Check(world.getNpc(29045)?.isDead()!=false,"Frintezza falls");
            t.W.Activate();Same(0,t.W.Save.Reenter.Values.Sum(v=>v.Count),"the instance file asks for no lock");
            t.Run(20_000);var cube=world.getNpc(29061)!;tomb.notifyTalk(cube,lead.World);Same(0,lead.World.InstanceId,"cube leads out");
            t.Run(30*60_000,5000);Check(all.All(s=>s.World.InstanceId==0),"everybody out when it closes");
        });
        Add("ScarletVanHalisha","chooses skills by form inside the tomb",()=>
        {
            var t=new TestWorld(x=>x==typeof(LastImperialTomb)||x==typeof(ScarletVanHalisha));t.W.Activate();
            var a=t.Join("Alpha",85,At(-87789,-153295,-9176));a.Toughness=900_000_000;a.Hp=a.MaxHp;
            var world=InstanceManager.getInstance().createInstance(InstanceManager.getInstance().getInstanceTemplate(136)!,a.World)!;world.addAllowed(a.World);
            a.World.teleToLocation(At(-87789,-153295,-9176),world);
            foreach(int form in new[]{29046,29047})
            {
                t.W.Activate();var n=WorldScript.addSpawn(form,a.World.getLocation(),false,0,false,world.getId())!;var used=new HashSet<int>();
                Hit(t,n,a,100);for(int i=0;i<240;i++){t.Run(250);if(n.isCastingNow())used.Add(n.Casting!.getId());if(i%8==0)Hit(t,n,a,10);}
                Check(used.Count>=2,$"form {form} used {string.Join(',',used)}");n.deleteMe();
            }
            Check(t.W.Events.Calls.Keys.Any(k=>k.Script=="ScarletVanHalisha"&&k.Hook==Hook.SPELL_FINISHED),"spell hook");
        });
    }
}
