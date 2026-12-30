#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class HerbTotem : NpcScript
{
	
	private const int CRUMA_BORDER = 18544;
	
	
	private const int BUFF_SLOTS = 4;
	private const int DEATH_DELAY = 1000; 
	
	
	private HerbTotem()
	{
		addSpawnId(CRUMA_BORDER);
		addAttackId(CRUMA_BORDER);
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if ((npc != null) && !npc.isDead())
		{
			if (evt.Equals("DESPAWN"))
			{
				if (npc.getVariables().getInt("HIT", 0) == 0)
				{
					npc.deleteMe();
				}
			}
			else if (evt.Equals("DEATH"))
			{
				npc.doDie(npc);
			}
		}
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		npc.getVariables().set("BUFF_SLOT", getRandom(1, BUFF_SLOTS));
		npc.setUndying(true);
		npc.disableCoreAI(true);
		startScriptTimer("DESPAWN", npc.getParameters().getInt("DespawnTime") * 1000, npc);
	}
	
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon, Skill skill)
	{
		Npc variables = npc.getVariables();
		variables.set("HIT", 1);
		
		if (((npc.getCurrentHp() - damage) > 1) || (variables.getInt("BUFFED", 0) == 1))
		{
			return;
		}
		
		variables.set("BUFFED", 1);
		var buff = npc.getParameters().getSkillHolder("Skill0" + variables.getInt("BUFF_SLOT") + "_ID")?.getSkill();if(buff==null)return;
		Party party = attacker.getParty();
		if (party != null)
		{
			foreach (Player member in party.getMembers())
			{
				giveBuff(npc, member, buff);
			}
		}
		else
		{
			giveBuff(npc, attacker, buff);
		}
		
		startScriptTimer("DEATH", DEATH_DELAY, npc);
	}
	
	
	private static void giveBuff(Npc npc, Player player, Skill buff)
	{
		npc.broadcastPacket(new MagicSkillUse(npc, player, buff.getId(), buff.getLevel(), 0, 0));
		buff.applyEffects(npc, player);
	}
	
	
	
}
