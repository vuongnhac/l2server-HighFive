#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00029_ChestCaughtWithABaitOfEarth : Quest
{
	
	private const int WILLIE = 31574;
	private const int ANABEL = 30909;
	
	
	private const int PURPLE_TREASURE_BOX = 6507;
	private const int SMALL_GLASS_BOX = 7627;
	private const int PLATED_LEATHER_GLOVES = 2455;
	
	public Q00029_ChestCaughtWithABaitOfEarth()
	{
		Id=29;
		addStartNpc(WILLIE);
		addTalkId(WILLIE, ANABEL);
		registerQuestItems(SMALL_GLASS_BOX);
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
			case "31574-04.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "31574-08.htm":
			{
				if (qs.isCond(1))
				{
					if (hasQuestItems(player, PURPLE_TREASURE_BOX))
					{
						giveItems(player, SMALL_GLASS_BOX, 1);
						takeItems(player, PURPLE_TREASURE_BOX, 1);
						qs.setCond(2, true);
						htmltext = "31574-07.htm";
					}
					else
					{
						htmltext = "31574-08.htm";
					}
				}
				break;
			}
			case "30909-03.htm":
			{
				if (qs.isCond(2))
				{
					if (hasQuestItems(player, SMALL_GLASS_BOX))
					{
						giveItems(player, PLATED_LEATHER_GLOVES, 1);
						qs.exitQuest(false, true);
						htmltext = "30909-02.htm";
					}
					else
					{
						htmltext = "30909-03.htm";
					}
				}
				break;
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
				if (npcId == WILLIE)
				{
					htmltext = "31574-02.htm";
					
					QuestState qs52 = player.getQuestState("Q00052_WilliesSpecialBait");
					if (qs52 != null)
					{
						htmltext = ((player.getLevel() >= 48) && qs52.isCompleted()) ? "31574-01.htm" : htmltext;
					}
				}
				break;
			}
			case Phase.STARTED:
			{
				if (npcId == WILLIE)
				{
					if (qs.isCond(1))
					{
						if (hasQuestItems(player, PURPLE_TREASURE_BOX))
						{
							htmltext = "31574-05.htm";
						}
						else
						{
							htmltext = "31574-06.htm";
						}
					}
					else if (qs.isCond(2))
					{
						htmltext = "31574-09.htm";
					}
				}
				else if (qs.isCond(2) && hasQuestItems(player, SMALL_GLASS_BOX))
				{
					htmltext = "30909-01.htm";
				}
				break;
			}
		}
		
		return htmltext;
	}
}
