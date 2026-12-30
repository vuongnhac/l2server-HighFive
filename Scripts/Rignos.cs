#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Rignos : NpcScript
{
	
	private const int RIGNOS = 32349; 
	
	
	private const int STAMP = 10013; 
	private const int KEY = 9694; 
	
	
	private static readonly SkillHolder TIMER = new SkillHolder(5239, 5); 
	
	private const int MIN_LV = 78;
	
	
	private Rignos()
	{
		addStartNpc(RIGNOS);
		addTalkId(RIGNOS);
		addGreetingId(RIGNOS);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		switch (evt)
		{
			case "32349-03.html":
			{
				return evt;
			}
			case "startRace":
			{
				if (npc.isScriptValue(0))
				{
					npc.setScriptValue(1);
					startScriptTimer("TIME_OUT", 1800000, npc);
					
					Skill skill = TIMER.getSkill();
					skill.applyEffects(player, player);
					if (player.hasSummon())
					{
						Npc summon = player.Summon;
						skill.applyEffects(summon, summon);
					}
					
					if (hasQuestItems(player, STAMP))
					{
						takeItems(player, STAMP, -1);
					}
				}
				break;
			}
			case "exchange":
			{
				if (getQuestItemsCount(player, STAMP) >= 4)
				{
					giveItems(player, KEY, 3);
					takeItems(player, STAMP, -1);
				}
				break;
			}
		}
		
		return null;
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		switch (evt)
		{
			case "TIME_OUT":
			{
				npc.setScriptValue(0);
				break;
			}
			default:
			{
				break;
			}
		}
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string htmltext = (npc.isScriptValue(0) && (player.getLevel() >= MIN_LV)) ? "32349.html" : "32349-02.html";
		if (getQuestItemsCount(player, STAMP) >= 4)
		{
			htmltext = "32349-01.html";
		}
		
		return htmltext;
	}
	
	
	
}
