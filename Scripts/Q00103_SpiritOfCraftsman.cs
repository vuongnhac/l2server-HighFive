#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00103_SpiritOfCraftsman : Quest
{
	
	private const int BLACKSMITH_KAROYD = 30307;
	private const int CECON = 30132;
	private const int HARNE = 30144;
	
	
	private const int KAROYDS_LETTER = 968;
	private const int CECKTINONS_VOUCHER1 = 969;
	private const int CECKTINONS_VOUCHER2 = 970;
	private const int SOUL_CATCHER = 971;
	private const int PRESERVE_OIL = 972;
	private const int ZOMBIE_HEAD = 973;
	private const int STEELBENDERS_HEAD = 974;
	private const int BONE_FRAGMENT = 1107;
	
	
	private const int MARSH_ZOMBIE = 20015;
	private const int DOOM_SOLDIER = 20455;
	private const int SKELETON_HUNTER = 20517;
	private const int SKELETON_HUNTER_ARCHER = 20518;
	
	
	private const int BLOODSABER = 975;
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
	private static readonly ItemHolder SOULSHOTS_NO_GRADE = new ItemHolder(1835, 1000);
	private static readonly ItemHolder SPIRITSHOTS_NO_GRADE = new ItemHolder(2509, 500);
	
	
	private const int MIN_LEVEL = 10;
	private const int GUIDE_MISSION = 41;
	
	public Q00103_SpiritOfCraftsman()
	{
		Id=103;
		addStartNpc(BLACKSMITH_KAROYD);
		addTalkId(BLACKSMITH_KAROYD, CECON, HARNE);
		addKillId(MARSH_ZOMBIE, DOOM_SOLDIER, SKELETON_HUNTER, SKELETON_HUNTER_ARCHER);
		registerQuestItems(KAROYDS_LETTER, CECKTINONS_VOUCHER1, CECKTINONS_VOUCHER2, SOUL_CATCHER, PRESERVE_OIL, ZOMBIE_HEAD, STEELBENDERS_HEAD, BONE_FRAGMENT);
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
			case "blacksmith_karoyd_q0103_04.htm":
			{
				htmltext = evt;
				break;
			}
			case "blacksmith_karoyd_q0103_05.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					giveItems(player, KAROYDS_LETTER, 1);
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
			case BLACKSMITH_KAROYD:
			{
				if (qs.isCreated())
				{
					if (talker.getRace() != Race.DARK_ELF)
					{
						htmltext = "blacksmith_karoyd_q0103_00.htm";
					}
					else if (talker.getLevel() < MIN_LEVEL)
					{
						htmltext = "blacksmith_karoyd_q0103_02.htm";
					}
					else
					{
						htmltext = "blacksmith_karoyd_q0103_03.htm";
					}
				}
				else if (qs.isStarted())
				{
					if (hasAtLeastOneQuestItem(talker, KAROYDS_LETTER, CECKTINONS_VOUCHER1, CECKTINONS_VOUCHER2))
					{
						htmltext = "blacksmith_karoyd_q0103_06.html";
					}
					else if (hasQuestItems(talker, STEELBENDERS_HEAD))
					{
						if ((talker.getLevel() < 25) && !talker.isMageClass())
						{
							giveItems(talker, SOULSHOTS_NO_GRADE_FOR_ROOKIES);
							talker.Sounds.Add("tutorial_voice_026");
						}
						
						if (!talker.isMageClass())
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
						
						addExpAndSp(talker, 46663, 3999);
						giveAdena(talker, 19799, true);
						rewardItems(talker, BLOODSABER, 1);
						qs.exitQuest(false, true);
						talker.sendPacket(new SocialAction(talker.getObjectId(), 3));
						htmltext = "blacksmith_karoyd_q0103_07.html";
					}
				}
				else if (qs.isCompleted())
				{
					htmltext = getAlreadyCompletedMsg(talker);
				}
				break;
			}
			case CECON:
			{
				if (qs.isStarted())
				{
					if (hasQuestItems(talker, KAROYDS_LETTER))
					{
						qs.setCond(2, true);
						takeItems(talker, KAROYDS_LETTER, -1);
						giveItems(talker, CECKTINONS_VOUCHER1, 1);
						htmltext = "cecon_q0103_01.html";
					}
					else if (hasAtLeastOneQuestItem(talker, CECKTINONS_VOUCHER1, CECKTINONS_VOUCHER2))
					{
						htmltext = "cecon_q0103_02.html";
					}
					else if (hasQuestItems(talker, SOUL_CATCHER))
					{
						qs.setCond(6, true);
						takeItems(talker, SOUL_CATCHER, -1);
						giveItems(talker, PRESERVE_OIL, 1);
						htmltext = "cecon_q0103_03.html";
					}
					else if (hasQuestItems(talker, PRESERVE_OIL) && !hasQuestItems(talker, ZOMBIE_HEAD, STEELBENDERS_HEAD))
					{
						htmltext = "cecon_q0103_04.html";
					}
					else if (hasQuestItems(talker, ZOMBIE_HEAD))
					{
						qs.setCond(8, true);
						takeItems(talker, ZOMBIE_HEAD, -1);
						giveItems(talker, STEELBENDERS_HEAD, 1);
						htmltext = "cecon_q0103_05.html";
					}
					else if (hasQuestItems(talker, STEELBENDERS_HEAD))
					{
						htmltext = "cecon_q0103_06.html";
					}
				}
				break;
			}
			case HARNE:
			{
				if (qs.isStarted())
				{
					if (hasQuestItems(talker, CECKTINONS_VOUCHER1))
					{
						qs.setCond(3, true);
						takeItems(talker, CECKTINONS_VOUCHER1, -1);
						giveItems(talker, CECKTINONS_VOUCHER2, 1);
						htmltext = "harne_q0103_01.html";
					}
					else if (hasQuestItems(talker, CECKTINONS_VOUCHER2))
					{
						if (getQuestItemsCount(talker, BONE_FRAGMENT) >= 10)
						{
							qs.setCond(5, true);
							takeItems(talker, CECKTINONS_VOUCHER2, -1);
							takeItems(talker, BONE_FRAGMENT, 10);
							giveItems(talker, SOUL_CATCHER, 1);
							htmltext = "harne_q0103_03.html";
						}
						else
						{
							htmltext = "harne_q0103_02.html";
						}
					}
					else if (hasQuestItems(talker, SOUL_CATCHER))
					{
						htmltext = "harne_q0103_04.html";
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(killer, -1, 3, npc);
		if (qs == null)
		{
			return;
		}
		
		
		Player player = qs.getPlayer();
		
		switch (npc.getId())
		{
			case MARSH_ZOMBIE:
			{
				if (hasQuestItems(player, PRESERVE_OIL) && (getRandom(10) < 5))
				{
					giveItems(player, ZOMBIE_HEAD, 1);
					takeItems(player, PRESERVE_OIL, -1);
					qs.setCond(7, true);
				}
				break;
			}
			case DOOM_SOLDIER:
			case SKELETON_HUNTER:
			case SKELETON_HUNTER_ARCHER:
			{
				if (hasQuestItems(player, CECKTINONS_VOUCHER2) && giveItemRandomly(player, npc, BONE_FRAGMENT, 1, 10, 1, true))
				{
					qs.setCond(4, true);
				}
				break;
			}
		}
	}
}
