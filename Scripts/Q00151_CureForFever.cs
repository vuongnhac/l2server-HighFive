#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00151_CureForFever : Quest
{
	
	private const int ELLIAS = 30050;
	private const int YOHANES = 30032;
	
	
	private static readonly int[] MOBS =
	{
		20103, 
		20106, 
		20108, 
	};
	
	
	private const int ROUND_SHIELD = 102;
	private const int POISON_SAC = 703;
	private const int FEVER_MEDICINE = 704;
	
	
	private const int MIN_LEVEL = 15;
	private const int GUIDE_MISSION = 41;
	
	public Q00151_CureForFever()
	{
		Id=151;
		addStartNpc(ELLIAS);
		addTalkId(ELLIAS, YOHANES);
		addKillId(MOBS);
		registerQuestItems(POISON_SAC, FEVER_MEDICINE);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs != null) && evt.equalsIgnoreCase("elias_q0259_03.htm"))
		{
			qs.startQuest();
			return evt;
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (npc.getId() == YOHANES)
		{
			if (qs.isCond(2) && hasQuestItems(player, POISON_SAC))
			{
				qs.setCond(3, true);
				takeItems(player, POISON_SAC, -1);
				giveItems(player, FEVER_MEDICINE, 1);
				htmltext = "yohan_q0259_01.html";
			}
			else if (qs.isCond(3) && hasQuestItems(player, FEVER_MEDICINE))
			{
				htmltext = "yohan_q0259_02.html";
			}
			
			return htmltext;
		}
		
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				htmltext = (player.getLevel() >= MIN_LEVEL) ? "elias_q0259_02.htm" : "elias_q0259_01.htm";
				break;
			}
			case Phase.STARTED:
			{
				if (qs.isCond(3) && hasQuestItems(player, FEVER_MEDICINE))
				{
					
					Quest newbieGuide = Guide;
					if (newbieGuide != null)
					{
						QuestState newbieGuideQs = newbieGuide.getQuestState(player, true);
						if (!haveNRMemo(newbieGuideQs, GUIDE_MISSION))
						{
							setNRMemo(newbieGuideQs, GUIDE_MISSION);
							setNRMemoState(newbieGuideQs, GUIDE_MISSION, 100000);
							showOnScreenMsg(player, NpcStringId.LAST_DUTY_COMPLETE_N_GO_FIND_THE_NEWBIE_GUIDE, 2, 5000);
						}
						else if (((getNRMemoState(newbieGuideQs, GUIDE_MISSION) % 100000000) / 10000000) != 1)
						{
							setNRMemo(newbieGuideQs, GUIDE_MISSION);
							setNRMemoState(newbieGuideQs, GUIDE_MISSION, getNRMemoState(newbieGuideQs, GUIDE_MISSION) + 10000000);
							showOnScreenMsg(player, NpcStringId.LAST_DUTY_COMPLETE_N_GO_FIND_THE_NEWBIE_GUIDE, 2, 5000);
						}
						
						newbieGuideQs.setState(Phase.COMPLETED);
					}
					
					giveItems(player, ROUND_SHIELD, 1);
					addExpAndSp(player, 13106, 613);
					qs.exitQuest(false, true);
					htmltext = "elias_q0259_06.html";
				}
				else if (qs.isCond(2) && hasQuestItems(player, POISON_SAC))
				{
					htmltext = "elias_q0259_05.html";
				}
				else
				{
					htmltext = "elias_q0259_04.html";
				}
				break;
			}
			case Phase.COMPLETED:
			{
				htmltext = getAlreadyCompletedMsg(player);
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs != null) && qs.isCond(1) && (getRandom(5) == 0))
		{
			giveItems(killer, POISON_SAC, 1);
			qs.setCond(2, true);
		}
	}
}
