#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00335_TheSongOfTheHunter : Quest
{
	
	private const int GREY = 30744;
	private const int TOR = 30745;
	private const int CYBELLIN = 30746;
	
	
	private const int BREKA_ORC_SHAMAN = 20269;
	private const int BREKA_ORC_WARRIOR = 20271;
	private const int GUARDIAN_BASILISK = 20550;
	private const int FETTERED_SOUL = 20552;
	private const int WINDSUS = 20553;
	private const int GRANDIS = 20554;
	private const int GIANT_FUNGUS = 20555;
	private const int GIANT_MONSTEREYE = 20556;
	private const int DIRE_WYRM = 20557;
	private const int ROTTING_TREE = 20558;
	private const int TRISALIM_SPIDER = 20560;
	private const int TRISALIM_TARANTULA = 20561;
	private const int SPORE_ZOMBIE = 20562;
	private const int MANASHEN_GARGOYLE = 20563;
	private const int ENCHANTED_STONE_GOLEM = 20565;
	private const int ENCHANTED_GARGOYLE = 20567;
	private const int TARLK_BUGBEAR_WARRIOR = 20571;
	private const int LETO_LIZARDMAN_ARCHER = 20578;
	private const int LETO_LIZARDMAN_SOLDIER = 20579;
	private const int LETO_LIZARDMAN_SHAMAN = 20581;
	private const int LETO_LIZARDMAN_OVERLORD = 20582;
	private const int TIMAK_ORC_WARRIOR = 20586;
	private const int TIMAK_ORC_OVERLORD = 20588;
	private const int FLINE = 20589;
	private const int LIELE = 20590;
	private const int VALLEY_TREANT = 20591;
	private const int SATYR = 20592;
	private const int UNICORN = 20593;
	private const int FOREST_RUNNER = 20594;
	private const int VALLEY_TREANT_ELDER = 20597;
	private const int SATYR_ELDER = 20598;
	private const int UNICORN_ELDER = 20599;
	private const int KARUL_BUGBEAR = 20600;
	private const int TAMLIN_ORC = 20601;
	private const int TAMLIN_ORC_ARCHER = 20602;
	private const int KRONBE_SPIDER = 20603;
	private const int TAIK_ORC_ARCHER = 20631;
	private const int TAIK_ORC_WARRIOR = 20632;
	private const int TAIK_ORC_SHAMAN = 20633;
	private const int TAIK_ORC_CAPTAIN = 20634;
	private const int MIRROR = 20639;
	private const int HARIT_LIZARDMAN_GRUNT = 20641;
	private const int HARIT_LIZARDMAN_ARCHER = 20642;
	private const int HARIT_LIZARDMAN_WARRIOR = 20643;
	private const int GRAVE_WANDERER = 20659;
	private const int ARCHER_OF_GREED = 20660;
	private const int HATAR_RATMAN_THIEF = 20661;
	private const int HATAR_RATMAN_BOSS = 20662;
	private const int DEPRIVE = 20664;
	private const int FARCRAN = 20667;
	private const int TAIRIM = 20675;
	private const int JUDGE_OF_MARSH = 20676;
	private const int VANOR_SILENOS_GRUNT = 20682;
	private const int VANOR_SILENOS_SCOUT = 20683;
	private const int VANOR_SILENOS_WARRIOR = 20684;
	private const int VANOR_SILENOS_CHIEFTAIN = 20686;
	private const int BREKA_OVERLORD_HAKA = 27140;
	private const int BREKA_OVERLORD_JAKA = 27141;
	private const int BREKA_OVERLORD_MARKA = 27142;
	private const int WINDSUS_ALEPH = 27143;
	private const int TARLK_RAIDER_ATHU = 27144;
	private const int TARLK_RAIDER_LANKA = 27145;
	private const int TARLK_RAIDER_TRISKA = 27146;
	private const int TARLK_RAIDER_MOTURA = 27147;
	private const int TARLK_RAIDER_KALATH = 27148;
	private const int GREMLIN_FILCHER = 27149;
	private const int BLACK_LEGION_STORMTROOPER = 27150;
	private const int LETO_SHAMAN_KETZ = 27156;
	private const int LETO_CHIEF_NARAK = 27157;
	private const int TIMAK_RAIDER_KAIKEE = 27158;
	private const int TIMAK_OVERLORD_OKUN = 27159;
	private const int GOK_MAGOK = 27160;
	private const int TAIK_OVERLORD_KAKRAN = 27161;
	private const int HATAR_CHIEFTAIN_KUBEL = 27162;
	private const int VANOR_ELDER_KERUNOS = 27163;
	private const int KARUL_CHIEF_OROOTO = 27164;
	
	
	private const int MIN_LEVEL = 35;
	private const int MAX_LEVEL = 45;
	private const int CYBELLINS_DAGGER = 3471;
	private const int FIRST_CIRCLE_HUNTER_LICENSE = 3692;
	private const int SECOND_CIRCLE_HUNTER_LICENSE = 3693;
	private const int LAUREL_LEAF_PIN = 3694;
	private const int TEST_INSTRUCTIONS_1 = 3695;
	private const int TEST_INSTRUCTIONS_2 = 3696;
	private const int CYBELLINS_REQUEST = 3697;
	private const int BLOOD_CRYSTAL_PURITY_1 = 3698;
	private const int BLOOD_CRYSTAL_PURITY_2 = 3699;
	private const int BLOOD_CRYSTAL_PURITY_3 = 3700;
	private const int BLOOD_CRYSTAL_PURITY_4 = 3701;
	private const int BLOOD_CRYSTAL_PURITY_5 = 3702;
	private const int BLOOD_CRYSTAL_PURITY_6 = 3703;
	private const int BLOOD_CRYSTAL_PURITY_7 = 3704;
	private const int BLOOD_CRYSTAL_PURITY_8 = 3705;
	private const int BLOOD_CRYSTAL_PURITY_9 = 3706;
	private const int BLOOD_CRYSTAL_PURITY_10 = 3707;
	private const int BROKEN_BLOOD_CRYSTAL = 3708;
	private const int GUARDIAN_BASILISK_SCALE = 3709;
	private const int KARUT_WEED = 3710;
	private const int HAKAS_HEAD = 3711;
	private const int JAKAS_HEAD = 3712;
	private const int MARKAS_HEAD = 3713;
	private const int WINDSUS_ALEPH_SKIN = 3714;
	private const int INDIGO_SPIRIT_ORE = 3715;
	private const int SPORESEA_SEED = 3716;
	private const int TIMAK_ORC_TOTEM = 3717;
	private const int TRISALIM_SILK = 3718;
	private const int AMBROSIUS_FRUIT = 3719;
	private const int BALEFIRE_CRYSTAL = 3720;
	private const int IMPERIAL_ARROWHEAD = 3721;
	private const int ATHUS_HEAD = 3722;
	private const int LANKAS_HEAD = 3723;
	private const int TRISKAS_HEAD = 3724;
	private const int MOTURAS_HEAD = 3725;
	private const int KALATHS_HEAD = 3726;
	private const int FIRST_CIRCLE_REQUEST_1C = 3727;
	private const int FIRST_CIRCLE_REQUEST_2C = 3728;
	private const int FIRST_CIRCLE_REQUEST_3C = 3729;
	private const int FIRST_CIRCLE_REQUEST_4C = 3730;
	private const int FIRST_CIRCLE_REQUEST_5C = 3731;
	private const int FIRST_CIRCLE_REQUEST_6C = 3732;
	private const int FIRST_CIRCLE_REQUEST_7C = 3733;
	private const int FIRST_CIRCLE_REQUEST_8C = 3734;
	private const int FIRST_CIRCLE_REQUEST_9C = 3735;
	private const int FIRST_CIRCLE_REQUEST_10C = 3736;
	private const int FIRST_CIRCLE_REQUEST_11C = 3737;
	private const int FIRST_CIRCLE_REQUEST_12C = 3738;
	private const int FIRST_CIRCLE_REQUEST_1B = 3739;
	private const int FIRST_CIRCLE_REQUEST_2B = 3740;
	private const int FIRST_CIRCLE_REQUEST_3B = 3741;
	private const int FIRST_CIRCLE_REQUEST_4B = 3742;
	private const int FIRST_CIRCLE_REQUEST_5B = 3743;
	private const int FIRST_CIRCLE_REQUEST_6B = 3744;
	private const int FIRST_CIRCLE_REQUEST_1A = 3745;
	private const int FIRST_CIRCLE_REQUEST_2A = 3746;
	private const int FIRST_CIRCLE_REQUEST_3A = 3747;
	private const int SECOND_CIRCLE_REQUEST_1C = 3748;
	private const int SECOND_CIRCLE_REQUEST_2C = 3749;
	private const int SECOND_CIRCLE_REQUEST_3C = 3750;
	private const int SECOND_CIRCLE_REQUEST_4C = 3751;
	private const int SECOND_CIRCLE_REQUEST_5C = 3752;
	private const int SECOND_CIRCLE_REQUEST_6C = 3753;
	private const int SECOND_CIRCLE_REQUEST_7C = 3754;
	private const int SECOND_CIRCLE_REQUEST_8C = 3755;
	private const int SECOND_CIRCLE_REQUEST_9C = 3756;
	private const int SECOND_CIRCLE_REQUEST_10C = 3757;
	private const int SECOND_CIRCLE_REQUEST_11C = 3758;
	private const int SECOND_CIRCLE_REQUEST_12C = 3759;
	private const int SECOND_CIRCLE_REQUEST_1B = 3760;
	private const int SECOND_CIRCLE_REQUEST_2B = 3761;
	private const int SECOND_CIRCLE_REQUEST_3B = 3762;
	private const int SECOND_CIRCLE_REQUEST_4B = 3763;
	private const int SECOND_CIRCLE_REQUEST_5B = 3764;
	private const int SECOND_CIRCLE_REQUEST_6B = 3765;
	private const int SECOND_CIRCLE_REQUEST_1A = 3766;
	private const int SECOND_CIRCLE_REQUEST_2A = 3767;
	private const int SECOND_CIRCLE_REQUEST_3A = 3768;
	private const int CHARM_OF_KADESH = 3769;
	private const int TIMAK_JADE_NECKLACE = 3770;
	private const int ENCHANTED_GOLEM_SHARD = 3771;
	private const int GIANT_MONSTER_EYE_MEAT = 3772;
	private const int DIRE_WYRM_EGG = 3773;
	private const int GUARDIAN_BASILISK_TALON = 3774;
	private const int REVENANTS_CHAINS = 3775;
	private const int WINDSUS_TUSK = 3776;
	private const int GRANDISS_SKULL = 3777;
	private const int TAIK_OBSIDIAN_AMULET = 3778;
	private const int KARUL_BUGBEAR_HEAD = 3779;
	private const int TAMLIN_IVORY_CHARM = 3780;
	private const int FANG_OF_NARAK = 3781;
	private const int ENCHANTED_GARGOYLES_HORN = 3782;
	private const int COILED_SERPENT_TOTEM = 3783;
	private const int TOTEM_OF_KADESH = 3784;
	private const int KAIKIS_HEAD = 3785;
	private const int KRONBE_VENOM_SAC = 3786;
	private const int EVAS_CHARM = 3787;
	private const int TITANS_TABLET = 3788;
	private const int BOOK_OF_SHUNAIMAN = 3789;
	private const int ROTTING_TREE_SPORES = 3790;
	private const int TRISALIM_VENOM_SAC = 3791;
	private const int TAIK_ORC_TOTEM = 3792;
	private const int HARIT_BARBED_NECKLACE = 3793;
	private const int COIN_OF_OLD_EMPIRE = 3794;
	private const int SKIN_OF_FARCRAN = 3795;
	private const int TEMPEST_SHARD = 3796;
	private const int TSUNAMI_SHARD = 3797;
	private const int SATYR_MANE = 3798;
	private const int HAMADRYAD_SHARD = 3799;
	private const int VANOR_SILENOS_MANE = 3800;
	private const int TALK_BUGBEAR_TOTEM = 3801;
	private const int OKUNS_HEAD = 3802;
	private const int KAKRANS_HEAD = 3803;
	private const int NARCISSUSS_SOULSTONE = 3804;
	private const int DEPRIVE_EYE = 3805;
	private const int UNICORNS_HORN = 3806;
	private const int KERUNOSS_GOLD_MANE = 3807;
	private const int SKULL_OF_EXECUTED = 3808;
	private const int BUST_OF_TRAVIS = 3809;
	private const int SWORD_OF_CADMUS = 3810;
	
	
	private static readonly int[][] REWARDS =
	{
		
		new int[] { FIRST_CIRCLE_REQUEST_1C, CHARM_OF_KADESH, 40, 2090 },
		new int[] { FIRST_CIRCLE_REQUEST_3C, ENCHANTED_GOLEM_SHARD, 50, 9480 },
		new int[] { FIRST_CIRCLE_REQUEST_4C, GIANT_MONSTER_EYE_MEAT, 30, 9110 },
		new int[] { FIRST_CIRCLE_REQUEST_5C, DIRE_WYRM_EGG, 40, 8690 },
		new int[] { FIRST_CIRCLE_REQUEST_6C, GUARDIAN_BASILISK_TALON, 100, 9480 },
		new int[] { FIRST_CIRCLE_REQUEST_7C, REVENANTS_CHAINS, 50, 11280 },
		new int[] { FIRST_CIRCLE_REQUEST_8C, WINDSUS_TUSK, 30, 9640 },
		new int[] { FIRST_CIRCLE_REQUEST_9C, GRANDISS_SKULL, 100, 9180 },
		new int[] { FIRST_CIRCLE_REQUEST_10C, TAIK_OBSIDIAN_AMULET, 50, 5160 },
		new int[] { FIRST_CIRCLE_REQUEST_11C, KARUL_BUGBEAR_HEAD, 30, 3140 },
		new int[] { FIRST_CIRCLE_REQUEST_12C, TAMLIN_IVORY_CHARM, 40, 3160 },
		new int[] { FIRST_CIRCLE_REQUEST_1B, FANG_OF_NARAK, 1, 6370 },
		new int[] { FIRST_CIRCLE_REQUEST_2B, ENCHANTED_GARGOYLES_HORN, 50, 19080 },
		new int[] { FIRST_CIRCLE_REQUEST_3B, COILED_SERPENT_TOTEM, 50, 19080 },
		new int[] { FIRST_CIRCLE_REQUEST_4B, TOTEM_OF_KADESH, 1, 5790 },
		new int[] { FIRST_CIRCLE_REQUEST_5B, KAIKIS_HEAD, 1, 8560 },
		new int[] { FIRST_CIRCLE_REQUEST_6B, KRONBE_VENOM_SAC, 30, 8320 },
		new int[] { FIRST_CIRCLE_REQUEST_1A, EVAS_CHARM, 30, 30310 },
		new int[] { FIRST_CIRCLE_REQUEST_2A, TITANS_TABLET, 1, 27540 },
		new int[] { FIRST_CIRCLE_REQUEST_3A, BOOK_OF_SHUNAIMAN, 1, 20560 },
		new int[] { SECOND_CIRCLE_REQUEST_1C, ROTTING_TREE_SPORES, 40, 6850 },
		new int[] { SECOND_CIRCLE_REQUEST_2C, TRISALIM_VENOM_SAC, 40, 7250 },
		new int[] { SECOND_CIRCLE_REQUEST_3C, TAIK_ORC_TOTEM, 50, 7160 },
		new int[] { SECOND_CIRCLE_REQUEST_4C, HARIT_BARBED_NECKLACE, 40, 6580 },
		new int[] { SECOND_CIRCLE_REQUEST_5C, COIN_OF_OLD_EMPIRE, 20, 10100 },
		new int[] { SECOND_CIRCLE_REQUEST_6C, SKIN_OF_FARCRAN, 30, 13000 },
		new int[] { SECOND_CIRCLE_REQUEST_7C, TEMPEST_SHARD, 40, 7660 },
		new int[] { SECOND_CIRCLE_REQUEST_8C, TSUNAMI_SHARD, 40, 7660 },
		new int[] { SECOND_CIRCLE_REQUEST_9C, SATYR_MANE, 40, 11260 },
		new int[] { SECOND_CIRCLE_REQUEST_10C, HAMADRYAD_SHARD, 40, 7660 },
		new int[] { SECOND_CIRCLE_REQUEST_11C, VANOR_SILENOS_MANE, 30, 8810 },
		new int[] { SECOND_CIRCLE_REQUEST_12C, TALK_BUGBEAR_TOTEM, 30, 7350 },
		new int[] { SECOND_CIRCLE_REQUEST_1B, OKUNS_HEAD, 1, 8760 },
		new int[] { SECOND_CIRCLE_REQUEST_2B, KAKRANS_HEAD, 1, 9380 },
		new int[] { SECOND_CIRCLE_REQUEST_3B, NARCISSUSS_SOULSTONE, 40, 17820 },
		new int[] { SECOND_CIRCLE_REQUEST_4B, DEPRIVE_EYE, 20, 17540 },
		new int[] { SECOND_CIRCLE_REQUEST_5B, UNICORNS_HORN, 20, 14160 },
		new int[] { SECOND_CIRCLE_REQUEST_6B, KERUNOSS_GOLD_MANE, 1, 15960 },
		new int[] { SECOND_CIRCLE_REQUEST_1A, SKULL_OF_EXECUTED, 20, 39100 },
		new int[] { SECOND_CIRCLE_REQUEST_2A, BUST_OF_TRAVIS, 1, 39550 },
		new int[] { SECOND_CIRCLE_REQUEST_3A, SWORD_OF_CADMUS, 10, 41200 }
		
	};
	
	
	private static readonly int[][] DROPLIST =
	{
		
		new int[] { BREKA_ORC_SHAMAN, FIRST_CIRCLE_REQUEST_3B, COILED_SERPENT_TOTEM, 1, 50, 93 },
		new int[] { BREKA_ORC_WARRIOR, FIRST_CIRCLE_REQUEST_3B, COILED_SERPENT_TOTEM, 1, 50, 100 },
		new int[] { GUARDIAN_BASILISK, TEST_INSTRUCTIONS_1, GUARDIAN_BASILISK_SCALE, 1, 40, 90 },
		
		new int[] { GUARDIAN_BASILISK, FIRST_CIRCLE_REQUEST_6C, GUARDIAN_BASILISK_TALON, 0, 100, 100 },
		new int[] { FETTERED_SOUL, FIRST_CIRCLE_REQUEST_7C, REVENANTS_CHAINS, 1, 50, 100 },
		new int[] { WINDSUS, FIRST_CIRCLE_REQUEST_8C, WINDSUS_TUSK, 1, 30, 63 },
		new int[] { GRANDIS, FIRST_CIRCLE_REQUEST_9C, GRANDISS_SKULL, 2, 100, 100 },
		new int[] { GIANT_FUNGUS, TEST_INSTRUCTIONS_1, SPORESEA_SEED, 1, 30, 84 },
		new int[] { GIANT_MONSTEREYE, FIRST_CIRCLE_REQUEST_4C, GIANT_MONSTER_EYE_MEAT, 1, 30, 60 },
		new int[] { DIRE_WYRM, FIRST_CIRCLE_REQUEST_5C, DIRE_WYRM_EGG, 1, 40, 90 },
		new int[] { ROTTING_TREE, SECOND_CIRCLE_REQUEST_1C, ROTTING_TREE_SPORES, 1, 40, 77 },
		new int[] { TRISALIM_SPIDER, TEST_INSTRUCTIONS_2, TRISALIM_SILK, 1, 20, 60 },
		new int[] { TRISALIM_SPIDER, SECOND_CIRCLE_REQUEST_2C, TRISALIM_VENOM_SAC, 1, 40, 76 },
		new int[] { TRISALIM_TARANTULA, TEST_INSTRUCTIONS_2, TRISALIM_SILK, 1, 20, 60 },
		new int[] { TRISALIM_TARANTULA, SECOND_CIRCLE_REQUEST_2C, TRISALIM_VENOM_SAC, 1, 40, 85 },
		new int[] { SPORE_ZOMBIE, SECOND_CIRCLE_REQUEST_2C, TRISALIM_VENOM_SAC, 1, 30, 60 },
		new int[] { MANASHEN_GARGOYLE, TEST_INSTRUCTIONS_1, INDIGO_SPIRIT_ORE, 1, 20, 60 },
		new int[] { ENCHANTED_STONE_GOLEM, FIRST_CIRCLE_REQUEST_3C, ENCHANTED_GOLEM_SHARD, 1, 50, 100 },
		new int[] { ENCHANTED_STONE_GOLEM, TEST_INSTRUCTIONS_1, INDIGO_SPIRIT_ORE, 1, 20, 62 },
		new int[] { ENCHANTED_GARGOYLE, FIRST_CIRCLE_REQUEST_2B, ENCHANTED_GARGOYLES_HORN, 1, 50, 60 },
		new int[] { TARLK_BUGBEAR_WARRIOR, SECOND_CIRCLE_REQUEST_12C, TALK_BUGBEAR_TOTEM, 1, 30, 73 },
		new int[] { LETO_LIZARDMAN_ARCHER, FIRST_CIRCLE_REQUEST_1C, CHARM_OF_KADESH, 1, 40, 90 },
		new int[] { LETO_LIZARDMAN_SOLDIER, FIRST_CIRCLE_REQUEST_1C, CHARM_OF_KADESH, 1, 40, 93 },
		new int[] { LETO_LIZARDMAN_SHAMAN, TEST_INSTRUCTIONS_1, KARUT_WEED, 1, 20, 60 },
		new int[] { LETO_LIZARDMAN_OVERLORD, TEST_INSTRUCTIONS_1, KARUT_WEED, 1, 20, 60 },
		new int[] { TIMAK_ORC_WARRIOR, FIRST_CIRCLE_REQUEST_2C, TIMAK_JADE_NECKLACE, 1, 50, 95 },
		new int[] { TIMAK_ORC_WARRIOR, TEST_INSTRUCTIONS_2, TIMAK_ORC_TOTEM, 1, 20, 60 },
		new int[] { TIMAK_ORC_OVERLORD, FIRST_CIRCLE_REQUEST_2C, TIMAK_JADE_NECKLACE, 1, 50, 100 },
		new int[] { FLINE, SECOND_CIRCLE_REQUEST_7C, TEMPEST_SHARD, 1, 40, 59 },
		new int[] { LIELE, SECOND_CIRCLE_REQUEST_8C, TSUNAMI_SHARD, 1, 40, 61 },
		new int[] { VALLEY_TREANT, TEST_INSTRUCTIONS_2, AMBROSIUS_FRUIT, 1, 30, 85 },
		new int[] { SATYR, SECOND_CIRCLE_REQUEST_9C, SATYR_MANE, 1, 40, 90 },
		new int[] { UNICORN, SECOND_CIRCLE_REQUEST_5B, UNICORNS_HORN, 1, 20, 78 },
		new int[] { FOREST_RUNNER, SECOND_CIRCLE_REQUEST_10C, HAMADRYAD_SHARD, 1, 40, 74 },
		new int[] { VALLEY_TREANT_ELDER, TEST_INSTRUCTIONS_2, AMBROSIUS_FRUIT, 1, 30, 85 },
		new int[] { SATYR_ELDER, SECOND_CIRCLE_REQUEST_9C, SATYR_MANE, 1, 40, 100 },
		new int[] { UNICORN_ELDER, SECOND_CIRCLE_REQUEST_5B, UNICORNS_HORN, 1, 20, 96 },
		new int[] { KARUL_BUGBEAR, FIRST_CIRCLE_REQUEST_11C, KARUL_BUGBEAR_HEAD, 1, 30, 60 },
		new int[] { TAMLIN_ORC, FIRST_CIRCLE_REQUEST_12C, TAMLIN_IVORY_CHARM, 1, 40, 72 },
		new int[] { TAMLIN_ORC_ARCHER, FIRST_CIRCLE_REQUEST_12C, TAMLIN_IVORY_CHARM, 1, 40, 90 },
		new int[] { KRONBE_SPIDER, FIRST_CIRCLE_REQUEST_6B, KRONBE_VENOM_SAC, 1, 30, 60 },
		new int[] { TAIK_ORC_ARCHER, FIRST_CIRCLE_REQUEST_10C, TAIK_OBSIDIAN_AMULET, 1, 50, 100 },
		new int[] { TAIK_ORC_WARRIOR, FIRST_CIRCLE_REQUEST_10C, TAIK_OBSIDIAN_AMULET, 1, 50, 93 },
		new int[] { TAIK_ORC_SHAMAN, SECOND_CIRCLE_REQUEST_3C, TAIK_ORC_TOTEM, 1, 50, 63 },
		new int[] { TAIK_ORC_CAPTAIN, SECOND_CIRCLE_REQUEST_3C, TAIK_ORC_TOTEM, 1, 50, 99 },
		new int[] { MIRROR, SECOND_CIRCLE_REQUEST_3B, NARCISSUSS_SOULSTONE, 1, 40, 96 },
		new int[] { HARIT_LIZARDMAN_GRUNT, SECOND_CIRCLE_REQUEST_4C, HARIT_BARBED_NECKLACE, 1, 40, 98 },
		new int[] { HARIT_LIZARDMAN_ARCHER, SECOND_CIRCLE_REQUEST_4C, HARIT_BARBED_NECKLACE, 1, 40, 98 },
		new int[] { HARIT_LIZARDMAN_WARRIOR, SECOND_CIRCLE_REQUEST_4C, HARIT_BARBED_NECKLACE, 1, 40, 100 },
		new int[] { GRAVE_WANDERER, SECOND_CIRCLE_REQUEST_1A, SKULL_OF_EXECUTED, 1, 20, 83 },
		new int[] { ARCHER_OF_GREED, TEST_INSTRUCTIONS_2, IMPERIAL_ARROWHEAD, 1, 20, 60 },
		new int[] { HATAR_RATMAN_THIEF, SECOND_CIRCLE_REQUEST_5C, COIN_OF_OLD_EMPIRE, 1, 20, 60 },
		new int[] { HATAR_RATMAN_BOSS, SECOND_CIRCLE_REQUEST_5C, COIN_OF_OLD_EMPIRE, 1, 20, 62 },
		new int[] { DEPRIVE, SECOND_CIRCLE_REQUEST_4B, DEPRIVE_EYE, 1, 20, 87 },
		new int[] { FARCRAN, SECOND_CIRCLE_REQUEST_6C, SKIN_OF_FARCRAN, 1, 30, 100 },
		new int[] { TAIRIM, TEST_INSTRUCTIONS_2, BALEFIRE_CRYSTAL, 1, 20, 60 },
		new int[] { JUDGE_OF_MARSH, SECOND_CIRCLE_REQUEST_3A, SWORD_OF_CADMUS, 1, 10, 74 },
		new int[] { VANOR_SILENOS_GRUNT, SECOND_CIRCLE_REQUEST_11C, VANOR_SILENOS_MANE, 1, 30, 80 },
		new int[] { VANOR_SILENOS_SCOUT, SECOND_CIRCLE_REQUEST_11C, VANOR_SILENOS_MANE, 1, 30, 95 },
		new int[] { VANOR_SILENOS_WARRIOR, SECOND_CIRCLE_REQUEST_11C, VANOR_SILENOS_MANE, 1, 30, 100 },
		new int[] { BREKA_OVERLORD_HAKA, TEST_INSTRUCTIONS_1, HAKAS_HEAD, 1, 1, 100 },
		new int[] { BREKA_OVERLORD_JAKA, TEST_INSTRUCTIONS_1, JAKAS_HEAD, 1, 1, 100 },
		new int[] { BREKA_OVERLORD_MARKA, TEST_INSTRUCTIONS_1, MARKAS_HEAD, 1, 1, 100 },
		new int[] { WINDSUS_ALEPH, TEST_INSTRUCTIONS_1, WINDSUS_ALEPH_SKIN, 1, 1, 100 },
		new int[] { TARLK_RAIDER_ATHU, TEST_INSTRUCTIONS_2, ATHUS_HEAD, 1, 1, 100 },
		new int[] { TARLK_RAIDER_LANKA, TEST_INSTRUCTIONS_2, LANKAS_HEAD, 1, 1, 100 },
		new int[] { TARLK_RAIDER_TRISKA, TEST_INSTRUCTIONS_2, TRISKAS_HEAD, 1, 1, 100 },
		new int[] { TARLK_RAIDER_MOTURA, TEST_INSTRUCTIONS_2, MOTURAS_HEAD, 1, 1, 100 },
		new int[] { TARLK_RAIDER_KALATH, TEST_INSTRUCTIONS_2, KALATHS_HEAD, 1, 1, 100 },
		new int[] { LETO_SHAMAN_KETZ, FIRST_CIRCLE_REQUEST_4B, TOTEM_OF_KADESH, 1, 1, 100 },
		new int[] { LETO_CHIEF_NARAK, FIRST_CIRCLE_REQUEST_1B, FANG_OF_NARAK, 1, 1, 100 },
		new int[] { TIMAK_RAIDER_KAIKEE, FIRST_CIRCLE_REQUEST_5B, KAIKIS_HEAD, 1, 1, 100 },
		new int[] { TIMAK_OVERLORD_OKUN, SECOND_CIRCLE_REQUEST_1B, OKUNS_HEAD, 1, 1, 100 },
		new int[] { GOK_MAGOK, FIRST_CIRCLE_REQUEST_2A, TITANS_TABLET, 1, 1, 100 },
		new int[] { TAIK_OVERLORD_KAKRAN, SECOND_CIRCLE_REQUEST_2B, KAKRANS_HEAD, 1, 1, 100 },
		new int[] { HATAR_CHIEFTAIN_KUBEL, SECOND_CIRCLE_REQUEST_2A, BUST_OF_TRAVIS, 1, 1, 100 },
		new int[] { VANOR_ELDER_KERUNOS, SECOND_CIRCLE_REQUEST_6B, KERUNOSS_GOLD_MANE, 1, 1, 100 },
		new int[] { KARUL_CHIEF_OROOTO, FIRST_CIRCLE_REQUEST_3A, BOOK_OF_SHUNAIMAN, 1, 1, 100 }
		
	};
	
	
	private static readonly Dictionary<int, string> LINKS = new();
	static Q00335_TheSongOfTheHunter()
 {
		LINKS.Add(33520, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_10a.html\">C: 40 Totems of Kadesh</a><br>");
		LINKS.Add(33521, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_10b.html\">C: 50 Jade Necklaces of Timak</a><br>");
		LINKS.Add(33522, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_10c.html\">C: 50 Enchanted Golem Shards</a><br>");
		LINKS.Add(33523, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_10d.html\">C: 30 Pieces Npc Eye Meat</a><br>");
		LINKS.Add(33524, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_10e.html\">C: 40 Eggs of Dire Wyrm</a><br>");
		LINKS.Add(33525, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_10f.html\">C: 100 Claws of Guardian Basilisk</a><br>");
		LINKS.Add(33526, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_10g.html\">C: 50 Revenant Chains </a><br>");
		LINKS.Add(33527, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_10h.html\">C: 30 Windsus Tusks</a><br>");
		LINKS.Add(33528, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_10i.html\">C: 100 Skulls of Grandis</a><br>");
		LINKS.Add(33529, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_10j.html\">C: 50 Taik Obsidian Amulets</a><br>");
		LINKS.Add(33530, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_10k.html\">C: 30 Heads of Karul Bugbear</a><br>");
		LINKS.Add(33531, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_10l.html\">C: 40 Ivory Charms of Tamlin</a><br>");
		LINKS.Add(33532, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_11a.html\">B: Situation Preparation - Leto Chief</a><br>");
		LINKS.Add(33533, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_11b.html\">B: 50 Enchanted Gargoyle Horns</a><br>");
		LINKS.Add(33534, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_11c.html\">B: 50 Coiled Serpent Totems</a><br>");
		LINKS.Add(33535, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_11d.html\">B: Situation Preparation - Sorcerer Catch of Leto</a><br>");
		LINKS.Add(33536, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_11e.html\">B: Situation Preparation - Timak Raider Kaikee</a><br>");
		LINKS.Add(33537, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_11f.html\">B: 30 Kronbe Venom Sacs</a><br>");
		LINKS.Add(33538, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_12a.html\">A: 30 Charms of Eva</a><br>");
		LINKS.Add(33539, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_12b.html\">A: Titan's Tablet</a><br>");
		LINKS.Add(33540, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_12c.html\">A: Book of Shunaiman</a><br>");
		LINKS.Add(33541, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_13a.html\">C: 40 Rotted Tree Spores</a><br>");
		LINKS.Add(33542, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_13b.html\">C: 40 Trisalim Venom Sacs</a><br>");
		LINKS.Add(33543, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_13c.html\">C: 50 Totems of Taik Orc</a><br>");
		LINKS.Add(33544, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_13d.html\">C: 40 Harit Barbed Necklaces</a><br>");
		LINKS.Add(33545, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_13e.html\">C: 20 Coins of Ancient Empire</a><br>");
		LINKS.Add(33546, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_13f.html\">C: 30 Skins of Farkran</a><br>");
		LINKS.Add(33547, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_13g.html\">C: 40 Tempest Shards</a><br>");
		LINKS.Add(33548, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_13k.html\">C: 30 Vanor Silenos Manes</a><br>");
		LINKS.Add(33549, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_13i.html\">C: 40 Manes of Pan Ruem</a><br>");
		LINKS.Add(33550, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_13j.html\">C: hamadryad shards</a><br>");
		LINKS.Add(33551, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_13k.html\">C: 30 Manes of Vanor Silenos</a><br>");
		LINKS.Add(33552, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_13l.html\">C: 30 Totems of Talk Bugbears</a><br>");
		LINKS.Add(33553, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_14a.html\">B: Situation Preparation - Overlord Okun of Timak</a><br>");
		LINKS.Add(33554, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_14b.html\">B: Situation Preparation - Overlord Kakran of Taik</a><br>");
		LINKS.Add(33555, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_14c.html\">B: 40 Narcissus Soulstones</a><br>");
		LINKS.Add(33556, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_14d.html\">B: 20 Eyes of Deprived</a><br>");
		LINKS.Add(33557, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_14e.html\">B: 20 Unicorn Horns</a><br>");
		LINKS.Add(33558, "<a action=\"bypass -h Script Q00335_TheSongOfTheHunter tor_q0335_14f.html\">B: Kerunos's Gold Mane</a><br>");
	}
	
	public Q00335_TheSongOfTheHunter()
	{
		Id=335;
		addStartNpc(GREY);
		addTalkId(GREY, TOR, CYBELLIN);
		addKillId(BREKA_ORC_SHAMAN, BREKA_ORC_WARRIOR, GUARDIAN_BASILISK, FETTERED_SOUL, WINDSUS, GRANDIS, GIANT_FUNGUS, GIANT_MONSTEREYE, DIRE_WYRM, ROTTING_TREE, TRISALIM_SPIDER, TRISALIM_TARANTULA, SPORE_ZOMBIE, MANASHEN_GARGOYLE, ENCHANTED_STONE_GOLEM, ENCHANTED_GARGOYLE, TARLK_BUGBEAR_WARRIOR, LETO_LIZARDMAN_ARCHER, LETO_LIZARDMAN_SOLDIER, LETO_LIZARDMAN_SHAMAN, LETO_LIZARDMAN_OVERLORD, TIMAK_ORC_WARRIOR, TIMAK_ORC_OVERLORD, FLINE, LIELE, VALLEY_TREANT, SATYR, UNICORN, FOREST_RUNNER, VALLEY_TREANT_ELDER, SATYR_ELDER, UNICORN_ELDER, KARUL_BUGBEAR, TAMLIN_ORC, TAMLIN_ORC_ARCHER, KRONBE_SPIDER, TAIK_ORC_ARCHER, TAIK_ORC_WARRIOR, TAIK_ORC_SHAMAN, TAIK_ORC_CAPTAIN, MIRROR, HARIT_LIZARDMAN_GRUNT, HARIT_LIZARDMAN_ARCHER, HARIT_LIZARDMAN_WARRIOR, GRAVE_WANDERER, ARCHER_OF_GREED, HATAR_RATMAN_THIEF, HATAR_RATMAN_BOSS, DEPRIVE, FARCRAN, TAIRIM, JUDGE_OF_MARSH, VANOR_SILENOS_GRUNT, VANOR_SILENOS_SCOUT, VANOR_SILENOS_WARRIOR, BREKA_OVERLORD_HAKA, BREKA_OVERLORD_JAKA, BREKA_OVERLORD_MARKA, WINDSUS_ALEPH, TARLK_RAIDER_ATHU, TARLK_RAIDER_LANKA, TARLK_RAIDER_TRISKA, TARLK_RAIDER_MOTURA, TARLK_RAIDER_KALATH, GREMLIN_FILCHER, LETO_SHAMAN_KETZ, LETO_CHIEF_NARAK, TIMAK_RAIDER_KAIKEE, TIMAK_OVERLORD_OKUN, GOK_MAGOK, TAIK_OVERLORD_KAKRAN, HATAR_CHIEFTAIN_KUBEL, VANOR_ELDER_KERUNOS, KARUL_CHIEF_OROOTO, VANOR_SILENOS_CHIEFTAIN);
		registerQuestItems(CYBELLINS_DAGGER, FIRST_CIRCLE_HUNTER_LICENSE, SECOND_CIRCLE_HUNTER_LICENSE, LAUREL_LEAF_PIN, TEST_INSTRUCTIONS_1, TEST_INSTRUCTIONS_2, CYBELLINS_REQUEST, BLOOD_CRYSTAL_PURITY_1, BLOOD_CRYSTAL_PURITY_2, BLOOD_CRYSTAL_PURITY_3, BLOOD_CRYSTAL_PURITY_4, BLOOD_CRYSTAL_PURITY_5, BLOOD_CRYSTAL_PURITY_6, BLOOD_CRYSTAL_PURITY_7, BLOOD_CRYSTAL_PURITY_8, BLOOD_CRYSTAL_PURITY_9, BLOOD_CRYSTAL_PURITY_10, BROKEN_BLOOD_CRYSTAL, GUARDIAN_BASILISK_SCALE, KARUT_WEED, HAKAS_HEAD, JAKAS_HEAD, MARKAS_HEAD, WINDSUS_ALEPH_SKIN, INDIGO_SPIRIT_ORE, SPORESEA_SEED, TIMAK_ORC_TOTEM, TRISALIM_SILK, AMBROSIUS_FRUIT, BALEFIRE_CRYSTAL, IMPERIAL_ARROWHEAD, ATHUS_HEAD, LANKAS_HEAD, TRISKAS_HEAD, MOTURAS_HEAD, KALATHS_HEAD, FIRST_CIRCLE_REQUEST_1C, FIRST_CIRCLE_REQUEST_2C, FIRST_CIRCLE_REQUEST_3C, FIRST_CIRCLE_REQUEST_4C, FIRST_CIRCLE_REQUEST_5C, FIRST_CIRCLE_REQUEST_6C, FIRST_CIRCLE_REQUEST_7C, FIRST_CIRCLE_REQUEST_8C, FIRST_CIRCLE_REQUEST_9C, FIRST_CIRCLE_REQUEST_10C, FIRST_CIRCLE_REQUEST_11C, FIRST_CIRCLE_REQUEST_12C, FIRST_CIRCLE_REQUEST_1B, FIRST_CIRCLE_REQUEST_2B, FIRST_CIRCLE_REQUEST_3B, FIRST_CIRCLE_REQUEST_4B, FIRST_CIRCLE_REQUEST_5B, FIRST_CIRCLE_REQUEST_6B, FIRST_CIRCLE_REQUEST_1A, FIRST_CIRCLE_REQUEST_2A, FIRST_CIRCLE_REQUEST_3A, SECOND_CIRCLE_REQUEST_1C, SECOND_CIRCLE_REQUEST_2C, SECOND_CIRCLE_REQUEST_3C, SECOND_CIRCLE_REQUEST_4C, SECOND_CIRCLE_REQUEST_5C, SECOND_CIRCLE_REQUEST_6C, SECOND_CIRCLE_REQUEST_7C, SECOND_CIRCLE_REQUEST_8C, SECOND_CIRCLE_REQUEST_9C, SECOND_CIRCLE_REQUEST_10C, SECOND_CIRCLE_REQUEST_11C, SECOND_CIRCLE_REQUEST_12C, SECOND_CIRCLE_REQUEST_1B, SECOND_CIRCLE_REQUEST_2B, SECOND_CIRCLE_REQUEST_3B, SECOND_CIRCLE_REQUEST_4B, SECOND_CIRCLE_REQUEST_5B, SECOND_CIRCLE_REQUEST_6B, SECOND_CIRCLE_REQUEST_1A, SECOND_CIRCLE_REQUEST_2A, SECOND_CIRCLE_REQUEST_3A, CHARM_OF_KADESH, TIMAK_JADE_NECKLACE, ENCHANTED_GOLEM_SHARD, GIANT_MONSTER_EYE_MEAT, DIRE_WYRM_EGG, GUARDIAN_BASILISK_TALON, REVENANTS_CHAINS, WINDSUS_TUSK, GRANDISS_SKULL, TAIK_OBSIDIAN_AMULET, KARUL_BUGBEAR_HEAD, TAMLIN_IVORY_CHARM, FANG_OF_NARAK, ENCHANTED_GARGOYLES_HORN, COILED_SERPENT_TOTEM, TOTEM_OF_KADESH, KAIKIS_HEAD, KRONBE_VENOM_SAC, EVAS_CHARM, TITANS_TABLET, BOOK_OF_SHUNAIMAN, ROTTING_TREE_SPORES, TRISALIM_VENOM_SAC, TAIK_ORC_TOTEM, HARIT_BARBED_NECKLACE, COIN_OF_OLD_EMPIRE, SKIN_OF_FARCRAN, TEMPEST_SHARD, TSUNAMI_SHARD, SATYR_MANE, HAMADRYAD_SHARD, VANOR_SILENOS_MANE, TALK_BUGBEAR_TOTEM, OKUNS_HEAD, KAKRANS_HEAD, NARCISSUSS_SOULSTONE, DEPRIVE_EYE, UNICORNS_HORN, KERUNOSS_GOLD_MANE, SKULL_OF_EXECUTED, BUST_OF_TRAVIS, SWORD_OF_CADMUS);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = null;
		switch (evt)
		{
			case "grey_q0335_03.htm":
			{
				qs.startQuest();
				if (!hasQuestItems(player, TEST_INSTRUCTIONS_1))
				{
					giveItems(player, TEST_INSTRUCTIONS_1, 1);
				}
				
				qs.setMemoState(0);
				htmltext = evt;
				break;
			}
			case "grey_q0335_04.html":
			case "grey_q0335_04a.html":
			case "grey_q0335_04b.html":
			case "grey_q0335_04c.html":
			case "grey_q0335_04d.html":
			case "grey_q0335_04e.html":
			case "grey_q0335_04f.html":
			case "grey_q0335_07.html":
			case "grey_q0335_07a.html":
			case "grey_q0335_07b.html":
			case "grey_q0335_08.html":
			case "grey_q0335_08a.html":
			case "grey_q0335_10.html":
			case "grey_q0335_10a.html":
			case "grey_q0335_10b.html":
			case "grey_q0335_10c.html":
			case "grey_q0335_10d.html":
			case "grey_q0335_10e.html":
			case "grey_q0335_10f.html":
			case "grey_q0335_14.html":
			case "grey_q0335_14a.html":
			case "grey_q0335_15.html":
			case "grey_q0335_18.html":
			case "tor_q0335_09.html":
			case "cybellin_q0335_03a.html":
			case "cybellin_q0335_07.html":
			case "tor_q0335_04.html":
			case "tor_q0335_05a.html":
			case "tor_q0335_05c.html":
			{
				htmltext = evt;
				break;
			}
			case "grey_q0335_09.html":
			{
				if ((getQuestItemsCount(player, FIRST_CIRCLE_REQUEST_1C) + getQuestItemsCount(player, FIRST_CIRCLE_REQUEST_2C) + getQuestItemsCount(player, FIRST_CIRCLE_REQUEST_3C) + 
					getQuestItemsCount(player, FIRST_CIRCLE_REQUEST_4C) + getQuestItemsCount(player, FIRST_CIRCLE_REQUEST_5C) + getQuestItemsCount(player, FIRST_CIRCLE_REQUEST_6C) + 
					getQuestItemsCount(player, FIRST_CIRCLE_REQUEST_7C) + getQuestItemsCount(player, FIRST_CIRCLE_REQUEST_8C) + getQuestItemsCount(player, FIRST_CIRCLE_REQUEST_9C) + 
					getQuestItemsCount(player, FIRST_CIRCLE_REQUEST_10C) + getQuestItemsCount(player, FIRST_CIRCLE_REQUEST_11C) + getQuestItemsCount(player, FIRST_CIRCLE_REQUEST_12C) + 
					getQuestItemsCount(player, FIRST_CIRCLE_REQUEST_1B) + getQuestItemsCount(player, FIRST_CIRCLE_REQUEST_2B) + getQuestItemsCount(player, FIRST_CIRCLE_REQUEST_3B) + 
					getQuestItemsCount(player, FIRST_CIRCLE_REQUEST_4B) + getQuestItemsCount(player, FIRST_CIRCLE_REQUEST_5B) + getQuestItemsCount(player, FIRST_CIRCLE_REQUEST_6B) + 
					getQuestItemsCount(player, FIRST_CIRCLE_REQUEST_1A) + getQuestItemsCount(player, FIRST_CIRCLE_REQUEST_2A) + getQuestItemsCount(player, FIRST_CIRCLE_REQUEST_3A)) == 0)
				{
					giveItems(player, TEST_INSTRUCTIONS_2, 1);
					htmltext = evt;
				}
				else
				{
					htmltext = "grey_q0335_09a.html";
				}
				break;
			}
			case "grey_q0335_16.html":
			{
				qs.exitQuest(true, true);
				takeItems(player, -1, FIRST_CIRCLE_HUNTER_LICENSE, SECOND_CIRCLE_HUNTER_LICENSE, LAUREL_LEAF_PIN, TEST_INSTRUCTIONS_1, TEST_INSTRUCTIONS_2, CYBELLINS_REQUEST, BLOOD_CRYSTAL_PURITY_1, BLOOD_CRYSTAL_PURITY_2, BLOOD_CRYSTAL_PURITY_3, BLOOD_CRYSTAL_PURITY_4, BLOOD_CRYSTAL_PURITY_5, BLOOD_CRYSTAL_PURITY_6, BLOOD_CRYSTAL_PURITY_7, BLOOD_CRYSTAL_PURITY_8, BLOOD_CRYSTAL_PURITY_9, BLOOD_CRYSTAL_PURITY_10, BROKEN_BLOOD_CRYSTAL, CYBELLINS_DAGGER, GUARDIAN_BASILISK_SCALE, KARUT_WEED, HAKAS_HEAD, JAKAS_HEAD, MARKAS_HEAD, WINDSUS_ALEPH_SKIN, INDIGO_SPIRIT_ORE, SPORESEA_SEED, TIMAK_ORC_TOTEM, TRISALIM_SILK, AMBROSIUS_FRUIT, BALEFIRE_CRYSTAL, IMPERIAL_ARROWHEAD, ATHUS_HEAD, LANKAS_HEAD, TRISKAS_HEAD, MOTURAS_HEAD, KALATHS_HEAD, FIRST_CIRCLE_REQUEST_1C, FIRST_CIRCLE_REQUEST_2C, FIRST_CIRCLE_REQUEST_3C, FIRST_CIRCLE_REQUEST_4C, FIRST_CIRCLE_REQUEST_5C, FIRST_CIRCLE_REQUEST_6C, FIRST_CIRCLE_REQUEST_7C, FIRST_CIRCLE_REQUEST_8C, FIRST_CIRCLE_REQUEST_9C, FIRST_CIRCLE_REQUEST_10C, FIRST_CIRCLE_REQUEST_11C, FIRST_CIRCLE_REQUEST_12C, FIRST_CIRCLE_REQUEST_1B, FIRST_CIRCLE_REQUEST_2B, FIRST_CIRCLE_REQUEST_3B, FIRST_CIRCLE_REQUEST_4B, FIRST_CIRCLE_REQUEST_5B, FIRST_CIRCLE_REQUEST_6B, FIRST_CIRCLE_REQUEST_1A, FIRST_CIRCLE_REQUEST_2A, FIRST_CIRCLE_REQUEST_3A, SECOND_CIRCLE_REQUEST_1C, SECOND_CIRCLE_REQUEST_2C, SECOND_CIRCLE_REQUEST_3C, SECOND_CIRCLE_REQUEST_4C, SECOND_CIRCLE_REQUEST_5C, SECOND_CIRCLE_REQUEST_6C, SECOND_CIRCLE_REQUEST_7C, SECOND_CIRCLE_REQUEST_8C, SECOND_CIRCLE_REQUEST_9C, SECOND_CIRCLE_REQUEST_10C, SECOND_CIRCLE_REQUEST_11C, SECOND_CIRCLE_REQUEST_12C, SECOND_CIRCLE_REQUEST_1B, SECOND_CIRCLE_REQUEST_2B, SECOND_CIRCLE_REQUEST_3B, SECOND_CIRCLE_REQUEST_4B, SECOND_CIRCLE_REQUEST_5B, SECOND_CIRCLE_REQUEST_6B, SECOND_CIRCLE_REQUEST_1A, SECOND_CIRCLE_REQUEST_2A, SECOND_CIRCLE_REQUEST_3A, CHARM_OF_KADESH, TIMAK_JADE_NECKLACE, ENCHANTED_GOLEM_SHARD, GIANT_MONSTER_EYE_MEAT, DIRE_WYRM_EGG, GUARDIAN_BASILISK_TALON, REVENANTS_CHAINS, WINDSUS_TUSK, GRANDISS_SKULL, TAIK_OBSIDIAN_AMULET, KARUL_BUGBEAR_HEAD, TAMLIN_IVORY_CHARM, FANG_OF_NARAK, ENCHANTED_GARGOYLES_HORN, COILED_SERPENT_TOTEM, TOTEM_OF_KADESH, KAIKIS_HEAD, KRONBE_VENOM_SAC, EVAS_CHARM, TITANS_TABLET, BOOK_OF_SHUNAIMAN, ROTTING_TREE_SPORES, TRISALIM_VENOM_SAC, TAIK_ORC_TOTEM, HARIT_BARBED_NECKLACE, COIN_OF_OLD_EMPIRE, SKIN_OF_FARCRAN, TEMPEST_SHARD, TSUNAMI_SHARD, SATYR_MANE, HAMADRYAD_SHARD, VANOR_SILENOS_MANE, TALK_BUGBEAR_TOTEM, OKUNS_HEAD, KAKRANS_HEAD, NARCISSUSS_SOULSTONE, DEPRIVE_EYE, UNICORNS_HORN, KERUNOSS_GOLD_MANE, SKULL_OF_EXECUTED, BUST_OF_TRAVIS, SWORD_OF_CADMUS);
				
				
				if (getQuestItemsCount(player, LAUREL_LEAF_PIN) < 20)
				{
					htmltext = evt;
				}
				else
				{
					giveAdena(player, 20000, true);
					htmltext = "grey_q0335_17.html";
				}
				break;
			}
			case "tor_q0335_02.html":
			{
				if (!hasQuestItems(player, TEST_INSTRUCTIONS_2))
				{
					htmltext = evt;
				}
				else
				{
					htmltext = "tor_q0335_03.html";
				}
				break;
			}
			case "LIST_1":
			{
				int i0 = 0;
				int i1 = 0;
				int i2 = 0;
				int i3 = 0;
				int i4 = 0;
				int i5 = 0;
				if (qs.isMemoState(0))
				{
					for(int attempts=0;attempts<1024 && ((i0 == i1) || (i1 == i2) || (i2 == i3) || (i3 == i4) || (i0 == i4) || (i0 == i2) || (i0 == i3) || (i1 == i3) || (i1 == i4) || (i2 == i4));attempts++)
					{
						if (!hasQuestItems(player, LAUREL_LEAF_PIN))
						{
							i0 = getRandom(12);
							i1 = getRandom(12);
							i2 = getRandom(12);
							i3 = getRandom(12);
							i4 = getRandom(12);
							qs.setMemoState((i0 * 32 * 32 * 32 * 32) + (i1 * 32 * 32 * 32) + (i2 * 32 * 32) + (i3 * 32 * 1) + (i4 * 1 * 1));
						}
						else if (getQuestItemsCount(player, LAUREL_LEAF_PIN) < 4)
						{
							if (getRandom(100) < 20)
							{
								i0 = getRandom(6) + 12;
								i1 = getRandom(12);
								i2 = getRandom(6);
								i3 = getRandom(6) + 6;
								i4 = getRandom(12);
								qs.setMemoState((i0 * 32 * 32 * 32 * 32) + (i1 * 32 * 32 * 32) + (i2 * 32 * 32) + (i3 * 32 * 1) + (i4 * 1 * 1));
							}
							else
							{
								i0 = getRandom(12);
								i1 = getRandom(12);
								i2 = getRandom(12);
								i3 = getRandom(12);
								i4 = getRandom(12);
								qs.setMemoState((i0 * 32 * 32 * 32 * 32) + (i1 * 32 * 32 * 32) + (i2 * 32 * 32) + (i3 * 32 * 1) + (i4 * 1 * 1));
							}
						}
						else if (getRandom(100) < 20)
						{
							i0 = getRandom(6) + 12;
							if (getRandom(20) == 0)
							{
								i1 = getRandom(2) + 18;
							}
							else
							{
								i1 = getRandom(12);
							}
							
							i2 = getRandom(6);
							i3 = getRandom(6) + 6;
							i4 = getRandom(12);
							qs.setMemoState((i0 * 32 * 32 * 32 * 32) + (i1 * 32 * 32 * 32) + (i2 * 32 * 32) + (i3 * 32 * 1) + (i4 * 1 * 1));
						}
						else
						{
							i0 = getRandom(12);
							if (getRandom(20) == 0)
							{
								i1 = getRandom(2) + 18;
							}
							else
							{
								i1 = getRandom(12);
							}
							
							i2 = getRandom(6);
							i3 = getRandom(6) + 6;
							i4 = getRandom(12);
							qs.setMemoState((i0 * 32 * 32 * 32 * 32) + (i1 * 32 * 32 * 32) + (i2 * 32 * 32) + (i3 * 32 * 1) + (i4 * 1 * 1));
						}
					}
					
					i0 += 33520;
					i1 += 33520;
					i2 += 33520;
					i3 += 33520;
					i4 += 33520;
					htmltext = getHtml(player, "tor_q0335_16.html", i0, i1, i2, i3, i4);
				}
				else
				{
					i5 = qs.getMemoState();
					i0 = i5 % 32;
					i5 /= 32;
					i1 = i5 % 32;
					i5 /= 32;
					i2 = i5 % 32;
					i5 /= 32;
					i3 = i5 % 32;
					i5 /= 32;
					i4 = i5 % 32;
					i5 /= 32;
					i0 += 33520;
					i1 += 33520;
					i2 += 33520;
					i3 += 33520;
					i4 += 33520;
					htmltext = getHtml(player, "tor_q0335_16.html", i4, i3, i2, i1, i0);
				}
				break;
			}
			case "LIST_2":
			{
				int i0 = 0;
				int i1 = 0;
				int i2 = 0;
				int i3 = 0;
				int i4 = 0;
				int i5 = 0;
				if (qs.isMemoState(0))
				{
					for(int attempts=0;attempts<1024 && ((i0 == i1) || (i1 == i2) || (i2 == i3) || (i3 == i4) || (i0 == i4) || (i0 == i2) || (i0 == i3) || (i1 == i3) || (i1 == i4) || (i2 == i4));attempts++)
					{
						if (!hasQuestItems(player, LAUREL_LEAF_PIN))
						{
							i0 = getRandom(10);
							i1 = getRandom(10);
							i2 = getRandom(5);
							i3 = getRandom(5) + 5;
							i4 = getRandom(10);
							qs.setMemoState((i0 * 32 * 32 * 32 * 32) + (i1 * 32 * 32 * 32) + (i2 * 32 * 32) + (i3 * 32 * 1) + (i4 * 1 * 1));
						}
						else if (getQuestItemsCount(player, LAUREL_LEAF_PIN) < 4)
						{
							if (getRandom(100) < 20)
							{
								i0 = getRandom(6) + 10;
								i1 = getRandom(10);
								i2 = getRandom(5);
								i3 = getRandom(5) + 5;
								i4 = getRandom(10);
								qs.setMemoState((i0 * 32 * 32 * 32 * 32) + (i1 * 32 * 32 * 32) + (i2 * 32 * 32) + (i3 * 32 * 1) + (i4 * 1 * 1));
							}
							else
							{
								i0 = getRandom(10);
								i1 = getRandom(10);
								i2 = getRandom(5);
								i3 = getRandom(5) + 5;
								i4 = getRandom(10);
								qs.setMemoState((i0 * 32 * 32 * 32 * 32) + (i1 * 32 * 32 * 32) + (i2 * 32 * 32) + (i3 * 32 * 1) + (i4 * 1 * 1));
							}
						}
						else if (getRandom(100) < 20)
						{
							i0 = getRandom(6) + 10;
							if (getRandom(20) == 0)
							{
								i1 = getRandom(3) + 16;
							}
							else
							{
								i1 = getRandom(10);
							}
							
							i2 = getRandom(5);
							i3 = getRandom(5) + 5;
							i4 = getRandom(10);
							qs.setMemoState((i0 * 32 * 32 * 32 * 32) + (i1 * 32 * 32 * 32) + (i2 * 32 * 32) + (i3 * 32 * 1) + (i4 * 1 * 1));
						}
						else
						{
							i0 = getRandom(10);
							if (getRandom(20) == 0)
							{
								i1 = getRandom(3) + 16;
							}
							else
							{
								i1 = getRandom(10);
							}
							
							i2 = getRandom(5);
							i3 = getRandom(5) + 5;
							i4 = getRandom(10);
							qs.setMemoState((i0 * 32 * 32 * 32 * 32) + (i1 * 32 * 32 * 32) + (i2 * 32 * 32) + (i3 * 32 * 1) + (i4 * 1 * 1));
						}
					}
					
					i0 = 33520 + (i0 + 20);
					i1 = 33520 + (i1 + 20);
					i2 = 33520 + (i2 + 20);
					i3 = 33520 + (i3 + 20);
					i4 = 33520 + (i4 + 20);
					htmltext = getHtml(player, "tor_q0335_16.html", i0, i1, i2, i3, i4);
				}
				else
				{
					i5 = qs.getMemoState();
					i0 = i5 % 32;
					i5 /= 32;
					i1 = i5 % 32;
					i5 /= 32;
					i2 = i5 % 32;
					i5 /= 32;
					i3 = i5 % 32;
					i5 /= 32;
					i4 = i5 % 32;
					i5 /= 32;
					i0 = 33520 + (i0 + 20);
					i1 = 33520 + (i1 + 20);
					i2 = 33520 + (i2 + 20);
					i3 = 33520 + (i3 + 20);
					i4 = 33520 + (i4 + 20);
					htmltext = getHtml(player, "tor_q0335_16.html", i4, i3, i2, i1, i0);
				}
				break;
			}
			case "cybellin_q0335_03.html":
			{
				if (!hasQuestItems(player, CYBELLINS_DAGGER))
				{
					giveItems(player, CYBELLINS_DAGGER, 1);
				}
				
				if (getQuestItemsCount(player, CYBELLINS_REQUEST) == 0)
				{
					giveItems(player, CYBELLINS_REQUEST, 1);
				}
				
				giveItems(player, BLOOD_CRYSTAL_PURITY_1, 1);
				if (hasQuestItems(player, BROKEN_BLOOD_CRYSTAL))
				{
					takeItems(player, BROKEN_BLOOD_CRYSTAL, -1);
				}
				
				htmltext = evt;
				break;
			}
			case "cybellin_q0335_06.html":
			{
				if (hasQuestItems(player, BLOOD_CRYSTAL_PURITY_2))
				{
					giveAdena(player, 3400, true);
				}
				else if (hasQuestItems(player, BLOOD_CRYSTAL_PURITY_3))
				{
					giveAdena(player, 6800, true);
				}
				else if (hasQuestItems(player, BLOOD_CRYSTAL_PURITY_4))
				{
					giveAdena(player, 13600, true);
				}
				else if (hasQuestItems(player, BLOOD_CRYSTAL_PURITY_5))
				{
					giveAdena(player, 27200, true);
				}
				else if (hasQuestItems(player, BLOOD_CRYSTAL_PURITY_6))
				{
					giveAdena(player, 54400, true);
				}
				else if (hasQuestItems(player, BLOOD_CRYSTAL_PURITY_7))
				{
					giveAdena(player, 108800, true);
				}
				else if (hasQuestItems(player, BLOOD_CRYSTAL_PURITY_8))
				{
					giveAdena(player, 217600, true);
				}
				else if (hasQuestItems(player, BLOOD_CRYSTAL_PURITY_9))
				{
					giveAdena(player, 435200, true);
				}
				else if (hasQuestItems(player, BLOOD_CRYSTAL_PURITY_10))
				{
					giveAdena(player, 870400, true);
				}
				
				takeItems(player, BLOOD_CRYSTAL_PURITY_2, -1);
				takeItems(player, BLOOD_CRYSTAL_PURITY_3, -1);
				takeItems(player, BLOOD_CRYSTAL_PURITY_4, -1);
				takeItems(player, BLOOD_CRYSTAL_PURITY_5, -1);
				takeItems(player, BLOOD_CRYSTAL_PURITY_6, -1);
				takeItems(player, BLOOD_CRYSTAL_PURITY_7, -1);
				takeItems(player, BLOOD_CRYSTAL_PURITY_8, -1);
				takeItems(player, BLOOD_CRYSTAL_PURITY_9, -1);
				takeItems(player, BLOOD_CRYSTAL_PURITY_10, -1);
				htmltext = evt;
				break;
			}
			case "cybellin_q0335_10.html":
			{
				takeItems(player, BLOOD_CRYSTAL_PURITY_1, -1);
				takeItems(player, CYBELLINS_DAGGER, -1);
				takeItems(player, CYBELLINS_REQUEST, -1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_05b.html":
			{
				htmltext = evt;
				if (hasQuestItems(player, LAUREL_LEAF_PIN))
				{
					takeItems(player, LAUREL_LEAF_PIN, 1);
				}
				
				takeItems(player, -1, FIRST_CIRCLE_REQUEST_1C, FIRST_CIRCLE_REQUEST_2C, FIRST_CIRCLE_REQUEST_3C, FIRST_CIRCLE_REQUEST_4C, FIRST_CIRCLE_REQUEST_5C, FIRST_CIRCLE_REQUEST_6C, FIRST_CIRCLE_REQUEST_7C, FIRST_CIRCLE_REQUEST_8C, FIRST_CIRCLE_REQUEST_9C, FIRST_CIRCLE_REQUEST_10C, FIRST_CIRCLE_REQUEST_11C, FIRST_CIRCLE_REQUEST_12C);
				takeItems(player, -1, FIRST_CIRCLE_REQUEST_1B, FIRST_CIRCLE_REQUEST_2B, FIRST_CIRCLE_REQUEST_3B, FIRST_CIRCLE_REQUEST_4B, FIRST_CIRCLE_REQUEST_5B, FIRST_CIRCLE_REQUEST_6B);
				takeItems(player, -1, FIRST_CIRCLE_REQUEST_1A, FIRST_CIRCLE_REQUEST_2A, FIRST_CIRCLE_REQUEST_3A);
				takeItems(player, -1, SECOND_CIRCLE_REQUEST_1C, SECOND_CIRCLE_REQUEST_2C, SECOND_CIRCLE_REQUEST_3C, SECOND_CIRCLE_REQUEST_4C, SECOND_CIRCLE_REQUEST_5C, SECOND_CIRCLE_REQUEST_6C, SECOND_CIRCLE_REQUEST_7C, SECOND_CIRCLE_REQUEST_8C, SECOND_CIRCLE_REQUEST_9C, SECOND_CIRCLE_REQUEST_10C, SECOND_CIRCLE_REQUEST_11C, SECOND_CIRCLE_REQUEST_12C);
				takeItems(player, -1, SECOND_CIRCLE_REQUEST_1B, SECOND_CIRCLE_REQUEST_2B, SECOND_CIRCLE_REQUEST_3B, SECOND_CIRCLE_REQUEST_4B, SECOND_CIRCLE_REQUEST_5B, SECOND_CIRCLE_REQUEST_6B);
				takeItems(player, -1, SECOND_CIRCLE_REQUEST_1A, SECOND_CIRCLE_REQUEST_2A, SECOND_CIRCLE_REQUEST_3A);
				takeItems(player, -1, CHARM_OF_KADESH, TIMAK_JADE_NECKLACE, ENCHANTED_GOLEM_SHARD, GIANT_MONSTER_EYE_MEAT, DIRE_WYRM_EGG, GUARDIAN_BASILISK_TALON);
				takeItems(player, -1, REVENANTS_CHAINS, WINDSUS_TUSK, GRANDISS_SKULL, TAIK_OBSIDIAN_AMULET, KARUL_BUGBEAR_HEAD, TAMLIN_IVORY_CHARM);
				takeItems(player, -1, FANG_OF_NARAK, ENCHANTED_GARGOYLES_HORN, COILED_SERPENT_TOTEM, TOTEM_OF_KADESH, KAIKIS_HEAD, KRONBE_VENOM_SAC);
				takeItems(player, -1, EVAS_CHARM, TITANS_TABLET, BOOK_OF_SHUNAIMAN, ROTTING_TREE_SPORES, TRISALIM_VENOM_SAC, TAIK_ORC_TOTEM);
				takeItems(player, -1, HARIT_BARBED_NECKLACE, COIN_OF_OLD_EMPIRE, SKIN_OF_FARCRAN, TEMPEST_SHARD, TSUNAMI_SHARD, SATYR_MANE);
				takeItems(player, -1, HAMADRYAD_SHARD, VANOR_SILENOS_MANE, TALK_BUGBEAR_TOTEM, OKUNS_HEAD, KAKRANS_HEAD, NARCISSUSS_SOULSTONE);
				takeItems(player, -1, DEPRIVE_EYE, UNICORNS_HORN, KERUNOSS_GOLD_MANE, SKULL_OF_EXECUTED, BUST_OF_TRAVIS, SWORD_OF_CADMUS);
				break;
			}
			case "tor_q0335_10a.html":
			{
				giveItems(player, FIRST_CIRCLE_REQUEST_1C, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_10b.html":
			{
				giveItems(player, FIRST_CIRCLE_REQUEST_2C, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_10c.html":
			{
				giveItems(player, FIRST_CIRCLE_REQUEST_3C, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_10d.html":
			{
				giveItems(player, FIRST_CIRCLE_REQUEST_4C, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_10e.html":
			{
				giveItems(player, FIRST_CIRCLE_REQUEST_5C, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_10f.html":
			{
				giveItems(player, FIRST_CIRCLE_REQUEST_6C, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_10g.html":
			{
				giveItems(player, FIRST_CIRCLE_REQUEST_7C, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_10h.html":
			{
				giveItems(player, FIRST_CIRCLE_REQUEST_8C, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_10i.html":
			{
				giveItems(player, FIRST_CIRCLE_REQUEST_9C, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_10j.html":
			{
				giveItems(player, FIRST_CIRCLE_REQUEST_10C, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_10k.html":
			{
				giveItems(player, FIRST_CIRCLE_REQUEST_11C, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_10l.html":
			{
				giveItems(player, FIRST_CIRCLE_REQUEST_12C, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_11a.html":
			{
				giveItems(player, FIRST_CIRCLE_REQUEST_1B, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_11b.html":
			{
				giveItems(player, FIRST_CIRCLE_REQUEST_2B, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_11c.html":
			{
				giveItems(player, FIRST_CIRCLE_REQUEST_3B, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_11d.html":
			{
				giveItems(player, FIRST_CIRCLE_REQUEST_4B, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_11e.html":
			{
				giveItems(player, FIRST_CIRCLE_REQUEST_5B, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_11f.html":
			{
				giveItems(player, FIRST_CIRCLE_REQUEST_6B, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_12a.html":
			{
				giveItems(player, FIRST_CIRCLE_REQUEST_1A, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_12b.html":
			{
				giveItems(player, FIRST_CIRCLE_REQUEST_2A, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_12c.html":
			{
				giveItems(player, FIRST_CIRCLE_REQUEST_3A, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_13a.html":
			{
				giveItems(player, SECOND_CIRCLE_REQUEST_1C, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_13b.html":
			{
				giveItems(player, SECOND_CIRCLE_REQUEST_2C, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_13c.html":
			{
				giveItems(player, SECOND_CIRCLE_REQUEST_3C, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_13d.html":
			{
				giveItems(player, SECOND_CIRCLE_REQUEST_4C, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_13e.html":
			{
				giveItems(player, SECOND_CIRCLE_REQUEST_5C, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_13f.html":
			{
				giveItems(player, SECOND_CIRCLE_REQUEST_6C, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_13g.html":
			{
				giveItems(player, SECOND_CIRCLE_REQUEST_7C, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_13k.html":
			{
				giveItems(player, SECOND_CIRCLE_REQUEST_11C, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_13i.html":
			{
				giveItems(player, SECOND_CIRCLE_REQUEST_9C, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_13j.html":
			{
				giveItems(player, SECOND_CIRCLE_REQUEST_10C, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_13l.html":
			{
				giveItems(player, SECOND_CIRCLE_REQUEST_12C, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_14a.html":
			{
				giveItems(player, SECOND_CIRCLE_REQUEST_1B, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_14b.html":
			{
				giveItems(player, SECOND_CIRCLE_REQUEST_2B, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_14c.html":
			{
				giveItems(player, SECOND_CIRCLE_REQUEST_3B, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_14d.html":
			{
				giveItems(player, SECOND_CIRCLE_REQUEST_4B, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_14e.html":
			{
				giveItems(player, SECOND_CIRCLE_REQUEST_5B, 1);
				htmltext = evt;
				break;
			}
			case "tor_q0335_14f.html":
			{
				giveItems(player, SECOND_CIRCLE_REQUEST_6B, 1);
				htmltext = evt;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			htmltext = player.getLevel() < MIN_LEVEL ? "grey_q0335_01.htm" : "grey_q0335_02.htm";
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case GREY:
				{
					if (hasQuestItems(player, TEST_INSTRUCTIONS_1))
					{
						int count = 0;
						count += (getQuestItemsCount(player, GUARDIAN_BASILISK_SCALE) >= 40) ? 1 : 0;
						count += (getQuestItemsCount(player, KARUT_WEED) >= 20) ? 1 : 0;
						count += ((getQuestItemsCount(player, HAKAS_HEAD) + getQuestItemsCount(player, JAKAS_HEAD) + getQuestItemsCount(player, MARKAS_HEAD)) >= 3) ? 1 : 0;
						count += hasQuestItems(player, WINDSUS_ALEPH_SKIN) ? 1 : 0;
						count += (getQuestItemsCount(player, INDIGO_SPIRIT_ORE) >= 20) ? 1 : 0;
						count += (getQuestItemsCount(player, SPORESEA_SEED) >= 30) ? 1 : 0;
						if (count < 3)
						{
							htmltext = "grey_q0335_05.html";
						}
						else
						{
							qs.setCond(2, true);
							giveItems(player, FIRST_CIRCLE_HUNTER_LICENSE, 1);
							takeItems(player, GUARDIAN_BASILISK_SCALE, -1);
							takeItems(player, KARUT_WEED, -1);
							takeItems(player, HAKAS_HEAD, -1);
							takeItems(player, JAKAS_HEAD, -1);
							takeItems(player, MARKAS_HEAD, -1);
							takeItems(player, WINDSUS_ALEPH_SKIN, -1);
							takeItems(player, INDIGO_SPIRIT_ORE, -1);
							takeItems(player, SPORESEA_SEED, -1);
							takeItems(player, TEST_INSTRUCTIONS_1, -1);
							return "grey_q0335_06.html";
						}
					}
					
					if (hasQuestItems(player, FIRST_CIRCLE_HUNTER_LICENSE))
					{
						if (player.getLevel() < MAX_LEVEL)
						{
							htmltext = "grey_q0335_07.html";
						}
						else if (!hasQuestItems(player, TEST_INSTRUCTIONS_2))
						{
							htmltext = "grey_q0335_08.html";
						}
					}
					
					if (hasQuestItems(player, TEST_INSTRUCTIONS_2))
					{
						int count = 0;
						count += (getQuestItemsCount(player, TIMAK_ORC_TOTEM) >= 20) ? 1 : 0;
						count += (getQuestItemsCount(player, TRISALIM_SILK) >= 20) ? 1 : 0;
						count += (getQuestItemsCount(player, AMBROSIUS_FRUIT) >= 30) ? 1 : 0;
						count += (getQuestItemsCount(player, BALEFIRE_CRYSTAL) >= 20) ? 1 : 0;
						count += (getQuestItemsCount(player, IMPERIAL_ARROWHEAD) >= 20) ? 1 : 0;
						count += ((getQuestItemsCount(player, ATHUS_HEAD) + getQuestItemsCount(player, LANKAS_HEAD) + getQuestItemsCount(player, TRISKAS_HEAD) + getQuestItemsCount(player, MOTURAS_HEAD) + getQuestItemsCount(player, KALATHS_HEAD)) >= 5) ? 1 : 0;
						if (count < 3)
						{
							htmltext = "grey_q0335_11.html";
						}
						else
						{
							qs.setCond(3, true);
							giveItems(player, SECOND_CIRCLE_HUNTER_LICENSE, 1);
							takeItems(player, TRISALIM_SILK, -1);
							takeItems(player, TIMAK_ORC_TOTEM, -1);
							takeItems(player, AMBROSIUS_FRUIT, -1);
							takeItems(player, BALEFIRE_CRYSTAL, -1);
							takeItems(player, IMPERIAL_ARROWHEAD, -1);
							takeItems(player, ATHUS_HEAD, -1);
							takeItems(player, LANKAS_HEAD, -1);
							takeItems(player, TRISKAS_HEAD, -1);
							takeItems(player, MOTURAS_HEAD, -1);
							takeItems(player, KALATHS_HEAD, -1);
							takeItems(player, TEST_INSTRUCTIONS_2, -1);
							takeItems(player, FIRST_CIRCLE_HUNTER_LICENSE, -1);
							return "grey_q0335_12.html";
						}
					}
					
					if (hasQuestItems(player, SECOND_CIRCLE_HUNTER_LICENSE))
					{
						htmltext = "grey_q0335_14.html";
					}
					break;
				}
				case CYBELLIN:
				{
					if (!hasQuestItems(player, SECOND_CIRCLE_HUNTER_LICENSE) && !hasQuestItems(player, FIRST_CIRCLE_HUNTER_LICENSE))
					{
						htmltext = "cybellin_q0335_01.html";
					}
					else if (!hasQuestItems(player, CYBELLINS_REQUEST))
					{
						htmltext = "cybellin_q0335_02.html";
					}
					else if (hasQuestItems(player, BLOOD_CRYSTAL_PURITY_1))
					{
						htmltext = "cybellin_q0335_04.html";
					}
					else if (hasQuestItems(player, BLOOD_CRYSTAL_PURITY_2) || hasQuestItems(player, BLOOD_CRYSTAL_PURITY_3) || hasQuestItems(player, BLOOD_CRYSTAL_PURITY_4) || hasQuestItems(player, BLOOD_CRYSTAL_PURITY_5) || hasQuestItems(player, BLOOD_CRYSTAL_PURITY_6) || hasQuestItems(player, BLOOD_CRYSTAL_PURITY_7) || hasQuestItems(player, BLOOD_CRYSTAL_PURITY_8) || hasQuestItems(player, BLOOD_CRYSTAL_PURITY_9))
					{
						htmltext = "cybellin_q0335_05.html";
					}
					else if (hasQuestItems(player, BLOOD_CRYSTAL_PURITY_10))
					{
						giveAdena(player, 870400, true);
						takeItems(player, BLOOD_CRYSTAL_PURITY_10, -1);
						htmltext = "cybellin_q0335_05a.html";
					}
					else if (!hasQuestItems(player, BROKEN_BLOOD_CRYSTAL))
					{
						htmltext = "cybellin_q0335_08.html";
					}
					else
					{
						takeItems(player, BROKEN_BLOOD_CRYSTAL, -1);
						htmltext = "cybellin_q0335_09.html";
					}
					break;
				}
				case TOR:
				{
					if (!hasQuestItems(player, SECOND_CIRCLE_HUNTER_LICENSE) && !hasQuestItems(player, FIRST_CIRCLE_HUNTER_LICENSE))
					{
						htmltext = "tor_q0335_01a.html";
					}
					else
					{
						long requestCount = getQuestItemsCount(player, FIRST_CIRCLE_REQUEST_1C, FIRST_CIRCLE_REQUEST_2C, FIRST_CIRCLE_REQUEST_3C, FIRST_CIRCLE_REQUEST_4C, FIRST_CIRCLE_REQUEST_5C, FIRST_CIRCLE_REQUEST_6C, FIRST_CIRCLE_REQUEST_7C, FIRST_CIRCLE_REQUEST_8C, FIRST_CIRCLE_REQUEST_9C, FIRST_CIRCLE_REQUEST_10C, FIRST_CIRCLE_REQUEST_11C, FIRST_CIRCLE_REQUEST_12C, FIRST_CIRCLE_REQUEST_1B, FIRST_CIRCLE_REQUEST_2B, FIRST_CIRCLE_REQUEST_3B, FIRST_CIRCLE_REQUEST_4B, FIRST_CIRCLE_REQUEST_5B, FIRST_CIRCLE_REQUEST_6B, FIRST_CIRCLE_REQUEST_1A, FIRST_CIRCLE_REQUEST_2A, FIRST_CIRCLE_REQUEST_3A, SECOND_CIRCLE_REQUEST_1C, SECOND_CIRCLE_REQUEST_2C, SECOND_CIRCLE_REQUEST_3C, SECOND_CIRCLE_REQUEST_4C, SECOND_CIRCLE_REQUEST_5C, SECOND_CIRCLE_REQUEST_6C, SECOND_CIRCLE_REQUEST_7C, SECOND_CIRCLE_REQUEST_8C, SECOND_CIRCLE_REQUEST_9C, SECOND_CIRCLE_REQUEST_10C, SECOND_CIRCLE_REQUEST_11C, SECOND_CIRCLE_REQUEST_12C, SECOND_CIRCLE_REQUEST_1B, SECOND_CIRCLE_REQUEST_2B, SECOND_CIRCLE_REQUEST_3B, SECOND_CIRCLE_REQUEST_4B, SECOND_CIRCLE_REQUEST_5B, SECOND_CIRCLE_REQUEST_6B, SECOND_CIRCLE_REQUEST_1A, SECOND_CIRCLE_REQUEST_2A, SECOND_CIRCLE_REQUEST_3A);
						if (hasQuestItems(player, FIRST_CIRCLE_HUNTER_LICENSE))
						{
							if (requestCount == 0)
							{
								if (player.getLevel() < MAX_LEVEL)
								{
									htmltext = "tor_q0335_01b.html";
								}
								else
								{
									if (hasQuestItems(player, SECOND_CIRCLE_HUNTER_LICENSE))
									{
										htmltext = "tor_q0335_03.html";
									}
									else
									{
										htmltext = "tor_q0335_03a.html";
									}
								}
							}
							else
							{
								htmltext = reward(player, qs, REWARDS);
							}
						}
						else if (hasQuestItems(player, SECOND_CIRCLE_HUNTER_LICENSE))
						{
							if (requestCount == 0)
							{
								htmltext = "tor_q0335_03b.html";
							}
							else
							{
								htmltext = reward(player, qs, REWARDS);
							}
						}
					}
					break;
				}
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(player, -1, 3, npc);
		if (qs != null)
		{
			for (int i = DROPLIST.Length - 1; i >= 0; i--)
			{
				int[] droplist = DROPLIST[i];
				if (npc.getId() != droplist[0])
				{
					continue;
				}
				
				int amount = (droplist[3] == 0) ? ((getRandom(100) < 60) ? 2 : 1) : droplist[3];
				if (hasQuestItems(qs.getPlayer(), droplist[1]) && giveItemRandomly(qs.getPlayer(), npc, droplist[2], amount, droplist[4], droplist[5] / 100d, true))
				{
					player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
				}
			}
			
			switch (npc.getId())
			{
				case BREKA_ORC_WARRIOR:
				{
					if (hasQuestItems(qs.getPlayer(), TEST_INSTRUCTIONS_1) && ((getQuestItemsCount(qs.getPlayer(), HAKAS_HEAD) + getQuestItemsCount(qs.getPlayer(), JAKAS_HEAD) + getQuestItemsCount(qs.getPlayer(), MARKAS_HEAD)) < 3) && (getRandom(10) < 2))
					{
						if (!hasQuestItems(qs.getPlayer(), HAKAS_HEAD))
						{
							addSpawn(BREKA_OVERLORD_HAKA, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
						}
						else if (!hasQuestItems(qs.getPlayer(), JAKAS_HEAD))
						{
							addSpawn(BREKA_OVERLORD_JAKA, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
						}
						else if (!hasQuestItems(qs.getPlayer(), MARKAS_HEAD))
						{
							addSpawn(BREKA_OVERLORD_MARKA, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
						}
					}
					break;
				}
				case WINDSUS:
				{
					if (hasQuestItems(qs.getPlayer(), TEST_INSTRUCTIONS_1) && !hasQuestItems(qs.getPlayer(), WINDSUS_ALEPH_SKIN) && (getRandom(10) < 2))
					{
						addSpawn(WINDSUS_ALEPH, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
					}
					break;
				}
				case GRANDIS:
				{
					if (hasQuestItems(qs.getPlayer(), FIRST_CIRCLE_REQUEST_2A) && !hasQuestItems(qs.getPlayer(), TITANS_TABLET) && (getRandom(10) < 2))
					{
						addSpawn(GOK_MAGOK, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
					}
					break;
				}
				case TARLK_BUGBEAR_WARRIOR:
				{
					if (hasQuestItems(qs.getPlayer(), TEST_INSTRUCTIONS_2) && ((getQuestItemsCount(qs.getPlayer(), ATHUS_HEAD) + getQuestItemsCount(qs.getPlayer(), LANKAS_HEAD) + getQuestItemsCount(qs.getPlayer(), TRISKAS_HEAD) + getQuestItemsCount(qs.getPlayer(), MOTURAS_HEAD) + getQuestItemsCount(qs.getPlayer(), KALATHS_HEAD)) < 5) && (getRandom(10) < 2))
					{
						if (!hasQuestItems(qs.getPlayer(), ATHUS_HEAD))
						{
							addSpawn(TARLK_RAIDER_ATHU, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
						}
						else if (!hasQuestItems(qs.getPlayer(), LANKAS_HEAD))
						{
							addSpawn(TARLK_RAIDER_LANKA, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
						}
						else if (!hasQuestItems(qs.getPlayer(), TRISKAS_HEAD))
						{
							addSpawn(TARLK_RAIDER_TRISKA, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
						}
						else if (!hasQuestItems(qs.getPlayer(), MOTURAS_HEAD))
						{
							addSpawn(TARLK_RAIDER_MOTURA, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
						}
						else if (!hasQuestItems(qs.getPlayer(), KALATHS_HEAD))
						{
							addSpawn(TARLK_RAIDER_KALATH, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
						}
					}
					break;
				}
				case LETO_LIZARDMAN_SHAMAN:
				{
					if (hasQuestItems(qs.getPlayer(), FIRST_CIRCLE_REQUEST_4B) && !hasQuestItems(qs.getPlayer(), TOTEM_OF_KADESH) && (getRandom(10) < 2))
					{
						addSpawn(LETO_SHAMAN_KETZ, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
					}
					
					evolveBloodCrystal(qs.getPlayer());
					break;
				}
				case LETO_LIZARDMAN_OVERLORD:
				{
					if (hasQuestItems(qs.getPlayer(), FIRST_CIRCLE_REQUEST_1B) && !hasQuestItems(qs.getPlayer(), FANG_OF_NARAK) && (getRandom(10) < 2))
					{
						addSpawn(LETO_CHIEF_NARAK, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
					}
					
					evolveBloodCrystal(qs.getPlayer());
					break;
				}
				case TIMAK_ORC_WARRIOR:
				{
					if (hasQuestItems(qs.getPlayer(), FIRST_CIRCLE_REQUEST_5B) && !hasQuestItems(qs.getPlayer(), KAIKIS_HEAD) && (getRandom(10) < 2))
					{
						addSpawn(TIMAK_RAIDER_KAIKEE, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
					}
					break;
				}
				case TIMAK_ORC_OVERLORD:
				{
					if (hasQuestItems(qs.getPlayer(), SECOND_CIRCLE_REQUEST_1B) && !hasQuestItems(qs.getPlayer(), OKUNS_HEAD) && (getRandom(10) == 0))
					{
						addSpawn(TIMAK_OVERLORD_OKUN, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
					}
					break;
				}
				case FLINE:
				case LIELE:
				{
					if (hasQuestItems(qs.getPlayer(), SECOND_CIRCLE_REQUEST_7C) && (getQuestItemsCount(qs.getPlayer(), TEMPEST_SHARD) < 40) && (getRandom(20) < 2))
					{
						addSpawn(GREMLIN_FILCHER, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
						npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.SHOW_ME_THE_PRETTY_SPARKLING_THINGS_THEY_RE_ALL_MINE));
					}
					break;
				}
				case FOREST_RUNNER:
				{
					if (hasQuestItems(qs.getPlayer(), SECOND_CIRCLE_REQUEST_10C) && (getQuestItemsCount(qs.getPlayer(), HAMADRYAD_SHARD) < 40) && (getRandom(20) < 2))
					{
						addSpawn(GREMLIN_FILCHER, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
						npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.SHOW_ME_THE_PRETTY_SPARKLING_THINGS_THEY_RE_ALL_MINE));
					}
					break;
				}
				case KARUL_BUGBEAR:
				{
					if (hasQuestItems(qs.getPlayer(), FIRST_CIRCLE_REQUEST_3A) && !hasQuestItems(qs.getPlayer(), BOOK_OF_SHUNAIMAN) && (getRandom(10) < 2))
					{
						addSpawn(KARUL_CHIEF_OROOTO, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
					}
					break;
				}
				case TAIK_ORC_CAPTAIN:
				{
					if (hasQuestItems(qs.getPlayer(), SECOND_CIRCLE_REQUEST_2B) && !hasQuestItems(qs.getPlayer(), KAKRANS_HEAD) && (getRandom(10) < 2))
					{
						addSpawn(TAIK_OVERLORD_KAKRAN, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
					}
					break;
				}
				case MIRROR:
				{
					if (hasQuestItems(qs.getPlayer(), SECOND_CIRCLE_REQUEST_3B) && (getQuestItemsCount(qs.getPlayer(), NARCISSUSS_SOULSTONE) < 40) && (getRandom(20) < 2))
					{
						addSpawn(GREMLIN_FILCHER, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
						npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.SHOW_ME_THE_PRETTY_SPARKLING_THINGS_THEY_RE_ALL_MINE));
					}
					break;
				}
				case HATAR_RATMAN_THIEF:
				{
					if (hasQuestItems(qs.getPlayer(), SECOND_CIRCLE_REQUEST_5C) && (getQuestItemsCount(qs.getPlayer(), COIN_OF_OLD_EMPIRE) < 20) && (getRandom(20) < 2))
					{
						addSpawn(GREMLIN_FILCHER, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
						npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.SHOW_ME_THE_PRETTY_SPARKLING_THINGS_THEY_RE_ALL_MINE));
					}
					break;
				}
				case HATAR_RATMAN_BOSS:
				{
					if (hasQuestItems(qs.getPlayer(), SECOND_CIRCLE_REQUEST_5C) && (getQuestItemsCount(qs.getPlayer(), COIN_OF_OLD_EMPIRE) < 20) && (getRandom(20) < 2))
					{
						addSpawn(GREMLIN_FILCHER, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
						npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.SHOW_ME_THE_PRETTY_SPARKLING_THINGS_THEY_RE_ALL_MINE));
					}
					
					if (hasQuestItems(qs.getPlayer(), SECOND_CIRCLE_REQUEST_2A) && !hasQuestItems(qs.getPlayer(), BUST_OF_TRAVIS) && (getRandom(10) < 2))
					{
						addSpawn(HATAR_CHIEFTAIN_KUBEL, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
					}
					break;
				}
				case VANOR_SILENOS_CHIEFTAIN:
				{
					if (hasQuestItems(qs.getPlayer(), SECOND_CIRCLE_REQUEST_6B) && !hasQuestItems(qs.getPlayer(), KERUNOSS_GOLD_MANE) && (getRandom(10) < 2))
					{
						addSpawn(VANOR_ELDER_KERUNOS, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
					}
					break;
				}
				case GREMLIN_FILCHER:
				{
					if (hasQuestItems(qs.getPlayer(), SECOND_CIRCLE_REQUEST_7C) && (getQuestItemsCount(qs.getPlayer(), TEMPEST_SHARD) < 40))
					{
						if (giveItemRandomly(qs.getPlayer(), npc, TEMPEST_SHARD, 5, 40, 1, true))
						{
							player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						
						npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.PRETTY_GOOD));
					}
					
					if (hasQuestItems(qs.getPlayer(), SECOND_CIRCLE_REQUEST_8C) && (getQuestItemsCount(qs.getPlayer(), TSUNAMI_SHARD) < 40))
					{
						if (giveItemRandomly(qs.getPlayer(), npc, TSUNAMI_SHARD, 5, 40, 1, true))
						{
							player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						
						npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.PRETTY_GOOD));
					}
					
					if (hasQuestItems(qs.getPlayer(), SECOND_CIRCLE_REQUEST_10C) && (getQuestItemsCount(qs.getPlayer(), HAMADRYAD_SHARD) < 40))
					{
						if (giveItemRandomly(qs.getPlayer(), npc, HAMADRYAD_SHARD, 5, 40, 1, true))
						{
							player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						
						npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.PRETTY_GOOD));
					}
					
					if (hasQuestItems(qs.getPlayer(), SECOND_CIRCLE_REQUEST_3B) && (getQuestItemsCount(qs.getPlayer(), NARCISSUSS_SOULSTONE) < 40))
					{
						if (giveItemRandomly(qs.getPlayer(), npc, NARCISSUSS_SOULSTONE, 5, 40, 1, true))
						{
							player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						
						npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.PRETTY_GOOD));
					}
					
					if (hasQuestItems(qs.getPlayer(), SECOND_CIRCLE_REQUEST_5C) && (getQuestItemsCount(qs.getPlayer(), COIN_OF_OLD_EMPIRE) < 20))
					{
						if (giveItemRandomly(qs.getPlayer(), npc, COIN_OF_OLD_EMPIRE, 3, 20, 1, true))
						{
							player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						
						npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.PRETTY_GOOD));
					}
					break;
				}
				case GOK_MAGOK:
				{
					if (hasQuestItems(qs.getPlayer(), FIRST_CIRCLE_REQUEST_2A) && !hasQuestItems(qs.getPlayer(), TITANS_TABLET) && (getRandom(2) == 0))
					{
						addSpawn(BLACK_LEGION_STORMTROOPER, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
						addSpawn(BLACK_LEGION_STORMTROOPER, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
						npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.WE_LL_TAKE_THE_PROPERTY_OF_THE_ANCIENT_EMPIRE));
					}
					break;
				}
				case HATAR_CHIEFTAIN_KUBEL:
				{
					if (hasQuestItems(qs.getPlayer(), SECOND_CIRCLE_REQUEST_2A) && !hasQuestItems(qs.getPlayer(), BUST_OF_TRAVIS) && (getRandom(2) == 0))
					{
						addSpawn(BLACK_LEGION_STORMTROOPER, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
						addSpawn(BLACK_LEGION_STORMTROOPER, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
						npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.WE_LL_TAKE_THE_PROPERTY_OF_THE_ANCIENT_EMPIRE));
					}
					break;
				}
				case KARUL_CHIEF_OROOTO:
				{
					if (hasQuestItems(qs.getPlayer(), FIRST_CIRCLE_REQUEST_3A) && !hasQuestItems(qs.getPlayer(), BOOK_OF_SHUNAIMAN) && (getRandom(2) == 0))
					{
						addSpawn(BLACK_LEGION_STORMTROOPER, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
						addSpawn(BLACK_LEGION_STORMTROOPER, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
						npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.WE_LL_TAKE_THE_PROPERTY_OF_THE_ANCIENT_EMPIRE));
					}
					break;
				}
				case LETO_LIZARDMAN_ARCHER:
				case LETO_LIZARDMAN_SOLDIER:
				case HARIT_LIZARDMAN_GRUNT:
				case HARIT_LIZARDMAN_ARCHER:
				case HARIT_LIZARDMAN_WARRIOR:
				{
					evolveBloodCrystal(qs.getPlayer());
					break;
				}
			}
		}
	}
	
	private string reward(Player player, QuestState qs, int[][] rewards)
	{
		for (int i = rewards.Length - 1; i >= 0; i--)
		{
			int[] reward = rewards[i];
			if (hasQuestItems(player, reward[0]))
			{
				if (getQuestItemsCount(player, reward[1]) >= reward[2])
				{
					giveItems(player, LAUREL_LEAF_PIN, 1);
					giveAdena(player, reward[3], true);
					player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
					qs.setMemoState(0);
					takeItems(player, reward[0], -1);
					if (reward[1] == GIANT_MONSTER_EYE_MEAT)
					{
						takeItems(player, reward[1], reward[2]);
					}
					else
					{
						takeItems(player, reward[1], -1);
					}
					
					return (hasQuestItems(player, FIRST_CIRCLE_HUNTER_LICENSE) ? "tor_q0335_06a.html" : "tor_q0335_06b.html");
				}
				
				return "tor_q0335_05.html";
			}
		}
		
		return null;
	}
	
	private string getHtml(Player player, string htmlName, int i0, int i1, int i2, int i3, int i4)
	{
		string html = getHtm(player, htmlName);
		html = html.Replace("<?reply1?>", LINKS[i0]);
		html = html.Replace("<?reply2?>", LINKS[i1]);
		html = html.Replace("<?reply3?>", LINKS[i2]);
		html = html.Replace("<?reply4?>", LINKS[i3]);
		html = html.Replace("<?reply5?>", LINKS[i4]);
		return html;
	}
	
	private void evolveBloodCrystal(Player player)
	{
		Item weapon = player.getActiveWeaponInstance();
		if ((weapon != null) && (weapon.getId() == CYBELLINS_DAGGER) && (hasQuestItems(player, FIRST_CIRCLE_HUNTER_LICENSE) || hasQuestItems(player, SECOND_CIRCLE_HUNTER_LICENSE)))
		{
			if (getRandom(100) < 60)
			{
				if (hasQuestItems(player, CYBELLINS_REQUEST))
				{
					if (hasQuestItems(player, BLOOD_CRYSTAL_PURITY_1))
					{
						giveItems(player, BLOOD_CRYSTAL_PURITY_2, 1);
						takeItems(player, BLOOD_CRYSTAL_PURITY_1, -1);
					}
					else if (hasQuestItems(player, BLOOD_CRYSTAL_PURITY_2))
					{
						giveItems(player, BLOOD_CRYSTAL_PURITY_3, 1);
						takeItems(player, BLOOD_CRYSTAL_PURITY_2, -1);
					}
					else if (hasQuestItems(player, BLOOD_CRYSTAL_PURITY_3))
					{
						giveItems(player, BLOOD_CRYSTAL_PURITY_4, 1);
						takeItems(player, BLOOD_CRYSTAL_PURITY_3, -1);
					}
					else if (hasQuestItems(player, BLOOD_CRYSTAL_PURITY_4))
					{
						giveItems(player, BLOOD_CRYSTAL_PURITY_5, 1);
						takeItems(player, BLOOD_CRYSTAL_PURITY_4, -1);
					}
					else if (hasQuestItems(player, BLOOD_CRYSTAL_PURITY_5))
					{
						giveItems(player, BLOOD_CRYSTAL_PURITY_6, 1);
						takeItems(player, BLOOD_CRYSTAL_PURITY_5, -1);
					}
					else if (hasQuestItems(player, BLOOD_CRYSTAL_PURITY_6))
					{
						giveItems(player, BLOOD_CRYSTAL_PURITY_7, 1);
						player.Sounds.Add("ITEMSOUND_QUEST_JACKPOT");
						takeItems(player, BLOOD_CRYSTAL_PURITY_6, -1);
					}
					else if (hasQuestItems(player, BLOOD_CRYSTAL_PURITY_7))
					{
						giveItems(player, BLOOD_CRYSTAL_PURITY_8, 1);
						player.Sounds.Add("ITEMSOUND_QUEST_JACKPOT");
						takeItems(player, BLOOD_CRYSTAL_PURITY_7, -1);
					}
					else if (hasQuestItems(player, BLOOD_CRYSTAL_PURITY_8))
					{
						giveItems(player, BLOOD_CRYSTAL_PURITY_9, 1);
						player.Sounds.Add("ITEMSOUND_QUEST_JACKPOT");
						takeItems(player, BLOOD_CRYSTAL_PURITY_8, -1);
					}
					else if (hasQuestItems(player, BLOOD_CRYSTAL_PURITY_9))
					{
						giveItems(player, BLOOD_CRYSTAL_PURITY_10, 1);
						player.Sounds.Add("ITEMSOUND_QUEST_JACKPOT");
						takeItems(player, BLOOD_CRYSTAL_PURITY_9, -1);
					}
				}
			}
			else if (hasQuestItems(player, CYBELLINS_REQUEST) && (hasQuestItems(player, BLOOD_CRYSTAL_PURITY_1) || hasQuestItems(player, BLOOD_CRYSTAL_PURITY_2) || hasQuestItems(player, BLOOD_CRYSTAL_PURITY_3) || hasQuestItems(player, BLOOD_CRYSTAL_PURITY_4) || hasQuestItems(player, BLOOD_CRYSTAL_PURITY_5) || hasQuestItems(player, BLOOD_CRYSTAL_PURITY_6) || hasQuestItems(player, BLOOD_CRYSTAL_PURITY_7) || hasQuestItems(player, BLOOD_CRYSTAL_PURITY_8) || hasQuestItems(player, BLOOD_CRYSTAL_PURITY_9)))
			{
				takeItems(player, -1, BLOOD_CRYSTAL_PURITY_1, BLOOD_CRYSTAL_PURITY_2, BLOOD_CRYSTAL_PURITY_3, BLOOD_CRYSTAL_PURITY_4, BLOOD_CRYSTAL_PURITY_5, BLOOD_CRYSTAL_PURITY_6, BLOOD_CRYSTAL_PURITY_7, BLOOD_CRYSTAL_PURITY_8, BLOOD_CRYSTAL_PURITY_9);
				giveItems(player, BROKEN_BLOOD_CRYSTAL, 1);
			}
		}
	}
}
