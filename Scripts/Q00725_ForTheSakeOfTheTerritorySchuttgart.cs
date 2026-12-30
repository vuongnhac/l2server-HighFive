#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00725_ForTheSakeOfTheTerritorySchuttgart : TerritoryWarSuperClass
{
	public Q00725_ForTheSakeOfTheTerritorySchuttgart()
	{
		Id=725;
		CATAPULT_ID = 36507;
		TERRITORY_ID = 89;
		LEADER_IDS = new int[]
		{
			36556,
			36558,
			36561,
			36599
		};
		GUARD_IDS = new int[]
		{
			36557,
			36559,
			36560
		};
		npcString = new NpcStringId[]
		{
			NpcStringId.THE_CATAPULT_OF_SCHUTTGART_HAS_BEEN_DESTROYED
		};
		registerKillIds();
	}
}
