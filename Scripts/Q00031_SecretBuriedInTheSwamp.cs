#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00031_SecretBuriedInTheSwamp : Quest
{
	
	private const int ABERCROMBIE = 31555;
	private const int FORGOTTEN_MONUMENT_1 = 31661;
	private const int FORGOTTEN_MONUMENT_2 = 31662;
	private const int FORGOTTEN_MONUMENT_3 = 31663;
	private const int FORGOTTEN_MONUMENT_4 = 31664;
	private const int CORPSE_OF_DWARF = 31665;
	
	
	private const int KRORINS_JOURNAL = 7252;
	
	
	private const int MIN_LEVEL = 66;
	
	
	private static readonly List<int> MONUMENTS = Arrays.asList(FORGOTTEN_MONUMENT_1, FORGOTTEN_MONUMENT_2, FORGOTTEN_MONUMENT_3, FORGOTTEN_MONUMENT_4);
	
	public Q00031_SecretBuriedInTheSwamp()
	{
		Id=31;
		addStartNpc(ABERCROMBIE);
		addTalkId(ABERCROMBIE, CORPSE_OF_DWARF);
		addTalkId(MONUMENTS);
		registerQuestItems(KRORINS_JOURNAL);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		string htmltext = null;
		if (qs == null)
		{
			return htmltext;
		}
		
		switch (evt)
		{
			case "31555-02.html":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "31665-02.html":
			{
				if (qs.isCond(1))
				{
					qs.setCond(2, true);
					giveItems(player, KRORINS_JOURNAL, 1);
					htmltext = evt;
				}
				break;
			}
			case "31555-05.html":
			{
				if (qs.isCond(2) && hasQuestItems(player, KRORINS_JOURNAL))
				{
					takeItems(player, KRORINS_JOURNAL, -1);
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "31661-02.html":
			case "31662-02.html":
			case "31663-02.html":
			case "31664-02.html":
			{
				int npcId = npc.getId();
				if (MONUMENTS.Contains(npcId) && qs.isCond(MONUMENTS.IndexOf(npcId) + 3))
				{
					qs.setCond(qs.getCond() + 1, true);
					htmltext = evt;
				}
				break;
			}
			case "31555-08.html":
			{
				if (qs.isCond(7))
				{
					addExpAndSp(player, 490000, 45880);
					giveAdena(player, 120000, true);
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
		switch (npc.getId())
		{
			case ABERCROMBIE:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = (player.getLevel() >= MIN_LEVEL) ? "31555-01.htm" : "31555-03.htm";
						break;
					}
					case Phase.STARTED:
					{
						switch (qs.getCond())
						{
							case 1:
							{
								htmltext = "31555-02.html";
								break;
							}
							case 2:
							{
								if (hasQuestItems(player, KRORINS_JOURNAL))
								{
									htmltext = "31555-04.html";
								}
								break;
							}
							case 3:
							{
								htmltext = "31555-06.html";
								break;
							}
							case 7:
							{
								htmltext = "31555-07.html";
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
			case CORPSE_OF_DWARF:
			{
				if (qs.isCond(1))
				{
					htmltext = "31665-01.html";
				}
				else if (qs.isCond(2))
				{
					htmltext = "31665-03.html";
				}
				break;
			}
			case FORGOTTEN_MONUMENT_1:
			case FORGOTTEN_MONUMENT_2:
			case FORGOTTEN_MONUMENT_3:
			case FORGOTTEN_MONUMENT_4:
			{
				int npcId = npc.getId();
				int loc = MONUMENTS.IndexOf(npcId) + 3;
				if (qs.isCond(loc))
				{
					htmltext = npcId + "-01.html";
				}
				else if (qs.isCond(loc + 1))
				{
					htmltext = npcId + "-03.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
}
