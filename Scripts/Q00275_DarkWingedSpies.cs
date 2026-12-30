#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00275_DarkWingedSpies : Quest
{
	
	private const int NERUGA_CHIEF_TANTUS = 30567;
	
	
	private const int DARKWING_BAT_FANG = 1478;
	private const int VARANGKAS_PARASITE = 1479;
	
	
	private const int DARKWING_BAT = 20316;
	private const int VARANGKAS_TRACKER = 27043;
	
	
	private const int MIN_LEVEL = 11;
	private const int FANG_PRICE = 60;
	private const int MAX_BAT_FANG_COUNT = 70;
	private const int PARASITE_LIMIT = 66;
	
	public Q00275_DarkWingedSpies()
	{
		Id=275;
		addStartNpc(NERUGA_CHIEF_TANTUS);
		addTalkId(NERUGA_CHIEF_TANTUS);
		addKillId(DARKWING_BAT, VARANGKAS_TRACKER);
		addCreatureSeeId(VARANGKAS_TRACKER);
		registerQuestItems(DARKWING_BAT_FANG, VARANGKAS_PARASITE);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		if (!evt.Equals("30567-03.htm") || (player.getRace() != Race.ORC) || (player.getLevel() < MIN_LEVEL))
		{
			return null;
		}
		
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCreated())
		{
			return null;
		}
		
		qs.startQuest();
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		QuestState qs = getQuestState(talker, true);
		if (qs.isCreated())
		{
			if (talker.getRace() != Race.ORC)
			{
				return "30567-00.htm";
			}
			
			return (talker.getLevel() >= MIN_LEVEL) ? "30567-02.htm" : "30567-01.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(talker);
		}
		
		
		long count = getQuestItemsCount(talker, DARKWING_BAT_FANG);
		if (count < MAX_BAT_FANG_COUNT)
		{
			return "30567-04.html";
		}
		
		giveAdena(talker, count * FANG_PRICE, true);
		qs.exitQuest(true, true);
		return "30567-05.html";
	}
	
	
	public override void onCreatureSee(Npc npc, Player creature)
	{
		if (!true)
		{
			return;
		}
		
		npc.setRunning();
		npc.addDamageHate(creature, 0, 1);
		npc.attack(creature);
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isCond(1) || !LocationUtil.checkIfInRange(1500, npc, killer, true))
		{
			return;
		}
		
		
		long count = getQuestItemsCount(killer, DARKWING_BAT_FANG);
		if (npc.getId() == DARKWING_BAT)
		{
			if (giveItemRandomly(killer, DARKWING_BAT_FANG, 1, MAX_BAT_FANG_COUNT, 1, true))
			{
				qs.setCond(2);
			}
			else if ((count > 10) && (count < PARASITE_LIMIT) && (getRandom(100) < 10))
			{
				addSpawn(VARANGKAS_TRACKER, killer);
				giveItems(killer, VARANGKAS_PARASITE, 1);
			}
		}
		else if ((count < PARASITE_LIMIT) && hasQuestItems(killer, VARANGKAS_PARASITE))
		{
			if (giveItemRandomly(killer, DARKWING_BAT_FANG, 5, MAX_BAT_FANG_COUNT, 1, true))
			{
				qs.setCond(2);
			}
			
			takeItems(killer, VARANGKAS_PARASITE, -1);
		}
	}
}
