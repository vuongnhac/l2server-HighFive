#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class QueenShyeed : NpcScript
{
	
	private const int SHYEED = 25671;
	private static readonly Location SHYEED_LOC = new Location(79634, -55428, -6104, 0);
	
	
	private const int RESPAWN = 86400000; 
	private const int RANDOM_RESPAWN = 43200000; 
	
	
	private readonly NestEffect MOB_BUFF_ZONE = new("22_16_stakato_mob_buff");
	private readonly NestEffect MOB_BUFF_DISPLAY_ZONE = new("22_16_stakato_mob_buff_display");
	private readonly NestEffect PC_BUFF_ZONE = new("22_16_stakato_pc_buff");
	
	
	private QueenShyeed()
	{
		addKillId(SHYEED);}
    public override void Initialize(){startScriptTimer("nest",1000,true);
		spawnShyeed();
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if(evt=="nest"){foreach(var z in new[]{MOB_BUFF_ZONE,MOB_BUFF_DISPLAY_ZONE,PC_BUFF_ZONE})z.Tick(Scene);return;}
        switch (evt)
		{
			case "respawn":
			{
				spawnShyeed();
				break;
			}
			case "despawn":
			{
				if (!npc.isDead())
				{
					startRespawn();
					npc.deleteMe();
				}
				break;
			}
		}
	}
	
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.SHYEED_S_CRY_IS_STEADILY_DYING_DOWN);
		startRespawn();
		PC_BUFF_ZONE.setEnabled(true);
	}
	
	
	private void spawnShyeed()
	{
		long respawn = Scene.Globals.getLong("QueenShyeedRespawn", 0);
		long remain = respawn != 0 ? respawn - UtcMillis() : 0;
		if (remain > 0)
		{
			PC_BUFF_ZONE.setEnabled(true);
			startScriptTimer("respawn", remain);
			return;
		}
		
		Npc npc = addSpawn(SHYEED, SHYEED_LOC, false, 0);
		startScriptTimer("despawn", 10800000, npc);
		PC_BUFF_ZONE.setEnabled(false);
		
		MOB_BUFF_ZONE.setEnabled(true);
		MOB_BUFF_DISPLAY_ZONE.setEnabled(true);
	}
	
	
	private void startRespawn()
	{
		int respawnTime = RESPAWN - getRandom(RANDOM_RESPAWN);
		Scene.Globals.set("QueenShyeedRespawn", Convert.ToString(UtcMillis() + respawnTime));
		startScriptTimer("respawn", respawnTime);
		
		MOB_BUFF_ZONE.setEnabled(false);
		MOB_BUFF_DISPLAY_ZONE.setEnabled(false);
	}
	
	
	
}
