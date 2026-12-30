#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class FameManager : NpcScript
{
	
	private static readonly int[] FAME_MANAGER =
	{
		36479, 
		36480, 
	};
	
	
	private const int MIN_LEVEL = 40;
	private const int DECREASE_COST = 5000;
	private const int REPUTATION_COST = 1000;
	private const int MIN_CLAN_LEVEL = 5;
	private const int CLASS_LEVEL = 2;
	
	
	private FameManager()
	{
		addStartNpc(FAME_MANAGER);
		addTalkId(FAME_MANAGER);
		addGreetingId(FAME_MANAGER);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		switch (evt)
		{
			case "36479.html":
			case "36479-02.html":
			case "36479-07.html":
			case "36480.html":
			case "36480-02.html":
			case "36480-07.html":
			{
				htmltext = evt;
				break;
			}
			case "decreasePk":
			{
				int pkKills = player.getPkKills();
				if (pkKills > 0)
				{
					int fame = player.getFame();
					int level = player.getLevel();
					if ((fame >= DECREASE_COST) && (level >= MIN_LEVEL) && (player.classTier() >= CLASS_LEVEL))
					{
						player.setFame(fame - DECREASE_COST);
						player.setPkKills(pkKills - 1);
						player.updateUserInfo();
						htmltext = npc.getId() + "-06.html";
					}
					else
					{
						htmltext = npc.getId() + "-01.html";
					}
				}
				else
				{
					htmltext = npc.getId() + "-05.html";
				}
				break;
			}
			case "clanRep":
			{
				Clan clan = player.getClan();
				if ((clan != null) && (clan.getLevel() >= MIN_CLAN_LEVEL))
				{
					int fame = player.getFame();
					int level = player.getLevel();
					if ((fame >= REPUTATION_COST) && (level >= MIN_LEVEL) && (player.classTier() >= CLASS_LEVEL))
					{
						player.setFame(fame - REPUTATION_COST);
						clan.addReputationScore(50);
						player.updateUserInfo();
						player.sendPacket(SystemMessageId.YOU_HAVE_ACQUIRED_50_CLAN_FAME_POINTS);
						htmltext = npc.getId() + "-04.html";
					}
					else
					{
						htmltext = npc.getId() + "-01.html";
					}
				}
				else
				{
					htmltext = npc.getId() + "-03.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		return ((player.getFame() > 0) && (player.getLevel() >= MIN_LEVEL) && (player.classTier() >= CLASS_LEVEL)) ? npc.getId() + ".html" : npc.getId() + "-01.html";
	}
	
	
	
}
