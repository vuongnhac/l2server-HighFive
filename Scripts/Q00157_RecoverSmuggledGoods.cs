#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00157_RecoverSmuggledGoods : Quest
{
	
	private const int WILFORD = 30005;
	
	
	private const int GIANT_TOAD = 20121;
	
	
	private const int BUCKLER = 20;
	private const int ADAMANTITE_ORE = 1024;
	
	
	private const int MIN_LEVEL = 5;
	
	public Q00157_RecoverSmuggledGoods()
	{
		Id=157;
		addStartNpc(WILFORD);
		addTalkId(WILFORD);
		addKillId(GIANT_TOAD);
		registerQuestItems(ADAMANTITE_ORE);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("wilph_q0308_05.htm"))
		{
			qs.startQuest();
			return evt;
		}
		
		return evt.Equals("wilph_q0308_04.htm") ? evt : null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				htmltext = player.getLevel() >= MIN_LEVEL ? "wilph_q0308_03.htm" : "wilph_q0308_02.htm";
				break;
			}
			case Phase.STARTED:
			{
				if (qs.isCond(2) && (getQuestItemsCount(player, ADAMANTITE_ORE) >= 20))
				{
					giveItems(player, BUCKLER, 1);
					qs.exitQuest(false, true);
					htmltext = "wilph_q0308_07.html";
				}
				else
				{
					htmltext = "wilph_q0308_06.html";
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
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs != null) && qs.isCond(1) && (getRandom(10) < 4) && (getQuestItemsCount(killer, ADAMANTITE_ORE) < 20))
		{
			giveItems(killer, ADAMANTITE_ORE, 1);
			if (getQuestItemsCount(killer, ADAMANTITE_ORE) >= 20)
			{
				qs.setCond(2, true);
			}
			else
			{
				killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			}
		}
	}
}
