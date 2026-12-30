#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00105_SkirmishWithOrcs : Quest
{
	
	private const int KENDNELL = 30218;
	
	
	private const int KENDELLS_1ST_ORDER = 1836;
	private const int KENDELLS_2ND_ORDER = 1837;
	private const int KENDELLS_3RD_ORDER = 1838;
	private const int KENDELLS_4TH_ORDER = 1839;
	private const int KENDELLS_5TH_ORDER = 1840;
	private const int KENDELLS_6TH_ORDER = 1841;
	private const int KENDELLS_7TH_ORDER = 1842;
	private const int KENDELLS_8TH_ORDER = 1843;
	private const int KABOO_CHIEFS_1ST_TORQUE = 1844;
	private const int KABOO_CHIEFS_2ST_TORQUE = 1845;
	private static readonly Dictionary<int,int> MONSTER_DROP = new();
	static Q00105_SkirmishWithOrcs()
 {
		MONSTER_DROP.Add(27059, KENDELLS_1ST_ORDER); 
		MONSTER_DROP.Add(27060, KENDELLS_2ND_ORDER); 
		MONSTER_DROP.Add(27061, KENDELLS_3RD_ORDER); 
		MONSTER_DROP.Add(27062, KENDELLS_4TH_ORDER); 
		MONSTER_DROP.Add(27064, KENDELLS_5TH_ORDER); 
		MONSTER_DROP.Add(27065, KENDELLS_6TH_ORDER); 
		MONSTER_DROP.Add(27067, KENDELLS_7TH_ORDER); 
		MONSTER_DROP.Add(27068, KENDELLS_8TH_ORDER); 
	}
	private static readonly int[] KENDNELLS_ORDERS =
	{
		KENDELLS_1ST_ORDER,
		KENDELLS_2ND_ORDER,
		KENDELLS_3RD_ORDER,
		KENDELLS_4TH_ORDER,
		KENDELLS_5TH_ORDER,
		KENDELLS_6TH_ORDER,
		KENDELLS_7TH_ORDER,
		KENDELLS_8TH_ORDER
	};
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
	private static readonly ItemHolder SOULSHOTS_NO_GRADE_FOR_ROOKIES = new ItemHolder(5789, 7000);
	private static readonly ItemHolder SOULSHOTS_NO_GRADE = new ItemHolder(1835, 1000);
	private static readonly ItemHolder SPIRITSHOTS_NO_GRADE = new ItemHolder(2509, 500);
	private static readonly ItemHolder RED_SUNSET_SWORD = new ItemHolder(981, 1);
	private static readonly ItemHolder RED_SUNSET_STAFF = new ItemHolder(754, 1);
	
	
	private const int MIN_LEVEL = 10;
	private const int GUIDE_MISSION = 41;
	
	public Q00105_SkirmishWithOrcs()
	{
		Id=105;
		addStartNpc(KENDNELL);
		addTalkId(KENDNELL);
		addKillId(MONSTER_DROP.Keys.ToArray());
		registerQuestItems(KENDNELLS_ORDERS);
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
			case "30218-04.html":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					giveItems(player, KENDNELLS_ORDERS[getRandom(0, 3)], 1);
					htmltext = evt;
				}
				break;
			}
			case "30218-05.html":
			{
				htmltext = evt;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		QuestState qs = getQuestState(talker, true);
		string htmltext = getNoQuestMsg(talker);
		
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				if (talker.getRace() == Race.ELF)
				{
					htmltext = (talker.getLevel() >= MIN_LEVEL) ? "30218-03.htm" : "30218-02.htm";
				}
				else
				{
					htmltext = "30218-01.htm";
				}
				break;
			}
			case Phase.STARTED:
			{
				if (qs.isCond(2) && hasQuestItems(talker, KABOO_CHIEFS_1ST_TORQUE))
				{
					for (int i = 0; i < 4; i++)
					{
						takeItems(talker, KENDNELLS_ORDERS[i], -1);
					}
					
					takeItems(talker, KABOO_CHIEFS_1ST_TORQUE, -1);
					giveItems(talker, KENDNELLS_ORDERS[getRandom(4, 7)], 1);
					qs.setCond(3, true);
					htmltext = "30218-07.html";
				}
				else if (hasAtLeastOneQuestItem(talker, KENDELLS_1ST_ORDER, KENDELLS_2ND_ORDER, KENDELLS_3RD_ORDER, KENDELLS_4TH_ORDER))
				{
					htmltext = "30218-06.html";
				}
				else if (qs.isCond(4) && hasQuestItems(talker, KABOO_CHIEFS_2ST_TORQUE))
				{
					foreach (ItemHolder reward in REWARDS)
					{
						giveItems(talker, reward);
					}
					
					if (!talker.isMageClass())
					{
						giveItems(talker, SOULSHOTS_NO_GRADE);
					}
					else
					{
						giveItems(talker, SPIRITSHOTS_NO_GRADE);
					}
					
					if (!talker.isMageClass() && !qs.isCompleted())
					{
						giveItems(talker, RED_SUNSET_SWORD);
					}
					else if (!qs.isCompleted())
					{
						giveItems(talker, RED_SUNSET_STAFF);
					}
					
					if (talker.getLevel() < 25)
					{
						if (talker.isMageClass())
						{
							giveItems(talker, SPIRITSHOTS_NO_GRADE_FOR_ROOKIES);
							talker.Sounds.Add("tutorial_voice_027");
						}
						else
						{
							giveItems(talker, SOULSHOTS_NO_GRADE_FOR_ROOKIES);
							talker.Sounds.Add("tutorial_voice_026");
						}
					}
					
					talker.sendPacket(new SocialAction(talker.getObjectId(), 3));
					
					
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
					
					giveAdena(talker, 17599, true);
					addExpAndSp(talker, 41478, 3555);
					qs.exitQuest(false, true);
					htmltext = "30218-09.html";
				}
				else if (hasAtLeastOneQuestItem(talker, KENDELLS_5TH_ORDER, KENDELLS_6TH_ORDER, KENDELLS_7TH_ORDER, KENDELLS_8TH_ORDER))
				{
					htmltext = "30218-08.html";
				}
				break;
			}
			case Phase.COMPLETED:
			{
				htmltext = getAlreadyCompletedMsg(talker);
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
		
		int npcId = npc.getId();
		switch (npcId)
		{
			case 27059:
			case 27060:
			case 27061:
			case 27062:
			{
				if (qs.isCond(1) && hasQuestItems(killer, MONSTER_DROP[npcId]))
				{
					giveItems(killer, KABOO_CHIEFS_1ST_TORQUE, 1);
					qs.setCond(2, true);
				}
				break;
			}
			case 27064:
			case 27065:
			case 27067:
			case 27068:
			{
				if (qs.isCond(3) && hasQuestItems(killer, MONSTER_DROP[npcId]))
				{
					giveItems(killer, KABOO_CHIEFS_2ST_TORQUE, 1);
					qs.setCond(4, true);
				}
				break;
			}
		}
	}
}
