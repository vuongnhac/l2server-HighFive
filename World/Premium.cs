using HighFiveQuests;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>Accounts, or single characters, with better rates for a time (PremiumManager).</summary>
internal static class Premium
{
    static bool On=>PremiumSystemConfig.PREMIUM_SYSTEM_ENABLED;
    static Dictionary<string,long> All=>GameWorld.Current.Save.Premium;
    internal static string Kind=>PremiumSystemConfig.ACCOUNT_WIDE_PREMIUM?"Account":"Player";
    /// <summary>The name the status of a character is kept under.</summary>
    internal static string Key(Player p)=>(PremiumSystemConfig.ACCOUNT_WIDE_PREMIUM?Penalties.Account(p.ObjectId)??p.getName():p.getName()).ToLowerInvariant();
    /// <summary>Until when somebody is privileged, in unix milliseconds, 0 for ordinary accounts.</summary>
    internal static long Until(string name)=>All.GetValueOrDefault(name.ToLowerInvariant());
    internal static bool Has(Player p)=>On&&Until(Key(p))>GameWorld.Millis;
    internal static void Entered(Player p)
    {
        if(On&&Until(Key(p)) is >0 and var end&&end<=GameWorld.Millis)Remove(Key(p));
        CafePoints.Entered(p);
    }
    internal static void Add(string name,int days)
    {
        name=name.ToLowerInvariant();All[name]=Math.Max(GameWorld.Millis,Until(name))+days*86_400_000L;GameWorld.Current.SaveRequested=true;
        foreach(var p in GameWorld.Current.Everyone.Where(p=>Key(p)==name).ToArray())CafePoints.Entered(p);
    }
    internal static bool Remove(string name){if(!All.Remove(name.ToLowerInvariant()))return false;return GameWorld.Current.SaveRequested=true;}
    internal static double Xp(Player p)=>Has(p)?PremiumSystemConfig.PREMIUM_RATE_XP:1;
    internal static double Sp(Player p)=>Has(p)?PremiumSystemConfig.PREMIUM_RATE_SP:1;
    /// <summary>What the status makes of a drop. Herbs and what raid bosses leave have no rate of their own.</summary>
    internal static double Drop(Player? p,int item,bool plain,bool amount)
    {
        if(p==null||!Has(p))return 1;
        var own=amount?PremiumSystemConfig.PREMIUM_RATE_DROP_AMOUNT_BY_ID:PremiumSystemConfig.PREMIUM_RATE_DROP_CHANCE_BY_ID;
        return own.TryGetValue(item,out double rate)?rate:!plain?1:amount?PremiumSystemConfig.PREMIUM_RATE_DROP_AMOUNT:PremiumSystemConfig.PREMIUM_RATE_DROP_CHANCE;
    }
    internal static double Spoil(Player? p,bool amount)=>p==null||!Has(p)?1:amount?PremiumSystemConfig.PREMIUM_RATE_SPOIL_AMOUNT:PremiumSystemConfig.PREMIUM_RATE_SPOIL_CHANCE;
    internal static string Date(long at)=>DateTimeOffset.FromUnixTimeMilliseconds(at).LocalDateTime.ToString("dd.MM.yyyy HH:mm",System.Globalization.CultureInfo.InvariantCulture);
    /// <summary>The page of the .premium command.</summary>
    internal static bool Show(Player p)
    {
        if(!On)return false;
        bool wide=PremiumSystemConfig.ACCOUNT_WIDE_PREMIUM;long end=Until(Key(p));
        static string Row(string what,double rate)=>$"<tr><td>{what}: <font color=\"LEVEL\"> x{rate.ToString("0.0###",System.Globalization.CultureInfo.InvariantCulture)}<br1></font></td></tr>";
        static string Rates(bool better)
        {
            double With(double plain,double more)=>better?plain*more:plain;
            return Row("Rate XP",With(RatesConfig.RATE_XP,PremiumSystemConfig.PREMIUM_RATE_XP))+Row("Rate SP",With(RatesConfig.RATE_SP,PremiumSystemConfig.PREMIUM_RATE_SP))
                +Row("Drop Chance",With(RatesConfig.RATE_DEATH_DROP_CHANCE_MULTIPLIER,PremiumSystemConfig.PREMIUM_RATE_DROP_CHANCE))+Row("Drop Amount",With(RatesConfig.RATE_DEATH_DROP_AMOUNT_MULTIPLIER,PremiumSystemConfig.PREMIUM_RATE_DROP_AMOUNT))
                +Row("Spoil Chance",With(RatesConfig.RATE_SPOIL_DROP_CHANCE_MULTIPLIER,PremiumSystemConfig.PREMIUM_RATE_SPOIL_CHANCE))+Row("Spoil Amount",With(RatesConfig.RATE_SPOIL_DROP_AMOUNT_MULTIPLIER,PremiumSystemConfig.PREMIUM_RATE_SPOIL_AMOUNT));
        }
        static string Note(string text)=>$"<tr><td><font color=\"70FFCA\">{text}<br1></font></td></tr>";
        string rules="<tr><td><center>Premium Info & Rules<br></center></td></tr>",
            notes=Note("1. Premium status CAN NOT BE TRANSFERED.")+Note("2. Premium does not effect party members.")+Note(wide?"3. Premium account effects ALL characters in same account.":"3. Premium status does not effect other characters in same account.");
        string Head(string status)=>$"<tr><td><center>{Kind} Status: <font color=\"LEVEL\">{status}<br></font></center></td></tr>";
        string body=end==0?Head("Normal")+Rates(false)+rules+Rates(true)+notes
            :Head("Premium")+Rates(true)+$"<tr><td>Expires: <font color=\"00A5FF\">{Date(end)}</font></td></tr><tr><td>Current Date: <font color=\"70FFCA\">{Date(GameWorld.Millis)}<br><br></font></td></tr>"+rules+notes+"<tr><td><center>Thank you for supporting our server.</center></td></tr>";
        p.sendPacket(new NpcHtmlMessage(5,$"<html><body><title>{(end==0?Kind:$"Premium {Kind} Details")}</title><center><table>{body}</table></center></body></html>"));return true;
    }
}
/// <summary>Points for playing or hunting, as PC cafes gave them (PcCafePointsManager).</summary>
internal static class CafePoints
{
    internal const int ITEM=-100;
    static bool Entitled(Player p)=>!PremiumSystemConfig.PC_CAFE_ONLY_PREMIUM||Premium.Has(p);
    internal static void Set(Player p,long points){p.P.CafePoints=(int)Math.Clamp(points,0,PremiumSystemConfig.PC_CAFE_MAX_POINTS);p.Q.Dirty=true;}
    /// <param name="time">What the client is told of the kind of time, 1 for points earned by playing.</param>
    internal static void Show(Player p,long change,int time)
        =>p.Post(WorldPackets.Extended(ServerPackets.EX_PC_CAFE_POINT_INFO,p.P.CafePoints,(int)change,(byte)1,42,(byte)(change<0?3:0),time*3));
    internal static void Change(Player p,long by,int time=0){Set(p,p.P.CafePoints+by);Show(p,by,time);}
    /// <summary>Points come regularly as long as somebody plays.</summary>
    internal static void Entered(Player p)
    {
        p.CafeClock?.cancel(false);p.CafeClock=null;
        if(!PremiumSystemConfig.PC_CAFE_ENABLED||!PremiumSystemConfig.PC_CAFE_RETAIL_LIKE||!Entitled(p))return;
        int every=PremiumSystemConfig.PC_CAFE_REWARD_TIME;
        p.CafeClock=ThreadPool.scheduleAtFixedRate(()=>{if(p.isOnline()&&!p.Detached&&Entitled(p))Give(p,PremiumSystemConfig.ACQUISITION_PC_CAFE_RETAIL_LIKE_POINTS,1);},every,every);
    }
    internal static void Gone(Player p){p.CafeClock?.cancel(false);p.CafeClock=null;}
    /// <summary>Points for experience won, where the settings prefer that.</summary>
    internal static void Hunted(Player p,double xp)
    {
        if(PremiumSystemConfig.PC_CAFE_RETAIL_LIKE||!PremiumSystemConfig.PC_CAFE_ENABLED||p.isInsideZone(ZoneId.PEACE)||p.isInsideZone(ZoneId.PVP)||p.isInsideZone(ZoneId.SIEGE)||Penalties.Jailed(p)||!Entitled(p))return;
        int points=(int)(xp*.0001*PremiumSystemConfig.PC_CAFE_POINT_RATE);
        if(points==0&&xp>0&&PremiumSystemConfig.PC_CAFE_REWARD_LOW_EXP_KILLS&&Rnd.get(100)<PremiumSystemConfig.PC_CAFE_LOW_EXP_KILLS_CHANCE)points=1;
        if(points>0)Give(p,points,0);
    }
    static void Give(Player p,int points,int time)
    {
        int room=PremiumSystemConfig.PC_CAFE_MAX_POINTS-p.P.CafePoints;
        if(room<=0){p.sendPacket(M.THE_MAXIMUM_ACCUMULATION_ALLOWED_OF_PC_CAFE_POINTS_HAS_BEEN_EXCEEDED_YOU_CAN_NO_LONGER_ACQUIRE_PC_CAFE_POINTS);return;}
        if(PremiumSystemConfig.PC_CAFE_RANDOM_POINT)points=Math.Max(1,Rnd.get(points/2,points));
        bool twice=PremiumSystemConfig.PC_CAFE_ENABLE_DOUBLE_POINTS&&Rnd.get(100)<PremiumSystemConfig.PC_CAFE_DOUBLE_POINTS_CHANCE;
        points=Math.Min(room,twice?points*2:points);
        p.sendPacket(new SystemMessage(twice?M.DOUBLE_POINTS_YOU_ACQUIRED_S1_PC_BANG_POINT:M.YOU_HAVE_ACQUIRED_S1_PC_CAFE_POINTS).addLong(points));
        Change(p,points,time);
    }
}
/// <summary>Monsters that are now and then much stronger than their kind (ChampionMonsters.ini).</summary>
internal static class Champions
{
    internal static bool Chosen(Npc n)=>ChampionMonstersConfig.CHAMPION_ENABLE&&ChampionMonstersConfig.CHAMPION_FREQUENCY>0&&n.Point!=null&&n.isMonster()&&!n.T.Title.Contains("Quest")&&!n.T.Undying&&!n.isRaid()&&!n.isRaidMinion()
        &&n.getLevel()>=ChampionMonstersConfig.CHAMP_MIN_LEVEL&&n.getLevel()<=ChampionMonstersConfig.CHAMP_MAX_LEVEL&&(n.InstanceId==0||ChampionMonstersConfig.CHAMPION_ENABLE_IN_INSTANCES)&&Rnd.get(100)<ChampionMonstersConfig.CHAMPION_FREQUENCY;
    internal static double Stat(string stat)=>stat switch
    {
        "pAtk" or "mAtk"=>ChampionMonstersConfig.CHAMPION_ATK,"pAtkSpd" or "mAtkSpd"=>ChampionMonstersConfig.CHAMPION_SPD_ATK,"regHp"=>ChampionMonstersConfig.CHAMPION_HP_REGEN,_=>1
    };
    static bool Money(int item)=>item is 57 or 5575;
    /// <summary>What a champion adds to the chance and the amount of a quest item.</summary>
    internal static (double Chance,double Amount) Quest(int item)=>Money(item)?(ChampionMonstersConfig.CHAMPION_ADENAS_REWARDS_CHANCE,ChampionMonstersConfig.CHAMPION_ADENAS_REWARDS_AMOUNT)
        :(ChampionMonstersConfig.CHAMPION_REWARDS_CHANCE,ChampionMonstersConfig.CHAMPION_REWARDS_AMOUNT);
}
