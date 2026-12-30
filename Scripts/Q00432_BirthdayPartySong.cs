#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00432_BirthdayPartySong : Quest
{
	
	private const int OCTAVIA = 31043;
	
	
	private const int GOLEM = 21103;
	
	
	private const int RED_CRYSTAL = 7541;
	
	
	private const int ECHO_CRYSTAL = 7061;
	
	public Q00432_BirthdayPartySong()
	{
		Id=432;
		addStartNpc(OCTAVIA);
		addTalkId(OCTAVIA);
		addKillId(GOLEM);
		registerQuestItems(RED_CRYSTAL);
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
			case "31043-02.htm":
			{
				qs.startQuest();
				break;
			}
			case "31043-05.html":
			{
				if (getQuestItemsCount(player, RED_CRYSTAL) < 50)
				{
					return "31043-06.html";
				}
				
				giveItems(player, ECHO_CRYSTAL, 25);
				qs.exitQuest(true, true);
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
				htmltext = (player.getLevel() >= 31) ? "31043-01.htm" : "31043-00.htm";
				break;
			}
			case Phase.STARTED:
			{
				htmltext = qs.isCond(1) ? "31043-03.html" : "31043-04.html";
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
		
		giveItems(member, RED_CRYSTAL, 1);
		if (getQuestItemsCount(member, RED_CRYSTAL) >= 50)
		{
			getQuestState(member, false).setCond(2, true);
		}
		else
		{
			member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
