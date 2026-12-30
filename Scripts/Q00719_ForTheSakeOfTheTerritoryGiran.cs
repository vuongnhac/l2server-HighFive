#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00719_ForTheSakeOfTheTerritoryGiran : TerritoryWarSuperClass
{
	public Q00719_ForTheSakeOfTheTerritoryGiran()
	{
		Id=719;
		CATAPULT_ID = 36501;
		TERRITORY_ID = 83;
		LEADER_IDS = new int[]
		{
			36520,
			36522,
			36525,
			36593
		};
		GUARD_IDS = new int[]
		{
			36521,
			36523,
			36524
		};
		npcString = new NpcStringId[]
		{
			NpcStringId.THE_CATAPULT_OF_GIRAN_HAS_BEEN_DESTROYED
		};
		registerKillIds();
	}
}
