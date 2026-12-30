namespace HighFiveWorld;
// Values of the shipped Java server configuration (dist/game/config).
internal static class AerialCleftConfig
{
    public static bool CLEFT_ENABLED=true,CLEFT_IGNORE_SEED_STATE=false;
    public static int CLEFT_MIN_TEAM_PLAYERS=9,CLEFT_EVENT_TIME=25,CLEFT_COLLECT_TIME=5,CLEFT_RELOAD_TIME=60,CLEFT_RESPAWN_DELAY=10;
    public static int CLEFT_LARGE_COMPRESSOR_POINTS=100,CLEFT_SMALL_COMPRESSOR_POINTS=40,CLEFT_CAT_POINTS=10,CLEFT_PLAYER_POINTS=1;
    public static int CLEFT_REWARD_ID=13749,CLEFT_REWARD_COUNT_WINNER=50,CLEFT_REWARD_COUNT_LOSER=20,CLEFT_MIN_PARTICIPATION_TIME=15;
    public static int CLEFT_MAX_PLAYERS=18;
    public static int CLEFT_MIN_LEVEL=75;
}
internal static class FeatureConfig
{
    public static int FS_MAX_OWN_TIME=168;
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
}
internal static class GeneralConfig
{
    public static bool HBCE_FAIR_PLAY=true;
    public static bool SKILL_CHECK_ENABLE=true,SKILL_CHECK_REMOVE=true;
    public static bool ALLOW_MANOR=true;
    public static int ALT_MANOR_APPROVE_MIN=30;
    public static int ALT_MANOR_APPROVE_TIME=4;
    public static int ALT_MANOR_MAINTENANCE_MIN=6;
    public static int ALT_MANOR_REFRESH_MIN=00;
    public static int ALT_MANOR_REFRESH_TIME=20;
    public static int EJECT_DEAD_PLAYER_TIME=60*1000;
    public static int INSTANCE_FINISH_TIME=300*1000;
    public static int MIN_BLOCK_CHECKER_TEAM_MEMBERS=2;
    public static bool RESTORE_PLAYER_INSTANCE=true;
}
internal static class GraciaSeedsConfig
{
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
    public static bool ANTHARAS_RECOGNIZE_HERO=true;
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
    public static bool AGGRO_DISTANCE_CHECK_ENABLED=false;
    public static bool AGGRO_DISTANCE_CHECK_INSTANCES=false;
    public static bool AGGRO_DISTANCE_CHECK_RAIDS=false;
    public static int DEFAULT_CORPSE_TIME=7;
    public static int GRAND_CHAOS_TIME=30;
    public static int MAX_DRIFT_RANGE=300;
    public static int MINION_CHAOS_TIME=60;
    public static readonly Dictionary<int,int> MINIONS_RESPAWN_TIME=new(){[22450]=30,[22371]=120,[22543]=0,[25545]=0,[22424]=30,[22425]=30,[22426]=30,[22427]=30,[22428]=30,[22429]=30,[22430]=30,[22432]=30,[22433]=30,[22434]=30,[22435]=30,[22436]=30,[22437]=30,[22438]=30,[25596]=30,[25605]=0,[25606]=0,[25607]=0,[25608]=0};
    public static int RAID_CHAOS_TIME=60;
    public static int RAID_MINION_RESPAWN_TIMER=300000;
    public static int SPOILED_CORPSE_EXTEND_TIME=10;
}
internal static class PlayerConfig
{
    public static bool ALT_GAME_SUBCLASS_EVERYWHERE=false;
    public static bool ALT_GAME_SUBCLASS_WITHOUT_QUESTS=false;
    public static int ALT_PARTY_RANGE=1500;
    public static bool AUTO_LEARN_FS_SKILLS=false;
    public static bool AUTO_LEARN_SKILLS=false;
    public static bool AUTO_LEARN_SKILLS_WITHOUT_ITEMS=false;
    public static int FEE_DELETE_SUBCLASS_SKILLS=10000000;
    public static int FEE_DELETE_TRANSFER_SKILLS=10000000;
    public static int MAX_OFFSET_ON_TELEPORT=50;
    public static int MAX_SUBCLASS=3;
}
