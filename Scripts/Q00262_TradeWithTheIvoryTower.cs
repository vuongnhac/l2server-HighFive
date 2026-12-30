#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00262_TradeWithTheIvoryTower : Quest
{
	
	private const int VOLLODOS = 30137;
	
	
	private const int SPORE_SAC = 707;
	
	
	private const int MIN_LEVEL = 8;
	private const int REQUIRED_ITEM_COUNT = 10;
	
	
	private static readonly Dictionary<int,int> MOBS_SAC = new();
	static Q00262_TradeWithTheIvoryTower()
 {
		MOBS_SAC.Add(20007, 3); 
		MOBS_SAC.Add(20400, 4); 
	}
	
	public Q00262_TradeWithTheIvoryTower()
	{
		Id=262;
		addStartNpc(VOLLODOS);
		addTalkId(VOLLODOS);
		addKillId(MOBS_SAC.Keys.ToArray());
		registerQuestItems(SPORE_SAC);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !evt.equalsIgnoreCase("30137-03.htm") || !qs.isCreated() || (player.getLevel() < MIN_LEVEL))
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
			return (player.getLevel() >= MIN_LEVEL) ? "30137-02.htm" : "30137-01.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		
		if (getQuestItemsCount(player, SPORE_SAC) < REQUIRED_ITEM_COUNT)
		{
			return "30137-04.html";
		}
		
		giveAdena(player, 3000, true);
		qs.exitQuest(true, true);
		return "30137-05.html";
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		if (getRandom(10) >= MOBS_SAC[npc.getId()])
		{
			return;
		}
		
		
		QuestState qs = getRandomPartyMemberState(player, 1, 1, npc);
		if (qs == null)
		{
			return;
		}
		
		Player member = qs.getPlayer();
		giveItems(member, SPORE_SAC, 1);
		if (getQuestItemsCount(member, SPORE_SAC) >= REQUIRED_ITEM_COUNT)
		{
			qs.setCond(2, true);
		}
		else
		{
			member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
