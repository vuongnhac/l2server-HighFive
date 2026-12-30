#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00131_BirdInACage : Quest
{
	
	private const int KANIS = 32264;
	private const int PARME = 32271;
	
	
	private const int ECHO_CRYSTAL_OF_FREE_THOUGHT = 9783;
	private const int PARMES_LETTER = 9784;
	private const int FIRE_STONE = 9546;
	
	
	private static readonly Location INSTANCE_EXIT = new Location(143281, 148843, -12004);
	
	
	private const int MIN_LEVEL = 78;
	
	public Q00131_BirdInACage()
	{
		Id=131;
		addStartNpc(KANIS);
		addTalkId(KANIS, PARME);
		registerQuestItems(ECHO_CRYSTAL_OF_FREE_THOUGHT, PARMES_LETTER);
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
			case "priest_kanis_q0131_04.html":
			{
				if (player.getLevel() >= MIN_LEVEL)
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "priest_kanis_q0131_06.html":
			{
				if (qs.isCond(1))
				{
					htmltext = evt;
				}
				break;
			}
			case "priest_kanis_q0131_07.html":
			{
				if (qs.isCond(1))
				{
					qs.setCond(2);
					htmltext = evt;
				}
				break;
			}
			case "priest_kanis_q0131_09.html":
			case "priest_kanis_q0131_10.html":
			case "priest_kanis_q0131_11.html":
			{
				if (qs.isCond(2))
				{
					htmltext = evt;
				}
				break;
			}
			case "priest_kanis_q0131_12.html":
			{
				if (qs.isCond(2))
				{
					giveItems(player, ECHO_CRYSTAL_OF_FREE_THOUGHT, 1);
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "priest_kanis_q0131_14.html":
			case "priest_kanis_q0131_15.html":
			{
				if (qs.isCond(3))
				{
					htmltext = evt;
				}
				break;
			}
			case "priest_kanis_q0131_17.html":
			{
				if (qs.isCond(4) && hasQuestItems(player, PARMES_LETTER))
				{
					takeItems(player, PARMES_LETTER, -1);
					qs.setCond(5);
					htmltext = evt;
				}
				break;
			}
			case "priest_kanis_q0131_19.html":
			{
				if (qs.isCond(5) && hasQuestItems(player, ECHO_CRYSTAL_OF_FREE_THOUGHT))
				{
					addExpAndSp(player, 250677, 25019);
					giveItems(player, FIRE_STONE + getRandom(4), 4);
					qs.exitQuest(false, true);
					htmltext = evt;
				}
				break;
			}
			case "parme_131y_q0131_03.html":
			{
				if (qs.isCond(3))
				{
					htmltext = evt;
				}
				break;
			}
			case "parme_131y_q0131_04.html":
			{
				if (qs.isCond(3))
				{
					giveItems(player, PARMES_LETTER, 1);
					qs.setCond(4, true);
					player.setInstanceById(0);
					player.teleToLocation(INSTANCE_EXIT, true);
					htmltext = evt;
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
		switch (qs.getState())
		{
			case Phase.COMPLETED:
			{
				htmltext = getAlreadyCompletedMsg(player);
				break;
			}
			case Phase.CREATED:
			{
				if (npc.getId() == KANIS)
				{
					htmltext = (player.getLevel() >= MIN_LEVEL) ? "priest_kanis_q0131_01.htm" : "priest_kanis_q0131_02.html";
				}
				break;
			}
			case Phase.STARTED:
			{
				int npcId = npc.getId();
				if (npcId == KANIS)
				{
					switch (qs.getCond())
					{
						case 1:
						{
							htmltext = "priest_kanis_q0131_05.html";
							break;
						}
						case 2:
						{
							htmltext = "priest_kanis_q0131_08.html";
							break;
						}
						case 3:
						{
							htmltext = "priest_kanis_q0131_13.html";
							break;
						}
						case 4:
						{
							htmltext = "priest_kanis_q0131_16.html";
							break;
						}
						case 5:
						{
							htmltext = "priest_kanis_q0131_18.html";
							break;
						}
					}
				}
				else if (npcId == PARME)
				{
					if (qs.getCond() < 3)
					{
						htmltext = "parme_131y_q0131_01.html";
					}
					else if (qs.isCond(3))
					{
						htmltext = "parme_131y_q0131_02.html";
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
}
