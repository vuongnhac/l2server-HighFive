#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00111_ElrokianHuntersProof : Quest
{
	
	private const int MARQUEZ = 32113;
	private const int MUSHIKA = 32114;
	private const int ASAMAH = 32115;
	private const int KIRIKACHIN = 32116;
	
	
	private const int ELROKIAN_TRAP = 8763;
	private const int TRAP_STONE = 8764;
	private const int DIARY_FRAGMENT = 8768;
	private const int EXPEDITION_MEMBERS_LETTER = 8769;
	private const int ORNITHOMINUS_CLAW = 8770;
	private const int DEINONYCHUS_BONE = 8771;
	private const int PACHYCEPHALOSAURUS_SKIN = 8772;
	private const int PRACTICE_ELROKIAN_TRAP = 8773;
	
	
	private const int MIN_LEVEL = 75;
	
	
	private static readonly Dictionary<int, ItemChanceHolder> MOBS_DROP_CHANCES = new();
	static Q00111_ElrokianHuntersProof()
 {
		MOBS_DROP_CHANCES.Add(22196, new ItemChanceHolder(DIARY_FRAGMENT, 0.51, 4)); 
		MOBS_DROP_CHANCES.Add(22197, new ItemChanceHolder(DIARY_FRAGMENT, 0.51, 4)); 
		MOBS_DROP_CHANCES.Add(22198, new ItemChanceHolder(DIARY_FRAGMENT, 0.51, 4)); 
		MOBS_DROP_CHANCES.Add(22218, new ItemChanceHolder(DIARY_FRAGMENT, 0.25, 4)); 
		MOBS_DROP_CHANCES.Add(22223, new ItemChanceHolder(DIARY_FRAGMENT, 0.26, 4)); 
		MOBS_DROP_CHANCES.Add(22200, new ItemChanceHolder(ORNITHOMINUS_CLAW, 0.66, 11)); 
		MOBS_DROP_CHANCES.Add(22201, new ItemChanceHolder(ORNITHOMINUS_CLAW, 0.33, 11)); 
		MOBS_DROP_CHANCES.Add(22202, new ItemChanceHolder(ORNITHOMINUS_CLAW, 0.66, 11)); 
		MOBS_DROP_CHANCES.Add(22219, new ItemChanceHolder(ORNITHOMINUS_CLAW, 0.33, 11)); 
		MOBS_DROP_CHANCES.Add(22224, new ItemChanceHolder(ORNITHOMINUS_CLAW, 0.33, 11)); 
		MOBS_DROP_CHANCES.Add(22203, new ItemChanceHolder(DEINONYCHUS_BONE, 0.65, 11)); 
		MOBS_DROP_CHANCES.Add(22204, new ItemChanceHolder(DEINONYCHUS_BONE, 0.32, 11)); 
		MOBS_DROP_CHANCES.Add(22205, new ItemChanceHolder(DEINONYCHUS_BONE, 0.66, 11)); 
		MOBS_DROP_CHANCES.Add(22220, new ItemChanceHolder(DEINONYCHUS_BONE, 0.32, 11)); 
		MOBS_DROP_CHANCES.Add(22225, new ItemChanceHolder(DEINONYCHUS_BONE, 0.32, 11)); 
		MOBS_DROP_CHANCES.Add(22208, new ItemChanceHolder(PACHYCEPHALOSAURUS_SKIN, 0.50, 11)); 
		MOBS_DROP_CHANCES.Add(22209, new ItemChanceHolder(PACHYCEPHALOSAURUS_SKIN, 0.50, 11)); 
		MOBS_DROP_CHANCES.Add(22210, new ItemChanceHolder(PACHYCEPHALOSAURUS_SKIN, 0.50, 11)); 
		MOBS_DROP_CHANCES.Add(22221, new ItemChanceHolder(PACHYCEPHALOSAURUS_SKIN, 0.49, 11)); 
		MOBS_DROP_CHANCES.Add(22226, new ItemChanceHolder(PACHYCEPHALOSAURUS_SKIN, 0.50, 11)); 
	}
	
	public Q00111_ElrokianHuntersProof()
	{
		Id=111;
		addStartNpc(MARQUEZ);
		addTalkId(MARQUEZ, MUSHIKA, ASAMAH, KIRIKACHIN);
		addKillId(MOBS_DROP_CHANCES.Keys.ToArray());
		registerQuestItems(DIARY_FRAGMENT, EXPEDITION_MEMBERS_LETTER, ORNITHOMINUS_CLAW, DEINONYCHUS_BONE, PACHYCEPHALOSAURUS_SKIN, PRACTICE_ELROKIAN_TRAP);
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
			case "marquez_q0111_03.htm":
			case "marquez_q0111_04.htm":
			case "marquez_q0111_05a.html":
			case "marquez_q0111_08.html":
			case "marquez_q0111_09.html":
			case "marquez_q0111_10.html":
			case "marquez_q0111_11.html":
			case "marquez_q0111_12.html":
			case "marquez_q0111_16.html":
			case "marquez_q0111_17.html":
			case "marquez_q0111_18.html":
			case "marquez_q0111_19.html":
			case "marquez_q0111_20.html":
			case "marquez_q0111_21.html":
			case "marquez_q0111_22.html":
			case "asama_q0111_08.html":
			case "kirikachin_q0111_03.html":
			{
				htmltext = evt;
				break;
			}
			case "marquez_q0111_05.html":
			{
				qs.startQuest();
				qs.setMemoState(1);
				htmltext = evt;
				break;
			}
			case "marquez_q0111_13.html":
			{
				if (qs.isMemoState(3))
				{
					qs.setMemoState(4);
					qs.setCond(4, true);
					htmltext = evt;
				}
				break;
			}
			case "marquez_q0111_23.html":
			{
				if (qs.isMemoState(5))
				{
					qs.setMemoState(6);
					qs.setCond(6, true);
					giveItems(player, EXPEDITION_MEMBERS_LETTER, 1);
					htmltext = evt;
				}
				break;
			}
			case "asama_q0111_03.html":
			{
				if (qs.isMemoState(2))
				{
					qs.setMemoState(3);
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "asama_q0111_06.html":
			{
				if (qs.isMemoState(9))
				{
					qs.setMemoState(10);
					qs.setCond(9);
					player.Sounds.Add("ETCSOUND_ELROKI_SONG_FULL");
					htmltext = evt;
				}
				break;
			}
			case "asama_q0111_09.html":
			{
				if (qs.isMemoState(10))
				{
					qs.setMemoState(11);
					qs.setCond(10, true);
					htmltext = evt;
				}
				break;
			}
			case "kirikachin_q0111_05.html":
			{
				if (qs.isMemoState(7))
				{
					qs.setMemoState(8);
					player.Sounds.Add("ETCSOUND_ELROKI_SONG_FULL");
					htmltext = evt;
				}
				break;
			}
			case "kirikachin_q0111_07.html":
			{
				if (qs.isMemoState(8))
				{
					qs.setMemoState(9);
					qs.setCond(8, true);
					htmltext = evt;
				}
				break;
			}
			case "kirikachin_q0111_10.html":
			{
				if (qs.isMemoState(12) && hasQuestItems(player, PRACTICE_ELROKIAN_TRAP))
				{
					takeItems(player, PRACTICE_ELROKIAN_TRAP, -1);
					giveItems(player, ELROKIAN_TRAP, 1);
					giveItems(player, TRAP_STONE, 100);
					giveAdena(player, 1071691, true);
					addExpAndSp(player, 553524, 55538);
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
		switch (qs.getState())
		{
			case Phase.COMPLETED:
			{
				if (npc.getId() == MARQUEZ)
				{
					htmltext = getAlreadyCompletedMsg(player);
				}
				break;
			}
			case Phase.CREATED:
			{
				if (npc.getId() == MARQUEZ)
				{
					htmltext = (player.getLevel() >= MIN_LEVEL) ? "marquez_q0111_01.htm" : "marquez_q0111_02.html";
				}
				break;
			}
			case Phase.STARTED:
			{
				switch (npc.getId())
				{
					case MARQUEZ:
					{
						switch (qs.getMemoState())
						{
							case 1:
							{
								htmltext = "marquez_q0111_06.html";
								break;
							}
							case 2:
							{
								htmltext = "marquez_q0111_06a.html";
								break;
							}
							case 3:
							{
								htmltext = "marquez_q0111_07.html";
								break;
							}
							case 4:
							{
								if (getQuestItemsCount(player, DIARY_FRAGMENT) < 50)
								{
									htmltext = "marquez_q0111_14.html";
								}
								else
								{
									takeItems(player, DIARY_FRAGMENT, -1);
									qs.setMemoState(5);
									htmltext = "marquez_q0111_15.html";
								}
								break;
							}
							case 5:
							{
								htmltext = "marquez_q0111_15a.html";
								break;
							}
							case 6:
							{
								htmltext = "marquez_q0111_24.html";
								break;
							}
							case 7:
							case 8:
							{
								htmltext = "marquez_q0111_25.html";
								break;
							}
							case 9:
							{
								htmltext = "marquez_q0111_26.html";
								break;
							}
							case 10:
							case 11:
							case 12:
							{
								htmltext = "marquez_q0111_27.html";
								break;
							}
						}
						break;
					}
					case MUSHIKA:
					{
						if (qs.isMemoState(1))
						{
							qs.setCond(2, true);
							qs.setMemoState(2);
							htmltext = "mushika_q0111_01.html";
						}
						else if ((qs.getMemoState() > 1) && (qs.getMemoState() < 10))
						{
							htmltext = "mushika_q0111_02.html";
						}
						else
						{
							htmltext = "mushika_q0111_03.html";
						}
						break;
					}
					case ASAMAH:
					{
						switch (qs.getMemoState())
						{
							case 1:
							{
								htmltext = "asama_q0111_01.html";
								break;
							}
							case 2:
							{
								htmltext = "asama_q0111_02.html";
								break;
							}
							case 3:
							case 4:
							case 5:
							case 6:
							case 7:
							case 8:
							{
								htmltext = "asama_q0111_04.html";
								break;
							}
							case 9:
							{
								htmltext = "asama_q0111_05.html";
								break;
							}
							case 10:
							{
								htmltext = "asama_q0111_07.html";
								break;
							}
							case 11:
							{
								if ((getQuestItemsCount(player, ORNITHOMINUS_CLAW) < 10) || (getQuestItemsCount(player, DEINONYCHUS_BONE) < 10) || (getQuestItemsCount(player, PACHYCEPHALOSAURUS_SKIN) < 10))
								{
									htmltext = "asama_q0111_10.html";
								}
								else
								{
									qs.setMemoState(12);
									qs.setCond(12, true);
									giveItems(player, PRACTICE_ELROKIAN_TRAP, 1);
									takeItems(player, ORNITHOMINUS_CLAW, -1);
									takeItems(player, DEINONYCHUS_BONE, -1);
									takeItems(player, PACHYCEPHALOSAURUS_SKIN, -1);
									htmltext = "asama_q0111_11.html";
								}
								break;
							}
							case 12:
							{
								htmltext = "asama_q0111_12.html";
								break;
							}
						}
						break;
					}
					case KIRIKACHIN:
					{
						switch (qs.getMemoState())
						{
							case 1:
							case 2:
							case 3:
							case 4:
							case 5:
							{
								htmltext = "kirikachin_q0111_01.html";
								break;
							}
							case 6:
							{
								if (hasQuestItems(player, EXPEDITION_MEMBERS_LETTER))
								{
									qs.setMemoState(7);
									qs.setCond(7, true);
									takeItems(player, EXPEDITION_MEMBERS_LETTER, -1);
									htmltext = "kirikachin_q0111_02.html";
								}
								break;
							}
							case 7:
							{
								htmltext = "kirikachin_q0111_04.html";
								break;
							}
							case 8:
							{
								htmltext = "kirikachin_q0111_06.html";
								break;
							}
							case 9:
							case 10:
							case 11:
							{
								htmltext = "kirikachin_q0111_08.html";
								break;
							}
							case 12:
							{
								htmltext = "kirikachin_q0111_09.html";
								break;
							}
						}
						break;
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(player, -1, 3, npc);
		if (qs == null)
		{
			return;
		}
		
		ItemChanceHolder item = MOBS_DROP_CHANCES[npc.getId()];
		if (item.getCount() == qs.getMemoState())
		{
			Player member = qs.getPlayer();
			if (qs.isCond(4) && giveItemRandomly(member, npc, item.getId(), 1, 50, item.getChance(), true))
			{
				qs.setCond(5);
			}
			else if (qs.isCond(10) && giveItemRandomly(member, npc, item.getId(), 1, 10, item.getChance(), true) && (getQuestItemsCount(member, ORNITHOMINUS_CLAW) >= 10) && (getQuestItemsCount(member, DEINONYCHUS_BONE) >= 10) && (getQuestItemsCount(member, PACHYCEPHALOSAURUS_SKIN) >= 10))
			{
				qs.setCond(11);
			}
		}
	}
}
