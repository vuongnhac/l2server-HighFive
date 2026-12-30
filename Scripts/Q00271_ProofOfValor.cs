#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00271_ProofOfValor : Quest
{
	
	private const int RUKAIN = 30577;
	
	
	private const int KASHA_WOLF_FANG = 1473;
	
	
	private const int KASHA_WOLF = 20475;
	
	
	private const int HEALING_POTION = 1061;
	private const int NECKLACE_OF_COURAGE = 1506;
	private const int NECKLACE_OF_VALOR = 1507;
	
	
	private const int MIN_LEVEL = 4;
	private const int REQUIRED_FANGS = 50;
	
	public Q00271_ProofOfValor()
	{
		Id=271;
		addStartNpc(RUKAIN);
		addTalkId(RUKAIN);
		addKillId(KASHA_WOLF);
		registerQuestItems(KASHA_WOLF_FANG);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !evt.equalsIgnoreCase("30577-04.htm") || !qs.isCreated() || (player.getRace() != Race.ORC) || (player.getLevel() < MIN_LEVEL))
		{
			return null;
		}
		
		qs.startQuest();
		return hasAtLeastOneQuestItem(player, NECKLACE_OF_VALOR, NECKLACE_OF_COURAGE) ? "30577-08.html" : evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			if (player.getRace() != Race.ORC)
			{
				return "30577-01.htm";
			}
			
			if (player.getLevel() < MIN_LEVEL)
			{
				return "30577-02.htm";
			}
			
			return hasAtLeastOneQuestItem(player, NECKLACE_OF_VALOR, NECKLACE_OF_COURAGE) ? "30577-07.htm" : "30577-03.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		
		if (getQuestItemsCount(player, KASHA_WOLF_FANG) < REQUIRED_FANGS)
		{
			return "30577-05.html";
		}
		
		if (getRandom(100) <= 13)
		{
			rewardItems(player, NECKLACE_OF_VALOR, 1);
			giveItems(player, HEALING_POTION, 10);
		}
		else
		{
			rewardItems(player, NECKLACE_OF_COURAGE, 1);
		}
		
		takeItems(player, KASHA_WOLF_FANG, -1);
		qs.exitQuest(true, true);
		return "30577-06.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(killer, 1, 1, npc);
		if (qs == null)
		{
			return;
		}
		
		Player member = qs.getPlayer();
		long count = getQuestItemsCount(member, KASHA_WOLF_FANG);
		int amount = ((count < (REQUIRED_FANGS - 1)) && (getRandom(100) <= 25)) ? 2 : 1;
		giveItems(member, KASHA_WOLF_FANG, amount);
		if ((count + amount) >= REQUIRED_FANGS)
		{
			qs.setCond(2, true);
		}
		else
		{
			member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
