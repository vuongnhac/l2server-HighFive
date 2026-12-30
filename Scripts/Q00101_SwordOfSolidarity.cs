#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00101_SwordOfSolidarity : Quest
{
	
	private const int ROIEN = 30008;
	private const int ALTRAN = 30283;
	
	
	private const int BROKEN_SWORD_HANDLE = 739;
	private const int BROKEN_BLADE_BOTTOM = 740;
	private const int BROKEN_BLADE_TOP = 741;
	private const int ALTRANS_NOTE = 742;
	private const int ROIENS_LETTER = 796;
	private const int DIRECTIONS_TO_RUINS = 937;
	
	
	private static readonly int[] MONSTERS =
	{
		20361, 
		20362, 
	};
	
	
	private static readonly ItemHolder[] REWARDS =
	{
		new ItemHolder(738, 1), 
		new ItemHolder(1060, 100), 
		new ItemHolder(4412, 10), 
		new ItemHolder(4413, 10), 
		new ItemHolder(4414, 10), 
		new ItemHolder(4415, 10), 
		new ItemHolder(4416, 10), 
	};
	private static readonly ItemHolder SOULSHOTS_NO_GRADE_FOR_ROOKIES = new ItemHolder(5789, 7000);
	
	
	private const int MIN_LEVEL = 9;
	private const int GUIDE_MISSION = 41;
	
	public Q00101_SwordOfSolidarity()
	{
		Id=101;
		addStartNpc(ROIEN);
		addKillId(MONSTERS);
		addTalkId(ROIEN, ALTRAN);
		registerQuestItems(BROKEN_SWORD_HANDLE, BROKEN_BLADE_BOTTOM, BROKEN_BLADE_TOP, ALTRANS_NOTE, ROIENS_LETTER, DIRECTIONS_TO_RUINS);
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
			case "30008-03.html":
			case "30008-09.html":
			{
				htmltext = evt;
				break;
			}
			case "30008-04.htm":
			{
				qs.startQuest();
				giveItems(player, ROIENS_LETTER, 1);
				htmltext = evt;
				break;
			}
			case "30283-02.html":
			{
				if (qs.isCond(1) && hasQuestItems(player, ROIENS_LETTER))
				{
					takeItems(player, ROIENS_LETTER, -1);
					giveItems(player, DIRECTIONS_TO_RUINS, 1);
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "30283-07.html":
			{
				if (qs.isCond(5) && hasQuestItems(player, BROKEN_SWORD_HANDLE))
				{
					if ((player.getLevel() < 25) && !player.isMageClass())
					{
						giveItems(player, SOULSHOTS_NO_GRADE_FOR_ROOKIES);
						player.Sounds.Add("tutorial_voice_026");
					}
					
					foreach (ItemHolder reward in REWARDS)
					{
						giveItems(player, reward);
					}
					
					addExpAndSp(player, 25747, 2171);
					giveAdena(player, 10981, true);
					qs.exitQuest(false, true);
					
					player.sendPacket(new SocialAction(player.getObjectId(), 3));
					
					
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
		switch (npc.getId())
		{
			case ROIEN:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = (player.getRace() == Race.HUMAN) ? (player.getLevel() >= MIN_LEVEL) ? "30008-02.htm" : "30008-08.htm" : "30008-01.htm";
						break;
					}
					case Phase.STARTED:
					{
						switch (qs.getCond())
						{
							case 1:
							{
								if (hasQuestItems(player, ROIENS_LETTER))
								{
									htmltext = "30008-05.html";
								}
								break;
							}
							case 2:
							{
								if (hasAtLeastOneQuestItem(player, BROKEN_BLADE_BOTTOM, BROKEN_BLADE_TOP))
								{
									htmltext = "30008-11.html";
								}
								else if (hasQuestItems(player, DIRECTIONS_TO_RUINS))
								{
									htmltext = "30008-10.html";
								}
								break;
							}
							case 3:
							{
								if (hasQuestItems(player, BROKEN_BLADE_BOTTOM, BROKEN_BLADE_TOP))
								{
									htmltext = "30008-12.html";
								}
								break;
							}
							case 4:
							{
								if (hasQuestItems(player, ALTRANS_NOTE))
								{
									takeItems(player, ALTRANS_NOTE, -1);
									giveItems(player, BROKEN_SWORD_HANDLE, 1);
									qs.setCond(5, true);
									htmltext = "30008-06.html";
								}
								break;
							}
							case 5:
							{
								if (hasQuestItems(player, BROKEN_SWORD_HANDLE))
								{
									htmltext = "30008-07.html";
								}
								break;
							}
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
			case ALTRAN:
			{
				switch (qs.getCond())
				{
					case 1:
					{
						if (hasQuestItems(player, ROIENS_LETTER))
						{
							htmltext = "30283-01.html";
						}
						break;
					}
					case 2:
					{
						if (hasAtLeastOneQuestItem(player, BROKEN_BLADE_BOTTOM, BROKEN_BLADE_TOP))
						{
							htmltext = "30283-08.html";
						}
						else if (hasQuestItems(player, DIRECTIONS_TO_RUINS))
						{
							htmltext = "30283-03.html";
						}
						break;
					}
					case 3:
					{
						if (hasQuestItems(player, BROKEN_BLADE_BOTTOM, BROKEN_BLADE_TOP))
						{
							takeItems(player, -1, DIRECTIONS_TO_RUINS, BROKEN_BLADE_TOP, BROKEN_BLADE_BOTTOM);
							giveItems(player, ALTRANS_NOTE, 1);
							qs.setCond(4, true);
							htmltext = "30283-04.html";
						}
						break;
					}
					case 4:
					{
						if (hasQuestItems(player, ALTRANS_NOTE))
						{
							htmltext = "30283-05.html";
						}
						break;
					}
					case 5:
					{
						if (hasQuestItems(player, BROKEN_SWORD_HANDLE))
						{
							htmltext = "30283-06.html";
						}
						break;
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
		if ((qs != null) && qs.isCond(2) && (getRandom(5) == 0))
		{
			if (!hasQuestItems(killer, BROKEN_BLADE_TOP))
			{
				giveItems(killer, BROKEN_BLADE_TOP, 1);
				if (hasQuestItems(killer, BROKEN_BLADE_BOTTOM))
				{
					qs.setCond(3, true);
				}
				else
				{
					killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
				}
			}
			else if (!hasQuestItems(killer, BROKEN_BLADE_BOTTOM))
			{
				giveItems(killer, BROKEN_BLADE_BOTTOM, 1);
				if (hasQuestItems(killer, BROKEN_BLADE_TOP))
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
}
