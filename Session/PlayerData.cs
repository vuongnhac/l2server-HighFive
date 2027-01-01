using System.Xml.Linq;

public record ClassInfo(int Id, string Name, int? Parent);
public record Equipment(int Id, long Count, bool Equipped);
public record StartKey(int Page, int Slot, string Type, int Id, int Level);

public sealed class PlayerData
{
    readonly long[] experience;
    readonly double[] loss, karma;
    readonly Dictionary<int, Equipment[]> gear;
    readonly Dictionary<int, StartKey[]> keys;
    public IReadOnlyDictionary<int, ClassInfo> Classes { get; }
    public int MaxLevel => Math.Min(experience.Length - 2, HighFiveWorld.PlayerConfig.PLAYER_MAXIMUM_LEVEL);
    public int MaxPetLevel { get; }

    /// <summary>Starting values, growth tables and first skills of characters.</summary>
    internal static string Folder=>Path.Combine(AppContext.BaseDirectory,"Data","player");
    public PlayerData(string path, int maximumPlayerLevel = 85)
    {
        XElement Read(string name) => XElement.Load(Path.Combine(path, name + ".xml"));
        var table = Read("experience");
        if (maximumPlayerLevel < 1) throw new ArgumentOutOfRangeException(nameof(maximumPlayerLevel));
        int limit = Math.Min(maximumPlayerLevel, (int)table.Attribute("maxLevel")!) + 1;
        MaxPetLevel = Math.Min((int)table.Attribute("maxPetLevel")!, limit);
        experience = new long[limit + 1];
        foreach (var row in table.Elements("experience"))
        {
            int level = (int)row.Attribute("level")!;
            if (level <= limit) experience[level] = (long)row.Attribute("tolevel")!;
        }
        for (int i = 2; i <= limit; ++i)
            if (experience[i] <= experience[i-1]) throw new InvalidDataException($"EXP level {i}");

        double[] Modifiers(string name)
        {
            var result = Enumerable.Repeat(1d, maximumPlayerLevel + 1).ToArray();
            foreach (var row in Read(name).Elements())
            {
                int level = (int)row.Attribute("level")!;
                if (level < result.Length) result[level] = (double)row.Attribute("val")!;
            }
            return result;
        }
        loss = Modifiers("experienceLoss");
        karma = Modifiers("karmaLoss");
        Classes = Read("classList").Elements("class").Select(x =>
            new ClassInfo((int)x.Attribute("classId")!, (string)x.Attribute("name")!,
                (int?)x.Attribute("parentClassId") is > 0 ? (int?)x.Attribute("parentClassId") : null))
            .ToDictionary(x => x.Id);
        gear = Read("initialEquipment").Elements("equipment").ToDictionary(
            x => (int)x.Attribute("classId")!, x => x.Elements("item").Select(i =>
                new Equipment((int)i.Attribute("id")!, (long?)i.Attribute("count") ?? 1,
                    (bool?)i.Attribute("equipped") ?? false)).ToArray());
        keys = Read("initialShortcuts").Elements("shortcuts").ToDictionary(
            x => (int?)x.Attribute("classId") ?? -1, x => x.Elements("page").SelectMany(p =>
                p.Elements("slot").Select(s => new StartKey((int)p.Attribute("pageId")!,
                    (int)s.Attribute("slotId")!, (string)s.Attribute("shortcutType")!,
                    (int)s.Attribute("shortcutId")!, (int?)s.Attribute("shortcutLevel") ?? 0))).ToArray());
    }
    public long ExpForLevel(int level) => experience[Math.Min(level, MaxLevel + 1)];
    public double PercentLost(int level) => loss[Math.Min(level, loss.Length - 1)];
    public double KarmaModifier(int level) => karma[Math.Min(level, karma.Length - 1)];
    public IEnumerable<Equipment> Gear(int id) => gear.GetValueOrDefault(id) ?? [];
    public IEnumerable<StartKey> ShortcutDefinitions(int id) =>
        (keys.GetValueOrDefault(-1) ?? []).Concat(keys.GetValueOrDefault(id) ?? []);
    public int LevelForExp(long xp)
    {
        int index = Array.BinarySearch(experience, 1, MaxLevel, Math.Max(0, xp));
        return index >= 0 ? index : ~index - 1;
    }
}
