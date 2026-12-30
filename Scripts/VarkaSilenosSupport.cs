#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class VarkaSilenosSupport : NpcScript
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
	
	
	private const int ASHAS = 31377; 
	private const int NARAN = 31378; 
	private const int UDAN = 31379; 
	private const int DIYABU = 31380; 
	private const int HAGOS = 31381; 
	private const int SHIKON = 31382; 
	private const int TERANU = 31383; 
	
	
	private const int SEED = 7187;
	private static readonly int[] VARKA_MARKS =
	{
		7221, 
		7222, 
		7223, 
		7224, 
		7225, 
	};
	
	
	private static readonly Dictionary<int, BuffsData> BUFF = new();
	static VarkaSilenosSupport()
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
	
	
	private VarkaSilenosSupport()
	{
		addGreetingId(ASHAS, NARAN, UDAN, DIYABU, HAGOS, SHIKON, TERANU);
		addTalkId(UDAN, HAGOS, TERANU);
		addStartNpc(HAGOS, TERANU);
	}
	
	
	private int getAllianceLevel(Player player)
	{
		for (int i = 0; i < VARKA_MARKS.Length; i++)
		{
			if (hasQuestItems(player, VARKA_MARKS[i]))
			{
				return -(i + 1);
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
			if (getQuestItemsCount(player, SEED) >= buff.getCost())
			{
				takeItems(player, SEED, buff.getCost());
				npc.setTarget(player);
				npc.doCast(buff.getSkill());
				npc.setCurrentHpMp(npc.getMaxHp(), npc.getMaxMp());
			}
			else
			{
				htmltext = "31379-02.html";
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
			case ASHAS:
			{
				htmltext = (AllianceLevel < 0) ? "31377-friend.html" : "31377-no.html";
				break;
			}
			case NARAN:
			{
				htmltext = (AllianceLevel < 0) ? "31378-friend.html" : "31378-no.html";
				break;
			}
			case UDAN:
			{
				htmltext = (AllianceLevel < 0) ? (AllianceLevel > -3) ? "31379-01.html" : "31379-04.html" : "31379-03.html";
				break;
			}
			case DIYABU:
			{
				htmltext = (AllianceLevel < 0) ? "31380-friend.html" : "31380-no.html";
				break;
			}
			case HAGOS:
			{
				htmltext = (AllianceLevel < 0) ? (AllianceLevel == -1) ? "31381-01.html" : "31381-02.html" : "31381-no.html";
				break;
			}
			case SHIKON:
			{
				switch (AllianceLevel)
				{
					case -1:
					case -2:
					{
						htmltext = "31382-01.html";
						break;
					}
					case -3:
					case -4:
					{
						htmltext = "31382-02.html";
						break;
					}
					case -5:
					{
						htmltext = "31382-03.html";
						break;
					}
					default:
					{
						htmltext = "31382-no.html";
						break;
					}
				}
				break;
			}
			case TERANU:
			{
				switch (AllianceLevel)
				{
					case -1:
					case -2:
					case -3:
					{
						htmltext = "31383-01.html";
						break;
					}
					case -4:
					{
						htmltext = "31383-02.html";
						break;
					}
					case -5:
					{
						htmltext = "31383-03.html";
						break;
					}
					default:
					{
						htmltext = "31383-no.html";
						break;
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	
}
