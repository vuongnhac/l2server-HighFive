#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class NecromancerOfTheValley : NpcScript
{
	
	private const int NECROMANCER_OF_THE_VALLEY = 22858;
	private const int EXPLODING_ORC_GHOST = 22818;
	private const int WRATHFUL_ORC_GHOST = 22819;
	
	
	private const int SUMMON_SKILL = 6848;
	private const int SELF_DESTRUCTION = 6850;
	
	
	private const int ON_ATTACK_SPAWN_CHANCE_PERCENT = 10;
	private const double TRIGGER_HP_THRESHOLD = 0.60;
	
	
	private NecromancerOfTheValley()
	{
		addAttackId(NECROMANCER_OF_THE_VALLEY);
		addSpawnId(EXPLODING_ORC_GHOST);
		addSpellFinishedId(EXPLODING_ORC_GHOST);
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (evt.Equals("SPAWN_GHOST") && (npc != null) && !npc.isDead())
		{
			Player playable = npc.SummonTarget; if(playable==null)return;
			if (getRandomBoolean())
			{
				Npc explodingGhost = addSpawn(EXPLODING_ORC_GHOST, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
				explodingGhost.SummonTarget=playable;
				addAttackDesire(explodingGhost, playable);
			}
			else
			{
				Npc wrathfulGhost = addSpawn(WRATHFUL_ORC_GHOST, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, false);
				addAttackDesire(wrathfulGhost, playable);
			}
		}
		else if (evt.Equals("SELF_DESTRUCTION") && (npc != null) && !npc.isDead())
		{
			Player playable = npc.SummonTarget; if(playable==null)return;
			if ((playable != null) && (npc.calculateDistance3D(playable) < 250))
			{
				npc.disableCoreAI(true);
				npc.doCast(new Skill(SELF_DESTRUCTION, 1));
			}
			else if (playable != null)
			{
				startScriptTimer("SELF_DESTRUCTION", 3000, npc);
			}
		}
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		startScriptTimer("SELF_DESTRUCTION", 3000, npc);
	}
	
	
	
	public override void onSpellFinished(Npc npc, Player player, Skill skill)
	{
		if (skill == new Skill(SELF_DESTRUCTION, 1))
		{
			npc.doDie(player);
		}
	}
	
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		
		if (npc.getCurrentHp() > (npc.getMaxHp() * TRIGGER_HP_THRESHOLD))
		{
			return;
		}
		
		if (getRandom(100) >= ON_ATTACK_SPAWN_CHANCE_PERCENT)
		{
			return;
		}
		
		npc.SummonTarget=attacker;
		npc.setTarget(npc);
		npc.doCast(new Skill(SUMMON_SKILL, 1));
		startScriptTimer("SPAWN_GHOST", 5000, npc);
	}
	
	
	
}
