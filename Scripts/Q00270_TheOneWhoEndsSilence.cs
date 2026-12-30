#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00270_TheOneWhoEndsSilence : Quest
{
	
	private const int FAKE_GREYMORE = 32757;
	
	
	private const int SEEKER_SOLINA = 22790;
	private const int SAVIOR_SOLINA = 22791;
	private const int ASCETIC_SOLINA = 22793;
	private const int DIVINITY_JUDGE = 22794;
	private const int DIVINITY_MANAGER = 22795;
	private const int DIVINITY_SUPERVISOR = 22796;
	private const int DIVINITY_WORSHIPPER = 22797;
	private const int DIVINITY_PROTECTOR = 22798;
	private const int DIVINITY_FIGHTER = 22799;
	private const int DIVINITY_MAGUS = 22800;
	
	
	private const int TATTERED_MONK_CLOTHES = 15526;
	
	
	private const int MIN_LEVEL = 82;
	
	public Q00270_TheOneWhoEndsSilence()
	{
		Id=270;
		addStartNpc(FAKE_GREYMORE);
		addTalkId(FAKE_GREYMORE);
		addKillId(SEEKER_SOLINA, SAVIOR_SOLINA, ASCETIC_SOLINA, DIVINITY_JUDGE, DIVINITY_MANAGER, DIVINITY_SUPERVISOR, DIVINITY_WORSHIPPER, DIVINITY_PROTECTOR, DIVINITY_FIGHTER, DIVINITY_MAGUS);
		registerQuestItems(TATTERED_MONK_CLOTHES);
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
			case "32757-02.htm":
			{
				if (qs.isCreated() && canStart(player))
				{
					htmltext = evt;
				}
				break;
			}
			case "32757-04.html":
			{
				if (qs.isCreated() && canStart(player))
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "32757-08.html":
			{
				if (qs.isCond(1))
				{
					long ragsCount = getQuestItemsCount(player, TATTERED_MONK_CLOTHES);
					if (ragsCount == 0)
					{
						htmltext = "32757-06.html";
					}
					else if (ragsCount < 100)
					{
						htmltext = "32757-07.html";
					}
					else
					{
						htmltext = evt;
					}
				}
				break;
			}
			case "rags100":
			{
				htmltext = exchangeRags(player, qs, 100);
				break;
			}
			case "rags200":
			{
				htmltext = exchangeRags(player, qs, 200);
				break;
			}
			case "rags300":
			{
				htmltext = exchangeRags(player, qs, 300);
				break;
			}
			case "rags400":
			{
				htmltext = exchangeRags(player, qs, 400);
				break;
			}
			case "rags500":
			{
				htmltext = exchangeRags(player, qs, 500);
				break;
			}
			case "exit1":
			{
				if (qs.isCond(1))
				{
					if (hasQuestItems(player, TATTERED_MONK_CLOTHES))
					{
						htmltext = "32757-12.html";
					}
					else
					{
						qs.exitQuest(true, true);
						htmltext = "32757-13.html";
					}
				}
				break;
			}
			case "exit2":
			{
				if (qs.isCond(1))
				{
					qs.exitQuest(true, true);
					htmltext = "32757-13.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			return canStart(player) ? "32757-01.htm" : "32757-03.html";
		}
		
		if (qs.isCond(1))
		{
			return "32757-05.html";
		}
		
		return getNoQuestMsg(player);
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(killer, 1, 3, npc);
		if (qs == null)
		{
			return;
		}
		
		Player member = qs.getPlayer();
		switch (npc.getId())
		{
			case SEEKER_SOLINA:
			{
				giveRags(member, 57, false);
				break;
			}
			case SAVIOR_SOLINA:
			{
				giveRags(member, 55, false);
				break;
			}
			case ASCETIC_SOLINA:
			{
				giveRags(member, 59, false);
				break;
			}
			case DIVINITY_JUDGE:
			{
				giveRags(member, 698, false);
				break;
			}
			case DIVINITY_MANAGER:
			{
				giveRags(member, 735, false);
				break;
			}
			case DIVINITY_SUPERVISOR:
			{
				giveRags(member, 903, false);
				break;
			}
			case DIVINITY_WORSHIPPER:
			{
				giveRags(member, 811, false);
				break;
			}
			case DIVINITY_PROTECTOR:
			{
				giveRags(member, 884, true);
				break;
			}
			case DIVINITY_FIGHTER:
			{
				giveRags(member, 893, true);
				break;
			}
			case DIVINITY_MAGUS:
			{
				giveRags(member, 953, true);
				break;
			}
		}
	}
	
	
	private static bool canStart(Player player)
	{
		if (player.getLevel() < MIN_LEVEL)
		{
			return false;
		}
		
		QuestState secretMission = player.getQuestState("Q10288_SecretMission");
		return (secretMission != null) && secretMission.isCompleted();
	}
	
	
	private string exchangeRags(Player player, QuestState qs, int required)
	{
		if (!qs.isCond(1) || (getQuestItemsCount(player, TATTERED_MONK_CLOTHES) < required))
		{
			return "32757-10.html";
		}
		
		
		if (required >= 300)
		{
			giveItems(player, 10373 + getRandom(9), 1);
			giveItems(player, 10397 + getRandom(9), 1);
			rewardScroll(player, 3);
		}
		
		if ((required == 100) || (required == 400))
		{
			if (getRandom(10) < 5)
			{
				giveWeapon(player, 438);
			}
			else
			{
				rewardScroll(player, 1);
			}
		}
		else if ((required == 200) || (required == 500))
		{
			giveWeapon(player, 549);
			rewardScroll(player, 2);
		}
		
		takeItems(player, TATTERED_MONK_CLOTHES, required);
		player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
		return "32757-09.html";
	}
	
	
	private void giveWeapon(Player player, int chance)
	{
		giveItems(player, ((getRandom(1000) < chance) ? 10373 : 10397) + getRandom(9), 1);
	}
	
	
	private void rewardScroll(Player player, int tier)
	{
		int scrollId;
		if (tier == 1)
		{
			int chance = getRandom(100);
			if (chance < 1)
			{
				scrollId = 5593;
			}
			else if (chance < 28)
			{
				scrollId = 5594;
			}
			else if (chance < 61)
			{
				scrollId = 5595;
			}
			else
			{
				scrollId = 9898;
			}
		}
		else if (tier == 2)
		{
			int chance = getRandom(100);
			if (chance < 20)
			{
				scrollId = 5593;
			}
			else if (chance < 40)
			{
				scrollId = 5594;
			}
			else if (chance < 70)
			{
				scrollId = 5595;
			}
			else
			{
				scrollId = 9898;
			}
		}
		else
		{
			int chance = getRandom(1000);
			if (chance < 242)
			{
				scrollId = 5593;
			}
			else if (chance < 486)
			{
				scrollId = 5594;
			}
			else if (chance < 742)
			{
				scrollId = 5595;
			}
			else
			{
				scrollId = 9898;
			}
		}
		
		giveItems(player, scrollId, 1);
	}
	
	
	private void giveRags(Player player, int chance, bool atLeastOne)
	{
		int count = ((getRandom(1000) < chance) ? 1 : 0) + (atLeastOne ? 1 : 0);
		if (count > 0)
		{
			giveItems(player, TATTERED_MONK_CLOTHES, count);
			player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
