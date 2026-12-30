#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class CabaleBuffer : NpcScript
{
	private const int DISTANCE_TO_WATCH_OBJECT = 900;
	
	
	private static readonly NpcStringId[] ORATOR_MSG =
	{
		NpcStringId.THE_DAY_OF_JUDGMENT_IS_NEAR,
		NpcStringId.THE_PROPHECY_OF_DARKNESS_HAS_BEEN_FULFILLED,
		NpcStringId.AS_FORETOLD_IN_THE_PROPHECY_OF_DARKNESS_THE_ERA_OF_CHAOS_HAS_BEGUN,
		NpcStringId.THE_PROPHECY_OF_DARKNESS_HAS_COME_TO_PASS
	};
	private static readonly NpcStringId[] PREACHER_MSG =
	{
		NpcStringId.THIS_WORLD_WILL_SOON_BE_ANNIHILATED,
		NpcStringId.ALL_IS_LOST_PREPARE_TO_MEET_THE_GODDESS_OF_DEATH,
		NpcStringId.ALL_IS_LOST_THE_PROPHECY_OF_DESTRUCTION_HAS_BEEN_FULFILLED,
		NpcStringId.THE_END_OF_TIME_HAS_COME_THE_PROPHECY_OF_DESTRUCTION_HAS_BEEN_FULFILLED
	};
	
	
	private const int ORATOR_FIGTER = 4364;
	private const int ORATOR_MAGE = 4365;
	private const int PREACHER_FIGTER = 4361;
	private const int PREACHER_MAGE = 4362;
	
	
	private CabaleBuffer()
	{
		addGreetingId(SevenSigns.ORATOR_NPC_ID, SevenSigns.PREACHER_NPC_ID);
		addSpawnId(SevenSigns.ORATOR_NPC_ID, SevenSigns.PREACHER_NPC_ID);
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		switch (evt)
		{
			case "CABAL_AI":
			{
				if ((npc == null) || !npc.isSpawned())
				{
					return;
				}
				
				bool isBuffAWinner = false;
				bool isBuffALoser = false;
				
				int winningCabal = Scene.Signs.getCabalHighestScore();
				int losingCabal = SevenSigns.CABAL_NULL;
				if (winningCabal == SevenSigns.CABAL_DAWN)
				{
					losingCabal = SevenSigns.CABAL_DUSK;
				}
				else if (winningCabal == SevenSigns.CABAL_DUSK)
				{
					losingCabal = SevenSigns.CABAL_DAWN;
				}
				
				foreach (Player nearbyPlayer in npc.NearbyPlayers(1800))
				{
					if ((nearbyPlayer == null) || nearbyPlayer.isDead())
					{
						continue;
					}
					
					int playerCabal = Scene.Signs.getPlayerCabal(nearbyPlayer.getObjectId());
					if ((playerCabal == winningCabal) && (playerCabal != SevenSigns.CABAL_NULL) && (npc.getId() == SevenSigns.ORATOR_NPC_ID))
					{
						if (!nearbyPlayer.isMageClass())
						{
							if (handleCast(npc, nearbyPlayer, ORATOR_FIGTER))
							{
								if (getAbnormalLevel(nearbyPlayer, ORATOR_FIGTER) == 2)
								{
									broadcastSay(npc, NpcStringId.S1_I_GIVE_YOU_THE_BLESSING_OF_PROPHECY, nearbyPlayer.getName(), 500);
								}
								else
								{
									broadcastSay(npc, NpcStringId.I_BESTOW_UPON_YOU_A_BLESSING, null, 1);
								}
								
								isBuffAWinner = true;
								continue;
							}
						}
						else
						{
							if (handleCast(npc, nearbyPlayer, ORATOR_MAGE))
							{
								if (getAbnormalLevel(nearbyPlayer, ORATOR_MAGE) == 2)
								{
									broadcastSay(npc, NpcStringId.S1_I_BESTOW_UPON_YOU_THE_AUTHORITY_OF_THE_ABYSS, nearbyPlayer.getName(), 500);
								}
								else
								{
									broadcastSay(npc, NpcStringId.HERALD_OF_THE_NEW_ERA_OPEN_YOUR_EYES, null, 1);
								}
								
								isBuffAWinner = true;
								continue;
							}
						}
					}
					else if ((playerCabal == losingCabal) && (playerCabal != SevenSigns.CABAL_NULL) && (npc.getId() == SevenSigns.PREACHER_NPC_ID))
					{
						if (!nearbyPlayer.isMageClass())
						{
							if (handleCast(npc, nearbyPlayer, PREACHER_FIGTER))
							{
								if (getAbnormalLevel(nearbyPlayer, PREACHER_FIGTER) == 2)
								{
									broadcastSay(npc, NpcStringId.A_CURSE_UPON_YOU, nearbyPlayer.getName(), 500);
								}
								else
								{
									broadcastSay(npc, NpcStringId.YOU_DON_T_HAVE_ANY_HOPE_YOUR_END_HAS_COME, null, 1);
								}
								
								isBuffALoser = true;
								continue;
							}
						}
						else
						{
							if (handleCast(npc, nearbyPlayer, PREACHER_MAGE))
							{
								if (getAbnormalLevel(nearbyPlayer, PREACHER_MAGE) == 2)
								{
									broadcastSay(npc, NpcStringId.S1_YOU_MIGHT_AS_WELL_GIVE_UP, nearbyPlayer.getName(), 500);
								}
								else
								{
									broadcastSay(npc, NpcStringId.S1_YOU_BRING_AN_ILL_WIND, nearbyPlayer.getName(), 1);
								}
								
								isBuffALoser = true;
								continue;
							}
						}
					}
					
					if (isBuffAWinner && isBuffALoser)
					{
						break;
					}
				}
				break;
			}
			case "TALK":
			{
				if ((npc != null) && !npc.isDecayed())
				{
					NpcStringId[] messages = ORATOR_MSG;
					if (npc.getId() == SevenSigns.PREACHER_NPC_ID)
					{
						messages = PREACHER_MSG;
					}
					
					broadcastSay(npc, getRandomEntry(messages), null, -1);
				}
				break;
			}
		}
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		return null;
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		startScriptTimer("CABAL_AI",3000,npc,true);
		startScriptTimer("TALK",60000,npc,true);
	}
	
	
	private bool handleCast(Npc npc, Player player, int skillId)
	{
		if (player.isDead() || !npc.isInsideRadius3D(player, DISTANCE_TO_WATCH_OBJECT))
		{
			return false;
		}
		
		bool doCast = false;
		int skillLevel = 1;
		
		int level = getAbnormalLevel(player, skillId);
		if (level == 0)
		{
			doCast = true;
		}
		else if ((level == 1) && (getRandom(100) < 5))
		{
			doCast = true;
			skillLevel = 2;
		}
		
		if (doCast)
		{
			Skill skill = new Skill(skillId, skillLevel);
			npc.setTarget(player);
			npc.doCast(skill);
			return true;
		}
		
		return false;
	}
	
	
	public void broadcastSay(Npc npc, NpcStringId message, string param, int chance)
	{
		if (chance == -1)
		{
			npc.broadcastSay(ChatType.NPC_GENERAL, message);
		}
		else if (getRandom(10000) < chance)
		{
			npc.broadcastSay(ChatType.NPC_GENERAL, message, param);
		}
	}
	
	
	public int getAbnormalLevel(Player player, int skillId)
	{
		return player.Auras.Level(skillId,Scene.Now);
	}
	
	
	
}
