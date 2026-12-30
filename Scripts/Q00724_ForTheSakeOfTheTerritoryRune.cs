#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00724_ForTheSakeOfTheTerritoryRune : TerritoryWarSuperClass
{
	public Q00724_ForTheSakeOfTheTerritoryRune()
	{
		Id=724;
		CATAPULT_ID = 36506;
		TERRITORY_ID = 88;
		LEADER_IDS = new int[]
		{
			36550,
			36552,
			36555,
			36598
		};
		GUARD_IDS = new int[]
		{
			36551,
			36553,
			36554
		};
		npcString = new NpcStringId[]
		{
			NpcStringId.THE_CATAPULT_OF_RUNE_HAS_BEEN_DESTROYED
		};
		registerKillIds();
	}
}
