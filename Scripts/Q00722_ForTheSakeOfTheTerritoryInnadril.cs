#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00722_ForTheSakeOfTheTerritoryInnadril : TerritoryWarSuperClass
{
	public Q00722_ForTheSakeOfTheTerritoryInnadril()
	{
		Id=722;
		CATAPULT_ID = 36504;
		TERRITORY_ID = 86;
		LEADER_IDS = new int[]
		{
			36538,
			36540,
			36543,
			36596
		};
		GUARD_IDS = new int[]
		{
			36539,
			36541,
			36542
		};
		npcString = new NpcStringId[]
		{
			NpcStringId.THE_CATAPULT_OF_INNADRIL_HAS_BEEN_DESTROYED
		};
		registerKillIds();
	}
}
