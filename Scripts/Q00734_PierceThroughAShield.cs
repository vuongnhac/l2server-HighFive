#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00734_PierceThroughAShield : TerritoryWarSuperClass
{
	public Q00734_PierceThroughAShield()
	{
		Id=734;
		CLASS_IDS = new int[]
		{
			6,
			91,
			5,
			90,
			20,
			99,
			33,
			106
		};
		RANDOM_MIN = 10;
		RANDOM_MAX = 15;
		npcString = new NpcStringId[]
		{
			NpcStringId.YOU_HAVE_DEFEATED_S2_OF_S1_KNIGHTS,
			NpcStringId.YOU_WEAKENED_THE_ENEMY_S_DEFENSE
		};
	}
}
