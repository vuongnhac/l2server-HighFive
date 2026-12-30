#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class SummonPrivatesOnDeath : NpcScript
{
	private static readonly int[] NPCS =
	{
		21652, 
		21653, 
		21654, 
		21655, 
		21656, 
		21657, 
	};
	
	private SummonPrivatesOnDeath()
	{
		addKillId(NPCS);
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		StatSet parameters = npc.getParameters();
		if (getRandom(100) >= parameters.getInt("SummonPrivateRate", 0))
		{
			return;
		}
		
		Npc pet=isSummon && killer.hasSummon()?killer.Summon:null;
		foreach (MinionHolder privates in npc.Minions("Privates"))
		{
			for (int i = 0; i < 1; i++)
			{
				Npc newNpc = addSpawn(privates.getId(), npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
				newNpc.setRunning();
				if(pet!=null){newNpc.addDamageHate(pet,0,500);continue;} newNpc.addDamageHate(killer, 0, 500);
				newNpc.attack(killer);
			}
		}
	}
	
	
}
