using HighFiveWorld;
using M=SystemMessageId;

/// <summary>Fishing: the line, the fish, the fishermen and their contest.</summary>
internal static partial class WorldPortChecks
{
    const int ROD=6529;
    /// <summary>Somebody with rod and bait above the water of a fishing place.</summary>
    static Seat Angler(TestWorld t,string name,int level=60,int bait=50)
    {
        var rnd=new Random(3);
        for(int i=0;i<200000;i++)
        {
            int x=rnd.Next(-120000,200000),y=rnd.Next(-160000,250000);if(ZoneManager.FishingPlace(x,y)==0||ZoneManager.WaterLevel(x,y,0) is not {} z)continue;
            var s=new Seat(t,name,level,At(x,y,z+60));if(s.World.isInsideZone(ZoneId.WATER)){s.Quit();continue;}
            bool open=Enumerable.Range(0,8).Any(d=>{s.World.Heading=d*8192;return Enumerable.Range(90,160).All(r=>{double g=s.World.Heading*Math.PI/32768;int bx=(int)(x+Math.Cos(g)*r),by=(int)(y+Math.Sin(g)*r);return ZoneManager.FishingPlace(bx,by)!=0&&ZoneManager.WaterLevel(bx,by,z)!=null;});});
            if(!open){s.Quit();continue;}
            foreach(var (id,lv) in new[]{(1312,1),(1313,10),(1314,10),(1315,10)})s.World.addSkill(SkillData.getInstance().getSkill(id,lv)!,true);
            UseIt(s,Give(s,ROD));if(bait>0)UseIt(s,Give(s,GameTimeTaskManager.getInstance().isNight()?8505:6520,bait));Fit(s);Pass(t,1000,s);s.Packets.Clear();return s;
        }
        throw new InvalidDataException("no water");
    }
    static int Bait(Seat s)=>GameTimeTaskManager.getInstance().isNight()?8505:6520;
    static void Waters()
    {
        Add("Fishing","every kind of fish the lures ask for exists, at every level",()=>
        {
            int[] lures=[6519,6520,6521,6522,6523,6524,6525,6526,6527,6528,7610,7611,7612,7613,7807,7808,7809,8484,8485,8486,8505,8506,8507,8508,8509,8510,8511,8512,8513,8548];
            foreach(int lure in lures)for(int level=1;level<=27;level++)for(int roll=0;roll<100;roll++)Check(FishBook.Of(level,FishBook.GroupOf(lure,roll),FishBook.GradeOf(lure)).Length>0,$"lure {lure}, level {level}, roll {roll}");
            for(int level=20;level<=27;level++)Check(FishBook.Of(level,FishBook.OLD_BOX,1).Length>0,"old box "+level);
            Same((1,9,10,11,27),(FishBook.LevelOf(0,99),FishBook.LevelOf(10,70),FishBook.LevelOf(10,50),FishBook.LevelOf(10,90),FishBook.LevelOf(27,99)),"levels");Same((5,6,4),(FishBook.GroupOf(7807,54),FishBook.GroupOf(7807,78),FishBook.GroupOf(7808,0)),"groups of beginners");
        });
        Add("Fishing","without rod, bait or water there is no line; nothing else is done while it is out",()=>
        {
            var t=TestWorld.With();var a=Angler(t,"Anna");var p=a.World;t.W.Activate();long had=Has(a,Bait(a));
            Check(Cast(a,1312),"cast");Pass(t,3000,a);Check(p.isFishing()&&a.GotEx(ServerPackets.EX_FISHING_START)&&Told(a,M.YOU_CAST_YOUR_LINE_AND_START_TO_FISH),"the line is out");Same(had-1,Has(a,Bait(a)),"one bait");Check(p.isMovementDisabled(),"stands still");
            a.Packets.Clear();a.Send(ClientPackets.REQUEST_MAGIC_SKILL_USE,1313,0,(byte)0);Check(Told(a,M.YOU_MAY_ONLY_USE_THE_PUMPING_SKILL_WHILE_YOU_ARE_FISHING),"no fish yet");
            var potion=Give(a,1061,5);UseIt(a,potion);Same(5L,potion.Count,"no drinking");a.Send(ClientPackets.REQUEST_DROP_ITEM,potion.Oid,1L,p.X,p.Y,p.Z);Same(5L,potion.Count,"no dropping");
            Pass(t,3000,a);a.Packets.Clear();Check(Cast(a,1312),"again");Pass(t,3000,a);Check(!p.isFishing()&&!p.isMovementDisabled()&&Told(a,M.YOUR_ATTEMPT_AT_FISHING_HAS_BEEN_CANCELLED)&&a.GotEx(ServerPackets.EX_FISHING_END),"taken in");
            var b=new Seat(t,"Bert",60,Steppe);b.World.addSkill(SkillData.getInstance().getSkill(1312,1)!,true);UseIt(b,Give(b,ROD));Pass(t,500,b);t.W.Activate();Angling.Cast(b.World);b.Turn();Check(Told(b,M.YOU_MUST_PUT_BAIT_ON_YOUR_HOOK_BEFORE_YOU_CAN_FISH),"no bait");
            UseIt(b,Give(b,6520,5));t.W.Activate();Angling.Cast(b.World);b.Turn();Check(Told(b,M.YOU_CAN_T_FISH_HERE),"no water");Same(5L,Has(b,6520),"the bait is kept");
        });
        Add("Fishing","the fish bites, is fought by its mood, and lands in the bag or in the contest; sometimes a monster comes",()=>
        {
            var t=TestWorld.With();var a=Angler(t,"Anna",bait:400);var p=a.World;p.setInvul(true);int fish=0,monsters=0,lost=0;t.W.Activate();
            for(int i=0;i<150&&(fish<3||monsters==0||lost==0);i++)
            {
                t.W.Activate();if(!p.isFishing())Angling.Cast(p);var line=p.Angler!;Check(line!=null,"line "+i);long before=Has(a,line!.Fish.Item);a.Packets.Clear();
                for(int s=0;s<60&&p.isFishing()&&!line.Fighting;s++)Pass(t,1000,a);
                if(!line.Fighting){Check(Told(a,M.THE_BAIT_HAS_BEEN_LOST_BECAUSE_THE_FISH_GOT_AWAY),"it did not bite");continue;}
                Check(Told(a,M.YOU_VE_GOT_A_BITE)&&a.GotEx(ServerPackets.EX_FISHING_START_COMBAT),"bite");Same(line.Fish.Hp,line.Life,"fresh");
                // The last ones are pulled the wrong way.
                bool wrong=fish>=3&&monsters>0;int blows=0;
                while(p.isFishing()&&blows++<400){t.W.Activate();bool reel=line.Mode==1!=(line.Deceives==1);var skill=SkillData.getInstance().getSkill(reel!=wrong?1314:1313,10)!;Angling.Pull(p,skill,3,reel!=wrong);if(blows%4==0)Pass(t,1000,a);}
                Pass(t,100,a);Check(!p.isFishing()&&a.GotEx(ServerPackets.EX_FISHING_END),"over");
                if(Told(a,M.YOU_CAUGHT_SOMETHING)){Same(before+1,Has(a,line.Fish.Item),"in the bag");fish++;}
                else if(Told(a,M.YOU_CAUGHT_SOMETHING_SMELLY_AND_SCARY_MAYBE_YOU_SHOULD_THROW_IT_BACK)){monsters++;Check(Around(t,18324),"the monster of the level");}
                else{Check(line.Life>0,"it got away");lost++;}
            }
            Check(fish>=3&&monsters>0,$"fish {fish}, monsters {monsters}, lost {lost}");Check(t.W.Save.Fishing.Best is [{Name:"Anna",Length:>=60}],"in the contest");
        });
        Add("Fishing","pulling with a shot counts double, with too great a skill less",()=>
        {
            var t=TestWorld.With();var a=Angler(t,"Anna");var p=a.World;t.W.Activate();var skill=SkillData.getInstance().getSkill(1313,10)!;var low=SkillData.getInstance().getSkill(1313,20)!;int plain=0,shot=0,fined=0;
            int Try(Skill with,bool load)
            {
                for(int i=0;i<200;i++)
                {
                    t.W.Activate();Fit(a);if(p.Angler==null)Angling.Cast(p);for(int s=0;s<60&&p.Angler is {Fighting:false};s++)Pass(t,1000,a);
                    if(p.Angler is not {Fighting:true} at)continue;
                    at.Mode=0;at.Deceives=0;int life=at.Life;if(load)p.P.Bag.Worn(HighFiveQuests.Doll.RHAND)!.Shots|=Shots.FISH;a.Packets.Clear();Angling.Pull(p,with,2,false);a.Turn();
                    if(load)Check(!Shots.Charged(p,Shots.FISH),"spent");if(at.Life<life&&at.Life>0){int took=life-at.Life;if(p.Angler!=null)p.Angler.End(false);return took;}
                    p.Angler?.End(false);
                }
                throw new InvalidDataException("never hit");
            }
            plain=Try(skill,false);shot=Try(skill,true);fined=Try(low,false);var rod=FishBook.Rod(ROD)!.Value;int full=(int)((rod.Damage+p.Effects.Modify("fishingExpertise",1)+2)*rod.Level*.1);
            Same(full,plain,"damage");Check(shot>=2*full&&shot<=2*full+1,$"double {shot}");Same(full-(int)(full*.05),fined,"fine");
        });
        Add("Fishing","the fisherman teaches, shows the winners and pays each once; the contest ends on Tuesday evening",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",20,Steppe);var b=new Seat(t,"Bert",20,Steppe);Pass(t,500,a,b);var man=Put(t,31562,Steppe,40);Give(a,57,5000);t.W.Activate();FishingContest.Own.Open();
            string page=Visit(t,a,man);a.Packets.Clear();Click(a,man,"FishSkillList");Check(a.Got(ServerPackets.ACQUIRE_SKILL_LIST),"lessons "+page);
            long had=Has(a,57);a.Send(ClientPackets.REQUEST_ACQUIRE_SKILL_INFO,1312,1,1);Check(a.Got(ServerPackets.ACQUIRE_SKILL_INFO),"price");a.Send(ClientPackets.REQUEST_ACQUIRE_SKILL,1312,1,1);Same((1,had-1000),(a.World.getSkillLevel(1312),Has(a,57)),"learned");
            t.W.Activate();FishingContest.Own.Enter(a.World,70);FishingContest.Own.Enter(b.World,80);FishingContest.Own.Enter(a.World,85.5);FishingContest.Own.Enter(a.World,60);
            a.SendEx(ExClientPackets.REQUEST_EX_FISH_RANKING);a.SendEx(ExClientPackets.REQUEST_EX_FISH_RANKING);page=a.Page();Check(page.IndexOf("Anna")is >0 and var first&&page.IndexOf("Bert")>first&&page.Contains("85.5"),"standing "+page);
            Check(Priest(t,a,man,"FishingReward").Length>0&&Has(a,57)==had-1000,"nobody has won yet");
            t.Run(t.W.Save.Fishing.Ends-GameWorld.Millis+1000,60000);var end=DateTimeOffset.FromUnixTimeMilliseconds(t.W.Save.Fishing.Ends).LocalDateTime;Same((DayOfWeek.Tuesday,19),(end.DayOfWeek,end.Hour),"the next end");
            Check(Priest(t,a,man,"FishingChampionship").Contains("Anna"),"winner");Priest(t,a,man,"FishingReward");Priest(t,b,man,"FishingReward");Same((had-1000+800000,500000L),(Has(a,57),Has(b,57)-0),"prizes");Priest(t,a,man,"FishingReward");Same(had-1000+800000,Has(a,57),"once");
            var save=Saved(t);Check(save.Fishing.Winners is [{Name:"Anna",Paid:true},{Name:"Bert",Paid:true}]&&save.Fishing.Best.Count==0,"written down");
            for(int d=0;d<14;d++){long now=new DateTimeOffset(new DateTime(2026,1,5,12,0,0).AddDays(d)).ToUnixTimeMilliseconds();long next=FishingContest.Next(now);Check(next>now+86400000&&next<now+9*86400000L,"end after day "+d);}
        });
    }
}
