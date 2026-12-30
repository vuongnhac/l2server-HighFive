#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00137_TempleChampionPart1 : Quest
{
	
	private const int SYLVAIN = 30070;
	private static readonly int[] MOBS =
	{
		20083, 
		20144, 
		20199, 
		20200, 
		20201, 
		20202, 
	};
	
	
	private const int FRAGMENT = 10340;
	private const int EXECUTOR = 10334;
	private const int MISSIONARY = 10339;
	
	public Q00137_TempleChampionPart1()
	{
		Id=137;
		addStartNpc(SYLVAIN);
		addTalkId(SYLVAIN);
		addKillId(MOBS);
		registerQuestItems(FRAGMENT);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return getNoQuestMsg(player);
		}
		
		string htmltext = null;
		switch (evt)
		{
			case "30070-03.html":
			case "30070-04.html":
			case "30070-07.html":
			case "30070-10.html":
			case "30070-11.html":
			case "30070-12.html":
			case "30070-13.html":
			case "30070-14.html":
			case "30070-15.html":
			{
				htmltext = evt;
				break;
			}
			case "30070-02.htm":
			{
				if (qs.isCreated() && (player.getLevel() >= 35) && hasFinishedTempleQuests(player))
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "30070-05.html":
			{
				if (qs.isCond(1))
				{
					qs.set("talk", "1");
					htmltext = evt;
				}
				break;
			}
			case "30070-06.html":
			{
				if (qs.isCond(1))
				{
					qs.set("talk", "2");
					htmltext = evt;
				}
				break;
			}
			case "30070-08.html":
			{
				if (qs.isCond(1))
				{
					qs.unset("talk");
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "30070-16.html":
			{
				if (qs.isCond(3))
				{
					takeItems(player, EXECUTOR, -1);
					takeItems(player, MISSIONARY, -1);
					giveAdena(player, 69146, true);
					if (player.getLevel() < 41)
					{
						addExpAndSp(player, 219975, 13047);
					}
					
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
		if (qs.isCompleted())
		{
			return getAlreadyCompletedMsg(player);
		}
		
		string htmltext = getNoQuestMsg(player);
		
		switch (qs.getCond())
		{
			case 1:
			{
				switch (qs.getInt("talk"))
				{
					case 1:
					{
						htmltext = "30070-05.html";
						break;
					}
					case 2:
					{
						htmltext = "30070-06.html";
						break;
					}
					default:
					{
						htmltext = "30070-03.html";
						break;
					}
				}
				break;
			}
			case 2:
			{
				htmltext = "30070-08.html";
				break;
			}
			case 3:
			{
				if (qs.getInt("talk") == 1)
				{
					htmltext = "30070-10.html";
				}
				else if (getQuestItemsCount(player, FRAGMENT) >= 30)
				{
					qs.set("talk", "1");
					htmltext = "30070-09.html";
					takeItems(player, FRAGMENT, -1);
				}
				break;
			}
			default:
			{
				htmltext = ((player.getLevel() >= 35) && hasFinishedTempleQuests(player)) ? "30070-01.htm" : "30070-00.html";
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs != null) && qs.isStarted() && qs.isCond(2) && (getQuestItemsCount(player, FRAGMENT) < 30))
		{
			giveItems(player, FRAGMENT, 1);
			if (getQuestItemsCount(player, FRAGMENT) >= 30)
			{
				qs.setCond(3, true);
			}
			else
			{
				player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			}
		}
	}
	
	private static bool hasFinishedTempleQuests(Player player)
	{
		QuestState missionary = player.getQuestState("Q00134_TempleMissionary");
		if ((missionary == null) || !missionary.isCompleted())
		{
			return false;
		}
		
		QuestState executor = player.getQuestState("Q00135_TempleExecutor");
		return (executor != null) && executor.isCompleted();
	}
}
