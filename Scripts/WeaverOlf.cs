#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class WeaverOlf : NpcScript
{
	
	private static readonly int[] NPCs =
	{
		32610, 
		32612, 
	};
	
	private static readonly int[] UNSEAL_PRICE =
	{
		3200,
		11800,
		26500,
		136600
	};
	
	private static readonly int[] CHANCES =
	{
		1, 
		10, 
		40, 
		100, 
	};
	
	private static readonly int[][] PINS =
	{
		new int[] { 13898, 
			13905, 
			13904, 
			13903, 
			13902, },
		new int[] { 13899, 
			13909, 
			13908, 
			13907, 
			13906, },
		new int[] { 13900, 
			13913, 
			13912, 
			13911, 
			13910, },
		new int[] { 13901, 
			13917, 
			13916, 
			13915, 
			13914, }
	};
	
	private static readonly int[][] POUCHS =
	{
		new int[] { 13918, 
			13925, 
			13924, 
			13923, 
			13922, },
		new int[] { 13919, 
			13929, 
			13928, 
			13927, 
			13926, },
		new int[] { 13920, 
			13933, 
			13932, 
			13931, 
			13930, },
		new int[] { 13921, 
			13937, 
			13936, 
			13935, 
			13934, }
	};
	
	private static readonly int[][] CLIPS_ORNAMENTS =
	{
		new int[] { 14902, 
			14909, 
			14908, 
			14907, 
			14906, },
		new int[] { 14903, 
			14913, 
			14912, 
			14911, 
			14910, },
		new int[] { 14904, 
			14917, 
			14916, 
			14915, 
			14914, },
		new int[] { 14905, 
			14921, 
			14920, 
			14919, 
			14918, }
	};
	
	
	private WeaverOlf()
	{
		addStartNpc(NPCs);
		addTalkId(NPCs);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		if (evt.Contains("_grade_"))
		{
			int grade = int.Parse(evt.Substring(0, 1));
			int price;
			int[] itemIds;
			if (evt.EndsWith("_pin"))
			{
				price = UNSEAL_PRICE[grade];
				itemIds = PINS[grade];
			}
			else if (evt.EndsWith("_pouch"))
			{
				price = UNSEAL_PRICE[grade];
				itemIds = POUCHS[grade];
			}
			else if (evt.EndsWith("_clip"))
			{
				price = UNSEAL_PRICE[grade];
				itemIds = CLIPS_ORNAMENTS[grade - 2];
			}
			else if (evt.EndsWith("_ornament"))
			{
				price = UNSEAL_PRICE[grade];
				itemIds = CLIPS_ORNAMENTS[grade];
			}
			else
			{
				return null;
			}
			
			if (hasQuestItems(player, itemIds[0]))
			{
				if (player.getAdena() > price)
				{
					takeItems(player, Inventory.ADENA_ID, price);
					takeItems(player, itemIds[0], 1);
					int rand = getRandom(200);
					if (rand <= CHANCES[0])
					{
						giveItems(player, itemIds[1], 1);
					}
					else if (rand <= CHANCES[1])
					{
						giveItems(player, itemIds[2], 1);
					}
					else if (rand <= CHANCES[2])
					{
						giveItems(player, itemIds[3], 1);
					}
					else if (rand <= CHANCES[3])
					{
						giveItems(player, itemIds[4], 1);
					}
					else
					{
						npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NpcStringId.WHAT_A_PREDICAMENT_MY_ATTEMPTS_WERE_UNSUCCESSFUL));
					}
				}
				else
				{
					return npc.getId() + "-low.htm";
				}
			}
			else
			{
				return npc.getId() + "-no.htm";
			}
			
			return null;
		}
		
		return evt;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		return npc.getId() + "-1.htm";
	}
	
	
	
}
