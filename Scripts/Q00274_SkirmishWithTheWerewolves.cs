#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00274_SkirmishWithTheWerewolves : Quest
{
	
	private const int BRUKURSE = 30569;
	
	
	private const int MARAKU_WEREWOLF = 20363;
	private const int MARAKU_WEREWOLF_CHIEFTAIN = 20364;
	
	
	private const int NECKLACE_OF_COURAGE = 1506;
	private const int NECKLACE_OF_VALOR = 1507;
	private const int WEREWOLF_HEAD = 1477;
	private const int WEREWOLF_TOTEM = 1501;
	
	
	private const int MIN_LEVEL = 9;
	private const int REQUIRED_HEADS = 40;
	
	public Q00274_SkirmishWithTheWerewolves()
	{
		Id=274;
		addStartNpc(BRUKURSE);
		addTalkId(BRUKURSE);
		addKillId(MARAKU_WEREWOLF, MARAKU_WEREWOLF_CHIEFTAIN);
		registerQuestItems(WEREWOLF_HEAD, WEREWOLF_TOTEM);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		
		if (!evt.equalsIgnoreCase("30569-04.htm") || (player.getRace() != Race.ORC) || (player.getLevel() < MIN_LEVEL) || !hasAtLeastOneQuestItem(player, NECKLACE_OF_VALOR, NECKLACE_OF_COURAGE))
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
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			
			if (player.getRace() != Race.ORC)
			{
				return "30569-01.html";
			}
			
			if (player.getLevel() < MIN_LEVEL)
			{
				return "30569-02.html";
			}
			
			return hasAtLeastOneQuestItem(player, NECKLACE_OF_VALOR, NECKLACE_OF_COURAGE) ? "30569-03.htm" : "30569-08.html";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		
		long heads = getQuestItemsCount(player, WEREWOLF_HEAD);
		if (heads < REQUIRED_HEADS)
		{
			return "30569-05.html";
		}
		
		long totems = getQuestItemsCount(player, WEREWOLF_TOTEM);
		giveAdena(player, (heads * 30) + (totems * 600) + 2300, true);
		qs.exitQuest(true, true);
		return (totems > 0) ? "30569-07.html" : "30569-06.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = (npc.getId() == MARAKU_WEREWOLF_CHIEFTAIN) ? getQuestState(killer, false) : getRandomPartyMemberState(killer, 1, 1, npc);
		if ((qs == null) || !qs.isCond(1))
		{
			return;
		}
		
		Player member = qs.getPlayer();
		giveItems(member, WEREWOLF_HEAD, 1);
		if (getRandom(100) <= 5)
		{
			giveItems(member, WEREWOLF_TOTEM, 1);
		}
		
		if (getQuestItemsCount(member, WEREWOLF_HEAD) >= REQUIRED_HEADS)
		{
			qs.setCond(2, true);
		}
		else
		{
			member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
