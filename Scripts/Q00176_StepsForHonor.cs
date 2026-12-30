#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00176_StepsForHonor : Quest
{
	
	private const int RAPIDUS = 36479;
	
	
	private const int CLOAK = 14603;
	
	
	private const int MIN_LEVEL = 80;
	
	public Q00176_StepsForHonor()
	{
		Id=176;
		addStartNpc(RAPIDUS);
		addTalkId(RAPIDUS);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs != null) && evt.equalsIgnoreCase("pvp_merchant_lepidus_q0176_04.html"))
		{
			qs.startQuest();
			return evt;
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				htmltext = (player.getLevel() >= MIN_LEVEL) ? "pvp_merchant_lepidus_q0176_03.html" : "pvp_merchant_lepidus_q0176_02.html";
				break;
			}
			case Phase.STARTED:
			{
				if (Scene.Estates.isTWInProgress())
				{
					return "pvp_merchant_lepidus_q0176_05.html";
				}
				
				switch (qs.getCond())
				{
					case 1:
					{
						htmltext = "pvp_merchant_lepidus_q0176_06.html";
						break;
					}
					case 2:
					{
						qs.setCond(3, true);
						htmltext = "pvp_merchant_lepidus_q0176_07.html";
						break;
					}
					case 3:
					{
						htmltext = "pvp_merchant_lepidus_q0176_08.html";
						break;
					}
					case 4:
					{
						qs.setCond(5, true);
						htmltext = "pvp_merchant_lepidus_q0176_09.html";
						break;
					}
					case 5:
					{
						htmltext = "pvp_merchant_lepidus_q0176_10.html";
						break;
					}
					case 6:
					{
						qs.setCond(7, true);
						htmltext = "pvp_merchant_lepidus_q0176_11.html";
						break;
					}
					case 7:
					{
						htmltext = "pvp_merchant_lepidus_q0176_12.html";
						break;
					}
					case 8:
					{
						giveItems(player, CLOAK, 1);
						qs.exitQuest(false, true);
						htmltext = "pvp_merchant_lepidus_q0176_13.html";
						break;
					}
				}
				break;
			}
			case Phase.COMPLETED:
			{
				htmltext = "pvp_merchant_lepidus_q0176_01.html";
				break;
			}
		}
		
		return htmltext;
	}
}
