#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class ShadowSummoner : NpcScript
{
	
	private const int SHADOW_SUMMONER = 25722;
	private const int DEMONS_BANQUET = 25731;
	
	
	private const int SUMMON_SUBORDINATE = 6841;
	
	
	private const int SPAWN_COUNT = 3;
	private const int MIN_ADD_SPAWN = 1;
	private const int MAX_ADD_SPAWN = 3;
	
	
	private ShadowSummoner()
	{
		addAttackId(SHADOW_SUMMONER);
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (evt.Equals("SPAWN_MINIONS") && (npc != null) && !npc.isDead())
		{
			Player playable = npc.SummonTarget; if(playable==null)return;
			int spawnCount = SPAWN_COUNT + getRandom(MIN_ADD_SPAWN, MAX_ADD_SPAWN);
			for (int i = 0; i < spawnCount; i++)
			{
				Npc spawn = addSpawn(DEMONS_BANQUET, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), true, 0, true);
				addAttackDesire(spawn, playable);
			}
		}
	}
	
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		int valShadowSummoner = npc.getScriptValue();
		if (valShadowSummoner >= 1)
		{
			return;
		}
		
		if (npc.getCurrentHp() > (npc.getMaxHp() / 2))
		{
			return;
		}
		
		npc.SummonTarget=attacker;
		npc.setScriptValue(valShadowSummoner + 1);
		npc.setTarget(npc);
		npc.doCast(new Skill(SUMMON_SUBORDINATE, 1));
		startScriptTimer("SPAWN_MINIONS", 5000, npc);
	}
	
	
	
}
