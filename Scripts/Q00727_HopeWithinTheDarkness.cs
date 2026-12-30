#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00727_HopeWithinTheDarkness : Quest
{
	public class CastleDungeon
	{
		private int INSTANCEID;
		private int _wardenId;
		
		public CastleDungeon(int iId, int wardenId)
		{
			INSTANCEID = iId;
			_wardenId = wardenId;
		}
		
		public int getInstanceId()
		{
			return INSTANCEID;
		}
		
		public long getReEnterTime(ScriptScene Scene)
		{
			long reEnterTime = 0;
			if (Scene.Globals.ContainsKey("CastlePailaka " + _wardenId))
			{
				reEnterTime = Scene.Globals.getLong("CastlePailaka " + _wardenId);
			}
			else
			{
				Scene.Globals.set("CastlePailaka " + _wardenId, 0);
			}
			
			return reEnterTime;
		}
		
		public void setReEnterTime(ScriptScene Scene,long time)
		{
			Scene.Globals.set("CastlePailaka " + _wardenId, time);
		}
	}
	
	
	private const int NPC_KNIGHT = 36562;
	private const int NPC_RANGER = 36563;
	private const int NPC_MAGE = 36564;
	private const int NPC_WARRIOR = 36565;
	
	private static readonly int[] BOSSES =
	{
		25653,
		25654,
		25655
	};
	private static readonly int[] MONSTERS =
	{
		25656,
		25657,
		25658
	};
	
	
	private const int KNIGHTS_EPAULETTE = 9912;
	
	
	private static readonly Dictionary<int, SkillHolder> NPC_BUFFS = new();
	static Q00727_HopeWithinTheDarkness(){
		NPC_BUFFS.Add(NPC_KNIGHT, new SkillHolder(5970, 1));
		NPC_BUFFS.Add(NPC_RANGER, new SkillHolder(5971, 1));
		NPC_BUFFS.Add(NPC_MAGE, new SkillHolder(5972, 1));
		NPC_BUFFS.Add(NPC_WARRIOR, new SkillHolder(5973, 1));
	
		CASTLE_DUNGEONS.Add(36403, new CastleDungeon(80, 36403));
		CASTLE_DUNGEONS.Add(36404, new CastleDungeon(81, 36404));
		CASTLE_DUNGEONS.Add(36405, new CastleDungeon(82, 36405));
		CASTLE_DUNGEONS.Add(36406, new CastleDungeon(83, 36406));
		CASTLE_DUNGEONS.Add(36407, new CastleDungeon(84, 36407));
		CASTLE_DUNGEONS.Add(36408, new CastleDungeon(85, 36408));
		CASTLE_DUNGEONS.Add(36409, new CastleDungeon(86, 36409));
		CASTLE_DUNGEONS.Add(36410, new CastleDungeon(87, 36410));
		CASTLE_DUNGEONS.Add(36411, new CastleDungeon(88, 36411));
	}
	private static readonly SkillHolder RAID_CURSE = new SkillHolder(5456, 1);
	
	
	private static readonly NpcStringId STRINGID_WIN = NpcStringId.YOU_VE_DONE_IT_WE_BELIEVED_IN_YOU_WARRIOR_WE_WANT_TO_SHOW_OUR_SINCERITY_THOUGH_IT_IS_SMALL_PLEASE_GIVE_ME_SOME_OF_YOUR_TIME;
	private static readonly NpcStringId STRINGID_WELCOME = NpcStringId.WARRIORS_HAVE_YOU_COME_TO_HELP_THOSE_WHO_ARE_IMPRISONED_HERE;
	private static readonly NpcStringId STRINGID_BOSS_DEATH = NpcStringId.HOW_DARE_YOU;
	private static readonly NpcStringId[] STRINGID_INJURED =
	{
		NpcStringId.YOUR_MIND_IS_GOING_BLANK,
		NpcStringId.UGH_IT_HURTS_DOWN_TO_THE_BONES
	};
	private static readonly NpcStringId[] STRINGID_DIE =
	{
		NpcStringId.I_CAN_T_STAND_IT_ANYMORE_AAH,
		NpcStringId.KYAAAK,
		NpcStringId.GASP_HOW_CAN_THIS_BE
	};
	private static readonly NpcStringId[] STRINGID_BOSS_SPAWN =
	{
		NpcStringId.I_LL_RIP_THE_FLESH_FROM_YOUR_BONES,
		NpcStringId.YOU_LL_FLOUNDER_IN_DELUSION_FOR_THE_REST_OF_YOUR_LIFE,
		NpcStringId.THERE_IS_NO_ESCAPE_FROM_THIS_PLACE
	};
	
	
	private const int MIN_LEVEL = 80;
	private const int EPAULETTE_COUNT = 159;
	private const int PARTY_RANGE = 1000;
	private const long REENTER_INTERVAL = 14400000;
	private const long INITIAL_SPAWN_DELAY = 120000; 
	private const long WAVE_SPAWN_DELAY = 480000; 
	private const long PRIVATE_SPAWN_DELAY = 180000; 
	private static readonly Location PLAYER_SPAWN_POINT = new Location(48163, -12195, -9140);
	private static readonly Dictionary<int, CastleDungeon> CASTLE_DUNGEONS = new();
	
	
	public Q00727_HopeWithinTheDarkness()
	{
		Id=727;
		
		foreach (int i in CASTLE_DUNGEONS.Keys.ToArray())
		{
			addStartNpc(i);
			addTalkId(i);
		}
		
		for (int i = NPC_KNIGHT; i <= NPC_WARRIOR; i++)
		{
			addSpawnId(i);
			addKillId(i);
			addAttackId(i);
			addTalkId(i);
			addFirstTalkId(i);
		}
		
		foreach (int i in BOSSES)
		{
			addSpawnId(i);
			addKillId(i);
			addAttackId(i);
		}
		
		foreach (int i in MONSTERS)
		{
			addKillId(i);
			addAttackId(i);
		}
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		if (evt.Equals("enter"))
		{
			return enterInstance(player, PLAYER_SPAWN_POINT, CASTLE_DUNGEONS[npc.getId()], checkEnterConditions(player, npc));
		}
		
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		switch (evt)
		{
			case "CastleWarden-02.htm":
			case "CastleWarden-14.html":
			{
				return evt;
			}
			case "CastleWarden-05.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
				}
				
				return evt;
			}
		}
		
		return null;
	}
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
        if(Scene?.World?.getTemplateId() is not (>=80 and <=88))return;
        
		if (evt.Equals("suicide"))
		{
			Instance world = Scene.World;
			if (world != null)
			{
				world.setStatus(5);
				foreach (Npc _npc in world.getNpcs())
				{
					if ((_npc != null) && ((_npc.getId() >= NPC_KNIGHT) && (_npc.getId() <= NPC_WARRIOR)))
					{
						cancelScriptTimer("check_for_foes", _npc);
						cancelScriptTimer("buff", _npc);
						if (!_npc.isDead())
						{
							_npc.doDie(null);
						}
					}
				}
				
				
				world.setDuration(5);
			}
		}
		else if (evt.Equals("buff"))
		{
			Scene.World.getAllowed().ForEach(pl =>
			{
				if ((pl != null) && LocationUtil.checkIfInRange(75, npc, pl, false) && (NPC_BUFFS.ContainsKey(npc.getId())))
				{
					npc.setTarget(pl);
					npc.doCast(NPC_BUFFS[npc.getId()].getSkill());
				}
			});
			
			startScriptTimer("buff", 120000, npc);
		}
		else if (evt.Equals("check_for_foes"))
		{
			if (!npc.isAttackingNow())
			{
				Scene.World.getNpcs().Where(f=>LocationUtil.Distance(f.getLocation(),npc.getLocation(),true)<=600).ToList().ForEach(foe =>
				{
					if (foe.isAttackable() && foe.Body?.T.Hostile==true)
					{
						npc.addDamageHate(foe, 0, 999);
						npc.attack(foe);
					}
				});
			}
			
			startScriptTimer("check_for_foes", 5000, npc);
		}
		
		switch (evt)
		{
			
			case "SPAWN_NPCS_INITIAL":
			case "NPCS_FROM_STATUS_0":
			case "NPCS_FROM_STATUS_1":
			{
				Instance world = Scene.World;
				try
				{
					if (world.getStatus() == 0)
					{
						world.spawnGroup("victims");
						world.spawnGroup("bosses_1");
						
						startScriptTimer("NPCS_FROM_STATUS_0", WAVE_SPAWN_DELAY, null, world.getFirstPlayer());
						startScriptTimer("PRIVATES_FROM_STATUS_0", PRIVATE_SPAWN_DELAY, null, world.getFirstPlayer());
					}
					else if (world.getStatus() == 1)
					{
						world.spawnGroup("bosses_2");
						
						startScriptTimer("NPCS_FROM_STATUS_1", WAVE_SPAWN_DELAY, null, world.getFirstPlayer());
						startScriptTimer("PRIVATES_FROM_STATUS_1", PRIVATE_SPAWN_DELAY, null, world.getFirstPlayer());
					}
					else if (world.getStatus() == 2)
					{
						world.spawnGroup("bosses_3");
						
						startScriptTimer("PRIVATES_FROM_STATUS_2", PRIVATE_SPAWN_DELAY, null, world.getFirstPlayer());
					}
				}
				catch (Exception e)
				{
					Console.Error.WriteLine("Castle HopeWithinTheDarkness NPC Spawn error: " + e);
				}
				break;
			}
			
			case "PRIVATES_FROM_STATUS_0":
			case "PRIVATES_FROM_STATUS_1":
			case "PRIVATES_FROM_STATUS_2":
			{
				Instance world = Scene.World;
				try
				{
					if (world.getStatus() == 0)
					{
						world.spawnGroup("monsters_first_wave");
						
						world.setParameter("underAttack", true);
					}
					else if (world.getStatus() == 1)
					{
						world.spawnGroup("monsters_second_wave");
					}
					else if (world.getStatus() == 2)
					{
						world.spawnGroup("monsters_third_wave");
					}
					
					if(world.getStatus()<3)world.incStatus();
				}
				catch (Exception e)
				{
					Console.Error.WriteLine("Castle HopeWithinTheDarkness Npc Spawn error: " + e);
				}
				break;
			}
			
			case "COMPLETE_DUNGEON":
			{
				Instance world = Scene.World;
				try
				{
					if (world.getStatus() == 4)
					{
						world.setParameter("underAttack", false);
						
						foreach (Npc _npc in world.getNpcs())
						{
							if ((_npc != null) && ((_npc.getId() >= NPC_KNIGHT) && (_npc.getId() <= NPC_WARRIOR)))
							{
								cancelScriptTimer("check_for_foes", _npc);
								cancelScriptTimer("buff", _npc);
								if (_npc.getId() == NPC_KNIGHT)
								{
									_npc.broadcastPacket(new NpcSay(_npc.getObjectId(), ChatType.SHOUT, _npc.getId(), STRINGID_WIN));
								}
							}
						}
						
						if (player != null)
						{
							Party party = player.getParty();
							if (party == null)
							{
								rewardPlayer(player);
							}
							else
							{
								foreach (Player partyMember in party.getMembers())
								{
									if ((partyMember != null) && (partyMember.getInstanceId() == player.getInstanceId()))
									{
										rewardPlayer(partyMember);
									}
								}
							}
						}
					}
				}
				catch (Exception e)
				{
					Console.Error.WriteLine("Complete dungeon manage error: " + e);
				}
				break;
			}
		}
	}
	
	
	public override string onFirstTalk(Npc npc, Player player)
	{
		Instance world = player.getInstanceWorld();
		if (world != null)
		{
			if (world.Tags.GetValueOrDefault("underAttack")!=0)
			{
				return "Victim-02.html";
			}
			else if (world.getStatus() == 4)
			{
				return "Victim-03.html";
			}
			else
			{
				return "Victim-01.html";
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string htmltext = Quest.getNoQuestMsg(player);
		QuestState qs = getQuestState(player, true);
		int npcId = npc.getId();
		if ((npcId >= NPC_KNIGHT) && (npcId <= NPC_WARRIOR))
		{
			Instance world = player.getInstanceWorld();
			if (world != null)
			{
				world.ejectPlayer(player);
				return null;
			}
		}
		
		Clan clan = player.getClan();
		Castle castle = npc.getCastle();
		if ((clan == null) || (castle == null) || (clan.getCastleId() != castle.getResidenceId()))
		{
			return "CastleWarden-03.html";
		}
		
		int cond = 0;
		if (qs.isCreated())
		{
			qs.setCond(0);
		}
		else
		{
			cond = qs.getCond();
		}
		
		if (CASTLE_DUNGEONS.ContainsKey(npcId) && (cond == 0))
		{
			if (player.getLevel() >= MIN_LEVEL)
			{
				htmltext = "CastleWarden-01.htm";
			}
			else
			{
				htmltext = "CastleWarden-04.html";
				qs.exitQuest(true);
			}
		}
		else if (CASTLE_DUNGEONS.ContainsKey(npcId) && (cond > 0) && (qs.isStarted()))
		{
			if (cond == 1)
			{
				htmltext = "CastleWarden-15.htm";
			}
			else if (cond == 3)
			{
				rewardItems(player, KNIGHTS_EPAULETTE, EPAULETTE_COUNT);
				qs.exitQuest(true, true);
				htmltext = "CastleWarden-16.html";
			}
		}
		
		return htmltext;
	}
	
	
	public override void onAttack(Npc npc, Player player, int damage, bool isSummon)
	{
        if(Scene?.World?.getTemplateId() is not (>=80 and <=88))return;
		if ((npc.getId() >= NPC_KNIGHT) && (npc.getId() <= NPC_WARRIOR))
		{
			if (npc.getCurrentHp() <= (npc.getMaxHp() * 0.1))
			{
				npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), STRINGID_INJURED[1]));
			}
			else if (npc.getCurrentHp() <= (npc.getMaxHp() * 0.4))
			{
				npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), STRINGID_INJURED[0]));
			}
			return;
		}
		
		if (player != null)
		{
			var attacker=player;
			if (((isSummon?player.Summon?.getLevel()??attacker.getLevel():attacker.getLevel()) - npc.getLevel()) >= 9)
			{
				if (attacker.Auras.Any(Scene.Now))
				{
					npc.setTarget(attacker);
					castSkill(npc, attacker, RAID_CURSE.getSkill());
				}
				else if (player.getParty() != null)
				{
					foreach (Player pmember in player.getParty().getMembers())
					{
						if (pmember.Auras.Any(Scene.Now))
						{
							npc.setTarget(pmember);
							castSkill(npc, pmember, RAID_CURSE.getSkill());
						}
					}
				}
			}
		}
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
        if(Scene?.World?.getTemplateId() is not (>=80 and <=88))return;
		if ((npc.getId() >= NPC_KNIGHT) && (npc.getId() <= NPC_WARRIOR))
		{
			npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), STRINGID_DIE[(npc.getId()-36562)%STRINGID_DIE.Length]));
			
			
			startScriptTimer("suicide",1500,null,player);
			cancelScriptTimer("check_for_foes", npc);
			cancelScriptTimer("buff", npc);
		}
		
		Instance world = Scene.World;
		if (world != null)
		{
			if (BOSSES.Contains(npc.getId()))
			{
				npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), STRINGID_BOSS_DEATH));
			}
			
			if ((world.getStatus() == 3) && (BOSSES.Contains(npc.getId()) || MONSTERS.Contains(npc.getId())))
			{
				bool allMonstersDead = true;
				foreach (Npc _npc in world.getNpcs())
				{
					if ((_npc != null) && !_npc.isDead() && (BOSSES.Contains(_npc.getId()) || MONSTERS.Contains(_npc.getId())))
					{
						allMonstersDead = false;
						break;
					}
				}
				
				if (allMonstersDead)
				{
					world.setStatus(4);
					
					
					world.setDuration(5);
					
					
					startScriptTimer("COMPLETE_DUNGEON", 1500, null, player);
				}
			}
		}
	}
	
	
	public override void onSpawn(Npc npc)
	{
        if(Scene?.World?.getTemplateId() is not (>=80 and <=88))return;
		
		int npcId = npc.getId();
		if ((npcId >= NPC_KNIGHT) && (npcId <= NPC_WARRIOR))
		{
			startScriptTimer("buff", 120000, npc);
			startScriptTimer("check_for_foes", 120000, npc);
			if (npcId == NPC_KNIGHT)
			{
				npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npcId, STRINGID_WELCOME));
			}
			
			return;
		}
		
		int boss = Array.BinarySearch(BOSSES, npcId);
		if (boss >= 0)
		{
			npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npcId, STRINGID_BOSS_SPAWN[boss]));
		}
	}
	
	private string checkEnterConditions(Player player, Npc npc)
	{
		Castle castle = npc.getCastle();
		CastleDungeon dungeon = CASTLE_DUNGEONS[npc.getId()];
		if ((player == null) || (castle == null) || (dungeon == null))
		{
			return "CastleWarden-03.html";
		}
		
		int castleId = castle.getResidenceId();
		bool haveContract = false;
		
		
		foreach (Fort fort in Enumerable.Range(101,21).Select(id=>Scene.Estates.getFortById(id)))
		{
			if (fort.getContractedCastleId() == castleId)
			{
				haveContract = true;
				break;
			}
		}
		
		if (!haveContract)
		{
			return "CastleWarden-13a.html";
		}
		
		string questName = getName();
		QuestState qs = player.getQuestState(questName);
		
		
		if ((qs == null) || qs.isCreated())
		{
			
			Clan clan = player.getClan();
			if ((clan == null) || (clan.getCastleId() != castleId))
			{
				return "CastleWarden-08.html";
			}
			
			if (player.getLevel() >= MIN_LEVEL)
			{
				return "CastleWarden-06.htm";
			}
			
			return "CastleWarden-07.html";
		}
		
		Party party = player.getParty();
		if (party == null)
		{
			return "CastleWarden-09.html";
		}
		
		if (party.getLeader() != player)
		{
			return getHtm(player, "CastleWarden-10.html").Replace("%leader%", party.getLeader().getName());
		}
		
		foreach (Player partyMember in party.getMembers())
		{
			qs = partyMember.getQuestState(questName);
			
			
			if ((qs == null) || qs.isCreated())
			{
				return getHtm(player, "CastleWarden-12.html").Replace("%player%", partyMember.getName());
			}
			
			Clan memberClan = partyMember.getClan();
			if ((memberClan == null) || (memberClan.getCastleId() != castleId))
			{
				return getHtm(player, "CastleWarden-11.html").Replace("%player%", partyMember.getName());
			}
			
			
			if (!LocationUtil.checkIfInRange(PARTY_RANGE, player, partyMember, true))
			{
				return getHtm(player, "CastleWarden-17.html").Replace("%player%", partyMember.getName());
			}
		}
		
		if (dungeon.getReEnterTime(Scene) > UtcMillis())
		{
			return "CastleWarden-18.html";
		}
		
		return null;
	}
	
	private string enterInstance(Player player, Location coords, CastleDungeon dungeon, string ret)
	{
		
		Instance world = player.World;
		
		
		if (world != null)
		{
			bool castleDungeon = false;
			foreach (CastleDungeon existing in CASTLE_DUNGEONS.Values)
			{
				if (existing.getInstanceId() == world.getTemplateId())
				{
					castleDungeon = true;
					break;
				}
			}
			
			if (!castleDungeon)
			{
				player.sendPacket(SystemMessageId.YOU_HAVE_ENTERED_ANOTHER_INSTANCE_ZONE_THEREFORE_YOU_CANNOT_ENTER_CORRESPONDING_DUNGEON);
				return "";
			}
			
			player.teleToLocation(coords);
			return "";
		}
		
		
		if (ret != null)
		{
			return ret;
		}
		
		Party party = player.getParty();
		if (party == null)
		{
			return "CastleWarden-09.html";
		}
		
		if(player.getParty()?.getMembers().Any(m=>m.Session==null||m.World!=null)==true)return "";
        world = new Instance(player,Scene,dungeon.getInstanceId(),player.Position,30);
		int instanceId = world.getId();
		dungeon.setReEnterTime(Scene,UtcMillis() + REENTER_INTERVAL);
		
		
		startScriptTimer("SPAWN_NPCS_INITIAL", INITIAL_SPAWN_DELAY, null, player);
		
		
		foreach (Player partyMember in party.getMembers())
		{
			partyMember.teleToLocation(coords);
			world.addAllowed(partyMember);
			
			QuestState memberState = getQuestState(partyMember, false);
			if (memberState == null)
			{
				memberState = getQuestState(partyMember,true);
			}
			
			memberState.setCond(2);
		}
		
		return getHtm(player, "CastleWarden-13.html").Replace("%clan%", player.getClan().getName());
	}
	
	private void rewardPlayer(Player player)
	{
		QuestState qs = player.getQuestState(getName());
		if ((qs != null) && (qs.isCond(2)))
		{
			qs.setCond(3);
		}
	}
}
