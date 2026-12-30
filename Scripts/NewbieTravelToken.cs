#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class NewbieTravelToken : NpcScript
{
	
	private const int TRANSFORMATION_1 = 111;
	private const int TRANSFORMATION_2 = 112;
	private const int TRANSFORMATION_3 = 124;
	
	
	private readonly Dictionary<string, Location> TOWNS = new();
	
	
	private readonly Dictionary<int, List<string>> GUIDES = new();
	
	private NewbieTravelToken()
	{
		TOWNS.Add("DE", new Location(12111, 16686, -4582)); 
		TOWNS.Add("DW", new Location(115632, -177996, -905)); 
		TOWNS.Add("EV", new Location(45475, 48359, -3060)); 
		TOWNS.Add("OV", new Location(-45032, -113598, -192)); 
		TOWNS.Add("KV", new Location(-119697, 44532, 380)); 
		TOWNS.Add("TI", new Location(-84081, 243227, -3723)); 
		
		GUIDES.Add(30598, new List<string>{"DE", "DW", "EV", "OV", "KV"}); 
		GUIDES.Add(30599, new List<string>{"DE", "DW", "TI", "OV", "KV"}); 
		GUIDES.Add(30600, new List<string>{"DW", "TI", "EV", "OV", "KV"}); 
		GUIDES.Add(30601, new List<string>{"DE", "TI", "EV", "OV", "KV"}); 
		GUIDES.Add(30602, new List<string>{"DE", "DW", "TI", "EV", "KV"}); 
		GUIDES.Add(32135, new List<string>{"TI", "DE", "EV", "DW", "OV"}); 
		
		foreach (int npcId in GUIDES.Keys.ToArray())
		{
			addStartNpc(npcId);
			addTalkId(npcId);
		}
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		if (npc == null)
		{
			return null;
		}
		
		List<string> towns = GUIDES.GetValueOrDefault(npc.getId());
		if ((towns == null) || !towns.Contains(evt))
		{
			return null;
		}
		
		string refusal = getRefusal(player);
		if (refusal != null)
		{
			return refusal;
		}
		
		player.teleToLocation(TOWNS[evt]);
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string refusal = getRefusal(player);
		return refusal != null ? refusal : npc.getId() + ".htm";
	}
	
	
	private string getRefusal(Player player)
	{
		if (player.getLevel() >= 20)
		{
			return "guide_teleport_over001.htm";
		}
		
		int transformationId = player.getTransformationId();
		if ((transformationId == TRANSFORMATION_1) || (transformationId == TRANSFORMATION_2) || (transformationId == TRANSFORMATION_3))
		{
			return "q194_noteleport.htm";
		}
		
		return null;
	}
	
	
}
