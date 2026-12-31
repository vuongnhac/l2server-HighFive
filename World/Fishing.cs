using System.Globalization;
using System.Xml.Linq;
using HighFiveQuests;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>One kind of fish (stats/fishing/fishes.xml).</summary>
internal sealed record Fish(int Id,int Item,int Group,int Level,int Grade,double Guts,int Hp,double Regen,int Wait,int Duration,int Check);
internal static class FishBook
{
    /// <summary>The bait of the Hot Springs also brings up old boxes.</summary>
    internal const int OLD_BOX=10;
    static readonly string[] groups=["wide","swift","ugly","fish_box","easy_wide","easy_swift","easy_ugly","hard_wide","hard_swift","hard_ugly","hs_fish"],grades=["fish_easy","fish_normal","fish_hard"];
    static double Num(XElement e,string name)=>double.Parse((string)e.Attribute(name)!,CultureInfo.InvariantCulture);
    static XElement[] Rows(string file)=>[..XElement.Load(DataFile.At("fishing",file)).Elements()];
    static readonly Table<Fish[]> fish=new(()=>[..Rows("fishes.xml").Select(e=>new Fish((int)e.Attribute("fishId")!,(int)e.Attribute("itemId")!,Array.IndexOf(groups,(string)e.Attribute("fishGroup")!),
        (int)e.Attribute("fishLevel")!,Array.IndexOf(grades,(string)e.Attribute("fishGrade")!),Num(e,"fishGuts"),(int)e.Attribute("fishHp")!,Num(e,"hpRegen"),(int)e.Attribute("startCombatTime")!,(int)e.Attribute("combatDuration")!,(int)e.Attribute("gutsCheckTime")!))]);
    static readonly Table<Dictionary<int,(int Level,double Damage)>> rods=new(()=>Rows("fishingRods.xml").ToDictionary(e=>(int)e.Attribute("fishingRodItemId")!,e=>((int)e.Attribute("fishingRodLevel")!,Num(e,"fishingRodDamage"))));
    static readonly Table<(int Low,int High,int Npc,int Chance)[]> monsters=new(()=>[..Rows("fishingMonsters.xml").Select(e=>((int)e.Attribute("userMinLevel")!,(int)e.Attribute("userMaxLevel")!,(int)e.Attribute("fishingMonsterId")!,(int)e.Attribute("probability")!))]);
    internal static IEnumerable<Fish> All=>fish.Value;
    internal static Fish[] Of(int level,int group,int grade)=>[..fish.Value.Where(f=>f.Level==level&&f.Group==group&&f.Grade==grade)];
    internal static (int Level,double Damage)? Rod(int item)=>rods.Value.TryGetValue(item,out var r)?r:null;
    internal static (int Npc,int Chance)? Monster(int level)=>monsters.Value.FirstOrDefault(m=>level>=m.Low&&level<=m.High) is {Npc:>0} m?(m.Npc,m.Chance):null;

