#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00023_LidiasHeart : Quest
{
	
	private const int HIGH_PRIEST_INNOCENTIN = 31328;
	private const int TRADER_VIOLET = 31386;
	private const int TOMBSTONE = 31523;
	private const int GHOST_OF_VON_HELLMANN = 31524;
	private const int BROKEN_BOOKSHELF = 31526;
	private const int BOX = 31530;
	
	
	private const int LIDIAS_DIARY = 7064;
	private const int SILVER_KEY = 7149;
	private const int SILVER_SPEAR = 7150;
	
	
	private const int MAP_FOREST_OF_THE_DEAD = 7063;
	private const int LIDIAS_HAIRPIN = 7148;
	
	
	private const int MIN_LEVEL = 64;
	
	
	private static readonly Location GHOST_SPAWN = new Location(51432, -54570, -3136);
	
	public Q00023_LidiasHeart()
	{
		Id=23;
		addStartNpc(HIGH_PRIEST_INNOCENTIN);
		addTalkId(HIGH_PRIEST_INNOCENTIN, TRADER_VIOLET, TOMBSTONE, GHOST_OF_VON_HELLMANN, BROKEN_BOOKSHELF, BOX);
		addSpawnId(GHOST_OF_VON_HELLMANN);
		registerQuestItems(LIDIAS_DIARY, SILVER_KEY, SILVER_SPEAR);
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
			case "ACCEPT":
			{
				if (qs.isCreated())
				{
					QuestState q22 = player.getQuestState("Q00022_TragedyInVonHellmannForest");
					if ((player.getLevel() < MIN_LEVEL) || (q22 == null) || !q22.isCompleted())
					{
						htmltext = "31328-02.htm";
					}
					else
					{
						giveItems(player, MAP_FOREST_OF_THE_DEAD, 1);
						giveItems(player, SILVER_KEY, 1);
						qs.startQuest();
						qs.setMemoState(1);
						htmltext = "31328-03.htm";
					}
				}
				break;
			}
			case "31328-05.html":
			case "31328-06.html":
			case "31328-10.html":
			case "31328-11.html":
			case "31328-16.html":
			case "31328-17.html":
			case "31328-18.html":
			case "31524-03.html":
			case "31526-04.html":
			case "31526-05.html":
			case "31526-07a.html":
			case "31526-09.html":
			{
				htmltext = evt;
				break;
			}
			case "31328-07.html":
			{
				if (qs.isMemoState(1))
				{
					qs.setMemoState(2);
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "31328-12.html":
			{
				if (qs.isMemoState(5) || qs.isMemoState(6))
				{
					qs.setMemoState(6);
					qs.setCond(5);
					htmltext = evt;
				}
				break;
			}
			case "31328-13.html":
			{
				if (qs.isMemoState(5) || qs.isMemoState(6))
				{
					qs.setMemoState(7);
					htmltext = evt;
				}
				break;
			}
			case "31328-19.html":
			{
				player.Sounds.Add("AMBSOUND_MT_CREAK");
				htmltext = evt;
				break;
			}
			case "31328-20.html":
			{
				if (qs.isMemoState(7))
				{
					qs.setMemoState(8);
					qs.setCond(6);
					htmltext = evt;
				}
				break;
			}
			case "31328-21.html":
			{
				qs.setCond(5);
				htmltext = evt;
				break;
			}
			case "31523-02.html":
			{
				if (qs.isMemoState(8) || qs.isMemoState(9))
				{
					player.Sounds.Add("SKILLSOUND_HORROR_02");
					Npc variables = npc.getVariables();
					if (!variables.getBoolean("SPAWNED", false))
					{
						variables.set("SPAWNED", true);
						addSpawn(npc, GHOST_OF_VON_HELLMANN, GHOST_SPAWN, false, 0).getVariables().set("npc0", npc);
						htmltext = evt;
					}
					else
					{
						htmltext = "31523-03.html";
					}
				}
				break;
			}
			case "31523-06.html":
			{
				if (qs.isMemoState(9))
				{
					giveItems(player, SILVER_KEY, 1);
					qs.setMemoState(10);
					qs.setCond(8);
					htmltext = evt;
				}
				break;
			}
			case "31524-02.html":
			{
				player.Sounds.Add("CHRSOUND_MHFIGHTER_CRY");
				htmltext = evt;
				break;
			}
			case "31524-04.html":
			{
				if (qs.isMemoState(8))
				{
					takeItems(player, LIDIAS_DIARY, -1);
					qs.setMemoState(9);
					qs.setCond(7);
					htmltext = evt;
				}
				break;
			}
			case "31526-02.html":
			{
				if (qs.isMemoState(2) && hasQuestItems(player, SILVER_KEY))
				{
					takeItems(player, SILVER_KEY, -1);
					qs.setMemoState(3);
					htmltext = evt;
				}
				break;
			}
			case "31526-06.html":
			{
				if (!hasQuestItems(player, LIDIAS_HAIRPIN))
				{
					giveItems(player, LIDIAS_HAIRPIN, 1);
				}
				
				qs.setMemoState(qs.getMemoState() + 1);
				if (hasQuestItems(player, LIDIAS_DIARY))
				{
					qs.setCond(4);
				}
				
				htmltext = evt;
				break;
			}
			case "31526-08.html":
			{
				player.Sounds.Add("ITEMSOUND_ARMOR_LEATHER");
				htmltext = evt;
				break;
			}
			case "31526-10.html":
			{
				player.Sounds.Add("AMBSOUND_EG_DRON");
				htmltext = evt;
				break;
			}
			case "31526-11.html":
			{
				giveItems(player, LIDIAS_DIARY, 1);
				qs.setMemoState(qs.getMemoState() + 1);
				if (hasQuestItems(player, LIDIAS_HAIRPIN))
				{
					qs.setCond(4);
				}
				
				htmltext = evt;
				break;
			}
			case "31530-02.html":
			{
				if (qs.isMemoState(11) && hasQuestItems(player, SILVER_KEY))
				{
					giveItems(player, SILVER_SPEAR, 1);
					takeItems(player, SILVER_KEY, -1);
					player.Sounds.Add("ITEMSOUND_WEAPON_SPEAR");
					qs.setCond(10);
					htmltext = evt;
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if ("DESPAWN".Equals(evt))
		{
			if ((npc != null) && (npc.getId() == GHOST_OF_VON_HELLMANN))
			{
				Npc npc0 = npc.getVariables().ObjectValue<Npc>("npc0");
				if (npc0 != null)
				{
					npc0.getVariables().set("SPAWNED", false);
				}
				
				npc.deleteMe();
			}
		}
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		int npcId = npc.getId();
		if (qs.isCreated())
		{
			if (npcId == HIGH_PRIEST_INNOCENTIN)
			{
				QuestState q22 = player.getQuestState("Q00022_TragedyInVonHellmannForest");
				if ((q22 != null) && q22.isCompleted())
				{
					htmltext = "31328-01.htm";
				}
				else
				{
					htmltext = "31328-01a.html";
				}
			}
		}
		else if (qs.isStarted())
		{
			switch (npcId)
			{
				case HIGH_PRIEST_INNOCENTIN:
				{
					switch (qs.getMemoState())
					{
						case 1:
						{
							htmltext = "31328-04.html";
							break;
						}
						case 2:
						{
							htmltext = "31328-08.html";
							break;
						}
						case 5:
						{
							htmltext = "31328-09.html";
							break;
						}
						case 6:
						{
							htmltext = "31328-14.html";
							break;
						}
						case 7:
						{
							htmltext = "31328-15.html";
							break;
						}
						case 8:
						{
							qs.setCond(6, true);
							htmltext = "31328-22.html";
							break;
						}
					}
					break;
				}
				case TRADER_VIOLET:
				{
					int memoState = qs.getMemoState();
					if (memoState == 10)
					{
						if (hasQuestItems(player, SILVER_KEY))
						{
							qs.setMemoState(11);
							qs.setCond(9, true);
							htmltext = "31386-01.html";
						}
					}
					else if (memoState == 11)
					{
						if (!hasQuestItems(player, SILVER_SPEAR))
						{
							htmltext = "31386-02.html";
						}
						else
						{
							giveAdena(player, 350000, true);
							addExpAndSp(player, 456893, 42112);
							qs.exitQuest(false, true);
							htmltext = "31386-03.html";
						}
					}
					break;
				}
				case TOMBSTONE:
				{
					switch (qs.getMemoState())
					{
						case 8:
						{
							htmltext = "31523-01.html";
							break;
						}
						case 9:
						{
							htmltext = "31523-04.html";
							break;
						}
						case 10:
						{
							htmltext = "31523-05.html";
							break;
						}
					}
					break;
				}
				case GHOST_OF_VON_HELLMANN:
				{
					int memoState = qs.getMemoState();
					if (memoState == 8)
					{
						htmltext = "31524-01.html";
					}
					else if ((memoState == 9) && !hasQuestItems(player, SILVER_KEY))
					{
						htmltext = "31524-05.html";
					}
					else if (((memoState == 9) || (memoState == 10)) && hasQuestItems(player, SILVER_KEY))
					{
						qs.setMemoState(10);
						htmltext = "31524-06.html";
					}
					break;
				}
				case BROKEN_BOOKSHELF:
				{
					switch (qs.getMemoState())
					{
						case 2:
						{
							if (hasQuestItems(player, SILVER_KEY))
							{
								qs.setCond(3, true);
								htmltext = "31526-01.html";
							}
							break;
						}
						case 3:
						{
							htmltext = "31526-03.html";
							break;
						}
						case 4:
						{
							if (hasQuestItems(player, LIDIAS_HAIRPIN))
							{
								htmltext = "31526-07.html";
							}
							else if (hasQuestItems(player, LIDIAS_DIARY))
							{
								htmltext = "31526-12.html";
							}
							break;
						}
						case 5:
						{
							if (hasQuestItems(player, LIDIAS_HAIRPIN, LIDIAS_DIARY))
							{
								htmltext = "31526-13.html";
							}
							break;
						}
					}
					break;
				}
				case BOX:
				{
					if (qs.getMemoState() == 11)
					{
						if (hasQuestItems(player, SILVER_KEY))
						{
							htmltext = "31530-01.html";
						}
						else if (hasQuestItems(player, SILVER_SPEAR))
						{
							htmltext = "31530-03.html";
						}
					}
					break;
				}
			}
		}
		else if (qs.isCompleted())
		{
			if (npcId == HIGH_PRIEST_INNOCENTIN)
			{
				htmltext = getAlreadyCompletedMsg(player);
			}
			else if (npcId == TRADER_VIOLET)
			{
				QuestState q24 = player.getQuestState("Q00024_InhabitantsOfTheForestOfTheDead");
				if ((q24 == null) || q24.isCreated())
				{
					htmltext = "31386-04.html";
				}
			}
		}
		
		return htmltext;
	}
	
	
	public override void onSpawn(Npc npc)
	{
		startScriptTimer("DESPAWN", 300000, npc);
		npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.WHO_AWOKE_ME));
	}
}
