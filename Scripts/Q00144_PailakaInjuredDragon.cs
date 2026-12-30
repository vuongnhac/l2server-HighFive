#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00144_PailakaInjuredDragon : Quest
{
	
	private const int KETRA_ORC_SHAMAN = 32499;
	private const int KETRA_ORC_SUPPORTER_1 = 32502;
	private const int KETRA_ORC_INTELLIGENCE_OFFICER = 32509;
	private const int KETRA_ORC_SUPPORTER2 = 32512;
	
	
	private const int LATANA = 18660;
	
	
	private const int PAILAKA_INSTANT_SHIELD = 13032;
	private const int QUICK_HEALING_POTION = 13033;
	private const int SPEAR_OF_SILENOS = 13052;
	private const int ENHANCED_SPEAR_OF_SILENOS = 13053;
	private const int COMPLETE_SPEAR_OF_SILENOS = 13054;
	private const int PAILAKA_SOULSHOT_GRADE_A = 13055;
	private const int WEAPON_UPGRADE_STAGE_1 = 13056;
	private const int WEAPON_UPGRADE_STAGE_2 = 13057;
	private const int SILENOS_HAIR_ACCESSORY = 13058;
	private const int PAILAKA_SHIRT = 13296;
	private const int SCROLL_OF_ESCAPE = 736;
	
	
	private static readonly SkillHolder PAILAKA_REWARD_ENERGY_REPLENISHING = new SkillHolder(5774, 2);
	private static readonly SkillHolder[] BUFFS =
	{
		new SkillHolder(1086, 2), 
		new SkillHolder(1204, 2), 
		new SkillHolder(1059, 3), 
		new SkillHolder(1085, 3), 
		new SkillHolder(1078, 6), 
		new SkillHolder(1068, 3), 
		new SkillHolder(1240, 3), 
		new SkillHolder(1077, 3), 
		new SkillHolder(1242, 3), 
		new SkillHolder(1062, 2), 
		new SkillHolder(1268, 4), 
		new SkillHolder(1045, 6), 
	};
	
	
	private const int MIN_LEVEL = 73;
	private const int MAX_LEVEL = 77;
	private const int MAX_BUFFS = 5;
	private const int XP_REWARD = 28000000;
	private const int SP_REWARD = 2850000;
	
	public Q00144_PailakaInjuredDragon()
	{
		Id=144;
		addStartNpc(KETRA_ORC_SHAMAN);
		addFirstTalkId(KETRA_ORC_INTELLIGENCE_OFFICER, KETRA_ORC_SUPPORTER2);
		addTalkId(KETRA_ORC_SHAMAN, KETRA_ORC_SUPPORTER_1, KETRA_ORC_INTELLIGENCE_OFFICER, KETRA_ORC_SUPPORTER2);
		addKillId(LATANA);
		registerQuestItems(PAILAKA_INSTANT_SHIELD, QUICK_HEALING_POTION, SPEAR_OF_SILENOS, ENHANCED_SPEAR_OF_SILENOS, COMPLETE_SPEAR_OF_SILENOS, PAILAKA_SOULSHOT_GRADE_A, WEAPON_UPGRADE_STAGE_1, WEAPON_UPGRADE_STAGE_2, SILENOS_HAIR_ACCESSORY);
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
			case "start":
			{
				if (qs.isCreated())
				{
					int level = player.getLevel();
					if ((level >= MIN_LEVEL) && (level <= MAX_LEVEL))
					{
						qs.startQuest();
						qs.setMemoState(1);
					}
				}
				
				htmltext = "32499-07.html";
				break;
			}
			case "1":
			{
				switch (npc.getId())
				{
					
					case KETRA_ORC_SHAMAN:
					{
						int level = player.getLevel();
						if (level < MIN_LEVEL)
						{
							htmltext = "32499-03.htm";
						}
						else if (level > MAX_LEVEL)
						{
							htmltext = "32499-04z.htm";
						}
						else
						{
							htmltext = "32499-04.htm";
						}
						break;
					}
					
					case KETRA_ORC_INTELLIGENCE_OFFICER:
					{
						if (!qs.isStarted())
						{
							break;
						}
						
						if (hasQuestItems(player, SPEAR_OF_SILENOS))
						{
							if (hasQuestItems(player, WEAPON_UPGRADE_STAGE_1))
							{
								takeItems(player, SPEAR_OF_SILENOS, -1);
								takeItems(player, WEAPON_UPGRADE_STAGE_1, -1);
								giveItems(player, ENHANCED_SPEAR_OF_SILENOS, 1);
								player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
								htmltext = "32509-02.html";
							}
							else
							{
								htmltext = "32509-05.html";
							}
						}
						else if (hasQuestItems(player, ENHANCED_SPEAR_OF_SILENOS))
						{
							if (hasQuestItems(player, WEAPON_UPGRADE_STAGE_2))
							{
								takeItems(player, ENHANCED_SPEAR_OF_SILENOS, -1);
								takeItems(player, WEAPON_UPGRADE_STAGE_2, -1);
								giveItems(player, COMPLETE_SPEAR_OF_SILENOS, 1);
								player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
								htmltext = "32509-03.html";
							}
							else
							{
								htmltext = "32509-04.html";
							}
						}
						else if (hasQuestItems(player, COMPLETE_SPEAR_OF_SILENOS))
						{
							htmltext = "32509-06.html";
						}
						else if (!hasQuestItems(player, SPEAR_OF_SILENOS))
						{
							htmltext = "32509-01a.html";
						}
						break;
					}
					
					case KETRA_ORC_SUPPORTER2:
					{
						if (!qs.isCompleted() && qs.isCond(4))
						{
							giveItems(player, PAILAKA_SHIRT, 1);
							giveItems(player, SCROLL_OF_ESCAPE, 1);
							addExpAndSp(player, XP_REWARD, SP_REWARD);
							npc.setTarget(player);
							npc.doCast(PAILAKA_REWARD_ENERGY_REPLENISHING.getSkill());
							qs.exitQuest(false, true);
							
							Instance instance = npc.getInstanceWorld();
							if (instance != null)
							{
								instance.setDuration(5);
							}
							
							htmltext = "32512-02z.html";
						}
						else if (qs.isCompleted())
						{
							htmltext = "32512-03.html";
						}
						else
						{
							htmltext = getNoQuestMsg(player);
						}
						break;
					}
				}
				break;
			}
			
			case "3249905":
			{
				htmltext = "32499-05.htm";
				break;
			}
			case "2":
			{
				switch (npc.getId())
				{
					
					case KETRA_ORC_SHAMAN:
					{
						if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL))
						{
							htmltext = "32499-06.htm";
						}
						break;
					}
					
					case KETRA_ORC_SUPPORTER_1:
					{
						if (qs.isCond(2))
						{
							qs.setCond(3, true);
							qs.setMemoState(3);
							giveItems(player, SPEAR_OF_SILENOS, 1);
							player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
							htmltext = "32502-05.html";
						}
						break;
					}
					
					case KETRA_ORC_INTELLIGENCE_OFFICER:
					{
						if (countBuffs(player) >= MAX_BUFFS)
						{
							htmltext = "32509-96.html";
						}
						else
						{
							htmltext = "32509-99.html";
						}
						break;
					}
					case KETRA_ORC_SUPPORTER2:
					{
						if (qs.isCompleted())
						{
							htmltext = "32512-03.html";
						}
						break;
					}
				}
				break;
			}
			
			case "3249908":
			{
				htmltext = "32499-08a.html";
				break;
			}
			
			case "3":
			{
				if (qs.isStarted())
				{
					Quest instance = new PailakaInjuredDragon { Scene=this.Scene };
					instance.onEvent("enter", npc, player);
					
					if (qs.isCond(1))
					{
						qs.setCond(2, true);
						htmltext = "32499-09.html";
					}
					else
					{
						htmltext = "32499-11.html";
					}
				}
				break;
			}
			
			case "3250202":
			{
				htmltext = "32502-02.html";
				break;
			}
			
			case "3250203":
			{
				htmltext = "32502-03.html";
				break;
			}
			
			case "3250204":
			{
				htmltext = "32502-04.html";
				break;
			}
			
			case "3250207":
			{
				htmltext = "32502-07.html";
				break;
			}
			
			case "-1":
			case "-2":
			case "-3":
			case "-4":
			case "-5":
			case "-6":
			case "-7":
			case "-8":
			case "-9":
			case "-10":
			case "-11":
			case "-12":
			{
				int buffCount = countBuffs(player);
				if (buffCount < MAX_BUFFS)
				{
					if (!npc.isCastingNow())
					{
						npc.getVariables().set("i_ai0", npc.getVariables().getInt("i_ai0", 0) + 1);
						npc.setTarget(player);
						npc.doCast(BUFFS[-(int.Parse(evt) + 1)].getSkill());
						
						if (buffCount == (MAX_BUFFS - 1))
						{
							htmltext = "32509-97.html";
						}
						else
						{
							htmltext = "32509-98.html";
						}
					}
					else
					{
						htmltext = "32509-98.html";
					}
				}
				else
				{
					htmltext = "32509-96.html";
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
		switch (npc.getId())
		{
			case KETRA_ORC_SHAMAN:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = "32499-01.htm";
						break;
					}
					case Phase.STARTED:
					{
						htmltext = qs.isCond(1) ? "32499-08.html" : "32499-10.html";
						break;
					}
					case Phase.COMPLETED:
					{
						htmltext = "32499-02.html";
						break;
					}
				}
				break;
			}
			case KETRA_ORC_SUPPORTER_1:
			{
				htmltext = qs.isCond(2) ? "32502-01.html" : "32502-06.html";
				break;
			}
			case KETRA_ORC_SUPPORTER2:
			{
				if (qs.isCompleted())
				{
					htmltext = "32512-02.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onFirstTalk(Npc npc, Player player)
	{
		if (npc.getId() == KETRA_ORC_SUPPORTER2)
		{
			QuestState qs = getQuestState(player, false);
			if ((qs != null) && qs.isCompleted())
			{
				return "32512-03.html";
			}
		}
		
		return npc.getId() + ".html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs != null) && qs.isCond(3) && LocationUtil.checkIfInRange(1500, npc, killer, false))
		{
			qs.setCond(4, true);
		}
	}
	
	private int countBuffs(Player player)
	{
		int count = 0;
		foreach (SkillHolder skillHolder in BUFFS)
		{
			if (player.isAffectedBySkill(skillHolder.getSkillId()))
			{
				count++;
			}
		}
		
		return count;
	}
}
