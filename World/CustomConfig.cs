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
    static ServerConfig()=>Settings.Fill(typeof(ServerConfig));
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
