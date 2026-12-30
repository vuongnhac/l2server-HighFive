#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00718_ForTheSakeOfTheTerritoryDion : TerritoryWarSuperClass
{
	public Q00718_ForTheSakeOfTheTerritoryDion()
	{
		Id=718;
		CATAPULT_ID = 36500;
		TERRITORY_ID = 82;
		LEADER_IDS = new int[]
		{
			36514,
			36516,
			36519,
			36592
		};
		GUARD_IDS = new int[]
		{
			36515,
			36517,
			36518
		};
		npcString = new NpcStringId[]
		{
			NpcStringId.THE_CATAPULT_OF_DION_HAS_BEEN_DESTROYED
		};
		registerKillIds();
	}
}
