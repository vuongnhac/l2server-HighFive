#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00623_TheFinestFood : Quest
{
	
	private const int JEREMY = 31521;
	
	
	private const int THERMAL_BUFFALO = 21315;
	private const int THERMAL_FLAVA = 21316;
	private const int THERMAL_ANTELOPE = 21318;
	
	
	private static readonly ItemHolder LEAF_OF_FLAVA = new ItemHolder(7199, 100);
	private static readonly ItemHolder BUFFALO_MEAT = new ItemHolder(7200, 100);
	private static readonly ItemHolder HORN_OF_ANTELOPE = new ItemHolder(7201, 100);
	
	
	private static readonly ItemHolder RING_OF_AURAKYRA = new ItemHolder(6849, 1);
	private static readonly ItemHolder SEALED_SANDDRAGONS_EARING = new ItemHolder(6847, 1);
	private static readonly ItemHolder DRAGON_NECKLACE = new ItemHolder(6851, 1);
	
	
	private const int MIN_LEVEL = 71;
	
	private static readonly Dictionary<int, ItemHolder> MONSTER_DROPS = new();
	static Q00623_TheFinestFood()
 {
		MONSTER_DROPS.Add(THERMAL_BUFFALO, BUFFALO_MEAT);
		MONSTER_DROPS.Add(THERMAL_FLAVA, LEAF_OF_FLAVA);
		MONSTER_DROPS.Add(THERMAL_ANTELOPE, HORN_OF_ANTELOPE);
	}
	
	public Q00623_TheFinestFood()
	{
		Id=623;
		addStartNpc(JEREMY);
		addTalkId(JEREMY);
		addKillId(THERMAL_BUFFALO, THERMAL_FLAVA, THERMAL_ANTELOPE);
		registerQuestItems(LEAF_OF_FLAVA.getId(), BUFFALO_MEAT.getId(), HORN_OF_ANTELOPE.getId());
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("31521-03.htm"))
		{
			if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
			{
				return null;
			}
			
			qs.startQuest();
			return evt;
		}
		
		if (!evt.Equals("31521-06.html") || !qs.isCond(2))
		{
			return null;
		}
		
		if (!hasAllItems(player, true, LEAF_OF_FLAVA, BUFFALO_MEAT, HORN_OF_ANTELOPE))
		{
			return "31521-07.html";
		}
		
		int random = getRandom(1000);
		if (random < 120)
		{
			giveAdena(player, 25000, true);
			giveItems(player, RING_OF_AURAKYRA);
		}
		else if (random < 240)
		{
			giveAdena(player, 65000, true);
			giveItems(player, SEALED_SANDDRAGONS_EARING);
		}
		else if (random < 340)
		{
			giveAdena(player, 25000, true);
			giveItems(player, DRAGON_NECKLACE);
		}
		else
		{
			giveAdena(player, 73000, true);
			addExpAndSp(player, 230000, 18200);
		}
		
		qs.exitQuest(true, true);
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		QuestState qs = getQuestState(talker, true);
		string htmltext = getNoQuestMsg(talker);
		if (qs.isCreated())
		{
			htmltext = (talker.getLevel() >= MIN_LEVEL) ? "31521-01.htm" : "31521-02.htm";
		}
		else if (qs.isStarted())
		{
			if (qs.isCond(1))
			{
				htmltext = "31521-04.html";
			}
			else if (qs.isCond(2))
			{
				htmltext = "31521-05.html";
			}
		}
		else if (qs.isCompleted())
		{
			htmltext = getAlreadyCompletedMsg(talker);
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(killer, 1, 1, npc);
		if (qs == null)
		{
			return;
		}
		
		Player member = qs.getPlayer();
		ItemHolder holder = MONSTER_DROPS[npc.getId()];
		if (giveItemRandomly(member, npc, holder.getId(), 1, holder.getCount(), 1, true) && hasAllItems(member, true, BUFFALO_MEAT, HORN_OF_ANTELOPE, LEAF_OF_FLAVA))
		{
			qs.setCond(2);
		}
	}
}
