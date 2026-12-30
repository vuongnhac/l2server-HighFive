#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class BlackJudge : NpcScript
{
	
	private const int BLACK_JUDGE = 30981;
	
	
	
	private static readonly int[] COSTS =
	{
		3600, 8640, 25200, 50400, 86400, 144000
	};
	
	
	
	private BlackJudge()
	{
		addStartNpc(BLACK_JUDGE);
		addTalkId(BLACK_JUDGE);
		addGreetingId(BLACK_JUDGE);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		int level = ((player.getExpertiseLevel() < 5) ? player.getExpertiseLevel() : 5);
		switch (evt)
		{
			case "remove_info":
			{
				htmltext = "30981-0" + (level + 1) + ".html";
				break;
			}
			case "remove_dp":
			{
				
				int deathPenaltyBuffLevel = player.P.DeathPenaltyLevel;
				if (deathPenaltyBuffLevel > 0)
				{
					int cost = COSTS[level];
					if (player.getAdena() >= cost)
					{
						takeItems(player, Inventory.ADENA_ID, cost);
						player.ReduceDeathPenalty();
						player.sendPacket(SystemMessageId.YOUR_DEATH_PENALTY_HAS_BEEN_LIFTED);
						
					}
					else
					{
						htmltext = "30981-07.html";
					}
				}
				else
				{
					htmltext = "30981-08.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		return npc.getId() + ".html";
	}
	
	
	
}
