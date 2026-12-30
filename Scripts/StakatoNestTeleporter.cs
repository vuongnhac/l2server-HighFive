#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class StakatoNestTeleporter : NpcScript
{
	
	private static readonly Location[] LOCS =
	{
		new Location(80456, -52322, -5640),
		new Location(88718, -46214, -4640),
		new Location(87464, -54221, -5120),
		new Location(80848, -49426, -5128),
		new Location(87682, -43291, -4128)
	};
	
	
	private const int KINTAIJIN = 32640;
	private const int PARTY_TELEPORT_RANGE = 2000;
	
	
	private StakatoNestTeleporter()
	{
		addStartNpc(KINTAIJIN);
		addTalkId(KINTAIJIN);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		int index = int.Parse(evt) - 1;
		if (index >= 0 && LOCS.Length > index)
		{
			Location loc = LOCS[index];
			Party party = player.getParty();
			if (party != null)
			{
				foreach (Player partyMember in party.getMembers())
				{
					if ((partyMember != player) && partyMember.isInsideRadius3D(npc, PARTY_TELEPORT_RANGE))
					{
						partyMember.teleToLocation(loc, true);
					}
				}
			}
			
			player.teleToLocation(loc, false);
		}
		
		return null;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState accessQuest = player.getQuestState("Q00240_ImTheOnlyOneYouCanTrust");
		return (((accessQuest != null) && accessQuest.isCompleted()) ? "32640.htm" : "32640-no.htm");
	}
	
	
	
}
