#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00265_BondsOfSlavery : Quest
{
	
	private const int KRISTIN = 30357;
	
	
	private const int IMP = 20004;
	private const int IMP_ELDER = 20005;
	
	
	private const int IMP_SHACKLES = 1368;
	private static readonly ItemHolder SPIRITSHOTS_NO_GRADE_FOR_ROOKIES = new ItemHolder(5790, 3000);
	private static readonly ItemHolder SOULSHOTS_NO_GRADE_FOR_ROOKIES = new ItemHolder(5789, 6000);
	
	
	private const int MIN_LEVEL = 6;
	private const int GUIDE_MISSION = 41;
	private const int SOULSHOT_REWARD_FLAG = 57;
	
	public Q00265_BondsOfSlavery()
	{
		Id=265;
		addStartNpc(KRISTIN);
		addTalkId(KRISTIN);
		addKillId(IMP, IMP_ELDER);
		registerQuestItems(IMP_SHACKLES);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		switch (evt)
		{
			case "30357-04.htm":
			{
				if (qs.isCreated() && (player.getRace() == Race.DARK_ELF) && (player.getLevel() >= MIN_LEVEL))
				{
					qs.startQuest();
					return evt;
				}
				break;
			}
			case "30357-07.html":
			{
				if (qs.isStarted())
				{
					qs.exitQuest(true, true);
					return evt;
				}
				break;
			}
			case "30357-08.html":
			{
				return evt;
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			if (player.getRace() != Race.DARK_ELF)
			{
				return "30357-01.html";
			}
			
			return (player.getLevel() >= MIN_LEVEL) ? "30357-03.htm" : "30357-02.html";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		long shackles = getQuestItemsCount(player, IMP_SHACKLES);
		if (shackles == 0)
		{
			return "30357-05.html";
		}
		
		giveAdena(player, (shackles * 12) + ((shackles >= 10) ? 500 : 0), true);
		takeItems(player, IMP_SHACKLES, -1);
		
		if ((player.getLevel() < 25) && (getOneTimeQuestFlag(player, SOULSHOT_REWARD_FLAG) == 0))
		{
			if (player.isMageClass())
			{
				giveItems(player, SPIRITSHOTS_NO_GRADE_FOR_ROOKIES);
				player.Sounds.Add("tutorial_voice_027");
			}
			else
			{
				giveItems(player, SOULSHOTS_NO_GRADE_FOR_ROOKIES);
				player.Sounds.Add("tutorial_voice_026");
			}
			
			setOneTimeQuestFlag(player, SOULSHOT_REWARD_FLAG, 1);
		}
		
		
		Quest newbieGuide = Guide;
		if (newbieGuide != null)
		{
			QuestState newbieGuideQs = newbieGuide.getQuestState(player, true);
			if (!haveNRMemo(newbieGuideQs, GUIDE_MISSION))
			{
				setNRMemo(newbieGuideQs, GUIDE_MISSION);
				setNRMemoState(newbieGuideQs, GUIDE_MISSION, 1000);
				showOnScreenMsg(player, NpcStringId.ACQUISITION_OF_SOULSHOT_FOR_BEGINNERS_COMPLETE_N_GO_FIND_THE_NEWBIE_GUIDE, 2, 5000);
			}
			else
			{
				int memoState = getNRMemoState(newbieGuideQs, GUIDE_MISSION);
				if (((memoState % 10000) / 1000) != 1)
				{
					setNRMemoState(newbieGuideQs, GUIDE_MISSION, memoState + 1000);
					showOnScreenMsg(player, NpcStringId.ACQUISITION_OF_SOULSHOT_FOR_BEGINNERS_COMPLETE_N_GO_FIND_THE_NEWBIE_GUIDE, 2, 5000);
				}
			}
		}
		
		return "30357-06.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		int npcId = npc.getId();
		if (getRandom(10) >= ((npcId == IMP_ELDER) ? 6 : 5))
		{
			return;
		}
		
		
		QuestState qs = (npcId == IMP_ELDER) ? getRandomPartyMemberState(killer, -1, 1, npc) : getQuestState(killer, false);
		if ((qs == null) || !qs.isStarted())
		{
			return;
		}
		
		Player member = qs.getPlayer();
		giveItems(member, IMP_SHACKLES, 1);
		member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
}
