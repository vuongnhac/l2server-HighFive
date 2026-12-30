#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00014_WhereaboutsOfTheArchaeologist : Quest
{
	
	private const int LIESEL = 31263;
	private const int GHOST_OF_ADVENTURER = 31538;
	
	
	private const int LETTER = 7253;
	
	public Q00014_WhereaboutsOfTheArchaeologist()
	{
		Id=14;
		addStartNpc(LIESEL);
		addTalkId(LIESEL, GHOST_OF_ADVENTURER);
		registerQuestItems(LETTER);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = evt;
		
		if (evt.Equals("31263-02.html"))
		{
			if (!qs.isCreated() || (player.getLevel() < 74))
			{
				return null;
			}
			
			qs.startQuest();
			giveItems(player, LETTER, 1);
		}
		else if (evt.Equals("31538-01.html"))
		{
			if (qs.isCond(1) && hasQuestItems(player, LETTER))
			{
				giveAdena(player, 136928, true);
				addExpAndSp(player, 325881, 32524);
				qs.exitQuest(false, true);
			}
			else
			{
				htmltext = "31538-02.html";
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		int npcId = npc.getId();
		
		switch (qs.getState())
		{
			case Phase.COMPLETED:
			{
				htmltext = getAlreadyCompletedMsg(player);
				break;
			}
			case Phase.CREATED:
			{
				if (npcId == LIESEL)
				{
					htmltext = (player.getLevel() < 74) ? "31263-01.html" : "31263-00.htm";
				}
				break;
			}
			case Phase.STARTED:
			{
				if (qs.isCond(1))
				{
					if (npcId == LIESEL)
					{
						htmltext = "31263-02.html";
					}
					else if ((npcId == GHOST_OF_ADVENTURER) && hasQuestItems(player, LETTER))
					{
						htmltext = "31538-00.html";
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
}
