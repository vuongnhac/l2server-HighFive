using System.Buffers.Binary;
using System.IO.Compression;
namespace HighFiveWorld;

/// <summary>
/// Heights of the open land (Data/terrain.gz, made by tools/ground.py from the maps of the client). It knows no buildings, bridges
/// or caves, so it only guides those who already are on the land. Geodata files, where present, take precedence.
/// </summary>
internal static class Land
{
    const int SIDE=256,STEP=128,TILE=SIDE*STEP;
    const short HOLE=short.MinValue;
    /// <summary>Within this much of its proper height above the land a creature stands on it.</summary>
    const int NEAR=60;
    static readonly Dictionary<(int,int),short[]> maps=Load();
    static Dictionary<(int,int),short[]> Load()
    {
        var all=new Dictionary<(int,int),short[]>();string file=Path.Combine(AppContext.BaseDirectory,"Data","terrain.gz");
        if(!File.Exists(file))return all;
        using var stream=new GZipStream(File.OpenRead(file),CompressionMode.Decompress);var block=new byte[2+SIDE*SIDE*2];
        while(stream.ReadAtLeast(block,block.Length,false)==block.Length)
        {
            var heights=new short[SIDE*SIDE];
            for(int i=0;i<heights.Length;i++)heights[i]=BinaryPrimitives.ReadInt16LittleEndian(block.AsSpan(2+i*2));
            all[(block[0],block[1])]=heights;
        }
        return all;
    }
    static short Corner(int i,int j)=>maps.TryGetValue(((i>>8)+20,(j>>8)+18),out var h)?h[(j&255)*SIDE+(i&255)]:HOLE;
    /// <summary>The height of the land, null over a hole or off the known maps.</summary>
    internal static double? Height(double x,double y)
    {
        int i=(int)Math.Floor(x/STEP),j=(int)Math.Floor(y/STEP);double a=x/STEP-i,b=y/STEP-j;
        short p=Corner(i,j),q=Corner(i+1,j),r=Corner(i,j+1),s=Corner(i+1,j+1);
        if(p==HOLE||q==HOLE||r==HOLE||s==HOLE)return null;
        return (p*(1-a)+q*a)*(1-b)+(r*(1-a)+s*a)*b;
    }
    static bool Stands(double x,double y,double z,double body)=>Height(x,y) is {} land&&Math.Abs(z-land-body)<=NEAR;
    /// <summary>
    /// The height on the way from one place to the next, for somebody bound for a goal. On open land it follows the land; a straight
    /// line would lead through the hills. Towards something else, a bridge for instance, it only keeps from going under the land.
    /// </summary>
    internal static double Along(double x,double y,double z,double nx,double ny,double straight,Location goal,double body)
    {
        if(!Stands(x,y,z,body)||Height(nx,ny) is not {} land||GeoEngine.getInstance().hasGeo((int)nx,(int)ny))return straight;
        // What the client says about its height above the land stays at first, and evens out along the way.
        double above=z-Height(x,y)!.Value;above+=(body-above)*Math.Min(1,double.Hypot(nx-x,ny-y)/300);
        double ground=land+Math.Max(above,body-7);
        return Stands(goal.getX(),goal.getY(),goal.getZ(),body)?ground:Math.Max(straight,ground);
    }
}
