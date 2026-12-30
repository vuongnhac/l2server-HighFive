#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Natives : NpcScript
{
	
	private const int NATIVE = 32362;
	private const int INSURGENT = 32363;
	private const int TRAITOR = 32364;
	private const int INCASTLE = 32357;
	
	
	private const int MARK_OF_BETRAYAL = 9676; 
	private const int BADGES = 9674; 
	
	
	private static readonly int[] DOORS =
	{
		19250003,
		19250004,
	};
	
	
	public Natives()
	{
		addGreetingId(NATIVE);
		addGreetingId(INSURGENT);
		addGreetingId(INCASTLE);
		addStartNpc(TRAITOR);
		addStartNpc(INCASTLE);
		addTalkId(TRAITOR);
		addTalkId(INCASTLE);
		addSpawnId(NATIVE);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		int npcId = npc.getId();
		if (npcId == TRAITOR)
		{
			if (evt.equalsIgnoreCase("open_door"))
			{
				if (getQuestItemsCount(player, MARK_OF_BETRAYAL) >= 10)
				{
					takeItems(player, MARK_OF_BETRAYAL, 10);
					npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.ALRIGHT_NOW_LEODAS_IS_YOURS);
					Scene.Hellbound.updateTrust(-50, true);
					
					foreach (int doorId in DOORS)
					{
						Door door = Scene.getDoor(doorId);
						if (door != null)
						{
							door.openMe();
						}
					}
					
					cancelScriptTimers("close_doors");
					startScriptTimer("close_doors", 1800000, npc, player); 
				}
				else if (hasQuestItems(player, MARK_OF_BETRAYAL))
				{
					htmltext = "32364-01.htm";
				}
				else
				{
					htmltext = "32364-02.htm";
				}
			}
		}
		else if (npcId == INCASTLE)
		{
			if (evt.equalsIgnoreCase("FreeSlaves"))
			{
				if (getQuestItemsCount(player, BADGES) >= 5)
				{
					takeItems(player, BADGES, 5);
					npc.setBusy(true); 
					Scene.Hellbound.updateTrust(100, true);
					htmltext = "32357-02.htm";
					startScriptTimer("delete_me", 3000, npc);
				}
				else
				{
					htmltext = "32357-02a.htm";
				}
			}
		}
		
		return htmltext;
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		int npcId = npc.getId();
		if (npcId == TRAITOR)
		{
			if (evt.equalsIgnoreCase("close_doors"))
			{
				foreach (int doorId in DOORS)
				{
					Door door = Scene.getDoor(doorId);
					if (door != null)
					{
						door.closeMe();
					}
				}
			}
		}
		else if ((npcId == NATIVE) && evt.equalsIgnoreCase("hungry_death"))
		{
			npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.HUN_HUNGRY);
			npc.doDie(null);
		}
		else if (npcId == INCASTLE)
		{
			if (evt.equalsIgnoreCase("delete_me"))
			{
				npc.setBusy(false); 
				// FlushScene releases the spawn slot on deletion.
				npc.deleteMe();
			}
		}
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string htmltext = null;
		int hellboundLevel = Scene.Hellbound.getLevel();
		switch (npc.getId())
		{
			case NATIVE:
			{
				htmltext = hellboundLevel > 5 ? "32362-01.htm" : "32362.htm";
				break;
			}
			case INSURGENT:
			{
				htmltext = hellboundLevel > 5 ? "32363-01.htm" : "32363.htm";
				break;
			}
			case INCASTLE:
			{
				if (hellboundLevel < 9)
				{
					htmltext = "32357-01a.htm";
				}
				else if (hellboundLevel == 9)
				{
					htmltext = npc.isBusy() ? "32357-02.htm" : "32357-01.htm";
				}
				else
				{
					htmltext = "32357-01b.htm";
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		if ((npc.getId() == NATIVE) && (Scene.Hellbound.getLevel() < 6))
		{
			startScriptTimer("hungry_death", 600000, npc);
		}
	}
}
