#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00170_DangerousSeduction : Quest
{
	
	private const int VELLIOR = 30305;
	
	
	private const int MERKENIS = 27022;
	
	
	private const int NIGHTMARE_CRYSTAL = 1046;
	
	
	private const int MIN_LEVEL = 21;
	
	public Q00170_DangerousSeduction()
	{
		Id=170;
		addStartNpc(VELLIOR);
		addTalkId(VELLIOR);
		addKillId(MERKENIS);
		
		registerQuestItems(NIGHTMARE_CRYSTAL);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.equalsIgnoreCase("tetrarch_vellior_q0327_04.htm"))
		{
			qs.startQuest();
			return evt;
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				htmltext = (player.getRace() == Race.DARK_ELF) ? (player.getLevel() >= MIN_LEVEL) ? "tetrarch_vellior_q0327_03.htm" : "tetrarch_vellior_q0327_02.htm" : "tetrarch_vellior_q0327_00.htm";
				break;
			}
			case Phase.STARTED:
			{
				if (qs.isCond(1))
				{
					htmltext = "tetrarch_vellior_q0327_05.html";
				}
				else if (hasQuestItems(player, NIGHTMARE_CRYSTAL))
				{
					giveAdena(player, 102680, true);
					addExpAndSp(player, 38607, 4018);
					qs.exitQuest(false, true);
					htmltext = "tetrarch_vellior_q0327_06.html";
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
		QuestState qs = getQuestState(player, false);
		if ((qs != null) && qs.isCond(1))
		{
			qs.setCond(2, true);
			giveItems(player, NIGHTMARE_CRYSTAL, 1);
			npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NpcStringId.SEND_MY_SOUL_TO_LICH_KING_ICARUS));
		}
	}
}
