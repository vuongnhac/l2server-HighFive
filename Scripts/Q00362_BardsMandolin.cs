#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00362_BardsMandolin : Quest
{
	
	private const int WOODROW = 30837;
	private const int NANARIN = 30956;
	private const int SWAN = 30957;
	private const int GALION = 30958;
	
	
	private const int SWANS_FLUTE = 4316;
	private const int SWANS_LETTER = 4317;
	private const int THEME_OF_JOURNEY = 4410;
	
	
	private const int MIN_LEVEL = 15;
	
	public Q00362_BardsMandolin()
	{
		Id=362;
		addStartNpc(SWAN);
		addTalkId(SWAN, GALION, WOODROW, NANARIN);
		registerQuestItems(SWANS_FLUTE, SWANS_LETTER);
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
			case "swan_q0362_03.htm":
			{
				qs.startQuest();
				qs.setMemoState(1);
				htmltext = evt;
				break;
			}
			case "swan_q0362_07.html":
			case "swan_q0362_08.html":
			{
				if (qs.isMemoState(5))
				{
					giveAdena(player, 10000, true);
					rewardItems(player, THEME_OF_JOURNEY, 1);
					qs.exitQuest(true, true);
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
			case Phase.CREATED:
			{
				if (npc.getId() == SWAN)
				{
					htmltext = (player.getLevel() >= MIN_LEVEL) ? "swan_q0362_01.htm" : "swan_q0362_02.html";
				}
				break;
			}
			case Phase.STARTED:
			{
				switch (npc.getId())
				{
					case SWAN:
					{
						switch (qs.getMemoState())
						{
							case 1:
							case 2:
							{
								htmltext = "swan_q0362_04.html";
								break;
							}
							case 3:
							{
								qs.setCond(4, true);
								qs.setMemoState(4);
								giveItems(player, SWANS_LETTER, 1);
								htmltext = "swan_q0362_05.html";
								break;
							}
							case 4:
							{
								htmltext = "swan_q0362_05.html";
								break;
							}
							case 5:
							{
								htmltext = "swan_q0362_06.html";
								break;
							}
						}
						break;
					}
					case GALION:
					{
						if (qs.isMemoState(2))
						{
							qs.setMemoState(3);
							qs.setCond(3, true);
							giveItems(player, SWANS_FLUTE, 1);
							htmltext = "galion_q0362_01.html";
						}
						else if (qs.getMemoState() >= 3)
						{
							htmltext = "galion_q0362_02.html";
						}
						break;
					}
					case WOODROW:
					{
						if (qs.isMemoState(1))
						{
							qs.setMemoState(2);
							qs.setCond(2, true);
							htmltext = "woodrow_q0362_01.html";
						}
						else if (qs.isMemoState(2))
						{
							htmltext = "woodrow_q0362_02.html";
						}
						else if (qs.getMemoState() >= 3)
						{
							htmltext = "woodrow_q0362_03.html";
						}
						break;
					}
					case NANARIN:
					{
						if (qs.isMemoState(4) && hasQuestItems(player, SWANS_FLUTE, SWANS_LETTER))
						{
							qs.setMemoState(5);
							qs.setCond(5, true);
							takeItems(player, SWANS_FLUTE, -1);
							takeItems(player, SWANS_LETTER, -1);
							htmltext = "nanarin_q0362_01.html";
						}
						else if (qs.getMemoState() >= 5)
						{
							htmltext = "nanarin_q0362_02.html";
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
