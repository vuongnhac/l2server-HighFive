namespace HighFiveQuests;

internal static partial class QuestMasterHandler
{
    internal static readonly List<string> Missing = [];
    internal static readonly List<string> Failed = [];

    internal static Quest[] Load()
    {
        var types = typeof(Quest).Assembly.GetTypes()
            .Where(t => !t.IsAbstract && t.IsSubclassOf(typeof(Quest)) && !t.IsSubclassOf(typeof(NpcScript))&&t.Name.StartsWith("Q"))
            .ToDictionary(t => t.Name);
        var quests = new List<Quest>();
        // Preserve the source registration order, then load local extensions.
        foreach (var name in Registration.Concat(types.Keys.Order()).Distinct())
        {
            if (!types.TryGetValue(name, out var type))
            {
                Missing.Add(name);
                continue;
            }
            try { quests.Add((Quest)Activator.CreateInstance(type, true)!); }
            catch (Exception ex)
            {
                Failed.Add(name);
                Console.Error.WriteLine($"QuestMasterHandler failed loading {name}: {ex.GetBaseException()}");
            }
        }
        return quests.OrderBy(q => q.Id).ToArray();
    }
}
