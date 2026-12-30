#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This packet handles the registration window of the Aerial Cleft.<br>
 * It sends the waiting list of both teams and every change made to it.
 * @author Altur
 */
internal class ExCleftList : TranslatedPacket
{
	private readonly CleftListType _type;
	private AerialCleftTeam _blueTeam;
	private AerialCleftTeam _redTeam;
	private Player _player;
	private int _objectId;
	private int _teamId;
	private int _oldTeamId;

	/**
	 * Creates a packet that closes the registration window.
	 * @param type The {@code CleftListType.CLOSE} operation.
	 */
	public ExCleftList(CleftListType type)
	{
		_type = type;
	}

	/**
	 * Creates a packet that sends the whole waiting list.
	 * @param type The {@code CleftListType.TOTAL} operation.
	 * @param blueTeam The blue team.
	 * @param redTeam The red team.
	 */
	public ExCleftList(CleftListType type, AerialCleftTeam blueTeam, AerialCleftTeam redTeam)
	{
		_type = type;
		_blueTeam = blueTeam;
		_redTeam = redTeam;
	}

	/**
	 * Creates a packet that adds a player to the waiting list.
	 * @param type The {@code CleftListType.ADD} operation.
	 * @param player The registered player.
	 * @param teamId The team the player joined.
	 */
	public ExCleftList(CleftListType type, Player player, int teamId)
	{
		_type = type;
		_player = player;
		_teamId = teamId;
	}

	/**
	 * Creates a packet that removes a player from the waiting list.
	 * @param type The {@code CleftListType.REMOVE} operation.
	 * @param objectId The object id of the player that left.
	 * @param teamId The team the player was registered in.
	 */
	public ExCleftList(CleftListType type, int objectId, int teamId)
	{
		_type = type;
		_objectId = objectId;
		_teamId = teamId;
	}

	/**
	 * Creates a packet that moves a player from one team to the other.
	 * @param type The {@code CleftListType.TEAM_CHANGE} operation.
	 * @param objectId The object id of the moved player.
	 * @param oldTeamId The team the player is leaving.
	 * @param newTeamId The team the player is joining.
	 */
	public ExCleftList(CleftListType type, int objectId, int oldTeamId, int newTeamId)
	{
		_type = type;
		_objectId = objectId;
		_oldTeamId = oldTeamId;
		_teamId = newTeamId;
	}

	protected override void writeImpl(WriteBuffer buffer)
	{
		buffer.writeId(ServerPackets.EX_CLEFT_LIST);
		buffer.writeInt(_type.getType());
		switch (_type)
		{
			case CleftListType.TOTAL:
			{
				buffer.writeInt(AerialCleftConfig.CLEFT_MIN_TEAM_PLAYERS);
				buffer.writeInt(unchecked((int)0xffffffff));
				buffer.writeInt(_blueTeam.getPlayerCount());
				foreach (CleftPlayer cleftPlayer in Each(_blueTeam.getPlayers()))
				{
					buffer.writeInt(cleftPlayer.getObjectId());
					buffer.writeString(cleftPlayer.getPlayer().getName());
				}

				buffer.writeInt(_redTeam.getPlayerCount());
				foreach (CleftPlayer cleftPlayer in Each(_redTeam.getPlayers()))
				{
					buffer.writeInt(cleftPlayer.getObjectId());
					buffer.writeString(cleftPlayer.getPlayer().getName());
				}
				break;
			}
			case CleftListType.ADD:
			{
				buffer.writeInt(_teamId);
				buffer.writeInt(_player.getObjectId());
				buffer.writeString(_player.getName());
				break;
			}
			case CleftListType.REMOVE:
			{
				buffer.writeInt(_teamId);
				buffer.writeInt(_objectId);
				break;
			}
			case CleftListType.TEAM_CHANGE:
			{
				buffer.writeInt(_objectId);
				buffer.writeInt(_oldTeamId);
				buffer.writeInt(_teamId);
				break;
			}
			default:
			{
				break;
			}
		}
	}
}
