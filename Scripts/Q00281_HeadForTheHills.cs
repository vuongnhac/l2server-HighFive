#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00281_HeadForTheHills : Quest
{
	
	private const int MERCELA = 32173;
	
	
	private const int CLAWS = 9796;
	
	
	private static readonly Dictionary<int,int> MONSTERS = new();
	
	
	private static readonly int[] REWARDS =
	{
		115, 
		876, 
		907, 
		22, 
		428, 
		1100, 
		29, 
		463, 
		1103, 
	};
	private const int SCROLL_OF_ESCAPE = 736;
	private static readonly ItemHolder SOULSHOTS_NO_GRADE_FOR_ROOKIES = new ItemHolder(5789, 6000);
	private static readonly ItemHolder SPIRITSHOTS_NO_GRADE_FOR_ROOKIES = new ItemHolder(5790, 3000);
	static Q00281_HeadForTheHills()
 {
		MONSTERS.Add(22234, 390); 
		MONSTERS.Add(22235, 450); 
		MONSTERS.Add(22236, 650); 
		MONSTERS.Add(22237, 720); 
		MONSTERS.Add(22238, 920); 
		MONSTERS.Add(22239, 990); 
	}
	
	
	private const int MIN_LEVEL = 6;
	private const int GUIDE_MISSION = 41;
	private const int SOULSHOT_REWARD_FLAG = 57;
	private const int CLAWS_COUNT = 50;
	
	public Q00281_HeadForTheHills()
	{
		Id=281;
		addStartNpc(MERCELA);
		addTalkId(MERCELA);
		addKillId(MONSTERS.Keys.ToArray());
		registerQuestItems(CLAWS);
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
			case "32173-03.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					break;
				}
				
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "32173-06.html":
			{
				if (!qs.isStarted())
				{
					break;
				}
				
				if (!hasQuestItems(player, CLAWS))
				{
					htmltext = "32173-07.html";
					break;
				}
				
				long claws = getQuestItemsCount(player, CLAWS);
				giveAdena(player, ((claws * 23) + ((claws >= 10) ? 400 : 0)), true);
				takeItems(player, CLAWS, -1);
				rewardNewbieSupport(player);
				htmltext = evt;
				break;
			}
			case "32173-08.html":
			{
				htmltext = evt;
				break;
			}
			case "32173-09.html":
			{
				if (!qs.isStarted())
				{
					break;
				}
				
				qs.exitQuest(true, true);
				htmltext = evt;
				break;
			}
			case "32173-11.html":
			{
				if (!qs.isStarted())
				{
					break;
				}
				
				if (getQuestItemsCount(player, CLAWS) < CLAWS_COUNT)
				{
					htmltext = "32173-10.html";
					break;
				}
				
				giveItems(player, (getRandom(1000) <= 360) ? REWARDS[getRandom(REWARDS.Length)] : SCROLL_OF_ESCAPE, 1);
				takeItems(player, CLAWS, CLAWS_COUNT);
				rewardNewbieSupport(player);
				htmltext = evt;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			return (player.getLevel() >= MIN_LEVEL) ? "32173-01.htm" : "32173-02.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		return hasQuestItems(player, CLAWS) ? "32173-05.html" : "32173-04.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isStarted() || (getRandom(1000) > MONSTERS[npc.getId()]))
		{
			return;
		}
		
		giveItems(killer, CLAWS, 1);
		killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
	
	
	private void rewardNewbieSupport(Player player)
	{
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
		if (newbieGuide == null)
		{
			return;
		}
		
		QuestState newbieGuideQs = newbieGuide.getQuestState(player, true);
		if (!haveNRMemo(newbieGuideQs, GUIDE_MISSION))
		{
			setNRMemo(newbieGuideQs, GUIDE_MISSION);
			setNRMemoState(newbieGuideQs, GUIDE_MISSION, 1000);
		}
		else
		{
			int memoState = getNRMemoState(newbieGuideQs, GUIDE_MISSION);
			if (((memoState % 10000) / 1000) == 1)
			{
				return;
			}
			
			setNRMemoState(newbieGuideQs, GUIDE_MISSION, memoState + 1000);
		}
		
		showOnScreenMsg(player, NpcStringId.ACQUISITION_OF_SOULSHOT_FOR_BEGINNERS_COMPLETE_N_GO_FIND_THE_NEWBIE_GUIDE, 2, 5000);
	}
}
