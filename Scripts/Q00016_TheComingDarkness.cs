#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00016_TheComingDarkness : Quest
{
	
	private const int HIERARCH = 31517;
	private const int EVIL_ALTAR_1 = 31512;
	private const int EVIL_ALTAR_2 = 31513;
	private const int EVIL_ALTAR_3 = 31514;
	private const int EVIL_ALTAR_4 = 31515;
	private const int EVIL_ALTAR_5 = 31516;
	
	
	private const int CRYSTAL_OF_SEAL = 7167;
	
	
	private const int MIN_LEVEL = 62;
	
	public Q00016_TheComingDarkness()
	{
		Id=16;
		addStartNpc(HIERARCH);
		addTalkId(HIERARCH, EVIL_ALTAR_1, EVIL_ALTAR_2, EVIL_ALTAR_3, EVIL_ALTAR_4, EVIL_ALTAR_5);
		registerQuestItems(CRYSTAL_OF_SEAL);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		switch (evt)
		{
			case "31517-02.htm":
			{
				return evt;
			}
			case "31517-04.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL) || !hasFinishedLightAndDarkness(player))
				{
					return null;
				}
				
				qs.startQuest();
				giveItems(player, CRYSTAL_OF_SEAL, 5);
				return evt;
			}
			case "31512-02.html":
			case "31513-02.html":
			case "31514-02.html":
			case "31515-02.html":
			case "31516-02.html":
			{
				int npcId = int.Parse(evt.Substring(0, 5));
				if (!qs.isCond((npcId - EVIL_ALTAR_1) + 1))
				{
					return null;
				}
				
				if (!hasQuestItems(player, CRYSTAL_OF_SEAL))
				{
					return npcId + "-03.html";
				}
				
				takeItems(player, CRYSTAL_OF_SEAL, 1);
				qs.setCond(qs.getCond() + 1, true);
				return evt;
			}
		}
		
		return null;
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
				if (hasFinishedLightAndDarkness(player))
				{
					htmltext = (player.getLevel() >= MIN_LEVEL) ? "31517-01.htm" : "31517-03.html";
				}
				break;
			}
			case Phase.STARTED:
			{
				int npcId = npc.getId();
				int cond = qs.getCond();
				if (npcId == HIERARCH)
				{
					if (cond == 6)
					{
						addExpAndSp(player, 865187, 69172);
						qs.exitQuest(false, true);
						htmltext = "31517-07.html";
					}
					else if ((cond + getQuestItemsCount(player, CRYSTAL_OF_SEAL)) >= 6)
					{
						htmltext = "31517-05.html";
					}
					else
					{
						
						qs.exitQuest(true, true);
						htmltext = "31517-06.html";
					}
				}
				else if (cond == ((npcId - EVIL_ALTAR_1) + 1))
				{
					htmltext = hasQuestItems(player, CRYSTAL_OF_SEAL) ? (npcId + "-01.html") : (npcId + "-04.html");
				}
				else if (cond == ((npcId - EVIL_ALTAR_1) + 2))
				{
					htmltext = npcId + "-05.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	private static bool hasFinishedLightAndDarkness(Player player)
	{
		QuestState qs = player.getQuestState("Q00017_LightAndDarkness");
		return (qs != null) && qs.isCompleted();
	}
}
