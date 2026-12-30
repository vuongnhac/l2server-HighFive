#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00319_ScentOfDeath : Quest
{
	
	private const int MINALESS = 30138;
	
	
	private const int MARSH_ZOMBIE = 20015;
	private const int MARSH_ZOMBIE_LORD = 20020;
	
	
	private const int ZOMBIES_SKIN = 1045;
	private static readonly ItemHolder LESSER_HEALING_POTION = new ItemHolder(1060, 1);
	
	
	private const int MIN_LEVEL = 11;
	private const int MIN_CHANCE = 7;
	private const int REQUIRED_ITEM_COUNT = 5;
	
	public Q00319_ScentOfDeath()
	{
		Id=319;
		addStartNpc(MINALESS);
		addTalkId(MINALESS);
		addKillId(MARSH_ZOMBIE, MARSH_ZOMBIE_LORD);
		registerQuestItems(ZOMBIES_SKIN);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (!evt.Equals("mina_q0319_04.htm") || !qs.isCreated() || (player.getLevel() < MIN_LEVEL))
		{
			return null;
		}
		
		qs.startQuest();
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			htmltext = player.getLevel() >= MIN_LEVEL ? "mina_q0319_03.htm" : "mina_q0319_02.htm";
		}
		else if (qs.isCond(1))
		{
			htmltext = "mina_q0319_05.html";
		}
		else if (qs.isCond(2))
		{
			giveAdena(player, 3350, false);
			giveItems(player, LESSER_HEALING_POTION);
			takeItems(player, ZOMBIES_SKIN, -1);
			qs.exitQuest(true, true);
			htmltext = "mina_q0319_06.html";
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isStarted() || !LocationUtil.checkIfInRange(1500, npc, killer, false) || (getQuestItemsCount(killer, ZOMBIES_SKIN) >= REQUIRED_ITEM_COUNT) || (getRandom(10) <= MIN_CHANCE))
		{
			return;
		}
		
		giveItems(killer, ZOMBIES_SKIN, 1);
		if (getQuestItemsCount(killer, ZOMBIES_SKIN) < REQUIRED_ITEM_COUNT)
		{
			killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
		else
		{
			qs.setCond(2, true);
		}
	}
}
