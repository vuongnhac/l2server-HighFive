#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Epidos : NpcScript
{
	private static readonly int[] EPIDOSES =
	{
		25609,
		25610,
		25611,
		25612
	};
	
	private static readonly int[] MINIONS =
	{
		25605,
		25606,
		25607,
		25608
	};
	
	private static readonly int[] MINIONS_COUNT =
	{
		3,
		6,
		11
	};
	
	private Dictionary<int, Double> _lastHp = new();
	
	
	private Epidos()
	{
		addKillId(EPIDOSES);
		addSpawnId(EPIDOSES);
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (evt.equalsIgnoreCase("check_minions"))
		{
			int objectId = npc.getObjectId();
			if ((getRandom(1000) > 250) && _lastHp.ContainsKey(objectId))
			{
				int hpDecreasePercent = (int) (((_lastHp[objectId] - npc.getCurrentHp()) * 100) / npc.getMaxHp());
				int minionsCount = 0;
				int spawnedMinions = npc.getSpawnedMinions().Count;
				
				if ((hpDecreasePercent > 5) && (hpDecreasePercent <= 15) && (spawnedMinions <= 9))
				{
					minionsCount = MINIONS_COUNT[0];
				}
				else if ((((hpDecreasePercent > 1) && (hpDecreasePercent <= 5)) || ((hpDecreasePercent > 15) && (hpDecreasePercent <= 30))) && (spawnedMinions <= 6))
				{
					minionsCount = MINIONS_COUNT[1];
				}
				else if (spawnedMinions == 0)
				{
					minionsCount = MINIONS_COUNT[2];
				}
				
				for (int i = 0; i < minionsCount; i++)
				{
					addMinion(npc, MINIONS[Array.BinarySearch(EPIDOSES, npc.getId())]);
				}
				
				_lastHp[objectId]=npc.getCurrentHp();
			}
			
			startScriptTimer("check_minions", 10000, npc);
		}
		else if (evt.equalsIgnoreCase("check_idle"))
		{
			if (npc.getAI().getIntention() == Intention.ACTIVE)
			{
				_lastHp.Remove(npc.getObjectId()); npc.deleteMe();
			}
			else
			{
				startScriptTimer("check_idle", 600000, npc);
			}
		}
	}
	
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		if (LocationUtil.Distance(npc.getLocation(),new(-45474,247450,-13994),true)<=2000)
		{
			addSpawn(32376, -45482, 246277, -14184, 0, false, 0, false);
		}
		
		_lastHp.Remove(npc.getObjectId());
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		startScriptTimer("check_minions", 10000, npc);
		startScriptTimer("check_idle", 600000, npc);
		_lastHp[npc.getObjectId()]=npc.getMaxHp();
	}
	
	
	
}
