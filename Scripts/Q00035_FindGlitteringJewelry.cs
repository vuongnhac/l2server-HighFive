#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00035_FindGlitteringJewelry : Quest
{
	
	private const int ELLIE = 30091;
	private const int FELTON = 30879;
	
	
	private const int ALLIGATOR = 20135;
	
	
	private const int SILVER_NUGGET = 1873;
	private const int ORIHARUKON = 1893;
	private const int THONS = 4044;
	private const int JEWEL_BOX = 7077;
	private const int ROUGH_JEWEL = 7162;
	
	
	private const int MIN_LEVEL = 60;
	private const int JEWEL_COUNT = 10;
	private const int ORIHARUKON_COUNT = 5;
	private const int NUGGET_COUNT = 500;
	private const int THONS_COUNT = 150;
	
	public Q00035_FindGlitteringJewelry()
	{
		Id=35;
		addStartNpc(ELLIE);
		addTalkId(ELLIE, FELTON);
		addKillId(ALLIGATOR);
		registerQuestItems(ROUGH_JEWEL);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = evt;
		switch (evt)
		{
			case "30091-03.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				qs.startQuest();
				break;
			}
			case "30879-02.html":
			{
				if (!qs.isCond(1))
				{
					return null;
				}
				
				qs.setCond(2, true);
				break;
			}
			case "30091-07.html":
			{
				if (!qs.isCond(3))
				{
					return null;
				}
				
				if (getQuestItemsCount(player, ROUGH_JEWEL) < JEWEL_COUNT)
				{
					return "30091-08.html";
				}
				
				takeItems(player, ROUGH_JEWEL, JEWEL_COUNT);
				qs.setCond(4, true);
				break;
			}
			case "30091-11.html":
			{
				if (!qs.isCond(4))
				{
					return null;
				}
				
				if ((getQuestItemsCount(player, ORIHARUKON) >= ORIHARUKON_COUNT) && (getQuestItemsCount(player, SILVER_NUGGET) >= NUGGET_COUNT) && (getQuestItemsCount(player, THONS) >= THONS_COUNT))
				{
					takeItems(player, ORIHARUKON, ORIHARUKON_COUNT);
					takeItems(player, SILVER_NUGGET, NUGGET_COUNT);
					takeItems(player, THONS, THONS_COUNT);
					giveItems(player, JEWEL_BOX, 1);
					qs.exitQuest(false, true);
				}
				else
				{
					htmltext = "30091-12.html";
				}
				break;
			}
			default:
			{
				htmltext = null;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (npc.getId())
		{
			case ELLIE:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = (player.getLevel() >= MIN_LEVEL) ? "30091-01.htm" : "30091-02.html";
						break;
					}
					case Phase.STARTED:
					{
						switch (qs.getCond())
						{
							case 1:
							{
								htmltext = "30091-04.html";
								break;
							}
							case 3:
							{
								htmltext = (getQuestItemsCount(player, ROUGH_JEWEL) >= JEWEL_COUNT) ? "30091-06.html" : "30091-05.html";
								break;
							}
							case 4:
							{
								htmltext = ((getQuestItemsCount(player, ORIHARUKON) >= ORIHARUKON_COUNT) && (getQuestItemsCount(player, SILVER_NUGGET) >= NUGGET_COUNT) && (getQuestItemsCount(player, THONS) >= THONS_COUNT)) ? "30091-09.html" : "30091-10.html";
								break;
							}
						}
						break;
					}
					case Phase.COMPLETED:
					{
						htmltext = getAlreadyCompletedMsg(player);
						break;
					}
				}
				break;
			}
			case FELTON:
			{
				if (qs.isStarted())
				{
					if (qs.isCond(1))
					{
						htmltext = "30879-01.html";
					}
					else if (qs.isCond(2))
					{
						htmltext = "30879-03.html";
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		Player member = getRandomPartyMember(player, 2);
		if ((member != null) && getRandomBoolean())
		{
			giveItems(member, ROUGH_JEWEL, 1);
			if (getQuestItemsCount(member, ROUGH_JEWEL) >= JEWEL_COUNT)
			{
				getQuestState(member, false).setCond(3, true);
			}
			else
			{
				member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			}
		}
	}
}
