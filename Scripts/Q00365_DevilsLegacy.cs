#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00365_DevilsLegacy : Quest
{
	
	private const int COLLOB = 30092;
	private const int RANDOLF = 30095;
	
	
	private const int PIRATES_TREASURE_CHEST = 5873;
	
	
	private const int ENCHANT_WEAPON_C = 951;
	private const int ENCHANT_ARMOR_C = 952;
	private const int ENCHANT_WEAPON_D = 955;
	private const int ENCHANT_ARMOR_D = 956;
	private const int THREAD = 1868;
	private const int ANIMAL_BONE = 1872;
	private const int COKES = 1879;
	private const int STEEL = 1880;
	private const int COARSE_BONE_POWDER = 1881;
	private const int LEATHER = 1882;
	private const int CORD = 1884;
	
	
	private const int MIN_LEVEL = 39;
	
	
	private static readonly SkillHolder POISON = new SkillHolder(4035, 2);
	
	
	private static readonly Dictionary<int, Double> MOBS = new();
	static Q00365_DevilsLegacy()
 {
		MOBS.Add(20836, 0.47); 
		MOBS.Add(20845, 0.40); 
		MOBS.Add(21629, 0.40); 
		MOBS.Add(21630, 0.40); 
	}
	
	public Q00365_DevilsLegacy()
	{
		Id=365;
		addStartNpc(RANDOLF);
		addTalkId(RANDOLF, COLLOB);
		addKillId(MOBS.Keys.ToArray());
		registerQuestItems(PIRATES_TREASURE_CHEST);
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
			case "landolf_q0365_03.htm":
			{
				qs.startQuest();
				qs.setMemoState(1);
				htmltext = evt;
				break;
			}
			case "landolf_q0365_06.html":
			{
				qs.exitQuest(true, true);
				htmltext = evt;
				break;
			}
			case "landolf_q0365_07.html":
			{
				htmltext = evt;
				break;
			}
			case "REWARD":
			{
				if (!qs.isMemoState(1))
				{
					htmltext = "collob_q0365_05.html";
				}
				else if (!hasQuestItems(player, PIRATES_TREASURE_CHEST))
				{
					htmltext = "collob_q0365_03.html";
				}
				else if (player.getAdena() < 600)
				{
					htmltext = "collob_q0365_04.html";
				}
				else
				{
					int itemId;
					int chance;
					if (getRandom(100) < 80)
					{
						chance = getRandom(100);
						if (chance < 1)
						{
							itemId = ENCHANT_WEAPON_D;
						}
						else if (chance < 4)
						{
							itemId = ENCHANT_ARMOR_D;
						}
						else if (chance < 36)
						{
							itemId = THREAD;
						}
						else if (chance < 68)
						{
							itemId = CORD;
						}
						else
						{
							itemId = ANIMAL_BONE;
						}
						
						htmltext = "collob_q0365_06.html";
					}
					else
					{
						chance = getRandom(1000);
						if (chance < 10)
						{
							itemId = ENCHANT_WEAPON_C;
						}
						else if (chance < 40)
						{
							itemId = ENCHANT_ARMOR_C;
						}
						else if (chance < 60)
						{
							itemId = ENCHANT_WEAPON_D;
						}
						else if (chance < 260)
						{
							itemId = ENCHANT_ARMOR_D;
						}
						else if (chance < 445)
						{
							itemId = COKES;
						}
						else if (chance < 630)
						{
							itemId = STEEL;
						}
						else if (chance < 815)
						{
							itemId = LEATHER;
						}
						else
						{
							itemId = COARSE_BONE_POWDER;
						}
						
						npc.setTarget(player);
						npc.doCast(POISON.getSkill());
						npc.setCurrentMp(npc.getMaxMp());
						qs.setMemoState(2);
						htmltext = "collob_q0365_07.html";
					}
					
					takeItems(player, PIRATES_TREASURE_CHEST, 1);
					takeItems(player, Inventory.ADENA_ID, 600);
					rewardItems(player, itemId, 1);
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
			case RANDOLF:
			{
				if (qs.isCreated())
				{
					htmltext = ((player.getLevel() >= MIN_LEVEL) ? "landolf_q0365_01.htm" : "landolf_q0365_02.html");
				}
				else if (qs.isStarted())
				{
					if (hasQuestItems(player, PIRATES_TREASURE_CHEST))
					{
						long chestCount = getQuestItemsCount(player, PIRATES_TREASURE_CHEST);
						giveAdena(player, (chestCount * 400) + 19800, true);
						takeItems(player, PIRATES_TREASURE_CHEST, -1);
						htmltext = "landolf_q0365_05.html";
					}
					else
					{
						htmltext = "landolf_q0365_04.html";
					}
				}
				break;
			}
			case COLLOB:
			{
				if (qs.isStarted())
				{
					htmltext = (qs.isMemoState(1) ? "collob_q0365_01.html" : "collob_q0365_02.html");
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(player, -1, 3, npc);
		if (qs != null)
		{
			giveItemRandomly(qs.getPlayer(), npc, PIRATES_TREASURE_CHEST, 1, 0, MOBS[npc.getId()], true);
		}
	}
}
