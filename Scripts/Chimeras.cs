#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Chimeras : NpcScript
{
	
	private static readonly int[] NPCS =
	{
		22349, 
		22350, 
		22351, 
		22352, 
	};
	private const int CELTUS = 22353;
	
	
	private static readonly Location[] LOCATIONS =
	{
		new Location(3678, 233418, -3319),
		new Location(2038, 237125, -3363),
		new Location(7222, 240617, -2033),
		new Location(9969, 235570, -1993)
	};
	
	
	private const int BOTTLE = 2359; 
	
	
	private const int DIM_LIFE_FORCE = 9680;
	private const int LIFE_FORCE = 9681;
	private const int CONTAINED_LIFE_FORCE = 9682;
	
	
	private const int CONTAINED_LIFE_FORCE_AMOUNT = 1; 
	
	
	public Chimeras()
	{
		addSkillSeeId(NPCS);
		addSpawnId(CELTUS);
		addSkillSeeId(CELTUS);
	}
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		switch (evt)
		{
			case "TELEPORT":
			{
				npc.teleToLocation((Location)npc.Vars["newHome"], false);
				break;
			}
		}
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		if (Scene.Hellbound.getLevel() == 7) 
		{
			Location loc = getRandomEntry(LOCATIONS);
			if (LocationUtil.Distance(npc.getLocation(),loc,false)>200)
			{
				npc.MoveHome(loc);startScriptTimer("TELEPORT", 100, npc);
			}
		}
	}
	
	
	
	public override void onSkillSee(Npc npc, Player caster, Skill skill, List<object> targets, bool isSummon)
	{
		if (((skill.getId() == BOTTLE) && !npc.isDead()) 
			&& ((targets.Count>0) && (targets[0] == npc)) 
			&& (npc.getCurrentHp() < (npc.getMaxHp() * 0.1)))
		{
			if (Scene.Hellbound.getLevel() == 7)
			{
				Scene.Hellbound.updateTrust(3, true);
			}
			
			npc.doDie(caster);
			if (npc.getId() == CELTUS)
			{
				npc.dropItem(caster, CONTAINED_LIFE_FORCE, CONTAINED_LIFE_FORCE_AMOUNT);
			}
			else
			{
				if (getRandom(100) < 80)
				{
					npc.dropItem(caster, DIM_LIFE_FORCE, 1);
				}
				else if (getRandom(100) < 80)
				{
					npc.dropItem(caster, LIFE_FORCE, 1);
				}
			}
			
			npc.decayMe();
		}
	}
}
