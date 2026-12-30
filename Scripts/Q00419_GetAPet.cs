#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00419_GetAPet : Quest
{
	
	private const int GUARD_METTY = 30072;
	private const int ACCESSORY_MERCHANT_ELICE = 30091;
	private const int GATEKEEPER_BELLA = 30256;
	private const int PET_MENAGER_MARTIN = 30731;
	
	
	private const int ANIMAL_LOVERS_LIST = 3417;
	private const int ANIMAL_SLAYERS_1ST_LIST = 3418;
	private const int ANIMAL_SLAYERS_2ND_LIST = 3419;
	private const int ANIMAL_SLAYERS_3RD_LIST = 3420;
	private const int ANIMAL_SLAYERS_4TH_LIST = 3421;
	private const int ANIMAL_SLAYERS_5TH_LIST = 3422;
	private const int BLOODY_FANG = 3423;
	private const int BLOODY_CLAW = 3424;
	private const int BLOODY_NAIL = 3425;
	private const int BLOODY_KASHA_FANG = 3426;
	private const int BLOODY_TARANTULA_NAIL = 3427;
	private const int ANIMAL_SLAYERS_LIST = 10164;
	private const int BLOODY_RED_CLAW = 10165;
	
	
	private const int WOLF_COLLAR = 2375;
	
	
	private const int LESSER_DARK_HORROR = 20025;
	private const int PROWLER = 20034;
	private const int GIANT_SPIDER = 20103;
	private const int DARK_HORROR = 20105;
	private const int TALON_SPIDER = 20106;
	private const int BLADE_SPIDER = 20108;
	private const int HOOK_SPIDER = 20308;
	private const int HUNTER_TARANTULA = 20403;
	private const int CRIMSON_SPIDER = 20460;
	private const int PINCER_SPIDER = 20466;
	private const int KASHA_SPIDER = 20474;
	private const int KASHA_FANG_SPIDER = 20476;
	private const int KASHA_BLADE_SPIDER = 20478;
	private const int PLUNDER_TARANTULA = 20508;
	private const int CRIMSON_SPIDER2 = 22244;
	
	
	private const int MIN_LEVEL = 15;
	
	
	private static readonly Dictionary<int, string> LINKS = new();
	static Q00419_GetAPet()
 {
		LINKS.Add(1110001, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">Can be used for item transportation.</a><br>");
		LINKS.Add(1110002, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">Can help during hunting by assisting in attacks.</a><br>");
		LINKS.Add(1110003, "<a action=\"bypass -h Script Q00419_GetAPet QUESTIONS\">Can be sent to the village to buy items.</a><br>");
		LINKS.Add(1110004, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">Can be traded or sold to a new owner for adena.</a><br>");
		LINKS.Add(1110005, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">None of the above.</a><br>");
		LINKS.Add(1110006, "<a action=\"bypass -h Script Q00419_GetAPet QUESTIONS\">When taking down a monster, always have a pet's company.</a><br>");
		LINKS.Add(1110007, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">Tell your pet to pick up items.</a><br>");
		LINKS.Add(1110008, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">Tell your pet to attack monsters first.</a><br>");
		LINKS.Add(1110009, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">Let your pet do what it wants.</a><br>");
		LINKS.Add(1110010, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">None of the above.</a><br>");
		LINKS.Add(1110011, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">10 hours</a><br>");
		LINKS.Add(1110012, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">15 hours</a><br>");
		LINKS.Add(1110013, "<a action=\"bypass -h Script Q00419_GetAPet QUESTIONS\">It won't disappear.</a><br>");
		LINKS.Add(1110014, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">25 hours</a><br>");
		LINKS.Add(1110015, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">None of the above.</a><br>");
		LINKS.Add(1110016, "<a action=\"bypass -h Script Q00419_GetAPet QUESTIONS\">Dire Wolf</a><br>");
		LINKS.Add(1110017, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">Air Wolf</a><br>");
		LINKS.Add(1110018, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">Turek Wolf</a><br>");
		LINKS.Add(1110019, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">Kasha Wolf</a><br>");
		LINKS.Add(1110020, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">None of the above.</a><br>");
		LINKS.Add(1110021, "<a action=\"bypass -h Script Q00419_GetAPet QUESTIONS\">It's tail is always pointing straight down.</a><br>");
		LINKS.Add(1110022, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">It's tail is always curled up.</a><br>");
		LINKS.Add(1110023, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">It's tail is always wagging back and forth.</a><br>");
		LINKS.Add(1110024, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">What are you talking about?! A wolf doesn't have a tail.</a><br>");
		LINKS.Add(1110025, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">None of the above.</a><br>");
		LINKS.Add(1110026, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">Raccoon</a><br>");
		LINKS.Add(1110027, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">Jackal</a><br>");
		LINKS.Add(1110028, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">Fox</a><br>");
		LINKS.Add(1110029, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">Shepherd Dog</a><br>");
		LINKS.Add(1110030, "<a action=\"bypass -h Script Q00419_GetAPet QUESTIONS\">None of the above.</a><br>");
		LINKS.Add(1110031, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">1.4 km</a><br>");
		LINKS.Add(1110032, "<a action=\"bypass -h Script Q00419_GetAPet QUESTIONS\">2.4 km</a><br>");
		LINKS.Add(1110033, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">3.4 km</a><br>");
		LINKS.Add(1110034, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">4.4 km</a><br>");
		LINKS.Add(1110035, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">None of the above.</a><br>");
		LINKS.Add(1110036, "<a action=\"bypass -h Script Q00419_GetAPet QUESTIONS\">Male</a><br>");
		LINKS.Add(1110037, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">Female</a><br>");
		LINKS.Add(1110038, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">A baby that was born last year</a><br>");
		LINKS.Add(1110039, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">A baby that was born two years ago</a><br>");
		LINKS.Add(1110040, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">None of the above.</a><br>");
		LINKS.Add(1110041, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">Goat</a><br>");
		LINKS.Add(1110042, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">Meat of a dead animal</a><br>");
		LINKS.Add(1110043, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">Berries</a><br>");
		LINKS.Add(1110044, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">Wild Bird</a><br>");
		LINKS.Add(1110045, "<a action=\"bypass -h Script Q00419_GetAPet QUESTIONS\">None of the above.</a><br>");
		LINKS.Add(1110046, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">Breeding season is January-February.</a><br>");
		LINKS.Add(1110047, "<a action=\"bypass -h Script Q00419_GetAPet QUESTIONS\">Pregnancy is nine months.</a><br>");
		LINKS.Add(1110048, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">Babies are born in April-June.</a><br>");
		LINKS.Add(1110049, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">Has up to ten offspring at one time.</a><br>");
		LINKS.Add(1110050, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">None of the above.</a><br>");
		LINKS.Add(1110051, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">3-6 years</a><br>");
		LINKS.Add(1110052, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">6-9 years</a><br>");
		LINKS.Add(1110053, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">9-12 years</a><br>");
		LINKS.Add(1110054, "<a action=\"bypass -h Script Q00419_GetAPet QUESTIONS\">12-15 years</a><br>");
		LINKS.Add(1110055, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">None of the above.</a><br>");
		LINKS.Add(1110056, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">Wolves gather and move in groups of 7-13 animals.</a><br>");
		LINKS.Add(1110057, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">Wolves can eat a whole calf in one sitting.</a><br>");
		LINKS.Add(1110058, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">If they have water, wolves can live for 5-6 days without eating anything.</a><br>");
		LINKS.Add(1110059, "<a action=\"bypass -h Script Q00419_GetAPet QUESTIONS\">A pregnant wolf makes its home in a wide open place to have its babies.</a><br>");
		LINKS.Add(1110060, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">None of the above.</a><br>");
		LINKS.Add(1110061, "<a action=\"bypass -h Script Q00419_GetAPet QUESTIONS\">A grown wolf is still not as heavy as a fully-grown male adult human.</a><br>");
		LINKS.Add(1110062, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">A wolf changes into a werewolf during a full-moon.</a><br>");
		LINKS.Add(1110063, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">The color of a wolf's fur is the same as the place where it lives.</a><br>");
		LINKS.Add(1110064, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">A wolf enjoys eating Dwarves.</a><br>");
		LINKS.Add(1110065, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">None of the above.</a><br>");
		LINKS.Add(1110066, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">Talking Island - Wolf</a><br>");
		LINKS.Add(1110067, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">Dark Forest - Ashen Wolf</a><br>");
		LINKS.Add(1110068, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">Elven Forest - Gray Wolf</a><br>");
		LINKS.Add(1110069, "<a action=\"bypass -h Script Q00419_GetAPet QUESTIONS\">Orc - Black Wolf</a><br>");
		LINKS.Add(1110070, "<a action=\"bypass -h Script Q00419_GetAPet pet_manager_martin_q0419_14.html\">None of the above.</a><br>");
	}
	
	public Q00419_GetAPet()
	{
		Id=419;
		addStartNpc(PET_MENAGER_MARTIN);
		addTalkId(PET_MENAGER_MARTIN, GUARD_METTY, ACCESSORY_MERCHANT_ELICE, GATEKEEPER_BELLA);
		addKillId(LESSER_DARK_HORROR, PROWLER, GIANT_SPIDER, DARK_HORROR, TALON_SPIDER, BLADE_SPIDER, HOOK_SPIDER, HUNTER_TARANTULA, CRIMSON_SPIDER, PINCER_SPIDER, KASHA_SPIDER, KASHA_FANG_SPIDER, KASHA_BLADE_SPIDER, PLUNDER_TARANTULA, CRIMSON_SPIDER2);
		registerQuestItems(ANIMAL_LOVERS_LIST, ANIMAL_SLAYERS_1ST_LIST, ANIMAL_SLAYERS_2ND_LIST, ANIMAL_SLAYERS_3RD_LIST, ANIMAL_SLAYERS_4TH_LIST, ANIMAL_SLAYERS_5TH_LIST, BLOODY_FANG, BLOODY_CLAW, BLOODY_NAIL, BLOODY_KASHA_FANG, BLOODY_TARANTULA_NAIL, ANIMAL_SLAYERS_LIST, BLOODY_RED_CLAW);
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
			case "ACCEPT":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					if (player.getRace() == Race.HUMAN)
					{
						giveItems(player, ANIMAL_SLAYERS_1ST_LIST, 1);
						htmltext = "pet_manager_martin_q0419_04.htm";
					}
					else if (player.getRace() == Race.ELF)
					{
						giveItems(player, ANIMAL_SLAYERS_2ND_LIST, 1);
						htmltext = "pet_manager_martin_q0419_05.htm";
					}
					else if (player.getRace() == Race.DARK_ELF)
					{
						giveItems(player, ANIMAL_SLAYERS_3RD_LIST, 1);
						htmltext = "pet_manager_martin_q0419_06.htm";
					}
					else if (player.getRace() == Race.ORC)
					{
						giveItems(player, ANIMAL_SLAYERS_4TH_LIST, 1);
						htmltext = "pet_manager_martin_q0419_07.htm";
					}
					else if (player.getRace() == Race.DWARF)
					{
						giveItems(player, ANIMAL_SLAYERS_5TH_LIST, 1);
						htmltext = "pet_manager_martin_q0419_08.htm";
					}
					else if (player.getRace() == Race.KAMAEL)
					{
						giveItems(player, ANIMAL_SLAYERS_LIST, 1);
						htmltext = "pet_manager_martin_q0419_08a.htm";
					}
				}
				break;
			}
			case "pet_manager_martin_q0419_03.htm":
			case "metty_q0419_02.html":
			case "elliany_q0419_02.html":
			case "gatekeeper_belladonna_q0419_02.html":
			case "gatekeeper_belladonna_q0419_03.html":
			{
				htmltext = evt;
				break;
			}
			case "pet_manager_martin_q0419_12.html":
			{
				if (player.getRace() == Race.HUMAN)
				{
					if (hasQuestItems(player, ANIMAL_SLAYERS_1ST_LIST) && (getQuestItemsCount(player, BLOODY_FANG) >= 50))
					{
						takeItems(player, ANIMAL_SLAYERS_1ST_LIST, -1);
						takeItems(player, BLOODY_FANG, -1);
						giveItems(player, ANIMAL_LOVERS_LIST, 1);
					}
				}
				else if (player.getRace() == Race.ELF)
				{
					if (hasQuestItems(player, ANIMAL_SLAYERS_2ND_LIST) && (getQuestItemsCount(player, BLOODY_CLAW) >= 50))
					{
						takeItems(player, ANIMAL_SLAYERS_2ND_LIST, -1);
						takeItems(player, BLOODY_CLAW, -1);
						giveItems(player, ANIMAL_LOVERS_LIST, 1);
					}
				}
				else if (player.getRace() == Race.DARK_ELF)
				{
					if (hasQuestItems(player, ANIMAL_SLAYERS_3RD_LIST) && (getQuestItemsCount(player, BLOODY_NAIL) >= 50))
					{
						takeItems(player, ANIMAL_SLAYERS_3RD_LIST, -1);
						takeItems(player, BLOODY_NAIL, -1);
						giveItems(player, ANIMAL_LOVERS_LIST, 1);
					}
				}
				else if (player.getRace() == Race.ORC)
				{
					if (hasQuestItems(player, ANIMAL_SLAYERS_4TH_LIST) && (getQuestItemsCount(player, BLOODY_KASHA_FANG) >= 50))
					{
						takeItems(player, ANIMAL_SLAYERS_4TH_LIST, -1);
						takeItems(player, BLOODY_KASHA_FANG, -1);
						giveItems(player, ANIMAL_LOVERS_LIST, 1);
					}
				}
				else if (player.getRace() == Race.DWARF)
				{
					if (hasQuestItems(player, ANIMAL_SLAYERS_5TH_LIST) && (getQuestItemsCount(player, BLOODY_TARANTULA_NAIL) >= 50))
					{
						takeItems(player, ANIMAL_SLAYERS_5TH_LIST, -1);
						takeItems(player, BLOODY_TARANTULA_NAIL, -1);
						giveItems(player, ANIMAL_LOVERS_LIST, 1);
					}
				}
				else if (player.getRace() == Race.KAMAEL)
				{
					if (hasQuestItems(player, ANIMAL_SLAYERS_LIST) && (getQuestItemsCount(player, BLOODY_RED_CLAW) >= 50))
					{
						takeItems(player, ANIMAL_SLAYERS_LIST, -1);
						takeItems(player, BLOODY_RED_CLAW, -1);
						giveItems(player, ANIMAL_LOVERS_LIST, 1);
					}
				}
				
				qs.setMemoState(0);
				htmltext = evt;
				break;
			}
			
			case "QUESTIONS":
			{
				if (((qs.getMemoState() & 15) == 10) && hasQuestItems(player, ANIMAL_LOVERS_LIST))
				{
					takeItems(player, ANIMAL_LOVERS_LIST, -1);
					giveItems(player, WOLF_COLLAR, 1);
					qs.exitQuest(true, true);
					htmltext = "pet_manager_martin_q0419_15.html";
				}
				else
				{
					bool findResponse = false;
					int linkId = 0;
					for(int attempts=0;!findResponse&&attempts<1024;attempts++)
					{
						int randomLinkOffset = getRandom(14) + 4;
						int i7 = 1;
						for (int i = 1; i <= randomLinkOffset; i++)
						{
							i7 *= 2;
						}
						
						if (((i7 & qs.getMemoState()) == 0) && (randomLinkOffset < 18))
						{
							findResponse = true;
							qs.setMemoState((qs.getMemoState() + 1) | i7);
							linkId = 1110000 + (5 * (randomLinkOffset - 4));
							htmltext = "pet_manager_martin_q0419_" + (20 + (randomLinkOffset - 4)) + ".htm";
						}
					}
					
					if(!findResponse)return null; int linkCount = 1;
					int replyOffset1 = 0;
					int replyOffset2 = 0;
					int replyOffset3 = 0;
					int replyOffset4 = 0;
					int i8 = 0;
					for(int attempts=0;linkCount<5&&attempts<1024;attempts++)
					{
						int randomReplyOffset = getRandom(4) + 1;
						int i7 = 1;
						for (int i = 1; i <= randomReplyOffset; i++)
						{
							i7 *= 2;
						}
						
						if (((i7 & i8) == 0) && (randomReplyOffset < 5))
						{
							if (linkCount == 1)
							{
								replyOffset1 = randomReplyOffset;
							}
							else if (linkCount == 2)
							{
								replyOffset2 = randomReplyOffset;
							}
							else if (linkCount == 3)
							{
								replyOffset3 = randomReplyOffset;
							}
							else if (linkCount == 4)
							{
								replyOffset4 = randomReplyOffset;
							}
							
							linkCount++;
							i8 = i8 | i7;
						}
					}
					
					htmltext = getHtm(player, htmltext);
					htmltext = htmltext.Replace("<?reply1?>", LINKS[linkId + replyOffset1]);
					htmltext = htmltext.Replace("<?reply2?>", LINKS[linkId + replyOffset2]);
					htmltext = htmltext.Replace("<?reply3?>", LINKS[linkId + replyOffset3]);
					htmltext = htmltext.Replace("<?reply4?>", LINKS[linkId + replyOffset4]);
					htmltext = htmltext.Replace("<?reply5?>", LINKS[linkId + 5]);
				}
				break;
			}
			case "pet_manager_martin_q0419_14.html":
			{
				qs.setMemoState(0);
				htmltext = evt;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			if (npc.getId() == PET_MENAGER_MARTIN)
			{
				if (player.getLevel() < MIN_LEVEL)
				{
					htmltext = "pet_manager_martin_q0419_01.htm";
				}
				else
				{
					htmltext = "pet_manager_martin_q0419_02.htm";
				}
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case PET_MENAGER_MARTIN:
				{
					if (hasQuestItems(player, ANIMAL_SLAYERS_LIST))
					{
						if (getQuestItemsCount(player, BLOODY_RED_CLAW) < 50)
						{
							if (!hasQuestItems(player, BLOODY_RED_CLAW))
							{
								htmltext = "pet_manager_martin_q0419_09.html";
							}
							else
							{
								htmltext = "pet_manager_martin_q0419_10.html";
							}
						}
						else
						{
							htmltext = "pet_manager_martin_q0419_11.html";
						}
					}
					else if (hasQuestItems(player, ANIMAL_SLAYERS_1ST_LIST))
					{
						if (getQuestItemsCount(player, BLOODY_FANG) < 50)
						{
							if (!hasQuestItems(player, BLOODY_FANG))
							{
								htmltext = "pet_manager_martin_q0419_09.html";
							}
							else
							{
								htmltext = "pet_manager_martin_q0419_10.html";
							}
						}
						else
						{
							htmltext = "pet_manager_martin_q0419_11.html";
						}
					}
					else if (hasQuestItems(player, ANIMAL_SLAYERS_2ND_LIST))
					{
						if (getQuestItemsCount(player, BLOODY_CLAW) < 50)
						{
							if (!hasQuestItems(player, BLOODY_CLAW))
							{
								htmltext = "pet_manager_martin_q0419_09.html";
							}
							else
							{
								htmltext = "pet_manager_martin_q0419_10.html";
							}
						}
						else
						{
							htmltext = "pet_manager_martin_q0419_11.html";
						}
					}
					else if (hasQuestItems(player, ANIMAL_SLAYERS_3RD_LIST))
					{
						if (getQuestItemsCount(player, BLOODY_NAIL) < 50)
						{
							if (!hasQuestItems(player, BLOODY_NAIL))
							{
								htmltext = "pet_manager_martin_q0419_09.html";
							}
							else
							{
								htmltext = "pet_manager_martin_q0419_10.html";
							}
						}
						else
						{
							htmltext = "pet_manager_martin_q0419_11.html";
						}
					}
					else if (hasQuestItems(player, ANIMAL_SLAYERS_4TH_LIST))
					{
						if (getQuestItemsCount(player, BLOODY_KASHA_FANG) < 50)
						{
							if (!hasQuestItems(player, BLOODY_KASHA_FANG))
							{
								htmltext = "pet_manager_martin_q0419_09.html";
							}
							else
							{
								htmltext = "pet_manager_martin_q0419_10.html";
							}
						}
						else
						{
							htmltext = "pet_manager_martin_q0419_11.html";
						}
					}
					else if (hasQuestItems(player, ANIMAL_SLAYERS_5TH_LIST))
					{
						if (getQuestItemsCount(player, BLOODY_TARANTULA_NAIL) < 50)
						{
							if (!hasQuestItems(player, BLOODY_TARANTULA_NAIL))
							{
								htmltext = "pet_manager_martin_q0419_09.html";
							}
							else
							{
								htmltext = "pet_manager_martin_q0419_10.html";
							}
						}
						else
						{
							htmltext = "pet_manager_martin_q0419_11.html";
						}
					}
					else if (hasQuestItems(player, ANIMAL_LOVERS_LIST))
					{
						if ((qs.getMemoState() != 14) && (qs.getMemoState() != 1879048192))
						{
							htmltext = "pet_manager_martin_q0419_16.html";
						}
						else
						{
							qs.setMemoState(1879048192);
							htmltext = "pet_manager_martin_q0419_13.html";
						}
					}
					break;
				}
				case GUARD_METTY:
				{
					if (hasQuestItems(player, ANIMAL_LOVERS_LIST))
					{
						qs.setMemoState(qs.getMemoState() | 4);
						htmltext = "metty_q0419_01.html";
					}
					break;
				}
				case ACCESSORY_MERCHANT_ELICE:
				{
					if (hasQuestItems(player, ANIMAL_LOVERS_LIST))
					{
						qs.setMemoState(qs.getMemoState() | 8);
						htmltext = "elliany_q0419_01.html";
					}
					break;
				}
				case GATEKEEPER_BELLA:
				{
					if (hasQuestItems(player, ANIMAL_LOVERS_LIST))
					{
						qs.setMemoState(qs.getMemoState() | 2);
						htmltext = "gatekeeper_belladonna_q0419_01.html";
					}
					break;
				}
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs != null) && qs.isStarted() && LocationUtil.checkIfInRange(1500, npc, killer, true))
		{
			switch (npc.getId())
			{
				case LESSER_DARK_HORROR:
				{
					if (hasQuestItems(killer, ANIMAL_SLAYERS_3RD_LIST) && (getQuestItemsCount(killer, BLOODY_NAIL) < 50) && (getRandom(100) < 60))
					{
						giveItems(killer, BLOODY_NAIL, 1);
						if (getQuestItemsCount(killer, BLOODY_NAIL) >= 50)
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case PROWLER:
				{
					if (hasQuestItems(killer, ANIMAL_SLAYERS_3RD_LIST) && (getQuestItemsCount(killer, BLOODY_NAIL) < 50) && (getRandom(100) < 100))
					{
						giveItems(killer, BLOODY_NAIL, 1);
						if (getQuestItemsCount(killer, BLOODY_NAIL) >= 50)
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case GIANT_SPIDER:
				{
					if (hasQuestItems(killer, ANIMAL_SLAYERS_1ST_LIST) && (getQuestItemsCount(killer, BLOODY_FANG) < 50) && (getRandom(100) < 60))
					{
						giveItems(killer, BLOODY_FANG, 1);
						if (getQuestItemsCount(killer, BLOODY_FANG) >= 50)
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case DARK_HORROR:
				{
					if (hasQuestItems(killer, ANIMAL_SLAYERS_3RD_LIST) && (getQuestItemsCount(killer, BLOODY_NAIL) < 50) && (getRandom(100) < 75))
					{
						giveItems(killer, BLOODY_NAIL, 1);
						if (getQuestItemsCount(killer, BLOODY_NAIL) >= 50)
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case TALON_SPIDER:
				{
					if (hasQuestItems(killer, ANIMAL_SLAYERS_1ST_LIST) && (getQuestItemsCount(killer, BLOODY_FANG) < 50) && (getRandom(100) < 75))
					{
						giveItems(killer, BLOODY_FANG, 1);
						if (getQuestItemsCount(killer, BLOODY_FANG) >= 50)
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case BLADE_SPIDER:
				{
					if (hasQuestItems(killer, ANIMAL_SLAYERS_1ST_LIST) && (getQuestItemsCount(killer, BLOODY_FANG) < 50) && (getRandom(100) < 100))
					{
						giveItems(killer, BLOODY_FANG, 1);
						if (getQuestItemsCount(killer, BLOODY_FANG) >= 50)
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case HOOK_SPIDER:
				{
					if (hasQuestItems(killer, ANIMAL_SLAYERS_2ND_LIST) && (getQuestItemsCount(killer, BLOODY_CLAW) < 50) && (getRandom(100) < 75))
					{
						giveItems(killer, BLOODY_CLAW, 1);
						if (getQuestItemsCount(killer, BLOODY_CLAW) >= 50)
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case HUNTER_TARANTULA:
				{
					if (hasQuestItems(killer, ANIMAL_SLAYERS_5TH_LIST) && (getQuestItemsCount(killer, BLOODY_TARANTULA_NAIL) < 50) && (getRandom(100) < 75))
					{
						giveItems(killer, BLOODY_TARANTULA_NAIL, 1);
						if (getQuestItemsCount(killer, BLOODY_TARANTULA_NAIL) >= 50)
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case CRIMSON_SPIDER:
				{
					if (hasQuestItems(killer, ANIMAL_SLAYERS_2ND_LIST) && (getQuestItemsCount(killer, BLOODY_CLAW) < 50) && (getRandom(100) < 60))
					{
						giveItems(killer, BLOODY_CLAW, 1);
						if (getQuestItemsCount(killer, BLOODY_CLAW) >= 50)
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case PINCER_SPIDER:
				{
					if (hasQuestItems(killer, ANIMAL_SLAYERS_2ND_LIST) && (getQuestItemsCount(killer, BLOODY_CLAW) < 50) && (getRandom(100) < 100))
					{
						giveItems(killer, BLOODY_CLAW, 1);
						if (getQuestItemsCount(killer, BLOODY_CLAW) >= 50)
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case KASHA_SPIDER:
				{
					if (hasQuestItems(killer, ANIMAL_SLAYERS_4TH_LIST) && (getQuestItemsCount(killer, BLOODY_KASHA_FANG) < 50) && (getRandom(100) < 60))
					{
						giveItems(killer, BLOODY_KASHA_FANG, 1);
						if (getQuestItemsCount(killer, BLOODY_KASHA_FANG) >= 50)
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case KASHA_FANG_SPIDER:
				{
					if (hasQuestItems(killer, ANIMAL_SLAYERS_4TH_LIST) && (getQuestItemsCount(killer, BLOODY_KASHA_FANG) < 50) && (getRandom(100) < 75))
					{
						giveItems(killer, BLOODY_KASHA_FANG, 1);
						if (getQuestItemsCount(killer, BLOODY_KASHA_FANG) >= 50)
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case KASHA_BLADE_SPIDER:
				{
					if (hasQuestItems(killer, ANIMAL_SLAYERS_4TH_LIST) && (getQuestItemsCount(killer, BLOODY_KASHA_FANG) < 50) && (getRandom(100) < 100))
					{
						giveItems(killer, BLOODY_KASHA_FANG, 1);
						if (getQuestItemsCount(killer, BLOODY_KASHA_FANG) >= 50)
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case PLUNDER_TARANTULA:
				{
					if (hasQuestItems(killer, ANIMAL_SLAYERS_5TH_LIST) && (getQuestItemsCount(killer, BLOODY_TARANTULA_NAIL) < 50) && (getRandom(100) < 100))
					{
						giveItems(killer, BLOODY_TARANTULA_NAIL, 1);
						if (getQuestItemsCount(killer, BLOODY_TARANTULA_NAIL) >= 50)
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case CRIMSON_SPIDER2:
				{
					if (hasQuestItems(killer, ANIMAL_SLAYERS_LIST) && (getQuestItemsCount(killer, BLOODY_RED_CLAW) < 50) && (getRandom(100) < 75))
					{
						giveItems(killer, BLOODY_RED_CLAW, 1);
						if (getQuestItemsCount(killer, BLOODY_RED_CLAW) >= 50)
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
			}
		}
	}
}
