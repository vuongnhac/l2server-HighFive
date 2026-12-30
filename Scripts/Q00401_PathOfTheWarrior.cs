#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00401_PathOfTheWarrior : Quest
{
	
	private const int MASTER_AURON = 30010;
	private const int TRADER_SIMPLON = 30253;
	
	
	private const int AURONS_LETTER = 1138;
	private const int WARRIOR_GUILD_MARK = 1139;
	private const int RUSTED_BRONZE_SWORD1 = 1140;
	private const int RUSTED_BRONZE_SWORD2 = 1141;
	private const int RUSTED_BRONZE_SWORD3 = 1142;
	private const int SIMPLONS_LETTER = 1143;
	private const int VENOMOUS_SPIDERS_LEG = 1144;
	
	
	private const int MEDALLION_OF_WARRIOR = 1145;
	
	
	private const int TRACKER_SKELETON = 20035;
	private const int VENOMOUS_SPIDERS = 20038;
	private const int TRACKER_SKELETON_LIDER = 20042;
	private const int ARACHNID_TRACKER = 20043;
	
	
	private const int MIN_LEVEL = 18;
	
	public Q00401_PathOfTheWarrior()
	{
		Id=401;
		addStartNpc(MASTER_AURON);
		addTalkId(MASTER_AURON, TRADER_SIMPLON);
		addAttackId(VENOMOUS_SPIDERS, ARACHNID_TRACKER);
		addKillId(TRACKER_SKELETON, VENOMOUS_SPIDERS, TRACKER_SKELETON_LIDER, ARACHNID_TRACKER);
		registerQuestItems(AURONS_LETTER, WARRIOR_GUILD_MARK, RUSTED_BRONZE_SWORD1, RUSTED_BRONZE_SWORD2, RUSTED_BRONZE_SWORD3, SIMPLONS_LETTER, VENOMOUS_SPIDERS_LEG);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = null;
		switch (evt)
		{
			case "ACCEPT":
			{
				if (player.getPlayerClass() == PlayerClass.FIGHTER)
				{
					if (player.getLevel() >= MIN_LEVEL)
					{
						if (hasQuestItems(player, MEDALLION_OF_WARRIOR))
						{
							htmltext = "ein_q0401_04.htm";
						}
						else
						{
							htmltext = "ein_q0401_05.htm";
						}
					}
					else
					{
						htmltext = "ein_q0401_02.htm";
					}
				}
				else if (player.getPlayerClass() == PlayerClass.WARRIOR)
				{
					htmltext = "ein_q0401_02a.htm";
				}
				else
				{
					htmltext = "ein_q0401_03.htm";
				}
				break;
			}
			case "ein_q0401_06.htm":
			{
				if (!hasQuestItems(player, AURONS_LETTER))
				{
					qs.startQuest();
					giveItems(player, AURONS_LETTER, 1);
					htmltext = evt;
				}
				break;
			}
			case "ein_q0401_10.html":
			{
				htmltext = evt;
				break;
			}
			case "ein_q0401_11.html":
			{
				if (hasQuestItems(player, SIMPLONS_LETTER, RUSTED_BRONZE_SWORD2))
				{
					takeItems(player, RUSTED_BRONZE_SWORD2, -1);
					giveItems(player, RUSTED_BRONZE_SWORD3, 1);
					takeItems(player, SIMPLONS_LETTER, -1);
					qs.setCond(5, true);
					htmltext = evt;
				}
				break;
			}
			case "trader_simplon_q0401_02.html":
			{
				if (hasQuestItems(player, AURONS_LETTER))
				{
					takeItems(player, AURONS_LETTER, -1);
					giveItems(player, WARRIOR_GUILD_MARK, 1);
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated() || qs.isCompleted())
		{
			if (npc.getId() == MASTER_AURON)
			{
				htmltext = "ein_q0401_01.htm";
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case MASTER_AURON:
				{
					if (hasQuestItems(player, AURONS_LETTER))
					{
						htmltext = "ein_q0401_07.html";
					}
					else if (hasQuestItems(player, WARRIOR_GUILD_MARK))
					{
						htmltext = "ein_q0401_08.html";
					}
					else if (hasQuestItems(player, SIMPLONS_LETTER, RUSTED_BRONZE_SWORD2) && !hasAtLeastOneQuestItem(player, WARRIOR_GUILD_MARK, AURONS_LETTER))
					{
						htmltext = "ein_q0401_09.html";
					}
					else if (hasQuestItems(player, RUSTED_BRONZE_SWORD3) && !hasAtLeastOneQuestItem(player, WARRIOR_GUILD_MARK, AURONS_LETTER))
					{
						if (getQuestItemsCount(player, VENOMOUS_SPIDERS_LEG) < 20)
						{
							htmltext = "ein_q0401_12.html";
						}
						else
						{
							giveAdena(player, 163800, true);
							giveItems(player, MEDALLION_OF_WARRIOR, 1);
							int level = player.getLevel();
							if (level >= 20)
							{
								addExpAndSp(player, 320534, 21012);
							}
							else if (level == 19)
							{
								addExpAndSp(player, 456128, 27710);
							}
							else
							{
								addExpAndSp(player, 160267, 34408);
							}
							
							qs.exitQuest(false, true);
							player.sendPacket(new SocialAction(player.getObjectId(), 3));
							htmltext = "ein_q0401_13.html";
						}
					}
					break;
				}
				case TRADER_SIMPLON:
				{
					if (hasQuestItems(player, AURONS_LETTER))
					{
						htmltext = "trader_simplon_q0401_01.html";
					}
					else if (hasQuestItems(player, WARRIOR_GUILD_MARK))
					{
						if (!hasQuestItems(player, RUSTED_BRONZE_SWORD1))
						{
							htmltext = "trader_simplon_q0401_03.html";
						}
						else if (getQuestItemsCount(player, RUSTED_BRONZE_SWORD1) < 10)
						{
							htmltext = "trader_simplon_q0401_04.html";
						}
						else
						{
							takeItems(player, WARRIOR_GUILD_MARK, -1);
							takeItems(player, RUSTED_BRONZE_SWORD1, -1);
							giveItems(player, RUSTED_BRONZE_SWORD2, 1);
							giveItems(player, SIMPLONS_LETTER, 1);
							qs.setCond(4, true);
							htmltext = "trader_simplon_q0401_05.html";
						}
					}
					else if (hasQuestItems(player, SIMPLONS_LETTER))
					{
						htmltext = "trader_simplon_q0401_06.html";
					}
					break;
				}
			}
		}
		
		return htmltext;
	}
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		QuestState qs = getQuestState(attacker, false);
		if ((qs != null) && qs.isStarted())
		{
			switch (npc.getScriptValue())
			{
				case 0:
				{
					npc.getVariables().set("lastAttacker", attacker.getObjectId());
					if (!checkWeapon(attacker))
					{
						npc.setScriptValue(2);
					}
					else
					{
						npc.setScriptValue(1);
					}
					break;
				}
				case 1:
				{
					if (!checkWeapon(attacker))
					{
						npc.setScriptValue(2);
					}
					else if (npc.getVariables().getInt("lastAttacker") != attacker.getObjectId())
					{
						npc.setScriptValue(2);
					}
					break;
				}
			}
		}
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs != null) && qs.isStarted() && LocationUtil.checkIfInRange(1500, npc, killer, true))
		{
			switch (npc.getId())
			{
				case TRACKER_SKELETON:
				case TRACKER_SKELETON_LIDER:
				{
					if (hasQuestItems(killer, WARRIOR_GUILD_MARK) && (getQuestItemsCount(killer, RUSTED_BRONZE_SWORD1) < 10) && (getRandom(10) < 4))
					{
						giveItems(killer, RUSTED_BRONZE_SWORD1, 1);
						
						if (getQuestItemsCount(killer, RUSTED_BRONZE_SWORD1) >= 10)
						{
							qs.setCond(3, true);
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case VENOMOUS_SPIDERS:
				case ARACHNID_TRACKER:
				{
					if ((getQuestItemsCount(killer, VENOMOUS_SPIDERS_LEG) < 20) && npc.isScriptValue(1))
					{
						giveItems(killer, VENOMOUS_SPIDERS_LEG, 1);
						
						if (getQuestItemsCount(killer, VENOMOUS_SPIDERS_LEG) >= 20)
						{
							qs.setCond(6, true);
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
			}
		}
	}
	
	private static bool checkWeapon(Player player)
	{
		Item weapon = player.getActiveWeaponInstance();
		return ((weapon != null) && (weapon.getId() == RUSTED_BRONZE_SWORD3));
	}
}
