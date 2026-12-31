using HighFiveQuests;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>The hunting bonus: points for time spent hunting, and at the full measure full vitality for a while and no loss by death.</summary>
internal static class Nevit
{
    const int BEAT=30,PER_BEAT=72,LONGEST=14400;
    static readonly int bit=AbnormalVisualEffect.Special["NAVIT_ADVENT"];
    static bool On=>PlayerConfig.NEVIT_ENABLED;
    internal static int Percent(int points)=>(int)(100.0/PlayerConfig.NEVIT_MAX_POINTS*points);
    static void Points(Player p)=>p.Post(WorldPackets.Extended(ServerPackets.EX_NAVIT_ADVENT_POINT_INFO,p.P.NevitPoints));
    static void Time(Player p,bool paused)=>p.Post(WorldPackets.Extended(ServerPackets.EX_NAVIT_ADVENT_TIME_CHANGE,(byte)(paused?0:1),Math.Min(LONGEST,p.P.NevitTime)));
    static void Effect(Player p,int seconds)=>p.Post(WorldPackets.Extended(ServerPackets.EX_NAVIT_ADVENT_EFFECT,seconds));
    static void Glow(Player p,bool on)
    {
        var e=p.Effects;e.PaintedSpecial=on?e.PaintedSpecial|bit:e.PaintedSpecial&~bit;p.Changed();p.broadcastUserInfo();
    }
    /// <summary>Whether the blessing is on somebody now.</summary>
    internal static bool Blesses(Player p)=>p.BlessedUntil>GameWorld.Now;
    static int Left(Player p)=>(int)Math.Max(0,(p.BlessedUntil-GameWorld.Now)/1000);
    /// <summary>Every morning the four hours of the day begin again.</summary>
    internal static void Renew(Player p)
    {
        long day=Esteem.Morning();if(p.P.NevitDay>=day)return;
        if(p.P.NevitDay!=0)p.P.NevitTime=0;p.P.NevitDay=day;p.Changed();
    }
    internal static void Entered(Player p)
    {
        if(!On)return;
        Renew(p);Points(p);Time(p,true);int rest=p.P.NevitLeft;p.P.NevitLeft=0;Bless(p,rest);
        int percent=Percent(p.P.NevitPoints);if(percent>=45)Tell(p,percent>=75?75:percent>=50?50:45);
    }
    internal static void Gone(Player p){if(!On)return;p.Hunt?.cancel(false);p.Hunt=null;p.P.NevitLeft=Left(p);p.BlessedUntil=0;p.Effects.PaintedSpecial&=~bit;}
    static void Tell(Player p,int step)
    {
        if(step==45)p.sendPacket(M.YOU_ARE_STARTING_TO_FEEL_THE_EFFECTS_OF_NEVIT_S_ADVENT_BLESSING);
        else if(step==50)p.sendPacket(M.YOU_ARE_FURTHER_INFUSED_WITH_THE_BLESSINGS_OF_NEVIT_CONTINUE_TO_BATTLE_EVIL_WHEREVER_IT_MAY_LURK);
        else if(step==75)p.sendPacket(M.NEVIT_S_ADVENT_BLESSING_SHINES_STRONGLY_FROM_ABOVE_YOU_CAN_ALMOST_SEE_HIS_DIVINE_AURA);
    }
    internal static void Add(Player p,int points)
    {
        if(!On)return;
        int now=p.P.NevitPoints=Blesses(p)?0:p.P.NevitPoints+points;p.Changed();
        if(now>PlayerConfig.NEVIT_MAX_POINTS){p.P.NevitPoints=0;Bless(p,PlayerConfig.NEVIT_BONUS_EFFECT_TIME);}
        Tell(p,Percent(now));p.Post(WorldPackets.Extended(ServerPackets.EX_NAVIT_ADVENT_POINT_INFO,now));
    }
    /// <summary>Experience won outside the towns starts the next half minute of the hunt, unless the four hours are spent.</summary>
    internal static void Hunting(Player p)
    {
        if(!On||p.Hunt!=null||p.P.NevitTime>=PlayerConfig.NEVIT_ADVENT_TIME||p.isInsideZone(ZoneId.PEACE))return;
        p.Hunt=ThreadPool.schedule(()=>
        {
            p.Hunt=null;if(!p.Present||p.Leaving)return;
            p.P.NevitTime=Math.Min(PlayerConfig.NEVIT_ADVENT_TIME,p.P.NevitTime+BEAT);
            if(p.P.NevitTime>=PlayerConfig.NEVIT_ADVENT_TIME)Time(p,true);
            else{Add(p,PER_BEAT);if(p.P.NevitTime%60==0)Time(p,false);}
            p.Changed();
        },BEAT*1000);
        Time(p,false);
    }
    /// <summary>In town the hunt pauses.</summary>
    internal static void Pause(Player p){if(!On)return;p.Hunt?.cancel(false);p.Hunt=null;Time(p,true);}
    internal static void Bless(Player p,int seconds)
    {
        seconds+=Left(p);
        if(seconds<=0||!PlayerConfig.NEVIT_IGNORE_ADVENT_TIME&&p.P.NevitTime>=PlayerConfig.NEVIT_ADVENT_TIME)return;
        long end=p.BlessedUntil=GameWorld.Now+seconds*1000L;
        Effect(p,seconds);p.sendPacket(M.THE_ANGEL_NEVIT_HAS_BLESSED_YOU_FROM_ABOVE_YOU_ARE_IMBUED_WITH_FULL_VITALITY_AS_WELL_AS_A_VITALITY_REPLENISHING_EFFECT_AND_SHOULD_YOU_DIE_YOU_WILL_NOT_LOSE_EXP);Glow(p,true);
        ThreadPool.schedule(()=>
        {
            if(p.BlessedUntil!=end||p.Leaving)return;
            p.BlessedUntil=0;if(PlayerConfig.NEVIT_IGNORE_ADVENT_TIME)p.P.NevitTime=0;
            Effect(p,0);Points(p);p.sendPacket(M.NEVIT_S_ADVENT_BLESSING_HAS_ENDED_CONTINUE_YOUR_JOURNEY_AND_YOU_WILL_SURELY_MEET_HIS_FAVOR_AGAIN_SOMETIME_SOON);Glow(p,false);
        },seconds*1000L);
    }
}
