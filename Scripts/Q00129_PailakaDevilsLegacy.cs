#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00129_PailakaDevilsLegacy : Quest
{
	
	private const int KAMS = 18629; 
	private const int ALKASO = 18631; 
	private const int LEMATAN = 18633; 
	private const int SURVIVOR = 32498; 
	private const int SUPPORTER = 32501; 
	private const int ADVENTURER1 = 32508; 
	private const int ADVENTURER2 = 32511; 
	
	
	private const int SWORD = 13042; 
	private const int ENH_SWORD1 = 13043; 
	private const int ENH_SWORD2 = 13044; 
	private const int SCROLL_1 = 13046; 
	private const int SCROLL_2 = 13047; 
	private const int SHIELD = 13032; 
	private const int HEALING_POTION = 13033; 
	private const int ANTIDOTE_POTION = 13048; 
	private const int DIVINE_POTION = 13049; 
	private const int DEFENCE_POTION = 13059; 
	private const int PAILAKA_KEY = 13150; 
	private const int BRACELET = 13295; 
	private const int ESCAPE = 736; 
	
	
	private static readonly SkillHolder VITALITY_REPLENISHING = new SkillHolder(5774, 2); 
	
	private const int MIN_LEVEL = 61;
	private const int MAX_LEVEL = 67;
	private const int EXIT_TIME = 5;
	
	public Q00129_PailakaDevilsLegacy()
	{
		Id=129;
		addStartNpc(SURVIVOR);
		addFirstTalkId(SURVIVOR, SUPPORTER, ADVENTURER1, ADVENTURER2);
		addTalkId(SURVIVOR, SUPPORTER, ADVENTURER1, ADVENTURER2);
		addKillId(KAMS, ALKASO, LEMATAN);
		registerQuestItems(SWORD, ENH_SWORD1, ENH_SWORD2, SCROLL_1, SCROLL_2, SHIELD, HEALING_POTION, ANTIDOTE_POTION, DIVINE_POTION, DEFENCE_POTION, PAILAKA_KEY);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		string htmltext = null;
		if (qs == null)
		{
			return getNoQuestMsg(player);
		}
		
		switch (evt)
		{
			case "32498-02.htm":
			case "32498-03.htm":
			case "32498-04.htm":
			{
				htmltext = evt;
				break;
			}
			case "32498-05.htm":
			{
				if (!qs.isStarted())
				{
					htmltext = evt;
					qs.startQuest();
				}
				break;
			}
			case "32501-02.htm":
			case "32501-04.htm":
			{
				htmltext = evt;
				break;
			}
			case "32501-03.htm":
			{
				if (qs.isCond(2))
				{
					giveItems(player, SWORD, 1);
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onFirstTalk(Npc npc, Player player)
	{
		int npcId = npc.getId();
		QuestState qs = getQuestState(player, false);
		if ((npcId != ADVENTURER2) || (qs == null) || !qs.isCompleted())
		{
			return npcId + ".htm";
		}
		
		return "32511-03.htm";
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (npc.getId())
		{
			case SURVIVOR:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						int level = player.getLevel();
						if (level < MIN_LEVEL)
						{
							htmltext = "32498-11.htm";
						}
						else if (level > MAX_LEVEL)
						{
							htmltext = "32498-12.htm";
						}
						else
						{
							htmltext = "32498-01.htm";
						}
						break;
					}
					case Phase.STARTED:
					{
						htmltext = qs.getCond() > 1 ? "32498-08.htm" : "32498-06.htm";
						break;
					}
					case Phase.COMPLETED:
					{
						htmltext = "32498-10.htm";
						break;
					}
					default:
					{
						htmltext = "32498-01.htm";
						break;
					}
				}
				break;
			}
			case SUPPORTER:
			{
				htmltext = qs.getCond() > 2 ? "32501-04.htm" : "32501-01.htm";
				break;
			}
			case ADVENTURER1:
			{
				if (player.hasSummon())
				{
					htmltext = "32508-07.htm";
				}
				else if (hasQuestItems(player, SWORD))
				{
					if (hasQuestItems(player, SCROLL_1))
					{
						takeItems(player, SWORD, -1);
						takeItems(player, SCROLL_1, -1);
						giveItems(player, ENH_SWORD1, 1);
						htmltext = "32508-03.htm";
					}
					else
					{
						htmltext = "32508-02.htm";
					}
				}
				else if (hasQuestItems(player, ENH_SWORD1))
				{
					if (hasQuestItems(player, SCROLL_2))
					{
						takeItems(player, ENH_SWORD1, -1);
						takeItems(player, SCROLL_2, -1);
						giveItems(player, ENH_SWORD2, 1);
						htmltext = "32508-05.htm";
						break;
					}
					
					htmltext = "32508-04.htm";
				}
				else if (hasQuestItems(player, ENH_SWORD2))
				{
					htmltext = "32508-06.htm";
				}
				else
				{
					htmltext = "32508-00.htm";
				}
				break;
			}
			case ADVENTURER2:
			{
				if (player.hasSummon())
				{
					htmltext = "32511-02.htm";
				}
				else if (qs.isCond(4))
				{
					Instance inst = npc.getInstanceWorld();
					qs.exitQuest(false, true);
					if (inst == null) return null; inst.setDuration(EXIT_TIME);
					if (inst.containsPlayer(player))
					{
						npc.setTarget(player);
						npc.doCast(VITALITY_REPLENISHING.getSkill());
						addExpAndSp(player, 10800000, 950000);
						rewardItems(player, BRACELET, 1);
						giveItems(player, ESCAPE, 1);
					}
					else
					{
						htmltext = "32511-01.htm";
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isStarted())
		{
			return;
		}
		
		switch (npc.getId())
		{
			case KAMS:
			{
				if (hasQuestItems(player, SWORD))
				{
					giveItems(player, SCROLL_1, 1);
					player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
				}
				break;
			}
			case ALKASO:
			{
				if (hasQuestItems(player, ENH_SWORD1))
				{
					giveItems(player, SCROLL_2, 1);
					player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
				}
				break;
			}
			case LEMATAN:
			{
				if (qs.isCond(3))
				{
					qs.setCond(4, true);
				}
				break;
			}
		}
	}
}
