#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00034_InSearchOfCloth : Quest
{
	
	private const int RADIA = 30088;
	private const int RALFORD = 30165;
	private const int VARAN = 30294;
	
	
	private static readonly int[] MOBS =
	{
		20560, 
		20561, 
	};
	
	
	private const int SUEDE = 1866;
	private const int THREAD = 1868;
	private const int MYSTERIOUS_CLOTH = 7076;
	private const int SKEIN_OF_YARN = 7161;
	private const int SPINNERET = 7528;
	
	
	private const int MIN_LEVEL = 60;
	private const int SPINNERET_COUNT = 10;
	private const int SUEDE_COUNT = 3000;
	private const int THREAD_COUNT = 5000;
	
	public Q00034_InSearchOfCloth()
	{
		Id=34;
		addStartNpc(RADIA);
		addTalkId(RADIA, RALFORD, VARAN);
		addKillId(MOBS);
		registerQuestItems(SKEIN_OF_YARN, SPINNERET);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = evt;
		switch (evt)
		{
			case "30088-03.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				qs.startQuest();
				break;
			}
			case "30294-02.html":
			{
				if (qs.getCond() != 1)
				{
					return null;
				}
				
				qs.setCond(2, true);
				break;
			}
			case "30088-06.html":
			{
				if (qs.getCond() != 2)
				{
					return null;
				}
				
				qs.setCond(3, true);
				break;
			}
			case "30165-02.html":
			{
				if (qs.getCond() != 3)
				{
					return null;
				}
				
				qs.setCond(4, true);
				break;
			}
			case "30165-05.html":
			{
				if ((qs.getCond() != 5) || (getQuestItemsCount(player, SPINNERET) < SPINNERET_COUNT))
				{
					return null;
				}
				
				takeItems(player, SPINNERET, SPINNERET_COUNT);
				giveItems(player, SKEIN_OF_YARN, 1);
				qs.setCond(6, true);
				break;
			}
			case "30088-10.html":
			{
				if (qs.getCond() != 6)
				{
					return null;
				}
				
				if ((getQuestItemsCount(player, SUEDE) >= SUEDE_COUNT) && (getQuestItemsCount(player, THREAD) >= THREAD_COUNT) && hasQuestItems(player, SKEIN_OF_YARN))
				{
					takeItems(player, SKEIN_OF_YARN, -1);
					takeItems(player, SUEDE, SUEDE_COUNT);
					takeItems(player, THREAD, THREAD_COUNT);
					giveItems(player, MYSTERIOUS_CLOTH, 1);
					qs.exitQuest(false, true);
				}
				else
				{
					htmltext = "30088-11.html";
				}
				break;
			}
			default:
			{
				htmltext = null;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (npc.getId())
		{
			case RADIA:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = (player.getLevel() >= MIN_LEVEL) ? "30088-01.htm" : "30088-02.html";
						break;
					}
					case Phase.STARTED:
					{
						switch (qs.getCond())
						{
							case 1:
							{
								htmltext = "30088-04.html";
								break;
							}
							case 2:
							{
								htmltext = "30088-05.html";
								break;
							}
							case 3:
							{
								htmltext = "30088-07.html";
								break;
							}
							case 6:
							{
								if (hasQuestItems(player, SKEIN_OF_YARN))
								{
									htmltext = ((getQuestItemsCount(player, SUEDE) >= SUEDE_COUNT) && (getQuestItemsCount(player, THREAD) >= THREAD_COUNT)) ? "30088-08.html" : "30088-09.html";
								}
								break;
							}
						}
						break;
					}
					case Phase.COMPLETED:
					{
						htmltext = getAlreadyCompletedMsg(player);
						break;
					}
				}
				break;
			}
			case VARAN:
			{
				if (qs.isStarted())
				{
					int cond = qs.getCond();
					if (cond == 1)
					{
						htmltext = "30294-01.html";
					}
					else if (cond == 2)
					{
						htmltext = "30294-03.html";
					}
				}
				break;
			}
			case RALFORD:
			{
				if (qs.isStarted())
				{
					switch (qs.getCond())
					{
						case 3:
						{
							htmltext = "30165-01.html";
							break;
						}
						case 4:
						{
							htmltext = "30165-03.html";
							break;
						}
						case 5:
						{
							htmltext = (getQuestItemsCount(player, SPINNERET) >= SPINNERET_COUNT) ? "30165-04.html" : "30165-03.html";
							break;
						}
						case 6:
						{
							htmltext = "30165-06.html";
							break;
						}
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		Player member = getRandomPartyMember(player, 4);
		if ((member == null) || !getRandomBoolean())
		{
			return;
		}
		
		giveItems(member, SPINNERET, 1);
		if (getQuestItemsCount(member, SPINNERET) >= SPINNERET_COUNT)
		{
			getQuestState(member, false).setCond(5, true);
		}
		else
		{
			member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
