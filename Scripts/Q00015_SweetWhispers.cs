#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00015_SweetWhispers : Quest
{
	
	private const int VLADIMIR = 31302;
	private const int HIERARCH = 31517;
	private const int M_NECROMANCER = 31518;
	
	private const int MIN_LEVEL = 60;
	
	public Q00015_SweetWhispers()
	{
		Id=15;
		addStartNpc(VLADIMIR);
		addTalkId(VLADIMIR, HIERARCH, M_NECROMANCER);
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
			case "31302-01.html":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				qs.startQuest();
				break;
			}
			case "31518-01.html":
			{
				if (!qs.isCond(1))
				{
					return null;
				}
				
				qs.setCond(2);
				break;
			}
			case "31517-01.html":
			{
				if (!qs.isCond(2))
				{
					return null;
				}
				
				addExpAndSp(player, 350531, 28204);
				qs.exitQuest(false, true);
				break;
			}
			default:
			{
				return null;
			}
		}
		
		return evt;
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
				if (npc.getId() == VLADIMIR)
				{
					htmltext = (player.getLevel() >= MIN_LEVEL) ? "31302-00.htm" : "31302-00a.html";
				}
				break;
			}
			case Phase.STARTED:
			{
				switch (npc.getId())
				{
					case VLADIMIR:
					{
						if (qs.isCond(1))
						{
							htmltext = "31302-01a.html";
						}
						break;
					}
					case M_NECROMANCER:
					{
						int cond = qs.getCond();
						if (cond == 1)
						{
							htmltext = "31518-00.html";
						}
						else if (cond == 2)
						{
							htmltext = "31518-01a.html";
						}
						break;
					}
					case HIERARCH:
					{
						if (qs.isCond(2))
						{
							htmltext = "31517-00.html";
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
