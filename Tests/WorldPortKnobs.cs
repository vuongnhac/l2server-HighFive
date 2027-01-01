using HighFiveQuests;
using HighFiveWorld;
using M=SystemMessageId;
using Npc=HighFiveWorld.Npc;
using Location=HighFiveWorld.Location;

/// <summary>Small custom features, and keys of the configuration that used to do nothing.</summary>
internal static partial class WorldPortChecks
{
    static void Knobs()
    {
        Add("Managers","Jeadin takes a level for two coins, and the other one makes nobles",()=>
        {
            var t=TestWorld.With(typeof(DelevelManager),typeof(NoblessMaster));var a=new Seat(t,"Anna",40,Giran);Pass(t,500,a);
            var down=t.Script<DelevelManager>();var up=t.Script<NoblessMaster>();var jeadin=Put(t,1002000,Giran);var master=Put(t,1003000,Giran);
            t.W.Activate();Check(down.onEvent("delevel",jeadin,a.World)==null&&up.onEvent("noblesse",master,a.World)==null,"both are switched off as shipped");
            Tuned(typeof(DelevelManagerConfig),"Custom/DelevelManager.ini",()=>
            {
                Same("1002000-1.htm",down.onEvent("delevel",jeadin,a.World),"no coins");Same(40,a.World.getLevel(),"still 40");
                Give(a,4356,3);Same("1002000.htm",down.onEvent("delevel",jeadin,a.World),"done");Same(39,a.World.getLevel(),"one down");Same(1L,Has(a,4356),"two coins");
                a.World.P.Xp=Realm.Data.ExpForLevel(20);Same("1002000-2.htm",down.onEvent("delevel",jeadin,a.World),"not below 20");
            },("Enabled","True"));
            Tuned(typeof(NoblessMasterConfig),"Custom/NoblessMaster.ini",()=>
            {
                Same("1003000-2.htm",up.onEvent("noblesse",master,a.World),"too weak");a.World.P.Xp=Realm.Data.ExpForLevel(80);
                Same("1003000-4.htm",up.onEvent("noblesse",master,a.World),"too poor");Give(a,57,1500);
                Same("1003000-1.htm",up.onEvent("noblesse",master,a.World),"noble");Check(a.World.isNoble(),"is one");Same(500L,Has(a,57),"paid");Same(1L,Has(a,7694),"tiara");
                Same("1003000-3.htm",up.onEvent("noblesse",master,a.World),"only once");
            },("Enabled","True"),("ItemCount","1000"));
            foreach(string page in new[]{"DelevelManager/1002000-2.htm","NoblessMaster/1003000-4.htm","RaidbossInfo/level80.htm"})Check(File.Exists(DataFile.At("world/scripts/custom/"+page)),page);
        });
        Add("Managers","guildsmen mark the lair of a raid boss",()=>
        {
            var t=TestWorld.With(typeof(RaidbossInfo));var a=new Seat(t,"Anna",40,Giran);Pass(t,500,a);var info=t.Script<RaidbossInfo>();
            t.W.Activate();Same("level20.htm",info.onEvent("level20.htm",null,a.World),"a page");a.Packets.Clear();Check(info.onEvent("25001",null,a.World)==null,"no page");a.Turn();Check(a.Got(ServerPackets.RADAR_CONTROL),"marked");
            a.Packets.Clear();Check(info.onEvent("1",null,a.World)==null,"nobody");a.Turn();Check(!a.Got(ServerPackets.RADAR_CONTROL),"nothing to mark");
        });
        Add("FindPvP","an NPC leads to the fight, unless one's own clan is the crowd there",()=>
        {
            var t=TestWorld.With();var all=Two(t);var (a,b)=(all[0],all[1]);var guide=Put(t,31042,Giran);
            t.W.Activate();Check(!NpcLinks.Run(a.World,guide,"FindPvP"),"switched off");
            Tuned(typeof(FindPvpConfig),"Custom/FindPvP.ini",()=>
            {
                a.Packets.Clear();NpcLinks.Run(a.World,guide,"FindPvP");a.Turn();Check(Heard(a,"can't find anyone"),"nobody fights");
                b.Walk(Steppe);t.W.Activate();b.World.updatePvPStatus();Check(b.World.Flagged&&!b.World.isInsideZone(HighFiveWorld.ZoneId.PEACE),"Bert is purple");
                NpcLinks.Run(a.World,guide,"FindPvP");a.Turn();Check(a.World.calculateDistance2D(b.World)<400,"there");Check(a.World.isSpawnProtected()&&a.World.Flagged,"protected and purple");
            },("EnableFindPvP","True"));
        });
        Add("AntiFeed","the same victim, or one at the same computer, counts once",()=>
        {
            var t=TestWorld.With();var all=Two(t);var (a,b)=(all[0].World,all[1].World);t.W.Activate();AntiFeed.Died(b);Check(AntiFeed.Counts(a,b),"off as shipped");
            Tuned(typeof(PvpConfig),"PVP.ini",()=>
            {
                a.Address="10.0.0.1";b.Address="10.0.0.2";Check(!AntiFeed.Counts(a,b),"just died");t.Run(121000);t.W.Activate();Check(AntiFeed.Counts(a,b),"two minutes later");
                b.Address="10.0.0.1";Check(!AntiFeed.Counts(a,b),"same address");b.Address="";Check(!AntiFeed.Counts(a,b),"unknown address");Check(!AntiFeed.Counts(a,null),"nobody");
            },("AntiFeedEnable","True"));
            Tuned(typeof(PvpConfig),"PVP.ini",()=>Check(AntiFeed.Counts(a,b),"unknown addresses allowed"),("AntiFeedEnable","True"),("AntiFeedDisconnectedAsDualbox","False"));
            // A real fight: the second death within the time adds nothing to the record.
            Tuned(typeof(PvpConfig),"PVP.ini",()=>
            {
                all[0].Walk(Steppe);all[1].Walk(Steppe);Pass(t,1000,all);a.Address="10.0.0.1";b.Address="10.0.0.2";
                for(int i=0;i<2;i++){t.W.Activate();if(b.isDead())b.doRevive();b.updatePvPStatus();Check(a.checkIfPvP(b),"fair game");b.doDie(a);Same(1,a.getPvpKills(),"kill "+(i+1));}
            },("AntiFeedEnable","True"));
        });
        Add("Knobs","common monsters look out no further than allowed, and show what they are",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",20,Steppe);var type=NpcData.getInstance().getTemplate(20120)!;
            var n=Put(t,20120,Steppe,100);Pass(t,500,a);t.W.Activate();Check(type.AggroRange>450,"the template says more: "+type.AggroRange);Same(450,n.getAggroRange(),"450 as shipped");
            bool Shows(string words)=>n.Appearance(a.World).Any(p=>System.Text.Encoding.Unicode.GetString(p,1,(p.Length-1)&~1).Contains(words)||System.Text.Encoding.Unicode.GetString(p,2,(p.Length-2)&~1).Contains(words));
            Check(!Shows("Lv "+n.getLevel()),"no level as shipped");
            Tuned(typeof(NpcConfig),"NPC.ini",()=>{Same(300,n.getAggroRange(),"300");Check(Shows("Lv "+n.getLevel()),"level shown");},("MaxAggroRange","300"),("ShowNpcLevel","True"),("ShowNpcAggression","True"));
        });
        Add("Knobs","guards turn on monsters that attack by themselves when told to",()=>
        {
            bool Hunts(){var t=TestWorld.With();var a=new Seat(t,"Anna",80,Steppe);a.World.setInvisible(true);var beast=Zone.Types.Values.First(s=>s is {Kind:"Monster",Aggro:>0,Level:<20}&&s.Clans.Length==0);var guard=Put(t,Zone.Types.Values.First(s=>s.Kind=="Guard").Id,Steppe,60);var n=Put(t,beast.Id,Steppe,160);Check(n.isAggressive(),"aggressive");Pass(t,15000,a);return guard.getHating(n)>0||n.isDead();}
            Check(!Hunts(),"not as shipped");Tuned(typeof(NpcConfig),"NPC.ini",()=>Check(Hunts(),"hunts"),("GuardAttackAggroMob","True"));
        });
        Add("Knobs","raid bosses are as strong as the configuration says",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",20,Steppe);var boss=Put(t,25001,Steppe,300);var (pAtk,mAtk,pDef,mDef)=(boss.getPAtk(),boss.getMAtk(),boss.getPDef(),boss.getMDef());Check(boss.isRaid(),"a raid boss");
            Tuned(typeof(NpcConfig),"NPC.ini",()=>{Near(pAtk*2,boss.getPAtk());Near(mAtk*3,boss.getMAtk());Near(pDef/2d,boss.getPDef());Near(mDef*1.5,boss.getMDef());},("RaidPAttackMultiplier","200"),("RaidMAttackMultiplier","300"),("RaidPDefenceMultiplier","50"),("RaidMDefenceMultiplier","150"));
            static void Near(double want,double got)=>Check(Math.Abs(want-got)<=3,$"{want} or nearly, not {got}");
        });
        Add("Knobs","speed, load, strength and combat points of players",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",60,Giran);Pass(t,500,a);var p=a.World;double run=p.getRunSpeed(),load=p.getMaxLoad();Check(p.getMaxCp()>0,"has CP");
            Tuned(typeof(PlayerConfig),"Player.ini",()=>
            {
                Check(Math.Abs(p.getRunSpeed()-run-30)<.01,$"30 faster: {run} {p.getRunSpeed()}");Check(Math.Abs(p.getMaxLoad()-load*2)<=2,$"twice the load: {load} {p.getMaxLoad()}");Same(0,(int)p.getMaxCp(),"no CP");Same(5,p.getPAtk(),"capped");
            },("RunSpeedBoost","30"),("AltWeightLimit","2"),("DisableCp","True"),("MaxPAtk","5"));
        });
        Add("Knobs","skills last, rest and cost as configured",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",80,Giran);Pass(t,500,a);t.W.Activate();var song=SkillData.getInstance().getSkill(264,1)!;var dance=SkillData.getInstance().getSkill(271,1)!;int time=song.getAbnormalTime(),rest=song.getReuseDelay(),cost=SkillCaster.Cost(a.World,dance);
            song.applyEffects(a.World,a.World);Same(cost+(dance.getMpConsume()+1)/2,SkillCaster.Cost(a.World,dance),"the second is dearer");
            Tuned(typeof(PlayerConfig),"Player.ini",()=>
            {
                Same(cost,SkillCaster.Cost(a.World,dance),"one price");Same(3660,song.getAbnormalTime(),"as listed");Same(rest,song.getReuseDelay(),"not listed");
                PlayerConfig.SKILL_REUSE_LIST=new(){[264]=1234};try{Same(1234,song.getReuseDelay(),"listed");}finally{PlayerConfig.SKILL_REUSE_LIST=[];}
            },("DanceConsumeAdditionalMP","False"),("EnableModifySkillDuration","True"),("EnableModifySkillReuse","True"));
            Same(time,song.getAbnormalTime(),"back");
        });
        Add("Knobs","the way out of a place where one is stuck takes as long as configured",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",40,Steppe);Pass(t,500,a);
            Tuned(typeof(PlayerConfig),"Player.ini",()=>
            {
                t.W.Activate();Check(UserCommands.Run(a.World,52),"begins");Pass(t,5000,a);Check(a.World.calculateDistance2D(Steppe)<100,"not yet");Pass(t,8000,a);Check(a.World.calculateDistance2D(Steppe)>1000,"away");
            },("UnstuckInterval","10"));
        });
        Add("Knobs","what the staff may trade, and what nobody may drop or send",()=>
        {
            var t=TestWorld.With();var gm=Staff(t,"Boss",at:Giran);var a=new Seat(t,"Anna",40,Giran);Pass(t,1000,gm,a);Order(gm,"hide off");
            int bound=ItemData.All.First(i=>i is {Tradeable:false,Dropable:false,IsQuestItem:false}&&i.EtcType!="PET_COLLAR"&&!i.isStackable()).Id;var thing=Give(gm,bound);
            bool Offers(){t.W.Activate();Barter.Request(gm.World,a.World.ObjectId);Barter.Answer(a.World,1);bool ok=Barter.Add(gm.World,thing.Oid,1);Barter.Cancel(gm.World);return ok;}
            Check(!Offers(),"bound as shipped");Tuned(typeof(GeneralConfig),"General.ini",()=>Check(Offers(),"the staff may"),("GMTradeRestrictedItems","True"));
            var coins=Give(a,57,5000);
            Tuned(typeof(GeneralConfig),"General.ini",()=>{t.W.Activate();Check(!ItemDesk.Drop(a.World,coins.Oid,10,a.World.X,a.World.Y,a.World.Z),"no dropping");Check(!a.SendEx(ExClientPackets.REQUEST_RECEIVED_POST_LIST),"no mail");},("AllowDiscardItem","False"),("AllowMail","False"));
            t.W.Activate();Check(a.SendEx(ExClientPackets.REQUEST_RECEIVED_POST_LIST),"mail as shipped");Check(ItemDesk.Drop(a.World,coins.Oid,10,a.World.X,a.World.Y,a.World.Z),"dropping as shipped");
        });
        Add("Knobs","beginners keep quiet, bad words are covered, and the board may be closed",()=>
        {
            var t=TestWorld.With();var all=Two(t,10);var (a,b)=(all[0],all[1]);
            bool Reads(string said,string read){foreach(var s in all)s.Packets.Clear();a.Send(ClientPackets.SAY2,said,0);b.Turn();return Heard(b,read);}
            Check(Reads("what the Fuck","the Fuck"),"as shipped");
            Tuned(typeof(GeneralConfig),"General.ini",()=>Check(!Reads("hello","hello"),"too young"),("MinimumChatLevel","20"));
            Tuned(typeof(GeneralConfig),"General.ini",()=>{Check(Reads("what the Fuck","the ^_^"),"covered");a.Packets.Clear();t.W.Activate();Boards.Follow(a.World,"_bbshome");a.Turn();Check(Said(a,M.THE_COMMUNITY_SERVER_IS_CURRENTLY_OFFLINE),"closed");},("UseChatFilter","True"),("EnableCommunityBoard","False"));
        });
        Add("Knobs","the staff arrives as the configuration wants it",()=>
        {
            Tuned(typeof(GeneralConfig),"General.ini",()=>
            {
                var gm=Staff(TestWorld.With(),"Boss");Check(!gm.World.Hiding&&!gm.World.isInvisible()&&gm.World.isInvul()&&gm.World.Listed,"seen, untouchable and listed");
            },("GMStartupBuilderHide","False"),("GMStartupInvisible","False"),("GMStartupAutoList","True"));
            var usual=Staff(TestWorld.With(),"Boss");Check(usual.World.Hiding&&usual.World.isInvisible()&&!usual.World.Listed,"hidden as shipped");
        });
    }
}
