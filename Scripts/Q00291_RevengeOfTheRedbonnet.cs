#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00291_RevengeOfTheRedbonnet : Quest
{
	
	private const int MARYSE_REDBONNET = 30553;
	
	
	private static readonly ItemHolder BLACK_WOLF_PELT = new ItemHolder(1482, 40);
	
	
	private const int BLACK_WOLF = 20317;
	
	
	private const int SCROLL_OF_ESCAPE = 736;
	private const int GRANDMAS_PEARL = 1502;
	private const int GRANDMAS_MIRROR = 1503;
	private const int GRANDMAS_NECKLACE = 1504;
	private const int GRANDMAS_HAIRPIN = 1505;
	
	
	private const int MIN_LEVEL = 4;
	
	public Q00291_RevengeOfTheRedbonnet()
	{
		Id=291;
		addStartNpc(MARYSE_REDBONNET);
		addTalkId(MARYSE_REDBONNET);
		addKillId(BLACK_WOLF);
		registerQuestItems(BLACK_WOLF_PELT.getId());
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !evt.Equals("30553-03.htm"))
		{
			return null;
		}
		
		
		if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
		{
			return null;
		}
		
		qs.startQuest();
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			return (player.getLevel() >= MIN_LEVEL) ? "30553-02.htm" : "30553-01.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		if (!qs.isCond(2) || !hasItem(player, BLACK_WOLF_PELT))
		{
			return "30553-04.html";
		}
		
		takeItem(player, BLACK_WOLF_PELT);
		int chance = getRandom(100);
		if (chance <= 2)
		{
			giveItems(player, GRANDMAS_PEARL, 1);
		}
		else if (chance <= 20)
		{
			giveItems(player, GRANDMAS_MIRROR, 1);
		}
		else if (chance <= 45)
		{
			giveItems(player, GRANDMAS_NECKLACE, 1);
		}
		else
		{
			giveItems(player, GRANDMAS_HAIRPIN, 1);
			giveItems(player, SCROLL_OF_ESCAPE, 1);
		}
		
		qs.exitQuest(true, true);
		return "30553-05.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getQuestState(killer, false);
		if ((qs != null) && qs.isCond(1) && LocationUtil.checkIfInRange(1500, npc, killer, true) && giveItemRandomly(killer, npc, BLACK_WOLF_PELT.getId(), 1, BLACK_WOLF_PELT.getCount(), 1, true))
		{
			qs.setCond(2);
		}
	}
}
