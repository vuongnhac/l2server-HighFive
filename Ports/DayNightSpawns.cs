namespace HighFiveQuests;
internal static class DayNightSpawns
{
    internal static bool? Phase(string? name)=>name?.ToLowerInvariant() switch{"daytime"=>false,"nighttime"=>true,_=>null};
    internal static bool Visible(bool? phase,bool night)=>phase==null||phase==night;
}
