#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00164_BloodFiend : Quest
{
	
	private const int CREAMEES = 30149;
	
	
	private const int KIRUNAK = 27021;
	
	
	private const int KIRUNAK_SKULL = 1044;
	
	
	private const int MIN_LEVEL = 21;
	
	public Q00164_BloodFiend()
	{
		Id=164;
		addStartNpc(CREAMEES);
		addTalkId(CREAMEES);
		addKillId(KIRUNAK);
		registerQuestItems(KIRUNAK_SKULL);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs != null) && evt.Equals("cel_q0318_04.htm"))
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
				htmltext = (player.getRace() != Race.DARK_ELF) ? player.getLevel() >= MIN_LEVEL ? "cel_q0318_03.htm" : "cel_q0318_02.htm" : "cel_q0318_00.htm";
				break;
			}
			case Phase.STARTED:
			{
				if (qs.isCond(2) && hasQuestItems(player, KIRUNAK_SKULL))
				{
					giveAdena(player, 42130, true);
					addExpAndSp(player, 35637, 1854);
					qs.exitQuest(false, true);
					htmltext = "cel_q0318_06.html";
				}
				else
				{
					htmltext = "cel_q0318_05.html";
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
		if ((qs != null) && qs.isCond(1))
		{
			npc.broadcastPacket(new NpcSay(npc, ChatType.GENERAL, NpcStringId.I_HAVE_FULFILLED_MY_CONTRACT_WITH_TRADER_CREAMEES));
			giveItems(killer, KIRUNAK_SKULL, 1);
			qs.setCond(2, true);
		}
	}
}
