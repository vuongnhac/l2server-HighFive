#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00133_ThatsBloodyHot : Quest
{
	
	private const int KANIS = 32264;
	private const int GALATE = 32292;
	
	
	private const int REFINED_CRYSTAL_SAMPLE = 9785;
	
	
	private const int MIN_LEVEL = 78;
	
	public Q00133_ThatsBloodyHot()
	{
		Id=133;
		addStartNpc(KANIS);
		addTalkId(KANIS, GALATE);
		registerQuestItems(REFINED_CRYSTAL_SAMPLE);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState st = getQuestState(player, false);
		if (st == null)
		{
			return null;
		}
		
		string htmltext = null;
		switch (evt)
		{
			case "32264-04.html":
			{
				if (player.getLevel() >= MIN_LEVEL)
				{
					st.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "32264-06.html":
			case "32264-07.html":
			{
				if (st.isCond(1))
				{
					htmltext = evt;
				}
				break;
			}
			case "32264-08.html":
			{
				if (st.isCond(1))
				{
					st.setCond(2);
					htmltext = evt;
				}
				break;
			}
			case "32264-10.html":
			case "32264-11.html":
			{
				if (st.isCond(2))
				{
					htmltext = evt;
				}
				break;
			}
			case "32264-12.html":
			{
				if (st.isCond(2))
				{
					giveItems(player, REFINED_CRYSTAL_SAMPLE, 1);
					st.setCond(3);
					htmltext = evt;
				}
				break;
			}
			case "32292-03.html":
			{
				if (st.isCond(3))
				{
					htmltext = evt;
				}
				break;
			}
			case "32292-05.html":
			{
				if (st.isCond(3) && hasQuestItems(player, REFINED_CRYSTAL_SAMPLE))
				{
					takeItems(player, REFINED_CRYSTAL_SAMPLE, -1);
					htmltext = evt;
					st.setCond(4);
				}
				break;
			}
			case "32292-06.html":
			{
				if (st.isCond(4))
				{
					if (!Scene.Hellbound.isLocked())
					{
						giveAdena(player, 254247, true);
						addExpAndSp(player, 331457, 32524);
						st.exitQuest(false, true);
						htmltext = evt;
					}
					else
					{
						Scene.Hellbound.setLevel(1);
						giveAdena(player, 254247, true);
						addExpAndSp(player, 325881, 32524);
						st.exitQuest(false, true);
						htmltext = "32292-07.html";
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState st = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (st.getState())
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
					QuestState qs = player.getQuestState("Q00131_BirdInACage");
					if ((qs != null) && qs.isCompleted())
					{
						htmltext = (player.getLevel() >= MIN_LEVEL) ? "32264-01.htm" : "32264-02.html";
					}
					else
					{
						htmltext = "32264-03.html";
					}
				}
				break;
			}
			case Phase.STARTED:
			{
				int npcId = npc.getId();
				if (npcId == KANIS)
				{
					if (st.isCond(1))
					{
						htmltext = "32264-05.html";
					}
					else if (st.isCond(2))
					{
						htmltext = "32264-09.html";
					}
					else if (st.getCond() >= 3)
					{
						htmltext = "32264-13.html";
					}
				}
				else if (npcId == GALATE)
				{
					if (st.getCond() < 3)
					{
						htmltext = "32292-01.html";
					}
					else if (st.isCond(3))
					{
						htmltext = "32292-02.html";
					}
					else if (st.isCond(4))
					{
						htmltext = "32292-04.html";
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
}
