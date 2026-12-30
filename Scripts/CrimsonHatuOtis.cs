#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class CrimsonHatuOtis : NpcScript
{
	
	private const int CRIMSON_HATU_OTIS = 18558;
	
	
	private static readonly SkillHolder BOSS_SPINING_SLASH = new SkillHolder(4737, 1);
	private static readonly SkillHolder BOSS_HASTE = new SkillHolder(4175, 1);
	
	
	private CrimsonHatuOtis()
	{
		addAttackId(CRIMSON_HATU_OTIS);
		addKillId(CRIMSON_HATU_OTIS);
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		switch (evt)
		{
			case "SKILL":
			{
				if (npc.isDead())
				{
					cancelScriptTimer("SKILL", npc);
					return;
				}
				
				npc.setTarget(player);
				npc.doCast(BOSS_SPINING_SLASH.getSkill());
				startScriptTimer("SKILL", 60000, npc);
				break;
			}
			case "BUFF":
			{
				if (npc.isScriptValue(2))
				{
					npc.setTarget(npc);
					npc.doCast(BOSS_HASTE.getSkill());
				}
				break;
			}
		}
	}
	
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if (npc.isScriptValue(0))
		{
			npc.setScriptValue(1);
			startScriptTimer("SKILL", 5000, npc);
		}
		else if (npc.isScriptValue(1) && (npc.getCurrentHp() < (npc.getMaxHp() * 0.3)))
		{
			npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.I_VE_HAD_IT_UP_TO_HERE_WITH_YOU_I_LL_TAKE_CARE_OF_YOU);
			npc.setScriptValue(2);
			startScriptTimer("BUFF", 1000, npc);
		}
	}
	
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		cancelScriptTimer("SKILL", npc);
		cancelScriptTimer("BUFF", npc);
	}
	
	
	
}
