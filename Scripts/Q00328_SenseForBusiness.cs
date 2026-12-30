#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00328_SenseForBusiness : Quest
{
	
	private const int SARIEN = 30436;
	private static readonly Dictionary<int, int[]> MONSTER_EYES = new();
	private static readonly Dictionary<int,int> MONSTER_BASILISKS = new();
	
	static Q00328_SenseForBusiness()
 {
		MONSTER_EYES.Add(20055, new int[] { 59, 60 });
		MONSTER_EYES.Add(20059, new int[] { 61, 62 });
		MONSTER_EYES.Add(20067, new int[] { 72, 74 });
		MONSTER_EYES.Add(20068, new int[] { 78, 79 });
		MONSTER_BASILISKS.Add(20070, 60);
		MONSTER_BASILISKS.Add(20072, 63);
	}
	
	
	
	private const int MONSTER_EYE_CARCASS = 1347;
	private const int MONSTER_EYE_LENS = 1366;
	private const int BASILISK_GIZZARD = 1348;
	
	
	private const int MONSTER_EYE_CARCASS_ADENA = 25;
	private const int MONSTER_EYE_LENS_ADENA = 1000;
	private const int BASILISK_GIZZARD_ADENA = 60;
	private const int BONUS = 618;
	private const int BONUS_COUNT = 10;
	private const int MIN_LEVEL = 21;
	
	public Q00328_SenseForBusiness()
	{
		Id=328;
		addStartNpc(SARIEN);
		addTalkId(SARIEN);
		addKillId(MONSTER_EYES.Keys.ToArray());
		addKillId(MONSTER_BASILISKS.Keys.ToArray());
		registerQuestItems(MONSTER_EYE_CARCASS, MONSTER_EYE_LENS, BASILISK_GIZZARD);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("trader_salient_q0328_03.htm") && qs.isCreated())
		{
			qs.startQuest();
			return evt;
		}
		
		if (evt.Equals("trader_salient_q0328_06.html"))
		{
			qs.exitQuest(true, true);
			return evt;
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			return player.getLevel() < MIN_LEVEL ? "trader_salient_q0328_01.htm" : "trader_salient_q0328_02.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		long carcass = getQuestItemsCount(player, MONSTER_EYE_CARCASS);
		long lens = getQuestItemsCount(player, MONSTER_EYE_LENS);
		long gizzards = getQuestItemsCount(player, BASILISK_GIZZARD);
		long total = carcass + lens + gizzards;
		if (total == 0)
		{
			return "trader_salient_q0328_04.html";
		}
		
		giveAdena(player, ((carcass * MONSTER_EYE_CARCASS_ADENA) + (lens * MONSTER_EYE_LENS_ADENA) + (gizzards * BASILISK_GIZZARD_ADENA) + ((total >= BONUS_COUNT) ? BONUS : 0)), true);
		takeItems(player, -1, MONSTER_EYE_CARCASS, MONSTER_EYE_LENS, BASILISK_GIZZARD);
		return "trader_salient_q0328_05.html";
	}
	
	
	public override void onKill(Npc npc, Player player, bool isPet)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isStarted() || !LocationUtil.checkIfInRange(1500, npc, player, false))
		{
			return;
		}
		
		int npcId = npc.getId();
		int chance = getRandom(100);
		if (MONSTER_EYES.TryGetValue(npcId,out var eyeChances))
		{
			if (chance < eyeChances[0])
			{
				giveItems(player, MONSTER_EYE_CARCASS, 1);
				player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			}
			else if (chance < eyeChances[1])
			{
				giveItems(player, MONSTER_EYE_LENS, 1);
				player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			}
			return;
		}
		
		if (MONSTER_BASILISKS.TryGetValue(npcId,out var gizzardChance) && (chance < gizzardChance))
		{
			giveItems(player, BASILISK_GIZZARD, 1);
			player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
