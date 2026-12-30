#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00320_BonesTellTheFuture : Quest
{
	
	private const int TETRACH_KAITAR = 30359;
	
	
	private const int BONE_FRAGMENT = 809;
	
	
	private const int MIN_LEVEL = 10;
	private const int REQUIRED_BONE_COUNT = 10;
	private const double DROP_CHANCE = 0.18;
	
	
	private static readonly int[] MONSTERS =
	{
		20517, 
		20518, 
	};
	
	public Q00320_BonesTellTheFuture()
	{
		Id=320;
		addStartNpc(TETRACH_KAITAR);
		addTalkId(TETRACH_KAITAR);
		addKillId(MONSTERS);
		registerQuestItems(BONE_FRAGMENT);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCreated() || !evt.Equals("tetrarch_kaitar_q0320_04.htm"))
		{
			return null;
		}
		
		qs.startQuest();
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			htmltext = (player.getRace() == Race.DARK_ELF) ? (player.getLevel() >= MIN_LEVEL) ? "tetrarch_kaitar_q0320_03.htm" : "tetrarch_kaitar_q0320_02.htm" : "tetrarch_kaitar_q0320_00.htm";
		}
		else if (qs.isStarted())
		{
			if (getQuestItemsCount(player, BONE_FRAGMENT) >= REQUIRED_BONE_COUNT)
			{
				giveAdena(player, 8470, true);
				qs.exitQuest(true, true);
				htmltext = "tetrarch_kaitar_q0320_06.html";
			}
			else
			{
				htmltext = "tetrarch_kaitar_q0320_05.html";
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(killer, 1, 3, npc);
		if ((qs != null) && giveItemRandomly(qs.getPlayer(), npc, BONE_FRAGMENT, 1, REQUIRED_BONE_COUNT, DROP_CHANCE, true))
		{
			qs.setCond(2);
		}
	}
}
