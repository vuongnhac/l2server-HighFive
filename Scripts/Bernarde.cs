#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Bernarde : NpcScript
{
	
	private const int BERNARDE = 32300;
	
	
	private const int NATIVE_TRANSFORM = 101;
	
	
	private const int HOLY_WATER = 9673;
	private const int DARION_BADGE = 9674;
	private const int TREASURE = 9684;
	
	
	public Bernarde()
	{
		addGreetingId(BERNARDE);
		addStartNpc(BERNARDE);
		addTalkId(BERNARDE);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		switch (evt)
		{
			case "HolyWater":
			{
				if ((Scene.Hellbound.getLevel() == 2) 
					&& (player.getInventory().getInventoryItemCount(DARION_BADGE, -1, false) >= 5) 
					&& player.exchangeItemsById(ItemProcessType.QUEST, npc, DARION_BADGE, 5, HOLY_WATER, 1, true))
				{
					return "32300-02b.htm";
				}
				
				return "32300-02c.htm";
			}
			case "Treasure":
			{
				if ((Scene.Hellbound.getLevel() == 3) && hasQuestItems(player, TREASURE))
				{
					Scene.Hellbound.updateTrust((int) (getQuestItemsCount(player, TREASURE) * 1000), true);
					takeItems(player, TREASURE, -1);
					return "32300-02d.htm";
				}
				
				return "32300-02e.htm";
			}
			case "rumors":
			{
				return "32300-" + Scene.Hellbound.getLevel() + "r.htm";
			}
		}
		
		return evt;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		switch (Scene.Hellbound.getLevel())
		{
			case 0:
			case 1:
			{
				return isTransformed(player) ? "32300-01a.htm" : "32300-01.htm";
			}
			case 2:
			{
				return isTransformed(player) ? "32300-02.htm" : "32300-03.htm";
			}
			case 3:
			{
				return isTransformed(player) ? "32300-01c.htm" : "32300-03.htm";
			}
			case 4:
			{
				return isTransformed(player) ? "32300-01d.htm" : "32300-03.htm";
			}
			default:
			{
				return isTransformed(player) ? "32300-01f.htm" : "32300-03.htm";
			}
		}
	}
	
	
	private static bool isTransformed(Player player)
	{
		return player.isTransformed() && (player.getTransformationId() == NATIVE_TRANSFORM);
	}
}
