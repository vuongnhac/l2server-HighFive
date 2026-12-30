#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00624_TheFinestIngredientsPart1 : Quest
{
	
	private const int JEREMY = 31521;
	
	
	private const int TRUNK_OF_NEPENTHES = 7202;
	private const int FOOT_OF_BANDERSNATCHLING = 7203;
	private const int SECRET_SPICE = 7204;
	
	
	private const int ICE_CRYSTAL = 7080;
	private const int SOY_SAUCE_JAR = 7205;
	
	
	private const int MIN_LEVEL = 73;
	private static readonly Dictionary<int,int> MONSTER_DROPS = new();
	static Q00624_TheFinestIngredientsPart1()
 {
		MONSTER_DROPS.Add(21314, FOOT_OF_BANDERSNATCHLING); 
		MONSTER_DROPS.Add(21317, SECRET_SPICE); 
		MONSTER_DROPS.Add(21319, TRUNK_OF_NEPENTHES); 
		MONSTER_DROPS.Add(21321, SECRET_SPICE); 
	}
	
	public Q00624_TheFinestIngredientsPart1()
	{
		Id=624;
		addStartNpc(JEREMY);
		addTalkId(JEREMY);
		addKillId(MONSTER_DROPS.Keys.ToArray());
		registerQuestItems(TRUNK_OF_NEPENTHES, FOOT_OF_BANDERSNATCHLING, SECRET_SPICE);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("31521-02.htm"))
		{
			if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
			{
				return null;
			}
			
			qs.startQuest();
			return evt;
		}
		
		if (!evt.Equals("31521-05.html"))
		{
			return null;
		}
		
		if (!qs.isCond(2) || (getQuestItemsCount(player, getRegisteredItemIds()) != 150))
		{
			return "31521-06.html";
		}
		
		giveItems(player, ICE_CRYSTAL, 1);
		giveItems(player, SOY_SAUCE_JAR, 1);
		qs.exitQuest(true, true);
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			htmltext = (player.getLevel() >= MIN_LEVEL) ? "31521-01.htm" : "31521-00.htm";
		}
		else if (qs.isCond(1))
		{
			htmltext = "31521-03.html";
		}
		else if (qs.isCond(2))
		{
			htmltext = "31521-04.html";
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		Player partyMember = getRandomPartyMember(killer, 1);
		if ((partyMember == null) || !partyMember.isInsideRadius3D(npc, 1500))
		{
			return;
		}
		
		int item = MONSTER_DROPS[npc.getId()];
		if (getQuestItemsCount(partyMember, item) >= 50)
		{
			return;
		}
		
		giveItems(partyMember, item, 1);
		
		
		if (getQuestItemsCount(partyMember, getRegisteredItemIds()) == 150)
		{
			getQuestState(partyMember, false).setCond(2, true);
			return;
		}
		
		partyMember.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
}
