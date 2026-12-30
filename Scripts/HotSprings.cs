#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class HotSprings : NpcScript
{
	
	private const int BANDERSNATCHLING = 21314;
	private const int FLAVA = 21316;
	private const int ATROXSPAWN = 21317;
	private const int NEPENTHES = 21319;
	private const int ATROX = 21321;
	private const int BANDERSNATCH = 21322;
	
	
	private const int RHEUMATISM = 4551;
	private const int CHOLERA = 4552;
	private const int FLU = 4553;
	private const int MALARIA = 4554;
	
	
	private const int DISEASE_CHANCE = 10;
	
	
	private HotSprings()
	{
		addAttackId(BANDERSNATCHLING, FLAVA, ATROXSPAWN, NEPENTHES, ATROX, BANDERSNATCH);
		addSkillSeeId(BANDERSNATCHLING, FLAVA, ATROXSPAWN, NEPENTHES, ATROX, BANDERSNATCH);
	}
	
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		spreadDisease(npc, attacker);
	}
	
	
	
	public override void onSkillSee(Npc npc, Player caster, Skill skill, List<object> targets, bool isSummon)
	{
		if (targets.Contains(npc))
		{
			spreadDisease(npc, caster);
		}
	}
	
	
	private void spreadDisease(Npc npc, Player creature)
	{
		if (getRandom(100) < DISEASE_CHANCE)
		{
			tryToInfect(npc, creature, MALARIA);
		}
		
		if (getRandom(100) < DISEASE_CHANCE)
		{
			switch (npc.getId())
			{
				case BANDERSNATCHLING:
				case ATROX:
				{
					tryToInfect(npc, creature, RHEUMATISM);
					break;
				}
				case FLAVA:
				case NEPENTHES:
				{
					tryToInfect(npc, creature, CHOLERA);
					break;
				}
				case ATROXSPAWN:
				case BANDERSNATCH:
				{
					tryToInfect(npc, creature, FLU);
					break;
				}
			}
		}
	}
	
	
	private void tryToInfect(Npc npc, Player creature, int diseaseId)
	{
		int skillLevel=Math.Min(10,creature.Auras.Level(diseaseId,Scene.Now)+1);
		Skill skill = new Skill(diseaseId, skillLevel);
		if ((skill != null) && !npc.isSkillDisabled(skill))
		{
			npc.setTarget(creature);
			npc.doCast(skill);
		}
	}
	
	
	
}
