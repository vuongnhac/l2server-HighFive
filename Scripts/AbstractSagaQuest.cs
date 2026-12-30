#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal abstract class AbstractSagaQuest : Quest
{
	protected int[] _npc;
	protected int[] _items;
	protected int[] _mob;
	protected int[] _classId; internal int Previous=>_prevClass[0]; internal int NextJob=>_classId[0];
	protected int[] _prevClass;
	protected Location[] _npcSpawnLocations;
	protected string[] _text;
	
	
	private static readonly int[] ARCHON_HALISHA_NORM =
	{
		18212,
		18214,
		18215,
		18216,
		18218
	};
	
	public AbstractSagaQuest(int questId)
	{
		Id=questId;
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState st = getQuestState(player, false);
		if (st == null)
		{
			return null;
		}
		
		string htmltext = null;
		switch (evt)
		{
			case "0-011.htm":
			case "0-012.htm":
			case "0-013.htm":
			case "0-014.htm":
			case "0-015.htm":
			{
				htmltext = evt;
				break;
			}
			case "accept":
			{
				st.startQuest();
				giveItems(player, _items[10], 1);
				htmltext = "0-03.htm";
				break;
			}
			case "0-1":
			{
				if (player.getLevel() < 76)
				{
					htmltext = "0-02.htm";
					if (st.isCreated())
					{
						st.exitQuest(true);
					}
				}
				else
				{
					htmltext = "0-05.htm";
				}
				break;
			}
			case "0-2":
			{
				if (!st.isStarted())
				{
					break;
				}
				
				if (player.getLevel() < 76)
				{
					takeItems(player, _items[10], -1);
					st.setCond(20, true);
					htmltext = "0-08.htm";
				}
				else
				{
					takeItems(player, _items[10], -1);
					addExpAndSp(player, 2299404, 0);
					giveAdena(player, 5000000, true);
					giveItems(player, 6622, 1);
					int playerClass = getPlayerClass(player);
					int prevClass = getPrevClass(player);
					player.setPlayerClass(playerClass);
					if (!player.isSubClassActive() && (player.getBaseClass() == prevClass))
					{
						player.setBaseClass(playerClass);
					}
					
					
					cast(npc, player, 4339, 1);
					st.exitQuest(false);
					htmltext = "0-07.htm";
				}
				break;
			}
			case "1-3":
			{
				st.setCond(3);
				htmltext = "1-05.htm";
				break;
			}
			case "1-4":
			{
				st.setCond(4);
				takeItems(player, _items[0], 1);
				if (_items[11] != 0)
				{
					takeItems(player, _items[11], 1);
				}
				
				giveItems(player, _items[1], 1);
				htmltext = "1-06.htm";
				break;
			}
			case "2-1":
			{
				st.setCond(2);
				htmltext = "2-05.htm";
				break;
			}
			case "2-2":
			{
				st.setCond(5);
				takeItems(player, _items[1], 1);
				giveItems(player, _items[4], 1);
				htmltext = "2-06.htm";
				break;
			}
			case "3-5":
			{
				htmltext = "3-07.htm";
				break;
			}
			case "3-6":
			{
				st.setCond(11);
				htmltext = "3-02.htm";
				break;
			}
			case "3-7":
			{
				st.setCond(12);
				htmltext = "3-03.htm";
				break;
			}
			case "3-8":
			{
				st.setCond(13);
				takeItems(player, _items[2], 1);
				giveItems(player, _items[7], 1);
				htmltext = "3-08.htm";
				break;
			}
			case "4-1":
			{
				htmltext = "4-010.htm";
				break;
			}
			case "4-2":
			{
				giveItems(player, _items[9], 1);
				st.setCond(18, true);
				htmltext = "4-011.htm";
				break;
			}
			case "4-3":
			{
				giveItems(player, _items[9], 1);
				st.setCond(18, true);
				autoChat(npc, _text[13].Replace("PLAYERNAME", player.getName()));
				st.set("Quest0", "0");
				cancelScriptTimer("Mob_2 has despawned", npc, player);
				deleteSpawn(npc);
				return null;
			}
			case "5-1":
			{
				st.setCond(6, true);
				takeItems(player, _items[4], 1);
				cast(npc, player, 4546, 1);
				htmltext = "5-02.htm";
				break;
			}
			case "6-1":
			{
				st.setCond(8, true);
				st.set("spawned", "0");
				takeItems(player, _items[5], 1);
				cast(npc, player, 4546, 1);
				htmltext = "6-03.htm";
				break;
			}
			case "7-1":
			{
				if (st.getInt("spawned") == 1)
				{
					htmltext = "7-03.htm";
				}
				else if (st.getInt("spawned") == 0)
				{
					Npc mob1 = addSpawn(_mob[0], _npcSpawnLocations[0], false, 0);
					st.set("spawned", "1");
					startScriptTimer("Mob_1 Timer 1", 500, mob1, player);
					startScriptTimer("Mob_1 has despawned", 300000, mob1, player);
					addSpawn(st, mob1);
					htmltext = "7-02.htm";
				}
				else
				{
					htmltext = "7-04.htm";
				}
				break;
			}
			case "7-2":
			{
				st.setCond(10, true);
				takeItems(player, _items[6], 1);
				cast(npc, player, 4546, 1);
				htmltext = "7-06.htm";
				break;
			}
			case "8-1":
			{
				st.setCond(14, true);
				takeItems(player, _items[7], 1);
				cast(npc, player, 4546, 1);
				htmltext = "8-02.htm";
				break;
			}
			case "9-1":
			{
				st.setCond(17, true);
				st.set("Quest0", "0");
				st.set("Tab", "0");
				takeItems(player, _items[8], 1);
				cast(npc, player, 4546, 1);
				htmltext = "9-03.htm";
				break;
			}
			case "10-1":
			{
				if (st.getInt("Quest0") == 0)
				{
					Npc mob3 = addSpawn(_mob[2], _npcSpawnLocations[1], false, 0);
					Npc mob2 = addSpawn(_npc[4], _npcSpawnLocations[2], false, 0);
					addSpawn(st, mob3);
					addSpawn(st, mob2);
					st.set("Mob_2", Convert.ToString(mob2.getObjectId()));
					st.set("Quest0", "1");
					st.set("Quest1", "45");
					startScriptTimer("Mob_3 Timer 1", 500, mob3, player, true);
					startScriptTimer("Mob_3 has despawned", 59000, mob3, player);
					startScriptTimer("Mob_2 Timer 1", 500, mob2, player);
					startScriptTimer("Mob_2 has despawned", 60000, mob2, player);
					htmltext = "10-02.htm";
				}
				else if (st.getInt("Quest1") == 45)
				{
					htmltext = "10-03.htm";
				}
				else
				{
					htmltext = "10-04.htm";
				}
				break;
			}
			case "10-2":
			{
				st.setCond(19, true);
				takeItems(player, _items[9], 1);
				cast(npc, player, 4546, 1);
				htmltext = "10-06.htm";
				break;
			}
			case "11-9":
			{
				st.setCond(15);
				htmltext = "11-03.htm";
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		QuestState st = getQuestState(player, false);
		if (st == null)
		{
			return;
		}
		
		switch (evt)
		{
			case "Mob_1 Timer 1":
			{
				autoChat(npc, _text[0].Replace("PLAYERNAME", player.getName()));
				return;
			}
			case "Mob_1 has despawned":
			{
				autoChat(npc, _text[1].Replace("PLAYERNAME", player.getName()));
				st.set("spawned", "0");
				deleteSpawn(npc);
				return;
			}
			case "Archon Hellisha has despawned":
			{
				autoChat(npc, _text[6].Replace("PLAYERNAME", player.getName()));
				st.set("spawned", "0");
				deleteSpawn(npc);
				return;
			}
			case "Mob_3 Timer 1":
			{
				Npc mob2 = findSpawn(player, Scene.Units.GetValueOrDefault(st.getInt("Mob_2")));
				if ((mob2 != null))
				{
					
					npc.Rival=mob2;
					mob2.Rival=npc;
					autoChat(npc, _text[14].Replace("PLAYERNAME", player.getName()));
					cancelScriptTimer("Mob_3 Timer 1", npc, player);
				}
				
				return;
			}
			case "Mob_3 has despawned":
			{
				autoChat(npc, _text[15].Replace("PLAYERNAME", player.getName()));
				st.set("Quest0", "2");
				deleteSpawn(npc);
				return;
			}
			case "Mob_2 Timer 1":
			{
				autoChat(npc, _text[7].Replace("PLAYERNAME", player.getName()));
				startScriptTimer("Mob_2 Timer 2", 1500, npc, player);
				if (st.getInt("Quest1") == 45)
				{
					st.set("Quest1", "0");
				}
				
				return;
			}
			case "Mob_2 Timer 2":
			{
				autoChat(npc, _text[8].Replace("PLAYERNAME", player.getName()));
				startScriptTimer("Mob_2 Timer 3", 10000, npc, player);
				return;
			}
			case "Mob_2 Timer 3":
			{
				if (st.getInt("Quest0") == 0)
				{
					startScriptTimer("Mob_2 Timer 3", 13000, npc, player);
					if (getRandomBoolean())
					{
						autoChat(npc, _text[9].Replace("PLAYERNAME", player.getName()));
					}
					else
					{
						autoChat(npc, _text[10].Replace("PLAYERNAME", player.getName()));
					}
				}
				
				return;
			}
			case "Mob_2 has despawned":
			{
				st.set("Quest1", Convert.ToString(st.getInt("Quest1") + 1));
				if ((st.getInt("Quest0") == 1) || (st.getInt("Quest0") == 2) || (st.getInt("Quest1") > 3))
				{
					st.set("Quest0", "0");
					
					
					if (st.getInt("Quest0") == 1)
					{
						autoChat(npc, _text[11].Replace("PLAYERNAME", player.getName()));
					}
					else
					{
						autoChat(npc, _text[12].Replace("PLAYERNAME", player.getName()));
					}
					
					deleteSpawn(npc);
				}
				else
				{
					startScriptTimer("Mob_2 has despawned", 1000, npc, player);
				}
				
				return;
			}
		}
	}
	
	public void registerNPCs()
	{
		addStartNpc(_npc[0]);
		addAttackId(_mob[2]);
		addAttackId(_mob[1]);addSkillSeeId(_mob[1]);
		
		addFirstTalkId(_npc[4]);
		addTalkId(_npc);
		addKillId(_mob);
		int[] questItemIds = _items.ToArray();
		questItemIds[0] = 0;
		questItemIds[2] = 0; 
		registerQuestItems(questItemIds);
		for (int archonMinion = 21646; archonMinion < 21652; archonMinion++)
		{
			addKillId(archonMinion);
		}
		
		addKillId(ARCHON_HALISHA_NORM);
		for (int guardianAngel = 27214; guardianAngel < 27217; guardianAngel++)
		{
			addKillId(guardianAngel);
		}
	}
	
	
	public override void onAttack(Npc npc, Player player, int damage, bool isSummon)
	{
		QuestState st2 = findRightState(npc);
		if (st2 != null)
		{
			int cond = st2.getCond();
			QuestState st = getQuestState(player, false);
			int npcId = npc.getId();
			if ((npcId == _mob[2]) && (st == st2) && (cond == 17))
			{
				int quest0 = st.getInt("Quest0") + 1;
				if (quest0 == 1)
				{
					autoChat(npc, _text[16].Replace("PLAYERNAME", player.getName()));
				}
				
				if (quest0 > 15)
				{
					quest0 = 1;
					autoChat(npc, _text[17].Replace("PLAYERNAME", player.getName()));
					cancelScriptTimer("Mob_3 has despawned", npc, st2.getPlayer());
					st.set("Tab", "1");
					deleteSpawn(npc);
				}
				
				st.set("Quest0", Convert.ToString(quest0));
			}
			else if ((npcId == _mob[1]) && (cond == 15) && ((st != st2) || player.isInParty()))
			{
				autoChat(npc, _text[5].Replace("PLAYERNAME", player.getName()));
				cancelScriptTimer("Archon Hellisha has despawned", npc, st2.getPlayer());
				st2.set("spawned", "0");
				deleteSpawn(npc);
			}
		}
	}
	
	
	public override string onFirstTalk(Npc npc, Player player)
	{
		string htmltext = "";
		QuestState st = getQuestState(player, false);
		int npcId = npc.getId();
		if ((st != null) && (npcId == _npc[4]))
		{
			int cond = st.getCond();
			if (cond == 17)
			{
				QuestState st2 = findRightState(npc);
				if (st2 != null)
				{
					
					int tab = st.getInt("Tab");
					int quest0 = st.getInt("Quest0");
					if (st == st2)
					{
						if (tab == 1)
						{
							if (quest0 == 0)
							{
								htmltext = "4-04.htm";
							}
							else if (quest0 == 1)
							{
								htmltext = "4-06.htm";
							}
						}
						else if (quest0 == 0)
						{
							htmltext = "4-01.htm";
						}
						else if (quest0 == 1)
						{
							htmltext = "4-03.htm";
						}
					}
					else if (tab == 1)
					{
						if (quest0 == 0)
						{
							htmltext = "4-05.htm";
						}
						else if (quest0 == 1)
						{
							htmltext = "4-07.htm";
						}
					}
					else if (quest0 == 0)
					{
						htmltext = "4-02.htm";
					}
				}
			}
			else if (cond == 18)
			{
				htmltext = "4-08.htm";
			}
		}
		
		if(string.IsNullOrEmpty(htmltext))return npc.Id+".htm";
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		int npcId = npc.getId();
		QuestState st = getQuestState(player, false);
		for (int archonMinion = 21646; archonMinion < 21652; archonMinion++)
		{
			if (npcId == archonMinion)
			{
				var candidates=(player.Group?.getMembers()??[player])
                    .Where(m=>m.getInstanceId()==player.getInstanceId()&&LocationUtil.Distance(m.Position,player.Position,false)<=1500)
                    .Select(findQuest).Where(q=>q!=null&&q.isCond(15)).ToArray();
                if(candidates.Length>0)giveHalishaMark(candidates[getRandom(candidates.Length)]);
                return;
			}
		}
		
		foreach (int element in ARCHON_HALISHA_NORM)
		{
			if (npcId == element)
			{
				QuestState st1 = findQuest(player);
				if ((st1 != null) && st1.isCond(15))
				{
					
					autoChat(npc, _text[4].Replace("PLAYERNAME", st1.getPlayer().getName()));
					giveItems(player, _items[8], 1);
					takeItems(player, _items[3], -1);
					st1.setCond(16, true);
				}
				return;
			}
		}
		
		for (int guardianAngel = 27214; guardianAngel < 27217; guardianAngel++)
		{
			if (npcId == guardianAngel)
			{
				QuestState st1 = findQuest(player);
				if ((st1 != null) && st1.isCond(6))
				{
					int kills = st1.getInt("kills");
					if (kills < 9)
					{
						st1.set("kills", Convert.ToString(kills + 1));
					}
					else
					{
						giveItems(player, _items[5], 1);
						st.setCond(7, true);
					}
				}
				return;
			}
		}
		
		if ((st != null) && (npcId != _mob[2]))
		{
			QuestState st2 = findRightState(npc);
			if (st2 != null)
			{
				int cond = st.getCond();
				if ((npcId == _mob[0]) && (cond == 8))
				{
					if (!player.isInParty() && (st == st2))
					{
						autoChat(npc, _text[12].Replace("PLAYERNAME", player.getName()));
						giveItems(player, _items[6], 1);
						st.setCond(9, true);
					}
					
					cancelScriptTimer("Mob_1 has despawned", npc, st2.getPlayer());
					st2.set("spawned", "0");
					deleteSpawn(npc);
				}
				else if ((npcId == _mob[1]) && (cond == 15))
				{
					if (!player.isInParty())
					{
						if (st == st2)
						{
							autoChat(npc, _text[4].Replace("PLAYERNAME", player.getName()));
							giveItems(player, _items[8], 1);
							takeItems(player, _items[3], -1);
							st.setCond(16, true);
						}
						else
						{
							autoChat(npc, _text[5].Replace("PLAYERNAME", player.getName()));
						}
					}
					
					cancelScriptTimer("Archon Hellisha has despawned", npc, st2.getPlayer());
					st2.set("spawned", "0");
					deleteSpawn(npc);
				}
			}
		}
		else if (npcId == _mob[0])
		{
			st = findRightState(npc);
			if (st != null)
			{
				cancelScriptTimer("Mob_1 has despawned", npc, st.getPlayer());
				st.set("spawned", "0");
				deleteSpawn(npc);
			}
		}
		else if (npcId == _mob[1])
		{
			st = findRightState(npc);
			if (st != null)
			{
				cancelScriptTimer("Archon Hellisha has despawned", npc, st.getPlayer());
				st.set("spawned", "0");
				deleteSpawn(npc);
			}
		}
		else if (npcId == _mob[2])
		{
			st = findRightState(npc);
			if (st != null)
			{
				st.setCond(18, true);
				autoChat(npc, _text[13].Replace("PLAYERNAME", player.getName()));
				st.set("Quest0", "0");
				cancelScriptTimer("Mob_2 has despawned", npc, player);
				deleteSpawn(npc);
			}
		}
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState st = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		int npcId = npc.getId();
		if ((npcId == _npc[0]) && st.isCompleted())
		{
			htmltext = getAlreadyCompletedMsg(player);
		}
		else if (player.getPlayerClass().getId() == getPrevClass(player))
		{
			switch (st.getCond())
			{
				case 0:
				{
					if (npcId == _npc[0])
					{
						htmltext = "0-01.htm";
					}
					break;
				}
				case 1:
				{
					if (npcId == _npc[0])
					{
						htmltext = "0-04.htm";
					}
					else if (npcId == _npc[2])
					{
						htmltext = "2-01.htm";
					}
					break;
				}
				case 2:
				{
					if (npcId == _npc[2])
					{
						htmltext = "2-02.htm";
					}
					else if (npcId == _npc[1])
					{
						htmltext = "1-01.htm";
					}
					break;
				}
				case 3:
				{
					if ((npcId == _npc[1]) && hasQuestItems(player, _items[0]))
					{
						if ((_items[11] == 0) || hasQuestItems(player, _items[11]))
						{
							htmltext = "1-03.htm";
						}
						else
						{
							htmltext = "1-02.htm";
						}
					}
					break;
				}
				case 4:
				{
					if (npcId == _npc[1])
					{
						htmltext = "1-04.htm";
					}
					else if (npcId == _npc[2])
					{
						htmltext = "2-03.htm";
					}
					break;
				}
				case 5:
				{
					if (npcId == _npc[2])
					{
						htmltext = "2-04.htm";
					}
					else if (npcId == _npc[5])
					{
						htmltext = "5-01.htm";
					}
					break;
				}
				case 6:
				{
					if (npcId == _npc[5])
					{
						htmltext = "5-03.htm";
					}
					else if (npcId == _npc[6])
					{
						htmltext = "6-01.htm";
					}
					break;
				}
				case 7:
				{
					if (npcId == _npc[6])
					{
						htmltext = "6-02.htm";
					}
					break;
				}
				case 8:
				{
					if (npcId == _npc[6])
					{
						htmltext = "6-04.htm";
					}
					else if (npcId == _npc[7])
					{
						htmltext = "7-01.htm";
					}
					break;
				}
				case 9:
				{
					if (npcId == _npc[7])
					{
						htmltext = "7-05.htm";
					}
					break;
				}
				case 10:
				{
					if (npcId == _npc[7])
					{
						htmltext = "7-07.htm";
					}
					else if (npcId == _npc[3])
					{
						htmltext = "3-01.htm";
					}
					break;
				}
				case 11:
				case 12:
				{
					if (npcId == _npc[3])
					{
						if (hasQuestItems(player, _items[2]))
						{
							htmltext = "3-05.htm";
						}
						else
						{
							htmltext = "3-04.htm";
						}
					}
					break;
				}
				case 13:
				{
					if (npcId == _npc[3])
					{
						htmltext = "3-06.htm";
					}
					else if (npcId == _npc[8])
					{
						htmltext = "8-01.htm";
					}
					break;
				}
				case 14:
				{
					if (npcId == _npc[8])
					{
						htmltext = "8-03.htm";
					}
					else if (npcId == _npc[11])
					{
						htmltext = "11-01.htm";
					}
					break;
				}
				case 15:
				{
					if (npcId == _npc[11])
					{
						htmltext = "11-02.htm";
					}
					else if (npcId == _npc[9])
					{
						htmltext = "9-01.htm";
					}
					break;
				}
				case 16:
				{
					if (npcId == _npc[9])
					{
						htmltext = "9-02.htm";
					}
					break;
				}
				case 17:
				{
					if (npcId == _npc[9])
					{
						htmltext = "9-04.htm";
					}
					else if (npcId == _npc[10])
					{
						htmltext = "10-01.htm";
					}
					break;
				}
				case 18:
				{
					if (npcId == _npc[10])
					{
						htmltext = "10-05.htm";
					}
					break;
				}
				case 19:
				{
					if (npcId == _npc[10])
					{
						htmltext = "10-07.htm";
					}
					else if (npcId == _npc[0])
					{
						htmltext = "0-06.htm";
					}
					break;
				}
				case 20:
				{
					if (npcId == _npc[0])
					{
						if (player.getLevel() >= 76)
						{
							htmltext = "0-09.htm";
							if ((getPlayerClass(player) < 131) || (getPlayerClass(player) > 135)) 
							{
								st.exitQuest(false);
								addExpAndSp(player, 2299404, 0);
								giveAdena(player, 5000000, true);
								giveItems(player, 6622, 1); 
								int playerClass = getPlayerClass(player);
								int prevClass = getPrevClass(player);
								player.setPlayerClass(playerClass);
								if (!player.isSubClassActive() && (player.getBaseClass() == prevClass))
								{
									player.setBaseClass(playerClass);
								}
								
								
								cast(npc, player, 4339, 1);
							}
						}
						else
						{
							htmltext = "0-010.htm";
						}
					}
					break;
				}
			}
		}
		
		return htmltext;
	}
	
	
    internal int Mark=>_items[3];
    private QuestState findQuest(Player p)=>_prevClass.Contains(p.getClassId())?getQuestState(p,false):null;
    public override void onSkillSee(Npc npc,Player player,Skill skill,List<object> targets,bool summon)
    {
        if(npc.Removed||npc.Id!=_mob[1]||npc.Owner is not {} owner||owner==player||(!targets.Contains(owner)&&!targets.Contains(npc)))return;
        var state=findRightState(npc);
        if(state==null||state.getInt("spawned")!=1)return;
        autoChat(npc,_text[5].Replace("PLAYERNAME",player.getName()));
        cancelScriptTimer("Archon Hellisha has despawned",npc,owner);
        state.set("spawned","0");
        deleteSpawn(npc);
    }
    private void autoChat(Npc npc,string text)=>Scene.Out.Add(Wire.Packet(48,npc.getObjectId(),0,npc.Id+1000000,-1,text));
    private void cast(Npc npc,Player p,int skill,int level)=>Scene.Out.Add(Wire.Packet(72,npc.getObjectId(),p.getObjectId(),skill,level,6000,1,npc.getX(),npc.getY(),npc.getZ(),0,p.getX(),p.getY(),p.getZ()));
    private void addSpawn(QuestState st,Npc n)=>n.Owner=st.getPlayer();
    private Npc findSpawn(Player p,Npc n)=>n?.Owner==p?n:null;
    private void deleteSpawn(Npc n){if(n.Owner!=null)n.deleteMe();}
    private QuestState findRightState(Npc n)=>n.Owner==null?null:getQuestState(n.Owner,false);
    private int getPlayerClass(Player player)
	{
		if (player.getPlayerClass().getId() == 0x81)
		{
			return _classId[1];
		}
		
		return _classId[0];
	}
	
	private int getPrevClass(Player player)
	{
		if (player.getPlayerClass().getId() == 0x81)
		{
			if (_prevClass.Length == 1)
			{
				return -1;
			}
			
			return _prevClass[1];
		}
		
		return _prevClass[0];
	}
	
	private void giveHalishaMark(QuestState st)
	{
		if (st.getInt("spawned") == 0)
		{
			Player player = st.getPlayer();
			if (getQuestItemsCount(player, _items[3]) >= 700)
			{
				takeItems(player, _items[3], 20);
				int xx = st.getPlayer().getX();
				int yy = st.getPlayer().getY();
				int zz = st.getPlayer().getZ();
				Npc archon = addSpawn(_mob[1], xx, yy, zz, -1);
				addSpawn(st, archon);
				st.set("spawned", "1");
				startScriptTimer("Archon Hellisha has despawned", 600000, archon, player);
				autoChat(archon, _text[13].Replace("PLAYERNAME", st.getPlayer().getName()));
				
				addAttackDesire(archon,st.getPlayer());
			}
			else
			{
				giveItems(player, _items[3], getRandom(1, 4));
			}
		}
	}
}
