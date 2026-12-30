#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class GeneralDilios : NpcScript
{
	private const int GENERAL_ID = 32549;
	private const int GUARD_ID = 32619;
	
	private Npc _general = null;
	private HashSet<Npc> _guards = new();
	
	private static readonly NpcStringId[] DILIOS_TEXT =
	{
		NpcStringId.MESSENGER_INFORM_THE_PATRONS_OF_THE_KEUCEREUS_ALLIANCE_BASE_WE_RE_GATHERING_BRAVE_ADVENTURERS_TO_ATTACK_TIAT_S_MOUNTED_TROOP_THAT_S_ROOTED_IN_THE_SEED_OF_DESTRUCTION,
		
		
		NpcStringId.MESSENGER_INFORM_THE_BROTHERS_IN_KUCEREUS_CLAN_OUTPOST_BRAVE_ADVENTURERS_WHO_HAVE_CHALLENGED_THE_SEED_OF_INFINITY_ARE_CURRENTLY_INFILTRATING_THE_HALL_OF_EROSION_THROUGH_THE_DEFENSIVELY_WEAK_HALL_OF_SUFFERING,
		
		NpcStringId.MESSENGER_INFORM_THE_PATRONS_OF_THE_KEUCEREUS_ALLIANCE_BASE_THE_SEED_OF_INFINITY_IS_CURRENTLY_SECURED_UNDER_THE_FLAG_OF_THE_KEUCEREUS_ALLIANCE
		
	};
	
	
	public GeneralDilios()
	{
		addSpawnId(GENERAL_ID, GUARD_ID);
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (evt.StartsWith("command_"))
		{
			int value = int.Parse(evt.Substring(8));
			if (value < 6)
			{
				_general.broadcastPacket(new NpcSay(_general.getObjectId(), ChatType.NPC_GENERAL, GENERAL_ID, NpcStringId.STABBING_THREE_TIMES));
				startScriptTimer("guard_animation_0", 3400);
			}
			else
			{
				value = -1;
				_general.broadcastPacket(new NpcSay(_general.getObjectId(), ChatType.NPC_SHOUT, GENERAL_ID, getRandomEntry(DILIOS_TEXT)));
			}
			
			startScriptTimer("command_" + (value + 1), 60000);
		}
		else if (evt.StartsWith("guard_animation_"))
		{
			int value = int.Parse(evt.Substring(16));
			_guards.RemoveWhere(g=>g.isDead()); foreach (Npc guard in _guards)
			{
				Scene.Out.Add(Packets.SocialAction(guard.getObjectId(),4));
			}
			
			if (value < 2)
			{
				startScriptTimer("guard_animation_" + (value + 1), 1500);
			}
		}
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		int npcId = npc.getId();
		if (npcId == GENERAL_ID)
		{
			if(_general==null)startScriptTimer("command_0",60000);
			_general = npc;
		}
		else if (npcId == GUARD_ID)
		{
			_guards.Add(npc);
		}
	}
}
