#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class BerserkerMonsters : NpcScript
{
	
	private const int RAGE_MIGHT = 4317;
	
	
	private const int CLAN_HELP_RANGE = 300;
	
	
	private static readonly Dictionary<int,int> BERSERKERS = new();
	static BerserkerMonsters()
 {
		BERSERKERS.Add(20086, 3); 
		BERSERKERS.Add(20248, 2); 
		BERSERKERS.Add(20267, 1); 
		BERSERKERS.Add(20601, 3); 
		BERSERKERS.Add(21208, 3); 
		BERSERKERS.Add(21212, 4); 
		BERSERKERS.Add(21216, 3); 
		BERSERKERS.Add(21220, 4); 
		BERSERKERS.Add(21224, 3); 
		BERSERKERS.Add(21228, 2); 
		BERSERKERS.Add(21232, 3); 
		BERSERKERS.Add(21236, 4); 
		BERSERKERS.Add(21240, 3); 
		BERSERKERS.Add(21244, 4); 
		BERSERKERS.Add(21248, 3); 
		BERSERKERS.Add(21252, 2); 
		BERSERKERS.Add(21269, 3); 
		BERSERKERS.Add(21271, 3); 
		BERSERKERS.Add(21327, 3); 
		BERSERKERS.Add(21332, 3); 
		BERSERKERS.Add(21336, 1); 
		BERSERKERS.Add(21339, 3); 
		BERSERKERS.Add(21340, 1); 
		BERSERKERS.Add(21353, 1); 
		BERSERKERS.Add(21358, 1); 
		BERSERKERS.Add(21362, 1); 
		BERSERKERS.Add(21365, 1); 
		BERSERKERS.Add(21366, 1); 
		BERSERKERS.Add(21382, 3); 
		BERSERKERS.Add(21410, 3); 
		BERSERKERS.Add(21420, 3); 
	}
	
	private BerserkerMonsters()
	{
		
		var clans=Zone.Types.Values.Where(t=>BERSERKERS.ContainsKey(t.Id)).SelectMany(t=>t.Clans).ToHashSet();
        foreach(var t in Zone.Types.Values)
            if(t.Clans.Any(clans.Contains))addKillId(t.Id);
    }
    public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		foreach (Npc berserker in npc.Nearby(CLAN_HELP_RANGE, true))
		{
			if(!BERSERKERS.TryGetValue(berserker.getId(),out var maxRoarCount))continue;
			if (berserker.isDead() || !berserker.isInMyClan(npc))
			{
				continue;
			}
			
			
			int roarCount = berserker.getScriptValue();
			if (roarCount >= maxRoarCount)
			{
				continue;
			}
			
			Skill skill = new Skill(RAGE_MIGHT, roarCount + 1);
			if ((skill != null) && (berserker.getCurrentMp() > skill.getMpConsume()) && (berserker.getCurrentHp() > skill.getHpConsume()) && !berserker.isSkillDisabled(skill))
			{
				berserker.setTarget(berserker);
				berserker.doCast(skill);
			}
			
			berserker.setScriptValue(roarCount + 1);
		}
	}
	
	
}
