#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class SeparatedSoul : NpcScript
{
	
	private static readonly int[] SEPARATED_SOULS =
	{
		32864,
		32865,
		32866,
		32867,
		32868,
		32869,
		32870,
		32891
	};
	
	
	private const int WILL_OF_ANTHARAS = 17266;
	private const int SEALED_BLOOD_CRYSTAL = 17267;
	private const int ANTHARAS_BLOOD_CRYSTAL = 17268;
	
	
	private const int MIN_LEVEL = 80;
	
	
	private static readonly Dictionary<string, Location> LOCATIONS = new();
	static SeparatedSoul()
 {
		LOCATIONS.Add("HuntersVillage", new Location(117031, 76769, -2696));
		LOCATIONS.Add("AntharasLair", new Location(131116, 114333, -3704));
		LOCATIONS.Add("AntharasLairDeep", new Location(148447, 110582, -3944));
		LOCATIONS.Add("AntharasLairMagicForceFieldBridge", new Location(146129, 111232, -3568));
		LOCATIONS.Add("DragonValley", new Location(73122, 118351, -3714));
		LOCATIONS.Add("DragonValleyCenter", new Location(99218, 110283, -3696));
		LOCATIONS.Add("DragonValleyNorth", new Location(116992, 113716, -3056));
		LOCATIONS.Add("DragonValleySouth", new Location(113404, 120795, -3757));
	}
	
	
	private SeparatedSoul()
	{
		addStartNpc(SEPARATED_SOULS);
		addGreetingId(SEPARATED_SOULS);
		addTalkId(SEPARATED_SOULS);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		
		switch (evt)
		{
			case "Synthesis":
			{
				if (hasQuestItems(player, WILL_OF_ANTHARAS, SEALED_BLOOD_CRYSTAL))
				{
					takeItems(player, WILL_OF_ANTHARAS, 1);
					takeItems(player, SEALED_BLOOD_CRYSTAL, 1);
					giveItems(player, ANTHARAS_BLOOD_CRYSTAL, 1);
				}
				else
				{
					return "no-items.htm";
				}
				break;
			}
			case "BloodCrystalInfo":
			{
				return "blood-crystal-info.htm";
			}
			case "back":
			{
				return npc.getId() + ".htm";
			}
			default:
			{
				if (LOCATIONS.ContainsKey(evt))
				{
					if (player.getLevel() >= MIN_LEVEL)
					{
						player.teleToLocation(LOCATIONS[evt], true);
					}
					else
					{
						return "no-level.htm";
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		return npc.getId() + ".htm";
	}
	
	
	
}
