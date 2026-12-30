#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00169_OffspringOfNightmares : Quest
{
	
	private const int VLASTY = 30145;
	
	
	private const int LESSER_DARK_HORROR = 20025;
	private const int DARK_HORROR = 20105;
	
	
	private const int BONE_GAITERS = 31;
	private const int CRACKED_SKULL = 1030;
	private const int PERFECT_SKULL = 1031;
	
	
	private const int MIN_LEVEL = 15;
	private const int GUIDE_MISSION = 41;
	
	public Q00169_OffspringOfNightmares()
	{
		Id=169;
		addStartNpc(VLASTY);
		addTalkId(VLASTY);
		addKillId(LESSER_DARK_HORROR, DARK_HORROR);
		registerQuestItems(CRACKED_SKULL, PERFECT_SKULL);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("vlasti_q0326_04.htm"))
		{
			qs.startQuest();
			return evt;
		}
		
		if (!evt.Equals("vlasti_q0326_08.html") || !qs.isCond(2) || !hasQuestItems(player, PERFECT_SKULL))
		{
			return null;
		}
		
		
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
		
		giveItems(player, BONE_GAITERS, 1);
		addExpAndSp(player, 17475, 818);
		giveAdena(player, 17030 + (10 * getQuestItemsCount(player, CRACKED_SKULL)), true);
		qs.exitQuest(false, true);
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				htmltext = (player.getRace() == Race.DARK_ELF) ? (player.getLevel() >= MIN_LEVEL) ? "vlasti_q0326_03.htm" : "vlasti_q0326_02.htm" : "vlasti_q0326_00.htm";
				break;
			}
			case Phase.STARTED:
			{
				if (hasQuestItems(player, CRACKED_SKULL) && !hasQuestItems(player, PERFECT_SKULL))
				{
					htmltext = "vlasti_q0326_06.html";
				}
				else if (qs.isCond(2) && hasQuestItems(player, PERFECT_SKULL))
				{
					htmltext = "vlasti_q0326_07.html";
				}
				else if (!hasQuestItems(player, CRACKED_SKULL, PERFECT_SKULL))
				{
					htmltext = "vlasti_q0326_05.html";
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
		if ((qs == null) || !qs.isStarted())
		{
			return;
		}
		
		if ((getRandom(10) > 7) && !hasQuestItems(killer, PERFECT_SKULL))
		{
			giveItems(killer, PERFECT_SKULL, 1);
			qs.setCond(2, true);
		}
		else if (getRandom(10) > 4)
		{
			giveItems(killer, CRACKED_SKULL, 1);
			killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
