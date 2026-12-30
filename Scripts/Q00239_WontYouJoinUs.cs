#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00239_WontYouJoinUs : Quest
{
	
	private const int ATHENIA = 32643;
	
	
	private const int WASTE_LANDFILL_MACHINE = 18805;
	private const int SUPPRESSOR = 22656;
	private const int EXTERMINATOR = 22657;
	
	
	private const int SUPPORT_CERTIFICATE = 14866;
	private const int DESTROYED_MACHINE_PIECE = 14869;
	private const int ENCHANTED_GOLEM_FRAGMENT = 14870;
	
	
	private const int ENCHANTED_GOLEM_FRAGMENT_NEEDED = 20;
	private const int DESTROYED_MACHINE_PIECE_NEEDED = 10;
	private const int MIN_LEVEL = 82;
	
	public Q00239_WontYouJoinUs()
	{
		Id=239;
		addStartNpc(ATHENIA);
		addTalkId(ATHENIA);
		addKillId(WASTE_LANDFILL_MACHINE, SUPPRESSOR, EXTERMINATOR);
		registerQuestItems(DESTROYED_MACHINE_PIECE, ENCHANTED_GOLEM_FRAGMENT);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = null;
		switch (evt)
		{
			case "minehr_q0239_05.htm":
			{
				htmltext = evt;
				break;
			}
			case "minehr_q0239_06.html":
			{
				QuestState q237 = player.getQuestState("Q00237_WindsOfChange");
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL) && (q237 != null) && q237.isCompleted() && hasQuestItems(player, SUPPORT_CERTIFICATE))
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "minehr_q0239_11.html":
			{
				if (qs.isCond(2))
				{
					qs.setCond(3, true);
					htmltext = evt;
				}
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
			case Phase.COMPLETED:
			{
				htmltext = "minehr_q0239_04.html";
				break;
			}
			case Phase.CREATED:
			{
				QuestState q237 = player.getQuestState("Q00237_WindsOfChange");
				if ((q237 != null) && q237.isCompleted() && (player.getLevel() >= MIN_LEVEL))
				{
					htmltext = hasQuestItems(player, SUPPORT_CERTIFICATE) ? "minehr_q0239_01.htm" : "minehr_q0239_02.html";
				}
				else
				{
					htmltext = "minehr_q0239_03.html";
				}
				break;
			}
			case Phase.STARTED:
			{
				switch (qs.getCond())
				{
					case 1:
					{
						htmltext = hasQuestItems(player, DESTROYED_MACHINE_PIECE) ? "minehr_q0239_08.html" : "minehr_q0239_07.html";
						break;
					}
					case 2:
					{
						if (getQuestItemsCount(player, DESTROYED_MACHINE_PIECE) >= DESTROYED_MACHINE_PIECE_NEEDED)
						{
							htmltext = "minehr_q0239_10.html";
							takeItems(player, DESTROYED_MACHINE_PIECE, -1);
						}
						break;
					}
					case 3:
					{
						htmltext = hasQuestItems(player, ENCHANTED_GOLEM_FRAGMENT) ? "minehr_q0239_13.html" : "minehr_q0239_12.html";
						break;
					}
					case 4:
					{
						if (getQuestItemsCount(player, ENCHANTED_GOLEM_FRAGMENT) >= ENCHANTED_GOLEM_FRAGMENT_NEEDED)
						{
							htmltext = "minehr_q0239_14.html";
							giveAdena(player, 283346, true);
							takeItems(player, SUPPORT_CERTIFICATE, -1);
							addExpAndSp(player, 1319736, 103553);
							qs.exitQuest(false, true);
						}
						break;
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		bool machine = npc.getId() == WASTE_LANDFILL_MACHINE;
		Player partyMember = getRandomPartyMember(killer, machine ? 1 : 3);
		if (partyMember == null)
		{
			return;
		}
		
		
		if (!machine && (getRandom(100) >= 80))
		{
			return;
		}
		
		int item = machine ? DESTROYED_MACHINE_PIECE : ENCHANTED_GOLEM_FRAGMENT;
		int needed = machine ? DESTROYED_MACHINE_PIECE_NEEDED : ENCHANTED_GOLEM_FRAGMENT_NEEDED;
		if (getQuestItemsCount(partyMember, item) >= needed)
		{
			return;
		}
		
		giveItems(partyMember, item, 1);
		if (getQuestItemsCount(partyMember, item) >= needed)
		{
			getQuestState(partyMember, false).setCond(machine ? 2 : 4, true);
		}
		else
		{
			partyMember.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
