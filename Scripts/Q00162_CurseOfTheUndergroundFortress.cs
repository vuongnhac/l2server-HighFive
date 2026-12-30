#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00162_CurseOfTheUndergroundFortress : Quest
{
	
	private const int UNOREN = 30147;
	
	
	private static readonly Dictionary<int,int> MONSTERS_SKULLS = new();
	private static readonly Dictionary<int,int> MONSTERS_BONES = new();
	static Q00162_CurseOfTheUndergroundFortress()
 {
		MONSTERS_SKULLS.Add(20033, 25); 
		MONSTERS_SKULLS.Add(20345, 26); 
		MONSTERS_SKULLS.Add(20371, 23); 
		MONSTERS_BONES.Add(20463, 25); 
		MONSTERS_BONES.Add(20464, 23); 
		MONSTERS_BONES.Add(20504, 26); 
	}
	
	
	private const int BONE_SHIELD = 625;
	private const int BONE_FRAGMENT = 1158;
	private const int ELF_SKULL = 1159;
	
	
	private const int MIN_LEVEL = 12;
	private const int REQUIRED_COUNT = 13;
	
	public Q00162_CurseOfTheUndergroundFortress()
	{
		Id=162;
		addStartNpc(UNOREN);
		addTalkId(UNOREN);
		addKillId(MONSTERS_SKULLS.Keys.ToArray());
		addKillId(MONSTERS_BONES.Keys.ToArray());
		registerQuestItems(BONE_FRAGMENT, ELF_SKULL);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("uno_q0314_04.htm"))
		{
			qs.startQuest();
			return evt;
		}
		
		return evt.Equals("uno_q0314_03.htm") ? evt : null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				htmltext = (player.getRace() != Race.DARK_ELF) ? (player.getLevel() >= MIN_LEVEL) ? "uno_q0314_02.htm" : "uno_q0314_01.htm" : "uno_q0314_00.htm";
				break;
			}
			case Phase.STARTED:
			{
				if ((getQuestItemsCount(player, BONE_FRAGMENT) + getQuestItemsCount(player, ELF_SKULL)) >= REQUIRED_COUNT)
				{
					giveItems(player, BONE_SHIELD, 1);
					addExpAndSp(player, 22652, 1004);
					giveAdena(player, 24000, true);
					qs.exitQuest(false, true);
					htmltext = "uno_q0314_06.html";
				}
				else
				{
					htmltext = "uno_q0314_05.html";
				}
				break;
			}
			case Phase.COMPLETED:
			{
				htmltext = getAlreadyCompletedMsg(player);
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isCond(1))
		{
			return;
		}
		
		int npcId = npc.getId();
		if (MONSTERS_SKULLS.TryGetValue(npcId,out var skullChance))
		{
			long skulls = getQuestItemsCount(killer, ELF_SKULL);
			if ((getRandom(100) < skullChance) && (skulls < 3))
			{
				giveItems(killer, ELF_SKULL, 1);
				if (((++skulls) >= 3) && (getQuestItemsCount(killer, BONE_FRAGMENT) >= 10))
				{
					qs.setCond(2, true);
				}
				else
				{
					killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
				}
			}
			
			return;
		}
		
		if (!MONSTERS_BONES.TryGetValue(npcId,out var boneChance))
		{
			return;
		}
		
		long bones = getQuestItemsCount(killer, BONE_FRAGMENT);
		if ((getRandom(100) < boneChance) && (bones < 10))
		{
			giveItems(killer, BONE_FRAGMENT, 1);
			if (((++bones) >= 10) && (getQuestItemsCount(killer, ELF_SKULL) >= 3))
			{
				qs.setCond(2, true);
			}
			else
			{
				killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			}
		}
	}
}
