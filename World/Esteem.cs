using HighFiveQuests;
using static Wire;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>What happens at a fixed hour of every day (DailyResetManager, RaidBossPointsManager).</summary>
internal sealed class Daily
{
    static DateTime Clock=>DateTimeOffset.FromUnixTimeMilliseconds(GameWorld.Millis).LocalDateTime;
    static void Every(int hour,int minute,Action run)
    {
        var now=Clock;var at=now.Date.AddHours(hour).AddMinutes(minute);if(at<=now)at=at.AddDays(1);
        ThreadPool.schedule(()=>{run();Every(hour,minute,run);},Math.Max(1000,(long)(at-now).TotalMilliseconds));
    }
    public Daily()
    {
        Every(5,0,()=>{if(Clock.Day==1)RaidFame.Crown();});
        Every(6,30,()=>{CharacterBirthday.Congratulate();foreach(var p in World.getPlayers()){Nevit.Renew(p);if(Esteem.Renew(p.P)){Esteem.Wind(p);p.broadcastUserInfo();}}});
    }
}
/// <summary>Recommendations between players and the experience they bring (Recommendations, RecoBonus, Nevit's hourglass).</summary>
internal static class Esteem
{
    const int MOST=255,DAILY=20,FADES=20;
    const long HOUR=3600000,DAY=24*HOUR;
    static readonly int[][] bonus=
    [
        [25,50,50,50,50,50,50,50,50,50],[16,33,50,50,50,50,50,50,50,50],[12,25,37,50,50,50,50,50,50,50],[10,20,30,40,50,50,50,50,50,50],[8,16,25,33,41,50,50,50,50,50],
        [7,14,21,28,35,42,50,50,50,50],[6,12,18,25,31,37,43,50,50,50],[5,11,16,22,27,33,38,44,50,50],[5,10,15,20,25,30,35,40,45,50]
    ];
    /// <summary>Half past six in the morning, the last time it passed.</summary>
    internal static long Morning()
    {
        var now=DateTimeOffset.FromUnixTimeMilliseconds(GameWorld.Millis).LocalDateTime;var at=now.Date.AddHours(6).AddMinutes(30);
        return new DateTimeOffset(at>now?at.AddDays(-1):at).ToUnixTimeMilliseconds();
    }
    /// <summary>A new day: twenty to give away, an hour of the bonus, and twenty of those received are forgotten for each day.</summary>
    internal static bool Renew(Progress p)
    {
        long morning=Morning();
        if(p.EsteemDay==0){p.EsteemDay=morning;return false;}
        if(p.EsteemDay>=morning)return false;
        long days=Math.Max(1,(morning-p.EsteemDay+DAY/2)/DAY);
        p.EsteemDay=morning;p.EsteemLeft=DAILY;p.Esteem=(int)Math.Max(0,p.Esteem-FADES*days);p.EsteemTime=HOUR;return true;
    }
    internal static void Entered(Player p)
    {
        Renew(p.P);Wind(p);
        // Two hours of play earn ten recommendations to give, every further hour one.
        void Earn(int count,long next){ThreadPool.schedule(()=>{if(!p.Present||p.Leaving)return;Gain(p,count);Earn(1,HOUR);},next);}
        Earn(10,2*HOUR);
    }
    /// <summary>Starts the hour of the bonus again with what is left of it.</summary>
    internal static void Wind(Player p)
    {
        if(p.EsteemHeld>=0){p.EsteemHeld=Math.Max(0,p.P.EsteemTime);Tell(p);return;}
        long end=p.EsteemEnds=GameWorld.Now+Math.Max(0,p.P.EsteemTime);
        if(p.P.EsteemTime>0)ThreadPool.schedule(()=>{if(p.Present&&p.EsteemEnds==end){p.P.EsteemTime=0;Tell(p);}},p.P.EsteemTime);
        Tell(p);
    }
    /// <summary>The bonus goes on while a skill keeps its time from running out.</summary>
    internal static void Hold(Player p){if(p.EsteemHeld>=0)return;p.EsteemHeld=Remaining(p);p.EsteemEnds=0;Tell(p);}
    internal static void Release(Player p){if(p.EsteemHeld<0)return;p.P.EsteemTime=p.EsteemHeld;p.EsteemHeld=-1;Wind(p);}
    static long Remaining(Player p)=>p.EsteemHeld>=0?p.EsteemHeld:Math.Max(0,p.EsteemEnds-GameWorld.Now);
    internal static void Left(Player p)=>p.P.EsteemTime=Remaining(p);
    static void Gain(Player p,int count)
    {
        p.P.EsteemLeft=Math.Min(MOST,p.P.EsteemLeft+count);p.sendPacket(new SystemMessage(M.YOU_OBTAINED_S1_RECOMMENDATION_S).addInt(count));p.Changed();
    }
    static int Seconds(Player p)=>(int)(Remaining(p)/1000);
    /// <summary>Percent of additional experience while the hourglass runs.</summary>
    internal static int Percent(Player p)=>p.P.Esteem==0||Remaining(p)<=0?0:bonus[Math.Min(bonus.Length-1,p.getLevel()/10)][(Math.Min(100,p.P.Esteem)-1)/10];
    internal static double Rate(Player? p)=>p==null?1:1+Percent(p)/100.0;
    internal static void Tell(Player p){int left=Seconds(p);p.Post(WorldPackets.Extended(ServerPackets.EX_VOTE_SYSTEM_INFO,p.P.EsteemLeft,p.P.Esteem,left,Percent(p),left>0?0:10));}
    internal static void Set(Player p,int have){p.P.Esteem=Math.Clamp(have,0,MOST);p.broadcastUserInfo();Tell(p);}
    /// <summary>An item or skill gives recommendations to hand out.</summary>
    internal static void Grant(Player? from,Player to,int count)
    {
        int given=Math.Min(count,MOST-to.P.EsteemLeft);
        if(given<=0){from?.sendPacket(M.NOTHING_HAPPENED);return;}
        Gain(to,given);Tell(to);
    }
    internal static bool Vote(Player p,int id)
    {
        bool No(M why){p.sendPacket(why);return false;}
        if(p.getTarget() is not Player on)return No(p.getTarget()==null&&p.Aim()==null?M.SELECT_TARGET:M.THAT_IS_AN_INCORRECT_TARGET);
        if(on.ObjectId!=id)return false;
        if(on==p)return No(M.YOU_CANNOT_RECOMMEND_YOURSELF);
        if(p.P.EsteemLeft<=0)return No(M.YOU_ARE_OUT_OF_RECOMMENDATIONS_TRY_AGAIN_LATER);
        if(on.P.Esteem>=MOST)return No(M.YOUR_SELECTED_TARGET_CAN_NO_LONGER_RECEIVE_A_RECOMMENDATION);
        on.P.Esteem++;p.P.EsteemLeft--;
        p.sendPacket(new SystemMessage(M.YOU_HAVE_RECOMMENDED_C1_YOU_HAVE_S2_RECOMMENDATIONS_LEFT).addPcName(on).addInt(p.P.EsteemLeft));
        on.sendPacket(new SystemMessage(M.YOU_HAVE_BEEN_RECOMMENDED_BY_C1).addPcName(p));
        p.Changed();on.broadcastUserInfo();Tell(p);Tell(on);return true;
    }
}
/// <summary>Points for slain raid bosses and the monthly ranking (RaidBossPointsManager).</summary>
internal static class RaidFame
{
    static readonly int[] prizes=[FeatureConfig.RAID_RANKING_1ST,FeatureConfig.RAID_RANKING_2ND,FeatureConfig.RAID_RANKING_3RD,FeatureConfig.RAID_RANKING_4TH,FeatureConfig.RAID_RANKING_5TH,
        FeatureConfig.RAID_RANKING_6TH,FeatureConfig.RAID_RANKING_7TH,FeatureConfig.RAID_RANKING_8TH,FeatureConfig.RAID_RANKING_9TH,FeatureConfig.RAID_RANKING_10TH];
    static int UPTO50=>FeatureConfig.RAID_RANKING_UP_TO_50TH;static int UPTO100=>FeatureConfig.RAID_RANKING_UP_TO_100TH;
    static Dictionary<int,Dictionary<int,int>> Book=>GameWorld.Current.Save.RaidPoints;
    internal static void Won(Player killer,Npc boss)
    {
        foreach(var p in killer.getParty()?.getMembers().ToArray()??[killer])
        {
            p.sendPacket(M.CONGRATULATIONS_YOUR_RAID_WAS_SUCCESSFUL);
            Add(p,boss.getId(),boss.getLevel()/2+Rnd.get(-5,5));Heroes.Note(p,1,boss.getId());
        }
    }
    internal static void Add(Player p,int boss,int points)
    {
        if(!Book.TryGetValue(p.ObjectId,out var own))Book[p.ObjectId]=own=[];
        own[boss]=own.GetValueOrDefault(boss)+points;GameWorld.Current.SaveRequested=true;
    }
    internal static int Total(int id)=>Book.GetValueOrDefault(id)?.Values.Sum()??0;
    /// <summary>Everybody with points, the best first.</summary>
    internal static int[] Ranking()=>Book.Keys.Where(id=>Total(id)!=0).OrderByDescending(Total).ToArray();
    /// <summary>On the first of a month the best hundred bring their clans reputation and the count starts again.</summary>
    internal static void Crown()
    {
        var best=Ranking();
        for(int i=0;i<Math.Min(100,best.Length);i++)
            if(People.ProgressOf(best[i]) is {ClanId:>0} p&&GameWorld.Current.Clans.Get(p.ClanId) is {} clan)
                clan.addReputationScore(i<prizes.Length?prizes[i]:i<50?UPTO50:UPTO100);
        Book.Clear();GameWorld.Current.SaveRequested=true;
    }
    internal static bool Show(Player p)
    {
        int rank=Array.IndexOf(Ranking(),p.ObjectId)+1,total=Total(p.ObjectId);
        p.Post(Book.GetValueOrDefault(p.ObjectId) is {} own
            ?WorldPackets.Extended(ServerPackets.EX_GET_BOSS_RECORD,[rank,total,own.Count,..own.SelectMany(b=>new object[]{b.Key,b.Value,0})])
            :WorldPackets.Extended(ServerPackets.EX_GET_BOSS_RECORD,rank,total,0,0,0,0));
        return true;
    }
}
