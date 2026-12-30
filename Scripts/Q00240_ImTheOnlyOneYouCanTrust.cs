#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00240_ImTheOnlyOneYouCanTrust : Quest
{
	
	private const int KINTAIJIN = 32640;
	
	
	private static readonly Dictionary<int,int> MOBS = new();
	static Q00240_ImTheOnlyOneYouCanTrust()
 {
		MOBS.Add(22617, 804);
		MOBS.Add(22618, 804);
		MOBS.Add(22619, 804);
		MOBS.Add(22620, 830);
		MOBS.Add(22621, 785);
		MOBS.Add(22622, 170);
		MOBS.Add(22623, 776);
		MOBS.Add(22624, 785);
		MOBS.Add(22625, 845);
		MOBS.Add(22626, 170);
		MOBS.Add(22627, 806);
		MOBS.Add(22628, 806);
		MOBS.Add(22629, 806);
		MOBS.Add(22630, 796);
		MOBS.Add(22631, 98);
		MOBS.Add(22632, 899);
		MOBS.Add(22633, 796);
	}
	
	
	private const int STAKATO_FANG = 14879;
	
	
	private const int FANG_COUNT = 25;
	private const int MIN_LEVEL = 81;
	
	public Q00240_ImTheOnlyOneYouCanTrust()
	{
		Id=240;
		addStartNpc(KINTAIJIN);
		addTalkId(KINTAIJIN);
		addKillId(MOBS.Keys.ToArray());
		registerQuestItems(STAKATO_FANG);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		switch (evt)
		{
			case "kintaijin_q0240_09.htm":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL))
				{
					qs.startQuest();
					return evt;
				}
				break;
			}
			case "kintaijin_q0240_08.htm":
			case "kintaijin_q0240_04.htm":
			case "kintaijin_q0240_05.html":
			case "kintaijin_q0240_06.html":
			case "kintaijin_q0240_07.html":
			{
				return evt;
			}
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
				htmltext = (player.getLevel() >= MIN_LEVEL) ? "kintaijin_q0240_01.htm" : "kintaijin_q0240_02.htm";
				break;
			}
			case Phase.STARTED:
			{
				if (qs.isCond(1))
				{
					htmltext = hasQuestItems(player, STAKATO_FANG) ? "kintaijin_q0240_11.html" : "kintaijin_q0240_10.html";
				}
				else if (qs.isCond(2) && (getQuestItemsCount(player, STAKATO_FANG) >= FANG_COUNT))
				{
					giveAdena(player, 147200, true);
					takeItems(player, STAKATO_FANG, -1);
					addExpAndSp(player, 589542, 36800);
					qs.exitQuest(false, true);
					htmltext = "kintaijin_q0240_12.html";
				}
				break;
			}
			case Phase.COMPLETED:
			{
				htmltext = "kintaijin_q0240_03.html";
				break;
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
		
		if (getRandom(1000) >= MOBS[npc.getId()])
		{
			return;
		}
		
		giveItems(partyMember, STAKATO_FANG, 1);
		if (getQuestItemsCount(partyMember, STAKATO_FANG) >= FANG_COUNT)
		{
			getQuestState(partyMember, false).setCond(2, true);
		}
		else
		{
			partyMember.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
