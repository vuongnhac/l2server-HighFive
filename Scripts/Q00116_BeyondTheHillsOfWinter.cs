#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00116_BeyondTheHillsOfWinter : Quest
{
	
	private const int FILAUR = 30535;
	private const int OBI = 32052;
	
	
	private static readonly ItemHolder THIEF_KEY = new ItemHolder(1661, 10);
	private static readonly ItemHolder BANDAGE = new ItemHolder(1833, 20);
	private static readonly ItemHolder ENERGY_STONE = new ItemHolder(5589, 5);
	private const int SUPPLYING_GOODS = 8098;
	
	
	private const int SOULSHOT_D = 1463;
	
	
	private const int MIN_LEVEL = 30;
	
	public Q00116_BeyondTheHillsOfWinter()
	{
		Id=116;
		addStartNpc(FILAUR);
		addTalkId(FILAUR, OBI);
		registerQuestItems(SUPPLYING_GOODS);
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
			case "elder_filaur_q0116_0104.htm":
			{
				qs.startQuest();
				qs.setMemoState(1);
				htmltext = evt;
				break;
			}
			case "elder_filaur_q0116_0201.html":
			{
				if (qs.isMemoState(1))
				{
					qs.setMemoState(2);
					qs.setCond(2, true);
					giveItems(player, SUPPLYING_GOODS, 1);
					htmltext = evt;
				}
				break;
			}
			case "railman_obi_q0116_0301.html":
			{
				if (qs.isMemoState(2))
				{
					htmltext = evt;
				}
				break;
			}
			case "MATERIAL":
			{
				if (qs.isMemoState(2))
				{
					rewardItems(player, SOULSHOT_D, 1740);
					addExpAndSp(player, 82792, 4981);
					qs.exitQuest(false, true);
					htmltext = "railman_obi_q0116_0302.html";
				}
				break;
			}
			case "ADENA":
			{
				if (qs.isMemoState(2))
				{
					giveAdena(player, 17387, true);
					addExpAndSp(player, 82792, 4981);
					qs.exitQuest(false, true);
					htmltext = "railman_obi_q0116_0302.html";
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
				if (npc.getId() == FILAUR)
				{
					htmltext = getAlreadyCompletedMsg(player);
				}
				break;
			}
			case Phase.CREATED:
			{
				if (npc.getId() == FILAUR)
				{
					htmltext = (player.getLevel() >= MIN_LEVEL) ? "elder_filaur_q0116_0101.htm" : "elder_filaur_q0116_0103.htm";
				}
				break;
			}
			case Phase.STARTED:
			{
				switch (npc.getId())
				{
					case FILAUR:
					{
						if (qs.isMemoState(1))
						{
							htmltext = (hasAllItems(player, true, THIEF_KEY, BANDAGE, ENERGY_STONE)) ? "elder_filaur_q0116_0105.html" : "elder_filaur_q0116_0106.html";
						}
						else if (qs.isMemoState(2))
						{
							htmltext = "elder_filaur_q0116_0203.html";
						}
						break;
					}
					case OBI:
					{
						if (qs.isMemoState(2) && hasQuestItems(player, SUPPLYING_GOODS))
						{
							htmltext = "railman_obi_q0116_0201.html";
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
