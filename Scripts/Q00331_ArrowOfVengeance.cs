#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00331_ArrowOfVengeance : Quest
{
	
	private const int BELTON = 30125;
	
	
	private const int HARPY_FEATHER = 1452;
	private const int MEDUSA_VENOM = 1453;
	private const int WYRMS_TOOTH = 1454;
	
	
	private const int HARPY = 20145;
	private const int MEDUSA = 20158;
	private const int WYRM = 20176;
	private static readonly Dictionary<int,int> MONSTERS = new();
	static Q00331_ArrowOfVengeance()
 {
		MONSTERS.Add(HARPY, 59);
		MONSTERS.Add(MEDUSA, 61);
		MONSTERS.Add(WYRM, 60);
	}
	
	
	private const int MIN_LEVEL = 32;
	private const int HARPY_FEATHER_ADENA = 78;
	private const int MEDUSA_VENOM_ADENA = 88;
	private const int WYRMS_TOOTH_ADENA = 92;
	private const int BONUS = 3100;
	private const int BONUS_COUNT = 10;
	
	public Q00331_ArrowOfVengeance()
	{
		Id=331;
		addStartNpc(BELTON);
		addTalkId(BELTON);
		addKillId(MONSTERS.Keys.ToArray());
		registerQuestItems(HARPY_FEATHER, MEDUSA_VENOM, WYRMS_TOOTH);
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
			case "beltkem_q0331_03.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "beltkem_q0331_06.html":
			{
				qs.exitQuest(true, true);
				htmltext = evt;
				break;
			}
			case "beltkem_q0331_07.html":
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
		if (qs.isCreated())
		{
			return player.getLevel() < MIN_LEVEL ? "beltkem_q0331_01.htm" : "beltkem_q0331_02.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		long harpyFeathers = getQuestItemsCount(player, HARPY_FEATHER);
		long medusaVenoms = getQuestItemsCount(player, MEDUSA_VENOM);
		long wyrmsTeeth = getQuestItemsCount(player, WYRMS_TOOTH);
		long total = harpyFeathers + medusaVenoms + wyrmsTeeth;
		if (total == 0)
		{
			return "beltkem_q0331_04.html";
		}
		
		giveAdena(player, ((harpyFeathers * HARPY_FEATHER_ADENA) + (medusaVenoms * MEDUSA_VENOM_ADENA) + (wyrmsTeeth * WYRMS_TOOTH_ADENA) + ((total >= BONUS_COUNT) ? BONUS : 0)), true);
		takeItems(player, -1, HARPY_FEATHER, MEDUSA_VENOM, WYRMS_TOOTH);
		return "beltkem_q0331_05.html";
	}
	
	
	public override void onKill(Npc npc, Player player, bool isPet)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isStarted() || !LocationUtil.checkIfInRange(1500, npc, player, false))
		{
			return;
		}
		
		int npcId = npc.getId();
		if (getRandom(100) >= MONSTERS[npcId])
		{
			return;
		}
		
		switch (npcId)
		{
			case HARPY:
			{
				giveItems(player, HARPY_FEATHER, 1);
				break;
			}
			case MEDUSA:
			{
				giveItems(player, MEDUSA_VENOM, 1);
				break;
			}
			case WYRM:
			{
				giveItems(player, WYRMS_TOOTH, 1);
				break;
			}
		}
		
		player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
}
