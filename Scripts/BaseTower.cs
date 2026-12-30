#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class BaseTower : NpcScript
{
	
	private const int GUZEN = 22362;
	private const int KENDAL = 32301;
	private const int BODY_DESTROYER = 22363;
	
	
	private static readonly SkillHolder DEATH_WORD = new SkillHolder(5256, 1);
	
	
	private readonly Dictionary<int, Player> BODY_DESTROYER_TARGET_LIST = new();
	
	
	public BaseTower()
	{
		addKillId(GUZEN);
		addKillId(BODY_DESTROYER);
		addGreetingId(KENDAL);
		addAggroRangeEnterId(BODY_DESTROYER);
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (evt.equalsIgnoreCase("CLOSE"))
		{
			Scene.getDoor(20260004).closeMe();
		}
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		PlayerClass playerClass = player.getPlayerClass();
		if (playerClass==PlayerClass.HELL_KNIGHT || playerClass==PlayerClass.SOULTAKER)
		{
			return "32301-02.htm";
		}
		
		return "32301-01.htm";
	}
	
	
	
	public override void onAggroRangeEnter(Npc npc, Player player, bool isSummon)
	{
		int objectId = npc.getObjectId();
		if (!BODY_DESTROYER_TARGET_LIST.ContainsKey(objectId))
		{
			BODY_DESTROYER_TARGET_LIST.Add(objectId, player);
			npc.setTarget(player);
			npc.doCast(DEATH_WORD.getSkill());
		}
	}
	
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		switch (npc.getId())
		{
			case GUZEN:
			{
				
				addSpawn(KENDAL, npc.getSpawn().getLocation(), false, npc.getSpawn().getRespawnDelay(), false);
				Scene.getDoor(20260003).openMe();
				Scene.getDoor(20260004).openMe();
				startScriptTimer("CLOSE",60000);
				break;
			}
			case BODY_DESTROYER:
			{
				int objectId = npc.getObjectId();
				if (BODY_DESTROYER_TARGET_LIST.ContainsKey(objectId))
				{
					Player pl = BODY_DESTROYER_TARGET_LIST[objectId];
					if ((pl != null) && !pl.isDead())
					{
						pl.Effects.Remove(DEATH_WORD.Id);
					}
					
					BODY_DESTROYER_TARGET_LIST.Remove(objectId);
				}
				break;
			}
		}
	}
}
