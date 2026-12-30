#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00017_LightAndDarkness : Quest
{
	
	private const int HIERARCH = 31517;
	private const int SAINT_ALTAR_1 = 31508;
	private const int SAINT_ALTAR_2 = 31509;
	private const int SAINT_ALTAR_3 = 31510;
	private const int SAINT_ALTAR_4 = 31511;
	
	
	private const int BLOOD_OF_SAINT = 7168;
	
	
	private static readonly SkillHolder CURSED_ALTAR = new SkillHolder(4550, 1);
	
	public Q00017_LightAndDarkness()
	{
		Id=17;
		addStartNpc(HIERARCH);
		addTalkId(HIERARCH, SAINT_ALTAR_1, SAINT_ALTAR_2, SAINT_ALTAR_3, SAINT_ALTAR_4);
		registerQuestItems(BLOOD_OF_SAINT);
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
			case "31517-01.htm":
			{
				QuestState sweetWhispers = player.getQuestState("Q00015_SweetWhispers");
				if (!qs.isCreated() || (sweetWhispers == null) || !sweetWhispers.isCompleted())
				{
					return null;
				}
				
				break;
			}
			case "31517-02.html":
			{
				QuestState sweetWhispers = player.getQuestState("Q00015_SweetWhispers");
				if (!qs.isCreated() || (sweetWhispers == null) || !sweetWhispers.isCompleted())
				{
					return null;
				}
				
				if (player.getLevel() < 61)
				{
					return "31517-02a.html";
				}
				
				qs.startQuest();
				giveItems(player, BLOOD_OF_SAINT, 4);
				break;
			}
			case "31508-02.html":
			case "31509-02.html":
			case "31510-02.html":
			case "31511-02.html":
			{
				int cond = qs.getCond();
				int npcId = int.Parse(evt.Replace("-02.html", ""));
				if (cond != (npcId - 31507))
				{
					return null;
				}
				
				if (hasQuestItems(player, BLOOD_OF_SAINT))
				{
					takeItems(player, BLOOD_OF_SAINT, 1);
					qs.setCond(cond + 1, true);
					npc.setTarget(npc);
					npc.doCast(CURSED_ALTAR.getSkill());
					htmltext = npcId + "-01.html";
				}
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
		switch (qs.getState())
		{
			case Phase.COMPLETED:
			{
				htmltext = getAlreadyCompletedMsg(player);
				break;
			}
			case Phase.CREATED:
			{
				if (npc.getId() == HIERARCH)
				{
					QuestState qs2 = player.getQuestState("Q00015_SweetWhispers");
					if ((qs2 != null) && qs2.isCompleted())
					{
						htmltext = (player.getLevel() >= 61) ? "31517-00.htm" : "31517-02a.html";
					}
				}
				break;
			}
			case Phase.STARTED:
			{
				long blood = getQuestItemsCount(player, BLOOD_OF_SAINT);
				int cond = qs.getCond();
				int npcId = npc.getId();
				switch (npcId)
				{
					case HIERARCH:
					{
						if (cond < 5)
						{
							
							if ((cond + blood) >= 5)
							{
								htmltext = "31517-04.html";
							}
							else
							{
								qs.exitQuest(true, true);
								htmltext = "31517-05.html";
							}
						}
						else
						{
							addExpAndSp(player, 697040, 54887);
							qs.exitQuest(false, true);
							htmltext = "31517-03.html";
						}
						break;
					}
					case SAINT_ALTAR_1:
					case SAINT_ALTAR_2:
					case SAINT_ALTAR_3:
					case SAINT_ALTAR_4:
					{
						if (cond == (npcId - 31507))
						{
							htmltext = npcId + ((blood > 0) ? "-00.html" : "-02.html");
						}
						else if (cond == (npcId - 31506))
						{
							htmltext = npcId + "-03.html";
						}
						break;
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
}
