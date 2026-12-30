#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00295_DreamingOfTheSkies : Quest
{
	
	private const int ARIN = 30536;
	
	
	private const int MAGICAL_WEAVER = 20153;
	
	
	private const int FLOATING_STONE = 1492;
	
	
	private const int RING_OF_FIREFLY = 1509;
	
	
	private const int MIN_LEVEL = 11;
	
	public Q00295_DreamingOfTheSkies()
	{
		Id=295;
		addStartNpc(ARIN);
		addTalkId(ARIN);
		addKillId(MAGICAL_WEAVER);
		registerQuestItems(FLOATING_STONE);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !evt.Equals("30536-03.htm"))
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
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		QuestState qs = getQuestState(talker, true);
		if (qs.isCreated())
		{
			return (talker.getLevel() >= MIN_LEVEL) ? "30536-02.htm" : "30536-01.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(talker);
		}
		
		if (!qs.isCond(2))
		{
			return "30536-04.html";
		}
		
		
		string htmltext;
		if (hasQuestItems(talker, RING_OF_FIREFLY))
		{
			giveAdena(talker, 2400, true);
			htmltext = "30536-06.html";
		}
		else
		{
			giveItems(talker, RING_OF_FIREFLY, 1);
			htmltext = "30536-05.html";
		}
		
		addExpAndSp(talker, 0, 500);
		takeItems(talker, FLOATING_STONE, -1);
		qs.exitQuest(true, true);
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs != null) && qs.isCond(1) && LocationUtil.checkIfInRange(1500, npc, killer, true) && giveItemRandomly(killer, npc, FLOATING_STONE, (getRandom(100) > 25) ? 1 : 2, 50, 1, true))
		{
			qs.setCond(2);
		}
	}
}
