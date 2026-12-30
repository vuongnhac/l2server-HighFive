#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class HuntingGroundsTeleport : NpcScript
{
	
	
	private static readonly int[] PRIESTS =
	{
		31078, 31079, 31080, 31081, 31082, 31083, 31084, 31085, 31086, 31087,
		31088, 31089, 31090, 31091, 31168, 31169, 31692, 31693, 31694, 31695,
		31997, 31998
	};
	
	private static readonly int[] DAWN_NPCS =
	{
		31078, 31079, 31080, 31081, 31082, 31083, 31084, 31168, 31692, 31694,
		31997
	};
	
	
	
	private HuntingGroundsTeleport()
	{
		addStartNpc(PRIESTS);
		addTalkId(PRIESTS);
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		SevenSigns ss = Scene.Signs;
		int objectId = player.getObjectId();
		int playerCabal = ss.getPlayerCabal(objectId);
		if (playerCabal == SevenSigns.CABAL_NULL)
		{
			return DAWN_NPCS.Contains(npc.getId()) ? "dawn_tele-no.htm" : "dusk_tele-no.htm";
		}
		
		string htmltext = "";
		bool check = ss.isSealValidationPeriod() && (playerCabal == ss.getSealOwner(SevenSigns.SEAL_GNOSIS)) && (ss.getPlayerSeal(objectId) == SevenSigns.SEAL_GNOSIS);
		switch (npc.getId())
		{
			case 31078:
			case 31085:
			{
				htmltext = check ? "low_gludin.htm" : "hg_gludin.htm";
				break;
			}
			case 31079:
			case 31086:
			{
				htmltext = check ? "low_gludio.htm" : "hg_gludio.htm";
				break;
			}
			case 31080:
			case 31087:
			{
				htmltext = check ? "low_dion.htm" : "hg_dion.htm";
				break;
			}
			case 31081:
			case 31088:
			{
				htmltext = check ? "low_giran.htm" : "hg_giran.htm";
				break;
			}
			case 31082:
			case 31089:
			{
				htmltext = check ? "low_heine.htm" : "hg_heine.htm";
				break;
			}
			case 31083:
			case 31090:
			{
				htmltext = check ? "low_oren.htm" : "hg_oren.htm";
				break;
			}
			case 31084:
			case 31091:
			{
				htmltext = check ? "low_aden.htm" : "hg_aden.htm";
				break;
			}
			case 31168:
			case 31169:
			{
				htmltext = check ? "low_hw.htm" : "hg_hw.htm";
				break;
			}
			case 31692:
			case 31693:
			{
				htmltext = check ? "low_goddard.htm" : "hg_goddard.htm";
				break;
			}
			case 31694:
			case 31695:
			{
				htmltext = check ? "low_rune.htm" : "hg_rune.htm";
				break;
			}
			case 31997:
			case 31998:
			{
				htmltext = check ? "low_schuttgart.htm" : "hg_schuttgart.htm";
				break;
			}
			default:
			{
				break;
			}
		}
		
		return htmltext;
	}
	
	
	
}
