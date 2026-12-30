#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00306_CrystalOfFireAndIce : Quest
{
	
	private const int KATERINA = 30004;
	
	
	private const int FLAME_SHARD = 1020;
	private const int ICE_SHARD = 1021;
	
	
	private const int MIN_LEVEL = 17;
	
	
	private const int UNDINE_NOBLE = 20115;
	private static readonly Dictionary<int, ItemHolder> MONSTER_DROPS = new();
	static Q00306_CrystalOfFireAndIce()
 {
		MONSTER_DROPS.Add(20109, new ItemHolder(FLAME_SHARD, 925)); 
		MONSTER_DROPS.Add(20110, new ItemHolder(ICE_SHARD, 900)); 
		MONSTER_DROPS.Add(20112, new ItemHolder(FLAME_SHARD, 900)); 
		MONSTER_DROPS.Add(20113, new ItemHolder(ICE_SHARD, 925)); 
		MONSTER_DROPS.Add(20114, new ItemHolder(FLAME_SHARD, 925)); 
		MONSTER_DROPS.Add(UNDINE_NOBLE, new ItemHolder(ICE_SHARD, 950)); 
	}
	
	public Q00306_CrystalOfFireAndIce()
	{
		Id=306;
		addStartNpc(KATERINA);
		addTalkId(KATERINA);
		addKillId(MONSTER_DROPS.Keys.ToArray());
		registerQuestItems(FLAME_SHARD, ICE_SHARD);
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
			case "katrine_q0306_04.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "katrine_q0306_08.html":
			{
				qs.exitQuest(true, true);
				htmltext = evt;
				break;
			}
			case "katrine_q0306_09.html":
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
		if (qs.isCreated())
		{
			htmltext = player.getLevel() >= MIN_LEVEL ? "katrine_q0306_03.htm" : "katrine_q0306_02.htm";
		}
		else if (qs.isStarted())
		{
			int[] questItemIds = getRegisteredItemIds();
			if (hasAtLeastOneQuestItem(player, questItemIds))
			{
				long flame = getQuestItemsCount(player, FLAME_SHARD);
				long ice = getQuestItemsCount(player, ICE_SHARD);
				giveAdena(player, ((flame * 40) + (ice * 40) + ((flame + ice) >= 10 ? 5000 : 0)), true);
				takeItems(player, -1, questItemIds);
				htmltext = "katrine_q0306_07.html";
			}
			else
			{
				htmltext = "katrine_q0306_05.html";
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs;
		if (npc.getId() == UNDINE_NOBLE) 
		{
			qs = getQuestState(killer, false);
			if ((qs != null) && qs.isStarted())
			{
				giveKillReward(killer, npc);
			}
		}
		else
		{
			qs = getRandomPartyMemberState(killer, -1, 3, npc);
			if (qs != null)
			{
				giveKillReward(qs.getPlayer(), npc);
			}
		}
	}
	
	private void giveKillReward(Player player, Npc npc)
	{
		if (LocationUtil.checkIfInRange(1500, npc, player, false))
		{
			ItemHolder item = MONSTER_DROPS[npc.getId()];
			giveItemRandomly(player, npc, item.getId(), 1, 0, item.getCount() / 1000.0, true);
		}
	}
}
