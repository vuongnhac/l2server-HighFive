#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00130_PathToHellbound : Quest
{
	
	private const int CASIAN = 30612;
	private const int GALATE = 32292;
	
	
	private const int CASIANS_BLUE_CRYSTAL = 12823;
	
	
	private const int MIN_LEVEL = 78;
	
	public Q00130_PathToHellbound()
	{
		Id=130;
		addStartNpc(CASIAN);
		addTalkId(CASIAN, GALATE);
		registerQuestItems(CASIANS_BLUE_CRYSTAL);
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
			case "sage_kasian_q0130_04.htm":
			{
				htmltext = evt;
				break;
			}
			case "galate_q0130_02.html":
			{
				if (qs.isCond(1))
				{
					htmltext = evt;
				}
				break;
			}
			case "galate_q0130_06.html":
			{
				if (qs.isCond(3))
				{
					htmltext = evt;
				}
				break;
			}
			case "sage_kasian_q0130_05.html":
			{
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "sage_kasian_q0130_08.html":
			{
				if (qs.isCond(2))
				{
					giveItems(player, CASIANS_BLUE_CRYSTAL, 1);
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "galate_q0130_03.html":
			{
				if (qs.isCond(1))
				{
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "galate_q0130_07.html":
			{
				if (qs.isCond(3) && hasQuestItems(player, CASIANS_BLUE_CRYSTAL))
				{
					qs.exitQuest(false, true);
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
				if (npc.getId() == CASIAN)
				{
					if (!Scene.Hellbound.isLocked())
					{
						htmltext = (player.getLevel() >= MIN_LEVEL) ? "sage_kasian_q0130_01.htm" : "sage_kasian_q0130_02.html";
					}
					else
					{
						htmltext = "sage_kasian_q0130_03.html";
					}
				}
				break;
			}
			case Phase.STARTED:
			{
				int npcId = npc.getId();
				if (npcId == CASIAN)
				{
					switch (qs.getCond())
					{
						case 1:
						{
							htmltext = "sage_kasian_q0130_06.html";
							break;
						}
						case 2:
						{
							htmltext = "sage_kasian_q0130_07.html";
							break;
						}
						case 3:
						{
							htmltext = "sage_kasian_q0130_09.html";
							break;
						}
					}
				}
				else if (npcId == GALATE)
				{
					switch (qs.getCond())
					{
						case 1:
						{
							htmltext = "galate_q0130_01.html";
							break;
						}
						case 2:
						{
							htmltext = "galate_q0130_04.html";
							break;
						}
						case 3:
						{
							htmltext = "galate_q0130_05.html";
							break;
						}
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
}
