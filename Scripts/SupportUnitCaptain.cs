#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class SupportUnitCaptain : NpcScript
{
	
	private static readonly int[] UNIT_CAPTAIN =
	{
		35662, 
		35694, 
		35731, 
		35763, 
		35800, 
		35831, 
		35863, 
		35900, 
		35932, 
		35970, 
		36007, 
		36039, 
		36077, 
		36114, 
		36145, 
		36177, 
		36215, 
		36253, 
		36290, 
		36322, 
		36360, 
	};
	
	
	private const int EPAULETTE = 9912; 
	private const int RED_MEDITATION = 9931; 
	private const int BLUE_DIV_PROTECTION = 9932; 
	private const int BLUE_EXPLOSION = 10416; 
	private const int BLUE_M_EXPLOSION = 10417; 
	private const int RED_MIN_CLARITY = 9917; 
	private const int RED_MAX_CLARITY = 9918; 
	private const int RED_MENTAL_REG = 9928; 
	private const int BLUE_PROTECTION = 9929; 
	private const int BLUE_INVIS = 9920; 
	private const int BLUE_DEFENSE = 9916; 
	private const int BLACK_ESCAPE = 9923; 
	private const int BLUE_HEALING = 9924; 
	private const int RED_RECOVERY = 9925; 
	private const int BLUE_DEFENSE2 = 9926; 
	private const int BLUE_M_DEFENSE = 9927; 
	private const int RED_LIFE_FORCE = 10518; 
	private const int BLUE_GREAT_HEALING = 10424; 
	private const int WHITE_FIRE = 10421; 
	private static readonly int[] COMMON_TALISMANS =
	{
		9914, 
		9915, 
		9920, 
		9921, 
		9922, 
		9933, 
		9934, 
		9935, 
		9936, 
		9937, 
		9938, 
		9939, 
		9940, 
		9941, 
		9942, 
		9943, 
		9944, 
		9945, 
		9946, 
		9947, 
		9948, 
		9949, 
		9950, 
		9952, 
		9953, 
		9954, 
		9955, 
		9956, 
		9957, 
		9958, 
		9959, 
		9960, 
		9961, 
		9962, 
		9963, 
		9964, 
		9965, 
		10418, 
		10420, 
		10519, 
		10422, 
		10423, 
	};
	
	
	private SupportUnitCaptain()
	{
		addStartNpc(UNIT_CAPTAIN);
		addTalkId(UNIT_CAPTAIN);
		addGreetingId(UNIT_CAPTAIN);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		int fortOwner = npc.getFort().getOwnerClan() == null ? 0 : npc.getFort().getOwnerClan().getId();
		if ((player.getClan() == null) || (player.getClanId() != fortOwner))
		{
			return "unitcaptain-04.html";
		}
		
		string htmltext = null;
		int itemId = 0;
		switch (evt)
		{
			case "unitcaptain.html":
			case "unitcaptain-01.html":
			{
				htmltext = evt;
				break;
			}
			case "giveTalisman":
			{
				if (getQuestItemsCount(player, EPAULETTE) < 10)
				{
					htmltext = "unitcaptain-05.html";
					break;
				}
				
				int categoryChance = getRandom(100);
				if (categoryChance <= 5)
				{
					int chance = getRandom(100);
					if (chance <= 25)
					{
						itemId = RED_MEDITATION;
					}
					else if (chance <= 50)
					{
						itemId = BLUE_DIV_PROTECTION;
					}
					else if (chance <= 75)
					{
						itemId = BLUE_EXPLOSION;
					}
					else
					{
						itemId = BLUE_M_EXPLOSION;
					}
				}
				else if (categoryChance <= 15)
				{
					int chance = getRandom(100);
					if (chance <= 20)
					{
						itemId = RED_MIN_CLARITY;
					}
					else if (chance <= 40)
					{
						itemId = RED_MAX_CLARITY;
					}
					else if (chance <= 60)
					{
						itemId = RED_MENTAL_REG;
					}
					else if (chance <= 80)
					{
						itemId = BLUE_PROTECTION;
					}
					else
					{
						itemId = BLUE_INVIS;
					}
				}
				else if (categoryChance <= 30)
				{
					int chance = getRandom(100);
					if (chance <= 12)
					{
						itemId = BLUE_DEFENSE;
					}
					else if (chance <= 25)
					{
						itemId = BLACK_ESCAPE;
					}
					else if (chance <= 37)
					{
						itemId = BLUE_HEALING;
					}
					else if (chance <= 50)
					{
						itemId = RED_RECOVERY;
					}
					else if (chance <= 62)
					{
						itemId = BLUE_DEFENSE2;
					}
					else if (chance <= 75)
					{
						itemId = BLUE_M_DEFENSE;
					}
					else if (chance <= 87)
					{
						itemId = RED_LIFE_FORCE;
					}
					else
					{
						itemId = BLUE_GREAT_HEALING;
					}
				}
				else
				{
					int chance = getRandom(46);
					if (chance <= 41)
					{
						itemId = COMMON_TALISMANS[chance];
					}
					else
					{
						itemId = WHITE_FIRE;
					}
				}
				
				takeItems(player, EPAULETTE, 10);
				giveItems(player, itemId, 1);
				htmltext = "unitcaptain-02.html";
				break;
			}
			case "squadSkill":
			{
				if (player.isClanLeader() || player.hasAccess(ClanAccess.MEMBER_FAME))
				{
					SubUnitSkills.Show(player);
				}
				else
				{
					htmltext = "unitcaptain-03.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		int fortOwner = npc.getFort().getOwnerClan() == null ? 0 : npc.getFort().getOwnerClan().getId();
		return ((player.getClan() != null) && (player.getClanId() == fortOwner)) ? "unitcaptain.html" : "unitcaptain-04.html";
	}
	
	
	
}
