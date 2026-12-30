#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00107_MercilessPunishment : Quest
{
	
	private const int URUTU_CHIEF_HATOS = 30568;
	private const int CENTURION_PARUGON = 30580;
	
	
	private const int HATOSS_ORDER_1 = 1553;
	private const int HATOSS_ORDER_2 = 1554;
	private const int HATOSS_ORDER_3 = 1555;
	private const int LETTER_TO_DARK_ELF = 1556;
	private const int LETTER_TO_HUMAN = 1557;
	private const int LETTER_TO_ELF = 1558;
	
	
	private const int BARANKA_MESSENGER = 27041;
	
	
	private const int BUTCHER = 1510;
	private static readonly ItemHolder[] REWARDS =
	{
		new ItemHolder(1060, 100), 
		new ItemHolder(4412, 10), 
		new ItemHolder(4413, 10), 
		new ItemHolder(4414, 10), 
		new ItemHolder(4415, 10), 
		new ItemHolder(4416, 10), 
	};
	private static readonly ItemHolder SOULSHOTS_NO_GRADE_FOR_ROOKIES = new ItemHolder(5789, 7000);
	
	
	private const int MIN_LEVEL = 10;
	private const int GUIDE_MISSION = 41;
	
	public Q00107_MercilessPunishment()
	{
		Id=107;
		addStartNpc(URUTU_CHIEF_HATOS);
		addTalkId(URUTU_CHIEF_HATOS, CENTURION_PARUGON);
		addKillId(BARANKA_MESSENGER);
		registerQuestItems(HATOSS_ORDER_1, HATOSS_ORDER_2, HATOSS_ORDER_3, LETTER_TO_DARK_ELF, LETTER_TO_HUMAN, LETTER_TO_ELF);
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
			case "30568-04.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					giveItems(player, HATOSS_ORDER_1, 1);
					htmltext = evt;
				}
				break;
			}
			case "30568-07.html":
			{
				giveAdena(player, 200, true);
				player.Sounds.Add("ITEMSOUND_QUEST_GIVEUP");
				qs.exitQuest(true);
				htmltext = evt;
				break;
			}
			case "30568-08.html":
			{
				if (qs.isCond(3) && hasQuestItems(player, HATOSS_ORDER_1))
				{
					qs.setCond(4);
					takeItems(player, HATOSS_ORDER_1, -1);
					giveItems(player, HATOSS_ORDER_2, 1);
					htmltext = evt;
				}
				break;
			}
			case "30568-10.html":
			{
				if (qs.isCond(5) && hasQuestItems(player, HATOSS_ORDER_2))
				{
					qs.setCond(6);
					takeItems(player, HATOSS_ORDER_2, -1);
					giveItems(player, HATOSS_ORDER_3, 1);
					htmltext = evt;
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
			case URUTU_CHIEF_HATOS:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						if (talker.getRace() != Race.ORC)
						{
							htmltext = "30568-01.htm";
						}
						else if (talker.getLevel() < MIN_LEVEL)
						{
							htmltext = "30568-02.htm";
						}
						else
						{
							htmltext = "30568-03.htm";
						}
						break;
					}
					case Phase.STARTED:
					{
						switch (qs.getCond())
						{
							case 1:
							case 2:
							{
								if (hasQuestItems(talker, HATOSS_ORDER_1))
								{
									htmltext = "30568-05.html";
								}
								break;
							}
							case 3:
							{
								if (hasQuestItems(talker, HATOSS_ORDER_1, LETTER_TO_HUMAN))
								{
									htmltext = "30568-06.html";
								}
								break;
							}
							case 4:
							{
								if (hasQuestItems(talker, HATOSS_ORDER_2, LETTER_TO_HUMAN))
								{
									htmltext = "30568-08.html";
								}
								break;
							}
							case 5:
							{
								if (hasQuestItems(talker, HATOSS_ORDER_2, LETTER_TO_HUMAN, LETTER_TO_DARK_ELF))
								{
									htmltext = "30568-09.html";
								}
								break;
							}
							case 6:
							{
								if (hasQuestItems(talker, HATOSS_ORDER_3, LETTER_TO_HUMAN, LETTER_TO_DARK_ELF))
								{
									htmltext = "30568-10.html";
								}
								break;
							}
							case 7:
							{
								if (hasQuestItems(talker, HATOSS_ORDER_3, LETTER_TO_HUMAN, LETTER_TO_DARK_ELF, LETTER_TO_ELF))
								{
									if (talker.getLevel() < 25)
									{
										giveItems(talker, SOULSHOTS_NO_GRADE_FOR_ROOKIES);
										talker.Sounds.Add("tutorial_voice_026");
									}
									
									
									Quest newbieGuide = Guide;
									if (newbieGuide != null)
									{
										QuestState newbieGuideQs = newbieGuide.getQuestState(talker, true);
										if (!haveNRMemo(newbieGuideQs, GUIDE_MISSION))
										{
											setNRMemo(newbieGuideQs, GUIDE_MISSION);
											setNRMemoState(newbieGuideQs, GUIDE_MISSION, 100000);
											
											showOnScreenMsg(talker, NpcStringId.ACQUISITION_OF_RACE_SPECIFIC_WEAPON_COMPLETE_N_GO_FIND_THE_NEWBIE_GUIDE, 2, 5000);
										}
										else if (((getNRMemoState(newbieGuideQs, GUIDE_MISSION) % 1000000) / 100000) != 1)
										{
											setNRMemo(newbieGuideQs, GUIDE_MISSION);
											setNRMemoState(newbieGuideQs, GUIDE_MISSION, getNRMemoState(newbieGuideQs, GUIDE_MISSION) + 100000);
											showOnScreenMsg(talker, NpcStringId.ACQUISITION_OF_RACE_SPECIFIC_WEAPON_COMPLETE_N_GO_FIND_THE_NEWBIE_GUIDE, 2, 5000);
										}
									}
									
									addExpAndSp(talker, 34565, 2962);
									giveAdena(talker, 14666, true);
									foreach (ItemHolder reward in REWARDS)
									{
										giveItems(talker, reward);
									}
									
									giveItems(talker, BUTCHER, 1);
									qs.exitQuest(false, true);
									talker.sendPacket(new SocialAction(talker.getObjectId(), 3));
									htmltext = "30568-11.html";
								}
								break;
							}
						}
						break;
					}
					case Phase.COMPLETED:
					{
						htmltext = getAlreadyCompletedMsg(talker);
						break;
					}
				}
				break;
			}
			case CENTURION_PARUGON:
			{
				if (qs.isStarted() && qs.isCond(1) && hasQuestItems(talker, HATOSS_ORDER_1))
				{
					qs.setCond(2, true);
					htmltext = "30580-01.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !LocationUtil.checkIfInRange(1500, npc, killer, true))
		{
			return;
		}
		
		switch (qs.getCond())
		{
			case 2:
			{
				if (hasQuestItems(killer, HATOSS_ORDER_1))
				{
					giveItems(killer, LETTER_TO_HUMAN, 1);
					qs.setCond(3, true);
				}
				break;
			}
			case 4:
			{
				if (hasQuestItems(killer, HATOSS_ORDER_2))
				{
					giveItems(killer, LETTER_TO_DARK_ELF, 1);
					qs.setCond(5, true);
				}
				break;
			}
			case 6:
			{
				if (hasQuestItems(killer, HATOSS_ORDER_3))
				{
					giveItems(killer, LETTER_TO_ELF, 1);
					qs.setCond(7, true);
				}
				break;
			}
		}
	}
}
