#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00146_TheZeroHour : Quest
{
	
	private const int KAHMAN = 31554;
	private const int QUEEN_SHYEED = 25671;
	
	
	private const int KAHMANS_SUPPLY_BOX = 14849;
	private const int FANG = 14859;
	
	public Q00146_TheZeroHour()
	{
		Id=146;
		addStartNpc(KAHMAN);
		addTalkId(KAHMAN);
		addKillId(QUEEN_SHYEED);
		registerQuestItems(FANG);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return getNoQuestMsg(player);
		}
		
		string htmltext = null;
		if (evt.equalsIgnoreCase("31554-03.htm"))
		{
			QuestState prev = player.getQuestState("Q00109_InSearchOfTheNest");
			if (qs.isCreated() && (player.getLevel() >= 81) && (prev != null) && prev.isCompleted())
			{
				qs.startQuest();
				htmltext = evt;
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
				if (player.getLevel() < 81)
				{
					htmltext = "31554-02.htm";
				}
				else
				{
					QuestState prev = player.getQuestState("Q00109_InSearchOfTheNest");
					if ((prev != null) && prev.isCompleted())
					{
						htmltext = "31554-01a.htm";
					}
					else
					{
						htmltext = "31554-04.html";
					}
				}
				break;
			}
			case Phase.STARTED:
			{
				if (qs.isCond(1))
				{
					htmltext = "31554-06.html";
				}
				else
				{
					giveItems(player, KAHMANS_SUPPLY_BOX, 1);
					addExpAndSp(player, 154616, 12500);
					qs.exitQuest(false, true);
					htmltext = "31554-05.html";
				}
				break;
			}
			case Phase.COMPLETED:
			{
				htmltext = "31554-01b.htm";
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public int getNpcStringId()
	{
		return 640;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		Player partyMember = getRandomPartyMember(killer, 1);
		if ((partyMember != null) && !hasQuestItems(partyMember, FANG))
		{
			giveItems(partyMember, FANG, 1);
			getQuestState(partyMember, false).setCond(2, true);
		}
	}
}
