#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class KamaelChange1 : NpcScript
{
	
	private static int[] NPCS =
	{
		32191, 
		32193, 
		32196, 
		32199, 
		32202, 
	};
	
	
	private const int SHADOW_ITEM_EXCHANGE_COUPON_D_GRADE = 8869;
	private const int GWAINS_RECOMMENDATION = 9753;
	private const int STEELRAZOR_EVALUATION = 9772;
	
	
	private KamaelChange1()
	{
		addStartNpc(NPCS);
		addTalkId(NPCS);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		switch (evt)
		{
			case "32191-02.htm": 
			case "32191-03.htm": 
			case "32191-04.htm": 
			case "32191-05.htm": 
			case "32191-06.htm": 
			case "32191-07.htm": 
			case "32191-08.htm": 
			case "32191-09.htm": 
			{
				htmltext = evt;
				break;
			}
			case "125":
			case "126":
			{
				htmltext = ClassChangeRequested(player, int.Parse(evt));
				break;
			}
		}
		
		return htmltext;
	}
	
	
	private string ClassChangeRequested(Player player, int classId)
	{
		string htmltext = null;
		if (Player.InCategory("KAMAEL_SECOND_CLASS_GROUP", classId))
		{
			if (player.isInCategory("KAMAEL_SECOND_CLASS_GROUP"))
			{
				htmltext = "32191-10.htm"; 
			}
			else if (player.isInCategory("KAMAEL_THIRD_CLASS_GROUP"))
			{
				htmltext = "32191-11.htm"; 
			}
			else if (player.isInCategory("KAMAEL_FOURTH_CLASS_GROUP"))
			{
				htmltext = "32191-12.htm"; 
			}
			else if ((classId == PlayerClass.TROOPER.getId()) && (player.getPlayerClass() == PlayerClass.MALE_SOLDIER))
			{
				QuestState qs = player.getQuestState("Q00062_PathOfTheTrooper");
				if (player.getLevel() < 20)
				{
					if ((qs != null) && qs.isCompleted())
					{
						htmltext = "32191-13.htm"; 
					}
					else
					{
						htmltext = "32191-14.htm"; 
					}
				}
				else if ((qs == null) || !qs.isCompleted())
				{
					htmltext = "32191-15.htm"; 
				}
				else
				{
					takeItems(player, GWAINS_RECOMMENDATION, -1);
					player.setPlayerClass(PlayerClass.TROOPER.getId());
					player.setBaseClass(PlayerClass.TROOPER.getId());
					
					
					
					giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_D_GRADE, 15);
					htmltext = "32191-16.htm"; 
				}
			}
			else if ((classId == PlayerClass.WARDER.getId()) && (player.getPlayerClass() == PlayerClass.FEMALE_SOLDIER))
			{
				QuestState qs = player.getQuestState("Q00063_PathOfTheWarder");
				if (player.getLevel() < 20)
				{
					if ((qs != null) && qs.isCompleted())
					{
						htmltext = "32191-17.htm"; 
					}
					else
					{
						htmltext = "32191-18.htm"; 
					}
				}
				else if ((qs == null) || !qs.isCompleted())
				{
					htmltext = "32191-19.htm"; 
				}
				else
				{
					takeItems(player, STEELRAZOR_EVALUATION, -1);
					player.setPlayerClass(PlayerClass.WARDER.getId());
					player.setBaseClass(PlayerClass.WARDER.getId());
					
					
					
					giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_D_GRADE, 15);
					htmltext = "32191-20.htm"; 
				}
			}
		}
		
		return htmltext;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string htmltext = null;
		if (player.getRace() != Race.KAMAEL)
		{
			htmltext = "32191-01.htm"; 
		}
		else if (player.isInCategory("KAMAEL_FIRST_CLASS_GROUP"))
		{
			PlayerClass playerClass = player.getPlayerClass();
			if (playerClass == PlayerClass.MALE_SOLDIER)
			{
				htmltext = "32191-02.htm"; 
			}
			else if (playerClass == PlayerClass.FEMALE_SOLDIER)
			{
				htmltext = "32191-06.htm"; 
			}
		}
		else if (player.isInCategory("KAMAEL_SECOND_CLASS_GROUP"))
		{
			htmltext = "32191-10.htm"; 
		}
		else if (player.isInCategory("KAMAEL_THIRD_CLASS_GROUP"))
		{
			htmltext = "32191-11.htm"; 
		}
		else
		{
			htmltext = "32191-12.htm"; 
		}
		
		return htmltext;
	}
	
	
	
}
