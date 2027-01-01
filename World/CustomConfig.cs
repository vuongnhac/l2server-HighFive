namespace HighFiveWorld;

// The settings of config/Custom that this server follows. The defaults here are only used without the .ini files.
/// <summary>Weddings between characters.</summary>
internal static class WeddingConfig
{
    static WeddingConfig()=>Settings.Fill(typeof(WeddingConfig));
    public static bool ALLOW_WEDDING=false;
    public static int WEDDING_PRICE=250000000;
    public static bool WEDDING_PUNISH_INFIDELITY=true;
    public static bool WEDDING_TELEPORT=true;
    public static int WEDDING_TELEPORT_PRICE=50000;
    public static int WEDDING_TELEPORT_DURATION=60;
    public static bool WEDDING_SAMESEX=false;
    public static bool WEDDING_FORMALWEAR=true;
    public static int WEDDING_DIVORCE_COSTS=20;
}
/// <summary>Jeadin, who takes levels away.</summary>
internal static class DelevelManagerConfig
{
    static DelevelManagerConfig()=>Settings.Fill(typeof(DelevelManagerConfig));
    public static bool DELEVEL_MANAGER_ENABLED=false;
    public static int DELEVEL_MANAGER_NPCID=1002000,DELEVEL_MANAGER_ITEMID=4356,DELEVEL_MANAGER_ITEMCOUNT=2,DELEVEL_MANAGER_MINIMUM_DELEVEL=20;
}
/// <summary>Whoever makes a noble out of a character that is strong enough.</summary>
internal static class NoblessMasterConfig
{
    static NoblessMasterConfig()=>Settings.Fill(typeof(NoblessMasterConfig));
    public static bool NOBLESS_MASTER_ENABLED=false,NOBLESS_MASTER_REWARD_TIARA=false;
    public static int NOBLESS_MASTER_NPCID=1003000,NOBLESS_MASTER_LEVEL_REQUIREMENT=80,NOBLESS_MASTER_ITEM_ID=57;
    public static long NOBLESS_MASTER_ITEM_COUNT=0;
}
/// <summary>The link that leads to where players fight.</summary>
internal static class FindPvpConfig
{
    static FindPvpConfig()=>Settings.Fill(typeof(FindPvpConfig));
    public static bool ENABLE_FIND_PVP=false;
}
/// <summary>Stores that stay open when their owner leaves.</summary>
internal static class OfflineTradeConfig
{
    static OfflineTradeConfig()=>Read();
    static void Read()
    {
        Settings.Fill(typeof(OfflineTradeConfig));
        OFFLINE_NAME_COLOR=Colour("Custom/OfflineTrade.ini","OfflineNameColor");
        OFFLINE_ABNORMAL_EFFECTS=Marks("Custom/OfflineTrade.ini","OfflineAbnormalEffect");
    }
    public static bool OFFLINE_TRADE_ENABLE=false;
    public static bool OFFLINE_CRAFT_ENABLE=false;
    public static bool OFFLINE_MODE_IN_PEACE_ZONE=false;
    public static bool OFFLINE_MODE_NO_DAMAGE=false;
    public static bool OFFLINE_SET_NAME_COLOR=false;
    public static bool OFFLINE_FAME=true;
    public static bool RESTORE_OFFLINERS=false;
    public static int OFFLINE_MAX_DAYS=10;
    public static bool OFFLINE_DISCONNECT_FINISHED=true;
    public static bool OFFLINE_DISCONNECT_SAME_ACCOUNT=false;
    public static bool STORE_OFFLINE_TRADE_IN_REALTIME=true;
    public static bool ENABLE_OFFLINE_COMMAND=true;
    public static int OFFLINE_NAME_COLOR;
    public static string[] OFFLINE_ABNORMAL_EFFECTS=[];
    internal static int Colour(string file,string key)=>int.TryParse(Settings.Text(file,key,"808080"),System.Globalization.NumberStyles.HexNumber,null,out int v)?v:0x808080;
    internal static string[] Marks(string file,string key)=>[..Settings.Text(file,key,"").Split(',',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries)];
}
/// <summary>Characters that go on hunting when their player leaves.</summary>
internal static class OfflinePlayConfig
{
    static OfflinePlayConfig()=>Read();
    static void Read()
    {
        Settings.Fill(typeof(OfflinePlayConfig));
        OFFLINE_PLAY_NAME_COLOR=OfflineTradeConfig.Colour("Custom/OfflinePlay.ini","OfflinePlayNameColor");
        OFFLINE_PLAY_ABNORMAL_EFFECTS=OfflineTradeConfig.Marks("Custom/OfflinePlay.ini","OfflinePlayAbnormalEffect");
    }
    public static bool ENABLE_OFFLINE_PLAY_COMMAND=false;
    public static bool RESTORE_AUTO_PLAY_OFFLINERS=true;
    public static bool OFFLINE_PLAY_PREMIUM=false;
    public static bool OFFLINE_PLAY_LOGOUT_ON_DEATH=true;
    public static bool OFFLINE_PLAY_DISCONNECT_SAME_ACCOUNT=false;
    public static string OFFLINE_PLAY_LOGIN_MESSAGE="";
    public static bool OFFLINE_PLAY_SET_NAME_COLOR=false;
    public static int OFFLINE_PLAY_NAME_COLOR;
    public static string[] OFFLINE_PLAY_ABNORMAL_EFFECTS=[];
}
/// <summary>Characters that hunt by themselves.</summary>
internal static class AutoPlayConfig
{
    static AutoPlayConfig()=>Read();
    static void Read()
    {
        Settings.Fill(typeof(AutoPlayConfig));
        DISABLED_AUTO_SKILLS=[..Settings.Numbers("Custom/AutoPlay.ini","DisabledSkillIds","")];
        DISABLED_AUTO_ITEMS=[..Settings.Numbers("Custom/AutoPlay.ini","DisabledItemIds","")];
        IGNORED_AUTO_PICK_ITEMS=[..Settings.Numbers("Custom/AutoPlay.ini","IgnoredAutoPickItems","")];
    }
    public static bool ENABLE_AUTO_PLAY=false;
    public static bool ENABLE_AUTO_POTION=true;
    public static bool ENABLE_AUTO_SKILL=true;
    public static bool ENABLE_AUTO_ITEM=true;
    public static bool RESUME_AUTO_PLAY=false;
    public static bool ENABLE_AUTO_ASSIST=false;
    public static int AUTO_PLAY_SHORT_RANGE=600;
    public static int AUTO_PLAY_LONG_RANGE=1400;
    public static bool AUTO_PLAY_PREMIUM=false;
    public static string AUTO_PLAY_LOGIN_MESSAGE="";
    public static HashSet<int> DISABLED_AUTO_SKILLS=[],DISABLED_AUTO_ITEMS=[],IGNORED_AUTO_PICK_ITEMS=[];
}
/// <summary>Potions drunk by themselves.</summary>
internal static class AutoPotionsConfig
{
    static AutoPotionsConfig()=>Read();
    static void Read()
    {
        Settings.Fill(typeof(AutoPotionsConfig));
        AUTO_CP_ITEM_IDS=Settings.Numbers("Custom/AutoPotions.ini","AutoCpItemIds","0");
        AUTO_HP_ITEM_IDS=Settings.Numbers("Custom/AutoPotions.ini","AutoHpItemIds","0");
        AUTO_MP_ITEM_IDS=Settings.Numbers("Custom/AutoPotions.ini","AutoMpItemIds","0");
    }
    public static bool AUTO_POTIONS_ENABLED=false;
    public static bool AUTO_POTIONS_IN_OLYMPIAD=false;
    public static int AUTO_POTION_MIN_LEVEL=1;
    public static bool AUTO_CP_ENABLED=true;
    public static bool AUTO_HP_ENABLED=true;
    public static bool AUTO_MP_ENABLED=true;
    public static int AUTO_CP_PERCENTAGE=70;
    public static int AUTO_HP_PERCENTAGE=70;
    public static int AUTO_MP_PERCENTAGE=70;
    public static int[] AUTO_CP_ITEM_IDS=[],AUTO_HP_ITEM_IDS=[],AUTO_MP_ITEM_IDS=[];
}
/// <summary>Accounts with better rates, and the points of the PC cafe.</summary>
internal static class PremiumSystemConfig
{
    static PremiumSystemConfig()=>Read();
    static void Read()
    {
        Settings.Fill(typeof(PremiumSystemConfig));
        PREMIUM_RATE_DROP_CHANCE_BY_ID=Settings.Pairs("Custom/PremiumSystem.ini","PremiumRateDropChanceByItemId","");
        PREMIUM_RATE_DROP_AMOUNT_BY_ID=Settings.Pairs("Custom/PremiumSystem.ini","PremiumRateDropAmountByItemId","");
    }
    public static bool PREMIUM_SYSTEM_ENABLED=false;
    public static bool ACCOUNT_WIDE_PREMIUM=true;
    public static bool PC_CAFE_ENABLED=false;
    public static bool PC_CAFE_ONLY_PREMIUM=false;
    public static bool PC_CAFE_RETAIL_LIKE=true;
    public static int PC_CAFE_REWARD_TIME=300000;
    public static int PC_CAFE_MAX_POINTS=200000;
    public static bool PC_CAFE_ENABLE_DOUBLE_POINTS=false;
    public static int PC_CAFE_DOUBLE_POINTS_CHANCE=1;
    public static int ACQUISITION_PC_CAFE_RETAIL_LIKE_POINTS=10;
    public static double PC_CAFE_POINT_RATE=1.0;
    public static bool PC_CAFE_RANDOM_POINT=false;
    public static bool PC_CAFE_REWARD_LOW_EXP_KILLS=true;
    public static int PC_CAFE_LOW_EXP_KILLS_CHANCE=50;
    public static double PREMIUM_RATE_XP=2;
    public static double PREMIUM_RATE_SP=2;
    public static double PREMIUM_RATE_DROP_CHANCE=2;
    public static double PREMIUM_RATE_DROP_AMOUNT=1;
    public static double PREMIUM_RATE_SPOIL_CHANCE=2;
    public static double PREMIUM_RATE_SPOIL_AMOUNT=1;
    public static double PREMIUM_RATE_QUEST_XP=1;
    public static double PREMIUM_RATE_QUEST_SP=1;
    public static Dictionary<int,double> PREMIUM_RATE_DROP_CHANCE_BY_ID=[],PREMIUM_RATE_DROP_AMOUNT_BY_ID=[];
}
/// <summary>Monsters that are stronger and leave more.</summary>
internal static class ChampionMonstersConfig
{
    static ChampionMonstersConfig()=>Read();
    static void Read()
    {
        Settings.Fill(typeof(ChampionMonstersConfig));
        CHAMPION_REWARD_ITEMS=Settings.Pairs("Custom/ChampionMonsters.ini","ChampionRewardItems","4356,10");
    }
    public static bool CHAMPION_ENABLE=false;
    public static bool CHAMPION_PASSIVE=false;
    public static int CHAMPION_FREQUENCY=0;
    public static string CHAMP_TITLE="Champion";
    public static bool SHOW_CHAMPION_AURA=true;
    public static int CHAMP_MIN_LEVEL=20;
    public static int CHAMP_MAX_LEVEL=60;
    public static int CHAMPION_HP=7;
    public static double CHAMPION_HP_REGEN=1;
    public static double CHAMPION_REWARDS_EXP_SP=8;
    public static double CHAMPION_REWARDS_CHANCE=8;
    public static double CHAMPION_REWARDS_AMOUNT=1;
    public static double CHAMPION_ADENAS_REWARDS_CHANCE=1;
    public static double CHAMPION_ADENAS_REWARDS_AMOUNT=1;
    public static double CHAMPION_ATK=1;
    public static double CHAMPION_SPD_ATK=1;
    public static int CHAMPION_REWARD_LOWER_LEVEL_ITEM_CHANCE=0;
    public static int CHAMPION_REWARD_HIGHER_LEVEL_ITEM_CHANCE=0;
    public static bool CHAMPION_ENABLE_VITALITY=false;
    public static bool CHAMPION_ENABLE_IN_INSTANCES=false;
    public static Dictionary<int,double> CHAMPION_REWARD_ITEMS=[];
}
/// <summary>Adena changed into gold bars.</summary>
internal static class BankingConfig
{
    static BankingConfig()=>Settings.Fill(typeof(BankingConfig));
    public static bool BANKING_SYSTEM_ENABLED=false;
    public static int BANKING_SYSTEM_GOLDBAR_COUNT=1;
    public static int BANKING_SYSTEM_ADENA_COUNT=1000000000;
    public static bool BANKING_SYSTEM_AUTO_CONVERT_ENABLED=false;
    public static long BANKING_SYSTEM_AUTO_CONVERT_ADENA_LIMIT=51000000000;
}
/// <summary>Two sides at war with each other.</summary>
internal static class FactionSystemConfig
{
    const string FILE="Custom/FactionSystem.ini";
    static FactionSystemConfig()=>Read();
    static void Read()
    {
        Settings.Fill(typeof(FactionSystemConfig));
        FACTION_STARTING_LOCATION=Place("StartingLocation","85332,16199,-1252");FACTION_MANAGER_LOCATION=Place("ManagerSpawnLocation","85712,15974,-1260,26808");
        FACTION_GOOD_BASE_LOCATION=Place("GoodBaseLocation","45306,48878,-3058");FACTION_EVIL_BASE_LOCATION=Place("EvilBaseLocation","-44037,-113283,-237");
        FACTION_GOOD_NAME_COLOR=OfflineTradeConfig.Colour(FILE,"GoodNameColor");FACTION_EVIL_NAME_COLOR=OfflineTradeConfig.Colour(FILE,"EvilNameColor");
    }
    static Location Place(string key,string usual)
    {
        var n=Settings.Numbers(FILE,key,usual);if(n.Length<3)n=[..usual.Split(',').Select(int.Parse)];
        return new(n[0],n[1],n[2],n.Length>3?n[3]:0);
    }
    public static bool FACTION_SYSTEM_ENABLED=false;
    public static string FACTION_GOOD_TEAM_NAME="Good",FACTION_EVIL_TEAM_NAME="Evil";
    public static bool FACTION_GUARDS_ENABLED=true;
    public static bool FACTION_RESPAWN_AT_BASE=true;
    public static bool FACTION_AUTO_NOBLESS=false;
    public static bool FACTION_SPECIFIC_CHAT=true;
    public static bool FACTION_BALANCE_ONLINE_PLAYERS=true;
    public static int FACTION_BALANCE_PLAYER_EXCEED_LIMIT=20;
    public static Location FACTION_STARTING_LOCATION=null!,FACTION_MANAGER_LOCATION=null!,FACTION_GOOD_BASE_LOCATION=null!,FACTION_EVIL_BASE_LOCATION=null!;
    public static int FACTION_GOOD_NAME_COLOR,FACTION_EVIL_NAME_COLOR;
}
/// <summary>Beginning again at level 1.</summary>
internal static class RebirthConfig
{
    const string FILE="Custom/Rebirth.ini";
    static RebirthConfig()=>Read();
    static void Read()
    {
        Settings.Fill(typeof(RebirthConfig));
        REBIRTH_SKILL_REFUND_MODE=REBIRTH_SKILL_REFUND_MODE.Trim().ToUpperInvariant();REBIRTH_SCREEN_MESSAGE_POSITION=REBIRTH_SCREEN_MESSAGE_POSITION.Trim().ToUpperInvariant();
        REBIRTH_SKILL_DELETE_WHITELIST=[..Settings.Numbers(FILE,"RebirthSkillDeleteWhitelist","")];
        REBIRTH_DELETE_PROTECTED_SKILL_GROUPS=Settings.Text(FILE,"RebirthDeleteProtectedSkillGroups","").ToUpperInvariant().Split(',',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries);
        REBIRTH_MAGE_SKILLS=Rebirth.Lesson.Read(Settings.Text(FILE,"RebirthMageSkills",""));REBIRTH_FIGHTER_SKILLS=Rebirth.Lesson.Read(Settings.Text(FILE,"RebirthFighterSkills",""));
    }
    public static bool REBIRTH_ALLOW_REBIRTH=false;
    public static int REBIRTH_MIN_LEVEL=75,REBIRTH_MAX_COUNT=3;
    public static bool REBIRTH_INHERIT_SKILLS_TO_SUBCLASSES=true;
    public static bool REBIRTH_DELETE_ALL_SKILLS=true;
    public static int REBIRTH_ITEM_ID=57,REBIRTH_ITEM_AMOUNT=1000000;
    public static int REBIRTH_MAX_SELECTED_SKILLS=3;
    public static int REBIRTH_REWARD_ITEM_ID=1232,REBIRTH_REWARD_ITEM_AMOUNT=10;
    public static string REBIRTH_SKILL_REFUND_MODE="MID";
    public static int REBIRTH_FINISH_SOCIAL_ID=7,REBIRTH_FINISH_EFFECT_SKILL_ID=2024,REBIRTH_FINISH_EFFECT_SKILL_LVL=1;
    public static int REBIRTH_SELECT_SOCIAL_ID=3,REBIRTH_SELECT_EFFECT_SKILL_ID=2024,REBIRTH_SELECT_EFFECT_SKILL_LVL=1;
    public static bool REBIRTH_SCREEN_MESSAGE_ENABLED=true;
    public static string REBIRTH_SCREEN_MESSAGE="",REBIRTH_SCREEN_MESSAGE_POSITION="TOP_CENTER";
    public static int REBIRTH_SCREEN_MESSAGE_TIME=5000;
    public static bool REBIRTH_GLOBAL_ANNOUNCEMENT_ENABLED=true;
    public static string REBIRTH_GLOBAL_ANNOUNCEMENT="";
    public static bool REBIRTH_GLOBAL_ANNOUNCEMENT_CRITICAL=false;
    public static HashSet<int> REBIRTH_SKILL_DELETE_WHITELIST=[];
    public static string[] REBIRTH_DELETE_PROTECTED_SKILL_GROUPS=[];
    public static Rebirth.Lesson[] REBIRTH_MAGE_SKILLS=[],REBIRTH_FIGHTER_SKILLS=[];
}
/// <summary>Letters to type in after many kills.</summary>
internal static class CaptchaConfig
{
    static CaptchaConfig()=>Read();
    static void Read()
    {
        Settings.Fill(typeof(CaptchaConfig));
        // The file names the punishment; Java only reads a number there and so always took the first.
        string kind=Settings.Text("Custom/Captcha.ini","Punishment","0").Trim();int known=Array.IndexOf(["TELEPORT","KICK","JAIL","BAN"],kind.ToUpperInvariant());
        PUNISHMENT=known>=0?known:int.TryParse(kind,out int n)&&n is >=0 and <=3?n:0;
    }
    public static bool ENABLE_CAPTCHA=false;
    public static int KILL_COUNTER=100,KILL_COUNTER_RANDOMIZATION=50;
    public static bool KILL_COUNTER_RESET=false;
    public static int KILL_COUNTER_RESET_TIME=1200000;
    public static int VALIDATION_TIME=60,CAPTCHA_ATTEMPTS=2;
    public static int JAIL_TIME=2;
    public static bool DOUBLE_JAIL_TIME=false;
    public static int PUNISHMENT;
}
/// <summary>Players who cast their spells for money.</summary>
internal static class SellBuffsConfig
{
    static SellBuffsConfig()=>Settings.Fill(typeof(SellBuffsConfig));
    public static bool SELLBUFF_ENABLED=false;
    public static int SELLBUFF_MP_MULTIPLER=1;
    public static int SELLBUFF_PAYMENT_ID=57;
    public static long SELLBUFF_MIN_PRICE=100000,SELLBUFF_MAX_PRICE=100000000;
    public static int SELLBUFF_MAX_BUFFS=20;
}
/// <summary>Gear that looks like other gear.</summary>
internal static class TransmogConfig
{
    static TransmogConfig()=>Read();
    static void Read(){Settings.Fill(typeof(TransmogConfig));TRANSMOG_BANNED_ITEM_IDS=[..Settings.Numbers("Custom/Transmog.ini","TransmogBannedItemIds","")];}
    public static bool ENABLE_TRANSMOG=false;
    public static bool TRANSMOG_SHARE_ACCOUNT=false;
    public static int TRANSMOG_APPLY_COST=0,TRANSMOG_REMOVE_COST=0;
    public static HashSet<int> TRANSMOG_BANNED_ITEM_IDS=[];
}
/// <summary>Services on the community board.</summary>
internal static class CommunityBoardConfig
{
    static CommunityBoardConfig()=>Read();
    static void Read()
    {
        Settings.Fill(typeof(CommunityBoardConfig));const string FILE="Custom/CommunityBoard.ini";
        COMMUNITY_AVAILABLE_BUFFS=[..Settings.Numbers(FILE,"CommunityAvailableBuffs","")];COMMUNITY_AVAILABLE_TELEPORTS=[];
        foreach(var town in Settings.Text(FILE,"CommunityTeleportList","").Split(';',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries).Select(t=>t.Split(',')))
            if(town.Length==4&&int.TryParse(town[1],out int x)&&int.TryParse(town[2],out int y)&&int.TryParse(town[3],out int z))COMMUNITY_AVAILABLE_TELEPORTS[town[0].Trim()]=new(x,y,z);
    }
    public static bool CUSTOM_CB_ENABLED=false;
    public static int COMMUNITYBOARD_CURRENCY=57;
    public static bool COMMUNITYBOARD_ENABLE_MULTISELLS=true,COMMUNITYBOARD_ENABLE_TELEPORTS=true,COMMUNITYBOARD_ENABLE_BUFFS=true,COMMUNITYBOARD_ENABLE_HEAL=true,COMMUNITYBOARD_ENABLE_DELEVEL=false;
    public static int COMMUNITYBOARD_TELEPORT_PRICE=0,COMMUNITYBOARD_BUFF_PRICE=0,COMMUNITYBOARD_HEAL_PRICE=0,COMMUNITYBOARD_DELEVEL_PRICE=0;
    public static bool COMMUNITYBOARD_PEACE_ONLY=false,COMMUNITYBOARD_COMBAT_DISABLED=true,COMMUNITYBOARD_KARMA_DISABLED=true;
    public static bool COMMUNITYBOARD_CAST_ANIMATIONS=false;
    public static bool COMMUNITY_PREMIUM_SYSTEM_ENABLED=false;
    public static int COMMUNITY_PREMIUM_COIN_ID=57,COMMUNITY_PREMIUM_PRICE_PER_DAY=1000000;
    public static HashSet<int> COMMUNITY_AVAILABLE_BUFFS=[];
    public static Dictionary<string,Location> COMMUNITY_AVAILABLE_TELEPORTS=[];
}
/// <summary>Where new characters begin.</summary>
internal static class StartingLocationConfig
{
    static StartingLocationConfig()=>Settings.Fill(typeof(StartingLocationConfig));
    public static bool CUSTOM_STARTING_LOC=false;
    public static int CUSTOM_STARTING_LOC_X=83020,CUSTOM_STARTING_LOC_Y=147880,CUSTOM_STARTING_LOC_Z=-3469;
}
/// <summary>The title new characters begin with.</summary>
internal static class StartingTitleConfig
{
    static StartingTitleConfig()=>Settings.Fill(typeof(StartingTitleConfig));
    public static bool ENABLE_CUSTOM_STARTING_TITLE=false;
    public static string CUSTOM_STARTING_TITLE="Newbie";
}
/// <summary>The .online command.</summary>
internal static class OnlineInfoConfig
{
    static OnlineInfoConfig()=>Settings.Fill(typeof(OnlineInfoConfig));
    public static bool ENABLE_ONLINE_COMMAND=false;
}
/// <summary>The .changepassword command.</summary>
internal static class PasswordChangeConfig
{
    static PasswordChangeConfig()=>Settings.Fill(typeof(PasswordChangeConfig));
    public static bool ALLOW_CHANGE_PASSWORD=false;
}
/// <summary>Moderators who gag from the chat line.</summary>
internal static class ChatModerationConfig
{
    static ChatModerationConfig()=>Settings.Fill(typeof(ChatModerationConfig));
    public static bool CHAT_ADMIN=true;
}
/// <summary>The entry of this server in the list.</summary>
internal static class ServerConfig
{
    static ServerConfig()=>Read();
    static void Read()
    {
        Settings.Fill(typeof(ServerConfig));
        // As in java.util.Calendar, 1 is Sunday.
        Days=[..Settings.Numbers("Server.ini","ServerRestartDays","").Where(d=>d is >=1 and <=7)];
    }
    public static int MAX_CHARACTERS_NUMBER_PER_ACCOUNT=7,MAXIMUM_ONLINE_USERS=100;
    public static bool SERVER_RESTART_SCHEDULE_ENABLED=false,SERVER_RESTART_SCHEDULE_MESSAGE=false;
    public static int SERVER_RESTART_SCHEDULE_COUNTDOWN=600;
    public static string SERVER_RESTART_SCHEDULE="08:00";
    public static bool PRECAUTIONARY_RESTART_ENABLED=false,PRECAUTIONARY_RESTART_CPU=true,PRECAUTIONARY_RESTART_MEMORY=false;
    public static int PRECAUTIONARY_RESTART_PERCENTAGE=95,PRECAUTIONARY_RESTART_DELAY=60000;
    internal static HashSet<int> Days=[];
    /// <summary>The next of the times of day at which the server starts anew, null when none of them can be read.</summary>
    internal static DateTime? Soonest(DateTime now)
    {
        DateTime? best=null;
        foreach(string word in SERVER_RESTART_SCHEDULE.Split(',',StringSplitOptions.TrimEntries|StringSplitOptions.RemoveEmptyEntries))
        {
            if(word.Split(':') is not [var h,var m]||!int.TryParse(h,out int hour)||!int.TryParse(m,out int minute)||hour is <0 or >23||minute is <0 or >59)return null;
            var at=now.Date.AddHours(hour).AddMinutes(minute);if(at<now)at=at.AddDays(1);
            while(Days.Count>0&&!Days.Contains((int)at.DayOfWeek+1))at=at.AddDays(1);
            if(best==null||at<best)best=at;
        }
        return best;
    }
    public static int SERVER_LIST_AGE=0;
    public static bool SERVER_LIST_BRACKET=false;
}
/// <summary>Titles for those who have won many fights.</summary>
internal static class PvpTitleColorConfig
{
    static PvpTitleColorConfig()=>Read();
    static void Read()
    {
        Settings.Fill(typeof(PvpTitleColorConfig));
        static int Colour(int n)=>Convert.ToInt32(Settings.Text("Custom/PvpTitleColor.ini","ColorForAmount"+n,"00FF00").Trim(),16);
        NAME_COLOR_FOR_PVP_AMOUNT1=Colour(1);NAME_COLOR_FOR_PVP_AMOUNT2=Colour(2);NAME_COLOR_FOR_PVP_AMOUNT3=Colour(3);NAME_COLOR_FOR_PVP_AMOUNT4=Colour(4);NAME_COLOR_FOR_PVP_AMOUNT5=Colour(5);
    }
    public static bool PVP_COLOR_SYSTEM_ENABLED=false;
    public static int PVP_AMOUNT1=500,PVP_AMOUNT2=1000,PVP_AMOUNT3=1500,PVP_AMOUNT4=2500,PVP_AMOUNT5=5000;
    public static string TITLE_FOR_PVP_AMOUNT1="Title",TITLE_FOR_PVP_AMOUNT2="Title",TITLE_FOR_PVP_AMOUNT3="Title",TITLE_FOR_PVP_AMOUNT4="Title",TITLE_FOR_PVP_AMOUNT5="Title";
    public static int NAME_COLOR_FOR_PVP_AMOUNT1,NAME_COLOR_FOR_PVP_AMOUNT2,NAME_COLOR_FOR_PVP_AMOUNT3,NAME_COLOR_FOR_PVP_AMOUNT4,NAME_COLOR_FOR_PVP_AMOUNT5;
}
/// <summary>Who is told when a boss rises and falls.</summary>
internal static class BossAnnouncementsConfig
{
    static BossAnnouncementsConfig()=>Read();
    static void Read()
    {
        Settings.Fill(typeof(BossAnnouncementsConfig));
        QuietSpawns=[..Settings.Numbers("Custom/BossAnnouncements.ini","RaidbossExcludedFromSpawnAnnouncements","")];QuietFalls=[..Settings.Numbers("Custom/BossAnnouncements.ini","RaidbossExcludedFromDefeatAnnouncements","")];
    }
    public static bool RAIDBOSS_SPAWN_ANNOUNCEMENTS=false,RAIDBOSS_DEFEAT_ANNOUNCEMENTS=false,RAIDBOSS_INSTANCE_ANNOUNCEMENTS=false,GRANDBOSS_SPAWN_ANNOUNCEMENTS=false,GRANDBOSS_DEFEAT_ANNOUNCEMENTS=false,GRANDBOSS_INSTANCE_ANNOUNCEMENTS=false;
    static HashSet<int> QuietSpawns=[],QuietFalls=[];
    internal static void Tell(Npc n,bool fell)
    {
        if(!n.isRaid()||n.isRaidMinion()||n.getLeader()!=null)return;
        bool grand=n.isGrandBoss();
        if(!(grand?fell?GRANDBOSS_DEFEAT_ANNOUNCEMENTS:GRANDBOSS_SPAWN_ANNOUNCEMENTS:fell?RAIDBOSS_DEFEAT_ANNOUNCEMENTS:RAIDBOSS_SPAWN_ANNOUNCEMENTS))return;
        if(n.InstanceId!=0&&!(grand?GRANDBOSS_INSTANCE_ANNOUNCEMENTS:RAIDBOSS_INSTANCE_ANNOUNCEMENTS)||(fell?QuietFalls:QuietSpawns).Contains(n.getId()))return;
        string text=n.T.Name+(fell?" has been defeated!":" has spawned!");
        foreach(var p in GameWorld.Current.Everyone.ToArray()){p.sendMessage(text);p.sendPacket(new ExShowScreenMessage(text,10000));}
    }
}
/// <summary>Blessings that were cancelled come back after a while.</summary>
internal static class CancelReturnConfig
{
    static CancelReturnConfig()=>Settings.Fill(typeof(CancelReturnConfig));
    public static bool CANCEL_RETURN_ON=false,CANCEL_RETURN_MOB=true,CANCEL_RETURN_PLAYER=true,CANCEL_RETURN_PLAYER_OLYS=false;
    public static int TIME_TO_RETURN=10000;
}
/// <summary>How much stronger or weaker than their templates the inhabitants are, by kind.</summary>
internal static class NpcStatMultipliersConfig
{
    static NpcStatMultipliersConfig()=>Settings.Fill(typeof(NpcStatMultipliersConfig));
    public static bool ENABLE_NPC_STAT_MULTIPLIERS=false;
    public static double MONSTER_HP_MULTIPLIER=1,MONSTER_MP_MULTIPLIER=1,MONSTER_PATK_MULTIPLIER=1,MONSTER_MATK_MULTIPLIER=1,MONSTER_PDEF_MULTIPLIER=1,MONSTER_MDEF_MULTIPLIER=1,MONSTER_AGRRO_RANGE_MULTIPLIER=1,MONSTER_CLAN_HELP_RANGE_MULTIPLIER=1;
    public static double RAIDBOSS_HP_MULTIPLIER=1,RAIDBOSS_MP_MULTIPLIER=1,RAIDBOSS_PATK_MULTIPLIER=1,RAIDBOSS_MATK_MULTIPLIER=1,RAIDBOSS_PDEF_MULTIPLIER=1,RAIDBOSS_MDEF_MULTIPLIER=1,RAIDBOSS_AGRRO_RANGE_MULTIPLIER=1,RAIDBOSS_CLAN_HELP_RANGE_MULTIPLIER=1;
    public static double GUARD_HP_MULTIPLIER=1,GUARD_MP_MULTIPLIER=1,GUARD_PATK_MULTIPLIER=1,GUARD_MATK_MULTIPLIER=1,GUARD_PDEF_MULTIPLIER=1,GUARD_MDEF_MULTIPLIER=1,GUARD_AGRRO_RANGE_MULTIPLIER=1,GUARD_CLAN_HELP_RANGE_MULTIPLIER=1;
    public static double DEFENDER_HP_MULTIPLIER=1,DEFENDER_MP_MULTIPLIER=1,DEFENDER_PATK_MULTIPLIER=1,DEFENDER_MATK_MULTIPLIER=1,DEFENDER_PDEF_MULTIPLIER=1,DEFENDER_MDEF_MULTIPLIER=1,DEFENDER_AGRRO_RANGE_MULTIPLIER=1,DEFENDER_CLAN_HELP_RANGE_MULTIPLIER=1;
    internal static double Of(string kind,string stat)=>!ENABLE_NPC_STAT_MULTIPLIERS?1:stat switch
    {
        "maxHp"=>kind switch{"Monster"=>MONSTER_HP_MULTIPLIER,"RaidBoss" or "GrandBoss"=>RAIDBOSS_HP_MULTIPLIER,"Guard"=>GUARD_HP_MULTIPLIER,"Defender"=>DEFENDER_HP_MULTIPLIER,_=>1},
        "maxMp"=>kind switch{"Monster"=>MONSTER_MP_MULTIPLIER,"RaidBoss" or "GrandBoss"=>RAIDBOSS_MP_MULTIPLIER,"Guard"=>GUARD_MP_MULTIPLIER,"Defender"=>DEFENDER_MP_MULTIPLIER,_=>1},
        "pAtk"=>kind switch{"Monster"=>MONSTER_PATK_MULTIPLIER,"RaidBoss" or "GrandBoss"=>RAIDBOSS_PATK_MULTIPLIER,"Guard"=>GUARD_PATK_MULTIPLIER,"Defender"=>DEFENDER_PATK_MULTIPLIER,_=>1},
        "mAtk"=>kind switch{"Monster"=>MONSTER_MATK_MULTIPLIER,"RaidBoss" or "GrandBoss"=>RAIDBOSS_MATK_MULTIPLIER,"Guard"=>GUARD_MATK_MULTIPLIER,"Defender"=>DEFENDER_MATK_MULTIPLIER,_=>1},
        "pDef"=>kind switch{"Monster"=>MONSTER_PDEF_MULTIPLIER,"RaidBoss" or "GrandBoss"=>RAIDBOSS_PDEF_MULTIPLIER,"Guard"=>GUARD_PDEF_MULTIPLIER,"Defender"=>DEFENDER_PDEF_MULTIPLIER,_=>1},
        "mDef"=>kind switch{"Monster"=>MONSTER_MDEF_MULTIPLIER,"RaidBoss" or "GrandBoss"=>RAIDBOSS_MDEF_MULTIPLIER,"Guard"=>GUARD_MDEF_MULTIPLIER,"Defender"=>DEFENDER_MDEF_MULTIPLIER,_=>1},
        "aggro"=>kind switch{"Monster"=>MONSTER_AGRRO_RANGE_MULTIPLIER,"RaidBoss" or "GrandBoss"=>RAIDBOSS_AGRRO_RANGE_MULTIPLIER,"Guard"=>GUARD_AGRRO_RANGE_MULTIPLIER,"Defender"=>DEFENDER_AGRRO_RANGE_MULTIPLIER,_=>1},
        "help"=>kind switch{"Monster"=>MONSTER_CLAN_HELP_RANGE_MULTIPLIER,"RaidBoss" or "GrandBoss"=>RAIDBOSS_CLAN_HELP_RANGE_MULTIPLIER,"Guard"=>GUARD_CLAN_HELP_RANGE_MULTIPLIER,"Defender"=>DEFENDER_CLAN_HELP_RANGE_MULTIPLIER,_=>1},
        _=>1
    };
}
/// <summary>Monsters rise a little beside the place the data gives them.</summary>
internal static class RandomSpawnsConfig
{
    static RandomSpawnsConfig()=>Read();
    static void Read(){Settings.Fill(typeof(RandomSpawnsConfig));MOBS_LIST_NOT_RANDOM=[..Settings.Numbers("Custom/RandomSpawns.ini","MobsSpawnNotRandom","18812,18813,18814,22138")];}
    public static bool ENABLE_RANDOM_MONSTER_SPAWNS=true;
    public static int MOB_MAX_SPAWN_RANGE=150;
    internal static HashSet<int> MOBS_LIST_NOT_RANDOM=[];
}
internal static class PrivateStoreRangeConfig
{
    static PrivateStoreRangeConfig()=>Settings.Fill(typeof(PrivateStoreRangeConfig));
    public static int SHOP_MIN_RANGE_FROM_PLAYER=50,SHOP_MIN_RANGE_FROM_NPC=100;
}
/// <summary>Shops give nothing for what is brought to them.</summary>
internal static class MerchantZeroSellPriceConfig
{
    static MerchantZeroSellPriceConfig()=>Settings.Fill(typeof(MerchantZeroSellPriceConfig));
    public static bool MERCHANT_ZERO_SELL_PRICE=false;
}
/// <summary>Shortcuts for those who work on the server.</summary>
internal static class DevelopmentConfig
{
    static DevelopmentConfig()=>Settings.Fill(typeof(DevelopmentConfig));
    public static bool NO_QUESTS=false,NO_SPAWNS=false;
}
/// <summary>Who may still be created.</summary>
internal static class AllowedPlayerRacesConfig
{
    static AllowedPlayerRacesConfig()=>Settings.Fill(typeof(AllowedPlayerRacesConfig));
    public static bool ALLOW_HUMAN=true,ALLOW_ELF=true,ALLOW_DARKELF=true,ALLOW_ORC=true,ALLOW_DWARF=true,ALLOW_KAMAEL=true;
    internal static bool Allows(int race)=>race switch{0=>ALLOW_HUMAN,1=>ALLOW_ELF,2=>ALLOW_DARKELF,3=>ALLOW_ORC,4=>ALLOW_DWARF,_=>ALLOW_KAMAEL};
}
/// <summary>Mounts for everybody.</summary>
internal static class FreeMountsConfig
{
    static FreeMountsConfig()=>Settings.Fill(typeof(FreeMountsConfig));
    public static bool ENABLE_FREE_STRIDER=false,ENABLE_FREE_WYVERN=false;
}
/// <summary>The .hellbound command.</summary>
internal static class HellboundStatusConfig
{
    static HellboundStatusConfig()=>Settings.Fill(typeof(HellboundStatusConfig));
    public static bool HELLBOUND_STATUS=false;
}
/// <summary>An NPC that blesses by sets of skills.</summary>
internal static class SchemeBufferConfig
{
    static SchemeBufferConfig()=>Settings.Fill(typeof(SchemeBufferConfig));
    public static int BUFFER_MAX_SCHEMES=4,BUFFER_ITEM_ID=57,BUFFER_STATIC_BUFF_COST=-1;
}
/// <summary>A line on the screen of whoever enters.</summary>
internal static class ScreenWelcomeMessageConfig
{
    static ScreenWelcomeMessageConfig()=>Settings.Fill(typeof(ScreenWelcomeMessageConfig));
    public static bool WELCOME_MESSAGE_ENABLED=false;
    public static string WELCOME_MESSAGE_TEXT="Welcome to our server!";
    public static int WELCOME_MESSAGE_TIME=10000;
}
/// <summary>/time tells the time outside too.</summary>
internal static class ServerTimeConfig
{
    static ServerTimeConfig()=>Settings.Fill(typeof(ServerTimeConfig));
    public static bool DISPLAY_SERVER_TIME=false;
}
/// <summary>Whispers that are commands of a bot program.</summary>
internal static class WalkerBotProtectionConfig
{
    static WalkerBotProtectionConfig()=>Settings.Fill(typeof(WalkerBotProtectionConfig));
    public static bool L2WALKER_PROTECTION=false;
}
/// <summary>Warehouses offer their goods by kind and order.</summary>
internal static class WarehouseSortingConfig
{
    static WarehouseSortingConfig()=>Settings.Fill(typeof(WarehouseSortingConfig));
    public static bool ENABLE_WAREHOUSESORTING_CLAN=false,ENABLE_WAREHOUSESORTING_PRIVATE=false;
}
