#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class HellboundCore : NpcScript
{
	
	private const int NAIA = 18484;
	private const int HELLBOUND_CORE = 32331;
	
	
	private static readonly SkillHolder BEAM = new SkillHolder(5493, 1);
	
	
	public HellboundCore()
	{
		addSpawnId(HELLBOUND_CORE, NAIA);
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (evt.equalsIgnoreCase("cast") && (Scene.Hellbound.getLevel() <= 6))
		{
			foreach(var naia in Scene.Visible().Where(m=>m.T.Id==NAIA).Select(Scene.Wrap).Where(n=>n.InstanceId==npc.InstanceId && npc.calculateDistance3D(n)<=900).ToArray())
			{
				if ((naia != null) && naia.isMonster() && (naia.getId() == NAIA) && !naia.isDead() && !naia.isCastingNow())
				{
					naia.setTarget(npc);
					naia.doCast(BEAM.getSkill());
				}
			}
			startScriptTimer("cast", 10000, npc);
		}
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		if (npc.getId() == NAIA)
		{
			npc.setRandomWalking(false);
		}
		else
		{
			startScriptTimer("cast", 10000, npc);
		}
	}
}
