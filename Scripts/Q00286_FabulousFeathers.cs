#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00286_FabulousFeathers : Quest
{
	
	private const int ERINU = 32164;
	
	
	private static readonly ItemHolder COMMANDERS_FEATHER = new ItemHolder(9746, 80);
	
	
	private static readonly Dictionary<int, Double> MOB_DROP_CHANCES = new();
	static Q00286_FabulousFeathers()
 {
		MOB_DROP_CHANCES.Add(22251, 0.748); 
		MOB_DROP_CHANCES.Add(22253, 0.772); 
		MOB_DROP_CHANCES.Add(22254, 0.772); 
		MOB_DROP_CHANCES.Add(22255, 0.796); 
		MOB_DROP_CHANCES.Add(22256, 0.952); 
	}
	
	
	private const int MIN_LEVEL = 17;
	
	public Q00286_FabulousFeathers()
	{
		Id=286;
		addStartNpc(ERINU);
		addTalkId(ERINU);
		addKillId(MOB_DROP_CHANCES.Keys.ToArray());
		registerQuestItems(COMMANDERS_FEATHER.getId());
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("32164-03.htm"))
		{
			if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
			{
				return null;
			}
			
			qs.startQuest();
			return evt;
		}
		
		if (evt.Equals("32164-06.html"))
		{
			if (!qs.isCond(2) || !hasItem(player, COMMANDERS_FEATHER))
			{
				return "32164-07.html";
			}
			
			takeItem(player, COMMANDERS_FEATHER);
			giveAdena(player, 4160, true);
			qs.exitQuest(true, true);
			return evt;
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			return (player.getLevel() >= MIN_LEVEL) ? "32164-01.htm" : "32164-02.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		return (qs.isCond(2) && hasItem(player, COMMANDERS_FEATHER)) ? "32164-04.html" : "32164-05.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(killer, 1, 2, npc);
		if ((qs != null) && giveItemRandomly(qs.getPlayer(), npc, COMMANDERS_FEATHER.getId(), 1, COMMANDERS_FEATHER.getCount(), MOB_DROP_CHANCES[npc.getId()], true))
		{
			qs.setCond(2);
		}
	}
}
