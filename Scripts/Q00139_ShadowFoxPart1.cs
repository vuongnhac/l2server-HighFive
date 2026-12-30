#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00139_ShadowFoxPart1 : Quest
{
	
	private const int MIA = 30896;
	
	
	private static readonly int[] MOBS =
	{
		20784, 
		20785, 
		21639, 
		21640, 
	};
	
	
	private const int FRAGMENT = 10345;
	private const int CHEST = 10346;
	
	
	private const int MIN_LEVEL = 37;
	private const int MAX_REWARD_LEVEL = 42;
	private const int DROP_CHANCE = 68;
	
	public Q00139_ShadowFoxPart1()
	{
		Id=139;
		addStartNpc(MIA);
		addTalkId(MIA);
		addKillId(MOBS);
		registerQuestItems(FRAGMENT, CHEST);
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
			case "30896-06.html":
			case "30896-07.html":
			case "30896-08.html":
			case "30896-09.html":
			case "30896-10.html":
			case "30896-12.html":
			case "30896-18.html":
			{
				htmltext = evt;
				break;
			}
			case "30896-02.htm":
			{
				htmltext = (player.getLevel() < MIN_LEVEL) ? "30896-03.htm" : evt;
				break;
			}
			case "30896-04.htm":
			{
				QuestState qst = player.getQuestState("Q00138_TempleChampionPart2");
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL) && (qst != null) && qst.isCompleted())
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "30896-11.html":
			{
				if (qs.isCond(1))
				{
					qs.set("talk", "1");
					htmltext = evt;
				}
				break;
			}
			case "30896-13.html":
			{
				if (qs.isCond(1))
				{
					qs.setCond(2, true);
					qs.unset("talk");
					htmltext = evt;
				}
				break;
			}
			case "30896-17.html":
			{
				if (qs.isCond(2) && (getQuestItemsCount(player, FRAGMENT) >= 10) && hasQuestItems(player, CHEST))
				{
					if (getRandom(20) < 2)
					{
						takeItems(player, FRAGMENT, 10);
						takeItems(player, CHEST, 1);
						htmltext = "30896-16.html";
						break;
					}
					
					takeItems(player, FRAGMENT, -1);
					takeItems(player, CHEST, -1);
					qs.set("talk", "1");
					htmltext = evt;
				}
				break;
			}
			case "30896-19.html":
			{
				if (qs.isCond(2) && qs.isSet("talk"))
				{
					giveAdena(player, 14050, true);
					if (player.getLevel() <= MAX_REWARD_LEVEL)
					{
						addExpAndSp(player, 30000, 2000);
					}
					
					qs.exitQuest(false, true);
					htmltext = evt;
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
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				QuestState qst = player.getQuestState("Q00138_TempleChampionPart2");
				htmltext = ((qst != null) && qst.isCompleted()) ? "30896-01.htm" : "30896-00.html";
				break;
			}
			case Phase.STARTED:
			{
				switch (qs.getCond())
				{
					case 1:
					{
						htmltext = qs.isSet("talk") ? "30896-11.html" : "30896-05.html";
						break;
					}
					case 2:
					{
						htmltext = qs.isSet("talk") ? "30896-18.html" : ((getQuestItemsCount(player, FRAGMENT) >= 10) && (getQuestItemsCount(player, CHEST) >= 1)) ? "30896-15.html" : "30896-14.html";
						break;
					}
				}
				break;
			}
			case Phase.COMPLETED:
			{
				htmltext = getAlreadyCompletedMsg(player);
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		Player member = getRandomPartyMember(player, 2);
		if (member == null)
		{
			return;
		}
		
		if (!getQuestState(member, false).isSet("talk") && (getRandom(100) < DROP_CHANCE))
		{
			giveItems(member, (getRandom(11) == 0) ? CHEST : FRAGMENT, 1);
			member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
