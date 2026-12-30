#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00431_WeddingMarch : Quest
{
	
	private const int KANTABILON = 31042;
	
	
	private static readonly int[] MOBS =
	{
		20786, 
		20787, 
	};
	
	
	private const int SILVER_CRYSTAL = 7540;
	private const int WEDDING_ECHO_CRYSTAL = 7062;
	
	
	private const int MIN_LEVEL = 38;
	private const int CRYSTAL_COUNT = 50;
	
	public Q00431_WeddingMarch()
	{
		Id=431;
		addStartNpc(KANTABILON);
		addTalkId(KANTABILON);
		addKillId(MOBS);
		registerQuestItems(SILVER_CRYSTAL);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = null;
		if (evt.equalsIgnoreCase("muzyk_q0431_0104.htm"))
		{
			qs.startQuest();
			htmltext = evt;
		}
		else if (evt.equalsIgnoreCase("muzyk_q0431_0201.html"))
		{
			if (getQuestItemsCount(player, SILVER_CRYSTAL) < CRYSTAL_COUNT)
			{
				return "muzyk_q0431_0202.html";
			}
			
			giveItems(player, WEDDING_ECHO_CRYSTAL, 25);
			qs.exitQuest(true, true);
			htmltext = evt;
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				htmltext = (player.getLevel() >= MIN_LEVEL) ? "muzyk_q0431_0101.htm" : "muzyk_q0431_0103.htm";
				break;
			}
			case Phase.STARTED:
			{
				htmltext = qs.isCond(1) ? "muzyk_q0431_0106.html" : "muzyk_q0431_0105.html";
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		Player member = getRandomPartyMember(player, 1);
		if ((member != null) && getRandomBoolean())
		{
			giveItems(member, SILVER_CRYSTAL, 1);
			if (getQuestItemsCount(member, SILVER_CRYSTAL) >= CRYSTAL_COUNT)
			{
				getQuestState(member, false).setCond(2, true);
			}
			else
			{
				member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			}
		}
	}
}
