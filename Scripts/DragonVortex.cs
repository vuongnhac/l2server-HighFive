#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class DragonVortex : NpcScript
{
	
	private const int DRAGON_VORTEX = 32871;
	private const int EMERALD_HORN = 25718;
	private const int DUST_RIDER = 25719;
	private const int BLEEDING_FLY = 25720;
	private const int BLACKDAGGER_WING = 25721;
	private const int SHADOW_SUMMONER = 25722;
	private const int SPIKE_SLASHER = 25723;
	private const int MUSCLE_BOMBER = 25724;
	
	
	private const int LARGE_DRAGON_BONE = 17248;
	
	
	private const int DRAGON_SPAWN_DELAY = 60000; 
	
	
	private static readonly Location[] RAID_SPOTS =
	{
		new Location(92744, 114045, -3072),
		new Location(110112, 124976, -3624),
		new Location(121637, 113657, -3792),
		new Location(109346, 111849, -3040)
	};
	
	
	private DragonVortex()
	{
		addStartNpc(DRAGON_VORTEX);
		addGreetingId(DRAGON_VORTEX);
		addTalkId(DRAGON_VORTEX);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		
		switch (evt)
		{
			case "SpawnDragon":
			{
				if (!hasQuestItems(player, LARGE_DRAGON_BONE))
				{
					return "32871-noItem.html";
				}
				else if (npc.isScriptValue(1))
				{
					return "32871-noTime.html";
				}
				
				takeItems(player, LARGE_DRAGON_BONE, 1);
				int random = getRandom(100);
				int dragonId = 0;
				if (random < 3)
				{
					dragonId = MUSCLE_BOMBER;
				}
				else if (random < 8)
				{
					dragonId = SHADOW_SUMMONER;
				}
				else if (random < 15)
				{
					dragonId = SPIKE_SLASHER;
				}
				else if (random < 25)
				{
					dragonId = BLACKDAGGER_WING;
				}
				else if (random < 45)
				{
					dragonId = BLEEDING_FLY;
				}
				else if (random < 67)
				{
					dragonId = DUST_RIDER;
				}
				else
				{
					dragonId = EMERALD_HORN;
				}
				
				Location raidSpot = RAID_SPOTS[0];
				double closestDistance = npc.calculateDistance3D(raidSpot);
				foreach (Location spot in RAID_SPOTS)
				{
					double distance = npc.calculateDistance3D(spot);
					if (distance < closestDistance)
					{
						closestDistance = distance;
						raidSpot = spot;
					}
				}
				
				addSpawn(dragonId, raidSpot, false, 0, true);
				npc.setScriptValue(1);
				startScriptTimer("SPAWN_DELAY", DRAGON_SPAWN_DELAY, npc);
				return "32871-1.html";
			}
		}
		
		return htmltext;
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		switch (evt)
		{
			case "SPAWN_DELAY":
			{
				npc.setScriptValue(0);
				break;
			}
		}
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		return npc.getId() + ".html";
	}
	
	
	
}
