#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class SummonPc : NpcScript
{
	
	private const int PORTA = 20213;
	private const int PERUM = 20221;
	
	
	private static readonly SkillHolder SUMMON_PC = new SkillHolder(4161, 1);
	
	
	private SummonPc()
	{
		addAttackId(PORTA, PERUM);
		addSpellFinishedId(PORTA, PERUM);
	}
	
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		int chance = getRandom(100);
		bool attacked = npc.getVariables().getBoolean("attacked", false);
		if ((npc.calculateDistance3D(attacker) > 300) && !attacked)
		{
			if (chance < 50)
			{
				double currentMp = npc.getCurrentMp();
				double currentHp = npc.getCurrentHp();
				bool skillDisabled = npc.isSkillDisabled(SUMMON_PC.getSkill());
				if ((SUMMON_PC.getSkill().getMpConsume() < currentMp) && (SUMMON_PC.getSkill().getHpConsume() < currentHp) && !skillDisabled)
				{
					npc.setTarget(attacker);
					npc.doCast(SUMMON_PC.getSkill());
					npc.getVariables().set("attacked", true);
				}
			}
		}
		else if ((npc.calculateDistance3D(attacker) > 100) && !attacked)
		{
			Npc monster = npc;
			if (monster.getMostHated() != null)
			{
				if ((((monster.getMostHated() == attacker) && (chance < 50)) || (chance < 10)) 
					&& ((SUMMON_PC.getSkill().getMpConsume() < npc.getCurrentMp()) && (SUMMON_PC.getSkill().getHpConsume() < npc.getCurrentHp()) && !npc.isSkillDisabled(SUMMON_PC.getSkill())))
				{
					npc.setTarget(attacker);
					npc.doCast(SUMMON_PC.getSkill());
					npc.getVariables().set("attacked", true);
				}
			}
		}
	}
	
	
	
	public override void onSpellFinished(Npc npc, Player player, Skill skill)
	{
		if ((skill.getId() == SUMMON_PC.getSkillId()) && !npc.isDead() && npc.getVariables().getBoolean("attacked", false))
		{
			player.teleToLocation(npc);
			npc.getVariables().set("attacked", false);
		}
	}
	
	
	
}
