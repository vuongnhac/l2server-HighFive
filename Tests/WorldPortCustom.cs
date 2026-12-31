using HighFiveQuests;
using HighFiveWorld;
using M=SystemMessageId;

/// <summary>What the files of config/Custom add to the game.</summary>
internal static partial class WorldPortChecks
{
    static string Speak(Seat s,string line){s.Packets.Clear();s.Send(ClientPackets.SAY2,line,0);return Heard(s);}
    static bool Talked(Seat s)=>s.Packets.Any(p=>p[0]==(byte)ServerPackets.SAY2);
    static void Answer(Seat s,bool yes,int from=0)=>s.Send(ClientPackets.DLG_ANSWER,(int)M.S1_3,yes?1:0,from);
    static void Customs()
    {
        Add("Weddings","friends get engaged, marry before the manager, go to each other and divorce",()=>
        {
            WeddingConfig.ALLOW_WEDDING=true;
            try
            {
                var t=TestWorld.With(typeof(Wedding));var s=Two(t,60);var (a,b)=(s[0],s[1]);b.Hero=b.Hero with {Sex=1};
                WeddingConfig.WEDDING_SAMESEX=true;
                Check(Speak(a,".engage").Contains("no one targeted")&&!Talked(b),"nobody chosen, nobody hears it");t.W.Activate();a.World.Target=b.World;
                Check(Speak(a,".engage").Contains("not on your friends list"),"strangers");b.World.P.Friends.Add(a.World.ObjectId);
                Speak(a,".engage");Check(b.World.Asked(M.S1_3),"asked");Answer(b,true);Check(Couples.Of(a.World)?.Other(a.World.ObjectId)==b.World.ObjectId&&!Couples.Married(a.World),"engaged");
                Check(Speak(a,".gotolove").Contains("not married"),"only the married travel");
                Speak(a,".engage");Check((a.World.Effects.VisualMask&AbnormalVisualEffect.Masks["BIG_HEAD"])!=0,"the unfaithful");
                var manager=Put(t,50007,Giran);t.W.Activate();foreach(var x in s){x.World.P.Grant(57,WeddingConfig.WEDDING_PRICE+100_000L);x.Walk(manager);}Pass(t,500,s);
                string Go(Seat x,string what){x.Packets.Clear();t.W.Activate();t.Script<Wedding>().notifyEvent(what,manager,x.World);x.Turn();return x.Page();}
                Check(Go(a,"ask").Length>0&&!a.World.Betrothal.Agreed,"needs formal wear");WeddingConfig.WEDDING_FORMALWEAR=false;
                Go(a,"ask");Check(a.World.Betrothal.Agreed&&b.World.Betrothal.Asked,"asked at the manager");Go(b,"accept");Check(Couples.Married(a.World)&&Couples.Married(b.World),"married");Same(100_000L,a.World.getAdena(),"paid");
                var kept=JsonSaved(t);Same(1,kept.Couples.Count,"kept");
                b.Walk(Steppe);Pass(t,500,s);Speak(a,".gotolove");Same(50_000L,a.World.getAdena(),"the way costs");Pass(t,61_000,s);Check(a.World.calculateDistance2D(b.World)<300,"arrived");
                Speak(b,".divorce");Check(Couples.Of(a.World)==null&&b.World.getAdena()==80_000&&a.World.getAdena()==70_000,"parted, the other gets a fifth");
            }
            finally{WeddingConfig.ALLOW_WEDDING=WeddingConfig.WEDDING_SAMESEX=false;WeddingConfig.WEDDING_FORMALWEAR=true;}
        });
        Add("DotCommands","experience off and on, gold bars, moderators, the number of players",()=>
        {
            BankingConfig.BANKING_SYSTEM_ENABLED=OnlineInfoConfig.ENABLE_ONLINE_COMMAND=true;
            try
            {
                var t=TestWorld.With();var s=Two(t,60);var (a,b)=(s[0],s[1]);
                Check(Speak(a,".expoff").Contains("disabled")&&!Talked(a),"off");t.W.Activate();long xp=a.World.getExp();int sp=a.World.getSp();a.World.Learn(1000,50);Check(a.World.getExp()==xp&&a.World.getSp()==sp+50,"no experience, but skill points");
                Speak(a,".expon");t.W.Activate();a.World.Learn(1000,0);Same(xp+1000,a.World.getExp(),"on");
                Check(Speak(a,".online").Contains("2 players online"),"online");
                Check(Speak(a,".deposit").Contains("don't have enough"),"poor");a.World.P.Grant(57,1_000_000_500);Speak(a,".deposit");Check(a.World.getAdena()==500&&a.World.P.Bag.GetValueOrDefault(3470)==1,"a bar");Speak(a,".withdraw");Check(a.World.getAdena()==1_000_000_500&&!a.World.P.Bag.ContainsKey(3470),"adena again");
                Speak(a,".banchat Bert 5");Check(Talked(a),"no moderator, plain talk");a.World.P.AccessLevel=100;Check(Speak(a,".banchat Bert 5")!=null&&Penalties.Has(b.World,PenaltyType.CHAT_BAN),"gagged");Speak(a,".unbanchat Bert");Check(!Penalties.Has(b.World,PenaltyType.CHAT_BAN),"free");
                Speak(b,".nonsense");Check(Talked(b)&&a.Packets.Count>=0,"unknown words are talk");Speak(b,".changepassword a b c");Check(Talked(b),"closed by the settings");
            }
            finally{BankingConfig.BANKING_SYSTEM_ENABLED=OnlineInfoConfig.ENABLE_ONLINE_COMMAND=false;}
        });
        Add("AutoPotions","potions are drunk below the limit and only one at a time",()=>
        {
            AutoPotionsConfig.AUTO_POTIONS_ENABLED=true;
            try
            {
                var t=TestWorld.With();var a=new Seat(t,"Anna",60,Steppe);Pass(t,500,a);int id=AutoPotionsConfig.AUTO_HP_ITEM_IDS.First(i=>ItemData.getInstance().getTemplate(i)!=null);Give(a,id,10);Speak(a,".apon");
                Pass(t,3000,a);Same(10L,a.World.P.Bag.GetValueOrDefault(id),"healthy");a.World.setCurrentHp(a.World.getMaxHp()*.3);Pass(t,1100,a);Same(9L,a.World.P.Bag.GetValueOrDefault(id),"one sip");
                a.World.setCurrentHp(a.World.getMaxHp()*.3);Speak(a,".apoff");Pass(t,40_000,a);Same(9L,a.World.P.Bag.GetValueOrDefault(id),"stopped");
            }
            finally{AutoPotionsConfig.AUTO_POTIONS_ENABLED=false;}
        });
        Add("Premium","better rates while it lasts, kept over a restart, and points of the PC cafe",()=>
        {
            PremiumSystemConfig.PREMIUM_SYSTEM_ENABLED=PremiumSystemConfig.PC_CAFE_ENABLED=true;PremiumSystemConfig.PC_CAFE_ONLY_PREMIUM=true;PremiumSystemConfig.PC_CAFE_ENABLE_DOUBLE_POINTS=false;
            try
            {
                var t=TestWorld.With();var s=Two(t,40,0,Steppe);var (a,b)=(s[0],s[1]);t.W.Activate();int prey=Zone.Types.Values.First(m=>m.Kind=="Monster"&&m.Level==40&&m.Xp>1000&&m.Hp>500).Id;
                Check(!Premium.Has(a.World),"ordinary");Premium.Add(Premium.Key(a.World),30);Check(Premium.Has(a.World)&&!Premium.Has(b.World),"for one");Check(Premium.Until(Premium.Key(a.World))-GameWorld.Millis is >29L*86400000 and <=30L*86400000,"thirty days");
                long Won(Seat x){t.W.Activate();x.World.P.Vitality=0;var wolf=Put(t,prey,Steppe,50);long before=x.World.getExp();wolf.reduceCurrentHp(wolf.getMaxHp()+1000,x.World,null);Pass(t,500,x);return x.World.getExp()-before;}
                long rich=Won(a),poor=Won(b);Check(poor>0&&Math.Abs(rich-poor*PremiumSystemConfig.PREMIUM_RATE_XP)<=2,$"experience {rich} {poor}");
                var mine=Leavings.Rates(a.World,false,57,false);var other=Leavings.Rates(b.World,false,57,false);Same(2.0,mine.Amount/other.Amount,"adena doubled");
                Check(Speak(a,".premium")!=null&&a.Page().Contains("Premium"),"page");
                Pass(t,PremiumSystemConfig.PC_CAFE_REWARD_TIME+500,a,b);Same(10,a.World.P.CafePoints,"points");Same(0,b.World.P.CafePoints,"not for others");Check(a.GotEx(ServerPackets.EX_PC_CAFE_POINT_INFO),"shown");
                Same(1,JsonSaved(t).Premium.Count,"kept");t.W.Activate();Premium.Remove(Premium.Key(a.World));Check(!Premium.Has(a.World),"over");
            }
            finally{PremiumSystemConfig.PREMIUM_SYSTEM_ENABLED=PremiumSystemConfig.PC_CAFE_ENABLED=false;}
        });
        Add("Champions","some monsters are stronger, tougher and worth more",()=>
        {
            var plain=TestWorld.With();var usual=Put(plain,20120,Steppe);Check(!usual.Champion,"off by default");
            ChampionMonstersConfig.CHAMPION_ENABLE=true;ChampionMonstersConfig.CHAMPION_FREQUENCY=100;ChampionMonstersConfig.CHAMP_MIN_LEVEL=1;ChampionMonstersConfig.CHAMPION_ATK=2;ChampionMonstersConfig.CHAMPION_REWARD_LOWER_LEVEL_ITEM_CHANCE=100;ChampionMonstersConfig.CHAMPION_REWARD_HIGHER_LEVEL_ITEM_CHANCE=100;
            try
            {
                var t=TestWorld.With();var a=new Seat(t,"Anna",20,Steppe);Pass(t,500,a);var wolf=Put(t,20120,Steppe,60);Check(wolf.Champion&&wolf.Side==Team.RED,"chosen, with an aura");
                Check(Math.Abs(wolf.getPAtk()-2*usual.getPAtk())<=1,"stronger");double full=wolf.getCurrentHp();t.W.Activate();wolf.reduceCurrentHp(70,a.World,null);Check(Math.Abs(full-wolf.getCurrentHp()-70.0/ChampionMonstersConfig.CHAMPION_HP)<.01,"tougher");
                Pass(t,500,a);Check(a.Packets.Any(p=>p[0]==12&&p.AsSpan().IndexOf(System.Text.Encoding.Unicode.GetBytes("Champion"))>0),"title");
                var raid=Zone.Types.Values.First(x=>x.Kind=="RaidBoss"&&x.Level<60).Id;Check(!Put(t,raid,Steppe,900).Champion,"never raid bosses");
                var loot=Leavings.Drops(wolf.T,Rewards.Of(wolf,a.World));Check(ChampionMonstersConfig.CHAMPION_REWARD_ITEMS.All(r=>loot.Contains((r.Key,(long)r.Value))),"extra reward");
            }
            finally{ChampionMonstersConfig.CHAMPION_ENABLE=false;ChampionMonstersConfig.CHAMPION_FREQUENCY=5;ChampionMonstersConfig.CHAMP_MIN_LEVEL=20;ChampionMonstersConfig.CHAMPION_ATK=1;ChampionMonstersConfig.CHAMPION_REWARD_LOWER_LEVEL_ITEM_CHANCE=ChampionMonstersConfig.CHAMPION_REWARD_HIGHER_LEVEL_ITEM_CHANCE=0;}
        });
        Add("OfflineTrade","a store stays open without its owner, sells, survives a restart and closes when it is empty",()=>
        {
            var t=TestWorld.With();var s=Two(t,60,0,Market);var (a,b)=(s[0],s[1]);var shots=Give(a,1835,50);b.World.P.Grant(57,10_000);t.W.Activate();
            Check(!OfflineTrade.Stays(a.World)&&Speak(a,".offline")!=null&&Told(a,M.PRIVATE_STORE_ALREADY_CLOSED),"no store");
            Check(Stores.SetSell(a.World,false,[(shots.Oid,50,10)])&&a.World.Stall?.Type==Stall.SELL,"open");Check(a.World.isInsideZone(HighFiveWorld.ZoneId.PEACE)&&OfflineTrade.Stays(a.World),"may stay");
            Check(Farewell.Refuses(a.World,true),"no restart while trading");Speak(a,".offline");Check(a.World.Asked(M.S1_3),"asked");Answer(a,true);Check(a.World.Quits,"leaves");
            OfflineTrade.Begin(a.World);Check(a.World.Detached&&a.World.Shade==OfflineTradeConfig.OFFLINE_NAME_COLOR&&t.W.Save.OfflineTraders.Single().Rows.Single()==new TraderRow(shots.Oid,50,10),"written down");
            double hp=a.World.getCurrentHp();a.World.reduceCurrentHp(100,b.World,null);Same(hp,a.World.getCurrentHp(),"untouched");
            b.Send(ClientPackets.REQUEST_PRIVATE_STORE_BUY,a.World.ObjectId,1,shots.Oid,20L,10L);Same(20L,b.World.P.Bag.GetValueOrDefault(1835),"bought");Same(30L,t.W.Save.OfflineTraders.Single().Rows.Single().Count,"the rest");
            var hero=a.Hero;t=Restart(t);t.W.Activate();Same(1,OfflineTrade.Waiting().Length,"waits for its owner");
            a=new Seat(t,"Anna",60,Market,0,hero);b=new Seat(t,"Bert",60,Market);Pass(t,500,a,b);b.World.P.Grant(57,10_000);t.W.Activate();
            Check(OfflineTrade.Restore(a.World)&&a.World.Stall?.Type==Stall.SELL&&a.World.Shelf.Sells.Single().Count==30,"open again");
            b.Send(ClientPackets.REQUEST_PRIVATE_STORE_BUY,a.World.ObjectId,1,shots.Oid,30L,10L);Check(a.World.Stall==null&&a.World.Kicked&&t.W.Save.OfflineTraders.Count==0,"sold out and gone");
        });
        Add("AutoPlay","hunts, uses its skills, collects the loot, drinks, and goes on when its player leaves",()=>
        {
            AutoPlayConfig.ENABLE_AUTO_PLAY=OfflinePlayConfig.ENABLE_OFFLINE_PLAY_COMMAND=true;
            try
            {
                var t=TestWorld.With();var a=new Seat(t,"Anna",10,Steppe,0);Pass(t,500,a);t.W.Activate();a.World.setInvul(true);
                Speak(a,".play");Check(a.Page().Contains("bypass voice .play start")&&a.Page().Contains("L2UI_CH3.radiobutton2"),"page");Check(a.Send(ClientPackets.REQUEST_BYPASS_TO_SERVER,"voice .play attack")&&a.World.P.Auto!.Attack,"attacks");
                var pack=Enumerable.Range(1,3).Select(i=>Put(t,20120,Steppe,150*i,40)).ToArray();long xp=a.World.getExp();
                Speak(a,".offlineplay");Check(!a.World.Asked(M.S1_3),"only while it hunts");a.Send(ClientPackets.REQUEST_BYPASS_TO_SERVER,"voice .play start");Check(a.World.Hunting.On,"on");
                Check(t.Until(()=>{a.Turn();return pack.All(w=>w.isDead()||!w.Present);},120_000,250),"all slain "+string.Join(" ",pack.Select(w=>$"{w.getCurrentHp()}@{w.calculateDistance2D(a.World):0}")));Check(a.World.getExp()>xp,"learnt");
                _=new DroppedItem(a.World,57,77,null,false);long had=a.World.getAdena();Check(t.Until(()=>{a.Turn();return a.World.getAdena()>=had+77;},20_000,250),"picked up");
                a.World.addSkill(SkillData.getInstance().getSkill(3,5)!);a.World.addSkill(SkillData.getInstance().getSkill(1068,1)!);Speak(a,".playskills 1 1068");Speak(a,".playskills 1 3");Check(a.World.P.Auto!.Skills.Contains(3)&&a.World.P.Auto.Buffs.Contains(1068),"chosen "+string.Join(",",a.World.P.Auto.Skills)+"/"+string.Join(",",a.World.P.Auto.Buffs));
                Check(t.Until(()=>{a.Turn();return a.World.isAffectedBySkill(1068);},20_000,250),"blesses itself");
                Speak(a,".offlineplay");Check(a.World.Asked(M.S1_3),"asked");Answer(a,true);Check(a.World.Quits&&a.World.Hunts,"leaves");AutoPlay.Begin(a.World);Same(1,AutoPlay.Waiting().Length,"written down");
                var late=Put(t,20120,a.World,200);Check(t.Until(()=>{a.Turn();return late.isDead();},60_000,250),"goes on alone");
                Speak(a,".play stop");var spared=Put(t,20120,a.World,200);Pass(t,250,a);for(int i=0;i<40;i++)Pass(t,250,a);Check(!spared.isDead(),"stopped");
                t.W.Activate();a.World.setInvul(false);a.World.doDie(spared);Pass(t,10_500,a);Check(a.World.Kicked&&t.W.Save.OfflineHunters.Count==0,"death ends it");
            }
            finally{AutoPlayConfig.ENABLE_AUTO_PLAY=OfflinePlayConfig.ENABLE_OFFLINE_PLAY_COMMAND=false;}
        });
    }
    /// <summary>A world in which one event is on.</summary>
    static TestWorld Feast<T>(string period="01 01 2020-31 12 2099") where T:LongTimeEvent
    {
        LongTimeEvent.Period=period;try{return TestWorld.With(typeof(T));}finally{LongTimeEvent.Period=null;}
    }
    static string Say(TestWorld t,Seat s,WorldScript on,HighFiveWorld.Npc n,string what){s.Packets.Clear();t.W.Activate();on.notifyEvent(what,n,s.World);s.Turn();return s.Page();}
    static HighFiveWorld.Npc Meet(TestWorld t,Seat s,int id){t.W.Activate();var n=t.Npcs(id).First();s.Walk(n);Pass(t,500,s);t.W.Activate();return n;}
    static void Feasts()
    {
        Add("Feasts","an event keeps its days, its loot, its words and its spawns",()=>
        {
            var noon=new DateTimeOffset(2026,6,10,12,0,0,TimeSpan.Zero);var now=noon.ToLocalTime();string D(int d)=>now.Date.AddDays(d).ToString("dd MM yyyy");
            LongTimeEvent.Period=D(1)+"-"+D(2);TestWorld t;try{t=new TestWorld(x=>x==typeof(HeavyMedal),at:noon);}finally{LongTimeEvent.Period=null;}
            var medal=t.Script<HeavyMedal>();var a=new Seat(t,"Anna",10,Steppe);Pass(t,500,a);
            Check(!medal.isEventPeriod()&&t.Npcs(31228).Count==0,"tomorrow");a.Packets.Clear();
            t.Run(86400_000,60_000);a.Turn();Check(medal.isEventPeriod()&&t.Npcs(31228).Count>10,"began");Check(Heard(a).Contains("Heavy Medal Event"),"told");
            t.W.Activate();var kind=Zone.Types[20120];int found=Enumerable.Range(0,2000).Sum(_=>RunningEvents.Drops(kind,a.World).Count(d=>d.Id==6392));Check(found is >800 and <1000,"45 % "+found);
            var old=new Seat(t,"Bert",60,Steppe);Check(!RunningEvents.Drops(kind,old.World).Any(),"not far below");old.Turn();Check(Heard(old).Contains("Heavy Medal Event"),"told at the door");
            t.Run(86400_000,60_000);a.Turn();Check(!medal.isEventPeriod()&&t.Npcs(31228).Count==0&&!RunningEvents.Drops(kind,a.World).Any()&&Heard(a).Contains("Event end"),"over");
            LongTimeEvent.Period="01 01-31 12";try{t=new TestWorld(x=>x==typeof(HeavyMedal),at:noon);}finally{LongTimeEvent.Period=null;}Check(t.Script<HeavyMedal>().isEventPeriod(),"every year");
        });
        Add("Feasts","what must not outlive an event is taken away, from those who are away too",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",20,Steppe);a.World.P.Grant(15366,3);a.World.P.Grant(57,100);
            var e=Feast<WatermelonNinja>("01 01 2020-02 01 2020");var b=new Seat(e,"Bert",20,Steppe);b.World.P.Grant(15366,3);Check(!e.Script<WatermelonNinja>().isEventPeriod(),"long ago");
            var now=new DateTimeOffset(2026,6,10,12,0,0,TimeSpan.Zero);string D(int d)=>now.ToLocalTime().Date.AddDays(d).ToString("dd MM yyyy");
            LongTimeEvent.Period=D(0)+"-"+D(1);try{t=new TestWorld(x=>x==typeof(WatermelonNinja),at:now);}finally{LongTimeEvent.Period=null;}
            a=new Seat(t,"Anna",20,Steppe);a.World.P.Grant(15366,3);a.World.P.Grant(57,100);t.Run(86400_000,60_000);Check(a.World.P.Bag.GetValueOrDefault(15366)==0&&a.World.getAdena()==100,"seeds gone, money kept");
        });
        Add("Feasts","Freya, Steve, the gatekeeper, the Valentine cook and the letters",()=>
        {
            var t=Feast<FreyaCelebration>();var a=new Seat(t,"Anna",80,Giran);Pass(t,500,a);a.World.P.Grant(57,100_000_000);
            var freya=t.Script<FreyaCelebration>();var n=Meet(t,a,13296);Say(t,a,freya,n,"give_potion");Say(t,a,freya,n,"give_potion");Same(1L,Has(a,15440),"one potion in twenty hours");
            for(int i=0;i<400&&Has(a,17138)==0;i++)freya.onSkillSee(n,a.World,SkillData.getInstance().getSkill(9150,1)!,[n],false);Check(Has(a,17138)>0,"her gift");
            t=Feast<GiftOfVitality>();a=new Seat(t,"Anna",80,Giran);Pass(t,500,a);var steve=t.Script<GiftOfVitality>();n=Meet(t,a,4306);
            Check(Say(t,a,steve,n,"memories_player").Length>0,"page");t.Run(8000);Check(a.World.isAffectedBySkill(5627),"wind walk");Say(t,a,steve,n,"vitality");Pass(t,4000,a);Check(a.World.isAffectedBySkill(23179)||a.World.isAffectedBySkill(23180),"vitality");
            t=Feast<LoveYourGatekeeper>();a=new Seat(t,"Anna",80,Giran);Pass(t,500,a);a.World.P.Grant(57,100_000);var love=t.Script<LoveYourGatekeeper>();n=Meet(t,a,32477);
            Say(t,a,love,n,"transform_stick");Say(t,a,love,n,"transform_stick");Check(Has(a,12814)==1&&a.World.getAdena()==90_000,"one stick a day");Say(t,a,love,n,"transform");Pass(t,6000,a);Check(a.World.isTransformed(),"looks like her");
            t=Feast<TheValentineEvent>();a=new Seat(t,"Anna",80,Giran);Pass(t,500,a);n=Meet(t,a,4301);Say(t,a,t.Script<TheValentineEvent>(),n,"4301-3.htm");Same(1L,Has(a,20191),"recipe");
            t=Feast<L2Day>();a=new Seat(t,"Anna",80,Giran);Pass(t,500,a);n=Meet(t,a,31854);var day=t.Script<L2Day>();foreach(int letter in new[]{3882,3881,3883,3877,3875,3879,3888})a.World.P.Grant(letter,letter==3877?2:1);
            int kinds=a.World.P.Bag.Keys.Count;Say(t,a,day,n,"collect_l2");Check(a.World.P.Bag.Keys.All(k=>k is <3875 or >3888)&&a.World.P.Bag.Count>0,"letters became a prize "+kinds);
        });
        Add("Feasts","Yogi's staff and the medals of the cats",()=>
        {
            var t=Feast<MasterOfEnchanting>();var a=new Seat(t,"Anna",80,Giran);Pass(t,500,a);a.World.P.Grant(57,100_000_000);var yogi=t.Script<MasterOfEnchanting>();var n=Meet(t,a,32599);
            Say(t,a,yogi,n,"buy_staff");Say(t,a,yogi,n,"buy_staff");Same(1L,Has(a,13539),"one staff");a.World.P.BornAt=GameWorld.Millis;Check(Say(t,a,yogi,n,"buy_scroll_1").Length>0&&Has(a,13540)==1,"a scroll");
            var staff=Pack(a).Any(13539)!;staff.Enchant=5;UseIt(a,staff);Pass(t,1500,a);Check(staff.Worn,"held");Say(t,a,yogi,n,"receive_reward");Check(Has(a,6406)==2&&Has(a,6407)==1&&Has(a,13539)==0,"plus five");
            t=Feast<HeavyMedal>();a=new Seat(t,"Anna",80,Giran);Pass(t,500,a);n=Meet(t,a,31229);var cats=t.Script<HeavyMedal>();a.World.P.Grant(6393,500);
            for(int i=0;i<60&&Has(a,6399)==0;i++)Say(t,a,cats,n,"heads");Check(Has(a,6399)==1&&Has(a,6393)<500,"a badge");
        });
        Add("Feasts","watermelons grow on nectar and burst under a chrono weapon",()=>
        {
            var t=Feast<WatermelonNinja>();var a=new Seat(t,"Anna",60,Steppe);Pass(t,500,a);var ninja=t.Script<WatermelonNinja>();HighFiveWorld.Npc? big=null;
            for(int i=0;i<200&&big==null;i++){var seed=Put(t,13271,Steppe,60);a.World.setTarget(seed);ninja.onSkillSee(seed,a.World,SkillData.getInstance().getSkill(2005,1)!,[seed],false);big=t.W.Objects.Values.OfType<HighFiveWorld.Npc>().FirstOrDefault(x=>x.Present&&x.getId() is >=13272 and <=13274);if(big==null)seed.deleteMe();}
            Check(big!=null,"grew");Check(big!.isInvul()&&big.isImmobilized(),"waits");
            bool fell=false;for(int i=0;i<60&&!fell;i++){var x=Put(t,13274,Steppe,50);x.setInvul(false);x.doDie(a.World);t.Run(3000);fell=t.W.Objects.Values.OfType<DroppedItem>().Any();}Check(fell,"something inside");
        });
        Add("Feasts","Santa is saved, his trees and hats are sold",()=>
        {
            var t=Feast<SavingSanta>();var a=new Seat(t,"Anna",60,Giran);Pass(t,500,a);var santa=t.Script<SavingSanta>();var n=Meet(t,a,31863);
            foreach(var (id,c) in new[]{(5556,4),(5557,4),(5558,10),(5559,1)})a.World.P.Grant(id,c);Check(Say(t,a,santa,n,"Tree").Contains("buyTree"),"enough");Say(t,a,santa,n,"buyTree");Same(1L,Has(a,5560),"tree");
            a.World.P.Grant(5560,9);Say(t,a,santa,n,"buyHat");Check(Has(a,5560)==0&&Has(a,7836)==1,"hat");
            a.World.P.Grant(20107,1);Say(t,a,santa,n,"weapon_1");Check(Pack(a).Items.Any(i=>i.Id==14621&&i.Enchant is >=4 and <=16),"weapon "+string.Join(",",a.World.P.Bag.Keys));
            Say(t,a,santa,n,"weapon_99");a.Quit();
            a=new Seat(t,"Bert",60,At(117935,-126003,-2585));t.Until(()=>{a.Turn();return t.Npcs(13183).Count>0;},20_000);var thomas=t.Npcs(13183).First();
            void Beat(int own){t.W.Activate();a.World.stopSkillEffects(SkillFinishType.REMOVED,23019);SkillData.getInstance().getSkill(23019,own)!.applyEffects(a.World,a.World);santa.onSpellFinished(thomas,a.World,SkillData.getInstance().getSkill(6100,own==1?3:own-1)!);}
            for(int i=0;i<4;i++)Beat(2);Check(Has(a,20101)+Has(a,20102)>0,"four wins "+string.Join(",",a.World.P.Bag.Keys));Check(!thomas.Present,"the turkey flees");
        });
        Add("Feasts","a lucky pig shows itself, eats adena, bursts and leaves a prize",()=>
        {
            var t=Feast<LuckyPig>();var luck=t.Script<LuckyPig>();t.Run(2000);var pigs=new[]{2501,18664,18665}.SelectMany(t.Npcs).ToArray();Check(pigs.Length>50&&pigs.All(x=>x.isInvisible()),"hidden "+pigs.Length);
            var a=Staff(t,"Anna",100,60,Steppe);var pig=pigs.First(x=>x.getId()==18665);a.Walk(pig);Pass(t,500,a);t.W.Activate();luck.notifyEvent("gm_wake",pig,a.World);Check(!pig.isInvisible(),"awake");
            for(int i=0;i<9;i++){t.W.Activate();_=new DroppedItem(a.World,57,1000,null,false);}
            int Piles()=>t.W.Objects.Values.OfType<DroppedItem>().Count(d=>d.getId()==57);Check(t.Until(()=>Piles()<=6,90_000),"eats "+Piles());
            t.Until(()=>Piles()==0,120_000);t.W.Activate();_=new DroppedItem(a.World,57,1000,null,false);Check(t.Until(()=>t.Npcs(2502).Count+t.Npcs(2503).Count>0,60_000),"full after ten, left "+Piles());
            var prize=t.Npcs(2502).Concat(t.Npcs(2503)).First();t.W.Activate();prize.reduceCurrentHp(1,a.World,null);t.Run(3500);Check(prize.isDead()&&t.W.Objects.Values.OfType<DroppedItem>().Any(d=>d.getId() is 14679 or 5577 or 5578 or 5579),"prize of the seventies");
        });
        Add("Feasts","birthday letters and Alegria",()=>
        {
            var t=TestWorld.With(typeof(CharacterBirthday));var a=new Seat(t,"Anna",20,Giran);var b=new Seat(t,"Bert",20,Giran);Pass(t,500,a,b);t.W.Activate();
            var now=DateTimeOffset.FromUnixTimeMilliseconds(GameWorld.Millis).LocalDateTime;a.World.P.BornAt=new DateTimeOffset(now.AddYears(-2).AddHours(-3)).ToUnixTimeMilliseconds();b.World.P.BornAt=new DateTimeOffset(now.AddYears(-1).AddDays(-9)).ToUnixTimeMilliseconds();
            if(now.AddYears(-2).AddHours(-3).AddYears(2)>now.AddHours(-24)&&now.AddHours(-3).Year==now.Year){Same(1,CharacterBirthday.Congratulate(),"one birthday");var l=t.W.Save.Mail.Single();Check(l.To==a.World.ObjectId&&l.Kind==3&&l.Goods.ContainsKey(22187),"gift");a.Packets.Clear();Mail.Received(a.World);Check(a.GotEx(ServerPackets.EX_SHOW_RECEIVED_POST_LIST),"listed");}
            var gate=Put(t,30080,Giran,50);var feast=t.Script<CharacterBirthday>();t.W.Activate();feast.onTalk(gate,a.World);var alegria=t.Npc(32600);a.World.P.Grant(10250,1);t.W.Activate();feast.notifyEvent("change",alegria,a.World);Check(Has(a,21594)==1&&alegria.isDead(),"hat");
        });
    }
    static WorldSave JsonSaved(TestWorld t)=>System.Text.Json.JsonSerializer.Deserialize<WorldSave>(System.Text.Json.JsonSerializer.Serialize(t.W.Save))!;
}
internal static partial class WorldPortChecks
{
    /// <summary>Staff commands of the Java server that have nothing to work on here: its fake players, which its own settings switch off, do not exist in this server.</summary>
    static readonly string[] elsewhere=["fakechat","spawnfake","fakeinfo"];
    static void Orders()
    {
        Add("Orders","every command of AdminCommands.xml is known",()=>
        {
            var known=Admin.Names.ToHashSet(StringComparer.OrdinalIgnoreCase);
            var gone=System.Xml.Linq.XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data","world","config","AdminCommands.xml")).Descendants("admin").Select(e=>((string)e.Attribute("command")!).Replace("admin_","").Split(' ')[0]).Distinct().Where(n=>!known.Contains(n)&&!elsewhere.Contains(n)).Order().ToArray();
            Check(gone.Length==0,gone.Length+" missing: "+string.Join(" ",gone));
        });
    }
}
