using HighFiveQuests;
using HighFiveWorld;
using M=SystemMessageId;
using ZoneId=HighFiveWorld.ZoneId;
using Npc=HighFiveWorld.Npc;
using Location=HighFiveWorld.Location;

/// <summary>Switches of the configuration that stay off as shipped, and what they turn on.</summary>
internal static partial class WorldPortChecks
{
    static void Greet(TestWorld t,Seat s,Npc n)
    {
        s.Packets.Clear();for(int i=0;i<2;i++)s.Send(ClientPackets.ACTION,n.ObjectId,s.Hero.X,s.Hero.Y,s.Hero.Z,(byte)0);Pass(t,500,s);
    }
    static string Click(TestWorld t,Seat s,Npc n,string link){s.Packets.Clear();Asks(s,$"npc_{n.ObjectId}_{link}");Pass(t,100,s);return s.Packets.Any(p=>p[0]==(byte)ServerPackets.NPC_HTML_MESSAGE)?s.Page():"";}
    static void Switches()
    {
        Add("Switches","the scheme buffer blesses by skill, by set and at once",()=>Tuned(typeof(SchemeBufferConfig),"Custom/SchemeBuffer.ini",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",80,Giran);var n=Put(t,50008,Giran,30);Pass(t,1000,a);Greet(t,a,n);Check(a.Page().Contains("Macro Support"),"menu: "+a.Page());
            string page=Click(t,a,n,"manual;Buffs;1;me");Check(page.Contains("castbuff;1035;Buffs;1;me")&&page.Contains("manual;Buffs;2;me")&&!page.Contains('%'),page);
            Click(t,a,n,"castbuff;1035;Buffs;1;me");Check(a.World.isAffectedBySkill(1035),"blessed");
            Check(Click(t,a,n,"menu").Contains("Auto Buff"),"back");Check(Click(t,a,n,"support").Contains("haven't defined"),"no sets");
            page=Click(t,a,n,"createscheme War");Check(page.Contains("War [0 skill(s)]"),page);Click(t,a,n,"createscheme Two");Check(Hears(a,"Maximum schemes"),"one is enough");
            page=Click(t,a,n,"editschemes;Buffs;War;1");Check(page.Contains("0 / ")&&page.Contains("skillselect;Buffs;War;1036;1"),page);
            page=Click(t,a,n,"skillselect;Buffs;War;1036;1");Check(page.Contains("skillunselect;Buffs;War;1036;1"),"chosen");Same(1036,a.World.P.BuffSchemes["War"].Single(),"kept");
            Click(t,a,n,"support");Click(t,a,n,"givebuffs;War;100");Check(!a.World.isAffectedBySkill(1036),"too poor");Give(a,57,150);Click(t,a,n,"givebuffs;War;100");Check(a.World.isAffectedBySkill(1036),"by the set");Same(50L,Has(a,57),"paid");
            Click(t,a,n,"givebuffs;War;100;pet");Check(Hears(a,"don't have a pet"),"no pet");
            Check(!Asks(a,$"npc_{n.ObjectId}_castbuff;1;Buffs;1;me")||!a.World.isAffectedBySkill(1),"only what is offered");Click(t,a,n,"deletescheme;War");Same(0,a.World.P.BuffSchemes.Count,"gone");
            Click(t,a,n,"menu");Click(t,a,n,"cleanup");Check(!a.World.isAffectedBySkill(1036),"clean");a.World.setCurrentHp(10);Click(t,a,n,"heal");Check(a.World.getCurrentHp()>=a.World.getMaxHp()-1,"healed");
            Click(t,a,n,"autobuff;me");Check(a.World.Effects.Active.Count>5,"all at once");
        },("BufferMaxSchemesPerChar","1"),("BufferStaticCostPerBuff","100")));
        Add("Switches","goods in the warehouse come by kind and order",()=>Tuned(typeof(WarehouseSortingConfig),"Custom/WarehouseSorting.ini",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",80,Giran);var n=Put(t,30005,Giran,30);Pass(t,1000,a);
            foreach(var (id,count) in new[]{(1,1L),(2,1L),(57,100L),(1864,5L),(1865,5L),(736,2L),(1666,1L)})a.World.P.Warehouse.Add(id,count);
            int[] List(string kind,string order)=>[..Depot.Sorted(a.World.P.Warehouse.Items,kind,order).Select(i=>i.Id)];
            Same("57,2,1",string.Join(',',List("WEAPON","A2Z")),"weapons: "+string.Join(',',List("WEAPON","A2Z").Select(i=>ItemData.getInstance().getTemplate(i)!.getName())));
            Same("57,1,2",string.Join(',',List("WEAPON","Z2A")),"backwards");Same("57,1864,1865",string.Join(',',List("MATERIAL","A2Z")),"materials");Same("57,736",string.Join(',',List("SCROLL","A2Z")),"scrolls");Same(7,List("ALL","GRADE").Length,"all");
            Greet(t,a,n);Click(t,a,n,"Chat 1");string page=Click(t,a,n,"WithdrawP");Check(page.Contains("WithdrawSortedP WEAPON A2Z"),"kinds: "+page);a.Packets.Clear();Asks(a,$"npc_{n.ObjectId}_WithdrawSortedP WEAPON A2Z");a.Turn();
            var sent=a.Packets.Single(p=>p[0]==(byte)ServerPackets.WAREHOUSE_WITHDRAW_LIST);Same(3,(int)BitConverter.ToInt16(sent,11),"three rows");
        },("EnableWarehouseSortingPrivate","True")));
        Add("Switches","bots can be reported, a few times a day, and are hindered in the end",()=>
        {
            var t=TestWorld.With();var all=Two(t,60,0,Steppe);var (a,b)=(all[0],all[1]);a.World.Address="10.0.0.1";b.World.Address="10.0.0.2";
            bool Report(Seat s,Seat on){t.W.Activate();s.Packets.Clear();s.World.setTarget(on.World);bool ok=BotReports.Report(s.World);s.Turn();return ok;}
            Check(!Report(a,b)&&Said(a,M.YOU_CANNOT_REPORT_A_CHARACTER_WHO_HAS_NOT_ACQUIRED_ANY_EXP_AFTER_CONNECTING),"has done nothing yet");b.World.addExpAndSp(10,0);
            Check(Report(a,b)&&Said(a,M.C1_WAS_REPORTED_AS_A_BOT),"reported");Check(t.W.Save.BotReports[b.Hero.Id].ContainsKey(a.Hero.Id),"written down");
            Check(!Report(a,b)&&Said(a,M.THIS_CHARACTER_CANNOT_MAKE_A_REPORT_THE_TARGET_HAS_ALREADY_BEEN_REPORTED_BY_EITHER_YOUR_CLAN_OR_ALLIANCE_OR_HAS_ALREADY_BEEN_REPORTED_FROM_YOUR_CURRENT_IP),"same address");
            a.World.Address="10.0.0.3";Check(!Report(a,b)&&Said(a,M.YOU_CANNOT_REPORT_THIS_PERSON_AGAIN_AT_THIS_TIME),"same person");a.World.addExpAndSp(10,0);Check(!Report(b,a)&&Said(b,M.YOU_HAVE_BEEN_REPORTED_AS_AN_ILLEGAL_PROGRAM_USER_AND_CANNOT_REPORT_OTHER_USERS),"bots do not report");
            for(int i=1;i<=23;i++)t.W.Save.BotReports[b.Hero.Id][-i]=0;var c=new Seat(t,"Cleo",60,Steppe);Pass(t,500,c);c.World.Address="10.0.0.9";Check(Report(c,b),"the 25th");Check(b.World.isAffectedBySkill(6038),"may not speak");b.Packets.Clear();b.Send(ClientPackets.SAY2,"hello",0);c.Turn();Check(!Hears(c,"hello"),"silent");
            b.Walk(Giran);Pass(t,500,b);Check(!Report(c,b)&&Said(c,M.YOU_CANNOT_REPORT_A_CHARACTER_WHO_IS_IN_A_PEACE_ZONE_OR_A_BATTLEFIELD),"not in town");
            Tuned(typeof(GeneralConfig),"General.ini",()=>{Check(!Report(c,b)&&Hears(c,"feature is disabled"),"off");},("EnableBotReportButton","False"));
        });
        Add("Switches","an animal may be rented for a while",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",60,Giran);var n=Put(t,30827,Giran,30);Pass(t,1000,a);Give(a,57,1000);t.W.Activate();Check(!NpcLinks.Run(a.World,n,"RentPet 11"),"not as shipped");
            Tuned(typeof(GeneralConfig),"General.ini",()=>
            {
                Greet(t,a,n);Check(a.Page().Contains("_RentPet"),"offered: "+a.Page());Check(Click(t,a,n,"RentPet").Contains("RentPet 11"),"prices");Click(t,a,n,"RentPet 1");Check(!a.World.isMounted(),"too dear");
                t.W.Activate();Check(PetStable.Run(a.World,n,"11"),"a strider");Check(a.World.isMounted(),"in the saddle");Same(100L,Has(a,57),"half the price");Pass(t,20000,a);Check(a.World.isMounted(),"still");Pass(t,12000,a);Check(!a.World.isMounted(),"over");
            },("AllowRentPet","True"));
        });
        Add("Switches","skills of another profession can be learned for more",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",20,Giran);Pass(t,500,a);var p=a.World;var tree=SkillTreeData.getInstance();var mage=(PlayerClass)10;t.W.Activate();
            var spell=tree.getAvailableSkills(p,mage).First(s=>s.getLevelUpSp()>0&&tree.getSkillLearn(AcquireSkillType.CLASS,s.getSkillId(),s.getSkillLevel(),p)==null);p.Lessons=mage;
            Check(tree.getSkillLearn(AcquireSkillType.CLASS,spell.getSkillId(),spell.getSkillLevel(),p)==null,"not as shipped");Same(spell.getLevelUpSp(),spell.SpFor(p),"usual price");
            Tuned(typeof(PlayerConfig),"Player.ini",()=>
            {
                Check(tree.getSkillLearn(AcquireSkillType.CLASS,spell.getSkillId(),spell.getSkillLevel(),p)==spell,"may learn");Same(spell.getLevelUpSp()*3,spell.SpFor(p),"three times the price");
                var trainer=Put(t,NpcTeaching(10,0),Giran,30);Greet(t,a,trainer);a.Packets.Clear();t.W.Activate();NpcLinks.Run(p,trainer,"SkillList");a.Turn();Check(a.Page().Contains("class Skills"),"classes: "+a.Page());
            },("AltGameSkillLearn","True"));
            static int NpcTeaching(params int[] jobs)=>Zone.Types.Values.First(s=>s.Kind=="Trainer"&&s.Pupils.Contains(0)).Id;
        });
        Add("Switches","nobody breathes under water for ever",()=>
        {
            var sea=ZoneManager.getInstance().All.First(z=>z.Marks.Contains(ZoneId.WATER));Location? at=null;
            for(int i=0;i<200&&at==null;i++){var r=sea.getRandomPoint();for(int h=-16000;h<=4000&&at==null;h+=50)if(sea.isInsideZone(new Location(r.getX(),r.getY(),h)))at=new(r.getX(),r.getY(),h);}
            var t=TestWorld.With();var a=new Seat(t,"Anna",60,at!);a.World.setInvisible(true);Pass(t,1000,a);Check(a.World.isInsideZone(ZoneId.WATER),"wet");Check(a.Got(ServerPackets.SETUP_GAUGE),"a gauge");Pass(t,50000,a);Check(a.World.getCurrentHp()>=a.World.getMaxHp()-1,"holds its breath");
            a.Packets.Clear();Pass(t,15000,a);Check(a.World.getCurrentHp()<a.World.getMaxHp()-1&&Said(a,M.YOU_HAVE_TAKEN_S1_DAMAGE_BECAUSE_YOU_WERE_UNABLE_TO_BREATHE),"drowns");
            a.Walk(Giran);a.Packets.Clear();Pass(t,1000,a);Check(a.Got(ServerPackets.SETUP_GAUGE)&&a.World.AirUntil==0,"air");
        });
        Add("Switches","cancelled blessings return",()=>
        {
            var t=TestWorld.With();var all=Two(t);var (a,b)=(all[0].World,all[1].World);var shield=SkillData.getInstance().getSkill(1040,3)!;
            void Cancel(){t.W.Activate();shield.applyEffects(b,b);var lost=b.Effects.Active.ToArray();b.stopAllEffects();CancelReturn.Plan(a,b,lost);Check(!b.isAffectedBySkill(1040),"gone");Pass(t,11000,all);}
            Cancel();Check(!b.isAffectedBySkill(1040),"for good as shipped");
            Tuned(typeof(CancelReturnConfig),"Custom/CancelReturn.ini",()=>{Cancel();Check(b.isAffectedBySkill(1040),"back");},([..Settings.Keys.Where(k=>k.Field=="CANCEL_RETURN_ON").Select(k=>(k.Name,"True")),..Settings.Keys.Where(k=>k.Field=="CANCEL_RETURN_PLAYER").Select(k=>(k.Name,"True"))]));
        });
        Add("Switches","too many characters from one address, and gear that cannot be",()=>
        {
            var t=TestWorld.With();var all=Two(t);var (a,b)=(all[0],all[1]);a.World.Address=b.World.Address="10.0.0.1";t.W.Activate();Check(Doorway.Crowded("10.0.0.1")==null,"no limit as shipped");
            Tuned(typeof(DualboxCheckConfig),"Custom/DualboxCheck.ini",()=>{Check(Doorway.Crowded("10.0.0.1")!=null,"two are enough");Check(Doorway.Crowded("10.0.0.2")==null,"others may");b.World.Detached=true;Check(Doorway.Crowded("10.0.0.1")==null,"stores do not count");b.World.Detached=false;},("DualboxCheckMaxPlayersPerIP","2"));
            var sword=Give(a,2);sword.Enchant=15;Check(!Doorway.Inspect(a.World),"fine");sword.Enchant=16;a.Packets.Clear();Check(Doorway.Inspect(a.World),"too good");a.Turn();Same(0L,Has(a,2),"taken");Check(Hears(a,"over-enchanted"),"told");
        });
        Add("Switches","the next restart is the first of those planned",()=>
        {
            var now=new DateTime(2026,12,2,9,30,0);Same(new DateTime(2026,12,9,8,0,0),ServerConfig.Soonest(now),"Wednesdays as shipped");
            Tuned(typeof(ServerConfig),"Server.ini",()=>
            {
                ServerConfig.Days=[];Same(new DateTime(2026,12,2,20,15,0),ServerConfig.Soonest(now),"this evening");ServerConfig.Days=[1];Same(new DateTime(2026,12,6,6,0,0),ServerConfig.Soonest(now),"Sunday");ServerConfig.Days=[];
                var t=TestWorld.With();t.W.Activate();int? code=null;t.W.Stop=c=>code=c;t.W.Service<Restarts>().Open();Check(t.W.Service<Restarts>().Next!=null,"announced");
                for(int i=0;i<26*60&&Closing.Left==null;i++){t.Run(60000,60000);t.W.Activate();}
                Check(Closing.Left!=null,"begins");t.Run(70000,1000);Check(code==2,"restart: "+code);
            },("ServerRestartScheduleEnabled","True"),("ServerRestartSchedule","20:15, 06:00"),("ServerRestartScheduleCountdown","60"));
            Load.Processor();Check(Load.Processor() is >=0 and <=100&&Load.Memory() is >0 and <100,"load");
            static void Same(DateTime want,DateTime? got,string what)=>Check(want==got,$"{what}: {want} {got}");
        });
        Add("Switches","players cannot help raid bosses when told so",()=>
        {
            bool Heals(){var t=TestWorld.With();var boss0=NpcData.getInstance().getTemplate(25001)!;var a=new Seat(t,"Anna",boss0.Level,Steppe);a.World.setInvisible(true);var boss=Put(t,25001,Steppe,100);Pass(t,500,a);t.W.Activate();boss.setCurrentHp(10);var heal=SkillData.getInstance().getSkill(1011,1)!;a.World.addSkill(heal,false);a.World.setTarget(boss);Check(SkillCaster.Cast(a.World,heal),"cast");Pass(t,12000,a);return boss.getCurrentHp()>110;}
            bool usual=Heals();Tuned(typeof(GrandBossConfig),"GrandBoss.ini",()=>Check(!Heals(),"no help"),("DisableRaidBossHealFromPlayers","True"));Check(usual,"as shipped");
        });
        Add("Switches","small ones: server time, news, hellbound, walkers, races, a workshop that stays",()=>
        {
            var t=TestWorld.With();var all=Two(t);var (a,b)=(all[0],all[1]);t.W.Activate();a.Packets.Clear();UserCommands.Run(a.World,77);a.Turn();Check(Hears(a,"Server time is"),"time");
            Check(!Speak(a,".hellbound").Contains("Hellbound "),"only words as shipped: "+Heard(a));Tuned(typeof(HellboundStatusConfig),"Custom/HellboundStatus.ini",()=>Check(Speak(a,".hellbound").Contains("Hellbound "),"told"),("HellboundStatus","True"));
            Tuned(typeof(WalkerBotProtectionConfig),"Custom/WalkerBotProtection.ini",()=>{t.W.Activate();a.Packets.Clear();a.Send(ClientPackets.SAY2,"USESKILL 1",2,"Bert");Check(Hears(a,"illegal action"),"caught");},("L2WalkerProtection","True"));
            Tuned(typeof(AllowedPlayerRacesConfig),"Custom/AllowedPlayerRaces.ini",()=>Check(!AllowedPlayerRacesConfig.Allows(4)&&AllowedPlayerRacesConfig.Allows(0),"no dwarves"),("AllowDwarf","False"));
            Tuned(typeof(PlayerConfig),"Player.ini",()=>{t.W.Activate();int recipe=Crafting.ByScroll(1666)!.Id;b.World.P.Recipes.Add(recipe);b.World.Shelf.Crafts[recipe]=77;Keepsakes.Store(b.World);b.World.Shelf.Crafts.Clear();Keepsakes.Restore(b.World);Same(77L,b.World.Shelf.Crafts[recipe],"kept");},("StoreRecipeShopList","True"));
            Tuned(typeof(GeneralConfig),"General.ini",()=>Tuned(typeof(ScreenWelcomeMessageConfig),"Custom/ScreenWelcomeMessage.ini",()=>{var c=new Seat(t,"Cleo",20,Giran);Pass(t,500,c);Check(c.GotEx(ServerPackets.EX_SHOW_SCREEN_MESSAGE)&&c.Got(ServerPackets.NPC_HTML_MESSAGE),"welcome and news");},("ScreenWelcomeMessageEnable","True")),("ShowServerNews","True"));
        });
        Add("Switches","a death nobody undoes ends the visit after an hour",()=>Tuned(typeof(PlayerConfig),"Player.ini",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",60,Giran);Pass(t,500,a);t.W.Activate();a.World.doDie(null);t.Run(3_590_000,5000);Check(!a.World.Kicked,"not yet");t.Run(20_000,1000);Check(a.World.Kicked,"gone");
        },("DisconnectAfterDeath","True")));
        Add("Switches","a party ends with its leader as shipped, or finds another",()=>
        {
            (bool,bool,bool) Left(){var t=TestWorld.With();var all=Crowd(t,40,Giran,"Anna","Bert","Cara");var party=Band(0,all);t.W.Activate();party.Leave(all[0].World.Q);return (all[0].World.Q.Group!=null,all[1].World.Q.Group!=null,party.isLeader(all[1].World.Q));}
            var usual=Left();Check(!usual.Item1&&!usual.Item2,"over");Tuned(typeof(PlayerConfig),"Player.ini",()=>{var (a,b,leads)=Left();Check(!a&&b&&leads,"Bert leads");},("AltLeavePartyLeader","True"));
        });
        Add("Switches","stores keep their distance, and songs can be dropped when allowed",()=>
        {
            var t=TestWorld.With();var all=Two(t,80,0,Market);var (a,b)=(all[0],all[1]);t.W.Activate();Check(Stores.MayOpen(a.World),"alone");b.World.SitDown();Check(!Stores.MayOpen(a.World),"too close");{b.World.StandUp();Pass(t,3000,all);t.W.Activate();}
            Tuned(typeof(PrivateStoreRangeConfig),"Custom/PrivateStoreRange.ini",()=>{b.World.SitDown();Check(Stores.MayOpen(a.World),"anywhere");{b.World.StandUp();Pass(t,3000,all);t.W.Activate();}},("ShopMinRangeFromPlayer","0"));
            var song=SkillData.getInstance().getSkill(264,1)!;song.applyEffects(a.World,a.World);void Drop()=>a.SendEx(ExClientPackets.REQUEST_DISPEL,a.Hero.Id,264,1);Drop();Check(a.World.isAffectedBySkill(264),"stays");
            Tuned(typeof(PlayerConfig),"Player.ini",()=>{Drop();Check(!a.World.isAffectedBySkill(264),"dropped");},("DanceCancelBuff","True"));
        });
        Add("Switches","inhabitants are made stronger by kind, and bosses announced",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",20,Steppe);var wolf=Put(t,20120,Steppe,200);Pass(t,500,a);int life=(int)wolf.getMaxHp();
            Tuned(typeof(NpcStatMultipliersConfig),"Custom/NpcStatMultipliers.ini",()=>Check(Math.Abs(wolf.getMaxHp()-life*3)<=3,$"three times: {life} {wolf.getMaxHp()}"),("EnableNpcStatMultipliers","True"),("MonsterHP","3"));
            t.W.Activate();a.Packets.Clear();var boss=Put(t,25001,Steppe,400);a.Turn();Check(!Hears(a,"has spawned"),"quiet as shipped");
            Tuned(typeof(BossAnnouncementsConfig),"Custom/BossAnnouncements.ini",()=>{a.Packets.Clear();Put(t,25001,Steppe,400);a.Turn();Check(Hears(a,"has spawned!"),"told");},[..Settings.Keys.Where(k=>k.Field=="RAIDBOSS_SPAWN_ANNOUNCEMENTS").Select(k=>(k.Name,"True"))]);
        });
        Add("Switches","rounds of the olympiad are as long as wanted",()=>
        {
            long Days(){var t=TestWorld.With();t.W.Activate();var games=t.W.Service<Olympiad>();games.Open();return (long)Math.Round((t.W.Save.Olympiad.End-GameWorld.Millis)/86400000.0);}
            Check(Days() is >=0 and <=31,"a month");Tuned(typeof(OlympiadConfig),"Olympiad.ini",()=>{long d=Days();Check(d is >=12 and <=14,"two weeks: "+d);},("OlympiadUseCustomPeriodSettings","True"),("OlympiadPeriod","WEEK"),("OlympiadPeriodMultiplier","2"));
        });
        Add("Switches","common monsters rise a little beside their place, people of the towns do not",()=>
        {
            var t=new TestWorld();
            var wild=NpcWithPoint(t,"Monster");var folk=NpcWithPoint(t,"Merchant");(int All,int Moved) still=default;Tuned(typeof(RandomSpawnsConfig),"Custom/RandomSpawns.ini",()=>still=NpcWithPoint(new TestWorld(),"Monster"),("EnableRandomMonsterSpawns","False"));
            // A few of those rising anywhere in an area happen to stand near a listed place.
            Check(wild.Moved>still.Moved*3,$"monsters: {wild}, switched off: {still}");Check(folk.All>50&&folk.Moved==0,$"merchants: {folk}");
            static (int All,int Moved) NpcWithPoint(TestWorld t,string kind)
            {
                var found=t.W.Objects.Values.OfType<Npc>().Where(n=>n.InstanceId==0&&n.Point!=null&&n.T.Kind==kind).ToArray();var fixedAt=Places.Value;int all=0,moved=0;
                foreach(var n in found)if(fixedAt.TryGetValue(n.getId(),out var spots)){all++;double d=spots.Min(s=>Math.Sqrt(Math.Pow(s.X-n.Point!.getX(),2)+Math.Pow(s.Y-n.Point.getY(),2)));if(d>0&&d<=150*Math.Sqrt(2)+1)moved++;}
                return (all,moved);
            }
        });
    }
    static readonly Lazy<Dictionary<int,(int X,int Y)[]>> Places=new(()=>Directory.GetFiles(Path.Combine(AppContext.BaseDirectory,"Data","spawns"),"*.xml",SearchOption.AllDirectories).SelectMany(f=>System.Xml.Linq.XElement.Load(f).Descendants("npc").Where(e=>e.Attribute("x")!=null))
        .GroupBy(e=>(int)e.Attribute("id")!).ToDictionary(g=>g.Key,g=>g.Select(e=>((int)e.Attribute("x")!,(int)e.Attribute("y")!)).ToArray()));
}
