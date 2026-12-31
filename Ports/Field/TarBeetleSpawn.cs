#nullable disable
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/// <summary>Keeps the lava fields of the Forge of the Gods filled with tar beetles.</summary>
internal sealed class TarBeetleSpawn
{
	private const int TAR_BEETLE = 18804;

	sealed class Field(int most, List<PolygonTerritory> grounds, List<List<PolygonTerritory>> holes)
	{
		internal readonly List<Npc> Live = [];

		private Location Place()
		{
			int pick = Rnd.get(grounds.Count);
			for (int i = 0; i < 100; i++)
			{
				Location at = grounds[pick].getRandomPoint();
				if (!holes[pick].Any(h => h.isInside(at.getX(), at.getY())))
				{
					return at;
				}
			}
			return null;
		}

		internal void Refresh(int index)
		{
			while (Live.Count < most && Place() is { } at)
			{
				SpawnPoint spawn = new SpawnPoint(TAR_BEETLE);
				spawn.setHeading(Rnd.get(65535));
				spawn.setXYZ(at.getX(), at.getY(), GeoEngine.getInstance().getHeight(at));
				Npc npc = spawn.doSpawn();
				spawn.stopRespawn();
				if (npc == null)
				{
					return;
				}
				npc.setRandomWalking(false);
				npc.setImmobilized(true);
				npc.setInvul(true);
				npc.disableCoreAI(true);
				npc.setScriptValue(5);
				npc.getVariables().set("zoneIndex", index);
				Live.Add(npc);
			}
		}

		internal void Recharge()
		{
			foreach (Npc npc in Live.ToArray())
			{
				int value = npc.getScriptValue();
				if (value == 5)
				{
					npc.deleteMe();
					Live.Remove(npc);
				}
				else
				{
					npc.setScriptValue(value + 1);
				}
			}
		}
	}

	private readonly List<Field> fields = [];

	internal TarBeetleSpawn()
	{
		foreach (var e in System.Xml.Linq.XElement.Load(Path.Combine(AppContext.BaseDirectory, "Data", "tar_beetle.xml")).Elements("spawnZone"))
		{
			var zones = e.Elements("zone").ToList();
			fields.Add(new Field((int)e.Attribute("maxNpcCount"), zones.Select(PolygonTerritory.Parse).ToList(), zones.Select(z => z.Elements("bannedZone").Select(PolygonTerritory.Parse).ToList()).ToList()));
		}
		ThreadPool.scheduleAtFixedRate(() => { for (int i = 0; i < fields.Count; i++) { fields[i].Refresh(i); } }, 1000, 60000);
		ThreadPool.scheduleAtFixedRate(() => fields.ForEach(f => f.Recharge()), 300000, 300000);
	}

	public void removeBeetle(Npc npc)
	{
		fields[npc.getVariables().getInt("zoneIndex", 0)].Live.Remove(npc);
		npc.deleteMe();
	}
}
