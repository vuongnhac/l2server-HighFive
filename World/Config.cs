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
    public static int TAKE_FORT_POINTS=200,LOOSE_FORT_POINTS=0,TAKE_CASTLE_POINTS=1500,LOOSE_CASTLE_POINTS=3000,CASTLE_DEFENDED_POINTS=750,HERO_POINTS=1000,ROYAL_GUARD_COST=5000,KNIGHT_UNIT_COST=10000;
    /// <summary>What a clan gains when one of its students graduates: most for who joined young, least for who joined late.</summary>
    public static int JOIN_ACADEMY_MIN_REP_SCORE=190,JOIN_ACADEMY_MAX_REP_SCORE=650;
    public static int BLOODALLIANCE_POINTS=500,BLOODOATH_POINTS=200,KNIGHTSEPAULETTE_POINTS=20;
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
    public static int DUALBOX_CHECK_MAX_PLAYERS_PER_IP=0,DUALBOX_CHECK_MAX_OLYMPIAD_PARTICIPANTS_PER_IP=0,DUALBOX_CHECK_MAX_OFFLINEPLAY_PER_IP=0,DUALBOX_CHECK_MAX_OFFLINEPLAY_PREMIUM_PER_IP=0;
    public static bool DUALBOX_COUNT_OFFLINE_TRADERS=false;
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
    public static bool GM_DEBUG_HTML_PATHS=true;
    public static bool BOTREPORT_ENABLE=false,BOTREPORT_ALLOW_REPORTS_FROM_SAME_CLAN_MEMBERS=false;
    public static string BOTREPORT_RESETPOINT_HOUR="00:00";
    public static int BOTREPORT_REPORT_DELAY=1800000;
    internal static (int Hour,int Minute) ReportReset=>BOTREPORT_RESETPOINT_HOUR.Split(':') is [var h,var m]&&int.TryParse(h,out int hour)&&int.TryParse(m,out int minute)&&hour is >=0 and <24&&minute is >=0 and <60?(hour,minute):(0,0);
    /// <summary>Whether the staff has to meet the conditions of items and skills like everybody else.</summary>
    public static bool GM_ITEM_RESTRICTION=true,GM_SKILL_RESTRICTION=true;
    public static bool EVERYBODY_HAS_ADMIN_RIGHTS=false,GM_HERO_AURA=false,GM_ANNOUNCER_NAME=false,USE_SUPER_HASTE_AS_GM_SPEED=false,SKILL_CHECK_GM=true;
    public static bool ALLOW_WEAR=true,RESTORE_PLAYER_INSTANCE=false,ALLOW_SUMMON_IN_INSTANCE=false,ALLOW_WATER=true,ALLOW_RENTPET=false,SERVER_NEWS=false;
    public static int WEAR_DELAY=5,BOAT_BROADCAST_RADIUS=20000,BOOKMARK_CONSUME_ITEM_ID=-1;
    /// <summary>Hours between two stores of the manor, unless every deed is stored at once.</summary>
    public static int ALT_MANOR_SAVE_PERIOD_RATE=2;
    public static bool ALT_MANOR_SAVE_ALL_ACTIONS=false;
    public static bool ALT_ITEM_AUCTION_ENABLED=true;
    /// <summary>Milliseconds by which late bids go on moving the end of an auction.</summary>
    public static int ALT_ITEM_AUCTION_TIME_EXTENDS_ON_BID=0;
    public static bool ONLY_GM_ITEMS_FREE=true,JAIL_IS_PVP=false,ENABLE_BLOCK_CHECKER_EVENT=false,HELLBOUND_WITHOUT_QUEST=false,CORRECT_PRICES=true,DEBUFF_DURATION_USES_RESISTS=true;
    public static bool ENABLE_PRIME_SHOP=false;
    /// <summary>The item the prime shop takes, or -1 for the points of the account.</summary>
    public static int PRIME_SHOP_ITEM_ID=-1;
    /// <summary>Seconds between two gestures of somebody who has nothing to do. Zero for the highest turns them off.</summary>
    public static int MIN_NPC_ANIMATION=5,MAX_NPC_ANIMATION=60,MIN_MONSTER_ANIMATION=5,MAX_MONSTER_ANIMATION=60;
    public static bool DESTROY_DROPPED_PLAYER_ITEM=false,DESTROY_EQUIPABLE_PLAYER_ITEM=false,DESTROY_ALL_ITEMS=false,MULTIPLE_ITEM_DROP=true;
    /// <summary>Whether what lies on the ground outlasts a restart, and the milliseconds between two saves of it.</summary>
    public static bool SAVE_DROPPED_ITEM=false,EMPTY_DROPPED_ITEM_TABLE_AFTER_LOAD=false,CLEAR_DROPPED_ITEM_TABLE=false;
    public static int SAVE_DROPPED_ITEM_INTERVAL=3600000;
    public static bool SERVER_GMONLY=false;
    public static bool GM_STARTUP_BUILDER_HIDE=true,GM_STARTUP_INVULNERABLE=true,GM_STARTUP_INVISIBLE=true,GM_STARTUP_SILENCE=false,GM_STARTUP_AUTO_LIST=false,GM_STARTUP_DIET_MODE=false;
    /// <summary>Whether the staff may trade and drop what nobody else can.</summary>
    public static bool GM_TRADE_RESTRICTED_ITEMS=false;
    public static bool ALLOW_DISCARDITEM=true,ALLOW_MAIL=true,ALLOW_ATTACHMENTS=true,ALLOW_REFUND=true;
    public static int MINIMUM_CHAT_LEVEL=0;
    public static bool USE_SAY_FILTER=false;
    public static string CHAT_FILTER_CHARS="^_^";
    public static bool JAIL_DISABLE_CHAT=true,JAIL_DISABLE_TRANSACTION=false;
    public static int NORMAL_ENCHANT_COST_MULTIPLIER=1,SAFE_ENCHANT_COST_MULTIPLIER=5;
    public static long MULTISELL_AMOUNT_LIMIT=10000;
    public static bool ENABLE_COMMUNITY_BOARD=true;
    public static string BBS_DEFAULT="_bbshome";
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
    public static int SOD_TIAT_KILL_COUNT=10,SOI_COHEMENES_KILL_COUNT=10,SOI_EKIMUS_KILL_COUNT=5,HALL_OF_EROSION_DEFENCES_COUNT=10;
    /// <summary>Milliseconds the Seed of Destruction stays open once Tiat is beaten.</summary>
    public static long SOD_STAGE_2_LENGTH=43200000;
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
    public static int BELETH_MIN_PLAYERS=36;
    public static bool DISABLE_RAIDBOSS_HEAL_FROM_PLAYERS=false,DISABLE_RAIDBOSS_BUFF_FROM_PLAYERS=false;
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
    internal static HashSet<int> PetStables=>[..Settings.Numbers("NPC.ini","ListPetRentNpc","30827")];
    public static int INVENTORY_MAXIMUM_PET=12;
    public static bool ALT_ATTACKABLE_NPCS=true,ATTACKABLES_CAMP_PLAYER_CORPSES=false,SHOW_CREST_WITHOUT_QUEST=false,ENABLE_RANDOM_ENCHANT_EFFECT=false,NPC_SPEEDS_WITHOUT_STAT_BONUS=true,FORCE_DELETE_MINIONS=false;
    /// <summary>Milliseconds before a corpse is gone in which it can no longer be swept or drained.</summary>
    public static int CORPSE_CONSUME_SKILL_ALLOWED_TIME_BEFORE_DECAY=2000;
    public static bool AGGRO_DISTANCE_CHECK_ENABLED=false,AGGRO_DISTANCE_CHECK_RAIDS=false,AGGRO_DISTANCE_CHECK_INSTANCES=false,AGGRO_DISTANCE_CHECK_RESTORE_LIFE=true;
    public static int AGGRO_DISTANCE_CHECK_RANGE=2000,AGGRO_DISTANCE_CHECK_RAID_RANGE=4000;
    public static int MIN_NPC_LEVEL_DMG_PENALTY=78,MIN_NPC_LEVEL_MAGIC_PENALTY=78;
    public static bool ANNOUNCE_MAMMON_SPAWN=false;
    /// <summary>How far common monsters look out for prey at most, whatever their template says.</summary>
    public static int MAX_AGGRO_RANGE=450;
    public static bool SHOW_NPC_LEVEL=false,SHOW_NPC_AGGRESSION=false,ALT_MOB_AGRO_IN_PEACEZONE=true,GUARD_ATTACK_AGGRO_MOB=false;
    public static double RAID_PDEFENCE_MULTIPLIER=1,RAID_MDEFENCE_MULTIPLIER=1,RAID_PATTACK_MULTIPLIER=1,RAID_MATTACK_MULTIPLIER=1;
    public static double RAID_MIN_RESPAWN_MULTIPLIER=1,RAID_MAX_RESPAWN_MULTIPLIER=1;
    public static double PET_HP_REGEN_MULTIPLIER=1,PET_MP_REGEN_MULTIPLIER=1;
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
    public static bool DANCE_CANCEL_BUFF=false,ALT_GAME_SKILL_LEARN=false,ALT_BLACKSMITH_USE_RECIPES=true,ALT_GAME_KARMA_PLAYER_CAN_BE_KILLED_IN_PEACEZONE=false,ALT_LEAVE_PARTY_LEADER=true,AUTO_LOOT_SLOT_LIMIT=false;
    public static int PLAYER_MAXIMUM_LEVEL=85,MAX_SUBCLASS_LEVEL=80;
    public static double SOUL_CRYSTAL_CHANCE_MULTIPLIER=1;
    public static bool ENABLE_KEYBOARD_MOVEMENT=true,TELEPORT_WHILE_SIEGE_IN_PROGRESS=true,PETITIONING_ALLOWED=true,DISCONNECT_AFTER_DEATH=true,EXPERTISE_PENALTY=true;
    /// <summary>Milliseconds somebody has to stand still after a word with an inhabitant.</summary>
    public static int PLAYER_MOVEMENT_BLOCK_TIME=0;
    /// <summary>Seconds after which a journey whose end the client never confirms is taken as done.</summary>
    public static int TELEPORT_WATCHDOG_TIMEOUT=0;
    public static bool STORE_RECIPE_SHOPLIST=false,STORE_UI_SETTINGS=true,SILENCE_MODE_EXCLUDE=false,ALT_VALIDATE_TRIGGER_SKILLS=false;
    public static bool SUMMON_STORE_SKILL_COOLTIME=true,RESTORE_SERVITOR_ON_RECONNECT=true,RESTORE_PET_ON_RECONNECT=true,SHOW_EFFECT_MESSAGES_ON_LOGIN=false;
    public static bool DISABLE_OVER_ENCHANTING=true,OVER_ENCHANT_PROTECTION=true;
    /// <summary>Milliseconds the first command channel at a raid boss keeps the right to its loot, and how many people it needs.</summary>
    public static int LOOT_RAIDS_PRIVILEGE_INTERVAL=900000,LOOT_RAIDS_PRIVILEGE_CC_SIZE=45;
    public static bool OFFSET_ON_TELEPORT_ENABLED=true,RANDOM_RESPAWN_IN_TOWN_ENABLED=true;
    public static int PLAYER_TELEPORT_PROTECTION=0;
    public static bool FAME_SYSTEM_ENABLED=true,FAME_FOR_DEAD_PLAYERS=true;
    public static int FORTRESS_ZONE_FAME_TASK_FREQUENCY=300,FORTRESS_ZONE_FAME_AQUIRE_POINTS=31;
    public static bool ALT_CLAN_LEADER_INSTANT_ACTIVATION=false,ALT_MEMBERS_CAN_WITHDRAW_FROM_CLANWH=false,REMOVE_CASTLE_CIRCLETS=true;
    public static int ALT_ACCEPT_CLAN_DAYS_WHEN_DISMISSED=1;
    public static bool CRAFTING_IN_COMBAT=false,ALT_GAME_CREATION=false;
    public static double ALT_GAME_CREATION_SPEED=1,ALT_GAME_CREATION_XP_RATE=1,ALT_GAME_CREATION_SP_RATE=1,ALT_GAME_CREATION_RARE_XPSP_RATE=2;
    /// <summary>Whether blows may break a spell, or the draw of a bow.</summary>
    public static bool ALT_GAME_CANCEL_CAST=true,ALT_GAME_CANCEL_BOW=false;
    public static bool ALT_GAME_SHIELD_BLOCKS=false,CALCULATE_DISTANCE_BOW_DAMAGE=false,FAKE_DEATH_UNTARGET=false,FAKE_DEATH_DAMAGE_STAND=true;
    public static int PLAYER_FAKEDEATH_UP_PROTECTION=0;
    /// <summary>Milliseconds one tick of an effect takes.</summary>
    public static long EFFECT_TICK_RATIO=666;
    public static bool RETAIL_LIKE_AUGMENTATION=true,RETAIL_LIKE_AUGMENTATION_ACCESSORY=true,ALT_ALLOW_AUGMENT_PVP_ITEMS=false,ALT_ALLOW_AUGMENT_TRADE=false,ALT_ALLOW_AUGMENT_DESTROY=true;
    public static int AUGMENTATION_NG_SKILL_CHANCE=15,AUGMENTATION_NG_GLOW_CHANCE=0,AUGMENTATION_MID_SKILL_CHANCE=30,AUGMENTATION_MID_GLOW_CHANCE=40,AUGMENTATION_HIGH_SKILL_CHANCE=45,AUGMENTATION_HIGH_GLOW_CHANCE=70;
    public static int AUGMENTATION_TOP_SKILL_CHANCE=60,AUGMENTATION_TOP_GLOW_CHANCE=100,AUGMENTATION_BASESTAT_CHANCE=1,AUGMENTATION_ACC_SKILL_CHANCE=0;
    public static bool AUTO_LEARN_DIVINE_INSPIRATION=false,ALLOW_TRANSFORM_WITHOUT_QUEST=false,LIFE_CRYSTAL_NEEDED=true,DIVINE_SP_BOOK_NEEDED=true,ES_SP_BOOK_NEEDED=true;
    public static bool STORE_SKILL_COOLTIME=true,SUBCLASS_STORE_SKILL_COOLTIME=false,ALT_STORE_DANCES=false,ALT_STORE_TOGGLES=false;
    static void Read()
    {
        Settings.Fill(typeof(PlayerConfig));
        string broken=Settings.Text("Player.ini","AltGameCancelByHit","Cast").Trim().ToLowerInvariant();
        ALT_GAME_CANCEL_BOW=broken is "bow" or "all";ALT_GAME_CANCEL_CAST=broken is "cast" or "all";
        if(MAX_SP<0)MAX_SP=long.MaxValue;
        PARTY_XP_CUTOFF_METHOD=Settings.Text("Player.ini","PartyXpCutoffMethod","LEVEL").ToUpperInvariant();
        PARTY_XP_CUTOFF_GAPS=Settings.Numbers("Player.ini","PartyXpCutoffGaps","0,9;10,14;15,99");
        PARTY_XP_CUTOFF_GAP_PERCENTS=Settings.Numbers("Player.ini","PartyXpCutoffGapPercent","100;30;0");
        AUTO_LOOT_ITEM_IDS=[..Settings.Numbers("Player.ini","AutoLootItemIds","0")];
        SKILL_DURATION_LIST=Settings.Pairs("Player.ini","SkillDurationList","");SKILL_REUSE_LIST=Settings.Pairs("Player.ini","SkillReuseList","");
        AUGMENT_CHANCES=[..new[]{"NoGrade","MidGrade","HighGrade","TopGrade"}.Select(g=>Settings.Numbers("Player.ini",$"RetailLikeAugmentation{g}Chance","55,35,7,3"))];
    }
    /// <summary>Seconds a skill lasts and milliseconds it rests, by its id.</summary>
    public static Dictionary<int,double> SKILL_DURATION_LIST=[],SKILL_REUSE_LIST=[];
    public static bool ENABLE_MODIFY_SKILL_DURATION=false,ENABLE_MODIFY_SKILL_REUSE=false;
    /// <summary>Percentages of yellow, blue, purple and red, by the grade of the life stone.</summary>
    public static int[][] AUGMENT_CHANCES=[];
    public static double ALT_WEIGHT_LIMIT=1;
    public static int RUN_SPD_BOOST=0;
    public static bool DISABLE_CP=false;
    public static bool DANCE_CONSUME_ADDITIONAL_MP=true;
    public static int MAX_PATK=999999,MAX_MATK=999999;
    public static int MIN_ABNORMAL_STATE_SUCCESS_RATE=10,MAX_ABNORMAL_STATE_SUCCESS_RATE=90;
    public static bool RANDOMIZE_AUTO_ATTACK_DAMAGE=true,RANDOMIZE_PHYSICAL_SKILL_DAMAGE=true,RANDOMIZE_MAGICAL_SKILL_DAMAGE=true;
    public static bool IS_CRAFTING_ENABLED=true,CRAFT_MASTERWORK=true;
    public static double CRAFT_MASTERWORK_CHANCE_RATE=1;
    public static long STARTING_ADENA=0;
    public static int STARTING_LEVEL=1,STARTING_SP=0;
    /// <summary>Seconds the way out of a place where one is stuck takes.</summary>
    public static int UNSTUCK_INTERVAL=300;
    /// <summary>Pieces of text no name may have in it, with commas between them.</summary>
    public static string FORBIDDEN_NAMES="";
    public static bool DISABLE_TUTORIAL=false;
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
        // Item, least, most and chance, one after the other.
        BossDrops=[..Settings.Text("Rates.ini","BossDropList","").Split(';',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries).Select(r=>r.Split(',')).Where(c=>c.Length>=4&&int.TryParse(c[0],out _))
            .Select(c=>new Loot(int.Parse(c[0]),int.Parse(c[1]),int.Parse(c[2]),double.Parse(c[3],System.Globalization.CultureInfo.InvariantCulture)))];
        RATE_DROP_AMOUNT_BY_ID=Settings.Pairs("Rates.ini","DropAmountMultiplierByItemId","");
        RATE_DROP_CHANCE_BY_ID=Settings.Pairs("Rates.ini","DropChanceMultiplierByItemId","");
    }
    /// <summary>Something every raid boss of these levels leaves besides its own.</summary>
    public static bool BOSS_DROP_ENABLED=false;
    public static int BOSS_DROP_MIN_LEVEL=40,BOSS_DROP_MAX_LEVEL=999;
    internal static Loot[] BossDrops=[];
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
    public static bool FLAG_PLAYER_ON_SUMMON_PET_RAID_CHAMPION_ATTACK=true;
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
    public static bool ANTIFEED_ENABLE=false,ANTIFEED_DUALBOX=true,ANTIFEED_DISCONNECTED_AS_DUALBOX=true;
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
    public static bool OLYMPIAD_SHOW_MONTHLY_WINNERS=true,OLYMPIAD_DISABLE_BLESSED_SPIRITSHOTS=false,OLYMPIAD_USE_CUSTOM_PERIOD_SETTINGS=false;
    /// <summary>The highest enchantment that counts in the stadium, or -1 for no limit.</summary>
    public static int OLYMPIAD_ENCHANT_LIMIT=-1;
    /// <summary>DAY, WEEK or MONTH, and how many of them a round lasts.</summary>
    public static string OLYMPIAD_PERIOD="MONTH";
    public static int OLYMPIAD_PERIOD_MULTIPLIER=1;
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