    /// <summary>0 for the lures of beginners, 2 for the shining ones.</summary>
    internal static int GradeOf(int lure)=>lure switch{7807 or 7808 or 7809 or 8486=>0,8485 or 8506 or 8509 or 8512=>2,_=>1};
    internal static bool Night(int lure)=>lure is >=8505 and <=8513 or 8485;
    /// <summary>What bites depends on the lure: the kind it is made for comes most often.</summary>
    internal static int GroupOf(int lure,int roll)
    {
        int Pick(int first,int second,int a,int b,int c)=>roll<=first?a:roll<=second?b:c;
        int Usual(int half,int a,int b,int c)=>roll<=half?a:roll<=74?b:roll<=94?c:3;
        return lure switch
        {
            7807=>Pick(54,77,5,4,6),7808=>Pick(54,77,4,6,5),7809=>Pick(54,77,6,5,4),8486=>Pick(33,66,4,5,6),
            7610 or 7611 or 7612 or 7613=>3,
            6519 or 8505 or 6520 or 6521 or 8507=>Usual(54,1,0,2),6522 or 8508 or 6523 or 6524 or 8510=>Usual(54,0,1,2),6525 or 8511 or 6526 or 6527 or 8513=>Usual(55,2,1,0),
            6528 or 8548 or 8484=>Pick(33,66,0,1,2),
            8506=>Pick(54,77,8,7,9),8509=>Pick(54,77,7,9,8),8512=>Pick(54,77,9,8,7),8485=>Pick(33,66,7,8,9),_=>1
        };
    }
    internal static int LevelOf(int skill,int roll)=>skill<=0?1:roll<=50?skill:roll<=85?Math.Max(1,skill-1):Math.Min(27,skill+1);
    /// <summary>Hundredths of the check time between two looks at the hook.</summary>
    internal static int Haste(int lure)=>lure is 6519 or 6522 or 6525 or 8505 or 8508 or 8511?133:lure is 6521 or 6524 or 6527 or 8507 or 8510 or 8513 or 8548?66:100;
}
/// <summary>Somebody with a line in the water: first the wait, then the fight with the fish (Java Player and Fishing).</summary>
internal sealed class Angling
{
    const int EXPERTISE=1315,POTION=2274,HOT_SPRINGS_LURE=8548,NEAR=90,FAR=250;
    readonly Player p;readonly int lure;readonly Fish fish;readonly long giveUp;
    ScheduledFuture? clock;
    internal readonly Location Hook;
    /// <summary>The fish has bitten.</summary>
    internal bool Fighting {get;private set;}
    internal int Life {get;private set;}
    internal int Left {get;private set;}
    /// <summary>1 while the fish struggles and recovers.</summary>
    internal int Mode;
    /// <summary>1 while a night fish shows the opposite of what it does.</summary>
    internal int Deceives;
    internal Fish Fish=>fish;
    int pause,anim;
    Angling(Player p,int lure,Fish fish,Location hook,bool bites)
    {
        this.p=p;this.lure=lure;this.fish=fish;Hook=hook;giveUp=GameWorld.Now+fish.Wait*1000+10000;
        p.Halt();p.setImmobilized(true);p.sendPacket(M.YOU_CAST_YOUR_LINE_AND_START_TO_FISH);
        p.broadcastPacket(new RawPacket(WorldPackets.Extended(ServerPackets.EX_FISHING_START,p.ObjectId,bites?fish.Group:-1,hook.getX(),hook.getY(),hook.getZ(),FishBook.Night(lure),(byte)0)));
        p.sendPacket(new PlaySound(1,"SF_P_01",0,0,0,0,0));
        clock=ThreadPool.scheduleAtFixedRate(()=>
        {
            if(GameWorld.Now>=giveUp)End(false);else if(bites&&fish.Guts>Rnd.get(100))Bite();
        },10000,fish.Check*FishBook.Haste(lure));
    }
    /// <summary>What the skill Fishing does: casts the line, or takes it in.</summary>
    internal static void Cast(Player p)
    {
        if(!GeneralConfig.ALLOW_FISHING&&!p.isGM()){p.sendMessage("Fishing is disabled!");return;}
        if(p.Angler is {} at){at.End(false);p.sendPacket(M.YOUR_ATTEMPT_AT_FISHING_HAS_BEEN_CANCELLED);return;}
        void No(M why)=>p.sendPacket(why);
        if(p.P.Bag.Worn(Doll.RHAND)?.T?.GearType!="FISHINGROD"){No(M.YOU_DO_NOT_HAVE_A_FISHING_POLE_EQUIPPED);return;}
        if(p.P.Bag.Worn(Doll.LHAND) is not {T.EtcType:"LURE"} bait){No(M.YOU_MUST_PUT_BAIT_ON_YOUR_HOOK_BEFORE_YOU_CAN_FISH);return;}
        if(p.Vessel!=null){No(M.YOU_CANNOT_FISH_WHILE_RIDING_AS_A_PASSENGER_OF_A_BOAT_IT_S_AGAINST_THE_RULES);return;}
        if(p.Stall!=null){No(M.YOU_CANNOT_FISH_WHILE_USING_A_RECIPE_BOOK_PRIVATE_MANUFACTURE_OR_PRIVATE_STORE);return;}
        if(p.isInsideZone(ZoneId.WATER)){No(M.YOU_CANNOT_FISH_WHILE_UNDER_WATER);return;}
        var hook=Reach(p,Rnd.get(NEAR,FAR));for(int d=FAR;hook==null&&d>=NEAR;d--)hook=Reach(p,d);
        if(hook==null){No(M.YOU_CAN_T_FISH_HERE);return;}
        int lure=bait.Id;if(p.P.Bag.Take(bait,1)==null){No(M.YOU_DO_NOT_HAVE_ENOUGH_BAIT);return;}
        p.Changed();
        int skill=p.getSkillLevel(EXPERTISE);
        // A potion for lesser fish; one above the own skill does nothing.
        if(p.Effects.getBuffInfoBySkillId(POTION) is {} drunk)skill=Math.Min(skill,(int)drunk.getSkill().getPower());
        int level=FishBook.LevelOf(skill,Rnd.get(100)),group=FishBook.GroupOf(lure,Rnd.get(100));
        if(lure==HOT_SPRINGS_LURE&&level>=20&&Rnd.get(47)<5&&ZoneManager.FishingPlace(hook.getX(),hook.getY()) is >=2 and <=11)group=FishBook.OLD_BOX;
        var kinds=FishBook.Of(level,group,FishBook.GradeOf(lure));
        if(kinds.Length==0){p.sendMessage("Error - Fish are not defined");No(M.THE_BAIT_HAS_BEEN_LOST_BECAUSE_THE_FISH_GOT_AWAY);return;}
        // Night lures only catch at night, the others only by day.
        p.Angler=new(p,lure,kinds[Rnd.get(kinds.Length)],hook,GameTimeTaskManager.getInstance().isNight()==FishBook.Night(lure));
    }
    /// <summary>Where the hook falls at a distance: on open water of a fishing place, null elsewhere.</summary>
    static Location? Reach(Player p,int distance)
    {
        double angle=p.Heading*Math.PI/32768;int x=(int)(p.X+Math.Cos(angle)*distance),y=(int)(p.Y+Math.Sin(angle)*distance);
        if(ZoneManager.FishingPlace(x,y)==0||ZoneManager.WaterLevel(x,y,p.Z) is not {} z)return null;
        var geo=GeoEngine.getInstance();var at=new Location(x,y,z);
        return !geo.canSeeTarget(p,at)||geo.hasGeo(x,y)&&(geo.getHeight(x,y,z)>z||geo.getHeight(x,y,p.Z)>z)?null:at;
    }
    void Bite()
    {
        clock?.cancel(false);Fighting=true;Life=fish.Hp;Left=fish.Duration;
        bool upper=fish.Grade==2||FishBook.Night(lure);Deceives=upper&&Rnd.get(100)>=90?1:0;Mode=Rnd.get(100)>=80?1:0;
        p.broadcastPacket(new RawPacket(WorldPackets.Extended(ServerPackets.EX_FISHING_START_COMBAT,p.ObjectId,Left,Life,(byte)Mode,(byte)(upper?2:fish.Grade==0?0:1),(byte)Deceives)));
        p.sendPacket(new PlaySound(1,"SF_S_01",0,0,0,0,0));p.sendPacket(M.YOU_VE_GOT_A_BITE);
        clock=ThreadPool.scheduleAtFixedRate(()=>Struggle(upper),1000,1000);
    }
    RawPacket State(int success,int penalty)=>new(WorldPackets.Extended(ServerPackets.EX_FISHING_HP_REGEN,p.ObjectId,Left,Life,(byte)Mode,(byte)success,(byte)anim,penalty,(byte)Deceives));
    void Struggle(bool upper)
    {
        if(Life>=fish.Hp*2){p.sendPacket(M.YOUR_BAIT_WAS_STOLEN_BY_THAT_FISH);End(false);return;}
        if(Left<=0){p.sendPacket(M.THAT_FISH_IS_MORE_DETERMINED_THAN_YOU_ARE_IT_SPIT_THE_HOOK);End(false);return;}
        Left--;if(Mode==1)Life+=(int)fish.Regen;
        if(pause==0)
        {
            pause=1;if(Rnd.get(100)>=70)Mode=1-Mode;
            if(upper&&Rnd.get(100)>=90)Deceives=1-Deceives;
        }
        else pause--;
        if(anim!=0)p.broadcastPacket(State(0,0));else p.sendPacket(State(0,0));
    }
    void Hurt(int damage,int penalty,int success)
    {
        Life=Math.Max(0,Life-damage);p.broadcastPacket(State(success,penalty));anim=0;
        if(Life>fish.Hp*2)End(false);else if(Life==0)End(true);
    }
    /// <summary>Reeling helps while the fish struggles, pumping while it rests; a deceiving fish turns that around.</summary>
    internal static void Pull(Player p,Skill skill,double power,bool reeling)
    {
        if(p.Angler is not {Fighting:true} at){Idle(p,reeling);return;}
        if(p.P.Bag.Worn(Doll.RHAND) is not {} held||FishBook.Rod(held.Id) is not {} rod)return;
        bool shot=Shots.Charged(p,Shots.FISH);
        int damage=(int)((rod.Damage+p.Effects.Modify("fishingExpertise",1)+power)*(rod.Level*.1)*(shot?2:1)),penalty=0;
        if(p.getSkillLevel(EXPERTISE)<skill.getLevel()-2)
        {
            p.sendPacket(M.DUE_TO_YOUR_REELING_AND_OR_PUMPING_SKILL_BEING_THREE_OR_MORE_LEVELS_HIGHER_THAN_YOUR_FISHING_SKILL_A_50_DAMAGE_PENALTY_WILL_BE_APPLIED);
            penalty=(int)(damage*.05);damage-=penalty;
        }
        if(shot)Shots.Spend(p,Shots.FISH);
        at.Pull(damage,penalty,reeling);
    }
    void Pull(int damage,int penalty,bool reeling)
    {
        anim=reeling?2:1;
        if(Rnd.get(100)>90){p.sendPacket(M.THE_FISH_HAS_RESISTED_YOUR_ATTEMPT_TO_BRING_IT_IN);Hurt(0,penalty,0);return;}
        void Say(M id,int n)=>p.sendPacket(new SystemMessage(id).addInt(n));
        if((Mode==1)==reeling!=(Deceives==1))
        {
            Say(reeling?M.YOU_REEL_THAT_FISH_IN_CLOSER_AND_CAUSE_S1_DAMAGE:M.YOUR_PUMPING_IS_SUCCESSFUL_CAUSING_S1_DAMAGE,damage);
            if(penalty>0)Say(reeling?M.YOUR_REELING_WAS_SUCCESSFUL_MASTERY_PENALTY_S1:M.YOUR_PUMPING_WAS_SUCCESSFUL_MASTERY_PENALTY_S1,penalty);
            Hurt(damage,penalty,1);return;
        }
        Say(reeling?M.YOU_FAILED_TO_REEL_THAT_FISH_IN_FURTHER_AND_IT_REGAINS_S1_HP:M.YOU_FAILED_TO_DO_ANYTHING_WITH_THE_FISH_AND_IT_REGAINS_S1_HP,damage);Hurt(-damage,penalty,2);
    }
    static void Idle(Player p,bool reeling)=>p.sendPacket(reeling?M.YOU_MAY_ONLY_USE_THE_REELING_SKILL_WHILE_YOU_ARE_FISHING:M.YOU_MAY_ONLY_USE_THE_PUMPING_SKILL_WHILE_YOU_ARE_FISHING);
    /// <summary>With a line in the water nobody does anything but fish.</summary>
    internal static string? Refuses(Player p,Skill skill)
    {
        if(p.Angler!=null&&!skill.Has("Fishing","Pumping","Reeling")){p.sendPacket(M.ONLY_FISHING_SKILLS_MAY_BE_USED_AT_THIS_TIME);return "fishing";}
        if(p.Angler is not {Fighting:true}&&skill.Has("Pumping","Reeling")){Idle(p,skill.Has("Reeling"));return "no fish to fight";}
        return null;
    }
    internal void End(bool win)
    {
        if(p.Angler!=this)return;
        Drop();
        if(win&&FishBook.Monster(p.getLevel()) is {} foe)
        {
            if(Rnd.get(100)<=foe.Chance)
            {
                p.sendPacket(M.YOU_CAUGHT_SOMETHING_SMELLY_AND_SCARY_MAYBE_YOU_SHOULD_THROW_IT_BACK);
                WorldScript.addSpawn(foe.Npc,p,false,0,false,p.InstanceId)?.setTarget(p);
            }
            else{p.sendPacket(M.YOU_CAUGHT_SOMETHING);p.addItem(ItemProcessType.PICKUP,fish.Item,1,null,true);FishingContest.Own.Caught(p,lure);}
        }
        if(!Fighting)p.sendPacket(M.THE_BAIT_HAS_BEEN_LOST_BECAUSE_THE_FISH_GOT_AWAY);
        p.broadcastPacket(new RawPacket(WorldPackets.Extended(ServerPackets.EX_FISHING_END,p.ObjectId,win)));
        p.sendPacket(M.YOU_REEL_YOUR_LINE_IN_AND_STOP_FISHING);p.setImmobilized(false);
    }
    /// <summary>The character leaves the game.</summary>
    internal void Drop(){clock?.cancel(false);clock=null;p.Angler=null;}
}
internal sealed class Catch
{
    public string Name {get;set;}="";
    public double Length {get;set;}
    /// <summary>The prize has been fetched.</summary>
    public bool Paid {get;set;}
}
internal sealed class FishingRecord
{
    public long Ends {get;set;}
    public List<Catch> Best {get;set;}=[];
    public List<Catch> Winners {get;set;}=[];
}
/// <summary>The weekly contest for the longest fish (Java FishingChampionshipManager).</summary>
internal sealed class FishingContest
{
    internal static FishingContest Own=>GameWorld.Current.Service<FishingContest>();
    const int PLACES=5;
    static FishingRecord Book=>GameWorld.Current.Save.Fishing;
    static bool On=>GeneralConfig.ALT_FISH_CHAMPIONSHIP_ENABLED;
    static long[] Prizes=>[GeneralConfig.ALT_FISH_CHAMPIONSHIP_REWARD_1,GeneralConfig.ALT_FISH_CHAMPIONSHIP_REWARD_2,GeneralConfig.ALT_FISH_CHAMPIONSHIP_REWARD_3,GeneralConfig.ALT_FISH_CHAMPIONSHIP_REWARD_4,GeneralConfig.ALT_FISH_CHAMPIONSHIP_REWARD_5];
    Catch[]? shown;
    internal void Open(){if(On)Wait();}
    void Wait()
    {
        long left=Book.Ends-GameWorld.Millis;
        if(left<=0)Close();else ThreadPool.schedule(Wait,Math.Min(left,86400000));
    }
    /// <summary>Tuesday, seven in the evening: the longest fish win and the next contest begins.</summary>
    void Close()
    {
        Book.Winners=[..Book.Best.OrderByDescending(c=>c.Length)];Book.Best=[];shown=null;Book.Ends=Next(GameWorld.Millis);GameWorld.Current.SaveRequested=true;Wait();
    }
    internal static long Next(long now)
    {
        var day=DateTimeOffset.FromUnixTimeMilliseconds(now).LocalDateTime.Date.AddDays(6);
        return new DateTimeOffset(day.AddDays(DayOfWeek.Tuesday-day.DayOfWeek).AddHours(19)).ToUnixTimeMilliseconds();
    }
    internal void Caught(Player p,int lure)
    {
        if(!On)return;
        double length=Rnd.get(60,89)+Rnd.get(0,1000)/1000d;if(lure is >=8484 and <=8486 or 6528)length+=Rnd.get(0,3000)/1000d;
        p.sendPacket(new SystemMessage(M.YOU_CAUGHT_A_FISH_S1_IN_LENGTH).addString(length.ToString("0.0##",CultureInfo.InvariantCulture)));Enter(p,length);
    }
    internal void Enter(Player p,double length)
    {
        var best=Book.Best;
        if(best.Find(c=>c.Name.Equals(p.getName(),StringComparison.OrdinalIgnoreCase)) is {} mine){if(mine.Length>=length)return;mine.Length=length;}
        else
        {
            if(best.Count>=PLACES){var last=best.MinBy(c=>c.Length)!;if(last.Length>=length)return;best.Remove(last);}
            best.Add(new(){Name=p.getName(),Length=length});
        }
        p.sendPacket(M.BECAUSE_OF_THE_SIZE_OF_FISH_CAUGHT_YOU_WILL_BE_REGISTERED_IN_THE_RANKING);GameWorld.Current.SaveRequested=true;
    }
    static void Page(Player p,Npc? n,string file,Catch[]? rows=null)
    {
        var page=new NpcHtmlMessage(n?.ObjectId??0);page.setFile(p,"data/html/fisherman/championship/"+file+".htm");
        if(rows!=null)
        {
            page.replace("%TABLE%",string.Concat(Enumerable.Range(0,PLACES).Select(i=>$"<tr><td width=70 align=center>{i+1}</td><td width=110 align=center>{(i<rows.Length?rows[i].Name:"None")}</td><td width=80 align=center>{(i<rows.Length?rows[i].Length.ToString("0.0##",CultureInfo.InvariantCulture):"0")}</td></tr>")));
            page.replace("%prizeItem%",ItemData.getInstance().getTemplate(GeneralConfig.ALT_FISH_CHAMPIONSHIP_REWARD_ITEM)?.getName()??"");
            foreach(var (place,prize) in new[]{"First","Two","Three","Four","Five"}.Zip(Prizes))page.replace("%prize"+place+"%",prize);
            page.replace("%refresh%",Math.Max(0,(Book.Ends-GameWorld.Millis)/60000));
        }
        page.replace("%objectId%",n?.ObjectId??0);p.sendPacket(page);
    }
    /// <summary>The standing so far. It is counted anew at most once a minute, for the one who then asks.</summary>
    internal bool Standing(Player p)
    {
        if(!On)return true;
        if(shown is {} rows){Page(p,null,"fish_event002",rows);return true;}
        Page(p,null,"fish_event003");shown=[..Book.Best.OrderByDescending(c=>c.Length).Select(c=>new Catch{Name=c.Name,Length=c.Length})];ThreadPool.schedule(()=>shown=null,60000);return true;
    }
    internal static bool Link(Player p,Npc n,string verb)
    {
        if(n.T.Kind!="Fisherman")return false;
        if(verb=="fishskilllist"){Lessons(p);return true;}
        if(!On){Page(p,n,"no_fish_event001");return true;}
        if(verb=="fishingchampionship"){Page(p,n,"fish_event001",[..Book.Winners]);return true;}
        int place=Book.Winners.FindIndex(c=>c.Name==p.getName());if(place<0){Page(p,n,"no_fish_event_reward001");return true;}
        if(Book.Winners[place].Paid)return true;
        Book.Winners[place].Paid=true;GameWorld.Current.SaveRequested=true;long prize=Prizes[place];
        if(prize>0){p.addItem(ItemProcessType.REWARD,GeneralConfig.ALT_FISH_CHAMPIONSHIP_REWARD_ITEM,prize,null,true);Page(p,n,"fish_event_reward001");}
        return true;
    }
    /// <summary>What a fisherman teaches.</summary>
    internal static void Lessons(Player p)
    {
        var data=SkillTreeData.getInstance();var list=new AcquireSkillList(AcquireSkillType.FISHING);bool any=false;
        foreach(var s in data.getAvailableFishingSkills(p))
            if(SkillData.getInstance().getSkill(s.getSkillId(),s.getSkillLevel())!=null){list.addSkill(s.getSkillId(),s.getSkillLevel(),s.getSkillLevel(),s.getLevelUpSp(),1);any=true;}
        if(any){p.sendPacket(list);return;}
        int next=data.getMinLevelForNewSkill(p,data.getFishingSkillTree());
        p.sendPacket(next>0?new SystemMessage(M.YOU_DO_NOT_HAVE_ANY_FURTHER_SKILLS_TO_LEARN_COME_BACK_WHEN_YOU_HAVE_REACHED_LEVEL_S1).addInt(next):new SystemMessage(M.THERE_ARE_NO_OTHER_SKILLS_TO_LEARN));
    }
}
