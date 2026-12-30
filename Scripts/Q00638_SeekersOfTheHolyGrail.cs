#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00638_SeekersOfTheHolyGrail : Quest
{
	
	private const int INNOCENTIN = 31328;
	
	
	private const int TOTEM = 8068;
	private const int ANTEROOM_KEY = 8273;
	private const int CHAPEL_KEY = 8274;
	private const int KEY_OF_DARKNESS = 8275;
	
	
	private const int MIN_LEVEL = 73;
	private const int TOTEMS_REQUIRED_COUNT = 2000;
	
	
	private const int SCROLL_ENCHANT_W_S = 959;
	private const int SCROLL_ENCHANT_A_S = 960;
	
	
	private static readonly Dictionary<int,int> TOTEM_CHANCES = new();
	
	
	private static readonly Dictionary<int, int[]> KEY_DROPS = new();
	static Q00638_SeekersOfTheHolyGrail()
 {
		TOTEM_CHANCES.Add(22136, 55); 
		TOTEM_CHANCES.Add(22137, 6); 
		TOTEM_CHANCES.Add(22138, 6); 
		TOTEM_CHANCES.Add(22139, 54); 
		TOTEM_CHANCES.Add(22140, 54); 
		TOTEM_CHANCES.Add(22141, 55); 
		TOTEM_CHANCES.Add(22142, 54); 
		TOTEM_CHANCES.Add(22143, 62); 
		TOTEM_CHANCES.Add(22144, 54); 
		TOTEM_CHANCES.Add(22145, 53); 
		TOTEM_CHANCES.Add(22146, 54); 
		TOTEM_CHANCES.Add(22147, 55); 
		TOTEM_CHANCES.Add(22148, 45); 
		TOTEM_CHANCES.Add(22149, 54); 
		TOTEM_CHANCES.Add(22150, 46); 
		TOTEM_CHANCES.Add(22151, 62); 
		TOTEM_CHANCES.Add(22152, 55); 
		TOTEM_CHANCES.Add(22153, 54); 
		TOTEM_CHANCES.Add(22154, 53); 
		TOTEM_CHANCES.Add(22155, 75); 
		TOTEM_CHANCES.Add(22156, 67); 
		TOTEM_CHANCES.Add(22157, 66); 
		TOTEM_CHANCES.Add(22158, 67); 
		TOTEM_CHANCES.Add(22159, 75); 
		TOTEM_CHANCES.Add(22160, 67); 
		TOTEM_CHANCES.Add(22161, 78); 
		TOTEM_CHANCES.Add(22162, 67); 
		TOTEM_CHANCES.Add(22163, 87); 
		TOTEM_CHANCES.Add(22164, 67); 
		TOTEM_CHANCES.Add(22165, 66); 
		TOTEM_CHANCES.Add(22166, 66); 
		TOTEM_CHANCES.Add(22167, 75); 
		TOTEM_CHANCES.Add(22168, 66); 
		TOTEM_CHANCES.Add(22169, 78); 
		TOTEM_CHANCES.Add(22170, 67); 
		TOTEM_CHANCES.Add(22171, 87); 
		TOTEM_CHANCES.Add(22172, 78); 
		TOTEM_CHANCES.Add(22173, 66); 
		TOTEM_CHANCES.Add(22174, 67); 
		TOTEM_CHANCES.Add(22175, 3); 
		TOTEM_CHANCES.Add(22176, 3); 
		TOTEM_CHANCES.Add(22194, 6); 
		
		KEY_DROPS.Add(22140, new int[]
		{
			ANTEROOM_KEY,
			100,
			6
		}); 
		KEY_DROPS.Add(22142, new int[]
		{
			CHAPEL_KEY,
			100,
			1
		}); 
		KEY_DROPS.Add(22143, new int[]
		{
			CHAPEL_KEY,
			100,
			1
		}); 
		KEY_DROPS.Add(22146, new int[]
		{
			KEY_OF_DARKNESS,
			10,
			1
		}); 
		KEY_DROPS.Add(22149, new int[]
		{
			ANTEROOM_KEY,
			100,
			6
		}); 
		KEY_DROPS.Add(22151, new int[]
		{
			KEY_OF_DARKNESS,
			10,
			1
		}); 
	}
	
	public Q00638_SeekersOfTheHolyGrail()
	{
		Id=638;
		addStartNpc(INNOCENTIN);
		addTalkId(INNOCENTIN);
		addKillId(TOTEM_CHANCES.Keys.ToArray());
		registerQuestItems(TOTEM);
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
			case "31328-03.htm":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL))
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "31328-06.html":
			{
				if (qs.isStarted())
				{
					htmltext = evt;
				}
				break;
			}
			case "reward":
			{
				if (qs.isStarted() && (getQuestItemsCount(player, TOTEM) >= TOTEMS_REQUIRED_COUNT))
				{
					if (getRandom(100) < 80)
					{
						if (getRandomBoolean())
						{
							giveItems(player, SCROLL_ENCHANT_A_S, 1);
						}
						else
						{
							giveItems(player, SCROLL_ENCHANT_W_S, 1);
						}
						
						htmltext = "31328-07.html";
					}
					else
					{
						giveAdena(player, 3576000, true);
						htmltext = "31328-08.html";
					}
					
					takeItems(player, TOTEM, TOTEMS_REQUIRED_COUNT);
				}
				break;
			}
			case "31328-09.html":
			{
				if (qs.isStarted())
				{
					qs.exitQuest(true, true);
					htmltext = "31328-09.html";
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
		if (qs.isCreated())
		{
			htmltext = ((player.getLevel() >= MIN_LEVEL) ? "31328-01.htm" : "31328-02.htm");
		}
		else if (qs.isStarted())
		{
			htmltext = ((getQuestItemsCount(player, TOTEM) >= TOTEMS_REQUIRED_COUNT) ? "31328-04.html" : "31328-05.html");
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(killer, -1, 2, npc);
		if (qs == null)
		{
			return;
		}
		
		Player member = qs.getPlayer();
		int npcId = npc.getId();
		giveItemRandomly(member, npc, TOTEM, 1, 0, TOTEM_CHANCES[npcId] / 100.0, true);
		
		
		if (KEY_DROPS.TryGetValue(npcId,out var key) && (getRandom(100) < key[1]))
		{
			npc.dropItem(member, key[0], key[2]);
		}
	}
}
