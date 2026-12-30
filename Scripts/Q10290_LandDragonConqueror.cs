#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q10290_LandDragonConqueror : Quest
{
	
	private const int THEODRIC = 30755;
	
	
	private const int ANTHARAS = 29068;
	
	
	private const int PORTAL_STONE = 3865;
	private const int SHABBY_NECKLACE = 15522;
	private const int MIRACLE_NECKLACE = 15523;
	
	
	private const int ANTHARAS_SLAYER_CIRCLET = 8568;
	
	
	private const int MIN_LEVEL = 83;
	
	public Q10290_LandDragonConqueror()
	{
		Id=10290;
		addStartNpc(THEODRIC);
		addTalkId(THEODRIC);
		addKillId(ANTHARAS);
		registerQuestItems(MIRACLE_NECKLACE, SHABBY_NECKLACE);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		
		
		if ((qs == null) || !qs.isCreated() || (player.getLevel() < MIN_LEVEL) || !hasQuestItems(player, PORTAL_STONE))
		{
			return null;
		}
		
		switch (evt)
		{
			case "30755-03.html":
			case "30755-04.htm":
			{
				return evt;
			}
			case "30755-05.htm":
			{
				qs.startQuest();
				giveItems(player, SHABBY_NECKLACE, 1);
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
					htmltext = "30755-00.htm";
				}
				else
				{
					htmltext = hasQuestItems(player, PORTAL_STONE) ? "30755-02.htm" : "30755-01.htm";
				}
				break;
			}
			case Phase.STARTED:
			{
				if (qs.isCond(1))
				{
					if (hasQuestItems(player, SHABBY_NECKLACE))
					{
						htmltext = "30755-06.html";
					}
					else
					{
						giveItems(player, SHABBY_NECKLACE, 1);
						htmltext = "30755-07.html";
					}
				}
				else if (qs.isCond(2) && hasQuestItems(player, MIRACLE_NECKLACE))
				{
					htmltext = "30755-08.html";
					giveAdena(player, 131236, true);
					addExpAndSp(player, 702557, 76334);
					giveItems(player, ANTHARAS_SLAYER_CIRCLET, 1);
					qs.exitQuest(false, true);
				}
				break;
			}
			case Phase.COMPLETED:
			{
				htmltext = "30755-09.html";
				break;
			}
		}
		
		return htmltext;
	}
	
	private void rewardMember(Player member, Npc npc)
	{
		QuestState qs = getQuestState(member, false);
		if ((qs == null) || !qs.isCond(1) || !hasQuestItems(member, SHABBY_NECKLACE))
		{
			return;
		}
		
		if (!LocationUtil.checkIfInRange(8000, npc, member, false))
		{
			return;
		}
		
		takeItems(member, SHABBY_NECKLACE, -1);
		giveItems(member, MIRACLE_NECKLACE, 1);
		qs.setCond(2, true);
	}
}
