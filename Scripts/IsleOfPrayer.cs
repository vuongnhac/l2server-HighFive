#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class IsleOfPrayer : NpcScript
{
	
	private const int YELLOW_SEED_OF_EVIL_SHARD = 9593;
	private const int GREEN_SEED_OF_EVIL_SHARD = 9594;
	private const int BLUE_SEED_OF_EVIL_SHARD = 9595;
	private const int RED_SEED_OF_EVIL_SHARD = 9596;
	
	
	private static readonly Dictionary<int, ItemChanceHolder> MONSTERS = new();
	static IsleOfPrayer()
 {
		MONSTERS.Add(22257, new ItemChanceHolder(YELLOW_SEED_OF_EVIL_SHARD, 2087)); 
		MONSTERS.Add(22258, new ItemChanceHolder(YELLOW_SEED_OF_EVIL_SHARD, 2147)); 
		MONSTERS.Add(22259, new ItemChanceHolder(YELLOW_SEED_OF_EVIL_SHARD, 2642)); 
		MONSTERS.Add(22260, new ItemChanceHolder(YELLOW_SEED_OF_EVIL_SHARD, 2292)); 
		MONSTERS.Add(22261, new ItemChanceHolder(GREEN_SEED_OF_EVIL_SHARD, 1171)); 
		MONSTERS.Add(22262, new ItemChanceHolder(GREEN_SEED_OF_EVIL_SHARD, 1173)); 
		MONSTERS.Add(22263, new ItemChanceHolder(GREEN_SEED_OF_EVIL_SHARD, 1403)); 
		MONSTERS.Add(22264, new ItemChanceHolder(GREEN_SEED_OF_EVIL_SHARD, 1207)); 
		MONSTERS.Add(22265, new ItemChanceHolder(RED_SEED_OF_EVIL_SHARD, 575)); 
		MONSTERS.Add(22266, new ItemChanceHolder(RED_SEED_OF_EVIL_SHARD, 493)); 
		MONSTERS.Add(22267, new ItemChanceHolder(RED_SEED_OF_EVIL_SHARD, 770)); 
		MONSTERS.Add(22268, new ItemChanceHolder(BLUE_SEED_OF_EVIL_SHARD, 987)); 
		MONSTERS.Add(22269, new ItemChanceHolder(BLUE_SEED_OF_EVIL_SHARD, 995)); 
		MONSTERS.Add(22270, new ItemChanceHolder(BLUE_SEED_OF_EVIL_SHARD, 1008)); 
		MONSTERS.Add(22271, new ItemChanceHolder(BLUE_SEED_OF_EVIL_SHARD, 1008)); 
	}
	
	
	private IsleOfPrayer()
	{
		addKillId(MONSTERS.Keys.ToArray());
	}
	
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		ItemChanceHolder holder = MONSTERS[npc.getId()];
		if (getRandom(10000) <= holder.getChance())
		{
			npc.dropItem(killer, holder);
		}
	}
	
	
	
}
