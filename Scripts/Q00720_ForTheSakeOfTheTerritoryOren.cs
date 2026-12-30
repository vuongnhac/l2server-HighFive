#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00720_ForTheSakeOfTheTerritoryOren : TerritoryWarSuperClass
{
	public Q00720_ForTheSakeOfTheTerritoryOren()
	{
		Id=720;
		CATAPULT_ID = 36502;
		TERRITORY_ID = 84;
		LEADER_IDS = new int[]
		{
			36526,
			36528,
			36531,
			36594
		};
		GUARD_IDS = new int[]
		{
			36527,
			36529,
			36530
		};
		npcString = new NpcStringId[]
		{
			NpcStringId.THE_CATAPULT_OF_OREN_HAS_BEEN_DESTROYED
		};
		registerKillIds();
	}
}
