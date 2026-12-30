#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q10275_ContainingTheAttributePower : Quest
{
	
	private const int HOLLY = 30839;
	private const int WEBER = 31307;
	private const int YIN = 32325;
	private const int YANG = 32326;
	private const int WATER = 27380;
	private const int AIR = 27381;
	
	
	private const int YINSWORD = 13845;
	private const int YANGSWORD = 13881;
	private const int SOULPIECEWATER = 13861;
	private const int SOULPIECEAIR = 13862;
	
	
	private const int MIN_LEVEL = 76;
	private const int SOUL_PIECE_COUNT = 6;
	private const int SOUL_PIECE_CHANCE = 766;
	private const int SOUL_RANGE = 1500;
	
	
	private static readonly int[] ORES =
	{
		10521, 
		10522, 
		10523, 
		10524, 
		10525, 
		10526 
	};
	
	
	private static readonly SkillHolder BLESSING_OF_FIRE = new SkillHolder(2635, 1);
	private static readonly SkillHolder BLESSING_OF_EARTH = new SkillHolder(2636, 1);
	
	public Q10275_ContainingTheAttributePower()
	{
		Id=10275;
		addStartNpc(HOLLY, WEBER);
		addTalkId(HOLLY, WEBER, YIN, YANG);
		addKillId(AIR, WATER);
		registerQuestItems(YINSWORD, YANGSWORD, SOULPIECEWATER, SOULPIECEAIR);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		switch (evt)
		{
			case "30839-02.html":
			case "31307-02.html":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				qs.startQuest();
				return evt;
			}
			case "30839-04.html":
			case "31307-04.html":
			{
				return qs.isCond(1) ? evt : null;
			}
			case "30839-05.html":
			{
				return advance(qs, 1, 2, evt);
			}
			case "31307-05.html":
			{
				return advance(qs, 1, 7, evt);
			}
			case "32325-02.html":
			{
				return qs.isCond(2) ? evt : null;
			}
			case "32326-02.html":
			{
				return qs.isCond(7) ? evt : null;
			}
			case "32325-03.html":
			{
				if (!qs.isCond(2))
				{
					return null;
				}
				
				qs.setCond(3, true);
				giveItems(player, YINSWORD, 1);
				return evt;
			}
			case "32326-03.html":
			{
				if (!qs.isCond(7))
				{
					return null;
				}
				
				qs.setCond(8, true);
				giveItems(player, YANGSWORD, 1);
				return evt;
			}
			case "32325-05.html":
			{
				return (qs.isCond(3) || qs.isCond(5)) ? evt : null;
			}
			case "32326-05.html":
			{
				return (qs.isCond(8) || qs.isCond(10)) ? evt : null;
			}
			case "32325-06.html":
			{
				
				if (!qs.isCond(3) && !qs.isCond(5))
				{
					return null;
				}
				
				bool replaced = hasQuestItems(player, YINSWORD);
				if (replaced)
				{
					takeItems(player, YINSWORD, 1);
				}
				
				giveItems(player, YINSWORD, 1);
				return replaced ? "32325-07.html" : evt;
			}
			case "32326-06.html":
			{
				if (!qs.isCond(8) && !qs.isCond(10))
				{
					return null;
				}
				
				bool replaced = hasQuestItems(player, YANGSWORD);
				if (replaced)
				{
					takeItems(player, YANGSWORD, 1);
				}
				
				giveItems(player, YANGSWORD, 1);
				return replaced ? "32326-07.html" : evt;
			}
			case "32325-09.html":
			{
				if (!qs.isCond(4))
				{
					return null;
				}
				
				qs.setCond(5, true);
				BLESSING_OF_FIRE.getSkill().applyEffects(player, player);
				giveItems(player, YINSWORD, 1);
				return evt;
			}
			case "32326-09.html":
			{
				if (!qs.isCond(9))
				{
					return null;
				}
				
				qs.setCond(10, true);
				BLESSING_OF_EARTH.getSkill().applyEffects(player, player);
				giveItems(player, YANGSWORD, 1);
				return evt;
			}
		}
		
		
		if ((evt.Length != 1) || !char.IsAsciiDigit(evt[0]))
		{
			return null;
		}
		
		int choice = evt[0] - '0';
		if ((choice < 1) || (choice > ORES.Length))
		{
			return null;
		}
		
		
		int npcId = npc.getId();
		if (((npcId != YIN) || !qs.isCond(6)) && ((npcId != YANG) || !qs.isCond(11)))
		{
			return null;
		}
		
		giveItems(player, ORES[choice - 1], 2);
		addExpAndSp(player, 202160, 20375);
		qs.exitQuest(false, true);
		return npcId + "-1" + choice + ".html";
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		switch (npc.getId())
		{
			case HOLLY:
			{
				if (qs.isCompleted())
				{
					return "30839-0a.html";
				}
				
				if (qs.isCreated())
				{
					return (player.getLevel() >= MIN_LEVEL) ? "30839-01.htm" : "30839-00.html";
				}
				
				if (qs.isCond(1))
				{
					return "30839-03.html";
				}
				
				if (qs.isCond(2))
				{
					return "30839-05.html";
				}
				
				break;
			}
			case WEBER:
			{
				if (qs.isCompleted())
				{
					return "31307-0a.html";
				}
				
				if (qs.isCreated())
				{
					return (player.getLevel() >= MIN_LEVEL) ? "31307-01.htm" : "31307-00.html";
				}
				
				if (qs.isCond(1))
				{
					return "31307-03.html";
				}
				
				if (qs.isCond(7))
				{
					return "31307-05.html";
				}
				
				break;
			}
			case YIN:
			{
				if (!qs.isStarted())
				{
					break;
				}
				
				switch (qs.getCond())
				{
					case 2:
					{
						return "32325-01.html";
					}
					case 3:
					case 5:
					{
						return "32325-04.html";
					}
					case 4:
					{
						takeItems(player, YINSWORD, 1);
						takeItems(player, SOULPIECEWATER, -1);
						return "32325-08.html";
					}
					case 6:
					{
						return "32325-10.html";
					}
					case 7:
					{
						
						return "32325-17.html";
					}
				}
				
				break;
			}
			case YANG:
			{
				if (!qs.isStarted())
				{
					break;
				}
				
				switch (qs.getCond())
				{
					case 2:
					{
						return "32326-17.html";
					}
					case 7:
					{
						return "32326-01.html";
					}
					case 8:
					case 10:
					{
						return "32326-04.html";
					}
					case 9:
					{
						takeItems(player, YANGSWORD, 1);
						takeItems(player, SOULPIECEAIR, -1);
						return "32326-08.html";
					}
					case 11:
					{
						return "32326-10.html";
					}
				}
				
				break;
			}
		}
		
		return getNoQuestMsg(player);
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		
		bool water = npc.getId() == WATER;
		if ((player.P.QuestWeapon != (water ? YINSWORD : YANGSWORD)) || (getRandom(1000) >= SOUL_PIECE_CHANCE))
		{
			return;
		}
		
		QuestState qs = getSoulReceiver(player, npc, water ? 3 : 8, water ? 5 : 10);
		if (qs == null)
		{
			return;
		}
		
		Player receiver = qs.getPlayer();
		int soulPiece = water ? SOULPIECEWATER : SOULPIECEAIR;
		bool last = getQuestItemsCount(receiver, soulPiece) == (SOUL_PIECE_COUNT - 1);
		giveItems(receiver, soulPiece, 1);
		if (last)
		{
			qs.setCond(qs.getCond() + 1, true);
			return;
		}
		
		receiver.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
	
	private static string advance(QuestState qs, int from, int to, string page)
	{
		if (!qs.isCond(from))
		{
			return null;
		}
		
		qs.setCond(to, true);
		return page;
	}
	
	private QuestState getSoulReceiver(Player killer, Npc npc, int firstCond, int secondCond)
	{
		
		List<QuestState> candidates = new();
		QuestState killerState = getEligibleState(killer, npc, firstCond, secondCond);
		if (killerState != null)
		{
			candidates.Add(killerState);
			candidates.Add(killerState);
		}
		
		Party party = killer.getParty();
		if (party == null)
		{
			return getRandomEntry(candidates);
		}
		
		foreach (Player member in party.getMembers())
		{
			if (member == killer)
			{
				continue;
			}
			
			QuestState memberState = getEligibleState(member, npc, firstCond, secondCond);
			if (memberState != null)
			{
				candidates.Add(memberState);
			}
		}
		
		return getRandomEntry(candidates);
	}
	
	private QuestState getEligibleState(Player player, Npc npc, int firstCond, int secondCond)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || (!qs.isCond(firstCond) && !qs.isCond(secondCond)))
		{
			return null;
		}
		
		return LocationUtil.checkIfInRange(SOUL_RANGE, npc, player, true) ? qs : null;
	}
}
