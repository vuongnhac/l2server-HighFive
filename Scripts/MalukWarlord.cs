#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class MalukWarlord : NpcScript
{
	
	private const int MALUK_WARLORD = 22839;
	
	
	private const int DEVIL_STRIKE = 6755;
	private const int REVIVAL = 6752;
	
	
	private const double TRIGGER_HP_THRESHOLD = 0.10;
	
	
	private MalukWarlord()
	{
		addAttackId(MALUK_WARLORD);
		addAggroRangeEnterId(MALUK_WARLORD);
	}
	
	
	
	public override void onAggroRangeEnter(Npc npc, Player player, bool isSummon)
	{
		if ((player == null))
		{
			return;
		}
		
		if (npc.getCurrentMp() < new Skill(DEVIL_STRIKE, 1).getMpConsume())
		{
			return;
		}
		
		if (npc.calculateDistance3D(player) < 200)
		{
			npc.setTarget(player);
			npc.doCast(new Skill(DEVIL_STRIKE, 1));
		}
	}
	
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if (npc.getCurrentHp() > (npc.getMaxHp() * TRIGGER_HP_THRESHOLD))
		{
			return;
		}
		
		if (npc.getCurrentMp() < new Skill(REVIVAL, 1).getMpConsume())
		{
			return;
		}
		npc.setTarget(npc);
		npc.doCast(new Skill(REVIVAL, 1));
	}
	
	
	
}
