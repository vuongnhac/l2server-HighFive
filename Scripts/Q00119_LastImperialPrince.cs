#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00119_LastImperialPrince : Quest
{
	
	private const int NAMELESS_SPIRIT = 31453;
	private const int DEVORIN = 32009;
	
	
	private const int ANTIQUE_BROOCH = 7262;
	
	
	private const int MIN_LEVEL = 74;
	
	public Q00119_LastImperialPrince()
	{
		Id=119;
		addStartNpc(NAMELESS_SPIRIT);
		addTalkId(NAMELESS_SPIRIT, DEVORIN);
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
			case "printessa_spirit_q0119_04.htm":
			case "printessa_spirit_q0119_05.htm":
			case "printessa_spirit_q0119_09.html":
			{
				htmltext = evt;
				break;
			}
			case "printessa_spirit_q0119_06.html":
			{
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "printessa_spirit_q0119_10.html":
			{
				if (qs.isCond(2))
				{
					giveAdena(player, 150292, true);
					addExpAndSp(player, 902439, 90067);
					qs.exitQuest(false, true);
					htmltext = evt;
				}
				break;
			}
			case "brooch":
			{
				htmltext = hasQuestItems(player, ANTIQUE_BROOCH) ? "frintessa_nurse_q0119_02.html" : "frintessa_nurse_q0119_02a.html";
				break;
			}
			case "frintessa_nurse_q0119_03.html":
			{
				if (qs.isCond(1) && hasQuestItems(player, ANTIQUE_BROOCH))
				{
					qs.setCond(2, true);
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
				if (npc.getId() == NAMELESS_SPIRIT)
				{
					htmltext = "printessa_spirit_q0119_03.html";
				}
				break;
			}
			case Phase.CREATED:
			{
				htmltext = ((player.getLevel() >= MIN_LEVEL) && hasQuestItems(player, ANTIQUE_BROOCH)) ? "printessa_spirit_q0119_01.htm" : "printessa_spirit_q0119_02.html";
				break;
			}
			case Phase.STARTED:
			{
				int npcId = npc.getId();
				if (npcId == NAMELESS_SPIRIT)
				{
					if (qs.isCond(1))
					{
						if (hasQuestItems(player, ANTIQUE_BROOCH))
						{
							htmltext = "printessa_spirit_q0119_07.html";
						}
						else
						{
							htmltext = "printessa_spirit_q0119_07a.html";
							qs.exitQuest(true);
						}
					}
					else if (qs.isCond(2))
					{
						htmltext = "printessa_spirit_q0119_08.html";
					}
				}
				else if (npcId == DEVORIN)
				{
					if (qs.isCond(1))
					{
						htmltext = "frintessa_nurse_q0119_01.html";
					}
					else if (qs.isCond(2))
					{
						htmltext = "frintessa_nurse_q0119_04.html";
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
}
