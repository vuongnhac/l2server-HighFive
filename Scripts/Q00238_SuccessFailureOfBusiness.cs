#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00238_SuccessFailureOfBusiness : Quest
{
	
	private const int HELVETICA = 32641;
	
	
	private const int BRAZIER_OF_PURITY = 18806;
	private const int EVIL_SPIRITS = 22658;
	private const int GUARDIAN_SPIRITS = 22659;
	
	
	private const int VICINITY_OF_FOS = 14865;
	private const int BROKEN_PIECE_OF_MAGIC_FORCE = 14867;
	private const int GUARDIAN_SPIRIT_FRAGMENT = 14868;
	
	
	private const int BROKEN_PIECE_OF_MAGIC_FORCE_NEEDED = 10;
	private const int GUARDIAN_SPIRIT_FRAGMENT_NEEDED = 20;
	private const int MIN_LEVEL = 82;
	
	public Q00238_SuccessFailureOfBusiness()
	{
		Id=238;
		addStartNpc(HELVETICA);
		addTalkId(HELVETICA);
		addKillId(BRAZIER_OF_PURITY, EVIL_SPIRITS, GUARDIAN_SPIRITS);
		registerQuestItems(BROKEN_PIECE_OF_MAGIC_FORCE, GUARDIAN_SPIRIT_FRAGMENT);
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
			case "gakka_q0238_05.htm":
			{
				htmltext = evt;
				break;
			}
			case "gakka_q0238_06.html":
			{
				QuestState q237 = player.getQuestState("Q00237_WindsOfChange");
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL) && (q237 != null) && q237.isCompleted() && hasQuestItems(player, VICINITY_OF_FOS))
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "gakka_q0238_11.html":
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
				htmltext = "gakka_q0238_04.html";
				break;
			}
			case Phase.CREATED:
			{
				QuestState q237 = player.getQuestState("Q00237_WindsOfChange");
				if ((q237 != null) && q237.isCompleted() && (player.getLevel() >= MIN_LEVEL))
				{
					htmltext = hasQuestItems(player, VICINITY_OF_FOS) ? "gakka_q0238_01.htm" : "gakka_q0238_02.html";
				}
				else
				{
					htmltext = "gakka_q0238_03.html";
				}
				break;
			}
			case Phase.STARTED:
			{
				switch (qs.getCond())
				{
					case 1:
					{
						htmltext = "gakka_q0238_07.html";
						break;
					}
					case 2:
					{
						if (getQuestItemsCount(player, BROKEN_PIECE_OF_MAGIC_FORCE) >= BROKEN_PIECE_OF_MAGIC_FORCE_NEEDED)
						{
							htmltext = "gakka_q0238_09.html";
							takeItems(player, BROKEN_PIECE_OF_MAGIC_FORCE, -1);
						}
						break;
					}
					case 3:
					{
						htmltext = "gakka_q0238_12.html";
						break;
					}
					case 4:
					{
						if (getQuestItemsCount(player, GUARDIAN_SPIRIT_FRAGMENT) >= GUARDIAN_SPIRIT_FRAGMENT_NEEDED)
						{
							htmltext = "gakka_q0238_14.html";
							giveAdena(player, 283346, true);
							takeItems(player, VICINITY_OF_FOS, -1);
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
		bool brazier = npc.getId() == BRAZIER_OF_PURITY;
		Player partyMember = getRandomPartyMember(killer, brazier ? 1 : 3);
		if (partyMember == null)
		{
			return;
		}
		
		
		if (!brazier && (getRandom(100) >= 80))
		{
			return;
		}
		
		int item = brazier ? BROKEN_PIECE_OF_MAGIC_FORCE : GUARDIAN_SPIRIT_FRAGMENT;
		int needed = brazier ? BROKEN_PIECE_OF_MAGIC_FORCE_NEEDED : GUARDIAN_SPIRIT_FRAGMENT_NEEDED;
		if (getQuestItemsCount(partyMember, item) >= needed)
		{
			return;
		}
		
		giveItems(partyMember, item, 1);
		if (getQuestItemsCount(partyMember, item) >= needed)
		{
			getQuestState(partyMember, false).setCond(brazier ? 2 : 4, true);
		}
		else
		{
			partyMember.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
