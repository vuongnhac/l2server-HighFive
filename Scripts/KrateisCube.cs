#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class KrateisCube : NpcScript
{
	
	private static readonly int[] MONSTERS =
	{
		18579,
		18580,
		18581,
		18582,
		18583,
		18584,
		18585,
		18586,
		18587,
		18588,
		18589,
		18590,
		18591,
		18592,
		18593,
		18594,
		18595,
		18596,
		18597,
		18598,
		18599,
		18600,
	};
	
	
	public KrateisCube()
	{
		addKillId(MONSTERS);
	}
	
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		if (player != null)
		{
			KrateiArena arena = player.getKrateiArena();
			if (arena != null)
			{
				arena.addPoints(player, false);
			}
		}
	}
	
	
	
}
