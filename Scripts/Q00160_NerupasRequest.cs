#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00160_NerupasRequest : Quest
{
	
	private const int NERUPA = 30370;
	private const int UNOREN = 30147;
	private const int CREAMEES = 30149;
	private const int JULIA = 30152;
	
	
	private const int SILVERY_SPIDERSILK = 1026;
	private const int UNOS_RECEIPT = 1027;
	private const int CELS_TICKET = 1028;
	private const int NIGHTSHADE_LEAF = 1029;
	
	
	private const int LESSER_HEALING_POTION = 1060;
	
	
	private const int MIN_LEVEL = 3;
	
	public Q00160_NerupasRequest()
	{
		Id=160;
		addStartNpc(NERUPA);
		addTalkId(NERUPA, UNOREN, CREAMEES, JULIA);
		registerQuestItems(SILVERY_SPIDERSILK, UNOS_RECEIPT, CELS_TICKET, NIGHTSHADE_LEAF);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs != null) && evt.Equals("nerupa_q0311_04.htm"))
		{
			qs.startQuest();
			if (!hasQuestItems(player, SILVERY_SPIDERSILK))
			{
				giveItems(player, SILVERY_SPIDERSILK, 1);
			}
			
			return evt;
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (qs.getState())
		{
			case Phase.COMPLETED:
			{
				htmltext = getAlreadyCompletedMsg(player);
				break;
			}
			case Phase.CREATED:
			{
				if (npc.getId() != NERUPA)
				{
					break;
				}
				
				if (player.getRace() != Race.ELF)
				{
					htmltext = "nerupa_q0311_00.htm";
				}
				else if (player.getLevel() < MIN_LEVEL)
				{
					htmltext = "nerupa_q0311_02.htm";
				}
				else
				{
					htmltext = "nerupa_q0311_03.htm";
				}
				break;
			}
			case Phase.STARTED:
			{
				switch (npc.getId())
				{
					case NERUPA:
					{
						if (hasAtLeastOneQuestItem(player, SILVERY_SPIDERSILK, UNOS_RECEIPT, CELS_TICKET))
						{
							htmltext = "nerupa_q0311_05.html";
						}
						else if (hasQuestItems(player, NIGHTSHADE_LEAF))
						{
							giveItems(player, LESSER_HEALING_POTION, 5);
							addExpAndSp(player, 1000, 0);
							qs.exitQuest(false, true);
							htmltext = "nerupa_q0311_06.html";
						}
						break;
					}
					case UNOREN:
					{
						if (hasQuestItems(player, SILVERY_SPIDERSILK))
						{
							takeItems(player, SILVERY_SPIDERSILK, -1);
							if (!hasQuestItems(player, UNOS_RECEIPT))
							{
								giveItems(player, UNOS_RECEIPT, 1);
							}
							
							qs.setCond(2, true);
							htmltext = "uno_q0311_01.html";
						}
						else if (hasQuestItems(player, UNOS_RECEIPT))
						{
							htmltext = "uno_q0311_02.html";
						}
						else if (hasQuestItems(player, NIGHTSHADE_LEAF))
						{
							htmltext = "uno_q0311_03.html";
						}
						break;
					}
					case CREAMEES:
					{
						if (hasQuestItems(player, UNOS_RECEIPT))
						{
							takeItems(player, UNOS_RECEIPT, -1);
							if (!hasQuestItems(player, CELS_TICKET))
							{
								giveItems(player, CELS_TICKET, 1);
							}
							
							qs.setCond(3, true);
							htmltext = "cel_q0311_01.html";
						}
						else if (hasQuestItems(player, CELS_TICKET))
						{
							htmltext = "cel_q0311_02.html";
						}
						else if (hasQuestItems(player, NIGHTSHADE_LEAF))
						{
							htmltext = "cel_q0311_03.html";
						}
						break;
					}
					case JULIA:
					{
						if (hasQuestItems(player, CELS_TICKET))
						{
							takeItems(player, CELS_TICKET, -1);
							if (!hasQuestItems(player, NIGHTSHADE_LEAF))
							{
								giveItems(player, NIGHTSHADE_LEAF, 1);
							}
							
							qs.setCond(4, true);
							htmltext = "jud_q0311_01.html";
						}
						else if (hasQuestItems(player, NIGHTSHADE_LEAF))
						{
							htmltext = "jud_q0311_02.html";
						}
						break;
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
}
