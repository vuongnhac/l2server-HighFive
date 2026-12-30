#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00198_SevenSignsEmbryo : Quest
{
	
	private const int SHILENS_EVIL_THOUGHTS = 27346;
	private const int WOOD = 32593;
	private const int FRANZ = 32597;
	
	
	private const int SCULPTURE_OF_DOUBT = 14355;
	private const int DAWNS_BRACELET = 15312;
	
	
	private const int MIN_LEVEL = 79;
	private bool isBusy = false;
	
	
	private static readonly SkillHolder NPC_HEAL = new SkillHolder(4065, 8);
	
	public Q00198_SevenSignsEmbryo()
	{
		Id=198;
		addStartNpc(WOOD);
		addTalkId(WOOD, FRANZ);
		addKillId(SHILENS_EVIL_THOUGHTS);
		registerQuestItems(SCULPTURE_OF_DOUBT);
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
			case "priest_wood_q0198_04.html":
			{
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "inzone_frantz_q0198_02.html":
			case "inzone_frantz_q0198_03.html":
			case "inzone_frantz_q0198_04.html":
			{
				if (qs.isCond(1))
				{
					htmltext = evt;
				}
				break;
			}
			case "fight":
			{
				htmltext = "inzone_frantz_q0198_05.html";
				if (qs.isCond(1))
				{
					isBusy = true;
					npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NpcStringId.S1_THAT_STRANGER_MUST_BE_DEFEATED_HERE_IS_THE_ULTIMATE_HELP).addStringParameter(player.getName()));
					startScriptTimer("heal", 30000 - getRandom(20000), npc, player);
					Npc monster = addSpawn(SHILENS_EVIL_THOUGHTS, -23734, -9184, -5384, 0, false, 0, false, npc.getInstanceId());
					monster.broadcastPacket(new NpcSay(monster.getObjectId(), ChatType.NPC_GENERAL, monster.getId(), NpcStringId.YOU_ARE_NOT_THE_OWNER_OF_THAT_ITEM));
					monster.setRunning();
					monster.addDamageHate(player, 0, 999);
					monster.attack(player);
					startScriptTimer("despawn", 300000, monster);
				}
				break;
			}
			case "inzone_frantz_q0198_09.html":
			case "inzone_frantz_q0198_10.html":
			case "inzone_frantz_q0198_11.html":
			{
				if (qs.isCond(2) && hasQuestItems(player, SCULPTURE_OF_DOUBT))
				{
					htmltext = evt;
				}
				break;
			}
			case "inzone_frantz_q0198_12.html":
			{
				if (qs.isCond(2) && hasQuestItems(player, SCULPTURE_OF_DOUBT))
				{
					takeItems(player, SCULPTURE_OF_DOUBT, -1);
					qs.setCond(3, true);
					htmltext = evt;
					npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NpcStringId.WE_WILL_BE_WITH_YOU_ALWAYS));
				}
				break;
			}
			case "priest_jeina_q0198_02.html":
			{
				htmltext = evt;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if ((npc.getId() == SHILENS_EVIL_THOUGHTS) && "despawn".Equals(evt))
		{
			if (!npc.isDead())
			{
				isBusy = false;
				npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NpcStringId.NEXT_TIME_YOU_WILL_NOT_ESCAPE));
				npc.deleteMe();
			}
		}
		else if ("heal".Equals(evt) && (getQuestState(player, false) != null))
		{
			if (!npc.isInsideRadius3D(player, 600))
			{
				NpcSay ns = new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NpcStringId.LOOK_HERE_S1_DON_T_FALL_TOO_FAR_BEHIND);
				ns.addStringParameter(player.getName());
				npc.broadcastPacket(ns);
			}
			else if (!player.isDead())
			{
				npc.setTarget(player);
				npc.doCast(NPC_HEAL.getSkill());
			}
			
			startScriptTimer("heal", 30000 - getRandom(20000), npc, player);
		}
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		Player partyMember = getRandomPartyMember(player, 1);
		if (partyMember == null)
		{
			return;
		}
		
		QuestState qs = getQuestState(partyMember, false);
		if (npc.isInsideRadius3D(partyMember, 1500))
		{
			giveItems(partyMember, SCULPTURE_OF_DOUBT, 1);
			qs.setCond(2, true);
		}
		
		isBusy = false;
		cancelScriptTimers("despawn");
		cancelScriptTimers("heal");
		npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NpcStringId.S1_YOU_MAY_HAVE_WON_THIS_TIME_BUT_NEXT_TIME_I_WILL_SURELY_CAPTURE_YOU).addStringParameter(partyMember.getName()));
		npc.deleteMe();
		playMovie(partyMember, Movie.SSQ_EMBRYO);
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
				if (npc.getId() == WOOD)
				{
					qs = player.getQuestState("Q00197_SevenSignsTheSacredBookOfSeal");
					htmltext = ((player.getLevel() >= MIN_LEVEL) && (qs != null) && qs.isCompleted()) ? "priest_wood_q0198_03.htm" : "priest_wood_q0198_02.html";
				}
				break;
			}
			case Phase.STARTED:
			{
				if (npc.getId() == WOOD)
				{
					if ((qs.getCond() > 0) && (qs.getCond() < 3))
					{
						htmltext = "priest_wood_q0198_05.html";
					}
					else if (qs.isCond(3))
					{
						if (player.getLevel() >= MIN_LEVEL)
						{
							addExpAndSp(player, 315108090, 34906059);
							giveItems(player, DAWNS_BRACELET, 1);
							giveItems(player, Inventory.ANCIENT_ADENA_ID, 1500000);
							qs.exitQuest(false, true);
							htmltext = "priest_wood_q0198_07.html";
						}
						else
						{
							htmltext = "level_check.html";
						}
					}
				}
				else if (npc.getId() == FRANZ)
				{
					switch (qs.getCond())
					{
						case 1:
						{
							htmltext = isBusy ? "inzone_frantz_q0198_05a.html" : "inzone_frantz_q0198_01.html";
							break;
						}
						case 2:
						{
							if (hasQuestItems(player, SCULPTURE_OF_DOUBT))
							{
								htmltext = "inzone_frantz_q0198_08.html";
							}
							break;
						}
						case 3:
						{
							htmltext = "inzone_frantz_q0198_13.html";
							break;
						}
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
}
