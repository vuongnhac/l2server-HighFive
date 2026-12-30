#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class FortuneTelling : NpcScript
{
	
	private const int MINE = 32616;
	
	
	private const int COST = 1000;
	
	
	public FortuneTelling()
	{
		addStartNpc(MINE);
		addTalkId(MINE);
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string htmltext;
		if (player.getAdena() < COST)
		{
			htmltext = "lowadena.htm";
		}
		else
		{
			takeItems(player, Inventory.ADENA_ID, COST);
			htmltext = getHtm(player, "fortune.htm").Replace("%fortune%", Convert.ToString(getRandom(1800309, 1800695)));
		}
		
		return htmltext;
	}
}
