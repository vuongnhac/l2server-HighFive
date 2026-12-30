#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00603_DaimonTheWhiteEyedPart1 : Quest
{
	
	private const int EYE_OF_ARGOS = 31683;
	
	
	private static readonly Dictionary<int,int> TABLET_CONDS = new();
	static Q00603_DaimonTheWhiteEyedPart1(){
		TABLET_CONDS.Add(31548, 1);
		TABLET_CONDS.Add(31549, 2);
		TABLET_CONDS.Add(31550, 3);
		TABLET_CONDS.Add(31551, 4);
		TABLET_CONDS.Add(31552, 5);
	
		MONSTER_CHANCES.Add(21297, 0.5); 
		MONSTER_CHANCES.Add(21299, 0.519); 
		MONSTER_CHANCES.Add(21304, 0.673); 
	}
	
	
	private const int SPIRIT_OF_DARKNESS = 7190;
	private const int BROKEN_CRYSTAL = 7191;
	
	
	private static readonly Dictionary<int, Double> MONSTER_CHANCES = new();
	
	
	
	private const int UNFINISHED_CRYSTAL = 7192;
	
	
	private const int MIN_LEVEL = 73;
	private const int REQUIRED_SPIRITS = 200;
	
	public Q00603_DaimonTheWhiteEyedPart1()
	{
		Id=603;
		addStartNpc(EYE_OF_ARGOS);
		addTalkId(EYE_OF_ARGOS);
		foreach (int tablet in TABLET_CONDS.Keys.ToArray())
		{
			addTalkId(tablet);
		}
		
		addKillId(MONSTER_CHANCES.Keys.ToArray());
		registerQuestItems(SPIRIT_OF_DARKNESS, BROKEN_CRYSTAL);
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
			case "31683-03.htm":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL))
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "31548-02.html":
			case "31549-02.html":
			case "31550-02.html":
			case "31551-02.html":
			case "31552-02.html":
			{
				if (TABLET_CONDS.TryGetValue(npc.getId(),out var tabletCond) && qs.isCond(tabletCond))
				{
					giveItems(player, BROKEN_CRYSTAL, 1);
					qs.setCond(tabletCond + 1, true);
					htmltext = evt;
				}
				break;
			}
			case "31683-06.html":
			{
				if (qs.isCond(6) && (getQuestItemsCount(player, BROKEN_CRYSTAL) >= 5))
				{
					takeItems(player, BROKEN_CRYSTAL, -1);
					qs.setCond(7, true);
					htmltext = evt;
				}
				break;
			}
			case "31683-10.html":
			{
				if (qs.isCond(8))
				{
					if (getQuestItemsCount(player, SPIRIT_OF_DARKNESS) >= REQUIRED_SPIRITS)
					{
						takeItems(player, SPIRIT_OF_DARKNESS, -1);
						giveItems(player, UNFINISHED_CRYSTAL, 1);
						qs.exitQuest(true, true);
						htmltext = evt;
					}
					else
					{
						htmltext = "31683-11.html";
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		QuestState qs = getQuestState(talker, true);
		int npcId = npc.getId();
		string htmltext = getNoQuestMsg(talker);
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				if (npcId == EYE_OF_ARGOS)
				{
					htmltext = ((talker.getLevel() < MIN_LEVEL) ? "31683-02.html" : "31683-01.htm");
				}
				break;
			}
			case Phase.STARTED:
			{
				if (npcId == EYE_OF_ARGOS)
				{
					switch (qs.getCond())
					{
						case 1:
						case 2:
						case 3:
						case 4:
						case 5:
						{
							htmltext = "31683-04.html";
							break;
						}
						case 6:
						{
							htmltext = "31683-05.html";
							break;
						}
						case 7:
						{
							htmltext = "31683-07.html";
							break;
						}
						case 8:
						{
							htmltext = "31683-08.html";
							break;
						}
					}
				}
				else
				{
					if (TABLET_CONDS.TryGetValue(npcId,out var tabletCond))
					{
						if (qs.isCond(tabletCond))
						{
							htmltext = npcId + "-01.html";
						}
						else if (qs.getCond() > tabletCond)
						{
							htmltext = npcId + "-03.html";
						}
					}
				}
				break;
			}
			case Phase.COMPLETED:
			{
				htmltext = getAlreadyCompletedMsg(talker);
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(killer, 7, 3, npc);
		if (qs == null)
		{
			return;
		}
		
		if (giveItemRandomly(qs.getPlayer(), npc, SPIRIT_OF_DARKNESS, 1, REQUIRED_SPIRITS, MONSTER_CHANCES[npc.getId()], true))
		{
			qs.setCond(8, true);
		}
	}
}
