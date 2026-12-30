#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00258_BringWolfPelts : Quest
{
	
	private const int LECTOR = 30001;
	
	
	private const int WOLF_PELT = 702;
	
	
	private static readonly int[] MONSTERS =
	{
		20120, 
		20442, 
	};
	
	
	private const int COTTON_SHIRT = 390;
	private const int LEATHER_PANTS = 29;
	private const int LEATHER_SHIRT = 22;
	private const int SHORT_LEATHER_GLOVES = 1119;
	private const int TUNIC = 426;
	
	
	private const int MIN_LEVEL = 3;
	private const int WOLF_PELT_COUNT = 40;
	
	public Q00258_BringWolfPelts()
	{
		Id=258;
		addStartNpc(LECTOR);
		addTalkId(LECTOR);
		addKillId(MONSTERS);
		registerQuestItems(WOLF_PELT);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs != null) && qs.isCreated() && (player.getLevel() >= MIN_LEVEL) && "30001-03.html".Equals(evt))
		{
			qs.startQuest();
			return evt;
		}
		
		return null;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isCond(1) || (getQuestItemsCount(killer, WOLF_PELT) >= WOLF_PELT_COUNT))
		{
			return;
		}
		
		giveItems(killer, WOLF_PELT, 1);
		if (getQuestItemsCount(killer, WOLF_PELT) >= WOLF_PELT_COUNT)
		{
			qs.setCond(2, true);
		}
		else
		{
			killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			return (player.getLevel() >= MIN_LEVEL) ? "30001-02.htm" : "30001-01.html";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		if (qs.isCond(1))
		{
			return "30001-04.html";
		}
		
		if (!qs.isCond(2) || (getQuestItemsCount(player, WOLF_PELT) < WOLF_PELT_COUNT))
		{
			return getNoQuestMsg(player);
		}
		
		int chance = getRandom(16);
		if (chance == 0)
		{
			giveItems(player, COTTON_SHIRT, 1);
			player.Sounds.Add("ITEMSOUND_QUEST_JACKPOT");
		}
		else if (chance < 6)
		{
			giveItems(player, LEATHER_PANTS, 1);
		}
		else if (chance < 9)
		{
			giveItems(player, LEATHER_SHIRT, 1);
		}
		else if (chance < 13)
		{
			giveItems(player, SHORT_LEATHER_GLOVES, 1);
		}
		else
		{
			giveItems(player, TUNIC, 1);
		}
		
		qs.exitQuest(true, true);
		return "30001-05.html";
	}
}
