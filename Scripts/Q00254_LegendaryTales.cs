#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00254_LegendaryTales : Quest
{
	
	private const int GILMORE = 30754;
	
	
	private record Bosses(int Id,int Mask)
        {
            public int getId()=>Id;
            public int getMask()=>Mask;
            public static Bosses valueOf(int id)=>id>=25718&&id<=25724?new(id,1<<(id-25718)):null;
        public static readonly Bosses EMERALD_HORN=valueOf(25718);public static readonly Bosses DUST_RIDER=valueOf(25719);public static readonly Bosses BLEEDING_FLY=valueOf(25720);public static readonly Bosses BLACK_DAGGER=valueOf(25721);public static readonly Bosses SHADOW_SUMMONER=valueOf(25722);public static readonly Bosses SPIKE_SLASHER=valueOf(25723);public static readonly Bosses MUSCLE_BOMBER=valueOf(25724);}
private static readonly int[] MONSTERS =
	{
		Bosses.EMERALD_HORN.getId(), Bosses.DUST_RIDER.getId(), Bosses.BLEEDING_FLY.getId(), 
		Bosses.BLACK_DAGGER.getId(), Bosses.SHADOW_SUMMONER.getId(), Bosses.SPIKE_SLASHER.getId(), 
		Bosses.MUSCLE_BOMBER.getId()
	};
	
	
	
	private const int LARGE_DRAGON_SKULL = 17249;
	
	
	private const int MIN_LEVEL = 80;
	private const int SKULL_COUNT = 7;
	
	public Q00254_LegendaryTales()
	{
		Id=254;
		addStartNpc(GILMORE);
		addTalkId(GILMORE);
		addKillId(MONSTERS);
		registerQuestItems(LARGE_DRAGON_SKULL);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return getNoQuestMsg(player);
		}
		
		string htmltext = getNoQuestMsg(player);
		
		switch (evt)
		{
			case "30754-02.html":
			case "30754-03.html":
			case "30754-04.htm":
			case "30754-08.html":
			case "30754-15.html":
			case "30754-20.html":
			case "30754-21.html":
			{
				htmltext = evt;
				break;
			}
			case "30754-05.html":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL))
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "25718": 
			{
				htmltext = checkMask(qs, Bosses.EMERALD_HORN) ? "30754-22.html" : "30754-16.html";
				break;
			}
			case "25719": 
			{
				htmltext = checkMask(qs, Bosses.DUST_RIDER) ? "30754-23.html" : "30754-17.html";
				break;
			}
			case "25720": 
			{
				htmltext = checkMask(qs, Bosses.BLEEDING_FLY) ? "30754-24.html" : "30754-18.html";
				break;
			}
			case "25721": 
			{
				htmltext = checkMask(qs, Bosses.BLACK_DAGGER) ? "30754-25.html" : "30754-19.html";
				break;
			}
			case "25722": 
			{
				htmltext = checkMask(qs, Bosses.SHADOW_SUMMONER) ? "30754-26.html" : "30754-16.html";
				break;
			}
			case "25723": 
			{
				htmltext = checkMask(qs, Bosses.SPIKE_SLASHER) ? "30754-27.html" : "30754-17.html";
				break;
			}
			case "25724": 
			{
				htmltext = checkMask(qs, Bosses.MUSCLE_BOMBER) ? "30754-28.html" : "30754-18.html";
				break;
			}
			case "13467": 
			case "13466": 
			case "13465": 
			case "13464": 
			case "13463": 
			case "13457": 
			case "13458": 
			case "13459": 
			case "13460": 
			case "13461": 
			case "13462": 
			{
				if (qs.isCond(2) && (getQuestItemsCount(player, LARGE_DRAGON_SKULL) >= SKULL_COUNT))
				{
					htmltext = "30754-09.html";
					rewardItems(player, int.Parse(evt), 1);
					qs.exitQuest(false, true);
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
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				htmltext = (player.getLevel() < MIN_LEVEL) ? "30754-00.htm" : "30754-01.htm";
				break;
			}
			case Phase.STARTED:
			{
				long count = getQuestItemsCount(player, LARGE_DRAGON_SKULL);
				if (qs.isCond(1))
				{
					htmltext = (count > 0) ? "30754-14.htm" : "30754-06.html";
				}
				else if (qs.isCond(2))
				{
					htmltext = (count < SKULL_COUNT) ? "30754-12.htm" : "30754-07.html";
				}
				break;
			}
			case Phase.COMPLETED:
			{
				htmltext = "30754-29.html";
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isPet)
	{
		if (!player.isInParty())
		{
			actionForEachPlayer(player, npc, false);
			return;
		}
		
		
		foreach (Player partyMember in player.getParty().getMembers())
		{
			if (LocationUtil.checkIfInRange(1500, npc, partyMember, true))
			{
				actionForEachPlayer(partyMember, npc, false);
			}
		}
	}
	
	
	public override void actionForEachPlayer(Player player, Npc npc, bool isSummon)
	{
		QuestState qs = player.getQuestState("Q00254_LegendaryTales");
		if ((qs == null) || !qs.isCond(1))
		{
			return;
		}
		
		Bosses boss = Bosses.valueOf(npc.getId());
		if ((boss == null) || checkMask(qs, boss))
		{
			return;
		}
		
		qs.set("raids", qs.getInt("raids") | boss.getMask());
		giveItems(player, LARGE_DRAGON_SKULL, 1);
		if (getQuestItemsCount(player, LARGE_DRAGON_SKULL) < SKULL_COUNT)
		{
			player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
		else
		{
			qs.setCond(2, true);
		}
	}
	
	private static bool checkMask(QuestState qs, Bosses boss)
	{
		int pos = boss.getMask();
		return (qs.getInt("raids") & pos) == pos;
	}
}
