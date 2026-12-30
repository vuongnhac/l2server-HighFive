#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class SplendorNinjas : NpcScript
{
	
	private static readonly Dictionary<int,int> OTHER_SELF = new();
	static SplendorNinjas()
 {
		OTHER_SELF.Add(21524, 21525); 
		OTHER_SELF.Add(21531, 21658); 
		OTHER_SELF.Add(21539, 21540); 
	}
	
	
	private static readonly SkillHolder ULTIMATE_EVASION = new SkillHolder(4103, 2);
	private static readonly SkillHolder TELEPORT_EFFECT = new SkillHolder(4671, 1);
	
	
	private const long FIRST_TELEPORT_DELAY = 60000;
	private const long INTERVAL = 300000;
	
	private SplendorNinjas()
	{
		int[] mainForms = OTHER_SELF.Keys.ToArray();
		addSpawnId(mainForms);
		addSpawnId(OTHER_SELF.Values.ToArray());
		addAttackId(mainForms);
	}
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if ((npc == null) || npc.isDead())
		{
			return;
		}
		
		bool inCombat = npc.getAI().getIntention() == Intention.ATTACK;
		if (evt.Equals("DESPAWN"))
		{
			if (inCombat)
			{
				startScriptTimer("DESPAWN", INTERVAL, npc);
			}
			else
			{
				npc.deleteMe();
			}
		}
		else if (evt.Equals("TELEPORT"))
		{
			if (!inCombat)
			{
				SpawnPoint spawn = npc.getSpawn();
				Location location=spawn?.getLocation();
				if (location != null)
				{
					npc.teleToLocation(location);
				}
				
				Skill teleportEffect = TELEPORT_EFFECT.getSkill();
				if (!npc.isSkillDisabled(teleportEffect))
				{
					npc.doCast(teleportEffect);
				}
			}
			
			startScriptTimer("TELEPORT", INTERVAL, npc);
		}
	}
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if (npc.isScriptValue(0) && (getRandom(100) < 80))
		{
			npc.setScriptValue(1);
			addAttackDesire(addSpawn(OTHER_SELF[npc.getId()], npc.getX() + getRandom(20), npc.getY() + getRandom(20), npc.getZ(), npc.getHeading(), false, 0), attacker);
		}
	}
	
	
	public override void onSpawn(Npc npc)
	{
		npc.setScriptValue(0);
		npc.doCast(ULTIMATE_EVASION.getSkill());
		startScriptTimer("TELEPORT", FIRST_TELEPORT_DELAY, npc);
		if (!OTHER_SELF.ContainsKey(npc.getId()))
		{
			startScriptTimer("DESPAWN", INTERVAL, npc);
		}
	}
	
	
}
