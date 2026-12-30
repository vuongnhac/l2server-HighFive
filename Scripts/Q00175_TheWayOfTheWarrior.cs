#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00175_TheWayOfTheWarrior : Quest
{
	
	private const int PERWAN = 32133;
	private const int KEKROPUS = 32138;
	
	
	private static readonly ItemHolder WOLF_TAIL = new ItemHolder(9807, 5);
	private static readonly ItemHolder MUERTOS_CLAW = new ItemHolder(9808, 10);
	
	
	private static readonly SkillHolder UNSEALED_ALTAR = new SkillHolder(4549, 1);
	
	
	private const int WARRIORS_SWORD = 9720;
	private static readonly ItemHolder SOULSHOTS_NO_GRADE_FOR_ROOKIES = new ItemHolder(5789, 7000);
	private static readonly ItemHolder[] REWARDS =
	{
		new ItemHolder(1060, 100), 
		new ItemHolder(4412, 10), 
		new ItemHolder(4413, 10), 
		new ItemHolder(4414, 10), 
		new ItemHolder(4415, 10), 
		new ItemHolder(4416, 10), 
	};
	
	
	private const int MOUNTAIN_WEREWOLF = 22235;
	private static readonly int[] MONSTERS =
	{
		22236, 
		22239, 
		22240, 
		22242, 
		22243, 
		22245, 
		22246, 
	};
	
	
	private const int MIN_LEVEL = 10;
	private const int GUIDE_MISSION = 41;
	
	public Q00175_TheWayOfTheWarrior()
	{
		Id=175;
		addStartNpc(KEKROPUS);
		addTalkId(KEKROPUS, PERWAN);
		addKillId(MOUNTAIN_WEREWOLF);
		addKillId(MONSTERS);
		registerQuestItems(WOLF_TAIL.getId(), MUERTOS_CLAW.getId());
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
			case "kekrops_q0175_02.htm":
			{
				htmltext = evt;
				break;
			}
			case "kekrops_q0175_05.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					qs.setMemoState(1);
					htmltext = evt;
				}
				break;
			}
			case "kekrops_q0175_10.html":
			{
				if (!qs.isMemoState(5) || !qs.isCond(6))
				{
					break;
				}
				
				qs.setMemoState(6);
				qs.setCond(7, true);
				htmltext = evt;
				break;
			}
			case "kekrops_q0175_13.html":
			{
				if (hasItem(player, MUERTOS_CLAW))
				{
					takeItem(player, MUERTOS_CLAW);
					giveItems(player, WARRIORS_SWORD, 1);
					
					if (player.getLevel() < 25)
					{
						player.Sounds.Add("tutorial_voice_026");
						giveItems(player, SOULSHOTS_NO_GRADE_FOR_ROOKIES);
					}
					
					
					Quest newbieGuide = Guide;
					if (newbieGuide != null)
					{
						QuestState newbieGuideQs = newbieGuide.getQuestState(player, true);
						if (!haveNRMemo(newbieGuideQs, GUIDE_MISSION))
						{
							setNRMemo(newbieGuideQs, GUIDE_MISSION);
							setNRMemoState(newbieGuideQs, GUIDE_MISSION, 100000);
							showOnScreenMsg(player, NpcStringId.ACQUISITION_OF_RACE_SPECIFIC_WEAPON_COMPLETE_N_GO_FIND_THE_NEWBIE_GUIDE, 2, 5000);
						}
						else if (((getNRMemoState(newbieGuideQs, GUIDE_MISSION) % 1000000) / 100000) != 1)
						{
							setNRMemo(newbieGuideQs, GUIDE_MISSION);
							setNRMemoState(newbieGuideQs, GUIDE_MISSION, getNRMemoState(newbieGuideQs, GUIDE_MISSION) + 100000);
							showOnScreenMsg(player, NpcStringId.ACQUISITION_OF_RACE_SPECIFIC_WEAPON_COMPLETE_N_GO_FIND_THE_NEWBIE_GUIDE, 2, 5000);
						}
					}
					
					addExpAndSp(player, 20739, 1777);
					giveAdena(player, 8799, true);
					foreach (ItemHolder reward in REWARDS)
					{
						giveItems(player, reward);
					}
					
					qs.exitQuest(false, true);
					player.sendPacket(new SocialAction(player.getObjectId(), 3));
					htmltext = evt;
				}
				break;
			}
			case "subelder_perwan_q0175_06.html":
			{
				if (!qs.isMemoState(4) || !qs.isCond(5))
				{
					break;
				}
				
				qs.setMemoState(5);
				qs.setCond(6, true);
				npc.setTarget(player);
				npc.doCast(UNSEALED_ALTAR.getSkill());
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
		switch (npc.getId())
		{
			case KEKROPUS:
			{
				if (qs.isCreated())
				{
					if (player.getRace() != Race.KAMAEL)
					{
						htmltext = "kekrops_q0175_04.htm";
					}
					else if (player.getLevel() >= MIN_LEVEL)
					{
						htmltext = "kekrops_q0175_01.htm";
					}
					else
					{
						htmltext = "kekrops_q0175_03.htm";
					}
					break;
				}
				else if (qs.isStarted())
				{
					switch (qs.getCond())
					{
						case 1:
						case 2:
						case 3:
						{
							htmltext = "kekrops_q0175_06.html";
							break;
						}
						case 4:
						{
							qs.setMemoState(4);
							qs.setCond(5, true);
							htmltext = "kekrops_q0175_07.html";
							break;
						}
						case 5:
						{
							htmltext = "kekrops_q0175_08.html";
							break;
						}
						case 6:
						{
							htmltext = "kekrops_q0175_09.html";
							break;
						}
						case 7:
						{
							htmltext = "kekrops_q0175_11.html";
							break;
						}
						case 8:
						{
							if (hasItem(player, MUERTOS_CLAW))
							{
								htmltext = "kekrops_q0175_12.html";
							}
							break;
						}
					}
					break;
				}
				else if (qs.isCompleted())
				{
					htmltext = getAlreadyCompletedMsg(player);
					break;
				}
				break;
			}
			case PERWAN:
			{
				switch (qs.getCond())
				{
					case 1:
					{
						qs.setMemoState(2);
						qs.setCond(2, true);
						htmltext = "subelder_perwan_q0175_01.html";
						break;
					}
					case 2:
					{
						htmltext = "subelder_perwan_q0175_02.html";
						break;
					}
					case 3:
					{
						if (hasItem(player, WOLF_TAIL))
						{
							takeItem(player, WOLF_TAIL);
							qs.setMemoState(3);
							qs.setCond(4, true);
							htmltext = "subelder_perwan_q0175_03.html";
						}
						break;
					}
					case 4:
					{
						htmltext = "subelder_perwan_q0175_04.html";
						break;
					}
					case 5:
					{
						htmltext = "subelder_perwan_q0175_05.html";
						break;
					}
					case 6:
					{
						htmltext = "subelder_perwan_q0175_07.html";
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
		if (npc.getId() == MOUNTAIN_WEREWOLF)
		{
			QuestState qs = getRandomPartyMemberState(player, 2, 3, npc);
			if ((qs != null) && giveItemRandomly(qs.getPlayer(), npc, WOLF_TAIL.getId(), 1, WOLF_TAIL.getCount(), 0.5, true))
			{
				qs.setCond(3, true);
			}
		}
		else
		{
			QuestState qs = getRandomPartyMemberState(player, 7, 3, npc);
			if ((qs != null) && giveItemRandomly(qs.getPlayer(), npc, MUERTOS_CLAW.getId(), 1, MUERTOS_CLAW.getCount(), 1, true))
			{
				qs.setCond(8, true);
			}
		}
	}
}
