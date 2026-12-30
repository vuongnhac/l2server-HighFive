#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00036_MakeASewingKit : Quest
{
	
	private const int FERRIS = 30847;
	
	
	private const int ENCHANTED_IRON_GOLEM = 20566;
	
	
	private const int ARTISANS_FRAME = 1891;
	private const int ORIHARUKON = 1893;
	private const int SEWING_KIT = 7078;
	private const int ENCHANTED_IRON = 7163;
	
	
	private const int MIN_LEVEL = 60;
	private const int IRON_COUNT = 5;
	private const int COUNT = 10;
	
	public Q00036_MakeASewingKit()
	{
		Id=36;
		addStartNpc(FERRIS);
		addTalkId(FERRIS);
		addKillId(ENCHANTED_IRON_GOLEM);
		registerQuestItems(ENCHANTED_IRON);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = evt;
		switch (evt)
		{
			case "30847-03.htm":
			{
				qs.startQuest();
				break;
			}
			case "30847-06.html":
			{
				if (!qs.isCond(2))
				{
					return null;
				}
				
				if (getQuestItemsCount(player, ENCHANTED_IRON) < IRON_COUNT)
				{
					return getNoQuestMsg(player);
				}
				
				takeItems(player, ENCHANTED_IRON, -1);
				qs.setCond(3, true);
				break;
			}
			case "30847-09.html":
			{
				if (!qs.isCond(3))
				{
					return null;
				}
				
				if ((getQuestItemsCount(player, ARTISANS_FRAME) >= COUNT) && (getQuestItemsCount(player, ORIHARUKON) >= COUNT))
				{
					takeItems(player, ARTISANS_FRAME, 10);
					takeItems(player, ORIHARUKON, 10);
					giveItems(player, SEWING_KIT, 1);
					qs.exitQuest(false, true);
				}
				else
				{
					htmltext = "30847-10.html";
				}
				break;
			}
			default:
			{
				htmltext = null;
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
				htmltext = (player.getLevel() >= MIN_LEVEL) ? "30847-01.htm" : "30847-02.html";
				break;
			}
			case Phase.STARTED:
			{
				switch (qs.getCond())
				{
					case 1:
					{
						htmltext = "30847-04.html";
						break;
					}
					case 2:
					{
						htmltext = "30847-05.html";
						break;
					}
					case 3:
					{
						htmltext = ((getQuestItemsCount(player, ARTISANS_FRAME) >= COUNT) && (getQuestItemsCount(player, ORIHARUKON) >= COUNT)) ? "30847-07.html" : "30847-08.html";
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
		Player member = getRandomPartyMember(player, 1);
		if ((member == null) || !getRandomBoolean())
		{
			return;
		}
		
		giveItems(member, ENCHANTED_IRON, 1);
		if (getQuestItemsCount(member, ENCHANTED_IRON) >= IRON_COUNT)
		{
			getQuestState(member, false).setCond(2, true);
		}
		else
		{
			member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
