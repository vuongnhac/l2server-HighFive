#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00421_LittleWingsBigAdventure : Quest
{
	
	private const int CRONOS = 30610;
	private const int MIMYU = 30747;
	
	
	private const int DRAGONFLUTE_OF_WIND = 3500;
	private const int DRAGONFLUTE_OF_STAR = 3501;
	private const int DRAGONFLUTE_OF_TWILIGHT = 3502;
	private const int FAIRY_LEAF = 4325;
	
	
	private const int TREE_OF_WIND = 27185;
	private const int TREE_OF_STAR = 27186;
	private const int TREE_OF_TWILIGHT = 27187;
	private const int TREE_OF_ABYSS = 27188;
	private const int SOUL_OF_TREE_GUARDIAN = 27189;
	
	
	private static readonly SkillHolder CURSE_OF_MIMYU = new SkillHolder(4167, 1);
	private static readonly SkillHolder DRYAD_ROOT = new SkillHolder(1201, 33);
	private static readonly SkillHolder VICIOUS_POISON = new SkillHolder(4243, 1);
	
	
	private const int MIN_PLAYER_LEVEL = 45;
	private const int MIN_HACHLING_LEVEL = 55;
	private static readonly Dictionary<int, NpcData> NPC_DATA = new();
	static Q00421_LittleWingsBigAdventure()
 {
		NPC_DATA.Add(TREE_OF_WIND, new NpcData(NpcStringId.HEY_YOU_VE_ALREADY_DRUNK_THE_ESSENCE_OF_WIND, 2, 1, 270, 3));
		NPC_DATA.Add(TREE_OF_STAR, new NpcData(NpcStringId.HEY_YOU_VE_ALREADY_DRUNK_THE_ESSENCE_OF_A_STAR, 4, 2, 400, 2));
		NPC_DATA.Add(TREE_OF_TWILIGHT, new NpcData(NpcStringId.HEY_YOU_VE_ALREADY_DRUNK_THE_ESSENCE_OF_DUSK, 8, 4, 150, 2));
		NPC_DATA.Add(TREE_OF_ABYSS, new NpcData(NpcStringId.HEY_YOU_VE_ALREADY_DRUNK_THE_ESSENCE_OF_THE_ABYSS, 16, 8, 270, 2));
	}
	
	public Q00421_LittleWingsBigAdventure()
	{
		Id=421;
		addStartNpc(CRONOS);
		addTalkId(CRONOS, MIMYU);
		addAttackId(NPC_DATA.Keys.ToArray());
		addKillId(NPC_DATA.Keys.ToArray());
		registerQuestItems(FAIRY_LEAF);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		string htmltext = null;
		if (qs == null)
		{
			return htmltext;
		}
		
		switch (evt)
		{
			case "30610-05.htm":
			{
				if (qs.isCreated())
				{
					if (getQuestItemsCount(player, DRAGONFLUTE_OF_WIND, DRAGONFLUTE_OF_STAR, DRAGONFLUTE_OF_TWILIGHT) >= 1)
					{
						Item flute = getFlute(player);
						if (DragonPet.Level(player,flute.getId()) < MIN_HACHLING_LEVEL)
						{
							htmltext = "30610-06.html";
						}
						else
						{
							qs.startQuest();
							qs.setMemoState(100);
							qs.set("fluteObjectId", flute.getId());
							htmltext = evt;
						}
					}
					else
					{
						htmltext = "30610-06.html";
					}
				}
				break;
			}
			case "30747-04.html":
			{
				Npc summon=player.Summon;
				if (summon == null)
				{
					htmltext = "30747-02.html";
				}
				else if (summon.getInt("control") != qs.getInt("fluteObjectId"))
				{
					htmltext = "30747-03.html";
				}
				else
				{
					htmltext = evt;
				}
				break;
			}
			case "30747-05.html":
			{
				Npc summon=player.Summon;
				if (summon == null)
				{
					htmltext = "30747-06.html";
				}
				else if (summon.getInt("control") != qs.getInt("fluteObjectId"))
				{
					htmltext = "30747-06.html";
				}
				else
				{
					giveItems(player, FAIRY_LEAF, 4);
					qs.setCond(2, true);
					qs.setMemoState(0);
					htmltext = evt;
				}
				break;
			}
			case "30747-07.html":
			case "30747-08.html":
			case "30747-09.html":
			case "30747-10.html":
			{
				htmltext = evt;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if ("DESPAWN_GUARDIAN".Equals(evt))
		{
			if (npc != null)
			{
				npc.deleteMe();
			}
		}
	}
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		QuestState qs = getQuestState(talker, true);
		string htmltext = getNoQuestMsg(talker);
		
		switch (npc.getId())
		{
			case CRONOS:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						long fluteCount = getQuestItemsCount(talker, DRAGONFLUTE_OF_WIND, DRAGONFLUTE_OF_STAR, DRAGONFLUTE_OF_TWILIGHT);
						if (fluteCount == 0)
						{
							break; 
						}
						
						if (talker.getLevel() < MIN_PLAYER_LEVEL)
						{
							htmltext = "30610-01.htm";
						}
						else if (fluteCount > 1)
						{
							htmltext = "30610-02.htm";
						}
						else if (DragonPet.Level(talker,getFlute(talker).getId()) < MIN_HACHLING_LEVEL)
						{
							htmltext = "30610-03.html";
						}
						else
						{
							htmltext = "30610-04.htm";
						}
						break;
					}
					case Phase.STARTED:
					{
						htmltext = "30610-07.html";
						break;
					}
					case Phase.COMPLETED:
					{
						htmltext = getAlreadyCompletedMsg(talker);
						break;
					}
				}
				break;
			}
			case MIMYU:
			{
				switch (qs.getMemoState())
				{
					case 100:
					{
						qs.setMemoState(200);
						htmltext = "30747-01.html";
						break;
					}
					case 200:
					{
						Npc summon=talker.Summon;
						if (summon == null)
						{
							htmltext = "30747-02.html";
						}
						else if (summon.getInt("control") != qs.getInt("fluteObjectId"))
						{
							htmltext = "30747-03.html";
						}
						else
						{
							htmltext = "30747-04.html";
						}
						break;
					}
					case 0:
					{
						htmltext = "30747-07.html";
						break;
					}
					case 1:
					case 2:
					case 3:
					case 4:
					case 5:
					case 6:
					case 7:
					case 8:
					case 9:
					case 10:
					case 11:
					case 12:
					case 13:
					case 14:
					{
						if (hasQuestItems(talker, FAIRY_LEAF))
						{
							htmltext = "30747-11.html";
						}
						break;
					}
					case 15:
					{
						if (!hasQuestItems(talker, FAIRY_LEAF))
						{
							Npc summon=talker.Summon;
							if (summon == null)
							{
								htmltext = "30747-12.html";
							}
							else if (summon.getInt("control") == qs.getInt("fluteObjectId"))
							{
								qs.setMemoState(16);
								htmltext = "30747-13.html";
							}
							else
							{
								htmltext = "30747-14.html";
							}
						}
						break;
					}
					case 16:
					{
						if (!hasQuestItems(talker, FAIRY_LEAF))
						{
							if (talker.hasSummon())
							{
								htmltext = "30747-15.html";
							}
							else
							{
								long fluteCount = getQuestItemsCount(talker, DRAGONFLUTE_OF_WIND, DRAGONFLUTE_OF_STAR, DRAGONFLUTE_OF_TWILIGHT);
								if (fluteCount > 1)
								{
									htmltext = "30747-17.html";
								}
								else if (fluteCount == 1)
								{
									Item flute = getFlute(talker);
									if (flute.getId() == qs.getInt("fluteObjectId"))
									{
										
										
										
										if(!DragonPet.Evolve(talker,flute.getId()))return "30747-18.html";
takeItems(talker, flute.getId(), -1);
										
										qs.exitQuest(true, true);
										htmltext = "30747-16.html";
									}
									else
									{
										npc.setTarget(talker);
										npc.doCast(CURSE_OF_MIMYU.getSkill());
										htmltext = "30747-18.html";
									}
								}
							}
						}
						break;
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		QuestState qs = getQuestState(attacker, false);
		if ((qs != null) && qs.isCond(2))
		{
			if (isSummon)
			{
				NpcData data = NPC_DATA[npc.getId()];
				if ((qs.getMemoState() % data.memoStateMod) < data.memoStateValue)
				{
					if (attacker.Summon?.getInt("control") == qs.getInt("fluteObjectId"))
					{
						int hits = qs.getInt("hits") + 1;
						qs.set("hits", hits);
						if (hits < data.minHits)
						{
							if ((npc.getId() == TREE_OF_ABYSS) && (getRandom(100) < 2))
							{
								npc.setTarget(attacker);
								npc.doCast(DRYAD_ROOT.getSkill());
							}
						}
						else if (getRandom(100) < data.leafChance)
						{
							if (hasQuestItems(attacker, FAIRY_LEAF))
							{
								npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.GIVE_ME_A_FAIRY_LEAF));
								takeItems(attacker, FAIRY_LEAF, 1);
								qs.setMemoState(qs.getMemoState() + data.memoStateValue);
								qs.unset("hits");
								attacker.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
								if (qs.getMemoState() == 15)
								{
									
									takeItems(attacker, FAIRY_LEAF, -1);
									qs.setCond(3);
								}
							}
						}
					}
				}
				else
				{
					switch (getRandom(3))
					{
						case 0:
						{
							npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.WHY_DO_YOU_BOTHER_ME_AGAIN));
							break;
						}
						case 1:
						{
							npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, data.message));
							break;
						}
						case 2:
						{
							npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.LEAVE_NOW_BEFORE_YOU_INCUR_THE_WRATH_OF_THE_GUARDIAN_GHOST));
							break;
						}
					}
				}
			}
			else if (getRandom(100) < 30)
			{
				npc.setTarget(attacker);
				npc.doCast(VICIOUS_POISON.getSkill());
			}
		}
		else if ((npc.getCurrentHp() < (npc.getMaxHp() * 0.67)) && (getRandom(100) < 30))
		{
			npc.setTarget(attacker);
			npc.doCast(VICIOUS_POISON.getSkill());
		}
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		if (LocationUtil.checkIfInRange(1500, killer, npc, true))
		{
			for (int i = 0; i < 20; i++)
			{
				Npc guardian = addSpawn(SOUL_OF_TREE_GUARDIAN, npc);
				startScriptTimer("DESPAWN_GUARDIAN", 300000, guardian);
				
				
				if (i == 0)
				{
					guardian.setTarget(killer);
					guardian.doCast(VICIOUS_POISON.getSkill());
				}
				
				guardian.attack(killer);
			}
		}
	}
	
	private static Item getFlute(Player player)
	{
		int fluteItemId;
		if (hasQuestItems(player, DRAGONFLUTE_OF_WIND))
		{
			fluteItemId = DRAGONFLUTE_OF_WIND;
		}
		else if (hasQuestItems(player, DRAGONFLUTE_OF_STAR))
		{
			fluteItemId = DRAGONFLUTE_OF_STAR;
		}
		else
		{
			fluteItemId = DRAGONFLUTE_OF_TWILIGHT;
		}
		
		return new Item(fluteItemId);
	}
	
	internal class NpcData
	{
		public NpcStringId message;
		public int memoStateMod;
		public int memoStateValue;
		public int minHits;
		public int leafChance;
		
		public NpcData(NpcStringId message, int memoStateMod, int memoStateValue, int minHits, int leafChance)
		{
			this.message = message;
			this.memoStateMod = memoStateMod;
			this.memoStateValue = memoStateValue;
			this.minHits = minHits;
			this.leafChance = leafChance;
		}
	}
}
