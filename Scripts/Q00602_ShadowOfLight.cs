#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00602_ShadowOfLight : Quest
{
	
	private const int EYE_OF_ARGOS = 31683;
	
	
	private const int EYE_OF_DARKNESS = 7189;
	
	
	private const int MIN_LEVEL = 68;
	private const int REQUIRED_EYES = 100;
	
	
	private static readonly int[] MOBS =
	{
		21299,
		21304
	};
	
	
	private static readonly int[][] REWARD =
	{
		
		new int[] { 6699, 40000, 120000, 20000, 200 },
		new int[] { 6698, 60000, 110000, 15000, 400 },
		new int[] { 6700, 40000, 150000, 10000, 500 },
		new int[] { 0, 100000, 140000, 11250, 1000 }
		
	};
	
	public Q00602_ShadowOfLight()
	{
		Id=602;
		addStartNpc(EYE_OF_ARGOS);
		addTalkId(EYE_OF_ARGOS);
		addKillId(MOBS);
		registerQuestItems(EYE_OF_DARKNESS);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("31683-02.htm"))
		{
			if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
			{
				return null;
			}
			
			qs.startQuest();
			return evt;
		}
		
		if (!evt.Equals("31683-05.html") || !qs.isStarted())
		{
			return null;
		}
		
		if (getQuestItemsCount(player, EYE_OF_DARKNESS) < REQUIRED_EYES)
		{
			return "31683-06.html";
		}
		
		int roll = getRandom(1000);
		foreach (int[] reward in REWARD)
		{
			if (roll >= reward[4])
			{
				continue;
			}
			
			if (reward[0] != 0)
			{
				giveItems(player, reward[0], 3);
			}
			
			giveAdena(player, reward[1], true);
			addExpAndSp(player, reward[2], reward[3]);
			break;
		}
		
		qs.exitQuest(true, true);
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			return (player.getLevel() >= MIN_LEVEL) ? "31683-01.htm" : "31683-00.htm";
		}
		
		if (qs.isStarted())
		{
			return qs.isCond(1) ? "31683-03.html" : "31683-04.html";
		}
		
		return getNoQuestMsg(player);
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return;
		}
		
		if (!qs.isCond(1) || (getRandom(1000) >= ((npc.getId() == MOBS[0]) ? 560 : 800)))
		{
			return;
		}
		
		giveItems(player, EYE_OF_DARKNESS, 1);
		if (getQuestItemsCount(player, EYE_OF_DARKNESS) >= REQUIRED_EYES)
		{
			qs.setCond(2, true);
		}
		else
		{
			player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
