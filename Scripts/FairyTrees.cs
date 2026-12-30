#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class FairyTrees : NpcScript
{
	
	private const int SOUL_GUARDIAN = 27189; 
	
	private static readonly int[] MOBS =
	{
		27185, 
		27186, 
		27187, 
		27188, 
	};
	
	
	private static readonly SkillHolder VENOMOUS_POISON = new SkillHolder(4243, 1); 
	
	
	private const int MIN_DISTANCE = 1500;
	
	
	private FairyTrees()
	{
		addKillId(MOBS);
		addSpawnId(MOBS);
	}
	
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		if (npc.calculateDistance3D(killer) <= MIN_DISTANCE)
		{
			for (int i = 0; i < 20; i++)
			{
				Npc guardian = addSpawn(SOUL_GUARDIAN, npc, false, 30000);
				if(isSummon && killer.hasSummon()){var pet=killer.Summon; guardian.attack(pet); if(getRandomBoolean()){guardian.setTarget(pet);guardian.doCast(VENOMOUS_POISON.getSkill());}continue;} Player attacker=killer;
				addAttackDesire(guardian, attacker);
				if (getRandomBoolean())
				{
					guardian.setTarget(attacker);
					guardian.doCast(VENOMOUS_POISON.getSkill());
				}
			}
		}
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		npc.setRandomWalking(false);
		npc.setImmobilized(true);
	}
	
	
	
}
