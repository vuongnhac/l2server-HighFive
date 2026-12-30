#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00310_OnlyWhatRemains : Quest
{
	
	private const int KINTAIJIN = 32640;
	
	
	private const int GROW_ACCELERATOR = 14832;
	private const int MULTI_COLORED_JEWEL = 14835;
	private const int DIRTY_BEAD = 14880;
	
	
	private const int MIN_LEVEL = 81;
	private const int REQUIRED_BEAD_COUNT = 500;
	
	
	private static readonly Dictionary<int,int> MOBS = new();
	static Q00310_OnlyWhatRemains()
 {
		MOBS.Add(22617, 646);
		MOBS.Add(22618, 646);
		MOBS.Add(22619, 646);
		MOBS.Add(22620, 666);
		MOBS.Add(22621, 630);
		MOBS.Add(22622, 940);
		MOBS.Add(22623, 622);
		MOBS.Add(22624, 630);
		MOBS.Add(22625, 678);
		MOBS.Add(22626, 940);
		MOBS.Add(22627, 646);
		MOBS.Add(22628, 646);
		MOBS.Add(22629, 646);
		MOBS.Add(22630, 638);
		MOBS.Add(22631, 880);
		MOBS.Add(22632, 722);
		MOBS.Add(22633, 638);
	}
	
	public Q00310_OnlyWhatRemains()
	{
		Id=310;
		addStartNpc(KINTAIJIN);
		addTalkId(KINTAIJIN);
		addKillId(MOBS.Keys.ToArray());
		registerQuestItems(DIRTY_BEAD);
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
			case "kintaijin_q0310_04.htm":
			case "kintaijin_q0310_05.htm":
			case "kintaijin_q0310_06.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL) || !hasCompletedPreviousQuest(player))
				{
					return null;
				}
				
				if (evt.Equals("kintaijin_q0310_06.htm"))
				{
					qs.startQuest();
				}
				break;
			}
			case "kintaijin_q0310_13.html":
			{
				qs.exitQuest(true, true);
				break;
			}
			case "kintaijin_q0310_12.html":
			case "kintaijin_q0310_11.html":
			case "kintaijin_q0310_11a.html":
			{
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
		if (qs.isCreated())
		{
			htmltext = ((player.getLevel() >= MIN_LEVEL) && hasCompletedPreviousQuest(player)) ? "kintaijin_q0310_01.htm" : "kintaijin_q0310_02.htm";
		}
		else if (qs.isStarted())
		{
			long beadCount = getQuestItemsCount(player, DIRTY_BEAD);
			if (beadCount < 1)
			{
				htmltext = "kintaijin_q0310_07.html";
			}
			else if (beadCount < REQUIRED_BEAD_COUNT)
			{
				htmltext = "kintaijin_q0310_08.html";
			}
			else
			{
				takeItems(player, DIRTY_BEAD, REQUIRED_BEAD_COUNT);
				giveItems(player, GROW_ACCELERATOR, 1);
				giveItems(player, MULTI_COLORED_JEWEL, getRandom(1, 3));
				htmltext = "kintaijin_q0310_09.html";
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		Player partyMember = getRandomPartyMember(player, 1);
		if (partyMember == null)
		{
			return;
		}
		
		if (getRandom(1000) < MOBS[npc.getId()])
		{
			giveItems(partyMember, DIRTY_BEAD, 1);
			partyMember.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
	
	private static bool hasCompletedPreviousQuest(Player player)
	{
		QuestState qs = player.getQuestState("Q00240_ImTheOnlyOneYouCanTrust");
		return (qs != null) && qs.isCompleted();
	}
}
