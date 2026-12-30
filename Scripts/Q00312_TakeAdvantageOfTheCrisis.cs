#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00312_TakeAdvantageOfTheCrisis : Quest
{
	
	private const int FILAUR = 30535;
	
	
	private static readonly Dictionary<int,int> MOBS = new();
	static Q00312_TakeAdvantageOfTheCrisis()
 {
		MOBS.Add(22678, 291); 
		MOBS.Add(22679, 596); 
		MOBS.Add(22680, 610); 
		MOBS.Add(22681, 626); 
		MOBS.Add(22682, 692); 
		MOBS.Add(22683, 650); 
		MOBS.Add(22684, 310); 
		MOBS.Add(22685, 626); 
		MOBS.Add(22686, 626); 
		MOBS.Add(22687, 308); 
		MOBS.Add(22688, 416); 
		MOBS.Add(22689, 212); 
		MOBS.Add(22690, 748); 
	}
	
	
	private const int MINERAL_FRAGMENT = 14875;
	
	
	private const int MIN_LEVEL = 80;
	
	public Q00312_TakeAdvantageOfTheCrisis()
	{
		Id=312;
		addStartNpc(FILAUR);
		addTalkId(FILAUR);
		addKillId(MOBS.Keys.ToArray());
		registerQuestItems(MINERAL_FRAGMENT);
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
			case "elder_filaur_q0312_01a.html":
			case "elder_filaur_q0312_01b.html":
			case "elder_filaur_q0312_01c.html":
			{
				break;
			}
			case "elder_filaur_q0312_03.htm":
			{
				if (!qs.isCreated())
				{
					return null;
				}
				break;
			}
			case "elder_filaur_q0312_04.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				qs.startQuest();
				break;
			}
			case "elder_filaur_q0312_08.html":
			{
				if (!qs.isCond(1))
				{
					return null;
				}
				break;
			}
			case "elder_filaur_q0312_09.html":
			{
				
				if (!qs.isCond(1) || !hasQuestItems(player, MINERAL_FRAGMENT))
				{
					return null;
				}
				
				qs.exitQuest(true, true);
				break;
			}
			case "elder_filaur_q0312_10.html":
			{
				if (!qs.isCond(1))
				{
					return null;
				}
				
				qs.exitQuest(true, true);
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
		if (qs.isCreated())
		{
			htmltext = (player.getLevel() >= MIN_LEVEL) ? "elder_filaur_q0312_01.htm" : "elder_filaur_q0312_02.htm";
		}
		else if (qs.isStarted())
		{
			htmltext = hasQuestItems(player, MINERAL_FRAGMENT) ? "elder_filaur_q0312_06.html" : "elder_filaur_q0312_05.html";
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		Player member = getRandomPartyMember(player, 1);
		if ((member != null) && (getRandom(1000) < MOBS[npc.getId()]))
		{
			giveItems(member, MINERAL_FRAGMENT, 1);
			member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
