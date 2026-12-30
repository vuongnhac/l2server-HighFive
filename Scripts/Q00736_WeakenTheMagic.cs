#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00736_WeakenTheMagic : TerritoryWarSuperClass
{
	public Q00736_WeakenTheMagic()
	{
		Id=736;
		CLASS_IDS = new int[]
		{
			40,
			110,
			27,
			103,
			13,
			95,
			12,
			94,
			41,
			111,
			28,
			104,
			14,
			96
		};
		RANDOM_MIN = 10;
		RANDOM_MAX = 15;
		npcString = new NpcStringId[]
		{
			NpcStringId.YOU_HAVE_DEFEATED_S2_OF_S1_ENEMIES,
			NpcStringId.YOU_WEAKENED_THE_ENEMY_S_MAGIC
		};
	}
}
