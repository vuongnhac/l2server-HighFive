#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class ForgeOfTheGods : NpcScript
{
	
	private static readonly int[] FOG_MOBS =
	{
		22634, 
		22635, 
		22636, 
		22637, 
		22638, 
		22639, 
		22640, 
		22641, 
		22642, 
		22643, 
		22644, 
		22645, 
		22646, 
		22647, 
		22648, 
		22649, 
	};
	
	private static readonly int[] LAVASAURUSES =
	{
		18799, 
		18800, 
		18801, 
		18802, 
		18803, 
	};
	
	private const int REFRESH = 15;
	
	private const int MOBCOUNT_BONUS_MIN = 3;
	
	private const int BONUS_UPPER_LV01 = 5;
	private const int BONUS_UPPER_LV02 = 10;
	private const int BONUS_UPPER_LV03 = 15;
	private const int BONUS_UPPER_LV04 = 20;
	private const int BONUS_UPPER_LV05 = 35;
	
	private const int BONUS_LOWER_LV01 = 5;
	private const int BONUS_LOWER_LV02 = 10;
	private const int BONUS_LOWER_LV03 = 15;
	
	private const int FORGE_BONUS01 = 20;
	private const int FORGE_BONUS02 = 40;
	
	private int _npcCount = 0;
	
	
	
	
	private ForgeOfTheGods()
	{
		addKillId(FOG_MOBS);
		addSpawnId(LAVASAURUSES);
		}
 public override void Initialize(){ startScriptTimer("refresh", REFRESH * 1000, true);
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		switch (evt)
		{
			case "suicide":
			{
				if (npc != null)
				{
					npc.doDie(null);
				}
				break;
			}
			case "refresh":
			{
				_npcCount = 0;
				break;
			}
		}
	}
	
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		int rand = getRandom(100);
		Npc mob = null;
		_npcCount++;
		
		
		if (npc.getSpawn().getZ() < -5000) 
		{
			if ((_npcCount > BONUS_LOWER_LV03) && (rand <= FORGE_BONUS02))
			{
				mob = addSpawn(LAVASAURUSES[4], npc, true);
			}
			else if (_npcCount > BONUS_LOWER_LV02)
			{
				mob = spawnLavasaurus(npc, rand, LAVASAURUSES[4], LAVASAURUSES[3]);
			}
			else if (_npcCount > BONUS_LOWER_LV01)
			{
				mob = spawnLavasaurus(npc, rand, LAVASAURUSES[3], LAVASAURUSES[2]);
			}
			else if (_npcCount >= MOBCOUNT_BONUS_MIN)
			{
				mob = spawnLavasaurus(npc, rand, LAVASAURUSES[2], LAVASAURUSES[1]);
			}
		}
		else if ((_npcCount > BONUS_UPPER_LV05) && (rand <= FORGE_BONUS02))
		{
			mob = addSpawn(LAVASAURUSES[4], npc, true);
		}
		else if (_npcCount > BONUS_UPPER_LV04)
		{
			mob = spawnLavasaurus(npc, rand, LAVASAURUSES[4], LAVASAURUSES[3]);
		}
		else if (_npcCount > BONUS_UPPER_LV03)
		{
			mob = spawnLavasaurus(npc, rand, LAVASAURUSES[3], LAVASAURUSES[2]);
		}
		else if (_npcCount > BONUS_UPPER_LV02)
		{
			mob = spawnLavasaurus(npc, rand, LAVASAURUSES[2], LAVASAURUSES[1]);
		}
		else if (_npcCount > BONUS_UPPER_LV01)
		{
			mob = spawnLavasaurus(npc, rand, LAVASAURUSES[1], LAVASAURUSES[0]);
		}
		else if ((_npcCount >= MOBCOUNT_BONUS_MIN) && (rand <= FORGE_BONUS01))
		{
			mob = addSpawn(LAVASAURUSES[0], npc, true);
		}
		
		if (mob != null)
		{
			mob.addDamageHate(killer, 0, 9999);
			mob.attack(killer);
		}
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		startScriptTimer("suicide", 60000, npc);
	}
	
	
	private Npc spawnLavasaurus(Npc npc, int rand, params int[] mobs)
	{
		if (mobs.Length < 2)
		{
			return null;
		}
		
		Npc mob = null;
		if (rand <= FORGE_BONUS01)
		{
			mob = addSpawn(mobs[0], npc, true);
		}
		else if (rand <= FORGE_BONUS02)
		{
			mob = addSpawn(mobs[1], npc, true);
		}
		
		return mob;
	}
	
	
	
}
