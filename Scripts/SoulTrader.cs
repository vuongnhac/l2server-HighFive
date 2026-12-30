#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class SoulTrader : NpcScript
{
	
	private const int ASYATEI = 32546;
	
	private const int MARK_OF_KEUCEREUS_STAGE_2 = 13692;
	
	private SoulTrader()
	{
		addGreetingId(ASYATEI);
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		return player.getInventory().getItemByItemId(MARK_OF_KEUCEREUS_STAGE_2) == null ? "32546-01.html" : "32546-02.html";
	}
	
	
}
