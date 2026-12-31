#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Manages the Christmas event titled "Saving Santa".<br>
 * This class handles the logic for the holiday activity where players assist in rescuing Santa.<br>
 * It extends {@code LongTimeEvent} to manage the duration and progression of the event.
 */
internal class SavingSanta : LongTimeEvent
{
	private bool _isSantaFree = true;
	private bool _isJackPot = false;
	private bool _isWaitingForPlayerSkill = false;
	private static readonly List<Npc> _santaHelpers = new();
	private readonly List<Npc> _specialTrees = new();
	private readonly Map<string, long> _rewardedPlayers = new();
	private readonly Map<string, long> _blessedPlayers = new();

	// Is Saving Santa event used?
	private bool SAVING_SANTA = true;

	// Use Santa's Helpers Auto Buff?
	private bool SANTAS_HELPER_AUTOBUFF = false;

	private static readonly ItemHolder[] TREE_REQUIRED_ITEMS = new ItemHolder[] {
		new ItemHolder(5556, 4),
		new ItemHolder(5557, 4),
		new ItemHolder(5558, 10),
		new ItemHolder(5559, 1)
	};

	// @formatter:off
	private const int SANTA_TRAINEE_ID = 31863;
	private const int SPECIAL_CHRISTMAS_TREE_ID = 13007;
	private const int HOLIDAY_SANTA_ID = 104;
	private const int HOLIDAY_SLED_ID = 105;
	private const int THOMAS_D_TURKEY_ID = 13183;
	private const long MIN_TIME_BETWEEN_2_REWARDS = 43200000;
	private const long MIN_TIME_BETWEEN_2_BLESSINGS = 14400000;
	private const int BR_XMAS_PRESENT_NORMAL = 20101;
	private const int BR_XMAS_PRESENT_JACKPOT = 20102;
	private const int BR_XMAS_WPN_TICKET_NORMAL = 20107;
	private const int BR_XMAS_WPN_TICKET_JACKPOT = 20108;
	private const int BR_XMAS_REWARD_BUFF = 23017;
	private const int BR_XMAS_GAWIBAWIBO_CAP = 20100;
	private const int X_MAS_TREE1 = 5560;
	private const int X_MAS_TREE2 = 5561;
	private const int SANTAS_HAT_ID = 7836;
	private static readonly int[] WEAPON_REWARDS = new int[] {14621, 14622, 14625, 14623, 14624, 14630, 14631, 14628, 14627, 14626, 14674, 14632, 14634, 14633};
	private static readonly Location THOMAS_SPAWN = new Location(117935, -126003, -2585, 54625);
	private static readonly int[] SANTA_MAGE_BUFFS = new int[] {7055, 7054, 7051};
	private static readonly int[] SANTA_FIGHTER_BUFFS = new int[] {7043, 7057, 7051};
	// @formatter:on

	private static readonly NpcStringId[] NPC_STRINGS = new NpcStringId[] {
		NpcStringId.IT_S_HURTING_I_M_IN_PAIN_WHAT_CAN_I_DO_FOR_THE_PAIN,
		NpcStringId.NO_WHEN_I_LOSE_THAT_ONE_I_LL_BE_IN_MORE_PAIN,
		NpcStringId.HAHAHAH_I_CAPTURED_SANTA_CLAUS_THERE_WILL_BE_NO_GIFTS_THIS_YEAR,
		NpcStringId.NOW_WHY_DON_T_YOU_TAKE_UP_THE_CHALLENGE,
		NpcStringId.COME_ON_I_LL_TAKE_ALL_OF_YOU_ON,
		NpcStringId.HOW_ABOUT_IT_I_THINK_I_WON,
		NpcStringId.NOW_THOSE_OF_YOU_WHO_LOST_GO_AWAY,
		NpcStringId.WHAT_A_BUNCH_OF_LOSERS,
		NpcStringId.I_GUESS_YOU_CAME_TO_RESCUE_SANTA_BUT_YOU_PICKED_THE_WRONG_PERSON,
		NpcStringId.AH_OKAY,
		NpcStringId.AGH_I_WASN_T_GOING_TO_DO_THAT,
		NpcStringId.YOU_RE_CURSED_OH_WHAT,
		NpcStringId.STOP_IT_NO_MORE_I_DID_IT_BECAUSE_I_WAS_TOO_LONELY,
		NpcStringId.I_HAVE_TO_RELEASE_SANTA_HOW_INFURIATING,
		NpcStringId.I_HATE_HAPPY_MERRY_CHRISTMAS,
		NpcStringId.OH_I_M_BORED,
		NpcStringId.SHALL_I_GO_TO_TAKE_A_LOOK_IF_SANTA_IS_STILL_THERE_HEHE,
		NpcStringId.OH_HO_HO_MERRY_CHRISTMAS,
		NpcStringId.SANTA_COULD_GIVE_NICE_PRESENTS_ONLY_IF_HE_S_RELEASED_FROM_THE_TURKEY,
		NpcStringId.OH_HO_HO_OH_HO_HO_THANK_YOU_LADIES_AND_GENTLEMEN_I_WILL_REPAY_YOU_FOR_SURE,
		NpcStringId.MERRY_CHRISTMAS_YOU_RE_DOING_A_GOOD_JOB,
		NpcStringId.MERRY_CHRISTMAS_THANK_YOU_FOR_RESCUING_ME_FROM_THAT_WRETCHED_TURKEY,
		NpcStringId.S1_I_HAVE_PREPARED_A_GIFT_FOR_YOU,
		NpcStringId.I_HAVE_A_GIFT_FOR_S1,
		NpcStringId.TAKE_A_LOOK_AT_THE_INVENTORY_I_HOPE_YOU_LIKE_THE_GIFT_I_GAVE_YOU,
		NpcStringId.TAKE_A_LOOK_AT_THE_INVENTORY_PERHAPS_THERE_MIGHT_BE_A_BIG_PRESENT,
		NpcStringId.I_M_TIRED_OF_DEALING_WITH_YOU_I_M_LEAVING,
		NpcStringId.WHEN_ARE_YOU_GOING_TO_STOP_I_SLOWLY_STARTED_TO_BE_TIRED_OF_IT,
		NpcStringId.MESSAGE_FROM_SANTA_CLAUS_MANY_BLESSINGS_TO_S1_WHO_SAVED_ME
	};

