#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q10289_FadeToBlack : Quest
{
	
	private const int GREYMORE = 32757;
	
	
	private const int MARK_OF_SPLENDOR = 15527;
	private const int MARK_OF_DARKNESS = 15528;
	
	
	private const int ANAYS = 25701;
	
	
	private const int MIN_LEVEL = 82;
	private const int FIRST_CHOICE = 11;
	private const int DARKNESS_EXP = 55983;
	private const int DARKNESS_SP = 136500;
	
	
	private static readonly int[][] RECIPES =
	{
		
		new int[] { 15775, 420920 }, 
		new int[] { 15776, 420920 }, 
		new int[] { 15777, 420920 }, 
		new int[] { 15778, 0 }, 
		new int[] { 15779, 168360 }, 
		new int[] { 15780, 168360 }, 
		new int[] { 15781, 252540 }, 
		new int[] { 15782, 357780 }, 
		new int[] { 15783, 357780 }, 
		new int[] { 15784, 505100 }, 
		new int[] { 15785, 505100 }, 
		new int[] { 15786, 505100 }, 
		new int[] { 15787, 505100 }, 
		new int[] { 15788, 505100 }, 
		new int[] { 15789, 505100 }, 
		new int[] { 15790, 496680 }, 
		new int[] { 15791, 496680 }, 
		new int[] { 15812, 563860 }, 
		new int[] { 15813, 509040 }, 
		new int[] { 15814, 454240 } 
		
	};
	
	public Q10289_FadeToBlack()
	{
		Id=10289;
		addStartNpc(GREYMORE);
		addTalkId(GREYMORE);
		addKillId(ANAYS);
		registerQuestItems(MARK_OF_SPLENDOR, MARK_OF_DARKNESS);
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
			case "32757-02.htm":
			{
				return (qs.isCreated() && canStart(player)) ? evt : null;
			}
			case "32757-03.htm":
			{
				if (!qs.isCreated() || !canStart(player))
				{
					return null;
				}
				
				qs.startQuest();
				return evt;
			}
			case "32757-06.html":
			{
				
				if (qs.isCond(3) && hasQuestItems(player, MARK_OF_SPLENDOR))
				{
					return "32757-08.html";
				}
				
				if (qs.isCond(2) && hasQuestItems(player, MARK_OF_DARKNESS))
				{
					return "32757-07.html";
				}
				
				return qs.isStarted() ? evt : null;
			}
		}
		
		if (!qs.isCond(3) || !hasQuestItems(player, MARK_OF_SPLENDOR) || !StringUtil.isNumeric(evt))
		{
			return null;
		}
		
		int choice = int.Parse(evt) - FIRST_CHOICE;
		if ((choice < 0) || (choice >= RECIPES.Length))
		{
			return null;
		}
		
		int[] recipe = RECIPES[choice];
		rewardItems(player, recipe[0], 1);
		if (recipe[1] > 0)
		{
			giveAdena(player, recipe[1], true);
		}
		
		
		long marksOfDarkness = getQuestItemsCount(player, MARK_OF_DARKNESS);
		if (marksOfDarkness > 0)
		{
			addExpAndSp(player, DARKNESS_EXP * marksOfDarkness, DARKNESS_SP * (int) marksOfDarkness);
		}
		
		qs.exitQuest(false, true);
		return "32757-09.html";
	}
	
	
	public override void onKill(Npc anays, Player killer, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(killer, -1, 3, anays);
		if (qs == null)
		{
			return;
		}
		
		Party party = qs.getPlayer().getParty();
		if (party == null)
		{
			
			rewardPlayer(qs, true);
			return;
		}
		
		
		int lucky = getRandom(party.getMemberCount());
		int index = 0;
		foreach (Player member in party.getMembers())
		{
			rewardPlayer(getQuestState(member, false), index == lucky);
			index++;
		}
	}
	
	
	public override bool checkPartyMember(QuestState qs, Npc npc)
	{
		return qs.getCond() < 3;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			htmltext = canStart(player) ? "32757-01.htm" : "32757-00.htm";
		}
		else if (qs.isStarted())
		{
			switch (qs.getCond())
			{
				case 1:
				{
					htmltext = "32757-04.html";
					break;
				}
				case 2:
				case 3:
				{
					htmltext = "32757-05.html";
					break;
				}
			}
		}
		else
		{
			htmltext = "32757-10.html";
		}
		
		return htmltext;
	}
	
	private void rewardPlayer(QuestState qs, bool isLucky)
	{
		if ((qs != null) && qs.isCond(1))
		{
			giveItems(qs.getPlayer(), isLucky ? MARK_OF_SPLENDOR : MARK_OF_DARKNESS, 1);
			qs.setCond(isLucky ? 3 : 2, true);
		}
	}
	
	private static bool canStart(Player player)
	{
		QuestState previous = player.getQuestState("Q10288_SecretMission");
		return (player.getLevel() >= MIN_LEVEL) && (previous != null) && previous.isCompleted();
	}
}
