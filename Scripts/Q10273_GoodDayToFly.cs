#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q10273_GoodDayToFly : Quest
{
	
	private const int LEKON = 32557;
	
	
	private static readonly int[] MOBS =
	{
		22614, 
		22615 
	};
	
	
	private const int MARK = 13856;
	private const int FALCON_OCARINA = 13553;
	private const int OWL_OCARINA = 13554;
	private const int SEED_OF_LIFE = 13857;
	
	
	private static readonly SkillHolder AURA_BIRD_FALCON = new SkillHolder(5982, 1);
	private static readonly SkillHolder AURA_BIRD_OWL = new SkillHolder(5983, 1);
	
	
	private const int MIN_LEVEL = 75;
	private const int MARK_COUNT = 5;
	private const int FALCON = 1;
	private const int OWL = 2;
	
	public Q10273_GoodDayToFly()
	{
		Id=10273;
		addStartNpc(LEKON);
		addTalkId(LEKON);
		addKillId(MOBS);
		registerQuestItems(MARK);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		switch (evt)
		{
			case "32557-02.htm":
			case "32557-03.htm":
			case "32557-04.htm":
			case "32557-05.htm":
			{
				return qs.isCreated() && (player.getLevel() >= MIN_LEVEL) ? evt : null;
			}
			case "32557-06.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				qs.startQuest();
				return evt;
			}
			case "32557-08.html":
			case "32557-12.html":
			{
				return qs.isCond(1) ? evt : null;
			}
			case "32557-09.html":
			{
				return transform(qs, player, FALCON, evt);
			}
			case "32557-10.html":
			{
				return transform(qs, player, OWL, evt);
			}
			case "32557-13.html":
			{
				
				int bird = qs.getInt("transform");
				if (!qs.isCond(1) || (bird == 0))
				{
					return null;
				}
				
				if (player.hasSummon())
				{
					return "32557-15.html";
				}
				
				castBird(player, bird);
				return evt;
			}
		}
		
		return null;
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
			return player.getLevel() < MIN_LEVEL ? "32557-00.html" : "32557-01.htm";
		}
		
		int bird = qs.getInt("transform");
		if (getQuestItemsCount(player, MARK) < MARK_COUNT)
		{
			return bird == 0 ? "32557-07.html" : "32557-11.html";
		}
		
		if (bird == FALCON)
		{
			giveItems(player, FALCON_OCARINA, 1);
		}
		else if (bird == OWL)
		{
			giveItems(player, OWL_OCARINA, 1);
		}
		
		giveItems(player, SEED_OF_LIFE, 1);
		addExpAndSp(player, 25160, 2525);
		qs.exitQuest(false, true);
		return "32557-14.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(killer, 1, 2, npc);
		if ((qs == null) || (qs.getInt("transform") == 0))
		{
			return;
		}
		
		Player winner = qs.getPlayer();
		long marks = getQuestItemsCount(winner, MARK);
		if (marks >= MARK_COUNT)
		{
			return;
		}
		
		giveItems(winner, MARK, 1);
		if (marks == (MARK_COUNT - 1))
		{
			qs.setCond(2, true);
			return;
		}
		
		winner.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
	
	private string transform(QuestState qs, Player player, int bird, string page)
	{
		if (!qs.isCond(1))
		{
			return null;
		}
		
		
		if (player.hasSummon())
		{
			return "32557-15.html";
		}
		
		qs.set("transform", Convert.ToString(bird));
		castBird(player, bird);
		return page;
	}
	
	private static void castBird(Player player, int bird)
	{
		(bird == FALCON ? AURA_BIRD_FALCON : AURA_BIRD_OWL).getSkill().applyEffects(player, player);
	}
}
