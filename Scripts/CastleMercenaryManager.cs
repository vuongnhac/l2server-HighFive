#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class CastleMercenaryManager : NpcScript
{
	
	private static readonly int[] NPCS =
	{
		35102, 
		35144, 
		35186, 
		35228, 
		35276, 
		35318, 
		35365, 
		35511, 
		35557, 
	};
	
	
	private CastleMercenaryManager()
	{
		addStartNpc(NPCS);
		addTalkId(NPCS);
		addGreetingId(NPCS);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		
		if (!player.isGM() && ((player.getClanId() != npc.getCastle().getOwnerId()) || !player.hasAccess(ClanAccess.CASTLE_MERCENARIES)))
		{
			return "mercmanager-no.html";
		}
		
		string htmltext = null;
		var args=evt.Split(' ',StringSplitOptions.RemoveEmptyEntries);if(args.Length==0)return null;
		switch (args[0])
		{
			case "limit":
			{
				Castle castle = npc.getCastle();
				
				string castleName = castle.getName();
				if (castleName.Equals("aden"))
				{
					htmltext=getHtm(player, "mercmanager-aden-limit.html");
				}
				else if (castleName.Equals("rune"))
				{
					htmltext=getHtm(player, "mercmanager-rune-limit.html");
				}
				else
				{
					htmltext=getHtm(player, "mercmanager-limit.html");
				}
				
				htmltext=htmltext.Replace("%feud_name%", Convert.ToString(1001000 + castle.getResidenceId()));
				
				break;
			}
			case "buy":
			{
				if (Scene.Signs.isSealValidationPeriod())
				{
					return MercenaryShop.Open(npc,player,args); 
				}
				else
				{
					htmltext = "mercmanager-ssq.html";
				}
				break;
			}
			case "main":
			{
				htmltext = onTalk(npc, player);
				break;
			}
			case "mercmanager-01.html":
			{
				htmltext = evt;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string htmltext;
		if (player.isGM() || ((player.getClanId() == npc.getCastle().getOwnerId()) && player.hasAccess(ClanAccess.CASTLE_MERCENARIES)))
		{
			if (npc.getCastle().getSiege().isInProgress())
			{
				htmltext = "mercmanager-siege.html";
			}
			else
			{
				switch (Scene.Signs.getSealOwner(SevenSigns.SEAL_STRIFE))
				{
					case SevenSigns.CABAL_DUSK:
					{
						htmltext = "mercmanager-dusk.html";
						break;
					}
					case SevenSigns.CABAL_DAWN:
					{
						htmltext = "mercmanager-dawn.html";
						break;
					}
					default:
					{
						htmltext = "mercmanager.html";
						break;
					}
				}
			}
		}
		else
		{
			htmltext = "mercmanager-no.html";
		}
		
		return htmltext;
	}
	
	
	
}
