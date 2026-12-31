using System.Globalization;
namespace HighFiveWorld;

/// <summary>
/// Where the ground is inside the spawn areas (Data/ground.tsv, made by tools/ground.py from the maps of the client). The data of
/// the game gives an area only its lowest and highest height. The original server finds the ground with geodata; without that,
/// units would stand at the bottom of their area, mostly under the ground.
/// The client takes the place of a creature for the middle of its body, so it has to be half its size above the floor. Geodata files, where present, take precedence.
/// </summary>
internal static class Ground
{
    static readonly Dictionary<string,(int X,int Y,int Z)[]> areas=[];
    static readonly Dictionary<(int,int,int),int> spots=[];
    static Ground()
    {
        string file=Path.Combine(AppContext.BaseDirectory,"Data","ground.tsv");
        if(!File.Exists(file))return;
        static (int X,int Y,int Z) Read(string text){var n=text.Split(',');return (Number(n[0]),Number(n[1]),Number(n[2]));}
        foreach(string line in File.ReadLines(file))
        {
            var cells=line.Split('\t');if(cells.Length!=3)continue;
            if(cells[0]=="spot")spots[Read(cells[1])]=Number(cells[2]);
            else areas[cells[1]]=[..cells[2].Split(' ').Select(Read)];
        }
    }
    internal static IReadOnlyDictionary<(int X,int Y,int Z),int> Spots=>spots;
    static int Number(string text)=>int.Parse(text,CultureInfo.InvariantCulture);
    internal static string Key(int low,int high,IEnumerable<(int X,int Y)> corners)
        =>string.Create(CultureInfo.InvariantCulture,$"{low},{high},")+string.Join(',',corners.Select(c=>string.Create(CultureInfo.InvariantCulture,$"{c.X},{c.Y}")));
    /// <summary>Known points on the ground of an area, none if the area is not listed.</summary>
    internal static (int X,int Y,int Z)[] Of(string key)=>areas.GetValueOrDefault(key)??[];
    /// <summary>
    /// The height for a fixed place. Nobody stands deeper than on the floor there. Monsters come down to it as well, as the
    /// original server does with geodata; other creatures may have been put higher on purpose.
    /// </summary>
    internal static int Height(Species? who,int x,int y,int z)
    {
        if(who==null||!spots.TryGetValue((x,y,z),out int floor))return z;
        int stands=On(floor,who.Height);if(z<stands)return stands;
        return who.Kind is "Monster" or "RaidBoss" or "GrandBoss" or "Chest"&&!who.Flying&&!ZoneManager.Wet(x,y,z)?stands:z;
    }
    internal static int On(int floor,double body)=>floor+(int)Math.Round(body);
}
