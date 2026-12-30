#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class WarriorShouts : NpcScript
{
	private static readonly int[] NPCS =
	{
		20376, 
		20398, 
		20520, 
		20522, 
		20738, 
		22011, 
		22012, 
		22013, 
		22014, 
		22015, 
		22016, 
	};
	private const string TIMER = "SHOUT";
	
	private WarriorShouts()
	{
		addSpawnId(NPCS);
		addKillId(NPCS);
	}
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (!evt.Equals(TIMER) || (npc == null))
		{
			return;
		}
		
		if (npc.isDead() || !npc.isSpawned())
		{
			cancelScriptTimer(TIMER, npc);
			return;
		}
		
		if (npc.isInCombat())
		{
			if (getRandom(100) < 10)
			{
				shout(npc, "ShoutMsg3");
			}
		}
		else if (getRandom(1000) < 17)
		{
			shout(npc, "ShoutMsg2");
		}
	}
	
	
	public override void onSpawn(Npc npc)
	{
		shout(npc, "ShoutMsg1");
		StatSet parameters = npc.getParameters();
		if ((parameters.getInt("ShoutMsg2", 0) > 0) || (parameters.getInt("ShoutMsg3", 0) > 0))
		{
			startScriptTimer(TIMER, 10000, npc, true);
		}
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		cancelScriptTimer(TIMER, npc);
		if (getRandom(100) < 30)
		{
			shout(npc, "ShoutMsg4");
		}
	}
	
	
	private void shout(Npc npc, string parameter)
	{
		int stringId = npc.getParameters().getInt(parameter, 0);
		if (stringId > 0)
		{
			npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_SHOUT, (NpcStringId)stringId));
		}
	}
	
	
}
