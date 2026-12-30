#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class SymbolMaker : NpcScript
{
	
	private static readonly int[] NPCS =
	{
		31046, 
		31047, 
		31048, 
		31049, 
		31050, 
		31051, 
		31052, 
		31053, 
		31264, 
		31308, 
		31953, 
	};
	
	
	private SymbolMaker()
	{
		addGreetingId(NPCS);
		addStartNpc(NPCS);
		addTalkId(NPCS);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		switch (evt)
		{
			case "symbol_maker.htm":
			case "symbol_maker-1.htm":
			case "symbol_maker-2.htm":
			case "symbol_maker-3.htm":
			{
				htmltext = evt;
				break;
			}
			default:return Trade.Symbols(player,evt);
        }
        return htmltext;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		return "symbol_maker.htm";
	}
	
	
	
}
