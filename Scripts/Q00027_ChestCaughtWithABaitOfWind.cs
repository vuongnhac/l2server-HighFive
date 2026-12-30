#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00027_ChestCaughtWithABaitOfWind : Quest
{
	
	private const int LANOSCO = 31570;
	private const int SHALING = 31434;
	
	
	private const int BLUE_TREASURE_BOX = 6500;
	private const int STRANGE_BLUESPRINT = 7625;
	private const int BLACK_PEARL_RING = 880;
	
	public Q00027_ChestCaughtWithABaitOfWind()
	{
		Id=27;
		addStartNpc(LANOSCO);
		addTalkId(LANOSCO, SHALING);
		registerQuestItems(STRANGE_BLUESPRINT);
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
			case "31570-03.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "31570-05.htm":
			{
				if (qs.isCond(1))
				{
					if (hasQuestItems(player, BLUE_TREASURE_BOX))
					{
						htmltext = "31570-06.htm";
						qs.setCond(2, true);
						giveItems(player, STRANGE_BLUESPRINT, 1);
						takeItems(player, BLUE_TREASURE_BOX, 1);
					}
					else
					{
						htmltext = "31570-08.htm";
					}
				}
				break;
			}
			case "31434-02.htm":
			{
				if (qs.isCond(2))
				{
					if (hasQuestItems(player, STRANGE_BLUESPRINT))
					{
						giveItems(player, BLACK_PEARL_RING, 1);
						qs.exitQuest(false, true);
						htmltext = "31434-01.htm";
					}
					else
					{
						htmltext = "31434-02.htm";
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
				if (npcId == LANOSCO)
				{
					htmltext = "31570-02.htm";
					
					QuestState qs50 = player.getQuestState("Q00050_LanoscosSpecialBait");
					if (qs50 != null)
					{
						htmltext = ((player.getLevel() >= 27) && qs50.isCompleted()) ? "31570-01.htm" : htmltext;
					}
				}
				break;
			}
			case Phase.STARTED:
			{
				if (npcId == LANOSCO)
				{
					if (qs.isCond(1))
					{
						if (hasQuestItems(player, BLUE_TREASURE_BOX))
						{
							htmltext = "31570-04.htm";
						}
						else
						{
							htmltext = "31570-05.htm";
						}
					}
					else
					{
						htmltext = "31570-07.htm";
					}
				}
				else if (qs.isCond(2) && hasQuestItems(player, STRANGE_BLUESPRINT))
				{
					htmltext = "31434-00.htm";
				}
			    break;
			}
		}
		
		return htmltext;
	}
}
