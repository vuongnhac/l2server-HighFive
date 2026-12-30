#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00104_SpiritOfMirrors : Quest
{
	
	private const int GALLINT = 30017;
	private const int ARNOLD = 30041;
	private const int JOHNSTONE = 30043;
	private const int KENYOS = 30045;
	
	
	private const int GALLINTS_OAK_WAND = 748;
	private const int SPIRITBOUND_WAND1 = 1135;
	private const int SPIRITBOUND_WAND2 = 1136;
	private const int SPIRITBOUND_WAND3 = 1137;
	
	
	private static readonly Dictionary<int,int> MONSTERS = new();
	static Q00104_SpiritOfMirrors()
 {
		MONSTERS.Add(27003, SPIRITBOUND_WAND1); 
		MONSTERS.Add(27004, SPIRITBOUND_WAND2); 
		MONSTERS.Add(27005, SPIRITBOUND_WAND3); 
	}
	
	
	private static readonly ItemHolder[] REWARDS =
	{
		new ItemHolder(1060, 100), 
		new ItemHolder(4412, 10), 
		new ItemHolder(4413, 10), 
		new ItemHolder(4414, 10), 
		new ItemHolder(4415, 10), 
		new ItemHolder(4416, 10), 
		new ItemHolder(747, 1), 
	};
	private static readonly ItemHolder SPIRITSHOTS_NO_GRADE_FOR_ROOKIES = new ItemHolder(5790, 3000);
	private static readonly ItemHolder SOULSHOTS_NO_GRADE = new ItemHolder(1835, 1000);
	private static readonly ItemHolder SPIRITSHOTS_NO_GRADE = new ItemHolder(2509, 500);
	
	
	private const int MIN_LEVEL = 10;
	private const int GUIDE_MISSION = 41;
	
	public Q00104_SpiritOfMirrors()
	{
		Id=104;
		addStartNpc(GALLINT);
		addTalkId(ARNOLD, GALLINT, JOHNSTONE, KENYOS);
		addKillId(MONSTERS.Keys.ToArray());
		registerQuestItems(GALLINTS_OAK_WAND, SPIRITBOUND_WAND1, SPIRITBOUND_WAND2, SPIRITBOUND_WAND3);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs != null) && evt.Equals("gallin_q0104_03.htm"))
		{
			qs.startQuest();
			giveItems(player, GALLINTS_OAK_WAND, 3);
			return evt;
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (npc.getId())
		{
			case GALLINT:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = (player.getRace() == Race.HUMAN) ? (player.getLevel() >= MIN_LEVEL) ? "gallin_q0104_02.htm" : "gallin_q0104_06.htm" : "gallin_q0104_00.htm";
						break;
					}
					case Phase.STARTED:
					{
						if (qs.isCond(3) && hasQuestItems(player, SPIRITBOUND_WAND1, SPIRITBOUND_WAND2, SPIRITBOUND_WAND3))
						{
							if ((player.getLevel() < 25) && player.isMageClass())
							{
								giveItems(player, SPIRITSHOTS_NO_GRADE_FOR_ROOKIES);
								player.Sounds.Add("tutorial_voice_027");
							}
							
							if (!player.isMageClass())
							{
								giveItems(player, SOULSHOTS_NO_GRADE);
							}
							else
							{
								giveItems(player, SPIRITSHOTS_NO_GRADE);
							}
							
							foreach (ItemHolder reward in REWARDS)
							{
								giveItems(player, reward);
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
							
							addExpAndSp(player, 39750, 3407);
							giveAdena(player, 16866, true);
							qs.exitQuest(false, true);
							htmltext = "gallin_q0104_05.html";
						}
						else
						{
							htmltext = "gallin_q0104_04.html";
						}
						break;
					}
					case Phase.COMPLETED:
					{
						htmltext = getAlreadyCompletedMsg(player);
						break;
					}
				}
				break;
			}
			case ARNOLD:
			case JOHNSTONE:
			case KENYOS:
			{
				string npcName = npc.getName();
				if (qs.isCond(1))
				{
					if (!qs.isSet(npcName))
					{
						qs.set(npcName, "1");
					}
					
					if (qs.isSet("Arnold") && qs.isSet("Johnstone") && qs.isSet("Kenyos"))
					{
						qs.setCond(2, true);
					}
				}
				
				htmltext = npc.getId() + "-01.html";
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || (!qs.isCond(1) && !qs.isCond(2)) || (killer.P.QuestWeapon != GALLINTS_OAK_WAND))
		{
			return;
		}
		
		int wand = MONSTERS[npc.getId()];
		if (!hasQuestItems(killer, wand))
		{
			takeItems(killer, GALLINTS_OAK_WAND, 1);
			giveItems(killer, wand, 1);
			if (hasQuestItems(killer, SPIRITBOUND_WAND1, SPIRITBOUND_WAND2, SPIRITBOUND_WAND3))
			{
				qs.setCond(3, true);
			}
			else
			{
				killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			}
		}
	}
}
