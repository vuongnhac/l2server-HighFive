#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00721_ForTheSakeOfTheTerritoryAden : TerritoryWarSuperClass
{
	public Q00721_ForTheSakeOfTheTerritoryAden()
	{
		Id=721;
		CATAPULT_ID = 36503;
		TERRITORY_ID = 85;
		LEADER_IDS = new int[]
		{
			36532,
			36534,
			36537,
			36595
		};
		GUARD_IDS = new int[]
		{
			36533,
			36535,
			36536
		};
		npcString = new NpcStringId[]
		{
			NpcStringId.THE_CATAPULT_OF_ADEN_HAS_BEEN_DESTROYED
		};
		registerKillIds();
	}
}
