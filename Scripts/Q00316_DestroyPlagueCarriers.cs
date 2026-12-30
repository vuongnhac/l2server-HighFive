#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00316_DestroyPlagueCarriers : Quest
{
	
	private const int ELLENIA = 30155;
	
	
	private const int WERERAT_FANG = 1042;
	private const int VAROOL_FOULCLAW_FANG = 1043;
	
	
	private const int MIN_LEVEL = 18;
	
	
	private const int VAROOL_FOULCLAW = 27020;
	private static readonly Dictionary<int, ItemHolder> MONSTER_DROPS = new();
	static Q00316_DestroyPlagueCarriers()
 {
		MONSTER_DROPS.Add(20040, new ItemHolder(WERERAT_FANG, 4)); 
		MONSTER_DROPS.Add(20047, new ItemHolder(WERERAT_FANG, 4)); 
		MONSTER_DROPS.Add(VAROOL_FOULCLAW, new ItemHolder(VAROOL_FOULCLAW_FANG, 2)); 
	}
	
	public Q00316_DestroyPlagueCarriers()
	{
		Id=316;
		addStartNpc(ELLENIA);
		addTalkId(ELLENIA);
		addAttackId(VAROOL_FOULCLAW);
		addKillId(MONSTER_DROPS.Keys.ToArray());
		registerQuestItems(WERERAT_FANG, VAROOL_FOULCLAW_FANG);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		string htmltext = null;
		if (qs == null)
		{
			return htmltext;
		}
		
		switch (evt)
		{
			case "elliasin_q0316_04.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "elliasin_q0316_08.html":
			{
				qs.exitQuest(true, true);
				htmltext = evt;
				break;
			}
			case "elliasin_q0316_09.html":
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
			if (player.getRace() != Race.ELF)
			{
				htmltext = "elliasin_q0316_00.htm";
			}
			else if (player.getLevel() < MIN_LEVEL)
			{
				htmltext = "elliasin_q0316_02.htm";
			}
			else
			{
				htmltext = "elliasin_q0316_03.htm";
			}
		}
		else if (qs.isStarted())
		{
			int[] questItemIds = getRegisteredItemIds();
			if (hasAtLeastOneQuestItem(player, questItemIds))
			{
				long wererars = getQuestItemsCount(player, WERERAT_FANG);
				long foulclaws = getQuestItemsCount(player, VAROOL_FOULCLAW_FANG);
				giveAdena(player, ((wererars * 30) + (foulclaws * 10000) + ((wererars + foulclaws) >= 10 ? 5000 : 0)), true);
				takeItems(player, -1, questItemIds);
				htmltext = "elliasin_q0316_07.html";
			}
			else
			{
				htmltext = "elliasin_q0316_05.html";
			}
		}
		
		return htmltext;
	}
	
	
	public override bool checkPartyMember(Player player, Npc npc)
	{
		return ((npc.getId() != VAROOL_FOULCLAW) || !hasQuestItems(player, VAROOL_FOULCLAW_FANG));
	}
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if (npc.isScriptValue(0))
		{
			npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.WHY_DO_YOU_OPPRESS_US_SO));
			npc.setScriptValue(1);
		}
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(killer, -1, 3, npc);
		if (qs == null)
		{
			return;
		}
		
		int npcId = npc.getId();
		ItemHolder item = MONSTER_DROPS[npcId];
		giveItemRandomly(qs.getPlayer(), npc, item.getId(), 1, (npcId == VAROOL_FOULCLAW) ? 1 : 0, item.getCount() / 10.0, true);
	}
}
