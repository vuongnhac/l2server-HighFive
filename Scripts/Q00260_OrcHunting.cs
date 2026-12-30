#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00260_OrcHunting : Quest
{
	
	private const int RAYEN = 30221;
	
	
	private const int ORC_AMULET = 1114;
	private const int ORC_NECKLACE = 1115;
	private static readonly ItemHolder SPIRITSHOTS_NO_GRADE_FOR_ROOKIES = new ItemHolder(5790, 3000);
	private static readonly ItemHolder SOULSHOTS_NO_GRADE_FOR_ROOKIES = new ItemHolder(5789, 6000);
	
	
	private static readonly Dictionary<int,int> MONSTERS = new();
	static Q00260_OrcHunting()
 {
		MONSTERS.Add(20468, ORC_AMULET); 
		MONSTERS.Add(20469, ORC_AMULET); 
		MONSTERS.Add(20470, ORC_AMULET); 
		MONSTERS.Add(20471, ORC_NECKLACE); 
		MONSTERS.Add(20472, ORC_NECKLACE); 
		MONSTERS.Add(20473, ORC_NECKLACE); 
	}
	
	
	private const int MIN_LEVEL = 6;
	private const int GUIDE_MISSION = 41;
	
	public Q00260_OrcHunting()
	{
		Id=260;
		addStartNpc(RAYEN);
		addTalkId(RAYEN);
		addKillId(MONSTERS.Keys.ToArray());
		registerQuestItems(ORC_AMULET, ORC_NECKLACE);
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
			case "30221-04.htm":
			{
				if (qs.isCreated() && (player.getRace() == Race.ELF) && (player.getLevel() >= MIN_LEVEL))
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "30221-07.html":
			{
				if (qs.isStarted())
				{
					qs.exitQuest(true, true);
					htmltext = evt;
				}
				break;
			}
			case "30221-08.html":
			{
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
			if (player.getRace() != Race.ELF)
			{
				return "30221-01.html";
			}
			
			return (player.getLevel() >= MIN_LEVEL) ? "30221-03.htm" : "30221-02.html";
		}
		
		if (qs.isStarted())
		{
			int[] itemIds = getRegisteredItemIds();
			if (!hasAtLeastOneQuestItem(player, itemIds))
			{
				return "30221-05.html";
			}
			
			long amulets = getQuestItemsCount(player, ORC_AMULET);
			long necklaces = getQuestItemsCount(player, ORC_NECKLACE);
			giveAdena(player, ((amulets * 12) + (necklaces * 30) + (((amulets + necklaces) >= 10) ? 1000 : 0)), true);
			takeItems(player, -1, itemIds);
			
			if ((player.getLevel() < 25) && (getOneTimeQuestFlag(player, 57) == 0))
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
				
				setOneTimeQuestFlag(player, 57, 1);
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
						setNRMemo(newbieGuideQs, GUIDE_MISSION);
						setNRMemoState(newbieGuideQs, GUIDE_MISSION, memoState + 1000);
						showOnScreenMsg(player, NpcStringId.ACQUISITION_OF_SOULSHOT_FOR_BEGINNERS_COMPLETE_N_GO_FIND_THE_NEWBIE_GUIDE, 2, 5000);
					}
				}
			}
			
			return "30221-06.html";
		}
		
		return getNoQuestMsg(player);
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(killer, -1, 1, npc);
		if ((qs == null) || (getRandom(10) <= 4))
		{
			return;
		}
		
		Player member = qs.getPlayer();
		giveItems(member, MONSTERS[npc.getId()], 1);
		member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
}
