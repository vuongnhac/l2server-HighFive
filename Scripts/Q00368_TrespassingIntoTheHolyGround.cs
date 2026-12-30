#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00368_TrespassingIntoTheHolyGround : Quest
{
	
	private const int RESTINA = 30926;
	
	
	private const int BLADE_STAKATO_FANG = 5881;
	
	
	private const int MIN_LEVEL = 36;
	
	
	private static readonly Dictionary<int, Double> MOBS = new();
	static Q00368_TrespassingIntoTheHolyGround()
 {
		MOBS.Add(20794, 0.60); 
		MOBS.Add(20795, 0.57); 
		MOBS.Add(20796, 0.61); 
		MOBS.Add(20797, 0.93); 
	}
	
	public Q00368_TrespassingIntoTheHolyGround()
	{
		Id=368;
		addStartNpc(RESTINA);
		addTalkId(RESTINA);
		addKillId(MOBS.Keys.ToArray());
		registerQuestItems(BLADE_STAKATO_FANG);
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
			case "priestess_restina_q0368_03.htm":
			{
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "priestess_restina_q0368_06.html":
			{
				qs.exitQuest(true, true);
				htmltext = evt;
				break;
			}
			case "priestess_restina_q0368_07.html":
			{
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
		if (qs.isCreated())
		{
			htmltext = ((player.getLevel() >= MIN_LEVEL) ? "priestess_restina_q0368_01.htm" : "priestess_restina_q0368_02.html");
		}
		else if (qs.isStarted())
		{
			if (hasQuestItems(player, BLADE_STAKATO_FANG))
			{
				long count = getQuestItemsCount(player, BLADE_STAKATO_FANG);
				long bonus = (count >= 10 ? 9450 : 2000);
				giveAdena(player, (count * 250) + bonus, true);
				takeItems(player, BLADE_STAKATO_FANG, -1);
				htmltext = "priestess_restina_q0368_05.html";
			}
			else
			{
				htmltext = "priestess_restina_q0368_04.html";
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		int i;
		switch (npc.getId())
		{
			case 20795:
			case 20797:
			{
				i = 1;
				break;
			}
			default:
			{
				i = 3;
				break;
			}
		}
		
		QuestState qs = getRandomPartyMemberState(player, -1, i, npc);
		if (qs != null)
		{
			
			giveItemRandomly(qs.getPlayer(), npc, BLADE_STAKATO_FANG, 1, 0, MOBS[npc.getId()], true);
		}
	}
}
