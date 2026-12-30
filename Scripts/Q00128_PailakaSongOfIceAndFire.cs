#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00128_PailakaSongOfIceAndFire : Quest
{
	
	private const int ADLER1 = 32497;
	private const int ADLER2 = 32510;
	private const int SINAI = 32500;
	private const int INSPECTOR = 32507;
	private const int HILLAS = 18610;
	private const int PAPION = 18609;
	private const int KINSUS = 18608;
	private const int GARGOS = 18607;
	private const int ADIANTUM = 18620;
	
	
	private const int SWORD = 13034;
	private const int ENH_SWORD1 = 13035;
	private const int ENH_SWORD2 = 13036;
	private const int BOOK1 = 13130;
	private const int BOOK2 = 13131;
	private const int BOOK3 = 13132;
	private const int BOOK4 = 13133;
	private const int BOOK5 = 13134;
	private const int BOOK6 = 13135;
	private const int BOOK7 = 13136;
	private const int WATER_ESSENCE = 13038;
	private const int FIRE_ESSENCE = 13039;
	private const int SHIELD_POTION = 13032;
	private const int HEAL_POTION = 13033;
	private const int FIRE_ENHANCER = 13040;
	private const int WATER_ENHANCER = 13041;
	private static readonly int[] REWARDS =
	{
		13294, 
		13293, 
		736, 
	};
	
	
	private static readonly SkillHolder VITALITY_REPLENISHING = new SkillHolder(5774, 1);
	
	
	private const int MIN_LEVEL = 36;
	private const int MAX_LEVEL = 42;
	private const int EXIT_TIME = 5;
	
	public Q00128_PailakaSongOfIceAndFire()
	{
		Id=128;
		addStartNpc(ADLER1);
		addTalkId(ADLER1, ADLER2, SINAI, INSPECTOR);
		addKillId(HILLAS, PAPION, KINSUS, GARGOS, ADIANTUM);
		registerQuestItems(SWORD, ENH_SWORD1, ENH_SWORD2, BOOK1, BOOK2, BOOK3, BOOK4, BOOK5, BOOK6, BOOK7, WATER_ESSENCE, FIRE_ESSENCE, SHIELD_POTION, HEAL_POTION, FIRE_ENHANCER, WATER_ENHANCER);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return getNoQuestMsg(player);
		}
		
		switch (evt)
		{
			case "32500-02.htm":
			case "32500-03.htm":
			case "32500-04.htm":
			case "32500-05.htm":
			case "32497-02.htm":
			case "32507-07.htm":
			case "32497-04.htm":
			{
				htmltext = evt;
				break;
			}
			case "32497-03.htm":
			{
				if (!qs.isStarted())
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "32500-06.htm":
			{
				if (qs.isCond(1))
				{
					qs.setCond(2, true);
					giveItems(player, SWORD, 1);
					giveItems(player, BOOK1, 1);
					htmltext = evt;
				}
				break;
			}
			case "32507-04.htm":
			{
				if (qs.isCond(3))
				{
					qs.setCond(4, true);
					takeItems(player, SWORD, -1);
					takeItems(player, WATER_ESSENCE, -1);
					takeItems(player, BOOK2, -1);
					giveItems(player, BOOK3, 1);
					giveItems(player, ENH_SWORD1, 1);
					htmltext = evt;
				}
				break;
			}
			case "32507-08.htm":
			{
				if (qs.isCond(6))
				{
					qs.setCond(7, true);
					takeItems(player, ENH_SWORD1, -1);
					takeItems(player, BOOK5, -1);
					takeItems(player, FIRE_ESSENCE, -1);
					giveItems(player, ENH_SWORD2, 1);
					giveItems(player, BOOK6, 1);
					htmltext = evt;
				}
				break;
			}
			case "32510-02.htm":
			{
				if (!qs.isCond(9))
				{
					break;
				}
				
				qs.exitQuest(false, true);
				
				Instance inst = npc.getInstanceWorld();
				if (inst == null) return null; inst.setDuration(EXIT_TIME);
				
				if (inst.containsPlayer(player))
				{
					npc.setTarget(player);
					npc.doCast(VITALITY_REPLENISHING.getSkill());
					addExpAndSp(player, 810000, 50000);
					foreach (int id in REWARDS)
					{
						giveItems(player, id, 1);
					}
				}
				
				htmltext = evt;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (npc.getId())
		{
			case ADLER1:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						int level = player.getLevel();
						if (level < MIN_LEVEL)
						{
							htmltext = "32497-05.htm";
						}
						else if (level > MAX_LEVEL)
						{
							htmltext = "32497-06.htm";
						}
						else
						{
							htmltext = "32497-01.htm";
						}
						break;
					}
					case Phase.STARTED:
					{
						htmltext = qs.getCond() > 1 ? "32497-00.htm" : "32497-03.htm";
						break;
					}
					case Phase.COMPLETED:
					{
						htmltext = "32497-07.htm";
						break;
					}
					default:
					{
						htmltext = "32497-01.htm";
						break;
					}
				}
				break;
			}
			case SINAI:
			{
				htmltext = qs.getCond() > 1 ? "32500-00.htm" : "32500-01.htm";
				break;
			}
			case INSPECTOR:
			{
				switch (qs.getCond())
				{
					case 1:
					{
						htmltext = "32507-01.htm";
						break;
					}
					case 2:
					{
						htmltext = "32507-02.htm";
						break;
					}
					case 3:
					{
						htmltext = "32507-03.htm";
						break;
					}
					case 4:
					case 5:
					{
						htmltext = "32507-05.htm";
						break;
					}
					case 6:
					{
						htmltext = "32507-06.htm";
						break;
					}
					default:
					{
						htmltext = "32507-09.htm";
						break;
					}
				}
				break;
			}
			case ADLER2:
			{
				if (qs.isCompleted())
				{
					htmltext = "32510-00.htm";
				}
				else if (qs.isCond(9))
				{
					htmltext = "32510-01.htm";
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs != null) && qs.isStarted())
		{
			switch (npc.getId())
			{
				case HILLAS:
				{
					if (qs.isCond(2))
					{
						qs.setCond(3);
						player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						takeItems(player, BOOK1, -1);
						giveItems(player, BOOK2, 1);
						giveItems(player, WATER_ESSENCE, 1);
					}
					
					addSpawn(PAPION, -53903, 181484, -4555, 30456, false, 0, false, npc.getInstanceId());
					break;
				}
				case PAPION:
				{
					if (qs.isCond(4))
					{
						qs.setCond(5);
						takeItems(player, BOOK3, -1);
						giveItems(player, BOOK4, 1);
						player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
					}
					
					addSpawn(KINSUS, -61415, 181418, -4818, 63852, false, 0, false, npc.getInstanceId());
					break;
				}
				case KINSUS:
				{
					if (qs.isCond(5))
					{
						qs.setCond(6);
						player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						takeItems(player, BOOK4, -1);
						giveItems(player, BOOK5, 1);
						giveItems(player, FIRE_ESSENCE, 1);
					}
					
					addSpawn(GARGOS, -61354, 183624, -4821, 63613, false, 0, false, npc.getInstanceId());
					break;
				}
				case GARGOS:
				{
					if (qs.isCond(7))
					{
						qs.setCond(8);
						player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						takeItems(player, BOOK6, -1);
						giveItems(player, BOOK7, 1);
					}
					
					addSpawn(ADIANTUM, -53297, 185027, -4617, 1512, false, 0, false, npc.getInstanceId());
					break;
				}
				case ADIANTUM:
				{
					if (qs.isCond(8))
					{
						qs.setCond(9);
						player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						takeItems(player, BOOK7, -1);
						addSpawn(ADLER2, -53297, 185027, -4617, 33486, false, 0, false, npc.getInstanceId());
					}
					break;
				}
			}
		}
	}
}
