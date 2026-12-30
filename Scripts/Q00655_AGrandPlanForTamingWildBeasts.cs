#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00655_AGrandPlanForTamingWildBeasts : Quest
{
	
	private const int MESSENGER = 35627;
	
	
	private const int STONE = 8084;
	private const int TRAINER_LICENSE = 8293;
	
	
	private const int MIN_CLAN_LEVEL = 4;
	private const int STONE_COUNT = 10;
	
	
	
	public Q00655_AGrandPlanForTamingWildBeasts()
	{
		Id=655;
		addStartNpc(MESSENGER);
		addTalkId(MESSENGER);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		if (!evt.Equals("ACCEPT"))
		{
			return null;
		}
		
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCreated())
		{
			return null;
		}
		
		string refusal = whyNotEligible(player);
		if (refusal != null)
		{
			return refusal;
		}
		
		qs.startQuest();
		return "35627-06.htm";
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			string refusal = whyNotEligible(player);
			return refusal == null ? "35627-01.htm" : refusal;
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		
		if (!Scene.Estates.BeastRegistrationOpen(UtcMillis()))
		{
			takeItems(player, TRAINER_LICENSE, -1);
			takeItems(player, STONE, -1);
			qs.exitQuest(true, true);
			return "35627-07.htm";
		}
		
		if (hasQuestItems(player, TRAINER_LICENSE))
		{
			return "35627-09.htm";
		}
		
		if (getQuestItemsCount(player, STONE) < STONE_COUNT)
		{
			return "35627-08.htm";
		}
		
		takeItems(player, STONE, STONE_COUNT);
		giveItems(player, TRAINER_LICENSE, 1);
		return "35627-10.htm";
	}
	
	
	private bool isRegistrationOpen()
	{
		return Scene.Estates.BeastRegistrationOpen(UtcMillis()) && ((Scene.Estates.BeastSiegeAt - UtcMillis()) <= 7200000);
	}
	
	
	public static void checkCrystalofPurity(Player player)
	{
		Clan clan = player.getClan();
		if ((clan == null) || (clan.getLevel() < MIN_CLAN_LEVEL))
		{
			return;
		}
		
		Player leader = clan.getLeader().getPlayer();
		if ((leader == null) || !leader.isInsideRadius3D(player, 2000))
		{
			return;
		}
		
		QuestState qs = leader.getQuestState("Q00655_AGrandPlanForTamingWildBeasts");
		if ((qs != null) && qs.isCond(1) && (getQuestItemsCount(leader, STONE) < STONE_COUNT))
		{
			giveItems(leader, STONE, 1);
		}
	}
	
	private string whyNotEligible(Player player)
	{
		Clan clan = player.getClan();
		if ((clan == null) || !player.isClanLeader())
		{
			return "35627-05.htm";
		}
		
		if (clan.getLevel() < MIN_CLAN_LEVEL)
		{
			return "35627-03.htm";
		}
		
		if (clan.getHideoutId() > 0)
		{
			return "35627-04.htm";
		}
		
		return isRegistrationOpen() ? null : "35627-02.htm";
	}
}
