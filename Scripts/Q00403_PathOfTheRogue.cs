#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00403_PathOfTheRogue : Quest
{
	
	private const int CAPTAIN_BEZIQUE = 30379;
	private const int NETI = 30425;
	
	
	private const int BEZIQUES_LETTER = 1180;
	private const int NETIS_BOW = 1181;
	private const int NETIS_DAGGER = 1182;
	private const int SPARTOIS_BONES = 1183;
	private const int HORSESHOE_OF_LIGHT = 1184;
	private const int MOST_WANTED_LIST = 1185;
	private const int STOLEN_JEWELRY = 1186;
	private const int STOLEN_TOMES = 1187;
	private const int STOLEN_RING = 1188;
	private const int STOLEN_NECKLACE = 1189;
	private static readonly int[] STOLEN_ITEMS =
	{
		STOLEN_JEWELRY,
		STOLEN_TOMES,
		STOLEN_RING,
		STOLEN_NECKLACE
	};
	
	
	private const int BEZIQUES_RECOMMENDATION = 1190;
	
	
	private const int MIN_LEVEL = 18;
	private const int REQUIRED_ITEM_COUNT = 10;
	
	
	private const int CATS_EYE_BANDIT = 27038;
	
	
	private static readonly Dictionary<int, ItemChanceHolder> MONSTER_DROPS = new();
	static Q00403_PathOfTheRogue()
 {
		MONSTER_DROPS.Add(20035, new ItemChanceHolder(SPARTOIS_BONES, 2)); 
		MONSTER_DROPS.Add(20042, new ItemChanceHolder(SPARTOIS_BONES, 3)); 
		MONSTER_DROPS.Add(20045, new ItemChanceHolder(SPARTOIS_BONES, 2)); 
		MONSTER_DROPS.Add(20051, new ItemChanceHolder(SPARTOIS_BONES, 2)); 
		MONSTER_DROPS.Add(20054, new ItemChanceHolder(SPARTOIS_BONES, 8)); 
		MONSTER_DROPS.Add(20060, new ItemChanceHolder(SPARTOIS_BONES, 8)); 
	}
	
	public Q00403_PathOfTheRogue()
	{
		Id=403;
		addStartNpc(CAPTAIN_BEZIQUE);
		addTalkId(CAPTAIN_BEZIQUE, NETI);
		addAttackId(MONSTER_DROPS.Keys.ToArray());
		addAttackId(CATS_EYE_BANDIT);
		addKillId(MONSTER_DROPS.Keys.ToArray());
		addKillId(CATS_EYE_BANDIT);
		registerQuestItems(BEZIQUES_LETTER, NETIS_BOW, NETIS_DAGGER, SPARTOIS_BONES, HORSESHOE_OF_LIGHT, MOST_WANTED_LIST, STOLEN_JEWELRY, STOLEN_TOMES, STOLEN_RING, STOLEN_NECKLACE);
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
						if (hasQuestItems(player, BEZIQUES_RECOMMENDATION))
						{
							htmltext = "captain_bezique_q0403_04.htm";
						}
						else
						{
							htmltext = "captain_bezique_q0403_05.htm";
						}
					}
					else
					{
						htmltext = "captain_bezique_q0403_03.htm";
					}
				}
				else if (player.getPlayerClass() == PlayerClass.ROGUE)
				{
					htmltext = "captain_bezique_q0403_02a.htm";
				}
				else
				{
					htmltext = "captain_bezique_q0403_02.htm";
				}
				break;
			}
			case "captain_bezique_q0403_06.htm":
			{
				qs.startQuest();
				giveItems(player, BEZIQUES_LETTER, 1);
				htmltext = evt;
				break;
			}
			case "neti_q0403_02.html":
			case "neti_q0403_03.html":
			case "neti_q0403_04.html":
			{
				htmltext = evt;
				break;
			}
			case "neti_q0403_05.html":
			{
				if (hasQuestItems(player, BEZIQUES_LETTER))
				{
					takeItems(player, BEZIQUES_LETTER, -1);
					if (!hasQuestItems(player, NETIS_BOW))
					{
						giveItems(player, NETIS_BOW, 1);
					}
					
					if (!hasQuestItems(player, NETIS_DAGGER))
					{
						giveItems(player, NETIS_DAGGER, 1);
					}
					
					qs.setCond(2, true);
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
		if (qs.isCreated() || qs.isCompleted())
		{
			if (npc.getId() == CAPTAIN_BEZIQUE)
			{
				htmltext = "captain_bezique_q0403_01.htm";
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case CAPTAIN_BEZIQUE:
				{
					if (hasQuestItems(player, STOLEN_JEWELRY, STOLEN_TOMES, STOLEN_RING, STOLEN_NECKLACE))
					{
						giveAdena(player, 163800, true);
						takeItems(player, NETIS_BOW, 1);
						takeItems(player, NETIS_DAGGER, 1);
						takeItems(player, MOST_WANTED_LIST, -1);
						takeItems(player, STOLEN_JEWELRY, 1);
						takeItems(player, STOLEN_TOMES, 1);
						takeItems(player, STOLEN_RING, 1);
						takeItems(player, STOLEN_NECKLACE, 1);
						giveItems(player, BEZIQUES_RECOMMENDATION, 1);
						int level = player.getLevel();
						if (level >= 20)
						{
							addExpAndSp(player, 320534, 20232);
						}
						else if (level == 19)
						{
							addExpAndSp(player, 456128, 26930);
						}
						else
						{
							addExpAndSp(player, 591724, 33628);
						}
						
						qs.exitQuest(false, true);
						player.sendPacket(new SocialAction(player.getObjectId(), 3));
						htmltext = "captain_bezique_q0403_09.html";
					}
					else if (!hasQuestItems(player, HORSESHOE_OF_LIGHT) && hasQuestItems(player, BEZIQUES_LETTER))
					{
						htmltext = "captain_bezique_q0403_07.html";
					}
					else if (hasQuestItems(player, HORSESHOE_OF_LIGHT))
					{
						takeItems(player, HORSESHOE_OF_LIGHT, -1);
						giveItems(player, MOST_WANTED_LIST, 1);
						qs.setCond(5, true);
						htmltext = "captain_bezique_q0403_08.html";
					}
					else if (hasQuestItems(player, NETIS_BOW, NETIS_DAGGER) && !hasQuestItems(player, MOST_WANTED_LIST))
					{
						htmltext = "captain_bezique_q0403_10.html";
					}
					else if (hasQuestItems(player, MOST_WANTED_LIST))
					{
						htmltext = "captain_bezique_q0403_11.html";
					}
					break;
				}
				case NETI:
				{
					if (hasQuestItems(player, BEZIQUES_LETTER))
					{
						htmltext = "neti_q0403_01.html";
					}
					else if (!hasAtLeastOneQuestItem(player, HORSESHOE_OF_LIGHT, BEZIQUES_LETTER))
					{
						if (hasQuestItems(player, MOST_WANTED_LIST))
						{
							htmltext = "neti_q0403_08.html";
						}
						else if (getQuestItemsCount(player, SPARTOIS_BONES) < REQUIRED_ITEM_COUNT)
						{
							htmltext = "neti_q0403_06.html";
						}
						else
						{
							takeItems(player, SPARTOIS_BONES, REQUIRED_ITEM_COUNT);
							giveItems(player, HORSESHOE_OF_LIGHT, 1);
							qs.setCond(4, true);
							htmltext = "neti_q0403_07.html";
						}
					}
					else if (hasQuestItems(player, HORSESHOE_OF_LIGHT))
					{
						htmltext = "neti_q0403_08.html";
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
						if (npc.getId() == CATS_EYE_BANDIT)
						{
							attacker.sendPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.YOU_CHILDISH_FOOL_DO_YOU_THINK_YOU_CAN_CATCH_ME));
						}
						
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
		if ((qs != null) && qs.isStarted() && npc.isScriptValue(1) && LocationUtil.checkIfInRange(1500, npc, killer, true))
		{
			if (npc.getId() == CATS_EYE_BANDIT)
			{
				npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.I_MUST_DO_SOMETHING_ABOUT_THIS_SHAMEFUL_INCIDENT));
				if (hasQuestItems(killer, MOST_WANTED_LIST))
				{
					int randomItem = getRandomEntry(STOLEN_ITEMS);
					if (!hasQuestItems(killer, randomItem))
					{
						giveItems(killer, randomItem, 1);
						if (hasQuestItems(killer, STOLEN_ITEMS))
						{
							qs.setCond(6, true);
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
				}
			}
			else
			{
				ItemChanceHolder reward = MONSTER_DROPS[npc.getId()];
				if ((getQuestItemsCount(killer, reward.getId()) < REQUIRED_ITEM_COUNT) && npc.isScriptValue(1) && (getRandom(REQUIRED_ITEM_COUNT) < reward.getChance()))
				{
					giveItems(killer, reward.getId(), reward.getCount());
					
					if (getQuestItemsCount(killer, reward.getId()) >= REQUIRED_ITEM_COUNT)
					{
						qs.setCond(3, true);
					}
					else
					{
						qs.getPlayer().Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
					}
				}
			}
		}
	}
	
	private bool checkWeapon(Player player)
	{
		Item weapon = player.getActiveWeaponInstance();
		return ((weapon != null) && ((weapon.getId() == NETIS_BOW) || (weapon.getId() == NETIS_DAGGER)));
	}
}
