#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Keltas : NpcScript
{
	
	private const int KELTAS = 22341;
	private const int ENFORCER = 22342;
	private const int EXECUTIONER = 22343;
	
	
	private static readonly Location[] ENFORCER_SPAWN_POINTS =
	{
		new Location(-24540, 251404, -3320),
		new Location(-24100, 252578, -3060),
		new Location(-24607, 252443, -3074),
		new Location(-23962, 252041, -3275),
		new Location(-24381, 252132, -3090),
		new Location(-23652, 251838, -3370),
		new Location(-23838, 252603, -3095),
		new Location(-23257, 251671, -3360),
		new Location(-27127, 251106, -3523),
		new Location(-27118, 251203, -3523),
		new Location(-27052, 251205, -3523),
		new Location(-26999, 250818, -3523),
		new Location(-29613, 252888, -3523),
		new Location(-29765, 253009, -3523),
		new Location(-29594, 252570, -3523),
		new Location(-29770, 252658, -3523),
		new Location(-27816, 252008, -3527),
		new Location(-27930, 252011, -3523),
		new Location(-28702, 251986, -3523),
		new Location(-27357, 251987, -3527),
		new Location(-28859, 251081, -3527),
		new Location(-28607, 250397, -3523),
		new Location(-28801, 250462, -3523),
		new Location(-29123, 250387, -3472),
		new Location(-25376, 252368, -3257),
		new Location(-25376, 252208, -3257)
	};
	private static readonly Location[] EXECUTIONER_SPAWN_POINTS =
	{
		new Location(-24419, 251395, -3340),
		new Location(-24912, 252160, -3310),
		new Location(-25027, 251941, -3300),
		new Location(-24127, 252657, -3058),
		new Location(-25120, 252372, -3270),
		new Location(-24456, 252651, -3060),
		new Location(-24844, 251614, -3295),
		new Location(-28675, 252008, -3523),
		new Location(-27943, 251238, -3523),
		new Location(-27827, 251984, -3523),
		new Location(-27276, 251995, -3523),
		new Location(-28769, 251955, -3523),
		new Location(-27969, 251073, -3523),
		new Location(-27233, 250938, -3523),
		new Location(-26835, 250914, -3523),
		new Location(-26802, 251276, -3523),
		new Location(-29671, 252781, -3527),
		new Location(-29536, 252831, -3523),
		new Location(-29419, 253214, -3523),
		new Location(-27923, 251965, -3523),
		new Location(-28499, 251882, -3527),
		new Location(-28194, 251915, -3523),
		new Location(-28358, 251078, -3527),
		new Location(-28580, 251071, -3527),
		new Location(-28492, 250704, -3523)
	};
	
	
	private Npc _spawnedKeltas = null;
	private HashSet<Npc> _spawnedMonsters = new();
	
	
	public Keltas()
	{
		addKillId(KELTAS,ENFORCER,EXECUTIONER);
		addSpawnId(KELTAS);
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if(evt.StartsWith("return/")){
            if(_spawnedKeltas==null||_spawnedKeltas.isDead())return;
            int[] data=evt[7..].Split('/').Select(int.Parse).ToArray();
            var unit=addSpawn(data[0],new Location(data[1],data[2],data[3],data[4]));
            if(!unit.Removed)_spawnedMonsters.Add(unit);
            return;
        }
        if (evt.Equals("despawn"))
		{
			Npc keltas = _spawnedKeltas;
			if ((keltas != null) && !keltas.isDead())
			{
				keltas.broadcastSay(ChatType.NPC_SHOUT, NpcStringId.THAT_IS_IT_FOR_TODAY_LET_S_RETREAT_EVERYONE_PULL_BACK);
				keltas.deleteMe();
				
				despawnMinions();
			}
		}
	}
	
	
	private void spawnMinions()
	{
		foreach (Location loc in ENFORCER_SPAWN_POINTS)
		{
			Npc minion = addSpawn(ENFORCER, loc, false, 0, false);
			if(!minion.Removed)_spawnedMonsters.Add(minion);
		}
		
		foreach (Location loc in EXECUTIONER_SPAWN_POINTS)
		{
			Npc minion = addSpawn(EXECUTIONER, loc, false, 0, false);
			if(!minion.Removed)_spawnedMonsters.Add(minion);
		}
	}
	
	
	private void despawnMinions()
	{
		foreach(var n in _spawnedMonsters)n.deleteMe();_spawnedMonsters.Clear();_spawnedKeltas=null;
	}
	
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		if(npc.Id!=KELTAS){
            if(_spawnedMonsters.Remove(npc)){
                var home=npc.getSpawn().getLocation();
                startScriptTimer($"return/{npc.Id}/{home.X}/{home.Y}/{home.Z}/{home.Heading}",npc.Id==ENFORCER?60000:80000,_spawnedKeltas);
            }
            return;
        }
        cancelScriptTimers("despawn");
		despawnMinions();
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		_spawnedKeltas = npc;
		_spawnedKeltas.broadcastSay(ChatType.NPC_SHOUT, NpcStringId.GUYS_SHOW_THEM_OUR_POWER);
		spawnMinions();
		startScriptTimer("despawn", 1800000);
	}
}
