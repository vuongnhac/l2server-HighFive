#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00423_TakeYourBestShot : Quest
{
	
	private const int BATRACOS = 32740;
	private const int JOHNNY = 32744;
	
	
	private const int TANTA_GUARD = 18862;
	private static readonly int[] TANTA_LIZARDMEN =
	{
		22768,
		22769,
		22770,
		22771,
		22772,
		22773,
		22774
	};
	
	
	private const int SEER_UGOROS_PASS = 15496;
	
	
	private const int MIN_LEVEL = 82;
	
	public Q00423_TakeYourBestShot()
	{
		Id=423;
		addStartNpc(JOHNNY, BATRACOS);
		addTalkId(JOHNNY, BATRACOS);
		addFirstTalkId(BATRACOS);
		addKillId(TANTA_GUARD);
		addKillId(TANTA_LIZARDMEN);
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
			case "32740.html":
			case "32740-01.html":
			case "32744-02.html":
			case "32744-03.htm":
			{
				break;
			}
			case "32744-04.htm":
			{
				qs.startQuest();
				break;
			}
			case "32744-quit.html":
			{
				qs.exitQuest(true);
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
		switch (npc.getId())
		{
			case JOHNNY:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						QuestState prev = player.getQuestState("Q00249_PoisonedPlainsOfTheLizardmen");
						if ((prev != null) && prev.isCompleted() && (player.getLevel() >= MIN_LEVEL))
						{
							htmltext = (hasQuestItems(player, SEER_UGOROS_PASS)) ? "32744-07.htm" : "32744-01.htm";
						}
						else
						{
							htmltext = "32744-00.htm";
						}
						break;
					}
					case Phase.STARTED:
					{
						if (qs.isCond(1))
						{
							htmltext = "32744-05.html";
						}
						else if (qs.isCond(2))
						{
							htmltext = "32744-06.html";
						}
						break;
					}
				}
				break;
			}
			case BATRACOS:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = (hasQuestItems(player, SEER_UGOROS_PASS)) ? "32740-05.html" : "32740-00.html";
						break;
					}
					case Phase.STARTED:
					{
						if (qs.isCond(1))
						{
							htmltext = "32740-02.html";
						}
						else if (qs.isCond(2))
						{
							giveItems(player, SEER_UGOROS_PASS, 1);
							qs.exitQuest(true, true);
							htmltext = "32740-04.html";
						}
						break;
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onFirstTalk(Npc npc, Player player)
	{
		if (npc.isInsideRadius2D(96782, 85918, 0, 100))
		{
			return "32740-ugoros.html";
		}
		
		return "32740.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		if (TANTA_LIZARDMEN.Contains(npc.getId()))
		{
			if (getRandom(1000) < 1)
			{
				addSpawn(TANTA_GUARD, npc.getX(), npc.getY(), npc.getZ(), 0, false, 120000);
			}
			
			return;
		}
		
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isCond(1) || hasQuestItems(killer, SEER_UGOROS_PASS) || !LocationUtil.checkIfInRange(1500, npc, killer, true))
		{
			return;
		}
		
		qs.setCond(2, true);
	}
}
