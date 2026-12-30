#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class BatwingDrake : NpcScript
{
	
	private const int BATWING_DRAKE = 22827;
	private const int PARASITIC_LEECH = 22828;
	
	
	private const int VAMPIRIC_CLAW = 6866;
	private static readonly SkillHolder DETONATE = new SkillHolder(6869, 1);
	private static readonly SkillHolder SELF_DESTRUCTION = new SkillHolder(6872, 1);
	
	
	private const int CLAWS_BETWEEN_LEECHES = 5;
	private const int MAX_LEECHES = 10;
	private const int LEECH_CALLS_PER_BLAST = 5;
	private const int BLAST_RANGE = 1000;
	private const int LEECH_DEATH_DELAY = 1000; 
	
	
	private BatwingDrake()
	{
		addSpellFinishedId(BATWING_DRAKE);
		addSpawnId(PARASITIC_LEECH);
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (evt.Equals("LEECH_DEATH") && (npc != null) && !npc.isDead())
		{
			npc.doDie(npc);
		}
	}
	
	
	
	public override void onSpellFinished(Npc npc, Player player, Skill skill)
	{
		if (skill.getId() != VAMPIRIC_CLAW)
		{
			return;
		}
		
		Npc variables = npc.getVariables();
		int claws = variables.getInt("CLAWS") + 1;
		if (claws <= CLAWS_BETWEEN_LEECHES)
		{
			variables.set("CLAWS", claws);
			return;
		}
		
		
		variables.set("CLAWS", 1);
		Npc drake = npc;
		int leeches = variables.getInt("LEECHES");
		if (leeches < MAX_LEECHES)
		{
			addMinion(drake, PARASITIC_LEECH);
			variables.set("LEECHES", leeches + 1);
		}
		
		int calls = variables.getInt("LEECH_CALLS") + 1;
		if (calls < LEECH_CALLS_PER_BLAST)
		{
			variables.set("LEECH_CALLS", calls);
			return;
		}
		
		variables.set("LEECH_CALLS", 0);
		if (drake.hasMinions())
		{
			Skill selfDestruction = SELF_DESTRUCTION.getSkill();
			foreach (Npc leech in drake.getSpawnedMinions())
			{
				if (leech.isDead() || !leech.isInsideRadius3D(drake, BLAST_RANGE))
				{
					continue;
				}
				
				
				leech.stopMove(null);
				leech.doCast(selfDestruction);
				startScriptTimer("LEECH_DEATH", selfDestruction.getHitTime() + LEECH_DEATH_DELAY, leech);
			}
		}
		
		npc.stopMove(null);
		npc.setTarget(player);
		npc.doCast(DETONATE.getSkill());
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		npc.setShowSummonAnimation(true);
	}
	
	
	
}
