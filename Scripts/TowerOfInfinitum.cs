#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class TowerOfInfinitum : NpcScript
{
	
	private const int JERIAN = 32302;
	private const int GK_FIRST = 32745;
	private const int GK_LAST = 32752;
	
	
	private const int PASS_SKILL = 2357;
	
	
	private static readonly Dictionary<int, Location[]> TELE_COORDS = new();
	static TowerOfInfinitum()
 {
		TELE_COORDS.Add(32745, new Location[]
		{
			new Location(-22208, 277122, -13376),
			null
		});
		TELE_COORDS.Add(32746, new Location[]
		{
			new Location(-22208, 277106, -11648),
			new Location(-22208, 277074, -15040)
		});
		TELE_COORDS.Add(32747, new Location[]
		{
			new Location(-22208, 277120, -9920),
			new Location(-22208, 277120, -13376)
		});
		TELE_COORDS.Add(32748, new Location[]
		{
			new Location(-19024, 277126, -8256),
			new Location(-22208, 277106, -11648)
		});
		TELE_COORDS.Add(32749, new Location[]
		{
			new Location(-19024, 277106, -9920),
			new Location(-22208, 277122, -9920)
		});
		TELE_COORDS.Add(32750, new Location[]
		{
			new Location(-19008, 277100, -11648),
			new Location(-19024, 277122, -8256)
		});
		TELE_COORDS.Add(32751, new Location[]
		{
			new Location(-19008, 277100, -13376),
			new Location(-19008, 277106, -9920)
		});
		TELE_COORDS.Add(32752, new Location[]
		{
			new Location(14602, 283179, -7500),
			new Location(-19008, 277100, -11648)
		});
	}
	
	
	public TowerOfInfinitum()
	{
		addStartNpc(JERIAN);
		addTalkId(JERIAN);
		
		for (int i = GK_FIRST; i <= GK_LAST; i++)
		{
			addStartNpc(i);
			addTalkId(i);
		}
	}
	
	private static readonly Location ENTER_LOCATION = new Location(-22204, 277056, -15023);
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = evt;
		int npcId = npc.getId();
		if (evt.equalsIgnoreCase("enter") && (npcId == JERIAN))
		{
			if (Scene.Hellbound.getLevel() >= 11)
			{
				Party party = player.getParty();
				if ((party != null) && (party.getLeaderObjectId() == player.getObjectId()))
				{
					foreach (Player partyMember in party.getMembers())
					{
						if (!LocationUtil.checkIfInRange(300, partyMember, npc, true) || !partyMember.isAffectedBySkill(PASS_SKILL))
						{
							return "32302-02.htm";
						}
					}
					
					foreach (Player partyMember in party.getMembers())
					{
						partyMember.teleToLocation(ENTER_LOCATION, true);
					}
					
					htmltext = null;
				}
				else
				{
					htmltext = "32302-02a.htm";
				}
			}
			else
			{
				htmltext = "32302-02b.htm";
			}
		}
		else if ((evt.equalsIgnoreCase("up") || evt.equalsIgnoreCase("down")) && (npcId >= GK_FIRST) && (npcId <= GK_LAST))
		{
			int direction = evt.equalsIgnoreCase("up") ? 0 : 1;
			Party party = player.getParty();
			if (party == null)
			{
				htmltext = "gk-noparty.htm";
			}
			else if (!party.isLeader(player))
			{
				htmltext = "gk-noreq.htm";
			}
			else
			{
				foreach (Player partyMember in party.getMembers())
				{
					if (!LocationUtil.checkIfInRange(1000, partyMember, npc, false) || (Math.Abs(partyMember.getZ() - npc.getZ()) > 100))
					{
						return "gk-noreq.htm";
					}
				}
				
				Location tele = TELE_COORDS[npcId][direction];
				if (tele != null)
				{
					foreach (Player partyMember in party.getMembers())
					{
						partyMember.teleToLocation(tele, true);
					}
				}
				
				htmltext = null;
			}
		}
		
		return htmltext;
	}
}
