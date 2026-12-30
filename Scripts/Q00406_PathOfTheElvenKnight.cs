#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00406_PathOfTheElvenKnight : Quest
{
	
	private const int BLACKSMITH_KLUTO = 30317;
	private const int MASTER_SORIUS = 30327;
	
	
	private const int SORIUS_LETTER = 1202;
	private const int KLUTO_BOX = 1203;
	private const int TOPAZ_PIECE = 1205;
	private const int EMERALD_PIECE = 1206;
	private const int KLUTO_MEMO = 1276;
	
	
	private const int ELVEN_KNIGHT_BROOCH = 1204;
	
	
	private const int MIN_LEVEL = 18;
	
	
	private const int OL_MAHUM_NOVICE = 20782;
	private static readonly Dictionary<int, ItemChanceHolder> MONSTER_DROPS = new();
	static Q00406_PathOfTheElvenKnight()
 {
		MONSTER_DROPS.Add(20035, new ItemChanceHolder(TOPAZ_PIECE, 70)); 
		MONSTER_DROPS.Add(20042, new ItemChanceHolder(TOPAZ_PIECE, 70)); 
		MONSTER_DROPS.Add(20045, new ItemChanceHolder(TOPAZ_PIECE, 70)); 
		MONSTER_DROPS.Add(20051, new ItemChanceHolder(TOPAZ_PIECE, 70)); 
		MONSTER_DROPS.Add(20054, new ItemChanceHolder(TOPAZ_PIECE, 70)); 
		MONSTER_DROPS.Add(20060, new ItemChanceHolder(TOPAZ_PIECE, 70)); 
		MONSTER_DROPS.Add(OL_MAHUM_NOVICE, new ItemChanceHolder(EMERALD_PIECE, 50)); 
	}
	
	public Q00406_PathOfTheElvenKnight()
	{
		Id=406;
		addStartNpc(MASTER_SORIUS);
		addTalkId(MASTER_SORIUS, BLACKSMITH_KLUTO);
		addKillId(MONSTER_DROPS.Keys.ToArray());
		registerQuestItems(SORIUS_LETTER, KLUTO_BOX, TOPAZ_PIECE, EMERALD_PIECE, KLUTO_MEMO);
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
				if (player.getPlayerClass() != PlayerClass.ELVEN_FIGHTER)
				{
					if (player.getPlayerClass() == PlayerClass.ELVEN_KNIGHT)
					{
						htmltext = "master_sorius_q0406_02a.htm";
					}
					else
					{
						htmltext = "master_sorius_q0406_02.htm";
					}
				}
				else if (player.getLevel() < MIN_LEVEL)
				{
					htmltext = "master_sorius_q0406_03.htm";
				}
				else if (hasQuestItems(player, ELVEN_KNIGHT_BROOCH))
				{
					htmltext = "master_sorius_q0406_04.htm";
				}
				else
				{
					htmltext = "master_sorius_q0406_05.htm";
				}
				break;
			}
			case "master_sorius_q0406_06.htm":
			{
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "blacksmith_kluto_q0406_02.html":
			{
				takeItems(player, SORIUS_LETTER, -1);
				if (!hasQuestItems(player, KLUTO_MEMO))
				{
					giveItems(player, KLUTO_MEMO, 1);
				}
				
				qs.setCond(4, true);
				htmltext = evt;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated() || qs.isCompleted())
		{
			if (npc.getId() == MASTER_SORIUS)
			{
				htmltext = "master_sorius_q0406_01.htm";
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case MASTER_SORIUS:
				{
					if (!hasQuestItems(player, KLUTO_BOX))
					{
						if (!hasQuestItems(player, TOPAZ_PIECE))
						{
							htmltext = "master_sorius_q0406_07.html";
						}
						else if (hasQuestItems(player, TOPAZ_PIECE) && (getQuestItemsCount(player, TOPAZ_PIECE) < 20))
						{
							htmltext = "master_sorius_q0406_08.html";
						}
						else if (!hasAtLeastOneQuestItem(player, KLUTO_MEMO, SORIUS_LETTER) && (getQuestItemsCount(player, TOPAZ_PIECE) >= 20))
						{
							if (!hasQuestItems(player, SORIUS_LETTER))
							{
								giveItems(player, SORIUS_LETTER, 1);
							}
							
							qs.setCond(3, true);
							htmltext = "master_sorius_q0406_09.html";
						}
						else if ((getQuestItemsCount(player, TOPAZ_PIECE) >= 20) && hasAtLeastOneQuestItem(player, SORIUS_LETTER, KLUTO_MEMO))
						{
							htmltext = "master_sorius_q0406_11.html";
						}
					}
					else
					{
						giveAdena(player, 163800, true);
						if (!hasQuestItems(player, ELVEN_KNIGHT_BROOCH))
						{
							giveItems(player, ELVEN_KNIGHT_BROOCH, 1);
						}
						
						int level = player.getLevel();
						if (level >= 20)
						{
							addExpAndSp(player, 320534, 23152);
						}
						else if (level == 19)
						{
							addExpAndSp(player, 456128, 29850);
						}
						else
						{
							addExpAndSp(player, 591724, 33328);
						}
						
						qs.exitQuest(false, true);
						player.sendPacket(new SocialAction(player.getObjectId(), 3));
						htmltext = "master_sorius_q0406_10.html";
					}
					break;
				}
				case BLACKSMITH_KLUTO:
				{
					if (!hasQuestItems(player, KLUTO_BOX))
					{
						if (hasQuestItems(player, SORIUS_LETTER) && (getQuestItemsCount(player, TOPAZ_PIECE) >= 20))
						{
							htmltext = "blacksmith_kluto_q0406_01.html";
						}
						else if (!hasQuestItems(player, EMERALD_PIECE) && hasQuestItems(player, KLUTO_MEMO) && (getQuestItemsCount(player, TOPAZ_PIECE) >= 20))
						{
							htmltext = "blacksmith_kluto_q0406_03.html";
						}
						else if (hasQuestItems(player, KLUTO_MEMO, EMERALD_PIECE) && (getQuestItemsCount(player, TOPAZ_PIECE) >= 20) && (getQuestItemsCount(player, EMERALD_PIECE) < 20))
						{
							htmltext = "blacksmith_kluto_q0406_04.html";
						}
						else if (hasQuestItems(player, KLUTO_MEMO) && (getQuestItemsCount(player, TOPAZ_PIECE) >= 20) && (getQuestItemsCount(player, EMERALD_PIECE) >= 20))
						{
							if (!hasQuestItems(player, KLUTO_BOX))
							{
								giveItems(player, KLUTO_BOX, 1);
							}
							
							takeItems(player, TOPAZ_PIECE, -1);
							takeItems(player, EMERALD_PIECE, -1);
							takeItems(player, KLUTO_MEMO, -1);
							qs.setCond(6, true);
							htmltext = "blacksmith_kluto_q0406_05.html";
						}
					}
					else if (hasQuestItems(player, KLUTO_BOX))
					{
						htmltext = "blacksmith_kluto_q0406_06.html";
					}
					break;
				}
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		ItemChanceHolder reward = MONSTER_DROPS[npc.getId()];
		int requiredItemId = KLUTO_BOX;
		int cond = 2;
		bool check = !hasQuestItems(killer, requiredItemId);
		if (npc.getId() == OL_MAHUM_NOVICE)
		{
			requiredItemId = KLUTO_MEMO;
			cond = 5;
			check = hasQuestItems(killer, requiredItemId);
		}
		
		if ((qs != null) && qs.isStarted() && LocationUtil.checkIfInRange(1500, npc, killer, false) && check && (getQuestItemsCount(killer, reward.getId()) < 20) && (getRandom(100) < reward.getChance()))
		{
			giveItems(killer, reward);
			if (getQuestItemsCount(killer, reward.getId()) == 20)
			{
				qs.setCond(cond, true);
			}
			else
			{
				killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			}
		}
	}
}
