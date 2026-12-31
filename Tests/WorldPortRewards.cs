using HighFiveWorld;
using M=SystemMessageId;

internal static partial class WorldPortChecks
{
    static string Shipped(string file)=>Path.Combine(AppContext.BaseDirectory,"Data","world","config","ini",file);
    /// <summary>Runs with some keys of a configuration file changed, and puts the shipped values back.</summary>
    static void Tuned(Type of,string file,Action act,params (string Key,string Value)[] keys)
    {
        Dictionary<string,string> Read(string f)=>Settings.Parse(File.ReadLines(Shipped(f)));
        try{Settings.Fill(of,f=>{var all=Read(f);if(f==file)foreach(var (k,v) in keys)all[k]=v;return all;});act();}
        finally{Settings.Fill(of,Read);}
    }
    static void RewardRules()
    {
        Add("Rewards","no more than two lucky drops from a common monster, seven from a raid boss, and certain ones on top",()=>
        {
            _=TestWorld.With();var wolf=NpcData.getInstance().getTemplate(20120)!;var was=wolf.Drops;
            try
            {
                Loot One(int id,double chance)=>new(id,1,1,chance);
                wolf.Drops=[..Enumerable.Range(0,10).Select(i=>new DropGroup(100,[One(1864+i,99.999)],true)),new(100,[One(57,100)],true)];
                List<(int Id,long Count)> Kill(bool raid,int level=0)=>Leavings.Drops(wolf,new(raid,wolf.Level,null,level==0?wolf.Level:level));
                for(int i=0;i<50;i++){var d=Kill(false);Same(3,d.Count,"two and the certain one");Check(d.Any(x=>x.Id==57)&&d.Any(x=>x.Id==1873),"the last took the place of an earlier one");Same(8,Kill(true).Count,"seven and the certain one");}
                wolf.Drops=[new(250,[One(1864,50),One(1865,50)])];int three=0;
                for(int i=0;i<400;i++){int n=Kill(false).Count;Check(n is 2 or 3,"rolls "+n);if(n==3)three++;}
                Check(three is >130 and <270,"half of a third roll: "+three);
                wolf.Drops=[new(100,[One(57,100)],true)];int got=0;for(int i=0;i<2000;i++)got+=Kill(false,wolf.Level+15).Count;Check(got is >140 and <270,"adena for one far above: "+got);
                wolf.Drops=[new(100,[One(1864,100)],true)];got=0;for(int i=0;i<2000;i++)got+=Kill(false,wolf.Level+7).Count;Check(got is >1180 and <1380,"64 percent two above the free five: "+got);
                Same(10d,Leavings.Gap(-20,10,5,10),"far");Same(100d,Leavings.Gap(-5,10,5,10),"near");Same(100d,Leavings.Gap(9,10,5,10),"stronger prey");
                Same(0,Leavings.Drops(wolf,new(false,wolf.Level,null,wolf.Level,true)).Count,"a sown one leaves no material");
            }
            finally{wolf.Drops=was;}
        });
        Add("Rewards","rates of the configuration change chance and amount",()=>
        {
            _=TestWorld.With();var wolf=NpcData.getInstance().getTemplate(20120)!;var was=(wolf.Drops,wolf.Spoils);
            try
            {
                wolf.Drops=[new(100,[new(1864,2,2,20)],true),new(100,[new(8600,1,1,100)],true)];wolf.Spoils=[new(1865,3,3,50)];Leavings.Kill kill=new(false,wolf.Level,null,wolf.Level);
                Tuned(typeof(RatesConfig),"Rates.ini",()=>
                {
                    var d=Leavings.Drops(wolf,kill).ToDictionary(x=>x.Id,x=>x.Count);Same(20L,d[1864],"ten times two");Same(4L,d[8600],"herbs have their own");
                    Same((1865,9L),Leavings.Spoil(wolf,kill)!.Single(),"spoil");
                },("DeathDropChanceMultiplier","5"),("DeathDropAmountMultiplier","10"),("HerbDropAmountMultiplier","4"),("SpoilDropChanceMultiplier","2"),("SpoilDropAmountMultiplier","3"));
                Same(1d,RatesConfig.RATE_DEATH_DROP_AMOUNT_MULTIPLIER,"back");
            }
            finally{(wolf.Drops,wolf.Spoils)=was;}
        });
        Add("Rewards","experience by distance of levels, and nothing at eleven",()=>
        {
            _=TestWorld.With();var of=Zone.Types.Values.First(n=>n.Kind=="Monster"&&n.Level==80&&n.Xp>10000);double Part(int level)=>Math.Round(Rewards.Worth(of,level,1).Xp/of.Xp,4);
            Same(1d,Part(80),"equal");Same(1d,Part(84),"four above");Same(Math.Round(5.0/6,4),Part(85),"five above from 78 on");Same(0d,Part(91),"eleven above");Same(0d,Part(69),"eleven below");Same(1d,Part(70),"ten below");Same(.5,Part(80)/2,"half");
            int level=of.Level;try{of.Level=89;Same(.67,Part(85),"four below at 85");Same(.97,Part(86),"three below");Same(1d,Part(83),"below 85 no loss");}finally{of.Level=level;}
            Same((1d,1.3,1.39,1.67,1.67),(Rewards.Together(1),Rewards.Together(2),Rewards.Together(3),Rewards.Together(8),Rewards.Together(30)),"in company");
            Tuned(typeof(RatesConfig),"Rates.ini",()=>Same(3d*of.Xp,Rewards.Worth(of,80,1).Xp,"three times"),("RateXp","3"));
        });
        Add("Rewards","a party shares by level, and who is too far below gets nothing",()=>
        {
            var t=TestWorld.With();var s=Crowd(t,40,Steppe,"Anna","Bert","Carl");s[2].Hero.Progress.Xp=Realm.Data.ExpForLevel(15);{var band=new HighFiveQuests.Party(s[0].World.Q,0);band.Members.Add(s[1].World.Q);band.Members.Add(s[2].World.Q);foreach(var x in s)x.World.Q.Group=band;}
            foreach(var x in s)x.World.P.Vitality=1;
            var n=Put(t,Zone.Types.Values.First(m=>m.Kind=="Monster"&&m.Level==40&&m.Xp>1000&&m.Hp>500).Id,Steppe,60);var had=s.Select(x=>x.World.getExp()).ToArray();
            n.reduceCurrentHp(n.getMaxHp()+1000,s[0].World,null);Pass(t,500,[..s]);Check(n.isDead(),"slain");
            long each=(long)Math.Round(n.T.Xp*1.3/2);Same((each,each,0L),(s[0].World.getExp()-had[0],s[1].World.getExp()-had[1],s[2].World.getExp()-had[2]),"thirty percent more for two");
        });
        Add("Vitality","worth up to three times the experience, spent by fighting and regained in town and away",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",40,Steppe);Pass(t,500,a);var p=a.World;
            foreach(var (points,rate) in new[]{(1,1.0),(240,1.0),(241,1.5),(2001,2.0),(13001,2.5),(17001,3.0),(20000,3.0)}){p.P.Vitality=points;Same(rate,p.ExpBonus,points+" points");}
            p.P.Esteem=100;Same(3.5,p.ExpBonus,"never more than three and a half times");p.P.Esteem=0;
            var wolf=Put(t,Zone.Types.Values.First(m=>m.Kind=="Monster"&&m.Level==40&&m.Xp>1000&&m.Hp>500).Id,Steppe,60);long had=p.getExp();p.P.Vitality=17001;a.Packets.Clear();
            wolf.reduceCurrentHp(wolf.getMaxHp()+1000,p,null);Pass(t,500,a);Same(3L*wolf.T.Xp,p.getExp()-had,"tripled");
            double tired=wolf.getMaxHp()*100.0*wolf.T.Xp/(wolf.T.Hp*9.0*1600)*RatesConfig.RATE_VITALITY_LOST;Same(17001-(int)Math.Ceiling(tired),p.P.Vitality,"spent");
            Check(tired<1||Said(a,M.YOUR_VITALITY_HAS_DECREASED),"told");
            p.P.Vitality=100;t.Run(180_000,1000);Same(100,p.P.Vitality,"no rest in the field");p.teleToLocation(Giran);Pass(t,1000,a);t.Run(180_000,1000);Check(p.P.Vitality is 103 or 102 or 104,"a point a minute in town: "+p.P.Vitality);
            int left=p.P.Vitality;a.Quit();Check(a.Hero.Progress.LeftAt>0,"noted");t.Run(600_000,10_000);var back=new Seat(t,"Anna",40,Steppe,0,a.Hero);Same(left+(int)(10*RatesConfig.RATE_RECOVERY_ON_RECONNECT),back.World.P.Vitality,"ten minutes away");
        });
        Add("Rewards","quests pay by their own rates",()=>
        {
            _=TestWorld.With();Same((5L,7L),(QuestRates.Reward(57,5),QuestRates.Given(57,7)),"shipped");
            Tuned(typeof(RatesConfig),"Rates.ini",()=>{Same((50L,10L,5L),(QuestRates.Reward(57,5),QuestRates.Reward(1864,5),QuestRates.Given(57,5)),"rewards only");int proof=ItemData.All.First(i=>i.IsQuestItem).getId();Same(15L,QuestRates.Given(proof,5),"what quests ask for");},
                ("RateQuestRewardAdena","10"),("RateQuestReward","2"),("QuestItemDropAmountMultiplier","3"));
            Tuned(typeof(RatesConfig),"Rates.ini",()=>Same((20L,5L),(QuestRates.Reward(1539,5),QuestRates.Reward(1864,5)),"by kind"),("UseQuestRewardMultipliers","True"),("RateQuestRewardPotion","4"),("RateQuestReward","2"));
        });
    }
}
