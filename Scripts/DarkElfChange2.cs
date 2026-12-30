#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class DarkElfChange2 : NpcScript
{
	
	private static int[] NPCS =
	{
		30195, 
		30699, 
		30474, 
		30175, 
		31324, 
		30862, 
		30910, 
		31285, 
		31334, 
		31974, 
		32096, 
	};
	
	
	private const int SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE = 8870;
	private static int MARK_OF_CHALLENGER = 2627;
	private static int MARK_OF_DUTY = 2633;
	private static int MARK_OF_SEEKER = 2673;
	private static int MARK_OF_SCHOLAR = 2674;
	private static int MARK_OF_PILGRIM = 2721;
	private static int MARK_OF_DUELIST = 2762;
	private static int MARK_OF_SEARCHER = 2809;
	private static int MARK_OF_REFORMER = 2821;
	private static int MARK_OF_MAGUS = 2840;
	private static int MARK_OF_FATE = 3172;
	private static int MARK_OF_SAGITTARIUS = 3293;
	private static int MARK_OF_WITCHCRAFT = 3307;
	private static int MARK_OF_SUMMONER = 3336;
	
	private static int[][] CLASSES = 
	{
		new int[] { 33, 32, 26, 27, 28, 29, MARK_OF_DUTY, MARK_OF_FATE, MARK_OF_WITCHCRAFT }, 
		new int[] { 34, 32, 30, 31, 32, 33, MARK_OF_CHALLENGER, MARK_OF_FATE, MARK_OF_DUELIST }, 
		new int[] { 43, 42, 34, 35, 36, 37, MARK_OF_PILGRIM, MARK_OF_FATE, MARK_OF_REFORMER }, 
		new int[] { 36, 35, 38, 39, 40, 41, MARK_OF_SEEKER, MARK_OF_FATE, MARK_OF_SEARCHER }, 
		new int[] { 37, 35, 42, 43, 44, 45, MARK_OF_SEEKER, MARK_OF_FATE, MARK_OF_SAGITTARIUS }, 
		new int[] { 40, 39, 46, 47, 48, 49, MARK_OF_SCHOLAR, MARK_OF_FATE, MARK_OF_MAGUS }, 
		new int[] { 41, 39, 50, 51, 52, 53, MARK_OF_SCHOLAR, MARK_OF_FATE, MARK_OF_SUMMONER }, 
	};
	
	
	private DarkElfChange2()
	{
		addStartNpc(NPCS);
		addTalkId(NPCS);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		if (StringUtil.isNumeric(evt))
		{
			if(!int.TryParse(evt,out int i)||i>=CLASSES.Length)return null;
			PlayerClass cid = player.getPlayerClass();
			if ((player.getRace() == Race.DARK_ELF) && (cid.getId() == CLASSES[i][1]))
			{
				int suffix;
				bool item1 = hasQuestItems(player, CLASSES[i][6]);
				bool item2 = hasQuestItems(player, CLASSES[i][7]);
				bool item3 = hasQuestItems(player, CLASSES[i][8]);
				if (player.getLevel() < 40)
				{
					suffix = (!item1 || !item2 || !item3) ? CLASSES[i][2] : CLASSES[i][3];
				}
				else
				{
					if (!item1 || !item2 || !item3)
					{
						suffix = CLASSES[i][4];
					}
					else
					{
						suffix = CLASSES[i][5];
						takeItems(player, CLASSES[i][6], -1);
						takeItems(player, CLASSES[i][7], -1);
						takeItems(player, CLASSES[i][8], -1);
						player.Sounds.Add("ITEMSOUND_QUEST_FANFARE_2");
						player.setPlayerClass(CLASSES[i][0]);
						player.setBaseClass(CLASSES[i][0]);
						giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE, 15);
						
					}
				}
				
				return "30474-" + suffix + ".html";
			}
		}
		
		return evt;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string htmltext = getNoQuestMsg(player);
		if (player.isSubClassActive())
		{
			return htmltext;
		}
		
		PlayerClass cid = player.getPlayerClass();
		if (player.getRace() == Race.DARK_ELF)
		{
			switch (cid)
			{
				case PlayerClass.PALUS_KNIGHT:
				{
					htmltext = "30474-01.html";
					break;
				}
				case PlayerClass.SHILLIEN_ORACLE:
				{
					htmltext = "30474-08.html";
					break;
				}
				case PlayerClass.ASSASSIN:
				{
					htmltext = "30474-12.html";
					break;
				}
				case PlayerClass.DARK_WIZARD:
				{
					htmltext = "30474-19.html";
					break;
				}
				default:
				{
					int level = player.classTier();
					if (level == 0)
					{
						
						htmltext = "30474-55.html";
					}
					else if (level >= 2)
					{
						
						htmltext = "30474-54.html";
					}
					else
					{
						htmltext = "30474-56.html";
					}
					break;
				}
			}
		}
		else
		{
			htmltext = "30474-56.html"; 
		}
		
		return htmltext;
	}
	
	
	
}
