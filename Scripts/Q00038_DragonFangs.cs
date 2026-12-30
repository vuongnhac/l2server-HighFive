#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00038_DragonFangs : Quest
{
	
	private const int IRIS = 30034;
	private const int MAGISTER_ROHMER = 30344;
	private const int GUARD_LUIS = 30386;
	
	
	private const int LIZARDMAN_SENTINEL = 21100;
	private const int LIZARDMAN_SHAMAN = 21101;
	private const int LIZARDMAN_LEADER = 20356;
	private const int LIZARDMAN_SUB_LEADER = 20357;
	
	
	private static readonly ItemHolder FEATHER = new ItemHolder(7173, 100);
	private const int TOTEM_TOOTH_1ST = 7174;
	private static readonly ItemHolder TOTEM_TOOTH_2ND = new ItemHolder(7175, 50);
	private const int LETTER_1ST = 7176;
	private const int LETTER_2ND = 7177;
	
	
	private const int BONE_HELMET = 45;
	private const int LEATHER_GAUNTLET = 605;
	private const int ASPIS = 627;
	private const int BLUE_BUCKSKIN_BOOTS = 1123;
	
	
	private const int MIN_LEVEL = 19;
	
	public Q00038_DragonFangs()
	{
		Id=38;
		addStartNpc(GUARD_LUIS);
		addTalkId(GUARD_LUIS, IRIS, MAGISTER_ROHMER);
		addKillId(LIZARDMAN_SENTINEL, LIZARDMAN_SHAMAN, LIZARDMAN_LEADER, LIZARDMAN_SUB_LEADER);
		registerQuestItems(FEATHER.getId(), TOTEM_TOOTH_1ST, TOTEM_TOOTH_2ND.getId(), LETTER_1ST, LETTER_2ND);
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
			case "30386-03.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "30386-06.html":
			{
				if (qs.isCond(2))
				{
					if (hasItem(player, FEATHER))
					{
						qs.setCond(3, true);
						takeItem(player, FEATHER);
						giveItems(player, TOTEM_TOOTH_1ST, 1);
						htmltext = evt;
					}
					else
					{
						htmltext = "30386-07.html";
					}
				}
				break;
			}
			case "30034-02.html":
			{
				if (qs.isCond(3))
				{
					if (hasQuestItems(player, TOTEM_TOOTH_1ST))
					{
						qs.setCond(4, true);
						takeItems(player, TOTEM_TOOTH_1ST, -1);
						giveItems(player, LETTER_1ST, 1);
						htmltext = evt;
					}
					else
					{
						htmltext = "30034-03.html";
					}
				}
				break;
			}
			case "30034-06.html":
			{
				if (qs.isCond(5))
				{
					if (hasQuestItems(player, LETTER_2ND))
					{
						qs.setCond(6, true);
						takeItems(player, LETTER_2ND, -1);
						htmltext = evt;
					}
					else
					{
						htmltext = "30034-07.html";
					}
				}
				break;
			}
			case "30034-10.html":
			{
				if (!qs.isCond(7))
				{
					break;
				}
				
				if (!hasItem(player, TOTEM_TOOTH_2ND))
				{
					htmltext = "30034-11.html";
					break;
				}
				
				addExpAndSp(player, 435117, 23977);
				int chance = getRandom(1000);
				if (chance < 250)
				{
					rewardItems(player, BONE_HELMET, 1);
					giveAdena(player, 5200, true);
				}
				else if (chance < 500)
				{
					rewardItems(player, ASPIS, 1);
					giveAdena(player, 1500, true);
				}
				else if (chance < 750)
				{
					rewardItems(player, BLUE_BUCKSKIN_BOOTS, 1);
					giveAdena(player, 3200, true);
				}
				else
				{
					rewardItems(player, LEATHER_GAUNTLET, 1);
					giveAdena(player, 3200, true);
				}
				
				qs.exitQuest(false, true);
				htmltext = evt;
				break;
			}
			case "30344-02.html":
			{
				if (qs.isCond(4))
				{
					if (hasQuestItems(player, LETTER_1ST))
					{
						qs.setCond(5, true);
						takeItems(player, LETTER_1ST, -1);
						giveItems(player, LETTER_2ND, 1);
						htmltext = evt;
					}
					else
					{
						htmltext = "30344-03.html";
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		QuestState qs = getQuestState(talker, true);
		string htmltext = getNoQuestMsg(talker);
		switch (npc.getId())
		{
			case IRIS:
			{
				switch (qs.getCond())
				{
					case 3:
					{
						if (hasQuestItems(talker, TOTEM_TOOTH_1ST))
						{
							htmltext = "30034-01.html";
						}
						break;
					}
					case 4:
					{
						htmltext = "30034-04.html";
						break;
					}
					case 5:
					{
						if (hasQuestItems(talker, LETTER_2ND))
						{
							htmltext = "30034-05.html";
						}
						break;
					}
					case 6:
					{
						htmltext = "30034-09.html";
						break;
					}
					case 7:
					{
						htmltext = hasItem(talker, TOTEM_TOOTH_2ND) ? "30034-08.html" : "30034-09.html";
						break;
					}
				}
				break;
			}
			case MAGISTER_ROHMER:
			{
				if (qs.isCond(4) && hasQuestItems(talker, LETTER_1ST))
				{
					htmltext = "30344-01.html";
				}
				else if (qs.isCond(5))
				{
					htmltext = "30344-04.html";
				}
				break;
			}
			case GUARD_LUIS:
			{
				if (qs.isCreated())
				{
					htmltext = (talker.getLevel() >= MIN_LEVEL) ? "30386-01.htm" : "30386-02.htm";
				}
				else if (qs.isStarted())
				{
					switch (qs.getCond())
					{
						case 1:
						{
							htmltext = "30386-05.html";
							break;
						}
						case 2:
						{
							htmltext = hasItem(talker, FEATHER) ? "30386-04.html" : "30386-05.html";
							break;
						}
						case 3:
						{
							htmltext = "30386-08.html";
							break;
						}
					}
				}
				else if (qs.isCompleted())
				{
					htmltext = getAlreadyCompletedMsg(talker);
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		switch (npc.getId())
		{
			case LIZARDMAN_SUB_LEADER:
			case LIZARDMAN_SENTINEL:
			{
				QuestState qs = getRandomPartyMemberState(killer, 1, 3, npc);
				if ((qs != null) && giveItemRandomly(qs.getPlayer(), npc, FEATHER.getId(), 1, FEATHER.getCount(), 1, true))
				{
					qs.setCond(2);
				}
				break;
			}
			case LIZARDMAN_LEADER:
			case LIZARDMAN_SHAMAN:
			{
				QuestState qs = getRandomPartyMemberState(killer, 6, 3, npc);
				if ((qs != null) && giveItemRandomly(qs.getPlayer(), npc, TOTEM_TOOTH_2ND.getId(), 1, TOTEM_TOOTH_2ND.getCount(), 0.5, true))
				{
					qs.setCond(7);
				}
				break;
			}
		}
	}
}
