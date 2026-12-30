#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00166_MassOfDarkness : Quest
{
	
	private const int UNDRIAS = 30130;
	private const int IRIA = 30135;
	private const int DORANKUS = 30139;
	private const int TRUDY = 30143;
	
	
	private const int UNDRIAS_LETTER = 1088;
	private const int CEREMONIAL_DAGGER = 1089;
	private const int DREVIANT_WINE = 1090;
	private const int GARMIELS_SCRIPTURE = 1091;
	
	
	private const int MIN_LEVEL = 2;
	private const int GUIDE_MISSION = 41;
	
	public Q00166_MassOfDarkness()
	{
		Id=166;
		addStartNpc(UNDRIAS);
		addTalkId(UNDRIAS, IRIA, DORANKUS, TRUDY);
		registerQuestItems(UNDRIAS_LETTER, CEREMONIAL_DAGGER, DREVIANT_WINE, GARMIELS_SCRIPTURE);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs != null) && evt.Equals("undres_q0322_04.htm"))
		{
			qs.startQuest();
			giveItems(player, UNDRIAS_LETTER, 1);
			return evt;
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		int npcId = npc.getId();
		string htmltext = getNoQuestMsg(player);
		switch (npcId)
		{
			case UNDRIAS:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = (player.getRace() == Race.DARK_ELF) ? (player.getLevel() >= MIN_LEVEL) ? "undres_q0322_03.htm" : "undres_q0322_02.htm" : "undres_q0322_00.htm";
						break;
					}
					case Phase.STARTED:
					{
						if (qs.isCond(2) && hasQuestItems(player, UNDRIAS_LETTER, CEREMONIAL_DAGGER, DREVIANT_WINE, GARMIELS_SCRIPTURE))
						{
							
							Quest newbieGuide = Guide;
							if (newbieGuide != null)
							{
								QuestState newbieGuideQs = newbieGuide.getQuestState(player, true);
								if (!haveNRMemo(newbieGuideQs, GUIDE_MISSION))
								{
									setNRMemo(newbieGuideQs, GUIDE_MISSION);
									setNRMemoState(newbieGuideQs, GUIDE_MISSION, 1);
									showOnScreenMsg(player, NpcStringId.DELIVERY_DUTY_COMPLETE_N_GO_FIND_THE_NEWBIE_GUIDE, 2, 5000);
								}
								else if ((getNRMemoState(newbieGuideQs, GUIDE_MISSION) % 10) != 1)
								{
									setNRMemo(newbieGuideQs, GUIDE_MISSION);
									setNRMemoState(newbieGuideQs, GUIDE_MISSION, getNRMemoState(newbieGuideQs, GUIDE_MISSION) + 1);
									showOnScreenMsg(player, NpcStringId.DELIVERY_DUTY_COMPLETE_N_GO_FIND_THE_NEWBIE_GUIDE, 2, 5000);
								}
							}
							
							addExpAndSp(player, 5672, 446);
							giveAdena(player, 2966, true);
							qs.exitQuest(false, true);
							htmltext = "undres_q0322_06.html";
						}
						else
						{
							htmltext = "undres_q0322_05.html";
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
			case IRIA:
			case DORANKUS:
			case TRUDY:
			{
				if (qs.isStarted())
				{
					int itemId = (npcId == IRIA) ? CEREMONIAL_DAGGER : (npcId == DORANKUS) ? DREVIANT_WINE : GARMIELS_SCRIPTURE;
					if (qs.isCond(1) && hasQuestItems(player, UNDRIAS_LETTER) && !hasQuestItems(player, itemId))
					{
						giveItems(player, itemId, 1);
						if (hasQuestItems(player, CEREMONIAL_DAGGER, DREVIANT_WINE, GARMIELS_SCRIPTURE))
						{
							qs.setCond(2, true);
						}
						
						htmltext = npcId + "-01.html";
					}
					else
					{
						htmltext = npcId + "-02.html";
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
}
