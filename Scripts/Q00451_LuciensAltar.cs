#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00451_LuciensAltar : Quest
{
	
	private const int DAICHIR = 30537;
	private static readonly int[] ALTARS =
	{
		32706,
		32707,
		32708,
		32709,
		32710
	};
	
	
	private const int REPLENISHED_BEAD = 14877;
	private const int DISCHARGED_BEAD = 14878;
	
	
	private const int MIN_LEVEL = 80;
	
	public Q00451_LuciensAltar()
	{
		Id=451;
		addStartNpc(DAICHIR);
		addTalkId(ALTARS);
		addTalkId(DAICHIR);
		registerQuestItems(REPLENISHED_BEAD, DISCHARGED_BEAD);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = null;
		if (evt.Equals("daichir_priest_of_earth_q0451_04.htm"))
		{
			htmltext = evt;
		}
		else if (evt.Equals("daichir_priest_of_earth_q0451_07.htm"))
		{
			qs.startQuest();
			giveItems(player, REPLENISHED_BEAD, 5);
			htmltext = evt;
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		
		int npcId = npc.getId();
		if (npcId == DAICHIR)
		{
			switch (qs.getState())
			{
				case Phase.COMPLETED:
				{
					if (!qs.isNowAvailable())
					{
						htmltext = "daichir_priest_of_earth_q0451_03.html";
						break;
					}
					
					qs.setState(Phase.CREATED); goto case Phase.CREATED;
					
				}
				case Phase.CREATED:
				{
					htmltext = (player.getLevel() >= MIN_LEVEL) ? "daichir_priest_of_earth_q0451_01.htm" : "daichir_priest_of_earth_q0451_02.htm";
					break;
				}
				case Phase.STARTED:
				{
					if (qs.isCond(1))
					{
						if (qs.isSet("32706") || qs.isSet("32707") || qs.isSet("32708") || qs.isSet("32709") || qs.isSet("32710"))
						{
							htmltext = "daichir_priest_of_earth_q0451_11.html";
						}
						else
						{
							htmltext = "daichir_priest_of_earth_q0451_10.html";
						}
					}
					else
					{
						giveAdena(player, 255380, true); 
						qs.exitQuest(QuestFinishType.DAILY, true);
						htmltext = "daichir_priest_of_earth_q0451_12.html";
					}
					break;
				}
			}
		}
		else if (qs.isCond(1) && hasQuestItems(player, REPLENISHED_BEAD))
		{
			if (qs.getInt(Convert.ToString(npcId)) == 0)
			{
				qs.set(Convert.ToString(npcId), "1");
				takeItems(player, REPLENISHED_BEAD, 1);
				giveItems(player, DISCHARGED_BEAD, 1);
				player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
				if (getQuestItemsCount(player, DISCHARGED_BEAD) >= 5)
				{
					qs.setCond(2, true);
				}
				
				htmltext = "altar_of_lucien_q0451_01.html";
			}
			else
			{
				htmltext = "altar_of_lucien_q0451_02.html";
			}
		}
		
		return htmltext;
	}
}
