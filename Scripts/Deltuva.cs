#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Deltuva : NpcScript
{
	
	private const int DELTUVA = 32313;
	
	
	private static readonly Location TELEPORT = new Location(17934, 283189, -9701);
	
	
	public Deltuva()
	{
		addStartNpc(DELTUVA);
		addTalkId(DELTUVA);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		if (evt.equalsIgnoreCase("teleport"))
		{
			QuestState hostQuest = player.getQuestState("Q00132_MatrasCuriosity");
			if ((hostQuest == null) || !hostQuest.isCompleted())
			{
				return "32313-02.htm";
			}
			
			player.teleToLocation(TELEPORT);
		}
		
		return null;
	}
}
