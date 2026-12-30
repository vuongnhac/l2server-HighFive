#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00028_ChestCaughtWithABaitOfIcyAir : Quest
{
	
	private const int OFULLE = 31572;
	private const int KIKI = 31442;
	
	
	private const int YELLOW_TREASURE_BOX = 6503;
	private const int KIKIS_LETTER = 7626;
	private const int ELVEN_RING = 881;
	
	public Q00028_ChestCaughtWithABaitOfIcyAir()
	{
		Id=28;
		addStartNpc(OFULLE);
		addTalkId(OFULLE, KIKI);
		registerQuestItems(KIKIS_LETTER);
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
			case "31572-04.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "31572-08.htm":
			{
				if (qs.isCond(1))
				{
					if (hasQuestItems(player, YELLOW_TREASURE_BOX))
					{
						giveItems(player, KIKIS_LETTER, 1);
						takeItems(player, YELLOW_TREASURE_BOX, 1);
						qs.setCond(2, true);
						htmltext = "31572-07.htm";
					}
					else
					{
						htmltext = "31572-08.htm";
					}
				}
				break;
			}
			case "31442-03.htm":
			{
				if (qs.isCond(2))
				{
					if (hasQuestItems(player, KIKIS_LETTER))
					{
						giveItems(player, ELVEN_RING, 1);
						qs.exitQuest(false, true);
						htmltext = "31442-02.htm";
					}
					else
					{
						htmltext = "31442-03.htm";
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
				if (npcId == OFULLE)
				{
					htmltext = "31572-02.htm";
					
					QuestState qs51 = player.getQuestState("Q00051_OFullesSpecialBait");
					if (qs51 != null)
					{
						htmltext = ((player.getLevel() >= 36) && qs51.isCompleted()) ? "31572-01.htm" : htmltext;
					}
				}
				break;
			}
			case Phase.STARTED:
			{
				if (npcId == OFULLE)
				{
					if (qs.isCond(1))
					{
						if (hasQuestItems(player, YELLOW_TREASURE_BOX))
						{
							htmltext = "31572-05.htm";
						}
						else
						{
							htmltext = "31572-06.htm";
						}
					}
					else if (qs.isCond(2))
					{
						htmltext = "31572-09.htm";
					}
				}
				else if (qs.isCond(2) && hasQuestItems(player, KIKIS_LETTER))
				{
					htmltext = "31442-01.htm";
				}
				break;
			}
		}
		
		return htmltext;
	}
}
