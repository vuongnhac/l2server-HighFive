#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class TeleportWithCharm : NpcScript
{
	
	private const int WHIRPY = 30540;
	private const int TAMIL = 30576;
	
	
	private const int ORC_GATEKEEPER_CHARM = 1658;
	private const int DWARF_GATEKEEPER_TOKEN = 1659;
	
	
	private static readonly Location ORC_TELEPORT = new Location(-80826, 149775, -3043);
	private static readonly Location DWARF_TELEPORT = new Location(-80826, 149775, -3043);
	
	
	private TeleportWithCharm()
	{
		addStartNpc(WHIRPY, TAMIL);
		addTalkId(WHIRPY, TAMIL);
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		switch (npc.getId())
		{
			case WHIRPY:
			{
				if (hasQuestItems(player, DWARF_GATEKEEPER_TOKEN))
				{
					takeItems(player, DWARF_GATEKEEPER_TOKEN, 1);
					player.teleToLocation(DWARF_TELEPORT);
				}
				else
				{
					return "30540-01.htm";
				}
				break;
			}
			case TAMIL:
			{
				if (hasQuestItems(player, ORC_GATEKEEPER_CHARM))
				{
					takeItems(player, ORC_GATEKEEPER_CHARM, 1);
					player.teleToLocation(ORC_TELEPORT);
				}
				else
				{
					return "30576-01.htm";
				}
				break;
			}
		}
		
		return base.onTalk(npc, player);
	}
	
	
	
}
