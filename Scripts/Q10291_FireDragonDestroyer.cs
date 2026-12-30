#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q10291_FireDragonDestroyer : Quest
{
	
	private const int KLEIN = 31540;
	
	
	private const int VALAKAS = 29028;
	
	
	private const int FLOATING_STONE = 7267;
	private const int POOR_NECKLACE = 15524;
	private const int VALOR_NECKLACE = 15525;
	
	private const int VALAKAS_SLAYER_CIRCLET = 8567;
	
	
	private const int MIN_LEVEL = 83;
	
	public Q10291_FireDragonDestroyer()
	{
		Id=10291;
		addStartNpc(KLEIN);
		addTalkId(KLEIN);
		addKillId(VALAKAS);
		registerQuestItems(POOR_NECKLACE, VALOR_NECKLACE);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		
		
		if ((qs == null) || !qs.isCreated() || (player.getLevel() < MIN_LEVEL) || !hasQuestItems(player, FLOATING_STONE))
		{
			return null;
		}
		
		switch (evt)
		{
			case "31540-03.html":
			case "31540-04.htm":
			{
				return evt;
			}
			case "31540-05.htm":
			{
				qs.startQuest();
				giveItems(player, POOR_NECKLACE, 1);
				return evt;
			}
		}
		
		return null;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		
		Party party = player.getParty();
		if ((party == null) || !party.isInCommandChannel())
		{
			return;
		}
		
		party.getCommandChannel().forEachMember(member =>
		{
			if(member.getInstanceId()==npc.getInstanceId())rewardMember(member, npc);
			return true;
		});
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				if (player.getLevel() < MIN_LEVEL)
				{
					htmltext = "31540-00.htm";
				}
				else
				{
					htmltext = hasQuestItems(player, FLOATING_STONE) ? "31540-02.htm" : "31540-01.htm";
				}
				break;
			}
			case Phase.STARTED:
			{
				if (qs.isCond(1))
				{
					if (hasQuestItems(player, POOR_NECKLACE))
					{
						htmltext = "31540-06.html";
					}
					else
					{
						giveItems(player, POOR_NECKLACE, 1);
						htmltext = "31540-07.html";
					}
				}
				else if (qs.isCond(2) && hasQuestItems(player, VALOR_NECKLACE))
				{
					htmltext = "31540-08.html";
					giveAdena(player, 126549, true);
					addExpAndSp(player, 717291, 77397);
					giveItems(player, VALAKAS_SLAYER_CIRCLET, 1);
					qs.exitQuest(false, true);
				}
				break;
			}
			case Phase.COMPLETED:
			{
				htmltext = "31540-09.html";
				break;
			}
		}
		
		return htmltext;
	}
	
	private void rewardMember(Player member, Npc npc)
	{
		QuestState qs = getQuestState(member, false);
		if ((qs == null) || !qs.isCond(1) || !hasQuestItems(member, POOR_NECKLACE))
		{
			return;
		}
		
		if (!LocationUtil.checkIfInRange(8000, npc, member, false))
		{
			return;
		}
		
		takeItems(member, POOR_NECKLACE, -1);
		giveItems(member, VALOR_NECKLACE, 1);
		qs.setCond(2, true);
	}
}
