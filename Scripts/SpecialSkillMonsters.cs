#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class SpecialSkillMonsters : NpcScript
{
	private static readonly int[] NPCS =
	{
		20270, 
		20495, 
		20588, 
		20778, 
		21116, 
	};
	private static readonly SkillHolder ULTIMATE_BUFF = new SkillHolder(4318, 1);
	private static readonly string[] MESSAGES =
	{
		"Dear ultimate power!!!",
		"I never thought I'd use this against a novice!",
		"You won't take me down easily.",
		"The battle has just begun!"
	};
	
	private SpecialSkillMonsters()
	{
		addAttackId(NPCS);
	}
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if ((npc.getCurrentHp() > (npc.getMaxHp() * 0.3)) || (getRandom(100) >= 10) || npc.isAffectedBySkill(ULTIMATE_BUFF.getSkillId()))
		{
			return;
		}
		
		npc.broadcastSay(ChatType.NPC_GENERAL, getRandomEntry(MESSAGES));
		npc.setTarget(npc);
		npc.doCast(ULTIMATE_BUFF.getSkill());
	}
	
	
}
