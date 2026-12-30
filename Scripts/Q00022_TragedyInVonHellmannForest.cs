#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00022_TragedyInVonHellmannForest : Quest
{
	
	private const int INNOCENTIN = 31328;
	private const int TIFAREN = 31334;
	private const int WELL = 31527;
	private const int GHOST_OF_PRIEST = 31528;
	private const int GHOST_OF_ADVENTURER = 31529;
	
	
	private static readonly int[] MOBS =
	{
		21553, 
		21554, 
		21555, 
		21556, 
		21561, 
	};
	private const int SOUL_OF_WELL = 27217;
	
	
	private const int CROSS_OF_EINHASAD = 7141;
	private const int LOST_SKULL_OF_ELF = 7142;
	private const int LETTER_OF_INNOCENTIN = 7143;
	private const int JEWEL_OF_ADVENTURER_1 = 7144;
	private const int JEWEL_OF_ADVENTURER_2 = 7145;
	private const int SEALED_REPORT_BOX = 7146;
	private const int REPORT_BOX = 7147;
	
	
	private const int MIN_LEVEL = 63;
	private const int REWARD_LEVEL = 64;
	private static readonly Location PRIEST_LOC = new Location(38354, -49777, -1128);
	private static readonly Location SOUL_WELL_LOC = new Location(34706, -54590, -2054);
	private static int _tifarenOwner = 0;
	private static Npc _soulWellNpc = null;
	
	public Q00022_TragedyInVonHellmannForest()
	{
		Id=22;
		addKillId(MOBS);
		addKillId(SOUL_OF_WELL);
		addAttackId(SOUL_OF_WELL);
		addStartNpc(TIFAREN);
		addTalkId(INNOCENTIN, TIFAREN, WELL, GHOST_OF_PRIEST, GHOST_OF_ADVENTURER);
		registerQuestItems(LOST_SKULL_OF_ELF, CROSS_OF_EINHASAD, REPORT_BOX, JEWEL_OF_ADVENTURER_1, JEWEL_OF_ADVENTURER_2, SEALED_REPORT_BOX);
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
			case "31529-02.html":
			case "31529-04.html":
			case "31529-05.html":
			case "31529-06.html":
			case "31529-07.html":
			case "31529-09.html":
			case "31529-13.html":
			case "31529-13a.html":
			case "31528-02.html":
			case "31528-03.html":
			case "31528-05.html":
			case "31528-06.html":
			case "31528-07.html":
			case "31328-13.html":
			case "31328-06.html":
			case "31328-05.html":
			case "31328-02.html":
			case "31328-07.html":
			case "31328-08.html":
			case "31328-14.html":
			case "31328-15.html":
			case "31328-16.html":
			case "31328-17.html":
			case "31328-18.html":
			case "31334-12.html":
			{
				htmltext = evt;
				break;
			}
			case "31334-02.htm":
			{
				if (qs.isCreated())
				{
					QuestState q21 = player.getQuestState("Q00021_HiddenTruth");
					if ((player.getLevel() >= MIN_LEVEL) && (q21 != null) && q21.isCompleted())
					{
						htmltext = evt;
					}
					else
					{
						htmltext = "31334-03.html";
					}
				}
				break;
			}
			case "31334-04.html":
			{
				QuestState q21 = player.getQuestState("Q00021_HiddenTruth");
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL) && (q21 != null) && q21.isCompleted())
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "31334-06.html":
			{
				int cond = qs.getCond();
				if ((cond >= 1) && (cond <= 3))
				{
					if (hasQuestItems(player, CROSS_OF_EINHASAD))
					{
						htmltext = evt;
					}
					else
					{
						qs.setCond(2, true);
						htmltext = "31334-07.html";
					}
				}
				break;
			}
			case "31334-08.html":
			{
				if (qs.isCond(3) && hasQuestItems(player, CROSS_OF_EINHASAD))
				{
					qs.setCond(4, true);
					htmltext = evt;
				}
				break;
			}
			case "31334-13.html":
			{
				int cond = qs.getCond();
				if (((5 <= cond) && (cond <= 7)) && hasQuestItems(player, CROSS_OF_EINHASAD))
				{
					if (_tifarenOwner == 0)
					{
						int objectId = player.getObjectId();
						_tifarenOwner = objectId;
						
						Npc ghost2 = addSpawn(GHOST_OF_PRIEST, PRIEST_LOC, true, 0);
						ghost2.setScriptValue(objectId);
						startScriptTimer("DESPAWN_GHOST2", 1000 * 120, ghost2, player);
						ghost2.broadcastPacket(new NpcSay(ghost2.getObjectId(), ChatType.NPC_GENERAL, ghost2.getId(), NpcStringId.DID_YOU_CALL_ME_S1).addStringParameter(player.getName()));
						
						if (((cond == 5) || (cond == 6)) && hasQuestItems(player, LOST_SKULL_OF_ELF))
						{
							takeItems(player, LOST_SKULL_OF_ELF, -1);
							qs.setCond(7, true);
						}
						
						htmltext = evt;
					}
					else
					{
						qs.setCond(6, true);
						htmltext = "31334-14.html";
					}
				}
				break;
			}
			case "31528-04.html":
			{
				if (npc.getScriptValue() == player.getObjectId())
				{
					player.Sounds.Add("AMBSOUND_HORROR_03");
					htmltext = evt;
				}
				break;
			}
			case "31528-08.html":
			{
				if (hasScriptTimer("DESPAWN_GHOST2", npc, player) && (npc.getScriptValue() == player.getObjectId()))
				{
					cancelScriptTimer("DESPAWN_GHOST2", npc, player);
					npc.setScriptValue(0);
					startScriptTimer("DESPAWN_GHOST2", 1000 * 3, npc, player);
					qs.setCond(8);
					htmltext = evt;
				}
				break;
			}
			case "31328-03.html":
			{
				if (qs.isCond(8) && hasQuestItems(player, CROSS_OF_EINHASAD))
				{
					takeItems(player, CROSS_OF_EINHASAD, -1);
					htmltext = evt;
				}
				break;
			}
			case "31328-09.html":
			{
				if (qs.isCond(8) && !hasQuestItems(player, CROSS_OF_EINHASAD))
				{
					giveItems(player, LETTER_OF_INNOCENTIN, 1);
					qs.setCond(9, true);
					htmltext = evt;
				}
				break;
			}
			case "31328-11.html":
			{
				if (qs.isCond(14) && hasQuestItems(player, REPORT_BOX))
				{
					takeItems(player, REPORT_BOX, -1);
					qs.setCond(15, true);
					htmltext = evt;
				}
				break;
			}
			case "31328-19.html":
			{
				if (qs.isCond(15))
				{
					qs.setCond(16, true);
					htmltext = evt;
				}
				break;
			}
			case "31527-02.html":
			{
				if (qs.isCond(10) && (_soulWellNpc == null))
				{
					_soulWellNpc = addSpawn(SOUL_OF_WELL, SOUL_WELL_LOC, true, 0);
					startScriptTimer("activateSoulOfWell", 90000, _soulWellNpc, player);
					startScriptTimer("despawnSoulOfWell", 120000, _soulWellNpc, player);
					_soulWellNpc.attack(player);
					player.Sounds.Add("SKILLSOUND_ANTARAS_FEAR");
					htmltext = evt;
				}
				else
				{
					htmltext = "31527-03.html";
				}
				break;
			}
			case "31529-03.html":
			{
				if (qs.isCond(9) && hasQuestItems(player, LETTER_OF_INNOCENTIN))
				{
					takeItems(player, LETTER_OF_INNOCENTIN, -1);
					qs.setMemoState(8);
					htmltext = evt;
				}
				break;
			}
			case "31529-08.html":
			{
				if (qs.isMemoState(8))
				{
					qs.setMemoState(9);
					htmltext = evt;
				}
				break;
			}
			case "31529-11.html":
			{
				if (qs.isMemoState(9))
				{
					giveItems(player, JEWEL_OF_ADVENTURER_1, 1);
					qs.setCond(10, true);
					qs.setMemoState(10);
					htmltext = evt;
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (getQuestState(player, false) == null)
		{
			return;
		}
		
		switch (evt)
		{
			case "DESPAWN_GHOST2":
			{
				_tifarenOwner = 0;
				if (npc.getScriptValue() != 0)
				{
					npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NpcStringId.I_M_CONFUSED_MAYBE_IT_S_TIME_TO_GO_BACK));
				}
				
				npc.deleteMe();
				break;
			}
			case "activateSoulOfWell":
			{
				
				npc.setScriptValue(1);
				break;
			}
			case "despawnSoulOfWell":
			{
				
				if (!npc.isDead())
				{
					_soulWellNpc = null;
				}
				
				npc.deleteMe();
				break;
			}
		}
	}
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		QuestState qs = getQuestState(talker, true);
		string htmltext = getNoQuestMsg(talker);
		switch (npc.getId())
		{
			case TIFAREN:
			{
				switch (qs.getCond())
				{
					case 0:
					{
						if (qs.isCreated())
						{
							htmltext = "31334-01.htm";
						}
						else if (qs.isCompleted())
						{
							htmltext = getAlreadyCompletedMsg(talker);
						}
						break;
					}
					case 1:
					case 2:
					case 3:
					{
						htmltext = "31334-05.html";
						break;
					}
					case 4:
					case 5:
					{
						if (hasQuestItems(talker, CROSS_OF_EINHASAD))
						{
							if (!hasQuestItems(talker, LOST_SKULL_OF_ELF))
							{
								htmltext = "31334-09.html";
							}
							else if (_tifarenOwner == 0)
							{
								htmltext = "31334-10.html";
							}
							else
							{
								htmltext = "31334-11.html";
							}
						}
						break;
					}
					case 6:
					case 7:
					{
						if (hasQuestItems(talker, CROSS_OF_EINHASAD))
						{
							if (_tifarenOwner == 0)
							{
								htmltext = "31334-17.html";
							}
							else if (_tifarenOwner == talker.getObjectId())
							{
								htmltext = "31334-15.html";
							}
							else
							{
								htmltext = "31334-16.html";
								qs.setCond(6, true);
							}
						}
						break;
					}
					case 8:
					{
						if (hasQuestItems(talker, CROSS_OF_EINHASAD))
						{
							htmltext = "31334-19.html";
						}
						break;
					}
				}
				break;
			}
			case GHOST_OF_PRIEST:
			{
				talker.Sounds.Add("AMBSOUND_HORROR_15");
				if (npc.getScriptValue() == talker.getObjectId())
				{
					htmltext = "31528-01.html";
				}
				else
				{
					htmltext = "31528-01a.html";
				}
				break;
			}
			case INNOCENTIN:
			{
				switch (qs.getCond())
				{
					case 1:
					case 2:
					case 3:
					case 4:
					case 5:
					case 6:
					case 7:
					{
						if (hasQuestItems(talker, CROSS_OF_EINHASAD))
						{
							htmltext = "31328-01b.html";
						}
						else
						{
							giveItems(talker, CROSS_OF_EINHASAD, 1);
							qs.setCond(3, true);
							htmltext = "31328-01.html";
						}
						break;
					}
					case 8:
					{
						if (hasQuestItems(talker, CROSS_OF_EINHASAD))
						{
							htmltext = "31328-02.html";
						}
						else
						{
							htmltext = "31328-04.html";
						}
						break;
					}
					case 9:
					{
						htmltext = "31328-09a.html";
						break;
					}
					case 14:
					{
						if (hasQuestItems(talker, REPORT_BOX))
						{
							htmltext = "31328-10.html";
						}
						break;
					}
					case 15:
					{
						htmltext = "31328-12.html";
						break;
					}
					case 16:
					{
						addExpAndSp(talker, 345966, 31578);
						qs.exitQuest(false, true);
						if (talker.getLevel() >= REWARD_LEVEL)
						{
							htmltext = "31328-20.html";
						}
						else
						{
							htmltext = "31328-21.html";
						}
						break;
					}
				}
				break;
			}
			case WELL:
			{
				switch (qs.getCond())
				{
					case 10:
					{
						if (hasQuestItems(talker, JEWEL_OF_ADVENTURER_1))
						{
							htmltext = "31527-01.html";
							talker.Sounds.Add("AMBSOUND_HORROR_01");
						}
						break;
					}
					case 11:
					case 12:
					{
						if (hasQuestItems(talker, JEWEL_OF_ADVENTURER_2) && !hasQuestItems(talker, SEALED_REPORT_BOX))
						{
							giveItems(talker, SEALED_REPORT_BOX, 1);
							qs.setCond(13, true);
							htmltext = "31527-04.html";
						}
						break;
					}
					case 13:
					case 14:
					case 15:
					case 16:
					{
						htmltext = "31527-05.html";
						break;
					}
				}
				break;
			}
			case GHOST_OF_ADVENTURER:
			{
				switch (qs.getCond())
				{
					case 9:
					{
						switch (qs.getMemoState())
						{
							case 0:
							{
								if (hasQuestItems(talker, LETTER_OF_INNOCENTIN))
								{
									htmltext = "31529-01.html";
								}
								break;
							}
							case 8:
							{
								htmltext = "31529-03a.html";
								break;
							}
							case 9:
							{
								htmltext = "31529-10.html";
								break;
							}
						}
						break;
					}
					case 10:
					{
						if (hasQuestItems(talker, JEWEL_OF_ADVENTURER_1))
						{
							int id = qs.getMemoState();
							if (id == 10)
							{
								htmltext = "31529-12.html";
							}
							else if (id == 11)
							{
								htmltext = "31529-14.html";
							}
						}
						break;
					}
					case 11:
					{
						if (hasQuestItems(talker, JEWEL_OF_ADVENTURER_2) && !hasQuestItems(talker, SEALED_REPORT_BOX))
						{
							htmltext = "31529-15.html";
							qs.setCond(12, true);
						}
						break;
					}
					case 13:
					{
						if (hasQuestItems(talker, JEWEL_OF_ADVENTURER_2) && hasQuestItems(talker, SEALED_REPORT_BOX))
						{
							giveItems(talker, REPORT_BOX, 1);
							takeItems(talker, SEALED_REPORT_BOX, -1);
							takeItems(talker, JEWEL_OF_ADVENTURER_2, -1);
							qs.setCond(14, true);
							htmltext = "31529-16.html";
						}
						break;
					}
					case 14:
					{
						if (hasQuestItems(talker, REPORT_BOX))
						{
							htmltext = "31529-17.html";
						}
						break;
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		QuestState qs = getQuestState(attacker, false);
		if ((qs != null) && qs.isCond(10) && hasQuestItems(attacker, JEWEL_OF_ADVENTURER_1))
		{
			if (qs.isMemoState(10))
			{
				qs.setMemoState(11);
			}
			else if (npc.isScriptValue(1))
			{
				takeItems(attacker, JEWEL_OF_ADVENTURER_1, -1);
				giveItems(attacker, JEWEL_OF_ADVENTURER_2, 1);
				qs.setCond(11, true);
			}
		}
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		if (!LocationUtil.checkIfInRange(1500, killer, npc, true))
		{
			return;
		}
		
		if (npc.getId() == SOUL_OF_WELL)
		{
			_soulWellNpc = null;
			return;
		}
		
		QuestState qs = getQuestState(killer, false);
		if ((qs != null) && qs.isCond(4) && hasQuestItems(killer, CROSS_OF_EINHASAD) && !hasQuestItems(killer, LOST_SKULL_OF_ELF) && (getRandom(100) < 10))
		{
			giveItems(killer, LOST_SKULL_OF_ELF, 1);
			qs.setCond(5, true);
		}
	}
}
