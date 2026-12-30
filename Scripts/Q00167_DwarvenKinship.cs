#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00167_DwarvenKinship : Quest
{
	
	private const int NORMAN = 30210;
	private const int HAPROCK = 30255;
	private const int CARLON = 30350;
	
	
	private const int CARLONS_LETTER = 1076;
	private const int NORMANS_LETTER = 1106;
	
	
	private const int MIN_LEVEL = 15;
	
	public Q00167_DwarvenKinship()
	{
		Id=167;
		addStartNpc(CARLON);
		addTalkId(CARLON, NORMAN, HAPROCK);
		registerQuestItems(CARLONS_LETTER, NORMANS_LETTER);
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
			case "warehouse_keeper_norman_q0323_02.html":
			{
				if (qs.isCond(2) && hasQuestItems(player, NORMANS_LETTER))
				{
					giveAdena(player, 20000, true);
					qs.exitQuest(false, true);
					htmltext = evt;
				}
				break;
			}
			case "harprock_q0323_02.html":
			{
				htmltext = evt;
				break;
			}
			case "harprock_q0323_03.html":
			{
				if (qs.isCond(1) && hasQuestItems(player, CARLONS_LETTER))
				{
					takeItems(player, CARLONS_LETTER, -1);
					giveItems(player, NORMANS_LETTER, 1);
					giveAdena(player, 2000, true);
					qs.setCond(2);
					htmltext = evt;
				}
				break;
			}
			case "harprock_q0323_04.html":
			{
				if (qs.isCond(1) && hasQuestItems(player, CARLONS_LETTER))
				{
					giveAdena(player, 15000, true);
					qs.exitQuest(false, true);
					htmltext = evt;
				}
				break;
			}
			case "calculain_q0323_04.htm":
			{
				qs.startQuest();
				giveItems(player, CARLONS_LETTER, 1);
				htmltext = evt;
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
			case CARLON:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = (player.getLevel() >= MIN_LEVEL) ? "calculain_q0323_03.htm" : "calculain_q0323_02.htm";
						break;
					}
					case Phase.STARTED:
					{
						if (qs.isCond(1) && hasQuestItems(player, CARLONS_LETTER))
						{
							htmltext = "calculain_q0323_05.html";
						}
						break;
					}
					case Phase.COMPLETED:
					{
						htmltext = getAlreadyCompletedMsg(player);
						break;
					}
				}
				break;
			}
			case HAPROCK:
			{
				if (qs.isCond(1) && hasQuestItems(player, CARLONS_LETTER))
				{
					htmltext = "harprock_q0323_01.html";
				}
				else if (qs.isCond(2) && hasQuestItems(player, NORMANS_LETTER))
				{
					htmltext = "harprock_q0323_05.html";
				}
				break;
			}
			case NORMAN:
			{
				if (qs.isCond(2) && hasQuestItems(player, NORMANS_LETTER))
				{
					htmltext = "warehouse_keeper_norman_q0323_01.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
}
