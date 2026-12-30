#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class DemonPrince : NpcScript
{
	
	private const int DEMON_PRINCE = 25540;
	private const int FIEND = 25541;
	
	
	private static readonly SkillHolder UD = new SkillHolder(5044, 2);
	private static readonly SkillHolder[] AOE =
	{
		new SkillHolder(5376, 4),
		new SkillHolder(5376, 5),
		new SkillHolder(5376, 6),
	};
	
	private readonly Dictionary<int, Boolean> ATTACK_STATE = new();
	
	
	public DemonPrince()
	{
		addAttackId(DEMON_PRINCE);
		addKillId(DEMON_PRINCE);
		addSpawnId(FIEND);
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (evt.equalsIgnoreCase("cast") && (npc != null) && (npc.getId() == FIEND) && !npc.isDead())
		{
			npc.doCast(getRandomEntry(AOE).getSkill());
		}
	}
	
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon, Skill skill)
	{
		if (!npc.isDead())
		{
			int objectId = npc.getObjectId();
			if (!ATTACK_STATE.ContainsKey(objectId) && (npc.getCurrentHp() < (npc.getMaxHp() * 0.5)))
			{
				npc.doCast(UD.getSkill());
				spawnMinions(npc);
				ATTACK_STATE[objectId]=false;
			}
			else if ((npc.getCurrentHp() < (npc.getMaxHp() * 0.1)) && ATTACK_STATE.ContainsKey(objectId) && !ATTACK_STATE[objectId])
			{
				npc.doCast(UD.getSkill());
				spawnMinions(npc);
				ATTACK_STATE[objectId]=true;
			}
			
			if (getRandom(1000) < 10)
			{
				spawnMinions(npc);
			}
		}
	}
	
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		ATTACK_STATE.Remove(npc.getObjectId());
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		if (npc.getId() == FIEND)
		{
			startScriptTimer("cast", 15000, npc);
		}
	}
	
	
	private void spawnMinions(Npc master)
	{
		if ((master != null) && !master.isDead())
		{
			int instanceId = master.getInstanceId();
			int x = master.getX();
			int y = master.getY();
			int z = master.getZ();
			addSpawn(FIEND, x + 200, y, z, 0, false, 0, false, instanceId);
			addSpawn(FIEND, x - 200, y, z, 0, false, 0, false, instanceId);
			addSpawn(FIEND, x - 100, y - 140, z, 0, false, 0, false, instanceId);
			addSpawn(FIEND, x - 100, y + 140, z, 0, false, 0, false, instanceId);
			addSpawn(FIEND, x + 100, y - 140, z, 0, false, 0, false, instanceId);
			addSpawn(FIEND, x + 100, y + 140, z, 0, false, 0, false, instanceId);
		}
	}
}
