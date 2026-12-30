#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class DarkElfChange1 : NpcScript
{
	
	private static int[] NPCS =
	{
		30290, 
		30297, 
		30462, 
		32160, 
	};
	
	
	private static int GAZE_OF_ABYSS = 1244;
	private static int IRON_HEART = 1252;
	private static int JEWEL_OF_DARKNESS = 1261;
	private static int ORB_OF_ABYSS = 1270;
	
	
	private static int SHADOW_ITEM_EXCHANGE_COUPON_D_GRADE = 8869;
	
	private static int[][] CLASSES = 
	{
		new int[] { 32, 31, 15, 16, 17, 18, GAZE_OF_ABYSS }, 
		new int[] { 35, 31, 19, 20, 21, 22, IRON_HEART }, 
		new int[] { 39, 38, 23, 24, 25, 26, JEWEL_OF_DARKNESS }, 
		new int[] { 42, 38, 27, 28, 29, 30, ORB_OF_ABYSS }, 
	};
	
	
	private DarkElfChange1()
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
				bool item = hasQuestItems(player, CLASSES[i][6]);
				if (player.getLevel() < 20)
				{
					suffix = (!item) ? CLASSES[i][2] : CLASSES[i][3];
				}
				else
				{
					if (!item)
					{
						suffix = CLASSES[i][4];
					}
					else
					{
						suffix = CLASSES[i][5];
						giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_D_GRADE, 15);
						takeItems(player, CLASSES[i][6], -1);
						player.setPlayerClass(CLASSES[i][0]);
						player.setBaseClass(CLASSES[i][0]);
						player.Sounds.Add("ITEMSOUND_QUEST_FANFARE_2");
						
					}
				}
				
				return npc.getId() + "-" + suffix + ".html";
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
				case PlayerClass.DARK_FIGHTER:
				{
					htmltext = npc.getId() + "-01.html";
					break;
				}
				case PlayerClass.DARK_MAGE:
				{
					htmltext = npc.getId() + "-08.html";
					break;
				}
				default:
				{
					if (player.classTier() == 1)
					{
						
						return npc.getId() + "-32.html";
					}
					else
					{
						
						return npc.getId() + "-31.html";
					}
				}
			}
		}
		else
		{
			htmltext = npc.getId() + "-33.html"; 
		}
		
		return htmltext;
	}
	
	
	
}
