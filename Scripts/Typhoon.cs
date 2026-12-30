#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Typhoon : NpcScript
{
	
	private const int TYPHOON = 25539;
	private const int SANDSTORM = 32350;
	
	
	private static readonly SkillHolder STORM = new SkillHolder(5434, 1); 
	private const int STORM_RANGE = 300;
	
	
	public Typhoon()
	{
		addAggroRangeEnterId(TYPHOON);
		addSpawnId(TYPHOON);
		addSpellFinishedId(TYPHOON);
		
		}
    public override void Initialize()
    {
        foreach(var m in Scene.Visible().Where(m=>m.T.Id==TYPHOON&&m.Hp>0))onSpawn(Scene.Wrap(m));
    }
    public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (evt.equalsIgnoreCase("CAST") && (npc != null) && !npc.isDead())
		{
			npc.doCast(STORM.getSkill());
			startScriptTimer("CAST", 5000, npc);
		}
	}
	
	
	
	public override void onAggroRangeEnter(Npc npc, Player player, bool isSummon)
	{
		npc.doCast(STORM.getSkill());
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		startScriptTimer("CAST", 5000, npc);
	}
	
	
	
	public override void onSpellFinished(Npc npc, Player player, Skill skill)
	{
		if (skill.getId() != STORM.getSkillId())
		{
			return;
		}
		
		foreach (Npc sandstorm in npc.Nearby(STORM_RANGE, false))
		{
			if (sandstorm.getId() == SANDSTORM)
			{
				sandstorm.deleteMe();
			}
		}
	}
}
