#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class KetraOrcSupport : NpcScript
{
	internal class BuffsData
	{
		private int _skill;
		private int _cost;
		
		public BuffsData(int skill, int cost)
		{
			_skill = skill;
			_cost = cost;
		}
		
		public Skill getSkill()
		{
			return new Skill(_skill, 1);
		}
		
		public int getCost()
		{
			return _cost;
		}
	}
	
	
	private const int KADUN = 31370; 
	private const int WAHKAN = 31371; 
	private const int ASEFA = 31372; 
	private const int ATAN = 31373; 
	private const int JAFF = 31374; 
	private const int JUMARA = 31375; 
	private const int KURFA = 31376; 
	
	
	private const int HORN = 7186;
	private static readonly int[] KETRA_MARKS =
	{
		7211, 
		7212, 
		7213, 
		7214, 
		7215, 
	};
	
	
	private static readonly Dictionary<int, BuffsData> BUFF = new();
	static KetraOrcSupport()
 {
		BUFF.Add(1, new BuffsData(4359, 2)); 
		BUFF.Add(2, new BuffsData(4360, 2)); 
		BUFF.Add(3, new BuffsData(4345, 3)); 
		BUFF.Add(4, new BuffsData(4355, 3)); 
		BUFF.Add(5, new BuffsData(4352, 3)); 
		BUFF.Add(6, new BuffsData(4354, 3)); 
		BUFF.Add(7, new BuffsData(4356, 6)); 
		BUFF.Add(8, new BuffsData(4357, 6)); 
	}
	
	
	private KetraOrcSupport()
	{
		addGreetingId(KADUN, WAHKAN, ASEFA, ATAN, JAFF, JUMARA, KURFA);
		addTalkId(ASEFA, KURFA, JAFF);
		addStartNpc(KURFA, JAFF);
	}
	
	
	private int getAllianceLevel(Player player)
	{
		for (int i = 0; i < KETRA_MARKS.Length; i++)
		{
			if (hasQuestItems(player, KETRA_MARKS[i]))
			{
				return i + 1;
			}
		}
		
		return 0;
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		if (int.TryParse(evt,out var choice) && BUFF.ContainsKey(choice))
		{
			BuffsData buff = BUFF[int.Parse(evt)];
			if (getQuestItemsCount(player, HORN) >= buff.getCost())
			{
				takeItems(player, HORN, buff.getCost());
				npc.setTarget(player);
				npc.doCast(buff.getSkill());
				npc.setCurrentHpMp(npc.getMaxHp(), npc.getMaxMp());
			}
			else
			{
				htmltext = "31372-02.html";
			}
		}
		else if(evt=="TELEPORT"||evt.StartsWith("travel_"))
            return AllianceTravel.Visit(this,npc,player,getAllianceLevel(player),evt);
        return htmltext;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string htmltext = getNoQuestMsg(player);
		int AllianceLevel = getAllianceLevel(player);
		switch (npc.getId())
		{
			case KADUN:
			{
				htmltext = (AllianceLevel > 0) ? "31370-friend.html" : "31370-no.html";
				break;
			}
			case WAHKAN:
			{
				htmltext = (AllianceLevel > 0) ? "31371-friend.html" : "31371-no.html";
				break;
			}
			case ASEFA:
			{
				htmltext = (AllianceLevel > 0) ? (AllianceLevel < 3) ? "31372-01.html" : "31372-04.html" : "31372-03.html";
				break;
			}
			case ATAN:
			{
				htmltext = (AllianceLevel > 0) ? "31373-friend.html" : "31373-no.html";
				break;
			}
			case JAFF:
			{
				htmltext = (AllianceLevel > 0) ? (AllianceLevel == 1) ? "31374-01.html" : "31374-02.html" : "31374-no.html";
				break;
			}
			case JUMARA:
			{
				switch (AllianceLevel)
				{
					case 1:
					case 2:
					{
						htmltext = "31375-01.html";
						break;
					}
					case 3:
					case 4:
					{
						htmltext = "31375-02.html";
						break;
					}
					case 5:
					{
						htmltext = "31375-03.html";
						break;
					}
					default:
					{
						htmltext = "31375-no.html";
						break;
					}
				}
				break;
			}
			case KURFA:
			{
				switch (AllianceLevel)
				{
					case 1:
					case 2:
					case 3:
					{
						htmltext = "31376-01.html";
						break;
					}
					case 4:
					{
						htmltext = "31376-02.html";
						break;
					}
					case 5:
					{
						htmltext = "31376-03.html";
						break;
					}
					default:
					{
						htmltext = "31376-no.html";
						break;
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	
}
