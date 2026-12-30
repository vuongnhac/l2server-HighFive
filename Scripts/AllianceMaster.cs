#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class AllianceMaster : NpcScript
{
	
	private static readonly int[] NPCS =
	{
		30026,30031,30037,30066,30070,30109,30115,30120,30154,30174,
		30175,30176,30187,30191,30195,30288,30289,30290,30297,30358,
		30373,30462,30474,30498,30499,30500,30503,30504,30505,30508,
		30511,30512,30513,30520,30525,30565,30594,30595,30676,30677,
		30681,30685,30687,30689,30694,30699,30704,30845,30847,30849,
		30854,30857,30862,30865,30894,30897,30900,30905,30910,30913,
		31269,31272,31276,31279,31285,31288,31314,31317,31321,31324,
		31326,31328,31331,31334,31336,31755,31958,31961,31965,31968,
		31974,31977,31996,32092,32093,32094,32095,32096,32097,32098,
		32145,32146,32147,32150,32153,32154,32157,32158,32160,32171,
		32193,32196,32199,32202,32205,32206,32209,32210,32213,32214,
		32217,32218,32221,32222,32225,32226,32229,32230,32233,32234
	};
	
	
	
	private AllianceMaster()
	{
		addStartNpc(NPCS);
		addTalkId(NPCS);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		Clan clan = player.getClan();
		string[] commandStr = evt.Split(' ');
		string command = commandStr[0];
		if (command.Equals("create_ally"))
		{
			if (commandStr.Length < 2)
			{
				player.sendPacket(SystemMessageId.INCORRECT_ALLIANCE_NAME_PLEASE_TRY_AGAIN);
			}
			else if (clan == null)
			{
				player.sendPacket(SystemMessageId.ONLY_CLAN_LEADERS_MAY_CREATE_ALLIANCES);
			}
			else
			{
				clan.createAlly(player, commandStr[1]);
			}
			
			return null;
		}
		
		if (command.Equals("dissolve_ally"))
		{
			clan?.dissolveAlly(player);
			return null;
		}
		
		if (!"9001-01.htm".Equals(evt) && (clan == null))
		{
			return "9001-04.htm";
		}
		
		return evt;
	}
	
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		return "9001-01.htm";
	}
	
	
	
}
