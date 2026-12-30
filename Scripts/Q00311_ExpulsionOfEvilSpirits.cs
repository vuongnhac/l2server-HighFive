#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00311_ExpulsionOfEvilSpirits : Quest
{
	
	private const int CHAIREN = 32655;
	private const int RAGNA_ORC = 22691;
	private const int RAGNA_ORC_WARRIOR = 22692;
	private const int RAGNA_ORC_HERO = 22693;
	private const int RAGNA_ORC_COMMANDER = 22694;
	private const int RAGNA_ORC_HEALER = 22695;
	private const int RAGNA_ORC_SHAMAN = 22696;
	private const int RAGNA_ORC_SEER = 22697;
	private const int RAGNA_ORC_ARCHER = 22698;
	private const int RAGNA_ORC_SNIPER = 22699;
	private const int VARANGKAS_DRE_VANUL = 22701;
	private const int VARANGKA_DESTROYER = 22702;
	private const int GUARDIAN_OF_THE_ALTAR = 18811;
	private const int DARK_SHAMAN_VARANGKA = 18808;
	private const int VARANGKAS_CONFIDANT = 18809;
	private const int VARANGKAS_SERVANT = 18810;
	private const int VARANGKAS_GUARDIAN = 18836;
	private static readonly Dictionary<int, Double> MONSTERS = new();
	static Q00311_ExpulsionOfEvilSpirits()
 {
		MONSTERS.Add(RAGNA_ORC, 0.694);
		MONSTERS.Add(RAGNA_ORC_WARRIOR, 0.716);
		MONSTERS.Add(RAGNA_ORC_HERO, 0.736);
		MONSTERS.Add(RAGNA_ORC_COMMANDER, 0.712);
		MONSTERS.Add(RAGNA_ORC_HEALER, 0.698);
		MONSTERS.Add(RAGNA_ORC_SHAMAN, 0.692);
		MONSTERS.Add(RAGNA_ORC_SEER, 0.640);
		MONSTERS.Add(RAGNA_ORC_ARCHER, 0.716);
		MONSTERS.Add(RAGNA_ORC_SNIPER, 0.752);
		MONSTERS.Add(VARANGKAS_DRE_VANUL, 0.716);
		MONSTERS.Add(VARANGKA_DESTROYER, 0.662);
		MONSTERS.Add(GUARDIAN_OF_THE_ALTAR, 0.0);
		MONSTERS.Add(DARK_SHAMAN_VARANGKA, 0.7);
		MONSTERS.Add(VARANGKAS_CONFIDANT, 0.694);
		MONSTERS.Add(VARANGKAS_SERVANT, 0.694);
		MONSTERS.Add(VARANGKAS_GUARDIAN, 0.694);
	}
	
	
	private static readonly Location GUARDIAN_OF_THE_ALTAR_LOCATION_SPAWN = new Location(74120, -101920, -960, 32760);
	private static readonly Location SHAMAN_LOCATION_SPAWN = new Location(74914, -101922, -967, 0);
	private static readonly Location OUTSIDE_ALTAR_LOCATION = new Location(71986, -103443, -1000, 0);
	
	
	private const int PROTECTION_SOULS_PENDANT = 14848;
	private const int SOUL_CORE_CONTAINING_EVIL_SPIRIT = 14881;
	private const int RAGNA_ORCS_AMULET = 14882;
	
	
	private const int MIN_LEVEL = 80;
	private const int SOUL_CORE_COUNT = 10;
	private const int RAGNA_ORCS_KILLS_COUNT = 100;
	private const int DEBUFF_SKILL_ID = 6148;
	private const double ALTAR_GUARDIAN_INV_THERSHOLD = 0.05;
	private const double SHAMAN_FIRST_INV_THERSHOLD = 0.75;
	private const double SHAMAN_SECOND_INV_THERSHOLD = 0.5;
	private const double SHAMAN_THIRD_INV_THERSHOLD = 0.25;
	private const int GUARDIANS_SPAWN_COUNT = 2;
	private const int GUARDIANS_SPAWN_MAX = 4;
	private const int GUARDIANS_SPAWN_DELAY = 60000; 
	private const int DESPAWN_DELAY = 600000; 
	private static readonly ZoneType ALTARZONE = ZoneType.ById(20201);
	private Npc _altarGuardian;
	private Npc _varangkaShaman;
	private long respawnTime = 0;
	
	
	public Q00311_ExpulsionOfEvilSpirits()
	{
		Id=311;
		addStartNpc(CHAIREN);
		addTalkId(CHAIREN);
		addEnterZoneId(ALTARZONE.getId());
		addAttackId(GUARDIAN_OF_THE_ALTAR);
		addAttackId(DARK_SHAMAN_VARANGKA);
		addKillId(MONSTERS.Keys.ToArray());
		registerQuestItems(SOUL_CORE_CONTAINING_EVIL_SPIRIT, RAGNA_ORCS_AMULET);
		
		}
 public override void Initialize(){
 respawnTime = Scene.Globals.getLong("VarangkaRespawn", 0);
		Scene.Globals.set("VarangkaRespawn", respawnTime);
		if ((respawnTime == 0) || ((respawnTime - UtcMillis()) < 0))
		{
			startScriptTimer("ALTAR_SPAWN", 5000);
		}
		else
		{
			startScriptTimer("ALTAR_SPAWN", respawnTime - UtcMillis());
		}
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		
		switch (evt)
		{
			case "cheiren_q0311_03.htm":
			case "cheiren_q0311_04.htm":
			{
				QuestState qs = getQuestState(player, false);
				if (qs==null || !qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				if (evt.Equals("cheiren_q0311_04.htm"))
				{
					qs.startQuest();
				}
				
				htmltext = evt;
				break;
			}
			case "cheiren_q0311_15.html":
			{
				QuestState qs = getQuestState(player, false);
				if ((qs == null) || !qs.isCond(1))
				{
					return null;
				}
				
				htmltext = evt;
				break;
			}
			case "cheiren_q0311_11.html":
			{
				QuestState qs = getQuestState(player, false);
				if (!qs.isCond(1))
				{
					return null;
				}
				
				if (getQuestItemsCount(player, SOUL_CORE_CONTAINING_EVIL_SPIRIT) >= SOUL_CORE_COUNT)
				{
					takeItems(player, SOUL_CORE_CONTAINING_EVIL_SPIRIT, SOUL_CORE_COUNT);
					giveItems(player, PROTECTION_SOULS_PENDANT, 1);
					htmltext = evt;
				}
				else
				{
					htmltext = "cheiren_q0311_12.html";
				}
				break;
			}
			case "cheiren_q0311_13.html":
			{
				QuestState qs = getQuestState(player, false);
				if (!qs.isCond(1))
				{
					return null;
				}
				
				
				if (hasAtLeastOneQuestItem(player, SOUL_CORE_CONTAINING_EVIL_SPIRIT, RAGNA_ORCS_AMULET))
				{
					htmltext = "cheiren_q0311_14.html";
					break;
				}
				
				qs.exitQuest(true, true);
				htmltext = evt;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		switch (evt)
		{
			case "ALTAR_SPAWN":
			{
				if (!checkIfSpawned(GUARDIAN_OF_THE_ALTAR))
				{
					_altarGuardian = addSpawn(GUARDIAN_OF_THE_ALTAR, GUARDIAN_OF_THE_ALTAR_LOCATION_SPAWN, false, 0);
					Scene.Globals.set("VarangkaRespawn", 0);
					foreach (Player playerInside in Scene.PlayersInside(ALTARZONE))
					{
						startScriptTimer("ZONE_CHECK", 1000, playerInside);
					}
				}
				break;
			}
			case "CHECK_AREA":
			{
				if (checkIfSpawned(DARK_SHAMAN_VARANGKA))
				{
					startScriptTimer("CHECK_AREA", DESPAWN_DELAY);
				}
				else
				{
					if(_altarGuardian==null)return; _altarGuardian.setCurrentHpMp(_altarGuardian.getMaxHp(),_altarGuardian.Body.Mp);
					_altarGuardian.Body.Invulnerable=false;
				}
				break;
			}
			case "CLEAR_AREA":
			{
				foreach (Npc creature in Scene.Inside(ALTARZONE))
				{
					if ((creature.isAttackable()) && (creature.getId() >= DARK_SHAMAN_VARANGKA) && (creature.getId() <= (RAGNA_ORC_SNIPER)))
					{
						creature.deleteMe();
					}
				}
				break;
			}
			case "SPAWN_GUARDIANS":
			{
				if (checkIfSpawned(DARK_SHAMAN_VARANGKA))
				{
					int _count = 0;
					foreach (Npc creature in Scene.Inside(ALTARZONE))
					{
						if ((creature.isAttackable()) && (creature.getId() == VARANGKAS_GUARDIAN))
						{
							_count++;
						}
					}
					
					if (_count < GUARDIANS_SPAWN_MAX)
					{
						int spawnCount = (GUARDIANS_SPAWN_MAX - _count) >= 2 ? GUARDIANS_SPAWN_COUNT : 1;
						for (int i = 0; i < spawnCount; i++)
						{
							Npc spawn = addSpawn(VARANGKAS_GUARDIAN, _varangkaShaman.getX() + getRandom(10, 50), _varangkaShaman.getY() + getRandom(10, 50), _varangkaShaman.getZ(), 0, false, DESPAWN_DELAY);
							attackPlayer(_varangkaShaman, spawn);
						}
					}
				}
				startScriptTimer("SPAWN_GUARDIANS", GUARDIANS_SPAWN_DELAY);
				break;
			}
			case "SPAWN_WAVE":
			{
				if (checkIfSpawned(DARK_SHAMAN_VARANGKA))
				{
					Npc spawn1 = addSpawn(RAGNA_ORC_HERO, _varangkaShaman.getX() + getRandom(10, 50), _varangkaShaman.getY() + getRandom(10, 50), _varangkaShaman.getZ(), 0, false, DESPAWN_DELAY);
					Npc spawn2 = addSpawn(RAGNA_ORC_SEER, _varangkaShaman.getX() + getRandom(10, 50), _varangkaShaman.getY() + getRandom(10, 50), _varangkaShaman.getZ(), 0, false, DESPAWN_DELAY);
					attackPlayer(_varangkaShaman, spawn1);
					attackPlayer(_varangkaShaman, spawn2);
				}
				break;
			}
			case "ZONE_CHECK":
			{
				if ((_altarGuardian == null) || !ALTARZONE.isCharacterInZone(player))
				{
					return;
				}
				
				QuestState qs = getQuestState(player, false);
				if ((qs != null) && hasQuestItems(player, PROTECTION_SOULS_PENDANT))
				{
					return;
				}
				
				castDebuffAndKick(player);
				startScriptTimer("ZONE_CHECK", 3000, player);
				break;
			}
		}
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			htmltext = (player.getLevel() >= MIN_LEVEL) ? "cheiren_q0311_01.htm" : "cheiren_q0311_02.htm";
		}
		else if (qs.isStarted())
		{
			htmltext = hasAtLeastOneQuestItem(player, RAGNA_ORCS_AMULET, SOUL_CORE_CONTAINING_EVIL_SPIRIT) ? "cheiren_q0311_06.html" : "cheiren_q0311_05.html";
		}
		
		return htmltext;
	}
	
	
	
	public override void onEnterZone(Player creature, ZoneType zone)
	{
		if (true)
		{
			Player player = creature;
			startScriptTimer("ZONE_CHECK", 1000, player);
		}
	}
	
	
	
	public override void onAttack(Npc npc, Player player, int damage, bool isPet)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return;
		}
		
		switch (npc.getId())
		{
			case GUARDIAN_OF_THE_ALTAR:
			{
				if (!hasQuestItems(player, PROTECTION_SOULS_PENDANT))
				{
					startScriptTimer("ZONE_CHECK", 1000, player);
				}
				
				if (npc.getCurrentHp() > (npc.getMaxHp() * ALTAR_GUARDIAN_INV_THERSHOLD))
				{
					return;
				}
				
				if (!_altarGuardian.Body.Invulnerable)
				{
					_altarGuardian.Body.Invulnerable=true;
					_varangkaShaman = addSpawn(DARK_SHAMAN_VARANGKA, SHAMAN_LOCATION_SPAWN, false, DESPAWN_DELAY);
					attackPlayer(_altarGuardian, _varangkaShaman);
					startScriptTimer("SPAWN_GUARDIANS", GUARDIANS_SPAWN_DELAY);
					startScriptTimer("CHECK_AREA", DESPAWN_DELAY, npc);
				}
				break;
			}
			case DARK_SHAMAN_VARANGKA:
			{
				if (_varangkaShaman.Body.Invulnerable)
				{
					int _count = 0;
					foreach (Npc creature in Scene.Inside(ALTARZONE))
					{
						if ((creature.isAttackable()) && (creature.getId() >= RAGNA_ORC_WARRIOR) && (creature.getId() <= (RAGNA_ORC_SEER)))
						{
							_count++;
						}
					}
					
					if (_count == 0)
					{
						_varangkaShaman.Body.Invulnerable=false;
					}
				}
				
				int valShamanVarangka = npc.getScriptValue();
				if (valShamanVarangka >= 3)
				{
					return;
				}
				
				if (npc.getCurrentHp() > (npc.getMaxHp() * SHAMAN_FIRST_INV_THERSHOLD))
				{
					return;
				}
				
				if ((valShamanVarangka == 1) && (npc.getCurrentHp() > (npc.getMaxHp() * SHAMAN_SECOND_INV_THERSHOLD)))
				{
					return;
				}
				
				if ((valShamanVarangka == 2) && (npc.getCurrentHp() > (npc.getMaxHp() * SHAMAN_THIRD_INV_THERSHOLD)))
				{
					return;
				}
				
				npc.setScriptValue(valShamanVarangka + 1);
				_varangkaShaman.Body.Invulnerable=true;
				startScriptTimer("SPAWN_WAVE", 200);
				break;
			}
		}
	}
	
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(killer, 1, 3, npc);
		if (qs == null)
		{
			return;
		}
		
		switch (npc.getId())
		{
			case GUARDIAN_OF_THE_ALTAR:
			{
				_altarGuardian = null;
				cancelScriptTimers("CHECK_AREA");
				startScriptTimer("CLEAR_AREA", 500);
				
				takeItems(qs.getPlayer(), PROTECTION_SOULS_PENDANT, 1);
				
				long respawn = getRandom(14400000, 28800000);
				Scene.Globals.set("VarangkaRespawn", UtcMillis() + respawn);
				startScriptTimer("ALTAR_SPAWN", respawn);
				break;
			}
			case DARK_SHAMAN_VARANGKA:
			{
				if (!qs.isCond(1))
				{
					break;
				}
				
				if (checkIfSpawned(GUARDIAN_OF_THE_ALTAR))
				{
					_altarGuardian.doDie(killer);
				}
				
				_varangkaShaman = null;
				cancelScriptTimers("SPAWN_GUARDIANS");
				break;
			}
		}
		
		Player member = qs.getPlayer();
		int count = qs.getMemoStateEx(1) + 1;
		if ((count >= RAGNA_ORCS_KILLS_COUNT) && (getRandom(20) < ((count % 100) + 1)))
		{
			qs.setMemoStateEx(1, 0);
			giveItems(member, SOUL_CORE_CONTAINING_EVIL_SPIRIT, 1);
			member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
		else
		{
			qs.setMemoStateEx(1, count);
		}
		
		if (Random.Shared.NextDouble() < MONSTERS[npc.getId()])
		{
			giveItems(member, RAGNA_ORCS_AMULET, 1);
			member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
	
	
	private void attackPlayer(Npc targetTrigger, Npc spawnedNpc)
	{
		if (targetTrigger.getTarget() is Player)
		{
			Player targetPlayer = targetTrigger.getTarget() as Player;
			spawnedNpc.setRunning();
			spawnedNpc.addDamageHate(targetPlayer, 1, 99999);
			spawnedNpc.attack(targetPlayer);
		}
		else
		{
			List<Player> players = Scene.PlayersInside(ALTARZONE);
			Player target = getRandomEntry(players);
			
			if (target != null)
			{
				spawnedNpc.setRunning();
				spawnedNpc.addDamageHate(target, 1, 99999);
				spawnedNpc.attack(target);
			}
			else
			{
				spawnedNpc.getAI().setIntentionActive();
			}
		}
	}
	
	
	private bool checkIfSpawned(int npcId)
	{
		foreach (Npc creature in Scene.Inside(ALTARZONE))
		{
			if (creature.getId() == npcId)
			{
				return true;
			}
		}
		return false;
	}
	
	
	private void castDebuffAndKick(Player player)
	{
		player.Effects[DEBUFF_SKILL_ID]=Environment.TickCount64+120000;
 _altarGuardian.broadcastPacket(new MagicSkillUse(_altarGuardian, player, DEBUFF_SKILL_ID, 1, 1000, 0));
		new Skill(DEBUFF_SKILL_ID, 1).applyEffects(_altarGuardian, player);
		player.teleToLocation(OUTSIDE_ALTAR_LOCATION, true);
	}
}