#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q10274_CollectingInTheAir : Quest
{
	
	private const int LEKON = 32557;
	
	
	private const int SCROLL = 13844;
	private const int RED = 13858;
	private const int BLUE = 13859;
	private const int GREEN = 13860;
	private const int SEED_OF_DESTRUCTION = 13728;
	
	
	
	private static readonly Dictionary<int,int> STAR_STONES = new();
	static Q10274_CollectingInTheAir()
 {
		STAR_STONES.Add(18684, RED); 
		STAR_STONES.Add(18685, RED); 
		STAR_STONES.Add(18686, RED); 
		STAR_STONES.Add(18687, BLUE); 
		STAR_STONES.Add(18688, BLUE); 
		STAR_STONES.Add(18689, BLUE); 
		STAR_STONES.Add(18690, GREEN); 
		STAR_STONES.Add(18691, GREEN); 
		STAR_STONES.Add(18692, GREEN); 
	}
	
	
	private const int MIN_LEVEL = 75;
	private const int STONE_COUNT = 8;
	private const int COLLECT_SKILL = 2630;
	
	public Q10274_CollectingInTheAir()
	{
		Id=10274;
		addStartNpc(LEKON);
		addTalkId(LEKON);
		addSkillSeeId(STAR_STONES.Keys.ToArray());
		registerQuestItems(SCROLL, RED, BLUE, GREEN);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCreated() || !canStart(player))
		{
			return null;
		}
		
		if (evt.Equals("32557-02.htm"))
		{
			return evt;
		}
		
		if (!evt.Equals("32557-03.html"))
		{
			return null;
		}
		
		qs.startQuest();
		giveItems(player, SCROLL, STONE_COUNT);
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCompleted())
		{
			return "32557-0a.html";
		}
		
		if (qs.isCreated())
		{
			return canStart(player) ? "32557-01.htm" : "32557-00.html";
		}
		
		long stones = getQuestItemsCount(player, RED, BLUE, GREEN);
		if (stones < STONE_COUNT)
		{
			
			return stones == 0 ? "32557-04.html" : "32557-06.html";
		}
		
		giveItems(player, SEED_OF_DESTRUCTION, 1);
		addExpAndSp(player, 25160, 2525);
		qs.exitQuest(false, true);
		return "32557-05.html";
	}
	
	
	public override void onSkillSee(Npc npc, Player caster, Skill skill, List<object> targets, bool isSummon)
	{
		QuestState qs = getQuestState(caster, false);
		if ((qs == null) || !qs.isCond(1) || (skill.getId() != COLLECT_SKILL))
		{
			return;
		}
		
		giveItems(caster, STAR_STONES[npc.getId()], 1);
		caster.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		npc.doDie(caster);
	}
	
	private static bool canStart(Player player)
	{
		QuestState previous = player.getQuestState("Q10273_GoodDayToFly");
		return (player.getLevel() >= MIN_LEVEL) && (previous != null) && previous.isCompleted();
	}
}
