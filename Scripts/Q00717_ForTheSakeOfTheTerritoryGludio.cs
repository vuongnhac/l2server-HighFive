#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00717_ForTheSakeOfTheTerritoryGludio : TerritoryWarSuperClass
{
	public Q00717_ForTheSakeOfTheTerritoryGludio()
	{
		Id=717;
		CATAPULT_ID = 36499;
		TERRITORY_ID = 81;
		LEADER_IDS = new int[]
		{
			36508,
			36510,
			36513,
			36591
		};
		GUARD_IDS = new int[]
		{
			36509,
			36511,
			36512
		};
		npcString = new NpcStringId[]
		{
			NpcStringId.THE_CATAPULT_OF_GLUDIO_HAS_BEEN_DESTROYED
		};
		registerKillIds();
	}
}
