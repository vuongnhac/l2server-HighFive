#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class GemDragon : NpcScript
{
	
	private const int GEM_DRAGON = 22830;
	
	
	private const int GEM_DRAGON_POWER_STRIKE = 6877;
	
	
	private GemDragon()
	{
		addAttackId(GEM_DRAGON);
		addSkillSeeId(GEM_DRAGON);
	}
	
	
	
	public override void onSkillSee(Npc npc, Player caster, Skill skill, List<object> targets, bool isSummon)
	{
		if ((npc == null) || npc.isDead())
		{
			return;
		}
		
		if (caster == null)
		{
			return;
		}
		
		if (npc.isCastingNow())
		{
			return;
		}
		
		if (skill != null)
		{
			if (npc.calculateDistance3D(caster) < 600)
			{
				npc.setTarget(caster);
				npc.doCast(new Skill(GEM_DRAGON_POWER_STRIKE, 1));
			}
		}
	}
	
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if ((npc == null) || npc.isDead())
		{
			return;
		}
		
		List<Npc> nearbyGroup = npc.Nearby(800, true);
		foreach (Npc monster in nearbyGroup)
		{
			if ((monster.getId() == GEM_DRAGON) && !monster.isDead() && !monster.isInCombat())
			{
				addAttackDesire(monster, attacker);
			}
		}
	}
	
	
	
}
