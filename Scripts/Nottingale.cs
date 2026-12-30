#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Nottingale : NpcScript
{
	
	private const int NOTTINGALE = 32627;
	
	
	private static readonly Dictionary<int, RadarControl> RADARS = new();
	static Nottingale()
 {
		RADARS.Add(2, new RadarControl(0, -184545, 243120, 1581, 2));
		RADARS.Add(5, new RadarControl(0, -192361, 254528, 3598, 1));
		RADARS.Add(6, new RadarControl(0, -174600, 219711, 4424, 1));
		RADARS.Add(7, new RadarControl(0, -181989, 208968, 4424, 1));
		RADARS.Add(8, new RadarControl(0, -252898, 235845, 5343, 1));
		RADARS.Add(9, new RadarControl(0, -212819, 209813, 4288, 1));
		RADARS.Add(10, new RadarControl(0, -246899, 251918, 4352, 1));
	}
	
	
	public Nottingale()
	{
		addStartNpc(NOTTINGALE);
		addTalkId(NOTTINGALE);
		addGreetingId(NOTTINGALE);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		switch (evt)
		{
			case "32627-02.html":
			case "32627-03.html":
			case "32627-04.html":
			{
				if (player.getClan() != null)
				{
					int clanId = player.getClanId();
					if (player.hasAccess(ClanAccess.ACCESS_AIRSHIP) && player.getClan().AirshipLicensed && !player.getClan().AirshipActive)
					{
						htmltext = evt;
					}
					else
					{
						QuestState qs = player.getQuestState("Q10273_GoodDayToFly");
						if ((qs != null) && qs.isCompleted())
						{
							htmltext = evt;
						}
						else
						{
							player.sendPacket(RADARS[2]);
							htmltext = "32627-01.html";
						}
					}
				}
				else
				{
					QuestState qs = player.getQuestState("Q10273_GoodDayToFly");
					if ((qs != null) && qs.isCompleted())
					{
						htmltext = evt;
					}
					else
					{
						player.sendPacket(RADARS[2]);
						htmltext = "32627-01.html";
					}
				}
				break;
			}
			case "32627-05.html":
			case "32627-06.html":
			case "32627-07.html":
			case "32627-08.html":
			case "32627-09.html":
			case "32627-10.html":
			{
				player.sendPacket(RADARS[int.Parse(evt.Substring(6, 2))]);
				htmltext = evt;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		return npc.getId() + ".html";
	}
}
