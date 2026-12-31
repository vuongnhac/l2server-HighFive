namespace HighFiveWorld;
using HighFiveQuests;
internal enum FenceState {HIDDEN,OPENED,CLOSED,CLOSED_HIDDEN}
/// <summary>A fence set up around a place. Closed it lets nobody through, seen or unseen.</summary>
internal sealed class Fence:WorldObject
{
    const int REACH=100;
    readonly int width,length;
    readonly string? name;
    /// <summary>A higher fence is several fences on top of each other.</summary>
    readonly int[] storeys;
    FenceState state;
    internal Fence(int x,int y,int z,string? name,int width,int length,int height,int instance,FenceState state)
    {
        ObjectId=GameWorld.Current.NextId();storeys=[..Enumerable.Range(0,height).Select(i=>i==0?ObjectId:GameWorld.Current.NextId())];
        X=x;Y=y;Z=z;InstanceId=instance;this.name=name;this.width=width;this.length=length;this.state=state;Bar();
    }
    public override int getId()=>ObjectId;
    public override string getName()=>name??"null";
    internal string Label=>name??ObjectId.ToString(System.Globalization.CultureInfo.InvariantCulture);
    internal Barrier? Barrier {get;private set;}
    internal (int MinX,int MinY,int MaxX,int MaxY) Bounds=>(X-width/2,Y-length/2,X+width/2,Y+length/2);
    void Bar(){var b=Bounds;Barrier=state<FenceState.CLOSED?null:new([b.MinX,b.MaxX,b.MaxX,b.MinX],[b.MinY,b.MinY,b.MaxY,b.MaxY],Z-REACH,Z+REACH);}
    internal FenceState State{get=>state;set{state=value;Bar();GameWorld.Current.Reshow(this);}}
    internal override IEnumerable<byte[]> Appearance(Player viewer)
        =>storeys.Select(id=>WorldPackets.Extended(ServerPackets.EX_COLOSSEUM_FENCE_INFO,id,state==FenceState.CLOSED_HIDDEN?0:(int)state,X,Y,Z,width,length));
    internal IEnumerable<int> Upper=>storeys.Skip(1);
}
internal sealed class FenceData
{
    public static FenceData getInstance()=>GameWorld.Current.Service<FenceData>();
    readonly Dictionary<int,Fence> all=[];
    /// <summary>Those the file names. The staff's own stay when it is read again.</summary>
    readonly List<Fence> fixtures=[];
    internal IEnumerable<Fence> All=>all.Values;
    internal int Load()
    {
        var read=System.Xml.Linq.XElement.Load(DataFile.At("FenceData.xml")).Elements("fence").Select(e=>
        {
            int I(string key)=>(int)e.Attribute(key)!;
            return (X:I("x"),Y:I("y"),Z:I("z"),Name:(string?)e.Attribute("name"),Width:I("width"),Length:I("length"),Height:I("height"),State:Enum.Parse<FenceState>((string?)e.Attribute("state")??"CLOSED"));
        }).ToArray();
        foreach(var f in fixtures)Remove(f);
        fixtures.Clear();
        foreach(var f in read)fixtures.Add(Add(f.X,f.Y,f.Z,f.Name,f.Width,f.Length,f.Height,0,f.State));
        return fixtures.Count;
    }
    internal Fence Add(int x,int y,int z,string? name,int width,int length,int height,int instance,FenceState state)
    {
        var f=new Fence(x,y,z,name,width,length,height,instance,state);all[f.ObjectId]=f;GameWorld.Current.Add(f);return f;
    }
    internal void Remove(Fence f)
    {
        if(!all.Remove(f.ObjectId))return;
        foreach(var p in World.getPlayers())if(p.Visible.ContainsKey(f))foreach(int id in f.Upper)p.Post(Wire.Packet(8,id,0));
        GameWorld.Current.Remove(f);
    }
    internal IEnumerable<Barrier> Shut(int x0,int y0,int x1,int y1,int instance)
    {
        foreach(var f in all.Values)
        {
            if(f.Barrier==null||f.InstanceId!=instance)continue;
            var b=f.Bounds;if(b.MinX<=x1&&b.MaxX>=x0&&b.MinY<=y1&&b.MaxY>=y0)yield return f.Barrier;
        }
    }
    internal bool Between(int x,int y,int z,int tx,int ty,int tz,int instance)
        =>all.Count>0&&Shut(Math.Min(x,tx),Math.Min(y,ty),Math.Max(x,tx),Math.Max(y,ty),instance).Any(b=>b.Cut(x,y,z,tx,ty,tz,false));
}
internal static partial class Admin
{
    static void Fenced(Register On)
    {
        On("addfence",null,c=>
        {
            if(c.Int(1) is not {} width||c.Int(2) is not {} length||c.Int(3) is not {} height)return c.Say("Format must be: //addfence <width> <length> <height>");
            if(width<1||length<1)return c.Say("Width and length values must be positive numbers.");
            if(height is <1 or >3)return c.Say("The range for height can only be 1-3.");
            var p=c.GM;FenceData.getInstance().Add(p.X,p.Y,p.Z,null,width,length,height,p.InstanceId,FenceState.CLOSED);return c.Say("Fence added successfully.");
        });
        On("setfencestate",null,c=>
        {
            if(c.Int(1) is not {} id||c.Int(2) is not {} to)return c.Say("Format must be: //setfencestate <fenceObjectId> <fenceState>");
            if(!Enum.IsDefined((FenceState)to))return c.Say("Specified FenceType is out of range. Only 0-3 are permitted.");
            if(World.findObject(id) is not Fence f)return c.Say("Target is not a fence.");
            f.State=(FenceState)to;return c.Say($"Fence {f.getName()}[{id}]'s state has been changed to {f.State}");
        });
        On("removefence",null,c=>
        {
            if(c.Int(1) is not {} id)c.Say("Invalid object ID or target was not found.");
            else if(World.findObject(id) is Fence f){FenceData.getInstance().Remove(f);c.Say("Fence removed successfully.");}
            else c.Say("Target is not a fence.");
            return Fences(c.GM,0);
        });
        On("listfence",null,c=>Fences(c.GM,c.Named("page",c.Int(1)??0)));
        On("gofence",null,c=>{if(c.Int(1) is not {} id)return c.Say("Invalid object ID or target was not found.");if(World.findObject(id) is {} o)c.GM.teleToLocation(o.X,o.Y,o.Z);return true;});
    }
    static bool Fences(Player p,int page)
    {
        var (rows,pager)=Page([..FenceData.getInstance().All],10,page,"bypass -h admin_listfence");
        string Act(string text,string command)=>$"<td>{Button(text,command,30)}</td>";
        return Show(p,"fences.htm",("pages",pager),("fences",string.Concat(rows.Select(f=>
            $"<tr><td>{f.Label}</td>{Act("Go","gofence "+f.ObjectId)}{Act("Hide",$"setfencestate {f.ObjectId} 0")}{Act("Off",$"setfencestate {f.ObjectId} 1")}{Act("On",$"setfencestate {f.ObjectId} 2")}{Act("X","removefence "+f.ObjectId)}</tr>"))));
    }
}
