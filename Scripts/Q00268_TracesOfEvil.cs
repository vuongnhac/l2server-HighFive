#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00268_TracesOfEvil : Quest
{
	
	private const int KUNAI = 30559;
	
	
	private const int CONTAMINATED_KASHA_SPIDER_VENOM = 10869;
	
	
	private static readonly int[] MONSTERS =
	{
		20474, 
		20476, 
		20478, 
	};
	
	
	private const int MIN_LEVEL = 15;
	private const int REQUIRED_VENOM = 30;
	
	public Q00268_TracesOfEvil()
	{
		Id=268;
		addStartNpc(KUNAI);
		addTalkId(KUNAI);
		addKillId(MONSTERS);
		registerQuestItems(CONTAMINATED_KASHA_SPIDER_VENOM);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !evt.equalsIgnoreCase("30559-03.htm") || !qs.isCreated() || (player.getLevel() < MIN_LEVEL))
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
			return (player.getLevel() >= MIN_LEVEL) ? "30559-02.htm" : "30559-01.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		if (qs.isCond(1))
		{
			return hasQuestItems(player, CONTAMINATED_KASHA_SPIDER_VENOM) ? "30559-05.html" : "30559-04.html";
		}
		
		if (getQuestItemsCount(player, CONTAMINATED_KASHA_SPIDER_VENOM) < REQUIRED_VENOM)
		{
			return getNoQuestMsg(player);
		}
		
		giveAdena(player, 2474, true);
		addExpAndSp(player, 8738, 409);
		qs.exitQuest(true, true);
		return "30559-06.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(killer, 1, 1, npc);
		if (qs == null)
		{
			return;
		}
		
		Player member = qs.getPlayer();
		giveItems(member, CONTAMINATED_KASHA_SPIDER_VENOM, 1);
		if (getQuestItemsCount(member, CONTAMINATED_KASHA_SPIDER_VENOM) >= REQUIRED_VENOM)
		{
			qs.setCond(2, true);
		}
		else
		{
			member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
