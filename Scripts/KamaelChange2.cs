#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class KamaelChange2 : NpcScript
{
	
	private static int[] NPCS_MALE =
	{
		32146, 
		32205, 
		32209, 
		32213, 
		32217, 
		32221, 
		32225, 
		32229, 
		32233, 
	};
	private static int[] NPCS_FEMALE =
	{
		32145, 
		32206, 
		32210, 
		32214, 
		32218, 
		32222, 
		32226, 
		32230, 
		32234, 
	};
	
	
	private const int SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE = 8870;
	private const int ORKURUS_RECOMMENDATION = 9760;
	private const int KAMAEL_INQUISITOR_MARK = 9782;
	private const int SOUL_BREAKER_CERTIFICATE = 9806;
	
	
	private KamaelChange2()
	{
		addStartNpc(NPCS_MALE);
		addStartNpc(NPCS_FEMALE);
		addTalkId(NPCS_MALE);
		addTalkId(NPCS_FEMALE);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		switch (evt)
		{
			case "32145-05.htm": 
			case "32145-06.htm": 
			case "32145-07.htm": 
			case "32145-08.htm": 
			case "32145-09.htm": 
			case "32145-11.htm": 
			case "32145-12.htm": 
			case "32145-13.htm": 
			case "32145-14.htm": 
			case "32145-15.htm": 
			{
				htmltext = evt;
				break;
			}
			case "127":
			case "128":
			case "129":
			case "130":
			{
				htmltext = ClassChangeRequested(player, npc, int.Parse(evt));
				break;
			}
		}
		
		return htmltext;
	}
	
	
	private string ClassChangeRequested(Player player, Npc npc, int classId)
	{
		string htmltext = null;
		if (Player.InCategory("KAMAEL_THIRD_CLASS_GROUP", classId))
		{
			int npcId = npc.getId();
			if (player.isInCategory("KAMAEL_FIRST_CLASS_GROUP"))
			{
				if (NPCS_MALE.Contains(npcId))
				{
					htmltext = "32145-02.htm"; 
				}
				else
				{
					htmltext = "32145-03.htm"; 
				}
			}
			else if (player.isInCategory("KAMAEL_THIRD_CLASS_GROUP"))
			{
				if (NPCS_MALE.Contains(npcId))
				{
					htmltext = "32145-16.htm"; 
				}
				else
				{
					htmltext = "32145-17.htm"; 
				}
			}
			else if (player.isInCategory("KAMAEL_FOURTH_CLASS_GROUP"))
			{
				if (NPCS_MALE.Contains(npcId))
				{
					htmltext = "32145-18.htm"; 
				}
				else
				{
					htmltext = "32145-19.htm"; 
				}
			}
			else if (player.getPlayerClass() == PlayerClass.TROOPER)
			{
				if (NPCS_MALE.Contains(npcId))
				{
					if (classId == PlayerClass.BERSERKER.getId())
					{
						QuestState qs = player.getQuestState("Q00064_CertifiedBerserker");
						if (player.getLevel() < 40)
						{
							if ((qs != null) && qs.isCompleted())
							{
								htmltext = "32145-20.htm"; 
							}
							else
							{
								htmltext = "32145-21.htm"; 
							}
						}
						else if ((qs == null) || !qs.isCompleted())
						{
							htmltext = "32145-22.htm"; 
						}
						else
						{
							takeItems(player, ORKURUS_RECOMMENDATION, -1);
							player.setPlayerClass(PlayerClass.BERSERKER.getId());
							player.setBaseClass(PlayerClass.BERSERKER.getId());
							
							
							
							giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE, 15);
							htmltext = "32145-23.htm"; 
						}
					}
					else if (classId == PlayerClass.MALE_SOULBREAKER.getId())
					{
						QuestState qs = player.getQuestState("Q00065_CertifiedSoulBreaker");
						if (player.getLevel() < 40)
						{
							if ((qs != null) && qs.isCompleted())
							{
								htmltext = "32145-24.htm"; 
							}
							else
							{
								htmltext = "32145-25.htm"; 
							}
						}
						else if ((qs == null) || !qs.isCompleted())
						{
							htmltext = "32145-26.htm"; 
						}
						else
						{
							takeItems(player, SOUL_BREAKER_CERTIFICATE, -1);
							player.setPlayerClass(PlayerClass.MALE_SOULBREAKER.getId());
							player.setBaseClass(PlayerClass.MALE_SOULBREAKER.getId());
							
							
							
							giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE, 15);
							htmltext = "32145-27.htm"; 
						}
					}
				}
				else
				{
					htmltext = "32145-10.htm"; 
				}
			}
			else if (player.getPlayerClass() == PlayerClass.WARDER)
			{
				if (NPCS_MALE.Contains(npcId))
				{
					htmltext = "32145-04.htm"; 
				}
				else
				{
					if (classId == PlayerClass.FEMALE_SOULBREAKER.getId())
					{
						QuestState qs = player.getQuestState("Q00065_CertifiedSoulBreaker");
						if (player.getLevel() < 40)
						{
							if ((qs != null) && qs.isCompleted())
							{
								htmltext = "32145-28.htm"; 
							}
							else
							{
								htmltext = "32145-29.htm"; 
							}
						}
						else if ((qs == null) || !qs.isCompleted())
						{
							htmltext = "32145-30.htm"; 
						}
						else
						{
							takeItems(player, SOUL_BREAKER_CERTIFICATE, -1);
							player.setPlayerClass(PlayerClass.FEMALE_SOULBREAKER.getId());
							player.setBaseClass(PlayerClass.FEMALE_SOULBREAKER.getId());
							
							
							
							giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE, 15);
							htmltext = "32145-31.htm"; 
						}
					}
					else if (classId == PlayerClass.ARBALESTER.getId())
					{
						QuestState qs = player.getQuestState("Q00066_CertifiedArbalester");
						if (player.getLevel() < 40)
						{
							if ((qs != null) && qs.isCompleted())
							{
								htmltext = "32145-32.htm"; 
							}
							else
							{
								htmltext = "32145-33.htm"; 
							}
						}
						else if ((qs == null) || !qs.isCompleted())
						{
							htmltext = "32145-34.htm"; 
						}
						else
						{
							takeItems(player, KAMAEL_INQUISITOR_MARK, -1);
							player.setPlayerClass(PlayerClass.ARBALESTER.getId());
							player.setBaseClass(PlayerClass.ARBALESTER.getId());
							
							
							
							giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE, 15);
							htmltext = "32145-35.htm"; 
						}
					}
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
			htmltext = "32145-01.htm"; 
		}
		else if (player.isInCategory("KAMAEL_FIRST_CLASS_GROUP"))
		{
			PlayerClass playerClass = player.getPlayerClass();
			if (playerClass == PlayerClass.MALE_SOLDIER)
			{
				htmltext = "32145-02.htm"; 
			}
			else if (playerClass == PlayerClass.FEMALE_SOLDIER)
			{
				htmltext = "32145-03.htm"; 
			}
		}
		else if (player.isInCategory("KAMAEL_SECOND_CLASS_GROUP"))
		{
			if (NPCS_MALE.Contains(npc.getId()))
			{
				if (player.isInCategory("KAMAEL_FEMALE_MAIN_OCCUPATION"))
				{
					htmltext = "32145-04.htm"; 
					return htmltext;
				}
				
				PlayerClass playerClass = player.getPlayerClass();
				if (playerClass == PlayerClass.TROOPER)
				{
					htmltext = "32145-05.htm"; 
				}
				else if (playerClass == PlayerClass.WARDER)
				{
					htmltext = "32145-02.htm"; 
				}
			}
			else
			{
				if (player.isInCategory("KAMAEL_MALE_MAIN_OCCUPATION"))
				{
					htmltext = "32145-10.htm"; 
					return htmltext;
				}
				
				PlayerClass playerClass = player.getPlayerClass();
				if (playerClass == PlayerClass.TROOPER)
				{
					htmltext = "32145-03.htm"; 
				}
				else if (playerClass == PlayerClass.WARDER)
				{
					htmltext = "32145-11.htm"; 
				}
			}
		}
		else if (player.isInCategory("KAMAEL_THIRD_CLASS_GROUP"))
		{
			if (NPCS_MALE.Contains(npc.getId()))
			{
				if (player.isInCategory("KAMAEL_MALE_MAIN_OCCUPATION"))
				{
					htmltext = "32145-16.htm"; 
				}
				else
				{
					htmltext = "32145-04.htm"; 
				}
			}
			else
			{
				if (player.isInCategory("KAMAEL_FEMALE_MAIN_OCCUPATION"))
				{
					htmltext = "32145-17.htm"; 
				}
				else
				{
					htmltext = "32145-10.htm"; 
				}
			}
		}
		else if (player.isInCategory("KAMAEL_FOURTH_CLASS_GROUP"))
		{
			if (NPCS_MALE.Contains(npc.getId()))
			{
				if (player.isInCategory("KAMAEL_MALE_MAIN_OCCUPATION"))
				{
					htmltext = "32145-18.htm"; 
				}
				else
				{
					htmltext = "32145-04.htm"; 
				}
			}
			else
			{
				if (player.isInCategory("KAMAEL_FEMALE_MAIN_OCCUPATION"))
				{
					htmltext = "32145-19.htm"; 
				}
				else
				{
					htmltext = "32145-10.htm"; 
				}
			}
		}
		
		return htmltext;
	}
	
	
	
}
