#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00277_GatekeepersOffering : Quest
{
	
	private const int TAMIL = 30576;
	
	
	private const int GREYSTONE_GOLEM = 20333;
	
	
	private const int STARSTONE = 1572;
	private const int GATEKEEPER_CHARM = 1658;
	
	
	private const int MIN_LEVEL = 15;
	private const int STARSTONE_COUNT = 20;
	
	public Q00277_GatekeepersOffering()
	{
		Id=277;
		addStartNpc(TAMIL);
		addTalkId(TAMIL);
		addKillId(GREYSTONE_GOLEM);
		registerQuestItems(STARSTONE);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		if (!evt.equalsIgnoreCase("30576-03.htm"))
		{
			return null;
		}
		
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCreated())
		{
			return null;
		}
		
		
		if (player.getLevel() < MIN_LEVEL)
		{
			return "30576-01.htm";
		}
		
		qs.startQuest();
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			return "30576-02.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		
		if (getQuestItemsCount(player, STARSTONE) < STARSTONE_COUNT)
		{
			return "30576-04.html";
		}
		
		giveItems(player, GATEKEEPER_CHARM, 2);
		qs.exitQuest(true, true);
		return "30576-05.html";
	}
	
	
	public override bool checkPartyMember(QuestState qs, Npc npc)
	{
		
		return getQuestItemsCount(qs.getPlayer(), STARSTONE) < STARSTONE_COUNT;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		if (getRandom(2) != 0)
		{
			return;
		}
		
		
		QuestState qs = getRandomPartyMemberState(killer, -1, 1, npc);
		if (qs == null)
		{
			return;
		}
		
		Player member = qs.getPlayer();
		giveItems(member, STARSTONE, 1);
		if (getQuestItemsCount(member, STARSTONE) >= STARSTONE_COUNT)
		{
			qs.setCond(2, true);
		}
		else
		{
			member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
