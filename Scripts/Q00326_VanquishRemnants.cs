#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00326_VanquishRemnants : Quest
{
	
	private const int LEOPOLD = 30435;
	
	
	private const int RED_CROSS_BADGE = 1359;
	private const int BLUE_CROSS_BADGE = 1360;
	private const int BLACK_CROSS_BADGE = 1361;
	private const int BLACK_LION_MARK = 1369;
	
	
	private static readonly Dictionary<int, int[]> MONSTERS = new();
	
	static Q00326_VanquishRemnants()
 {
		MONSTERS.Add(20053, new int[] {61, RED_CROSS_BADGE}); 
		MONSTERS.Add(20058, new int[] {61, RED_CROSS_BADGE}); 
		MONSTERS.Add(20061, new int[] {57, BLUE_CROSS_BADGE}); 
		MONSTERS.Add(20063, new int[] {63, BLUE_CROSS_BADGE}); 
		MONSTERS.Add(20066, new int[] {59, BLACK_CROSS_BADGE}); 
		MONSTERS.Add(20436, new int[] {55, BLUE_CROSS_BADGE}); 
		MONSTERS.Add(20437, new int[] {59, RED_CROSS_BADGE}); 
		MONSTERS.Add(20438, new int[] {60, BLACK_CROSS_BADGE}); 
		MONSTERS.Add(20439, new int[] {62, BLUE_CROSS_BADGE}); 
	}
	
	
	
	private const int MIN_LEVEL = 21;
	
	public Q00326_VanquishRemnants()
	{
		Id=326;
		addStartNpc(LEOPOLD);
		addTalkId(LEOPOLD);
		addKillId(MONSTERS.Keys.ToArray());
		registerQuestItems(RED_CROSS_BADGE, BLUE_CROSS_BADGE, BLACK_CROSS_BADGE);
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
			case "leopold_q0326_03.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "leopold_q0326_07.html":
			{
				qs.exitQuest(true, true);
				htmltext = evt;
				break;
			}
			case "leopold_q0326_08.html":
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
			return (player.getLevel() >= MIN_LEVEL) ? "leopold_q0326_02.htm" : "leopold_q0326_01.htm";
		}
		
		if (!qs.isStarted())
		{
			return null;
		}
		
		long redBadges = getQuestItemsCount(player, RED_CROSS_BADGE);
		long blueBadges = getQuestItemsCount(player, BLUE_CROSS_BADGE);
		long blackBadges = getQuestItemsCount(player, BLACK_CROSS_BADGE);
		long sum = redBadges + blueBadges + blackBadges;
		if (sum == 0)
		{
			return "leopold_q0326_04.html";
		}
		
		
		bool hadLionMark = hasQuestItems(player, BLACK_LION_MARK);
		if ((sum >= 100) && !hadLionMark)
		{
			giveItems(player, BLACK_LION_MARK, 1);
		}
		
		giveAdena(player, ((redBadges * 46) + (blueBadges * 52) + (blackBadges * 58) + ((sum >= 10) ? 4320 : 0)), true);
		takeItems(player, -1, RED_CROSS_BADGE, BLUE_CROSS_BADGE, BLACK_CROSS_BADGE);
		return (sum < 100) ? "leopold_q0326_05.html" : hadLionMark ? "leopold_q0326_09.html" : "leopold_q0326_06.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isStarted() || !LocationUtil.checkIfInRange(1500, npc, killer, false))
		{
			return;
		}
		
		int[] drop = MONSTERS[npc.getId()];
		if (getRandom(100) < drop[0])
		{
			giveItems(killer, drop[1], 1);
			killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
