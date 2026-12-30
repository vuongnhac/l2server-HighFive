#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00039_RedEyedInvaders : Quest
{
	
	private const int CAPTAIN_BATHIA = 30332;
	private const int GUARD_BABENCO = 30334;
	
	
	private const int MALE_LIZARDMAN = 20919;
	private const int MALE_LIZARDMAN_SCOUT = 20920;
	private const int MALE_LIZARDMAN_GUARD = 20921;
	private const int GIANT_ARANE = 20925;
	
	
	private static readonly ItemHolder LIZ_NECKLACE_A = new ItemHolder(7178, 100);
	private static readonly ItemHolder LIZ_NECKLACE_B = new ItemHolder(7179, 100);
	private static readonly ItemHolder LIZ_PERFUME = new ItemHolder(7180, 30);
	private static readonly ItemHolder LIZ_GEM = new ItemHolder(7181, 30);
	
	
	private static readonly ItemHolder GREEN_HIGH_LURE = new ItemHolder(6521, 60);
	private static readonly ItemHolder BABYDUCK_ROD = new ItemHolder(6529, 1);
	private static readonly ItemHolder FISHING_SHOT_NONE = new ItemHolder(6535, 500);
	
	
	private const int MIN_LEVEL = 20;
	
	public Q00039_RedEyedInvaders()
	{
		Id=39;
		addStartNpc(GUARD_BABENCO);
		addTalkId(GUARD_BABENCO, CAPTAIN_BATHIA);
		addKillId(MALE_LIZARDMAN_GUARD, MALE_LIZARDMAN_SCOUT, MALE_LIZARDMAN, GIANT_ARANE);
		registerQuestItems(LIZ_NECKLACE_A.getId(), LIZ_NECKLACE_B.getId(), LIZ_PERFUME.getId(), LIZ_GEM.getId());
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		string htmltext = null;
		if (qs == null)
		{
			return htmltext;
		}
		
		switch (evt)
		{
			case "30334-03.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "30332-02.html":
			{
				if (qs.isCond(1))
				{
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "30332-05.html":
			{
				if (qs.isCond(3))
				{
					if (hasAllItems(player, true, LIZ_NECKLACE_A, LIZ_NECKLACE_B))
					{
						qs.setCond(4, true);
						takeAllItems(player, LIZ_NECKLACE_A, LIZ_NECKLACE_B);
						htmltext = evt;
					}
					else
					{
						htmltext = "30332-06.html";
					}
				}
				break;
			}
			case "30332-09.html":
			{
				if (qs.isCond(5))
				{
					if (hasAllItems(player, true, LIZ_PERFUME, LIZ_GEM))
					{
						rewardItems(player, GREEN_HIGH_LURE);
						rewardItems(player, BABYDUCK_ROD);
						rewardItems(player, FISHING_SHOT_NONE);
						addExpAndSp(player, 62366, 2783);
						qs.exitQuest(false, true);
						htmltext = evt;
					}
					else
					{
						htmltext = "30332-10.html";
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		QuestState qs = getQuestState(talker, true);
		string htmltext = getNoQuestMsg(talker);
		switch (npc.getId())
		{
			case CAPTAIN_BATHIA:
			{
				switch (qs.getCond())
				{
					case 1:
					{
						htmltext = "30332-01.html";
						break;
					}
					case 2:
					{
						htmltext = "30332-03.html";
						break;
					}
					case 3:
					{
						htmltext = hasAllItems(talker, true, LIZ_NECKLACE_A, LIZ_NECKLACE_B) ? "30332-04.html" : "30332-03.html";
						break;
					}
					case 4:
					{
						htmltext = "30332-07.html";
						break;
					}
					case 5:
					{
						htmltext = hasAllItems(talker, true, LIZ_PERFUME, LIZ_GEM) ? "30332-08.html" : "30332-07.html";
						break;
					}
				}
				break;
			}
			case GUARD_BABENCO:
			{
				if (qs.isCreated())
				{
					htmltext = (talker.getLevel() >= MIN_LEVEL) ? "30334-01.htm" : "30334-02.htm";
				}
				else if (qs.isStarted() && qs.isCond(1))
				{
					htmltext = "30334-04.html";
				}
				else if (qs.isCompleted())
				{
					htmltext = getAlreadyCompletedMsg(talker);
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		switch (npc.getId())
		{
			case MALE_LIZARDMAN:
			{
				QuestState qs = getRandomPartyMemberState(killer, 2, 3, npc);
				if (qs == null)
				{
					break;
				}
				
				Player looter = qs.getPlayer();
				if (giveItemRandomly(looter, npc, LIZ_NECKLACE_A.getId(), 1, LIZ_NECKLACE_A.getCount(), 0.5, true) && hasItem(looter, LIZ_NECKLACE_B))
				{
					qs.setCond(3);
				}
				break;
			}
			case MALE_LIZARDMAN_SCOUT:
			{
				QuestState necklaceState = getRandomPartyMemberState(killer, 2, 3, npc);
				if (necklaceState != null)
				{
					Player necklaceLooter = necklaceState.getPlayer();
					if (giveItemRandomly(necklaceLooter, npc, LIZ_NECKLACE_A.getId(), 1, LIZ_NECKLACE_A.getCount(), 0.5, true) && hasItem(necklaceLooter, LIZ_NECKLACE_B))
					{
						necklaceState.setCond(3);
					}
					break;
				}
				
				QuestState perfumeState = getRandomPartyMemberState(killer, 4, 3, npc);
				if (perfumeState == null)
				{
					break;
				}
				
				Player looter = perfumeState.getPlayer();
				if (giveItemRandomly(looter, npc, LIZ_PERFUME.getId(), 1, LIZ_PERFUME.getCount(), 0.25, true) && hasItem(looter, LIZ_GEM))
				{
					perfumeState.setCond(5);
				}
				break;
			}
			case MALE_LIZARDMAN_GUARD:
			{
				QuestState necklaceState = getRandomPartyMemberState(killer, 2, 3, npc);
				if (necklaceState != null)
				{
					Player necklaceLooter = necklaceState.getPlayer();
					if (giveItemRandomly(necklaceLooter, npc, LIZ_NECKLACE_B.getId(), 1, LIZ_NECKLACE_B.getCount(), 0.5, true) && hasItem(necklaceLooter, LIZ_NECKLACE_A))
					{
						necklaceState.setCond(3);
					}
					break;
				}
				
				QuestState perfumeState = getRandomPartyMemberState(killer, 4, 3, npc);
				if (perfumeState == null)
				{
					break;
				}
				
				Player looter = perfumeState.getPlayer();
				if (giveItemRandomly(looter, npc, LIZ_PERFUME.getId(), 1, LIZ_PERFUME.getCount(), 0.3, true) && hasItem(looter, LIZ_GEM))
				{
					perfumeState.setCond(5);
				}
				break;
			}
			case GIANT_ARANE:
			{
				QuestState qs = getRandomPartyMemberState(killer, 4, 3, npc);
				if (qs == null)
				{
					break;
				}
				
				Player looter = qs.getPlayer();
				if (giveItemRandomly(looter, npc, LIZ_GEM.getId(), 1, LIZ_GEM.getCount(), 0.5, true) && hasItem(looter, LIZ_PERFUME))
				{
					qs.setCond(5);
				}
				break;
			}
		}
	}
}
