#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00273_InvadersOfTheHolyLand : Quest
{
	
	private const int VARKEES = 30566;
	
	
	private const int RAKECLAW_IMP = 20311;
	private const int RAKECLAW_IMP_HUNTER = 20312;
	private const int RAKECLAW_IMP_CHIEFTAIN = 20313;
	
	
	private static readonly Dictionary<int,int> MONSTERS = new();
	static Q00273_InvadersOfTheHolyLand()
 {
		MONSTERS.Add(RAKECLAW_IMP, 90);
		MONSTERS.Add(RAKECLAW_IMP_HUNTER, 87);
		MONSTERS.Add(RAKECLAW_IMP_CHIEFTAIN, 77);
	}
	
	
	private const int BLACK_SOULSTONE = 1475;
	private const int RED_SOULSTONE = 1476;
	private static readonly ItemHolder SOULSHOTS_NO_GRADE_FOR_ROOKIES = new ItemHolder(5789, 6000);
	
	
	private const int MIN_LEVEL = 6;
	private const int GUIDE_MISSION = 41;
	private const int SOULSHOT_REWARD_FLAG = 57;
	private const int BONUS_COUNT = 10;
	
	public Q00273_InvadersOfTheHolyLand()
	{
		Id=273;
		addStartNpc(VARKEES);
		addTalkId(VARKEES);
		addKillId(MONSTERS.Keys.ToArray());
		registerQuestItems(BLACK_SOULSTONE, RED_SOULSTONE);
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
			case "30566-04.htm":
			{
				if (qs.isCreated() && (player.getRace() == Race.ORC) && (player.getLevel() >= MIN_LEVEL))
				{
					qs.startQuest();
					return evt;
				}
				break;
			}
			case "30566-08.html":
			{
				if (qs.isStarted())
				{
					qs.exitQuest(true, true);
					return evt;
				}
				break;
			}
			case "30566-09.html":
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
			if (player.getRace() != Race.ORC)
			{
				return "30566-01.htm";
			}
			
			return (player.getLevel() >= MIN_LEVEL) ? "30566-03.htm" : "30566-02.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		long black = getQuestItemsCount(player, BLACK_SOULSTONE);
		long red = getQuestItemsCount(player, RED_SOULSTONE);
		if ((black + red) == 0)
		{
			return "30566-05.html";
		}
		
		
		long bonus;
		if (red >= BONUS_COUNT)
		{
			bonus = 1800;
		}
		else if ((red == 0) && (black >= BONUS_COUNT))
		{
			bonus = 1500;
		}
		else
		{
			bonus = 0;
		}
		
		giveAdena(player, (red * 10) + (black * 3) + bonus, true);
		takeItems(player, -1, BLACK_SOULSTONE, RED_SOULSTONE);
		
		if ((player.getLevel() < 25) && (getOneTimeQuestFlag(player, SOULSHOT_REWARD_FLAG) == 0))
		{
			giveItems(player, SOULSHOTS_NO_GRADE_FOR_ROOKIES);
			player.Sounds.Add("tutorial_voice_026");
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
		
		return (red > 0) ? "30566-07.html" : "30566-06.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		int npcId = npc.getId();
		QuestState qs = (npcId == RAKECLAW_IMP) ? getQuestState(killer, false) : getRandomPartyMemberState(killer, -1, 1, npc);
		if ((qs == null) || !qs.isStarted())
		{
			return;
		}
		
		Player member = qs.getPlayer();
		giveItems(member, (getRandom(100) <= MONSTERS[npcId]) ? BLACK_SOULSTONE : RED_SOULSTONE, 1);
		member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
}
