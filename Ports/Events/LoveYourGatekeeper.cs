#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Handles the logic for the {@code LoveYourGatekeeper} event.<br>
 * This class manages the progression and requirements of the specific gatekeeper activity.
 */
internal class LoveYourGatekeeper : LongTimeEvent
{
	// NPC
	private const int GATEKEEPER = 32477;

	// Item
	private const int GATEKEEPER_TRANSFORMATION_STICK = 12814;

	// Skills
	private static readonly SkillHolder TELEPORTER_TRANSFORM = new SkillHolder(5655, 1);

	// Misc
	private const int HOURS = 24;
	private const int PRICE = 10000;
	private const string REUSE = "LoveYourGatekeeper" + "_reuse";

	/**
	 * Private constructor for the {@code LoveYourGatekeeper} class.<br>
	 * This constructor initializes the event by registering required NPC IDs.<br>
	 * It sets up the starting NPC and talk IDs for the gatekeeper.
	 */
	private LoveYourGatekeeper()
	{
		addStartNpc(GATEKEEPER);
		addFirstTalkId(GATEKEEPER);
		addTalkId(GATEKEEPER);
		addVariableToClear(REUSE);
	}

	/**
	 * Handles specific logic for the Love Your Gatekeeper event.<br>
	 * It processes actions like purchasing a transformation stick or casting a skill.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		switch (@event)
		{
			case "transform_stick":
			{
				if (player.getAdena() >= PRICE)
				{
					long reuse = player.getVariables().getLong(REUSE, 0);
					if (reuse > JSystem.currentTimeMillis())
					{
						long remainingTime = (reuse - JSystem.currentTimeMillis()) / 1000;
						int hours = (int) (remainingTime / 3600);
						int minutes = (int) ((remainingTime % 3600) / 60);
						SystemMessage sm = new SystemMessage(SystemMessageId.S1_WILL_BE_AVAILABLE_FOR_RE_USE_AFTER_S2_HOUR_S_S3_MINUTE_S);
						sm.addItemName(GATEKEEPER_TRANSFORMATION_STICK);
						sm.addInt(hours);
						sm.addInt(minutes);
						player.sendPacket(sm);
					}
					else
					{
						takeItems(player, Inventory.ADENA_ID, PRICE);
						giveItems(player, GATEKEEPER_TRANSFORMATION_STICK, 1);
						player.getVariables().set(REUSE, JSystem.currentTimeMillis() + (HOURS * 3600000));
					}
				}
				else
				{
					return "32477-3.htm";
				}

				return null;
			}
			case "transform":
			{
				if (!player.isTransformed())
				{
					player.doCast(TELEPORTER_TRANSFORM.getSkill());
				}

				return null;
			}
		}

		return @event;
	}

	/**
	 * This method handles the initial interaction between a {@code Player} and an {@code Npc}.<br>
	 * It returns the name of the HTML file to display.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		return "32477.htm";
	}

	/**
	 * This is the entry point for the {@code LoveYourGatekeeper} class.<br>
	 * It initializes a new instance of the event.
	 */

}
