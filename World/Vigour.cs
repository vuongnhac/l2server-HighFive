using HighFiveQuests;
namespace HighFiveWorld;
using M=SystemMessageId;

/// <summary>Vitality: spent by fighting, restored in peace zones and away from the game, and worth more experience the more there is (PlayerStat, VitalityTask).</summary>
internal sealed partial class Player
{
    static readonly int[] vigourSteps=[240,2000,13000,17000];
    const int LEAST_VITALITY=1;
    const long REST=60000;
    /// <summary>The part of a point that the saved whole number cannot hold.</summary>
    double vigourRest;
    internal static int VigourLevel(int points){int level=0;while(level<vigourSteps.Length&&points>vigourSteps[level])level++;return level;}
    internal double VigourRate=>!PlayerConfig.ENABLE_VITALITY?1:(Nevit.Blesses(this)?vigourSteps.Length:VigourLevel(P.Vitality)) switch
    {
        0=>1,1=>RatesConfig.RATE_VITALITY_LEVEL_1,2=>RatesConfig.RATE_VITALITY_LEVEL_2,3=>RatesConfig.RATE_VITALITY_LEVEL_3,_=>RatesConfig.RATE_VITALITY_LEVEL_4
    };
    internal void updateVitalityPoints(double points,bool useRates,bool quiet)
    {
        if(points==0||!PlayerConfig.ENABLE_VITALITY)return;
        if(useRates)
        {
            if(isLucky())return;
            if(points<0)
            {
                int spend=Nevit.Blesses(this)?-10:(int)Effects.Modify("vitalityConsumeRate",1);
                if(spend==0)return;
                if(spend<0)points=-points;
            }
            points*=points>0?RatesConfig.RATE_VITALITY_GAIN:RatesConfig.RATE_VITALITY_LOST;
        }
        int before=VigourLevel(P.Vitality);
        double now=Math.Clamp(P.Vitality+vigourRest+points,LEAST_VITALITY,MOST_VITALITY);
        P.Vitality=(int)now;vigourRest=now-P.Vitality;
        int level=VigourLevel(P.Vitality);
        if(quiet||level==before)return;
        sendPacket(level<before?M.YOUR_VITALITY_HAS_DECREASED:M.YOUR_VITALITY_HAS_INCREASED);
        if(level==0)sendPacket(M.YOUR_VITALITY_IS_FULLY_EXHAUSTED);else if(level==vigourSteps.Length)sendPacket(M.YOUR_VITALITY_IS_AT_MAXIMUM);
        Post(WorldPackets.Extended(ServerPackets.EX_VITALITY_POINT_INFO,P.Vitality));Changed();
    }
    /// <summary>What was regained while away, and a minute of rest at a time from now on.</summary>
    internal void Recover()
    {
        if(!PlayerConfig.ENABLE_VITALITY)return;
        if(PlayerConfig.RECOVER_VITALITY_ON_RECONNECT&&P.LeftAt>0&&GameWorld.Millis>P.LeftAt)updateVitalityPoints(RatesConfig.RATE_RECOVERY_ON_RECONNECT*(GameWorld.Millis-P.LeftAt)/60000,false,true);
        P.LeftAt=0;
        void Rest()
        {
            if(!Present||Leaving)return;
            if(isInsideZone(ZoneId.PEACE)&&P.Vitality<MOST_VITALITY)
            {
                updateVitalityPoints(RatesConfig.RATE_RECOVERY_VITALITY_PEACE_ZONE,false,false);
                Post(WorldPackets.Extended(ServerPackets.EX_VITALITY_POINT_INFO,P.Vitality));
            }
            ThreadPool.schedule(Rest,REST);
        }
        ThreadPool.schedule(Rest,1000);
    }
    /// <summary>All that raises the experience or skill points won in battle, never above the limit of the configuration.</summary>
    double Bonus(string stat,double most)
    {
        double bonus=1+Math.Max(0,VigourRate-1)+Math.Max(0,Esteem.Rate(this)-1)+Math.Max(0,Effects.Modify(stat,0)/100);
        return most>0?Math.Min(bonus,most):bonus;
    }
    internal double ExpBonus=>Bonus("bonusExp",PlayerConfig.MAX_BONUS_EXP);
    internal double SpBonus=>Bonus("bonusSp",PlayerConfig.MAX_BONUS_SP);
}
