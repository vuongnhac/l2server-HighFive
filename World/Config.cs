using HighFiveQuests;
namespace HighFiveWorld;
// Every class is filled from Data/world/config/ini on first use (see Settings); the values here only stand when a key is unknown.
internal static class AerialCleftConfig
{
    static AerialCleftConfig()=>Settings.Fill(typeof(AerialCleftConfig));
    public static bool CLEFT_ENABLED=true,CLEFT_IGNORE_SEED_STATE=false;
    public static int CLEFT_MIN_TEAM_PLAYERS=9,CLEFT_EVENT_TIME=25,CLEFT_COLLECT_TIME=5,CLEFT_RELOAD_TIME=60,CLEFT_RESPAWN_DELAY=10;
    public static int CLEFT_LARGE_COMPRESSOR_POINTS=100,CLEFT_SMALL_COMPRESSOR_POINTS=40,CLEFT_CAT_POINTS=10,CLEFT_PLAYER_POINTS=1;
    public static int CLEFT_REWARD_ID=13749,CLEFT_REWARD_COUNT_WINNER=50,CLEFT_REWARD_COUNT_LOSER=20,CLEFT_MIN_PARTICIPATION_TIME=15;
    public static int CLEFT_MAX_PLAYERS=18;
    public static int CLEFT_MIN_LEVEL=75;
}
internal static class FeatureConfig
{
    static FeatureConfig()=>Settings.Fill(typeof(FeatureConfig));
    public static bool ALLOW_MOUNTS_DURING_SIEGE=false;
    public static bool ALT_SEVENSIGNS_OPEN_CATACUMBS=false,ALT_SEVENSIGNS_OPEN_NECROPOLIS=false,ALT_GAME_CASTLE_DAWN=true,ALT_GAME_CASTLE_DUSK=true,ALT_STRICT_SEVENSIGNS=true;
    public static int ALT_FESTIVAL_MIN_PLAYER=5,ALT_MAXIMUM_PLAYER_CONTRIB=1000000,SSQ_JOIN_DAWN_ADENA_FEE=50000,FESTIVAL_WIN_POINTS=200;
    public static long ALT_FESTIVAL_MANAGER_START=120000,ALT_FESTIVAL_LENGTH=1200000,ALT_FESTIVAL_CYCLE_LENGTH=3600000,ALT_FESTIVAL_FIRST_SPAWN=120000,ALT_FESTIVAL_FIRST_SWARM=300000,
        ALT_FESTIVAL_SECOND_SPAWN=540000,ALT_FESTIVAL_SECOND_SWARM=720000,ALT_FESTIVAL_CHEST_SPAWN=900000;
    public static double ALT_SIEGE_DAWN_GATES_PDEF_MULT=1.1,ALT_SIEGE_DUSK_GATES_PDEF_MULT=.8,ALT_SIEGE_DAWN_GATES_MDEF_MULT=1.1,ALT_SIEGE_DUSK_GATES_MDEF_MULT=.8;
    public static int BALLISTA_POINTS=30;
    public static int FS_MAX_OWN_TIME=168;
    public static long CH_TELE_FEE_RATIO=604800000;
    public static int CH_TELE1_FEE=7000;
    public static int CH_TELE2_FEE=14000;
    public static long CH_SUPPORT_FEE_RATIO=86400000;
    public static int CH_SUPPORT1_FEE=2500;
    public static int CH_SUPPORT2_FEE=5000;
    public static int CH_SUPPORT3_FEE=7000;
    public static int CH_SUPPORT4_FEE=11000;
    public static int CH_SUPPORT5_FEE=21000;
    public static int CH_SUPPORT6_FEE=36000;
    public static int CH_SUPPORT7_FEE=37000;
    public static int CH_SUPPORT8_FEE=52000;
    public static long CH_MPREG_FEE_RATIO=86400000;
    public static int CH_MPREG1_FEE=2000;
    public static int CH_MPREG2_FEE=3750;
    public static int CH_MPREG3_FEE=6500;
    public static int CH_MPREG4_FEE=13750;
    public static int CH_MPREG5_FEE=20000;
    public static long CH_HPREG_FEE_RATIO=86400000;
    public static int CH_HPREG1_FEE=700;
    public static int CH_HPREG2_FEE=800;
    public static int CH_HPREG3_FEE=1000;
    public static int CH_HPREG4_FEE=1166;
    public static int CH_HPREG5_FEE=1500;
    public static int CH_HPREG6_FEE=1750;
    public static int CH_HPREG7_FEE=2000;
    public static int CH_HPREG8_FEE=2250;
    public static int CH_HPREG9_FEE=2500;
    public static int CH_HPREG10_FEE=3250;
    public static int CH_HPREG11_FEE=3270;
    public static int CH_HPREG12_FEE=4250;
    public static int CH_HPREG13_FEE=5166;
    public static long CH_EXPREG_FEE_RATIO=86400000;
    public static int CH_EXPREG1_FEE=3000;
    public static int CH_EXPREG2_FEE=6000;
    public static int CH_EXPREG3_FEE=9000;
    public static int CH_EXPREG4_FEE=15000;
    public static int CH_EXPREG5_FEE=21000;
    public static int CH_EXPREG6_FEE=23330;
    public static int CH_EXPREG7_FEE=30000;
    public static long CH_ITEM_FEE_RATIO=86400000;
    public static int CH_ITEM1_FEE=30000;
    public static int CH_ITEM2_FEE=70000;
    public static int CH_ITEM3_FEE=140000;
    public static long CH_CURTAIN_FEE_RATIO=604800000;
    public static int CH_CURTAIN1_FEE=2000;
    public static int CH_CURTAIN2_FEE=2500;
    public static long CH_FRONT_FEE_RATIO=259200000;
    public static int CH_FRONT1_FEE=1300;
    public static int CH_FRONT2_FEE=4000;
    public static bool CH_BUFF_FREE=false;
    public static long FS_TELE_FEE_RATIO=604800000;
    public static int FS_TELE1_FEE=1000;
    public static int FS_TELE2_FEE=10000;
    public static long FS_SUPPORT_FEE_RATIO=86400000;
    public static int FS_SUPPORT1_FEE=7000;
    public static int FS_SUPPORT2_FEE=17000;
    public static long FS_MPREG_FEE_RATIO=86400000;
    public static int FS_MPREG1_FEE=6500;
    public static int FS_MPREG2_FEE=9300;
    public static long FS_HPREG_FEE_RATIO=86400000;
    public static int FS_HPREG1_FEE=2000;
    public static int FS_HPREG2_FEE=3500;
    public static long FS_EXPREG_FEE_RATIO=86400000;
    public static int FS_EXPREG1_FEE=9000;
    public static int FS_EXPREG2_FEE=10000;
    public static int FS_UPDATE_FRQ=360;
    public static int FS_BLOOD_OATH_COUNT=1;
    public static int FS_MAX_SUPPLY_LEVEL=6;
    public static int FS_FEE_FOR_CASTLE=25000;
    public static int REPUTATION_SCORE_PER_KILL=1;
    public static bool ALLOW_WYVERN_ALWAYS=false;
    public static bool ALLOW_WYVERN_DURING_SIEGE=false;
    public static int CS_EXPREG1_FEE=63000;
    public static int CS_EXPREG2_FEE=70000;
    public static long CS_EXPREG_FEE_RATIO=604800000;
    public static int CS_HPREG1_FEE=12000;
    public static int CS_HPREG2_FEE=20000;
    public static long CS_HPREG_FEE_RATIO=604800000;
    public static int CS_MPREG1_FEE=45000;
    public static int CS_MPREG2_FEE=65000;
    public static long CS_MPREG_FEE_RATIO=604800000;
    public static int CS_SUPPORT1_FEE=49000;
    public static int CS_SUPPORT2_FEE=120000;
    public static long CS_SUPPORT_FEE_RATIO=604800000;
    public static int CS_TELE1_FEE=1000;
    public static int CS_TELE2_FEE=10000;
    public static long CS_TELE_FEE_RATIO=604800000;
    public static int INNER_DOOR_UPGRADE_PRICE2=750000;
    public static int INNER_DOOR_UPGRADE_PRICE3=900000;
    public static int INNER_DOOR_UPGRADE_PRICE5=1000000;
    public static int OUTER_DOOR_UPGRADE_PRICE2=3000000;
    public static int OUTER_DOOR_UPGRADE_PRICE3=4000000;
    public static int OUTER_DOOR_UPGRADE_PRICE5=5000000;
    public static int SSQ_DAWN_TICKET_BUNDLE=10;
    public static int SSQ_DAWN_TICKET_PRICE=1000;
    public static int SSQ_DAWN_TICKET_QUANTITY=300;
    public static int SSQ_MANORS_AGREEMENT_ID=6388;
    public static int TRAP_UPGRADE_PRICE1=3000000;
    public static int TRAP_UPGRADE_PRICE2=4000000;
    public static int TRAP_UPGRADE_PRICE3=5000000;
    public static int TRAP_UPGRADE_PRICE4=6000000;
    public static int WALL_UPGRADE_PRICE2=1600000;
    public static int WALL_UPGRADE_PRICE3=1800000;
    public static int WALL_UPGRADE_PRICE5=2000000;
    public static int RAID_RANKING_1ST=1250;
    public static int RAID_RANKING_2ND=900;
    public static int RAID_RANKING_3RD=700;
    public static int RAID_RANKING_4TH=600;
    public static int RAID_RANKING_5TH=450;
    public static int RAID_RANKING_6TH=350;
    public static int RAID_RANKING_7TH=300;
    public static int RAID_RANKING_8TH=200;
    public static int RAID_RANKING_9TH=150;
    public static int RAID_RANKING_10TH=100;
    public static int RAID_RANKING_UP_TO_50TH=25;
    public static int RAID_RANKING_UP_TO_100TH=12;
    public static int CLAN_LEVEL_6_COST=5000;
    public static int CLAN_LEVEL_6_REQUIREMENT=30;
    public static int CLAN_LEVEL_7_COST=10000;
    public static int CLAN_LEVEL_7_REQUIREMENT=50;
    public static int CLAN_LEVEL_8_COST=20000;
    public static int CLAN_LEVEL_8_REQUIREMENT=80;
    public static int CLAN_LEVEL_9_COST=40000;
    public static int CLAN_LEVEL_9_REQUIREMENT=120;
    public static int CLAN_LEVEL_10_COST=40000;
    public static int CLAN_LEVEL_10_REQUIREMENT=140;
    public static int CLAN_LEVEL_11_COST=75000;
    public static int CLAN_LEVEL_11_REQUIREMENT=170;
}
/// <summary>How many characters of one address may take part in something.</summary>
internal static class DualboxCheckConfig
{
    static DualboxCheckConfig()=>Read();
    static void Read()
    {
        Settings.Fill(typeof(DualboxCheckConfig));known.Clear();
        foreach(string row in Settings.Text("Custom/DualboxCheck.ini","DualboxCheckWhitelist","127.0.0.1,0").Split(';',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries))
            if(row.Split(',') is [var address,var more]&&int.TryParse(more,out int count))known[address.Trim()]=count;
    }
    static readonly Dictionary<string,int> known=[];
    public static int DUALBOX_CHECK_MAX_L2EVENT_PARTICIPANTS_PER_IP=0;
    /// <summary>The number allowed from an address, or null when there is no limit.</summary>
    internal static int? Most(int usual,string address)=>usual<=0?null:!known.TryGetValue(address,out int more)?usual:more<=0?null:usual+more;
}
internal static class GeneralConfig
{
    static GeneralConfig()=>Settings.Fill(typeof(GeneralConfig));
    public static bool SERVER_GMONLY=false;
    public static bool CUSTOM_SKILLS_LOAD=false;
    public static bool GM_GIVE_SPECIAL_SKILLS=false;
    public static bool ALLOW_PARTY_IN_SAME_EVENT=true;
    /// <summary>Milliseconds between two stores of what a character has at work.</summary>
    public static int CHAR_DATA_STORE_INTERVAL=900000;
    public static bool GM_GIVE_SPECIAL_AURA_SKILLS=false;
    public static bool GM_RESTART_FIGHTING=true;
    public static long DEFAULT_PUNISH_PARAM=0;
    public static int ALT_BIRTHDAY_GIFT=22187;
    public static string ALT_BIRTHDAY_MAIL_SUBJECT="Happy Birthday!";
    public static int RIFT_MIN_PARTY_SIZE=5,RIFT_MAX_JUMPS=4,RIFT_SPAWN_DELAY=10000,RIFT_AUTO_JUMPS_TIME_MIN=480,RIFT_AUTO_JUMPS_TIME_MAX=600;
    public static int RIFT_ENTER_COST_RECRUIT=18,RIFT_ENTER_COST_SOLDIER=21,RIFT_ENTER_COST_OFFICER=24,RIFT_ENTER_COST_CAPTAIN=27,RIFT_ENTER_COST_COMMANDER=30,RIFT_ENTER_COST_HERO=33;
    public static double RIFT_BOSS_ROOM_TIME_MUTIPLY=1.5;
    public static bool ALLOW_FISHING=true,ALT_FISH_CHAMPIONSHIP_ENABLED=true;
    public static int ALT_FISH_CHAMPIONSHIP_REWARD_ITEM=57,ALT_FISH_CHAMPIONSHIP_REWARD_1=800000,ALT_FISH_CHAMPIONSHIP_REWARD_2=500000,ALT_FISH_CHAMPIONSHIP_REWARD_3=300000,ALT_FISH_CHAMPIONSHIP_REWARD_4=200000,ALT_FISH_CHAMPIONSHIP_REWARD_5=100000;
    public static bool ALLOW_LOTTERY=true,ALLOW_RACE=true;
    public static long ALT_LOTTERY_PRIZE=50000,ALT_LOTTERY_TICKET_PRICE=2000,ALT_LOTTERY_2_AND_1_NUMBER_PRIZE=200;
    public static double ALT_LOTTERY_5_NUMBER_RATE=.6,ALT_LOTTERY_4_NUMBER_RATE=.2,ALT_LOTTERY_3_NUMBER_RATE=.2;
    public static bool HBCE_FAIR_PLAY=true;
    public static int PEACE_ZONE_MODE=0;
    public static bool SKILL_CHECK_ENABLE=true,SKILL_CHECK_REMOVE=true;
    public static bool ALLOW_MANOR=true;
    public static bool ALLOW_CURSED_WEAPONS=true;
    public static bool ENABLE_FALLING_DAMAGE=true;
    public static int ALT_MANOR_APPROVE_MIN=30;
    public static int ALT_MANOR_APPROVE_TIME=4;
    public static int ALT_MANOR_MAINTENANCE_MIN=6;
    public static int ALT_MANOR_REFRESH_MIN=00;
    public static int ALT_MANOR_REFRESH_TIME=20;
    public static int EJECT_DEAD_PLAYER_TIME=60*1000;
    public static int INSTANCE_FINISH_TIME=300*1000;
    public static int MIN_BLOCK_CHECKER_TEAM_MEMBERS=2;
    public static int AUTODESTROY_ITEM_AFTER=600;
    public static int HERB_AUTO_DESTROY_TIME=60000;
    public static int WEAR_PRICE=10;
    public static int ALT_ITEM_AUCTION_EXPIRED_AFTER=14;
}
internal static class GraciaSeedsConfig
{
    static GraciaSeedsConfig()=>Settings.Fill(typeof(GraciaSeedsConfig));
    public static int EROSION_ATTACK_MAX_PLAYERS=27;
    public static int EROSION_ATTACK_MIN_PLAYERS=18;
    public static int EROSION_DEFENCE_MAX_PLAYERS=27;
    public static int EROSION_DEFENCE_MIN_PLAYERS=18;
    public static int HEART_ATTACK_MAX_PLAYERS=27;
    public static int HEART_ATTACK_MIN_PLAYERS=18;
    public static int HEART_DEFENCE_MAX_PLAYERS=27;
    public static int HEART_DEFENCE_MIN_PLAYERS=18;
    public static int MAX_TIAT_PLAYERS=45;
    public static int MIN_TIAT_LEVEL=75;
    public static int MIN_TIAT_PLAYERS=36;
}
internal static class GrandBossConfig
{
    static GrandBossConfig()=>Settings.Fill(typeof(GrandBossConfig));
    public static bool ANTHARAS_RECOGNIZE_HERO=true;
    public static int CORE_SPAWN_INTERVAL=60,CORE_SPAWN_RANDOM=24,ORFEN_SPAWN_INTERVAL=48,ORFEN_SPAWN_RANDOM=20,QUEEN_ANT_SPAWN_INTERVAL=36,QUEEN_ANT_SPAWN_RANDOM=17;
    public static int ANTHARAS_SPAWN_INTERVAL=120;
    public static int ANTHARAS_SPAWN_RANDOM=24;
    public static int ANTHARAS_WAIT_TIME=20;
    public static bool BAIUM_RECOGNIZE_HERO=true;
    public static int BAIUM_SPAWN_INTERVAL=120;
    public static int BAIUM_SPAWN_RANDOM=3;
    public static int BELETH_SPAWN_INTERVAL=120;
    public static int BELETH_SPAWN_RANDOM=24;
    public static bool VALAKAS_RECOGNIZE_HERO=true;
    public static int VALAKAS_SPAWN_INTERVAL=120;
    public static int VALAKAS_SPAWN_RANDOM=24;
    public static int VALAKAS_WAIT_TIME=30;
}
internal static class NpcConfig
{
    static NpcConfig()=>Settings.Fill(typeof(NpcConfig));
    public static bool ANNOUNCE_MAMMON_SPAWN=false;
    public static bool RAID_DISABLE_CURSE=false;
    public static bool ALT_GAME_VIEWNPC=false;
    public static double RAID_HP_REGEN_MULTIPLIER=1.0;
    public static double RAID_MP_REGEN_MULTIPLIER=1.0;
    public static int DEFAULT_CORPSE_TIME=7;
    public static int GRAND_CHAOS_TIME=30;
    public static int MAX_DRIFT_RANGE=300;
    public static int MINION_CHAOS_TIME=60;
    public static readonly Dictionary<int,int> MINIONS_RESPAWN_TIME=new(){[22450]=30,[22371]=120,[22543]=0,[25545]=0,[22424]=30,[22425]=30,[22426]=30,[22427]=30,[22428]=30,[22429]=30,[22430]=30,[22432]=30,[22433]=30,[22434]=30,[22435]=30,[22436]=30,[22437]=30,[22438]=30,[25596]=30,[25605]=0,[25606]=0,[25607]=0,[25608]=0};
    public static int RAID_CHAOS_TIME=60;
    public static int RAID_MINION_RESPAWN_TIMER=300000;
    public static int SPOILED_CORPSE_EXTEND_TIME=10;
    public static int RAID_DROP_PROTECTION_TIME=300000;
}
internal static class PlayerConfig
{
    static PlayerConfig()=>Read();
    public static bool STORE_SKILL_COOLTIME=true,SUBCLASS_STORE_SKILL_COOLTIME=false,ALT_STORE_DANCES=false,ALT_STORE_TOGGLES=false;
    static void Read()
    {
        Settings.Fill(typeof(PlayerConfig));if(MAX_SP<0)MAX_SP=long.MaxValue;
        PARTY_XP_CUTOFF_METHOD=Settings.Text("Player.ini","PartyXpCutoffMethod","LEVEL").ToUpperInvariant();
        PARTY_XP_CUTOFF_GAPS=Settings.Numbers("Player.ini","PartyXpCutoffGaps","0,9;10,14;15,99");
        PARTY_XP_CUTOFF_GAP_PERCENTS=Settings.Numbers("Player.ini","PartyXpCutoffGapPercent","100;30;0");
        AUTO_LOOT_ITEM_IDS=[..Settings.Numbers("Player.ini","AutoLootItemIds","0")];
    }
    public static int BUFFS_MAX_AMOUNT=20;
    public static int TRIGGERED_BUFFS_MAX_AMOUNT=12;
    public static int DANCES_MAX_AMOUNT=12;
    public static double HP_REGEN_MULTIPLIER=1.0;
    public static double MP_REGEN_MULTIPLIER=1.0;
    public static double CP_REGEN_MULTIPLIER=1.0;
    public static bool ALT_GAME_SUBCLASS_EVERYWHERE=false;
    public static bool ALT_GAME_SUBCLASS_WITHOUT_QUESTS=false;
    public static int ALT_PARTY_RANGE=1500;
    public static bool ENABLE_VITALITY=true;
    public static bool NEVIT_ENABLED=true,NEVIT_IGNORE_ADVENT_TIME=false;
    public static int NEVIT_MAX_POINTS=7200,NEVIT_BONUS_EFFECT_TIME=180,NEVIT_ADVENT_TIME=14400;
    public static bool RECOVER_VITALITY_ON_RECONNECT=true;
    public static int STARTING_VITALITY_POINTS=20000;
    public static bool RAIDBOSS_USE_VITALITY=true;
    public static double MAX_BONUS_EXP=3.5;
    public static double MAX_BONUS_SP=3.5;
    public static string PARTY_XP_CUTOFF_METHOD="";
    public static double PARTY_XP_CUTOFF_PERCENT=3;
    public static int PARTY_XP_CUTOFF_LEVEL=20;
    /// <summary>Lowest and highest distance to the strongest member, in pairs, and the percentage left for each pair.</summary>
    public static int[] PARTY_XP_CUTOFF_GAPS=[];
    public static int[] PARTY_XP_CUTOFF_GAP_PERCENTS=[];
    public static bool PLAYER_DELEVEL=true;
    public static bool DECREASE_SKILL_LEVEL=true;
    public static bool PEACE_ZONE_DEATH_NO_PENALTY=true;
    public static int DEATH_PENALTY_CHANCE=20;
    public static double RESPAWN_RESTORE_CP=0.0;
    public static double RESPAWN_RESTORE_HP=0.65;
    public static double RESPAWN_RESTORE_MP=0.0;
    public static long MAX_SP=50000000000;
    public static bool ALT_GAME_KARMA_PLAYER_CAN_USE_GK=false;
    public static bool ALT_GAME_KARMA_PLAYER_CAN_SHOP=true;
    public static bool ALT_GAME_KARMA_PLAYER_CAN_TELEPORT=true;
    public static bool ALT_GAME_KARMA_PLAYER_CAN_TRADE=true;
    public static bool ALT_GAME_KARMA_PLAYER_CAN_USE_WAREHOUSE=true;
    public static bool AUTO_LEARN_FS_SKILLS=false;
    public static bool AUTO_LEARN_SKILLS=false;
    public static bool AUTO_LEARN_SKILLS_WITHOUT_ITEMS=false;
    public static int FEE_DELETE_SUBCLASS_SKILLS=10000000;
    public static int FEE_DELETE_TRANSFER_SKILLS=10000000;
    public static int MAX_OFFSET_ON_TELEPORT=50;
    public static int MAX_SUBCLASS=3;
    public static long MAX_ADENA=99900000000;
    public static int MAX_FREE_TELEPORT_LEVEL=40;
    public static int ALT_PERFECT_SHLD_BLOCK=10;
    public static int MAX_PCRIT_RATE=500;
    public static int MAX_MCRIT_RATE=200;
    public static bool ALT_GAME_MAGICFAILURES=true;
    public static bool CALCULATE_MAGIC_SUCCESS_BY_SKILL_MAGIC_LEVEL=true;
    public static int MAX_RUN_SPEED=250;
    public static int MAX_PATK_SPEED=1500;
    public static int MAX_MATK_SPEED=1999;
    public static int MAX_EVASION=250;
    public static int INVENTORY_MAXIMUM_DWARF=100;
    public static int INVENTORY_MAXIMUM_NO_DWARF=80;
    public static int INVENTORY_MAXIMUM_GM=250;
    public static int INVENTORY_MAXIMUM_QUEST_ITEMS=100;
    public static int WAREHOUSE_SLOTS_DWARF=120;
    public static int WAREHOUSE_SLOTS_NO_DWARF=100;
    public static int WAREHOUSE_SLOTS_CLAN=150;
    public static int ALT_FREIGHT_SLOTS=200;
    public static int ALT_FREIGHT_PRICE=1000;
    public static int MAX_PVTSTORESELL_SLOTS_DWARF=4;
    public static int MAX_PVTSTORESELL_SLOTS_OTHER=3;
    public static int MAX_PVTSTOREBUY_SLOTS_DWARF=5;
    public static int MAX_PVTSTOREBUY_SLOTS_OTHER=4;
    public static int DWARF_RECIPE_LIMIT=50;
    public static int COMMON_RECIPE_LIMIT=50;
    public static int BASE_SUBCLASS_LEVEL=40;
    public static int ALT_CLAN_JOIN_DAYS=1;
    public static int ALT_CLAN_CREATE_DAYS=10;
    public static int ALT_CLAN_DISSOLVE_DAYS=7;
    public static int ALT_ALLY_JOIN_DAYS_WHEN_LEAVED=1;
    public static int ALT_ALLY_JOIN_DAYS_WHEN_DISMISSED=1;
    public static int ALT_CREATE_ALLY_DAYS_WHEN_DISSOLVED=1;
    public static int ALT_CLAN_MEMBERS_FOR_WAR=15;
    public static int ALT_MAX_NUM_OF_CLANS_IN_ALLY=3;
    public static int ALT_PARTY_MAX_MEMBERS=9;
    public static int CASTLE_ZONE_FAME_TASK_FREQUENCY=300;
    public static int CASTLE_ZONE_FAME_AQUIRE_POINTS=125;
    public static int MAX_PERSONAL_FAME_POINTS=100000;
    public static int MAX_PETITIONS_PER_PLAYER=5;
    public static int MAX_PETITIONS_PENDING=25;
    public static int DELETE_DAYS=1;
    public static double ENCHANT_CHANCE_ELEMENT_STONE=50;
    public static double ENCHANT_CHANCE_ELEMENT_CRYSTAL=30;
    public static double ENCHANT_CHANCE_ELEMENT_JEWEL=20;
    public static double ENCHANT_CHANCE_ELEMENT_ENERGY=10;
    public static bool AUTO_LOOT=false;
    public static bool AUTO_LOOT_RAIDS=false;
    public static bool AUTO_LOOT_HERBS=false;
    public static int PLAYER_SPAWN_PROTECTION=0;
    public static HashSet<int> AUTO_LOOT_ITEM_IDS=[];
}
internal static class RatesConfig
{
    static RatesConfig()=>Read();
    static void Read()
    {
        Settings.Fill(typeof(RatesConfig));
        // A negative rate inside instances means the ordinary one.
        if(RATE_INSTANCE_XP<0)RATE_INSTANCE_XP=RATE_XP;
        if(RATE_INSTANCE_SP<0)RATE_INSTANCE_SP=RATE_SP;
        if(RATE_INSTANCE_PARTY_XP<0)RATE_INSTANCE_PARTY_XP=RATE_PARTY_XP;
        if(RATE_INSTANCE_PARTY_SP<0)RATE_INSTANCE_PARTY_SP=RATE_PARTY_SP;
        if(RATE_KARMA_LOST==-1)RATE_KARMA_LOST=RATE_XP;
        RATE_DROP_AMOUNT_BY_ID=Settings.Pairs("Rates.ini","DropAmountMultiplierByItemId","");
        RATE_DROP_CHANCE_BY_ID=Settings.Pairs("Rates.ini","DropChanceMultiplierByItemId","");
    }
    public static int EVENT_ITEM_MAX_LEVEL_DIFFERENCE=9;
    public static Dictionary<int,double> RATE_DROP_AMOUNT_BY_ID=[],RATE_DROP_CHANCE_BY_ID=[];
    public static double RATE_XP=1.0;
    public static double RATE_SP=1.0;
    public static double RATE_PARTY_XP=1.0;
    public static double RATE_PARTY_SP=1.0;
    public static double RATE_INSTANCE_XP=-1.0;
    public static double RATE_INSTANCE_SP=-1.0;
    public static double RATE_INSTANCE_PARTY_XP=-1.0;
    public static double RATE_INSTANCE_PARTY_SP=-1.0;
    public static double RATE_EXTRACTABLE=1.0;
    public static int RATE_DROP_MANOR=1;
    public static double QUEST_ITEM_DROP_AMOUNT_MULTIPLIER=1.0;
    public static double RATE_QUEST_REWARD=1.0;
    public static double RATE_QUEST_REWARD_XP=1.0;
    public static double RATE_QUEST_REWARD_SP=1.0;
    public static double RATE_QUEST_REWARD_ADENA=1.0;
    public static bool RATE_QUEST_REWARD_USE_MULTIPLIERS=false;
    public static double RATE_QUEST_REWARD_POTION=1.0;
    public static double RATE_QUEST_REWARD_SCROLL=1.0;
    public static double RATE_QUEST_REWARD_RECIPE=1.0;
    public static double RATE_QUEST_REWARD_MATERIAL=1.0;
    public static int MONSTER_EXP_MAX_LEVEL_DIFFERENCE=11;
    public static double RATE_HB_TRUST_INCREASE=1.0;
    public static double RATE_HB_TRUST_DECREASE=1.0;
    public static double RATE_VITALITY_LEVEL_1=1.5;
    public static double RATE_VITALITY_LEVEL_2=2.0;
    public static double RATE_VITALITY_LEVEL_3=2.5;
    public static double RATE_VITALITY_LEVEL_4=3.0;
    public static double RATE_RECOVERY_VITALITY_PEACE_ZONE=1.0;
    public static double RATE_VITALITY_LOST=1.0;
    public static double RATE_VITALITY_GAIN=1.0;
    public static double RATE_RECOVERY_ON_RECONNECT=4.0;
    public static double RATE_KARMA_LOST=-1.0;
    public static double RATE_KARMA_EXP_LOST=1.0;
    public static double RATE_SIEGE_GUARDS_PRICE=1.0;
    public static int PLAYER_DROP_LIMIT=3;
    public static int PLAYER_RATE_DROP=5;
    public static int PLAYER_RATE_DROP_ITEM=70;
    public static int PLAYER_RATE_DROP_EQUIP=25;
    public static int PLAYER_RATE_DROP_EQUIP_WEAPON=5;
    public static double PET_XP_RATE=1.0;
    public static int PET_FOOD_RATE=1;
    public static double SINEATER_XP_RATE=1.0;
    public static int KARMA_DROP_LIMIT=10;
    public static int KARMA_RATE_DROP=70;
    public static int KARMA_RATE_DROP_ITEM=50;
    public static int KARMA_RATE_DROP_EQUIP=40;
    public static int KARMA_RATE_DROP_EQUIP_WEAPON=10;
    public static double RATE_DEATH_DROP_AMOUNT_MULTIPLIER=1.0;
    public static double RATE_SPOIL_DROP_AMOUNT_MULTIPLIER=1.0;
    public static double RATE_HERB_DROP_AMOUNT_MULTIPLIER=1.0;
    public static double RATE_RAID_DROP_AMOUNT_MULTIPLIER=1.0;
    public static double RATE_DEATH_DROP_CHANCE_MULTIPLIER=1.0;
    public static double RATE_SPOIL_DROP_CHANCE_MULTIPLIER=1.0;
    public static double RATE_HERB_DROP_CHANCE_MULTIPLIER=1.0;
    public static double RATE_RAID_DROP_CHANCE_MULTIPLIER=1.0;
    public static int DROP_MAX_OCCURRENCES_NORMAL=2;
    public static int DROP_MAX_OCCURRENCES_RAIDBOSS=7;
    public static int DROP_ADENA_MIN_LEVEL_DIFFERENCE=8;
    public static int DROP_ADENA_MAX_LEVEL_DIFFERENCE=15;
    public static double DROP_ADENA_MIN_LEVEL_GAP_CHANCE=10.0;
    public static int DROP_ITEM_MIN_LEVEL_DIFFERENCE=5;
    public static int DROP_ITEM_MAX_LEVEL_DIFFERENCE=10;
    public static double DROP_ITEM_MIN_LEVEL_GAP_CHANCE=10.0;
}
internal static class PvpConfig
{
    static PvpConfig()=>Read();
    static void Read()
    {
        Settings.Fill(typeof(PvpConfig));
        KARMA_LIST_NONDROPPABLE_PET_ITEMS=[..Settings.Numbers("PVP.ini","ListOfPetItems","2375,3500,3501,3502,4422,4423,4424,4425,6648,6649,6650,9882")];
        KARMA_LIST_NONDROPPABLE_ITEMS=[..Settings.Numbers("PVP.ini","ListOfNonDroppableItems","57,1147,425,1146,461,10,2368,7,6,2370,2369,6842,6611,6612,6613,6614,6615,6616,6617,6618,6619,6620,6621,7694,8181,5575,7694,9388,9389,9390")];
    }
    public static HashSet<int> KARMA_LIST_NONDROPPABLE_PET_ITEMS=[],KARMA_LIST_NONDROPPABLE_ITEMS=[];
    public static bool KARMA_DROP_GM=false;
    public static bool KARMA_AWARD_PK_KILL=false;
    public static int KARMA_PK_LIMIT=5;
    public static string KARMA_NONDROPPABLE_PET_ITEMS="2375,3500,3501,3502,4422,4423,4424,4425,6648,6649,6650,9882";
    public static string KARMA_NONDROPPABLE_ITEMS="57,1147,425,1146,461,10,2368,7,6,2370,2369,6842,6611,6612,6613,6614,6615,6616,6617,6618,6619,6620,6621,7694,8181,5575,7694,9388,9389,9390";
    public static int ANTIFEED_INTERVAL=120000;
    public static int PVP_NORMAL_TIME=120000;
    public static int PVP_PVP_TIME=60000;
    public static bool FLAG_PLAYER_ON_RAID_ATTACK=true;
    public static bool FLAG_PLAYER_ON_CHAMPION_ATTACK=true;
    public static bool SUPPORT_FLAGGED_ALLY_NO_FLAG=false;
}
internal static class OlympiadConfig
{
    static OlympiadConfig()=>Settings.Fill(typeof(OlympiadConfig));
    public static bool OLYMPIAD_ENABLED=true;
    public static bool OLYMPIAD_ANNOUNCE_GAMES=true;
    public static int OLYMPIAD_START_TIME=18;
    public static int OLYMPIAD_MIN=0;
    public static int OLYMPIAD_MAX_BUFFS=5;
    public static long OLYMPIAD_CPERIOD=21600000;
    public static long OLYMPIAD_BATTLE=300000;
    public static long OLYMPIAD_WPERIOD=604800000;
    public static long OLYMPIAD_VPERIOD=86400000;
    public static int OLYMPIAD_START_POINTS=10;
    public static int OLYMPIAD_WEEKLY_POINTS=10;
    public static int OLYMPIAD_CLASSED=11;
    public static int OLYMPIAD_NONCLASSED=11;
    public static int OLYMPIAD_TEAMS=6;
    public static int OLYMPIAD_REG_DISPLAY=100;
    public static int OLYMPIAD_COMP_RITEM=13722;
    public static int OLYMPIAD_MIN_MATCHES=15;
    public static int OLYMPIAD_GP_PER_POINT=1000;
    public static int OLYMPIAD_HERO_POINTS=200;
    public static int OLYMPIAD_RANK1_POINTS=100;
    public static int OLYMPIAD_RANK2_POINTS=75;
    public static int OLYMPIAD_RANK3_POINTS=55;
    public static int OLYMPIAD_RANK4_POINTS=40;
    public static int OLYMPIAD_RANK5_POINTS=30;
    public static int OLYMPIAD_MAX_POINTS=10;
    public static int OLYMPIAD_DIVIDER_CLASSED=5;
    public static int OLYMPIAD_DIVIDER_NON_CLASSED=5;
    public static int OLYMPIAD_MAX_WEEKLY_MATCHES=70;
    public static int OLYMPIAD_MAX_WEEKLY_MATCHES_NON_CLASSED=60;
    public static int OLYMPIAD_MAX_WEEKLY_MATCHES_CLASSED=30;
    public static int OLYMPIAD_MAX_WEEKLY_MATCHES_TEAM=10;
    public static int OLYMPIAD_WAIT_TIME=120;
    internal const int CLAN_HERO_POINTS=1000;
    internal const long CLOSING=600000;
    internal static int RankPoints(int rank)=>rank switch{1=>OLYMPIAD_RANK1_POINTS,2=>OLYMPIAD_RANK2_POINTS,3=>OLYMPIAD_RANK3_POINTS,4=>OLYMPIAD_RANK4_POINTS,_=>OLYMPIAD_RANK5_POINTS};
    static (int,long)[] Prize(string key,string usual)=>[..Settings.Pairs("Olympiad.ini",key,usual).Select(p=>(p.Key,(long)p.Value))];
    static readonly (int,long)[] classed=Prize("OlympiadClassedReward","13722,50"),free=Prize("OlympiadNonClassedReward","13722,40"),team=Prize("OlympiadTeamReward","13722,85");
    internal static (int Item,long Count)[] Reward(CompetitionType type)=>type switch{CompetitionType.CLASSED=>classed,CompetitionType.NON_CLASSED=>free,_=>team};
}
internal static class UndergroundColiseumConfig
{
    static UndergroundColiseumConfig()=>Settings.Fill(typeof(UndergroundColiseumConfig));
    public static string UC_START_TIME="0 17 * * *";
    public static int UC_TIME_PERIOD=2,UC_PARTY_SIZE=7,UC_RESS_TIME=10;
    public static bool UC_ALLOW_ANNOUNCE=false;
}
/// <summary>How many hired guards each castle may post.</summary>
internal static class SiegeConfig
{
    static SiegeConfig()=>Settings.Fill(typeof(SiegeConfig));
    public static int GLUDIO=176,DION=176,GIRAN=176,OREN=176,ADEN=352,INNADRIL=176,GODDARD=176,RUNE=352,SCHUTTGART=176;
}
/// <summary>Clan halls won in battle.</summary>
internal static class ConquerableHallSiegeConfig
{
    static ConquerableHallSiegeConfig()=>Settings.Fill(typeof(ConquerableHallSiegeConfig));
    public static int CHS_MAX_ATTACKERS=500,CHS_CLAN_MINLEVEL=4,CHS_MAX_FLAGS_PER_CLAN=1,CHS_FAME_AMOUNT=0,CHS_FAME_FREQUENCY=0;
    public static bool CHS_ENABLE_FAME=false;
}