	/**
	 * Initializes the {@code SavingSanta} event.<br>
	 * This constructor checks if the event period is active.<br>
	 * It registers various NPCs and quest timers for the holiday event.
	 */
	public SavingSanta()
	{
		addStartNpc(SANTA_TRAINEE_ID);
		addFirstTalkId(SANTA_TRAINEE_ID);
		addTalkId(SANTA_TRAINEE_ID);
		addFirstTalkId(THOMAS_D_TURKEY_ID);
		addFirstTalkId(HOLIDAY_SANTA_ID);
		addFirstTalkId(HOLIDAY_SLED_ID);
		addSkillSeeId(THOMAS_D_TURKEY_ID);
		addSpellFinishedId(THOMAS_D_TURKEY_ID);
		addSpawnId(SPECIAL_CHRISTMAS_TREE_ID);

	}

	/**
	 * The clocks run only while the event does, also when it begins later than the server.
	 */
	protected override void startEvent()
	{
		base.startEvent();
		startScriptTimer("SpecialTreeHeal", 5000);
		if (SAVING_SANTA)
		{
			startScriptTimer("ThomasQuest", 1000);
		}

		if (SANTAS_HELPER_AUTOBUFF)
		{
			startScriptTimer("SantaBlessings", 5000);
		}
	}

