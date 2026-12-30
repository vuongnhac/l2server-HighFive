#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00024_InhabitantsOfTheForestOfTheDead : Quest
{
	
	private const int DORIAN = 31389;
	private const int MYSTERIOUS_WIZARD = 31522;
	private const int TOMBSTONE = 31531;
	private const int LIDIA_MAID = 31532;
	
	
	private const int LIDIA_LETTER = 7065;
	private const int LIDIA_HAIRPIN = 7148;
	private const int SUSPICIOUS_TOTEM_DOLL = 7151;
	private const int FLOWER_BOUQUET = 7152;
	private const int SILVER_CROSS_OF_EINHASAD = 7153;
	private const int BROKEN_SILVER_CROSS_OF_EINHASAD = 7154;
	private const int TOTEM = 7156;
	
	
	
	private static readonly int[] MOBS = { 21557, 21558, 21560, 21563, 21564, 21565, 21566, 21567 };
	
	
	public Q00024_InhabitantsOfTheForestOfTheDead()
	{
		Id=24;
		addStartNpc(DORIAN);
		addTalkId(DORIAN, MYSTERIOUS_WIZARD, TOMBSTONE, LIDIA_MAID);
		addKillId(MOBS);
		registerQuestItems(LIDIA_LETTER, LIDIA_HAIRPIN, SUSPICIOUS_TOTEM_DOLL, FLOWER_BOUQUET, SILVER_CROSS_OF_EINHASAD, BROKEN_SILVER_CROSS_OF_EINHASAD);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState st = getQuestState(player, false);
		if (st == null)
		{
			return null;
		}
		
		string htmltext = evt;
		switch (evt)
		{
			
			case "31389-02.htm":
			{
				if (!st.isCreated())
				{
					return null;
				}
				
				QuestState qs = player.getQuestState("Q00023_LidiasHeart");
				if ((player.getLevel() >= 65) && (qs != null) && qs.isCompleted())
				{
					st.startQuest();
					giveItems(player, FLOWER_BOUQUET, 1);
					return "31389-03.htm";
				}
				break;
			}
			case "31389-08.html":
			{
				if (!st.isCond(2))
				{
					return null;
				}
				
				st.set("var", "1");
				break;
			}
			case "31389-13.html":
			{
				if (!st.isCond(2) || (st.getInt("var") != 1))
				{
					return null;
				}
				
				giveItems(player, SILVER_CROSS_OF_EINHASAD, 1);
				st.setCond(3, true);
				st.unset("var");
				break;
			}
			case "31389-18.html":
			{
				player.Sounds.Add("INTERFACESOUND_CHARSTAT_OPEN");
				break;
			}
			case "31389-19.html":
			{
				if (!st.isCond(4) || !hasQuestItems(player, BROKEN_SILVER_CROSS_OF_EINHASAD))
				{
					return getNoQuestMsg(player);
				}
				
				takeItems(player, BROKEN_SILVER_CROSS_OF_EINHASAD, -1);
				st.setCond(5, true);
				break;
			}
			case "31389-06.html":
			case "31389-07.html":
			case "31389-10.html":
			case "31389-11.html":
			case "31389-12.html":
			case "31389-16.html":
			case "31389-16a.html":
			case "31389-17.html":
			{
				break;
			}
			
			case "31532-04.html":
			{
				if (!st.isCond(5))
				{
					return null;
				}
				
				giveItems(player, LIDIA_LETTER, 1);
				st.setCond(6, true);
				break;
			}
			case "31532-07.html":
			{
				if (st.isCond(8))
				{
					if (!hasQuestItems(player, LIDIA_HAIRPIN, LIDIA_LETTER))
					{
						return getNoQuestMsg(player);
					}
					
					takeItems(player, LIDIA_HAIRPIN, -1);
					takeItems(player, LIDIA_LETTER, -1);
					st.set("var", "1");
					htmltext = "31532-06.html";
				}
				else if (st.isCond(6))
				{
					st.setCond(7, true);
				}
				break;
			}
			case "31532-10.html":
			{
				if (!st.isCond(8) || (st.getInt("var") != 1))
				{
					return null;
				}
				
				st.set("var", "2");
				break;
			}
			case "31532-14.html":
			{
				if (!st.isCond(8) || (st.getInt("var") != 2))
				{
					return null;
				}
				
				st.set("var", "3");
				break;
			}
			case "31532-19.html":
			{
				if (!st.isCond(8) || (st.getInt("var") != 3))
				{
					return null;
				}
				
				st.unset("var");
				st.setCond(9, true);
				break;
			}
			case "31532-02.html":
			case "31532-03.html":
			case "31532-09.html":
			case "31532-12.html":
			case "31532-13.html":
			case "31532-15.html":
			case "31532-16.html":
			case "31532-17.html":
			case "31532-18.html":
			{
				break;
			}
			
			case "31522-03.html":
			{
				if (!st.isCond(10) || !hasQuestItems(player, SUSPICIOUS_TOTEM_DOLL))
				{
					return getNoQuestMsg(player);
				}
				
				takeItems(player, SUSPICIOUS_TOTEM_DOLL, -1);
				st.set("var", "1");
				break;
			}
			case "31522-08.html":
			{
				if (!st.isCond(10) || (st.getInt("var") != 1))
				{
					return null;
				}
				
				st.unset("var");
				st.setCond(11, true);
				break;
			}
			case "31522-17.html":
			{
				if (!st.isCond(11) || (st.getInt("var") != 0))
				{
					return null;
				}
				
				st.set("var", "1");
				break;
			}
			case "31522-21.html":
			{
				if (!st.isCond(11) || (st.getInt("var") != 1))
				{
					return null;
				}
				
				giveItems(player, TOTEM, 1);
				addExpAndSp(player, 242105, 22529); 
				st.exitQuest(false, true);
				break;
			}
			case "31522-02.html":
			case "31522-05.html":
			case "31522-06.html":
			case "31522-07.html":
			case "31522-10.html":
			case "31522-11.html":
			case "31522-12.html":
			case "31522-13.html":
			case "31522-14.html":
			case "31522-15.html":
			case "31522-16.html":
			case "31522-19.html":
			case "31522-20.html":
			{
				break;
			}
			
			case "31531-02.html":
			{
				if (!st.isCond(1) || !hasQuestItems(player, FLOWER_BOUQUET))
				{
					return getNoQuestMsg(player);
				}
				
				takeItems(player, FLOWER_BOUQUET, -1);
				st.setCond(2, true);
				break;
			}
			default:
			{
				htmltext = null;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState st = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (npc.getId())
		{
			case DORIAN:
			{
				switch (st.getState())
				{
					case Phase.CREATED:
					{
						htmltext = "31389-01.htm";
						break;
					}
					case Phase.STARTED:
					{
						switch (st.getCond())
						{
							case 1:
							{
								htmltext = "31389-04.html";
								break;
							}
							case 2:
							{
								htmltext = (st.getInt("var") == 0) ? "31389-05.html" : "31389-09.html";
								break;
							}
							case 3:
							{
								htmltext = "31389-14.html";
								break;
							}
							case 4:
							{
								htmltext = "31389-15.html";
								break;
							}
							case 5:
							{
								htmltext = "31389-20.html";
								break;
							}
							case 6:
							case 8:
							{
								htmltext = "31389-22.html";
								break;
							}
							case 7:
							{
								giveItems(player, LIDIA_HAIRPIN, 1);
								st.setCond(8, true);
								htmltext = "31389-21.html";
								break;
							}
						}
						break;
					}
					case Phase.COMPLETED:
					{
						htmltext = getAlreadyCompletedMsg(player);
						break;
					}
				}
				break;
			}
			case MYSTERIOUS_WIZARD:
			{
				if (st.isStarted())
				{
					if (st.isCond(10))
					{
						htmltext = (st.getInt("var") == 0) ? "31522-01.html" : "31522-04.html";
					}
					else if (st.isCond(11))
					{
						htmltext = (st.getInt("var") == 0) ? "31522-09.html" : "31522-18.html";
					}
				}
				else if (st.isCompleted())
				{
					QuestState qs = player.getQuestState("Q00025_HidingBehindTheTruth");
					if ((qs == null) || qs.isCreated())
					{
						htmltext = "31522-22.html";
					}
				}
				break;
			}
			case TOMBSTONE:
			{
				if (st.isStarted())
				{
					if (st.isCond(1))
					{
						player.Sounds.Add("AMDSOUND_WIND_LOOT");
						htmltext = "31531-01.html";
					}
					else if (st.isCond(2))
					{
						htmltext = "31531-03.html";
					}
				}
				break;
			}
			case LIDIA_MAID:
			{
				if (st.isStarted())
				{
					switch (st.getCond())
					{
						case 5:
						{
							htmltext = "31532-01.html";
							break;
						}
						case 6:
						{
							htmltext = "31532-05.html";
							break;
						}
						case 7:
						{
							htmltext = "31532-07a.html";
							break;
						}
						case 8:
						{
							switch (st.getInt("var"))
							{
								case 0:
								{
									htmltext = "31532-07a.html";
									break;
								}
								case 1:
								{
									htmltext = "31532-08.html";
									break;
								}
								case 2:
								{
									htmltext = "31532-11.html";
									break;
								}
								case 3:
								{
									htmltext = "31532-15.html";
									break;
								}
							}
							break;
						}
						case 9:
						case 10:
						{
							htmltext = "31532-20.html";
							break;
						}
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		Player member = getRandomPartyMember(player, 9);
		if ((member != null) && (getRandom(100) < 10))
		{
			giveItems(member, SUSPICIOUS_TOTEM_DOLL, 1);
			member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			getQuestState(member, false).setCond(10);
		}
	}
}
