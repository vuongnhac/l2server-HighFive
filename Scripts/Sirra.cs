#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Sirra : NpcScript
{
	
	private const int SIRRA = 32762;
	
	
	private const int FREYA_INSTID = 139;
	private const int FREYA_HARD_INSTID = 144;
	
	
	private Sirra()
	{
		addGreetingId(SIRRA);
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		Instance world = npc.getInstanceWorld();
		if ((world != null) && (world.getTemplateId() == FREYA_INSTID))
		{
			return (world.isStatus(0)) ? "32762-easy.html" : "32762-easyfight.html";
		}
		else if ((world != null) && (world.getTemplateId() == FREYA_HARD_INSTID))
		{
			return (world.isStatus(0)) ? "32762-hard.html" : "32762-hardfight.html";
		}
		
		return "32762.html";
	}
	
	
	
}
