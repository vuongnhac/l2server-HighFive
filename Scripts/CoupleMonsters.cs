#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class CoupleMonsters : NpcScript
{
	private const int CHAKRAM_BEETLE = 21432;
	private const int JAMADHR_BEETLE = 21433;
	private const int PARTNER_RANGE = 100;
	private const string EVENT_SELF_BUFF = "SELF_BUFF";
	
	private CoupleMonsters()
	{
		addKillId(CHAKRAM_BEETLE, JAMADHR_BEETLE);
	}
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (evt.Equals(EVENT_SELF_BUFF) && (npc != null) && !npc.isDead())
		{
			object target = npc.getTarget();
			castOnSelf(npc, npc.getParameters().getSkillHolder("SelfBuff"));
			npc.RestoreTarget(target);
		}
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		Npc monster = npc;
		if (monster.hasMinions())
		{
			foreach (Npc minion in monster.getMinionList().getSpawnedMinions())
			{
				avenge(minion, npc);
			}
		}
		
		Npc leader = monster.getLeader();
		if (leader != null)
		{
			avenge(leader, npc);
		}
	}
	
	private void avenge(Npc partner, Npc fallen)
	{
		if (partner.isDead() || (partner.calculateDistance3D(fallen) >= PARTNER_RANGE))
		{
			return;
		}
		
		object target = partner.getTarget();
		Skill heal = castOnSelf(partner, partner.getParameters().getSkillHolder("MagicHeal"));
		if (heal == null)
		{
			castOnSelf(partner, partner.getParameters().getSkillHolder("SelfBuff"));
		}
		else
		{
			
			startScriptTimer(EVENT_SELF_BUFF, heal.getHitTime() + 500, partner);
		}
		
		partner.RestoreTarget(target);
        if(target is Player actor){partner.clearAggroList();partner.addDamageHate(actor,0,1000);}
        if(target is Npc enemy){partner.clearAggroList();partner.addDamageHate(enemy,0,1000);}
    }
    private Skill castOnSelf(Npc monster, SkillHolder holder)
	{
		if (holder == null)
		{
			return null;
		}
		
		Skill skill = holder.getSkill();
		if ((monster.getCurrentMp() <= skill.getMpConsume()) || (monster.getCurrentHp() <= skill.getHpConsume()) || monster.isSkillDisabled(skill))
		{
			return null;
		}
		
		monster.setTarget(monster);
		monster.doCast(skill);
		return skill;
	}
	
	
}
