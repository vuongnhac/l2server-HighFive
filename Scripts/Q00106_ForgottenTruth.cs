#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00106_ForgottenTruth : Quest
{
	
	private const int THIFIELL = 30358;
	private const int KARTA = 30133;
	
	
	private const int TUMRAN_ORC_BRIGAND = 27070;
	
	
	private const int ONYX_TALISMAN1 = 984;
	private const int ONYX_TALISMAN2 = 985;
	private const int ANCIENT_SCROLL = 986;
	private const int ANCIENT_CLAY_TABLET = 987;
	private const int KARTAS_TRANSLATION = 988;
	
	
	private const int ELDRITCH_DAGGER = 989;
	private const int ELDRITCH_STAFF = 2373;
	private static readonly ItemHolder[] REWARDS =
	{
		new ItemHolder(1060, 100), 
		new ItemHolder(4412, 10), 
		new ItemHolder(4413, 10), 
		new ItemHolder(4414, 10), 
		new ItemHolder(4415, 10), 
		new ItemHolder(4416, 10), 
	};
	private static readonly ItemHolder SPIRITSHOTS_NO_GRADE_FOR_ROOKIES = new ItemHolder(5790, 3000);
	private static readonly ItemHolder SOULSHOTS_NO_GRADE = new ItemHolder(1835, 1000);
	private static readonly ItemHolder SPIRITSHOTS_NO_GRADE = new ItemHolder(2509, 500);
	
	
	private const int MIN_LEVEL = 10;
	private const int GUIDE_MISSION = 41;
	
	public Q00106_ForgottenTruth()
	{
		Id=106;
		addStartNpc(THIFIELL);
		addTalkId(THIFIELL, KARTA);
		addKillId(TUMRAN_ORC_BRIGAND);
		registerQuestItems(KARTAS_TRANSLATION, ONYX_TALISMAN1, ONYX_TALISMAN2, ANCIENT_SCROLL, ANCIENT_CLAY_TABLET);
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
			case "tetrarch_thifiell_q0106_04.htm":
			{
				htmltext = evt;
				break;
			}
			case "tetrarch_thifiell_q0106_05.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					giveItems(player, ONYX_TALISMAN1, 1);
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
			case THIFIELL:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						if (talker.getRace() == Race.DARK_ELF)
						{
							htmltext = talker.getLevel() >= MIN_LEVEL ? "tetrarch_thifiell_q0106_03.htm" : "tetrarch_thifiell_q0106_02.htm";
						}
						else
						{
							htmltext = "tetrarch_thifiell_q0106_00.htm";
						}
						break;
					}
					case Phase.STARTED:
					{
						if (hasAtLeastOneQuestItem(talker, ONYX_TALISMAN1, ONYX_TALISMAN2) && !hasQuestItems(talker, KARTAS_TRANSLATION))
						{
							htmltext = "tetrarch_thifiell_q0106_06.html";
						}
						else if (qs.isCond(4) && hasQuestItems(talker, KARTAS_TRANSLATION))
						{
							bool isMage = talker.isMageClass();
							if ((talker.getLevel() < 25) && isMage)
							{
								giveItems(talker, SPIRITSHOTS_NO_GRADE_FOR_ROOKIES);
								talker.Sounds.Add("tutorial_voice_027");
							}
							
							if (!isMage)
							{
								giveItems(talker, SOULSHOTS_NO_GRADE);
							}
							else
							{
								giveItems(talker, SPIRITSHOTS_NO_GRADE);
							}
							
							foreach (ItemHolder reward in REWARDS)
							{
								giveItems(talker, reward);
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
							
							giveAdena(talker, 10266, true);
							addExpAndSp(talker, 24195, 2074);
							giveItems(talker, isMage ? ELDRITCH_STAFF : ELDRITCH_DAGGER, 1);
							qs.exitQuest(false, true);
							talker.sendPacket(new SocialAction(talker.getObjectId(), 3));
							htmltext = "tetrarch_thifiell_q0106_07.html";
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
			case KARTA:
			{
				if (qs.isStarted())
				{
					switch (qs.getCond())
					{
						case 1:
						{
							if (hasQuestItems(talker, ONYX_TALISMAN1))
							{
								qs.setCond(2, true);
								takeItems(talker, ONYX_TALISMAN1, -1);
								giveItems(talker, ONYX_TALISMAN2, 1);
								htmltext = "karta_q0106_01.html";
							}
							break;
						}
						case 2:
						{
							if (hasQuestItems(talker, ONYX_TALISMAN2))
							{
								htmltext = "karta_q0106_02.html";
							}
							break;
						}
						case 3:
						{
							if (hasQuestItems(talker, ANCIENT_SCROLL, ANCIENT_CLAY_TABLET))
							{
								qs.setCond(4, true);
								takeItems(talker, -1, ANCIENT_SCROLL, ANCIENT_CLAY_TABLET, ONYX_TALISMAN2);
								giveItems(talker, KARTAS_TRANSLATION, 1);
								htmltext = "karta_q0106_03.html";
							}
							break;
						}
						case 4:
						{
							if (hasQuestItems(talker, KARTAS_TRANSLATION))
							{
								htmltext = "karta_q0106_04.html";
							}
							break;
						}
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs != null) && qs.isCond(2) && LocationUtil.checkIfInRange(1500, npc, killer, true) && (getRandom(100) < 20) && hasQuestItems(killer, ONYX_TALISMAN2))
		{
			if (!hasQuestItems(killer, ANCIENT_SCROLL))
			{
				giveItems(killer, ANCIENT_SCROLL, 1);
				killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
			}
			else if (!hasQuestItems(killer, ANCIENT_CLAY_TABLET))
			{
				qs.setCond(3, true);
				giveItems(killer, ANCIENT_CLAY_TABLET, 1);
			}
		}
	}
}
