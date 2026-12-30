#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00073_SagaOfTheDuelist : AbstractSagaQuest
{
	
	private const int TUNATUN = 31537;
	private const int TOPQUALITYMEAT = 7546;
	
	public Q00073_SagaOfTheDuelist() : base(73) {
		_npc = new int[]
		{
			30849,
			31624,
			31226,
			31331,
			31639,
			31646,
			31647,
			31653,
			31654,
			31655,
			31656,
			31277
		};
		_items = new int[]
		{
			7080,
			7537,
			7081,
			7488,
			7271,
			7302,
			7333,
			7364,
			7395,
			7426,
			7096,
			7546
		};
		_mob = new int[]
		{
			27289,
			27222,
			27281
		};
		_classId = new int[]
		{
			88
		};
		_prevClass = new int[]
		{
			0x02
		};
		_npcSpawnLocations = new Location[]
		{
			new Location(162898, -76492, -3096),
			new Location(47429, -56923, -2383),
			new Location(47391, -56929, -2370)
		};
		_text = new string[]
		{
			"PLAYERNAME! Pursued to here! However, I jumped out of the Banshouren boundaries! You look at the giant as the sign of power!",
			"... Oh ... good! So it was ... let's begin!",
			"I do not have the patience ..! I have been a giant force ...! Cough chatter ah ah ah!",
			"Paying homage to those who disrupt the orderly will be PLAYERNAME's death!",
			"Now, my soul freed from the shackles of the millennium, Halixia, to the back side I come ...",
			"Why do you interfere others' battles?",
			"This is a waste of time.. Say goodbye...!",
			"...That is the enemy",
			"...Goodness! PLAYERNAME you are still looking?",
			"PLAYERNAME ... Not just to whom the victory. Only personnel involved in the fighting are eligible to share in the victory.",
			"Your sword is not an ornament. Don't you think, PLAYERNAME?",
			"Goodness! I no longer sense a battle there now.",
			"let...",
			"Only engaged in the battle to bar their choice. Perhaps you should regret.",
			"The human nation was foolish to try and fight a giant's strength.",
			"Must...Retreat... Too...Strong.",
			"PLAYERNAME. Defeat...by...retaining...and...Mo...Hacker",
			"....! Fight...Defeat...It...Fight...Defeat...It..."
		};
		registerNPCs();
		
		addTalkId(TUNATUN);
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		if (npc.getId() == TUNATUN)
		{
			string htmltext = getNoQuestMsg(player);
			QuestState qs = getQuestState(player, false);
			if ((qs != null) && qs.isCond(3))
			{
				if (!hasQuestItems(player, TOPQUALITYMEAT))
				{
					giveItems(player, TOPQUALITYMEAT, 1);
					return "tunatun_01.htm";
				}
				
				return "tunatun_02.htm";
			}
			
			return htmltext;
		}
		
		return base.onTalk(npc, player);
	}
}