	/**
	 * Handles specific logic for various holiday events.<br>
	 * Checks if the current time is within the event period before executing any actions.<br>
	 * Processes the tree, hat and weapon requests of the players.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		if (!isEventPeriod())
		{
			return null;
		}

		string htmltext = null;
		if (player != null)
		{
			// FIXME: Unhardcore html!
			if (@event.equalsIgnoreCase("Tree"))
			{
				int itemsOk = 0;
				htmltext = "<html><title>Christmas Event</title><body><br><br><table width=260><tr><td></td><td width=40></td><td width=40></td></tr><tr><td><font color=LEVEL>Christmas Tree</font></td><td width=40><img src=\"Icon.etc_x_mas_tree_i00\" width=32 height=32></td><td width=40></td></tr></table><br><br><table width=260>";

				foreach (ItemHolder item in Each(TREE_REQUIRED_ITEMS))
				{
					long pieceCount = player.getInventory().getInventoryItemCount(item.getId(), -1);
					if (pieceCount >= item.getCount())
					{
						itemsOk = itemsOk + 1;
						htmltext = htmltext + "<tr><td>" + ItemData.getInstance().getTemplate(item.getId()).getName() + "</td><td width=40>" + pieceCount + "</td><td width=40><font color=0FF000>OK</font></td></tr>";
					}

					else
					{
						htmltext = htmltext + "<tr><td>" + ItemData.getInstance().getTemplate(item.getId()).getName() + "</td><td width=40>" + pieceCount + "</td><td width=40><font color=8ae2ffb>NO</font></td></tr>";
					}
				}

				if (itemsOk == 4)
				{
					htmltext = htmltext + "<tr><td><br></td><td width=40></td><td width=40></td></tr></table><table width=260>";
					htmltext = htmltext + "<tr><td><center><button value=\"Get the tree\" action=\"bypass -h Script SavingSanta buyTree\" width=110 height=20 back=\"L2UI_ct1.button_df\" fore=\"L2UI_ct1.button_df\"></center></td></tr></table></body></html>";
				}
				else if (itemsOk < 4)
				{
					htmltext = htmltext + "</table><br><br>You do not have enough items.</center></body></html>";
				}

				return htmltext;
			}
			else if (@event.equalsIgnoreCase("buyTree"))
			{
				playSound(player, QuestSound.ITEMSOUND_QUEST_MIDDLE);
				foreach (ItemHolder item in Each(TREE_REQUIRED_ITEMS))
				{
					if (player.getInventory().getInventoryItemCount(item.getId(), -1) < item.getCount())
					{
						player.sendPacket(SystemMessageId.INCORRECT_ITEM_COUNT_2);
						return null;
					}
				}

				foreach (ItemHolder item in Each(TREE_REQUIRED_ITEMS))
				{
					player.destroyItemByItemId(ItemProcessType.FEE, item.getId(), item.getCount(), player, true);
				}

				player.addItem(ItemProcessType.BUY, X_MAS_TREE1, 1, player, true);
			}
			else if (@event.equalsIgnoreCase("SpecialTree"))
			{
				htmltext = "<html><title>Christmas Event</title><body><br><br><table width=260><tr><td></td><td width=40></td><td width=40></td></tr><tr><td><font color=LEVEL>Special Christmas Tree</font></td><td width=40><img src=\"Icon.etc_x_mas_tree_i00\" width=32 height=32></td><td width=40></td></tr></table><br><br><table width=260>";
				long pieceCount = player.getInventory().getInventoryItemCount(X_MAS_TREE1, -1);
				int itemsOk = 0;

				if (pieceCount >= 10)
				{
					itemsOk = 1;
					htmltext = htmltext + "<tr><td>Christmas Tree</td><td width=40>" + pieceCount + "</td><td width=40><font color=0FF000>OK</font></td></tr>";
				}
				else
				{
					htmltext = htmltext + "<tr><td>Christmas Tree</td><td width=40>" + pieceCount + "</td><td width=40><font color=8ae2ffb>NO</font></td></tr>";
				}

				if (itemsOk == 1)
				{
					htmltext = htmltext + "<tr><td><br></td><td width=40></td><td width=40></td></tr></table><table width=260>";
					htmltext = htmltext + "<tr><td><br></td><td width=40></td><td width=40></td></tr></table><table width=260>";
					htmltext = htmltext + "<tr><td><center><button value=\"Get the tree\" action=\"bypass -h Script SavingSanta buySpecialTree\" width=110 height=20 back=\"L2UI_ct1.button_df\" fore=\"L2UI_ct1.button_df\"></center></td></tr></table></body></html>";
				}
				else if (itemsOk == 0)
				{
					htmltext = htmltext + "</table><br><br>You do not have enough items.</center></body></html>";
				}

				return htmltext;
			}
			else if (@event.equalsIgnoreCase("buySpecialTree"))
			{
				playSound(player, QuestSound.ITEMSOUND_QUEST_MIDDLE);
				if (player.getInventory().getInventoryItemCount(X_MAS_TREE1, -1) < 10)
				{
					player.sendPacket(SystemMessageId.INCORRECT_ITEM_COUNT_2);
					return null;
				}

				player.destroyItemByItemId(ItemProcessType.FEE, X_MAS_TREE1, 10, player, true);
				player.addItem(ItemProcessType.BUY, X_MAS_TREE2, 1, player, true);
			}
			else if (@event.equalsIgnoreCase("SantaHat"))
			{
				htmltext = "<html><title>Christmas Event</title><body><br><br><table width=260><tr><td></td><td width=40></td><td width=40></td></tr><tr><td><font color=LEVEL>Santa's Hat</font></td><td width=40><img src=\"Icon.Accessory_santas_cap_i00\" width=32 height=32></td><td width=40></td></tr></table><br><br><table width=260>";
				long pieceCount = player.getInventory().getInventoryItemCount(X_MAS_TREE1, -1);
				int itemsOk = 0;

				if (pieceCount >= 10)
				{
					itemsOk = 1;
					htmltext = htmltext + "<tr><td>Christmas Tree</td><td width=40>" + pieceCount + "</td><td width=40><font color=0FF000>OK</font></td></tr>";
				}
				else
				{
					htmltext = htmltext + "<tr><td>Christmas Tree</td><td width=40>" + pieceCount + "</td><td width=40><font color=8ae2ffb>NO</font></td></tr>";
				}

				if (itemsOk == 1)
				{
					htmltext = htmltext + "<tr><td><br></td><td width=40></td><td width=40></td></tr></table><table width=260>";
					htmltext = htmltext + "<tr><td><center><button value=\"Get the hat\" action=\"bypass -h Script SavingSanta buyHat\" width=110 height=20 back=\"L2UI_ct1.button_df\" fore=\"L2UI_ct1.button_df\"></center></td></tr></table></body></html>";
				}
				else if (itemsOk == 0)
				{
					htmltext = htmltext + "</table><br><br>You do not have enough items.</center></body></html>";
				}

				return htmltext;
			}
			else if (@event.equalsIgnoreCase("buyHat"))
			{
				playSound(player, QuestSound.ITEMSOUND_QUEST_MIDDLE);
				if (player.getInventory().getInventoryItemCount(X_MAS_TREE1, -1) < 10)
				{
					player.sendPacket(SystemMessageId.INCORRECT_ITEM_COUNT_2);
					return null;
				}

				player.destroyItemByItemId(ItemProcessType.FEE, X_MAS_TREE1, 10, player, true);
				player.addItem(ItemProcessType.BUY, SANTAS_HAT_ID, 1, player, true);
			}
			else if (@event.equalsIgnoreCase("SavingSantaHat"))
			{
				htmltext = "<html><title>Christmas Event</title><body><br><br><table width=260><tr><td></td><td width=40></td><td width=40></td></tr><tr><td><font color=LEVEL>Saving Santa's Hat</font></td><td width=40><img src=\"Icon.Accessory_santas_cap_i00\" width=32 height=32></td><td width=40></td></tr></table><br><br><table width=260>";
				long pieceCount = player.getInventory().getAdena();
				int itemsOk = 0;

				if (pieceCount >= 50000)
				{
					itemsOk = 1;
					htmltext = htmltext + "<tr><td>Adena</td><td width=40>" + pieceCount + "</td><td width=40><font color=0FF000>OK</font></td></tr>";
				}

				else
				{
					htmltext = htmltext + "<tr><td>Adena</td><td width=40>" + pieceCount + "</td><td width=40><font color=8ae2ffb>NO</font></td></tr>";
				}

				if (itemsOk == 1)
				{
					htmltext = htmltext + "<tr><td><br></td><td width=40></td><td width=40></td></tr></table><table width=260>";
					htmltext = htmltext + "<tr><td><center><button value=\"Get the hat\" action=\"bypass -h Script SavingSanta buySavingHat\" width=110 height=20 back=\"L2UI_ct1.button_df\" fore=\"L2UI_ct1.button_df\"></center></td></tr></table></body></html>";
				}

				else if (itemsOk == 0)
				{
					htmltext = htmltext + "</table><br><br>You do not have enough Adena.</center></body></html>";
				}

				return htmltext;
			}
			else if (@event.equalsIgnoreCase("buySavingHat"))
			{
				playSound(player, QuestSound.ITEMSOUND_QUEST_MIDDLE);
				if (player.getInventory().getAdena() < 50000)
				{
					return null;
				}

				player.reduceAdena(ItemProcessType.FEE, 50000, player, true);
				player.addItem(ItemProcessType.BUY, BR_XMAS_GAWIBAWIBO_CAP, 1, player, true);
			}
			else if (@event.equalsIgnoreCase("HolidayFestival"))
			{
				if (_isSantaFree)
				{
					npc.broadcastPacket(new MagicSkillUse(npc, player, BR_XMAS_REWARD_BUFF, 1, 2000, 1));
					SkillData.getInstance().getSkill(BR_XMAS_REWARD_BUFF, 1).applyEffects(player, player);
				}
				else
				{
					return "savingsanta-nobuff.htm";
				}
			}
			else if (@event.equalsIgnoreCase("getWeapon"))
			{
				if ((player.getInventory().getInventoryItemCount(BR_XMAS_WPN_TICKET_NORMAL, -1) > 0) && (player.getInventory().getInventoryItemCount(BR_XMAS_WPN_TICKET_JACKPOT, -1) > 0))
				{
					return "savingsanta-noweapon.htm";
				}

				return "savingsanta-weapon.htm";
			}
			else if (@event.startsWith("weapon_"))
			{
				int itemId = JInteger.parseInt(@event.split("weapon_")[1]) - 1;
				if (player.getInventory().getInventoryItemCount(BR_XMAS_WPN_TICKET_JACKPOT, -1) > 0)
				{
					player.destroyItemByItemId(ItemProcessType.FEE, BR_XMAS_WPN_TICKET_JACKPOT, 1, player, true);
					giveWeapon(player, itemId, 10);
					player.sendPacket(SystemMessageId.INCORRECT_ITEM_COUNT_2);
				}
				else if ((player.getInventory().getInventoryItemCount(BR_XMAS_WPN_TICKET_NORMAL, -1) > 0) /* || (player.getLevel() < 20) */)
				{
					player.destroyItemByItemId(ItemProcessType.FEE, BR_XMAS_WPN_TICKET_NORMAL, 1, player, true);
					giveWeapon(player, itemId, getRandom(4, 16));
				}
			}
		}

		return null;
	}

	/**
	 * Handles the timer events of the holiday event.<br>
	 * Checks if the current time is within the event period before executing any actions.<br>
	 * Processes the Thomas, Santa, Santa blessing and special tree heal timers.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		switch (@event)
		{
			case "SLED_ANIMATION":
			{
				try
				{
					npc.getAI().setIntentionIdle();
					npc.broadcastPacket(new SocialAction(npc.getObjectId(), 1));
				}
				catch (Exception e)
				{
					// Ignore.
				}
				break;
			}
		}

		if (!isEventPeriod())
		{
			return;
		}

		if (@event.equalsIgnoreCase("ThomasQuest"))
		{
			startScriptTimer("ThomasQuest", 14400000);
			Npc thomas = addSpawn(THOMAS_D_TURKEY_ID, THOMAS_SPAWN.getX(), THOMAS_SPAWN.getY(), THOMAS_SPAWN.getZ(), THOMAS_SPAWN.getHeading(), false, 1800000);
			World.broadcastToAllOnlinePlayers(new SystemMessage(SystemMessageId.THOMAS_D_TURKEY_HAS_APPEARED_PLEASE_SAVE_SANTA));
			startScriptTimer("ThomasCast1", 15000, thomas);
			_isSantaFree = false;
		}
		else if (@event.equalsIgnoreCase("SantaSpawn"))
		{
			if (_isSantaFree)
			{
				startScriptTimer("SantaSpawn", 120000);

				// for (Player pl : L2World.getAllPlayers().values())
				foreach (Player pl in Each(World.getPlayers()))
				{
					if ((pl != null) && pl.isOnline() && (pl.getLevel() >= 20) && pl.isInCombat() && !pl.isInsideZone(ZoneId.PEACE) && !pl.isFlyingMounted())
					{
						if (_rewardedPlayers.containsKey((Penalties.Account(pl.ObjectId) ?? pl.getName())))
						{
							long elapsedTimeSinceLastRewarded = JSystem.currentTimeMillis() - _rewardedPlayers.get((Penalties.Account(pl.ObjectId) ?? pl.getName())) ?? 0;
							if (elapsedTimeSinceLastRewarded < MIN_TIME_BETWEEN_2_REWARDS)
							{
								continue;
							}
						}
						else
						{
							long time = pl.getVariables().getLong("LAST_SANTA_REWARD", 0);
							if ((JSystem.currentTimeMillis() - time) < MIN_TIME_BETWEEN_2_REWARDS)
							{
								_rewardedPlayers.put((Penalties.Account(pl.ObjectId) ?? pl.getName()), time);
								continue;
							}
						}

						int locx = (int) (pl.getX() + (getRandom(2) == 0 ? -50 : 50));
						int locy = (int) (pl.getY() + (getRandom(2) == 0 ? -50 : 50));
						int heading = LocationUtil.calculateHeadingFrom(locx, locy, pl.getX(), pl.getY());
						Npc santa = addSpawn(HOLIDAY_SANTA_ID, locx, locy, pl.getZ(), heading, false, 30000);
						_rewardedPlayers.put((Penalties.Account(pl.ObjectId) ?? pl.getName()), JSystem.currentTimeMillis());
						pl.getVariables().set("LAST_SANTA_REWARD", JSystem.currentTimeMillis());
						startScriptTimer("SantaRewarding0", 500, santa, pl);
					}
				}
			}
		}
		else if (@event.equalsIgnoreCase("ThomasCast1"))
		{
			if (!npc.isDecayed())
			{
				_isWaitingForPlayerSkill = true;
				startScriptTimer("ThomasCast2", 4000, npc);
				npc.doCast(SkillData.getInstance().getSkill(6116, 1));

				// It's hurting... I'm in pain... What can I do for the pain...
				// No... When I lose that one... I'll be in more pain...
				// Hahahah!!! I captured Santa Claus!! There will be no gifts this year!!!
				// Now! Why don't you take up the challenge?
				// Come on, I'll take all of you on!
				// How about it? I think I won?
				npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NPC_STRINGS[getRandom(6)]));
			}
			else
			{
				if (!_isSantaFree)
				{
					World.broadcastToAllOnlinePlayers(new SystemMessage(SystemMessageId.YOU_DID_NOT_RESCUE_SANTA_AND_THOMAS_D_TURKEY_HAS_DISAPPEARED));
					_isWaitingForPlayerSkill = false;
				}
			}
		}
		else if (@event.equalsIgnoreCase("ThomasCast2"))
		{
			if (!npc.isDecayed())
			{
				startScriptTimer("ThomasCast1", 13000, npc);
				npc.doCast(SkillData.getInstance().getSkill(6100, getRandom(1, 3)));

				// It's hurting... I'm in pain... What can I do for the pain...
				// No... When I lose that one... I'll be in more pain...
				// Hahahah!!! I captured Santa Claus!! There will be no gifts this year!!!
				// Now! Why don't you take up the challenge?
				// Come on, I'll take all of you on!
				// How about it? I think I won?
				npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NPC_STRINGS[getRandom(6)]));
			}
			else
			{
				if (!_isSantaFree)
				{
					World.broadcastToAllOnlinePlayers(new SystemMessage(SystemMessageId.YOU_DID_NOT_RESCUE_SANTA_AND_THOMAS_D_TURKEY_HAS_DISAPPEARED));
					_isWaitingForPlayerSkill = false;
				}
			}
		}
		else if (@event.equalsIgnoreCase("SantaRewarding0"))
		{
			startScriptTimer("SantaRewarding1", 9500, npc, player);
			npc.broadcastPacket(new SocialAction(npc.getObjectId(), 3));
		}
		else if (@event.equalsIgnoreCase("SantaRewarding1"))
		{
			startScriptTimer("SantaRewarding2", 5000, npc, player);
			npc.broadcastPacket(new SocialAction(npc.getObjectId(), 1));

			// Merry Christmas~ Thank you for rescuing me from that wretched Turkey.
			npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NPC_STRINGS[21]));
		}
		else if (@event.equalsIgnoreCase("SantaRewarding2"))
		{
			startScriptTimer("SantaRewarding3", 5000, npc, player);

			// I have a gift for $s1.
			NpcSay iHaveAGift = new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NPC_STRINGS[23]);
			iHaveAGift.addStringParameter(player.getName());
			npc.broadcastPacket(iHaveAGift);
		}
		else if (@event.equalsIgnoreCase("SantaRewarding3"))
		{
			npc.broadcastPacket(new SocialAction(npc.getObjectId(), 2));
			if (_isJackPot)
			{
				// Take a look at the inventory. Perhaps there might be a big present~
				npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NPC_STRINGS[25]));
				player.addItem(ItemProcessType.REWARD, BR_XMAS_PRESENT_JACKPOT, 1, player, true);
				_isJackPot = false;
			}
			else
			{
				// Take a look at the inventory. I hope you like the gift I gave you.
				npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NPC_STRINGS[24]));
				player.addItem(ItemProcessType.REWARD, BR_XMAS_PRESENT_NORMAL, 1, player, true);
			}
		}
		else if (@event.equalsIgnoreCase("SantaBlessings") && SANTAS_HELPER_AUTOBUFF)
		{
			startScriptTimer("SantaBlessings", 15000);
			long currentTime = JSystem.currentTimeMillis();
			foreach (Npc santaHelper1 in Each(_santaHelpers))
			{
				World.forEachVisibleObject<Player>(santaHelper1, plb => {
					if ((plb.getLevel() >= 20) && !plb.isFlyingMounted())
					{
						if (_blessedPlayers.containsKey((Penalties.Account(plb.ObjectId) ?? plb.getName())))
						{
							long elapsedTimeSinceLastBlessed = currentTime - _blessedPlayers.get((Penalties.Account(plb.ObjectId) ?? plb.getName())) ?? 0;
							if (elapsedTimeSinceLastBlessed < MIN_TIME_BETWEEN_2_BLESSINGS)
							{
								return;
							}
						}
						else
						{
							long time = plb.getVariables().getLong("LAST_SANTA_BLESSING", 0);
							if ((currentTime - time) < MIN_TIME_BETWEEN_2_BLESSINGS)
							{
								_blessedPlayers.put((Penalties.Account(plb.ObjectId) ?? plb.getName()), time);
								return;
							}
						}

						foreach (Npc santaHelper in Each(_santaHelpers))
						{
							World.forEachVisibleObject<Player>(santaHelper, playerx => {
								if (playerx.getPlayerClass().isMage())
								{
									foreach (int buffId in Each(SANTA_MAGE_BUFFS))
									{
										if (!playerx.getEffectList().isAffectedBySkill(buffId))
										{
											playerx.broadcastPacket(new MagicSkillUse(santaHelper, playerx, buffId, 1, 2000, 1));
											SkillData.getInstance().getSkill(buffId, 1).applyEffects(playerx, playerx);
											_blessedPlayers.put((Penalties.Account(playerx.ObjectId) ?? playerx.getName()), currentTime);
											playerx.getVariables().set("LAST_SANTA_BLESSING", currentTime);
										}
									}
								}
								else
								{
									foreach (int buffId in Each(SANTA_FIGHTER_BUFFS))
									{
										if (!playerx.getEffectList().isAffectedBySkill(buffId))
										{
											playerx.broadcastPacket(new MagicSkillUse(santaHelper, playerx, buffId, 1, 2000, 1));
											SkillData.getInstance().getSkill(buffId, 1).applyEffects(playerx, playerx);
											_blessedPlayers.put((Penalties.Account(playerx.ObjectId) ?? playerx.getName()), currentTime);
											playerx.getVariables().set("LAST_SANTA_BLESSING", currentTime);
										}
									}
								}
							});
						}
					}
				});
			}
		}
		else if (@event.equalsIgnoreCase("SpecialTreeHeal"))
		{
			startScriptTimer("SpecialTreeHeal", 9000);
			foreach (Npc tree in Each(_specialTrees))
			{
				World.forEachVisibleObject<Player>(tree, playerr => {
					int xxMin = tree.getX() - 60;
					int yyMin = tree.getY() - 60;
					int xxMax = tree.getX() + 60;
					int yyMax = tree.getY() + 60;
					int playerX = playerr.getX();
					int playerY = playerr.getY();

					if ((playerX > xxMin) && (playerX < xxMax) && (playerY > yyMin) && (playerY < yyMax))
					{
						SkillData.getInstance().getSkill(2139, 1).applyEffects(tree, playerr);
					}
				});
			}
		}
	}

	/**
	 * This method is called when an {@code Npc} spawns.<br>
	 * It adds the spawned {@code Npc} to the internal list of special trees.
	 */
	public override void onSpawn(Npc npc)
	{
		_specialTrees.add(npc);
	}

	/**
	 * Handles the logic when an {@code Npc} sees a specific skill used by a {@code Player}.<br>
	 * This method checks if the skill ID falls within a specific range.<br>
	 * If it does, it broadcasts a special packet and applies corresponding effects.
	 */
	public override void onSkillSee(Npc npc, Player caster, Skill skill, List<WorldObject> targets, bool isSummon)
	{
		if (_isWaitingForPlayerSkill && (skill.getId() > 21013) && (skill.getId() < 21017))
		{
			int skillId = skill.getId();
			caster.broadcastPacket(new MagicSkillUse(caster, caster, 23019, skillId - 21013, 3000, 1));
			SkillData.getInstance().getSkill(23019, skillId - 21013).applyEffects(caster, caster);
		}
	}

	/**
	 * This method handles the logic after a player finishes using a skill on an {@code Npc}.<br>
	 * It specifically checks for rock-paper-scissors interactions with Turkey.<br>
	 * The method determines winners, applies effects, and triggers quest rewards or NPC dialogue.
	 */
	public override void onSpellFinished(Npc npc, Player player, Skill skill)
	{
		// Turkey's choices are Scissors for Level 1, Rock for Level 2, and Paper for Level 3.
		if (skill.getId() == 6100)
		{
			_isWaitingForPlayerSkill = false;
			foreach (Player pl in Each(World.getVisibleObjectsInRange<Player>(npc, 600)))
			{
				// Level 1 is Scissors, Level 2 is Rock, and Level 3 is Paper.
				if (!pl.isAffectedBySkill(23019))
				{
					continue;
				}

				int result = pl.getEffectList().getBuffInfoBySkillId(23019).getSkill().getLevel() - skill.getLevel();

				switch (result)
				{
					case 0:
					{
						// Oh. I'm bored.
						npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NPC_STRINGS[15]));
						break;
					}
					case -1:
					case 2:
					{
						// Now!! Those of you who lost, go away!
						// What a bunch of losers.
						npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NPC_STRINGS[6 + getRandom(2)]));
						pl.broadcastPacket(new MagicSkillUse(pl, pl, 23023, 1, 3000, 1));
						pl.getEffectList().stopSkillEffects(SkillFinishType.REMOVED, 23022);
						break;
					}
					case 1:
					case -2:
					{
						int level = (pl.isAffectedBySkill(23022) ? (pl.getEffectList().getBuffInfoBySkillId(23022).getSkill().getLevel() + 1) : 1);
						pl.broadcastPacket(new MagicSkillUse(pl, pl, 23022, level, 3000, 1));
						SkillData.getInstance().getSkill(23022, level).applyEffects(pl, pl);

						switch (level)
						{
							case 1:
							case 2:
							{
								// Ah, okay...
								// Agh!! I wasn't going to do that!
								// You're cursed!! Oh.. What?
								// Have you done nothing but rock-paper-scissors??
								npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NPC_STRINGS[10 + getRandom(4)]));
								break;
							}
							case 3:
							{
								SkillData.getInstance().getSkill(23018, 1).applyEffects(pl, pl);

								// Stop it, no more... I did it because I was too lonely...
								npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NPC_STRINGS[13]));
								break;
							}
							case 4:
							{
								World.broadcastToAllOnlinePlayers(new SystemMessage(SystemMessageId.YOU_HAVE_DEFEATED_THOMAS_D_TURKEY_AND_RESCUED_SANTA));

								// I have to release Santa... How infuriating!!!
								// I hate happy Merry Christmas!!!
								npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NPC_STRINGS[14 + getRandom(2)]));

								startScriptTimer("SantaSpawn", 120000);
								Npc holidaySled = addSpawn(HOLIDAY_SLED_ID, 117935, -126003, -2585, 54625, false, 12000);

								// Message from Santa Claus: Many blessings to $s1, who saved me~
								int objectId = holidaySled.getObjectId();
								int holidaySledId = holidaySled.getId();
								NpcSay santaSaved = new NpcSay(objectId, ChatType.NPC_SHOUT, holidaySledId, NPC_STRINGS[28]);
								santaSaved.addStringParameter(pl.getName());
								holidaySled.broadcastPacket(santaSaved);

								// Oh ho ho.... Merry Christmas!!
								holidaySled.broadcastPacket(new NpcSay(objectId, ChatType.NPC_GENERAL, holidaySledId, NPC_STRINGS[17]));

								if (getRandom(100) > 90)
								{
									_isJackPot = true;
									pl.addItem(ItemProcessType.REWARD, BR_XMAS_PRESENT_JACKPOT, 1, pl, true);
								}
								else
								{
									pl.addItem(ItemProcessType.REWARD, BR_XMAS_PRESENT_NORMAL, 1, pl, true);
								}

								startScriptTimer("SLED_ANIMATION", 7000, holidaySled);
								npc.decayMe();
								_isSantaFree = true;
								break;
							}
						}
						break;
					}
				}
			}
		}
	}

	/**
	 * Determines the dialogue to display when a {@code Player} talks to an {@code Npc} for the first time.<br>
	 * This method checks the unique ID of the {@code Npc} to decide which HTML file to return.<br>
	 * It returns {@code null} if no specific dialogue is assigned.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		switch (npc.getId())
		{
			case THOMAS_D_TURKEY_ID:
			case HOLIDAY_SANTA_ID:
			case HOLIDAY_SLED_ID:
			{
				player.sendPacket(ActionFailed.STATIC_PACKET);
				return null;
			}
			case SANTA_TRAINEE_ID:
			{
				return SAVING_SANTA ? "savingsanta.htm" : "santa.htm";
			}
			default:
			{
				return null;
			}
		}
	}

	/**
	 * Removes all active Santa helpers from the world.<br>
	 * Deletes all special trees associated with the event.<br>
	 * Calls the superclass {@code unload()} method to finish cleanup.
	 */
	public override void unload()
	{
		foreach (Npc santaHelper in Each(_santaHelpers))
		{
			santaHelper.deleteMe();
		}

		foreach (Npc specialTree in Each(_specialTrees))
		{
			specialTree.deleteMe();
		}

		base.unload();
	}

	/**
	 * This method is called when a {@code Player} enters the aggro range of an {@code Npc}.<br>
	 * It handles specific dialogue for certain NPCs like Thomas D. Turkey.
	 */
	public override void onAggroRangeEnter(Npc npc, Player player, bool isSummon)
	{
		// FIXME: Increase Thomas D. Turkey aggro rage.
		if (npc.getId() == THOMAS_D_TURKEY_ID)
		{
			// I guess you came to rescue Santa. But you picked the wrong person.
			npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NPC_STRINGS[8]));
		}
	}

	private static void giveWeapon(Player player, int index, int enchant)
	{
		if ((index < 0) || (index >= WEAPON_REWARDS.Length))
		{
			return;
		}

		Item weapon = player.addItem(ItemProcessType.REWARD, WEAPON_REWARDS[index], 1, player, true);
		if (weapon != null)
		{
			weapon.Stack.Enchant = enchant;
			player.Changed();
		}
	}
}
