#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00061_LawEnforcement : Quest
{
	
	private const int LIANE = 32222;
	private const int KEKROPUS = 32138;
	private const int EINDBURGH = 32469;
	
	
	private const int MIN_LEVEL = 76;
	
	public Q00061_LawEnforcement()
	{
		Id=61;
		addStartNpc(LIANE);
		addTalkId(LIANE, KEKROPUS, EINDBURGH);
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
			case "32222-02.htm":
			{
				htmltext = evt;
				break;
			}
			case "32222-03.htm":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL) && (player.getPlayerClass() == PlayerClass.INSPECTOR))
				{
					qs.setMemoState(1);
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "32138-01.html":
			case "32138-02.html":
			{
				if (qs.isMemoState(1))
				{
					htmltext = evt;
				}
				break;
			}
			case "32138-03.html":
			{
				if (qs.isMemoState(1))
				{
					qs.setMemoState(2);
					htmltext = evt;
				}
				break;
			}
			case "32138-04.html":
			case "32138-05.html":
			case "32138-06.html":
			case "32138-07.html":
			{
				if (qs.isMemoState(2) || qs.isMemoState(3))
				{
					htmltext = evt;
				}
				break;
			}
			case "32138-08.html":
			{
				if (qs.isMemoState(2) || qs.isMemoState(3))
				{
					qs.setMemoState(4);
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "32138-09.html":
			{
				if (qs.isMemoState(1))
				{
					qs.setMemoState(3);
					htmltext = evt;
				}
				break;
			}
			case "32469-02.html":
			{
				if (qs.isMemoState(4))
				{
					qs.setMemoState(5);
					htmltext = evt;
				}
				break;
			}
			case "32469-03.html":
			case "32469-04.html":
			case "32469-05.html":
			case "32469-06.html":
			case "32469-07.html":
			{
				if (qs.isMemoState(5))
				{
					htmltext = evt;
				}
				break;
			}
			case "32469-08.html":
			case "32469-09.html":
			{
				if (qs.isMemoState(5) && (player.getPlayerClass() == PlayerClass.INSPECTOR))
				{
					player.setPlayerClass(136);
					
					
					
					giveAdena(player, 26000, true);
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
		int npcId = npc.getId();
		string htmltext = getNoQuestMsg(player);
		if (qs.isCompleted() && (npcId == LIANE))
		{
			htmltext = getAlreadyCompletedMsg(player);
		}
		else if (qs.isCreated())
		{
			if (player.getLevel() < MIN_LEVEL)
			{
				htmltext = "32222-05.htm";
			}
			else if (player.getPlayerClass() == PlayerClass.INSPECTOR)
			{
				return getHtm(player, "32222-01.htm").Replace("%name%", player.getName());
			}
			else
			{
				htmltext = "32222-04.htm";
			}
		}
		else if (qs.isStarted())
		{
			switch (npcId)
			{
				case LIANE:
				{
					if (qs.isMemoState(1))
					{
						htmltext = "32222-06.html";
					}
					break;
				}
				case KEKROPUS:
				{
					switch (qs.getMemoState())
					{
						case 1:
						{
							htmltext = "32138-01.html";
							break;
						}
						case 2:
						{
							htmltext = "32138-03.html";
							break;
						}
						case 3:
						{
							htmltext = "32138-10.html";
							break;
						}
						case 4:
						{
							htmltext = "32138-10.html";
							break;
						}
					}
					break;
				}
				case EINDBURGH:
				{
					if (qs.isMemoState(4))
					{
						return getHtm(player, "32469-01.html").Replace("%name%", player.getName());
					}
					
					if (qs.isMemoState(5))
					{
						htmltext = "32469-02.html";
					}
					break;
				}
			}
		}
		
		return htmltext;
	}
}
