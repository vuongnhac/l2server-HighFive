#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00021_HiddenTruth : Quest
{
	
	private const int INNOCENTIN = 31328;
	private const int AGRIPEL = 31348;
	private const int BENEDICT = 31349;
	private const int DOMINIC = 31350;
	private const int MYSTERIOUS_WIZARD = 31522;
	private const int TOMBSTONE = 31523;
	private const int GHOST_OF_VON_HELLMAN = 31524;
	private const int GHOST_OF_VON_HELLMANS_PAGE = 31525;
	private const int BROKEN_BOOKSHELF = 31526;
	
	
	private static readonly Location GHOST_LOC = new Location(51432, -54570, -3136, 0);
	private static readonly Location PAGE_LOC = new Location(51446, -54514, -3136, 0);
	
	
	private const int CROSS_OF_EINHASAD = 7140;
	private const int CROSS_OF_EINHASAD2 = 7141;
	
	
	private const int MIN_LEVEL = 63;
	private const string PAGE_ROUTE_NAME = "rune_ghost1b";
	private const string GUIDE_COUNT_VAR = "GUIDE_COUNT";
	private const string ARRIVED_VAR = "ARRIVED";
	private const int MAX_GUIDES = 20;
	private const int MAX_PAGES = 5;
	private int PAGE_COUNT = 0;
	private static bool GHOST_SPAWNED = false;
	
	public Q00021_HiddenTruth()
	{
		Id=21;
		addStartNpc(MYSTERIOUS_WIZARD);
		addTalkId(MYSTERIOUS_WIZARD, TOMBSTONE, GHOST_OF_VON_HELLMAN, GHOST_OF_VON_HELLMANS_PAGE, BROKEN_BOOKSHELF, AGRIPEL, BENEDICT, DOMINIC, INNOCENTIN);
		addRouteFinishedId(GHOST_OF_VON_HELLMANS_PAGE);
		addCreatureSeeId(GHOST_OF_VON_HELLMANS_PAGE);
		registerQuestItems(CROSS_OF_EINHASAD);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		string htmltext = null;
		if (qs != null)
		{
			switch (evt)
			{
				case "31328-02.html":
				case "31328-03.html":
				case "31328-04.html":
				case "31522-01.htm":
				case "31522-04.html":
				case "31523-02.html":
				case "31524-02.html":
				case "31524-03.html":
				case "31524-04.html":
				case "31524-05.html":
				case "31526-01.html":
				case "31526-02.html":
				case "31526-04.html":
				case "31526-05.html":
				case "31526-06.html":
				case "31526-12.html":
				case "31526-13.html":
				{
					htmltext = evt;
					break;
				}
				case "31328-05.html":
				{
					if (qs.isCond(7) && hasQuestItems(player, CROSS_OF_EINHASAD))
					{
						giveItems(player, CROSS_OF_EINHASAD2, 1);
						addExpAndSp(player, 131228, 11978);
						qs.exitQuest(false, true);
						htmltext = evt;
					}
					break;
				}
				case "31522-02.htm":
				{
					if ((player.getLevel() < MIN_LEVEL) || !qs.isCreated())
					{
						htmltext = "31522-03.htm";
					}
					else
					{
						qs.startQuest();
						htmltext = evt;
					}
					break;
				}
				case "31523-03.html":
				{
					
					if (qs.getCond() < 4)
					{
						if (GHOST_SPAWNED)
						{
							htmltext = "31523-04.html";
							player.Sounds.Add("SKILLSOUND_HORROR_2");
						}
						else
						{
							Npc ghost = addSpawn(GHOST_OF_VON_HELLMAN, GHOST_LOC, false, 0);
							ghost.broadcastPacket(new NpcSay(ghost.getObjectId(), ChatType.GENERAL, ghost.getId(), NpcStringId.WHO_AWOKE_ME));
							GHOST_SPAWNED = true;
							startScriptTimer("DESPAWN_GHOST", 1000 * 300, ghost);
							qs.setCond(2);
							player.Sounds.Add("SKILLSOUND_HORROR_2");
							htmltext = evt;
						}
					}
					break;
				}
				case "31524-06.html":
				{
					if (PAGE_COUNT <= MAX_PAGES)
					{
						spawnGuide(player, qs);
						qs.setCond(3);
						player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						htmltext = evt;
					}
					else
					{
						htmltext = "31524-06a.html";
					}
					break;
				}
				case "31526-03.html":
				{
					player.Sounds.Add("ITEMSOUND_ARMOR_CLOTH");
					htmltext = evt;
					break;
				}
				case "31526-07.html":
				{
					qs.setCond(4);
					htmltext = evt;
					break;
				}
				case "31526-08.html":
				{
					if (qs.isCond(4))
					{
						player.Sounds.Add("AMDSOUND_ED_CHIMES");
						qs.setCond(5);
						htmltext = evt;
					}
					else if (qs.isCond(5))
					{
						htmltext = "31526-09.html";
					}
					break;
				}
				case "31526-14.html":
				{
					giveItems(player, CROSS_OF_EINHASAD, 1);
					qs.setCond(6);
					htmltext = evt;
					break;
				}
			}
		}
		
		return htmltext;
	}
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		switch (evt)
		{
			case "DESPAWN_GHOST":
			{
				GHOST_SPAWNED = false;
				npc.deleteMe();
				return;
			}
			case "DESPAWN":
			{
				PAGE_COUNT--;
				cancelScriptTimer("SAY_GUIDE", npc);
				npc.deleteMe();
				return;
			}
			case "SAY_GUIDE":
			{
				sayGuide(npc);
				return;
			}
		}
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (npc.getId())
		{
			case MYSTERIOUS_WIZARD:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = "31522-01.htm";
						break;
					}
					case Phase.STARTED:
					{
						htmltext = "31522-05.html";
						break;
					}
					case Phase.COMPLETED:
					{
						htmltext = getAlreadyCompletedMsg(player);
						break;
					}
				}
				break;
			}
			case TOMBSTONE:
			{
				if (qs.isStarted() && (qs.getCond() < 4))
				{
					htmltext = "31523-01.html";
				}
				break;
			}
			case GHOST_OF_VON_HELLMAN:
			{
				switch (qs.getCond())
				{
					case 2:
					{
						htmltext = "31524-01.html";
						break;
					}
					case 3:
					{
						
						if (qs.getInt(GUIDE_COUNT_VAR) > MAX_GUIDES)
						{
							qs.setCond(4);
							player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
							htmltext = "31524-07b.html";
						}
						else if (PAGE_COUNT <= MAX_PAGES)
						{
							spawnGuide(player, qs);
							player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
							htmltext = "31524-07.html";
						}
						else
						{
							htmltext = "31524-07a.html";
						}
						break;
					}
					case 4:
					{
						htmltext = "31524-07c.html";
						break;
					}
				}
				break;
			}
			case GHOST_OF_VON_HELLMANS_PAGE:
			{
				if (qs.isCond(3))
				{
					if (npc.getVariables().getBoolean(ARRIVED_VAR, false))
					{
						htmltext = "31525-02.html";
						startScriptTimer("DESPAWN", 3000, npc);
					}
					else
					{
						htmltext = "31525-01.html";
					}
				}
				break;
			}
			case BROKEN_BOOKSHELF:
			{
				switch (qs.getCond())
				{
					case 3:
					{
						htmltext = "31526-01.html";
						break;
					}
					case 4:
					{
						qs.setCond(5);
						player.Sounds.Add("AMDSOUND_ED_CHIMES");
						htmltext = "31526-10.html";
						break;
					}
					case 5:
					{
						htmltext = "31526-11.html";
						break;
					}
					case 6:
					{
						htmltext = "31526-15.html";
						break;
					}
				}
				break;
			}
			case AGRIPEL:
			{
				if (hasQuestItems(player, CROSS_OF_EINHASAD) && qs.isCond(6))
				{
					qs.set("AGRIPEL", "1");
					int dominic = qs.getInt("DOMINIC");
					int benedict = qs.getInt("BENEDICT");
					if ((qs.getInt("AGRIPEL") == 1) && (dominic == 1) && (benedict == 1))
					{
						htmltext = "31348-03.html";
						qs.setCond(7);
					}
					else if ((dominic == 1) || (benedict == 1))
					{
						htmltext = "31348-02.html";
					}
					else
					{
						htmltext = "31348-01.html";
					}
				}
				else if (qs.isCond(7))
				{
					htmltext = "31348-03.html";
				}
				break;
			}
			
			case BENEDICT:
			{
				if (hasQuestItems(player, CROSS_OF_EINHASAD) && qs.isCond(6))
				{
					qs.set("BENEDICT", "1");
					
					int agripel = qs.getInt("AGRIPEL");
					int dominic = qs.getInt("DOMINIC");
					if ((agripel == 1) && (dominic == 1) && (qs.getInt("BENEDICT") == 1))
					{
						htmltext = "31349-03.html";
						qs.setCond(7);
					}
					else if ((agripel == 1) || (dominic == 1))
					{
						htmltext = "31349-02.html";
					}
					else
					{
						htmltext = "31349-01.html";
					}
				}
				else if (qs.isCond(7))
				{
					htmltext = "31349-03.html";
				}
				break;
			}
			case DOMINIC:
			{
				if (hasQuestItems(player, CROSS_OF_EINHASAD) && qs.isCond(6))
				{
					qs.set("DOMINIC", "1");
					
					int agripel = qs.getInt("AGRIPEL");
					int benedict = qs.getInt("BENEDICT");
					if ((agripel == 1) && (qs.getInt("DOMINIC") == 1) && (benedict == 1))
					{
						htmltext = "31350-03.html";
						qs.setCond(7);
					}
					else if ((agripel == 1) || (benedict == 1))
					{
						htmltext = "31350-02.html";
					}
					else
					{
						htmltext = "31350-01.html";
					}
				}
				else if (qs.isCond(7))
				{
					htmltext = "31350-03.html";
				}
				break;
			}
			case INNOCENTIN:
			{
				if (qs.isCond(7) && hasQuestItems(player, CROSS_OF_EINHASAD))
				{
					htmltext = "31328-01.html";
				}
				else if (qs.isCompleted())
				{
					qs = player.getQuestState("Q00022_TragedyInVonHellmannForest");
					if (qs == null)
					{
						htmltext = "31328-06.html";
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onCreatureSee(Npc npc, Player creature)
	{
		if (true)
		{
			creature.Sounds.Add("HORROR_01");
		}
	}
	
	
	public override void onRouteFinished(Npc npc)
	{
		npc.getVariables().set(ARRIVED_VAR, true);
		startScriptTimer("DESPAWN", 15000, npc);
	}
	
	private void spawnGuide(Player player, QuestState qs)
	{
		Npc page = addSpawn(GHOST_OF_VON_HELLMANS_PAGE, PAGE_LOC, false, 0);
		page.setScriptValue(player.getObjectId());
		
		page.BeginRoute(PAGE_ROUTE_NAME,this);
		startScriptTimer("SAY_GUIDE", 500, page);
		startScriptTimer("DESPAWN", 1000 * 120, page);
		
		PAGE_COUNT++;
		qs.set(GUIDE_COUNT_VAR, qs.getInt(GUIDE_COUNT_VAR) + 1);
	}
	
	private void sayGuide(Npc npc)
	{
		Player owner = Scene.Estates.Find(npc.getScriptValue());
		if (owner != null)
		{
			NpcStringId message = NpcStringId.MY_MASTER_HAS_INSTRUCTED_ME_TO_BE_YOUR_GUIDE_S1;
			if (npc.getVariables().getBoolean(ARRIVED_VAR, false))
			{
				message = NpcStringId.PLEASE_CHECK_THIS_BOOKCASE_S1;
			}
			
			npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), message).addStringParameter(owner.getName()));
		}
		
		startScriptTimer("SAY_GUIDE", 9000, npc);
	}
}
