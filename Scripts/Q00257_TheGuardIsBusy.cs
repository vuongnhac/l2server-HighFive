#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00257_TheGuardIsBusy : Quest
{
	public record MobDrop(int random,int chance,int id,long count):ItemHolder(id,count){public bool getDrop()=>getRandom(random)<chance;}
private const int GILBERT = 30039;
	
	
	private static readonly Dictionary<int, List<MobDrop>> MONSTERS = new();
	
	
	private const int GLUDIO_LORDS_MARK = 1084;
	private const int ORC_AMULET = 752;
	private const int ORC_NECKLACE = 1085;
	private const int WEREWOLF_FANG = 1086;
	static Q00257_TheGuardIsBusy()
 {
		MONSTERS.Add(20006, Arrays.asList(new MobDrop(10, 2, ORC_AMULET, 2), new MobDrop(10, 10, ORC_AMULET, 1))); 
		MONSTERS.Add(20093, Arrays.asList(new MobDrop(100, 85, ORC_NECKLACE, 1))); 
		MONSTERS.Add(20096, Arrays.asList(new MobDrop(100, 95, ORC_NECKLACE, 1))); 
		MONSTERS.Add(20098, Arrays.asList(new MobDrop(100, 100, ORC_NECKLACE, 1))); 
		MONSTERS.Add(20130, Arrays.asList(new MobDrop(10, 7, ORC_AMULET, 1))); 
		MONSTERS.Add(20131, Arrays.asList(new MobDrop(10, 9, ORC_AMULET, 1))); 
		MONSTERS.Add(20132, Arrays.asList(new MobDrop(10, 7, WEREWOLF_FANG, 1))); 
		MONSTERS.Add(20342, Arrays.asList(new MobDrop(0, 1, WEREWOLF_FANG, 1))); 
		MONSTERS.Add(20343, Arrays.asList(new MobDrop(100, 85, WEREWOLF_FANG, 1))); 
	}
	private static readonly ItemHolder SPIRITSHOTS_NO_GRADE_FOR_ROOKIES = new ItemHolder(5790, 3000);
	private static readonly ItemHolder SOULSHOTS_NO_GRADE_FOR_ROOKIES = new ItemHolder(5789, 6000);
	
	
	private const int MIN_LEVEL = 6;
	private const int GUIDE_MISSION = 41;
	
	public Q00257_TheGuardIsBusy()
	{
		Id=257;
		addStartNpc(GILBERT);
		addTalkId(GILBERT);
		addKillId(MONSTERS.Keys.ToArray());
		registerQuestItems(ORC_AMULET, GLUDIO_LORDS_MARK, ORC_NECKLACE, WEREWOLF_FANG);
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
			case "30039-03.htm":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL))
				{
					qs.startQuest();
					giveItems(player, GLUDIO_LORDS_MARK, 1);
					htmltext = evt;
				}
				break;
			}
			case "30039-05.html":
			{
				if (qs.isStarted())
				{
					qs.exitQuest(true, true);
					htmltext = evt;
				}
				break;
			}
			case "30039-06.html":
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
		string htmltext = getNoQuestMsg(player);
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				htmltext = (player.getLevel() >= MIN_LEVEL) ? "30039-02.htm" : "30039-01.html";
				break;
			}
			case Phase.STARTED:
			{
				if (!hasAtLeastOneQuestItem(player, ORC_AMULET, ORC_NECKLACE, WEREWOLF_FANG))
				{
					htmltext = "30039-04.html";
					break;
				}
				
				long amulets = getQuestItemsCount(player, ORC_AMULET);
				long common = getQuestItemsCount(player, ORC_NECKLACE, WEREWOLF_FANG);
				giveAdena(player, ((amulets * 10) + (common * 20) + (((amulets + common) >= 10) ? 1000 : 0)), true);
				takeItems(player, -1, ORC_AMULET, ORC_NECKLACE, WEREWOLF_FANG);
				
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
					else if (((getNRMemoState(newbieGuideQs, GUIDE_MISSION) % 10000) / 1000) != 1)
					{
						setNRMemo(newbieGuideQs, GUIDE_MISSION);
						setNRMemoState(newbieGuideQs, GUIDE_MISSION, getNRMemoState(newbieGuideQs, GUIDE_MISSION) + 1000);
						showOnScreenMsg(player, NpcStringId.ACQUISITION_OF_SOULSHOT_FOR_BEGINNERS_COMPLETE_N_GO_FIND_THE_NEWBIE_GUIDE, 2, 5000);
					}
				}
				
				htmltext = "30039-07.html";
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override bool checkPartyMember(Player member, Npc npc)
	{
		QuestState qs = getQuestState(member, false);
		return (qs != null) && qs.isStarted() && hasQuestItems(member, GLUDIO_LORDS_MARK);
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		Player member = getRandomPartyMember(killer, npc);
		if (member == null)
		{
			return;
		}
		
		foreach (MobDrop drop in MONSTERS[npc.getId()])
		{
			if (drop.getDrop())
			{
				giveItems(member, drop);
				member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
				break;
			}
		}
	}
}
