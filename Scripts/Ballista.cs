#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Ballista : NpcScript
{
	
	private static readonly int[] BALLISTA =
	{
		35685, 
		35723, 
		35754, 
		35792, 
		35823, 
		35854, 
		35892, 
		35923, 
		35961, 
		35999, 
		36030, 
		36068, 
		36106, 
		36137, 
		36168, 
		36206, 
		36244, 
		36282, 
		36313, 
		36351, 
		36389, 
	};
	
	
	private static readonly SkillHolder BOMB = new SkillHolder(2342, 1); 
	
	private const int MIN_CLAN_LV = 5;
	
	
	private Ballista()
	{
		addSkillSeeId(BALLISTA);
		addSpawnId(BALLISTA);
	}
	
	
	
	public override void onSkillSee(Npc npc, Player caster, Skill skill, List<object> targets, bool isSummon)
	{
		if ((skill != null) && (targets.Contains(npc)) && (getRandom(100) < 40) && (skill == BOMB.getSkill()))
		{
			if (npc.getFort().getSiege().isInProgress() && (caster.getClan() != null) && (caster.getClan().getLevel() >= MIN_CLAN_LV))
			{
				caster.getClan().addReputationScore(30);
				caster.sendPacket(SystemMessageId.THE_BALLISTA_HAS_BEEN_SUCCESSFULLY_DESTROYED_THE_CLAN_S_REPUTATION_WILL_BE_INCREASED);
			}
			
			npc.doDie(caster);
		}
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		npc.disableCoreAI(true);
		npc.setUndying(true);
	}
	
	
	
}
