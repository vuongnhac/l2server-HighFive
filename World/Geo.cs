using System.IO.MemoryMappedFiles;
namespace HighFiveWorld;

internal static class GeoEngineConfig
{
    static GeoEngineConfig()=>Settings.Fill(typeof(GeoEngineConfig));
    public static int PATHFINDING=2,MAX_POSTFILTER_PASSES=3;
    public static string PATHFIND_BUFFERS="100x6;128x6;192x6;256x4;320x4;384x4;500x2";
    public static double LOW_WEIGHT=.5,MEDIUM_WEIGHT=2,HIGH_WEIGHT=3,DIAGONAL_WEIGHT=.707;
    public static bool ADVANCED_DIAGONAL_STRATEGY=false;
    static string Folder(string key,string usual)
    {
        string text=Settings.Text("GeoEngine.ini",key,usual),here=Path.GetFullPath(text);
        return Directory.Exists(here)?here:Path.GetFullPath(text,AppContext.BaseDirectory);
    }
    internal static string DataPath=>Folder("GeoDataPath","./data/geodata/");
    internal static string EditPath=>Folder("GeoEditPath","./saves/");
}
/// <summary>A map region without a file: open ground at whatever height is asked for.</summary>
internal class Region
{
    internal const int EAST=1,WEST=2,SOUTH=4,NORTH=8,ALL=15,BLOCK=8,CELLS=64,BLOCKS=256,SIDE=BLOCK*BLOCKS;
    internal static readonly Region Open=new();
    internal virtual bool Known=>false;
    internal virtual bool Multilayer(int x,int y)=>false;
    /// <summary>Whether a creature on the floor nearest to a height may leave the cell in all of these directions.</summary>
    internal virtual bool Free(int x,int y,int z,int ways)=>true;
    internal virtual void Change(int x,int y,int z,int ways,bool free){}
    internal virtual int Nearest(int x,int y,int z)=>z;
    /// <summary>The floor someone at this height stands on: the highest one not more than a step above.</summary>
    internal virtual int Base(int x,int y,int z)=>z;
    /// <summary>The next floor at this height or above, int.MaxValue for none.</summary>
    internal virtual int Upper(int x,int y,int z)=>z;
    internal virtual int Ground(int x,int y,int z)=>z;
    internal virtual int Lower(int x,int y,int z)=>z;
    internal virtual int Higher(int x,int y,int z)=>z;
    internal virtual bool Save(string file)=>false;
}
/// <summary>One XX_YY.l2j file. The file stays on disk and the system brings in what is looked at; changes by the staff stay in memory.</summary>
internal sealed class GeoRegion:Region,IDisposable
{
    const int FLAT=0,COMPLEX=1,LAYERS=2;
    readonly MemoryMappedFile? map;
    readonly MemoryMappedViewAccessor? view;
    readonly byte[]? bytes;
    /// <summary>Where each block begins, its kind in the two lowest bits.</summary>
    readonly long[] blocks=new long[BLOCKS*BLOCKS];
    readonly Dictionary<int,short[]> edited=[];
    internal GeoRegion(string path)
    {
        map=MemoryMappedFile.CreateFromFile(path,FileMode.Open,null,0,MemoryMappedFileAccess.Read);
        try{view=map.CreateViewAccessor(0,0,MemoryMappedFileAccess.Read);Index(new FileInfo(path).Length);}
        catch{Dispose();throw;}
    }
    internal GeoRegion(byte[] data){bytes=data;Index(data.Length);}
    public void Dispose(){view?.Dispose();map?.Dispose();}
    byte Byte(long at)=>bytes!=null?bytes[at]:view!.ReadByte(at);
    short Short(long at)=>bytes!=null?BitConverter.ToInt16(bytes,(int)at):view!.ReadInt16(at);
    void Index(long length)
    {
        long at=0;
        void Need(long end){if(end>length)throw new InvalidDataException("The geodata file ends too early.");}
        for(int i=0;i<blocks.Length;i++)
        {
            Need(at+1);int kind=Byte(at++);blocks[i]=at<<2|(uint)kind;
            switch(kind)
            {
                case FLAT:at+=2;break;
                case COMPLEX:at+=CELLS*2;break;
                case LAYERS:
                    for(int c=0;c<CELLS;c++)
                    {
                        Need(at+1);int n=(sbyte)Byte(at);
                        if(n is <=0 or >125)throw new InvalidDataException("The geodata file has a cell with "+n+" floors.");
                        at+=1+n*2;
                    }
                    break;
                default:throw new InvalidDataException("The geodata file has a block of unknown kind "+kind+".");
            }
            Need(at);
        }
    }
    static int Block(int x,int y)=>x/BLOCK%BLOCKS*BLOCKS+y/BLOCK%BLOCKS;
    static int Cell(int x,int y)=>x%BLOCK*BLOCK+y%BLOCK;
    static int Height(short data)=>(short)(data&0xFFF0)>>1;
    static short Pack(int height,int ways)=>(short)(height<<1&0xFFF0|ways);
    long Layers(long at,int cell){for(int i=0;i<cell;i++)at+=1+Byte(at)*2;return at;}
    /// <summary>All floors of a cell, each a height and the ways out.</summary>
    ReadOnlySpan<short> Floors(int x,int y,Span<short> room,out bool layered)
    {
        int block=Block(x,y),cell=Cell(x,y);long entry=blocks[block],at=entry>>2;int kind=(int)(entry&3);
        layered=kind==LAYERS;
        if(edited.TryGetValue(block,out var own))
        {
            if(kind!=LAYERS){room[0]=own[cell];return room[..1];}
            int from=0;for(int i=0;i<cell;i++)from+=1+own[from];
            own.AsSpan(from+1,own[from]).CopyTo(room);return room[..own[from]];
        }
        switch(kind)
        {
            // A flat block keeps its height as it is.
            case FLAT:room[0]=(short)(Short(at)<<1|ALL);return room[..1];
            case COMPLEX:room[0]=Short(at+cell*2);return room[..1];
        }
        at=Layers(at,cell);int n=Byte(at++);
        for(int i=0;i<n;i++)room[i]=Short(at+i*2);
        return room[..n];
    }
    int FlatHeight(int x,int y)=>Short(blocks[Block(x,y)]>>2);
    bool Flat(int x,int y){int b=Block(x,y);return (blocks[b]&3)==FLAT&&!edited.ContainsKey(b);}
    static int Close(ReadOnlySpan<short> floors,int z)
    {
        int best=0,off=int.MaxValue;
        for(int i=0;i<floors.Length;i++){int d=Math.Abs(Height(floors[i])-z);if(d<off){off=d;best=i;if(d==0)break;}}
        return best;
    }
    internal override bool Known=>true;
    internal override bool Multilayer(int x,int y)=>(blocks[Block(x,y)]&3)==LAYERS;
    internal override bool Free(int x,int y,int z,int ways)
    {
        if(Flat(x,y))return true;
        var f=Floors(x,y,stackalloc short[125],out _);return (f[Close(f,z)]&ways)==ways;
    }
    internal override void Change(int x,int y,int z,int ways,bool free)
    {
        if(free&&Flat(x,y))return;
        int block=Block(x,y),cell=Cell(x,y);
        var f=Floors(x,y,stackalloc short[125],out bool layered);int pick=Close(f,z),now=f[pick]&ALL,next=free?now|ways:now&~ways;
        if(next==now)return;
        if(!edited.TryGetValue(block,out var own))edited[block]=own=Copy(block);
        int at=cell;
        if(layered){at=0;for(int i=0;i<cell;i++)at+=1+own[at];at+=1+pick;}
        own[at]=Pack(Height(own[at]),next);
    }
    /// <summary>The cells of a block, or for one with floors the number of floors before each cell.</summary>
    short[] Copy(int block)
    {
        long at=blocks[block]>>2;var all=new List<short>();
        for(int c=0;c<CELLS;c++)
            switch(blocks[block]&3)
            {
                case FLAT:all.Add((short)(Short(at)<<1|ALL));break;
                case COMPLEX:all.Add(Short(at+c*2));break;
                default:
                    int n=Byte(at++);all.Add((short)n);
                    for(int i=0;i<n;i++,at+=2)all.Add(Short(at));
                    break;
            }
        return [..all];
    }
    internal override int Nearest(int x,int y,int z)
    {
        if(Flat(x,y))return FlatHeight(x,y);
        var f=Floors(x,y,stackalloc short[125],out bool layered);int near=Height(f[Close(f,z)]);
        // A floor far above is another storey that cannot be meant.
        return layered&&near-z>1000?Lower(x,y,z):near;
    }
    internal override int Base(int x,int y,int z)
    {
        if(Flat(x,y))return FlatHeight(x,y);
        int found=int.MinValue,lowest=int.MaxValue;
        var f=Floors(x,y,stackalloc short[125],out bool layered);if(!layered)return Height(f[0]);
        foreach(short s in f){int h=Height(s);if(h<=z+26&&h>found)found=h;if(h<lowest)lowest=h;}
        return found==int.MinValue?lowest:found;
    }
    internal override int Upper(int x,int y,int z)
    {
        if(Flat(x,y))return FlatHeight(x,y) is var flat&&flat>=z?flat:int.MaxValue;
        int found=int.MaxValue;
        foreach(short s in Floors(x,y,stackalloc short[125],out _)){int h=Height(s);if(h>=z&&h<found)found=h;}
        return found;
    }
    internal override int Ground(int x,int y,int z)
    {
        int low=Base(x,y,z);if(z-low<=512)return low;
        // A floor far below gives way to the one above when that is close.
        int up=Upper(x,y,low+1);return up!=int.MaxValue&&up-z<256?up:low;
    }
    internal override int Lower(int x,int y,int z)
    {
        if(Flat(x,y))return Math.Min(z,FlatHeight(x,y));
        int found=int.MinValue;
        foreach(short s in Floors(x,y,stackalloc short[125],out _)){int h=Height(s);if(h<=z&&h>found)found=h;}
        return found==int.MinValue?z:found;
    }
    internal override int Higher(int x,int y,int z)=>Upper(x,y,z) is var up&&up==int.MaxValue?z:up;
    internal override bool Save(string file)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            using var w=new BinaryWriter(File.Create(file));
            for(int b=0;b<blocks.Length;b++)
            {
                int kind=(int)(blocks[b]&3);
                if(kind==FLAT&&!edited.ContainsKey(b)){w.Write((byte)FLAT);w.Write(Short(blocks[b]>>2));continue;}
                var cells=edited.GetValueOrDefault(b)??Copy(b);
                w.Write((byte)(kind==FLAT?COMPLEX:kind));
                if(kind!=LAYERS){foreach(short s in cells)w.Write(s);continue;}
                for(int i=0;i<cells.Length;){int n=cells[i++];w.Write((byte)n);for(int k=0;k<n;k++)w.Write(cells[i++]);}
            }
            return true;
        }
        catch(IOException){return false;}
    }
}
/// <summary>
/// Ground, walls and floors of the world (GeoEngine). The files are not part of the server; without them the ground is
/// open and only closed doors stand in the way.
/// </summary>
internal sealed class GeoEngine
{
    const int WORLD_X=-655360,WORLD_Y=-589824,REGIONS=32,NONE=int.MinValue;
    /// <summary>
    /// MapExtractor lets a body as high as a human woman's (half of it is 23.5) down to every floor and writes where its middle comes to rest.
    /// </summary>
    const double BODY=23.5;
    /// <summary>How much higher than geodata tells the middle of a body of another size is.</summary>
    internal static int Taller(double body)=>(int)Math.Round(body-BODY);
    /// <summary>The folder in use unless another one is asked for.</summary>
    internal static string Usual=GeoEngineConfig.DataPath;
    static GeoEngine instance=new(Usual);
    public static GeoEngine getInstance()=>instance;
    /// <summary>Takes the files of another folder. Null puts the configured one back.</summary>
    internal static void Use(string? folder)
    {
        foreach(var r in instance.regions)(r as IDisposable)?.Dispose();
        instance=new(folder??Usual);
    }
    readonly string folder;
    /// <summary>Null for a region whose file has not been opened yet.</summary>
    readonly Region?[] regions=new Region?[REGIONS*REGIONS];
    internal readonly int Files;
    GeoEngine(string from)
    {
        folder=from;
        for(int x=0;x<REGIONS;x++)for(int y=0;y<REGIONS;y++)if(File.Exists(PathOf(x,y)))Files++;else regions[x*REGIONS+y]=Region.Open;
        Paths=new(this);
    }
    internal readonly CellPaths Paths;
    /// <summary>Whether creatures look for ways round. Without any file there is nothing to go round.</summary>
    internal bool Finding=>Files>0&&GeoEngineConfig.PATHFINDING>0;
    string PathOf(int x,int y)=>Path.Combine(folder,$"{x}_{y}.l2j");
    internal static int GeoX(int x)=>(x-WORLD_X)/16;
    internal static int GeoY(int y)=>(y-WORLD_Y)/16;
    internal static int WorldX(int gx)=>gx*16+WORLD_X+8;
    internal static int WorldY(int gy)=>gy*16+WORLD_Y+8;
    internal Region At(int gx,int gy)
    {
        int x=gx/Region.SIDE,y=gy/Region.SIDE;
        if(gx<0||gy<0||x>=REGIONS||y>=REGIONS)return Region.Open;
        return regions[x*REGIONS+y]??Load(x,y);
    }
    Region Load(int x,int y)
    {
        Region r;
        try{r=new GeoRegion(PathOf(x,y));}
        catch(Exception e) when(e is IOException or InvalidDataException or UnauthorizedAccessException){Console.Error.WriteLine($"Geodata {x}_{y} cannot be used: {e.Message}");r=Region.Open;}
        return regions[x*REGIONS+y]=r;
    }
    internal bool Reload(int x,int y)
    {
        if(x is <0 or >=REGIONS||y is <0 or >=REGIONS||!File.Exists(PathOf(x,y)))return false;
        (regions[x*REGIONS+y] as IDisposable)?.Dispose();return Load(x,y).Known;
    }
    public bool hasGeo(int x,int y)=>Files>0&&At(GeoX(x),GeoY(y)).Known;
    internal bool Free(int gx,int gy,int z,int ways)=>At(gx,gy).Free(gx,gy,z,ways);
    internal int Nearest(int gx,int gy,int z)=>At(gx,gy).Nearest(gx,gy,z);
    int Base(int gx,int gy,int z)=>At(gx,gy).Base(gx,gy,z);
    public int getHeight(int x,int y,int z){if(Files==0)return z;int gx=GeoX(x),gy=GeoY(y);return At(gx,gy).Ground(gx,gy,z);}
    public int getHeight(IPositionable at)=>getHeight(at.getX(),at.getY(),at.getZ());
    public int getSpawnHeight(int x,int y,int z)
    {
        if(!hasGeo(x,y))return z;
        int gx=GeoX(x),gy=GeoY(y),low=At(gx,gy).Lower(gx,gy,z+20);return Math.Abs(low-z)<=100?low:z;
    }
    /// <summary>A cell nobody can leave. Clicks into a wall end there.</summary>
    internal bool Blocked(int x,int y,int z)
    {
        if(!Finding)return false;
        int gx=GeoX(x),gy=GeoY(y);var r=At(gx,gy);
        return r.Known&&!r.Free(gx,gy,z,Region.NORTH)&&!r.Free(gx,gy,z,Region.SOUTH)&&!r.Free(gx,gy,z,Region.EAST)&&!r.Free(gx,gy,z,Region.WEST);
    }
    static int Way(int fx,int fy,int tx,int ty)=>(tx>fx?Region.EAST:tx<fx?Region.WEST:0)|(ty>fy?Region.SOUTH:ty<fy?Region.NORTH:0);

    // Sight
    public bool canSeeTarget(WorldObject from,WorldObject? to)
    {
        if(to==null)return false;
        if(to is Npc{T.Kind:"Artefact"})return true;
        if(to is Door d){var (x,y)=d.Middle;return Sees(from.X,from.Y,from.Z,x,y,d.LowEnd+d.Tall/4);}
        return from.InstanceId==to.InstanceId&&canSeeTarget(from.X,from.Y,from.Z,to.X,to.Y,to.Z,from.InstanceId);
    }
    public bool canSeeTarget(WorldObject from,IPositionable to)=>canSeeTarget(from.X,from.Y,from.Z,to.getX(),to.getY(),to.getZ(),from.InstanceId);
    public bool canSeeTarget(int x,int y,int z,int tx,int ty,int tz,int instance)=>!DoorData.getInstance().Between(x,y,z,tx,ty,tz,instance,true)&&!FenceData.getInstance().Between(x,y,z,tx,ty,tz,instance)&&Sees(x,y,z,tx,ty,tz);
    /// <summary>Whether the ground leaves the view free. The line first rises over the higher of the two, then runs down to the other.</summary>
    internal bool Sees(int x,int y,int z,int tx,int ty,int tz)
    {
        if(Files==0)return true;
        bool above=tz<z;
        var (ux,uy,uz)=above?(x,y,z):(tx,ty,tz);var (lx,ly,lz)=above?(tx,ty,tz):(x,y,z);
        double dx=lx-ux,dy=ly-uy,dz=lz-uz;
        if(dx*dx+dy*dy+dz*dz<.5)return true;
        if(Beyond(dx,dy))return false;
        double flat=Math.Sqrt(dx*dx+dy*dy),share=flat>0?Math.Min(64,flat)/flat:0,upper=Eyes(ux,uy,uz),lower=Eyes(lx,ly,lz);
        double px=ux+dx*share,py=uy+dy*share,pz=upper+16;
        return Line(px,py,pz,ux,uy,upper)&&Line(ux,uy,upper,px,py,pz)&&Line(px,py,pz,lx,ly,lower)&&Line(lx,ly,lower,px,py,pz);
    }
    double Eyes(int x,int y,int z)
    {
        int gx=GeoX(x),gy=GeoY(y);var r=At(gx,gy);
        if(!r.Multilayer(gx,gy))return z+40;
        int roof=r.Upper(gx,gy,z+1);
        return roof==int.MaxValue?z+40:Math.Max(Math.Min(roof-5,z+40),r.Base(gx,gy,z));
    }
    bool Line(double fx,double fy,double fz,double tx,double ty,double tz)
    {
        double dx=tx-fx,dy=ty-fy,dz=tz-fz;
        if(dx*dx+dy*dy+dz*dz<.5)return true;
        int gx=GeoX((int)fx),gy=GeoY((int)fy),ex=GeoX((int)tx),ey=GeoY((int)ty),sx=gx<ex?1:-1,sy=gy<ey?1:-1,ax=Math.Abs(ex-gx),ay=Math.Abs(ey-gy);
        bool along=ay<=ax;int major=along?ax:ay,minor=along?ay:ax;
        double step=major>0?dz/major:dz,slack=Math.Abs(step),sight=fz;
        if(major==0)return !Under(gx,gy,sight,slack);
        int error=minor*2-major,cell=Base(gx,gy,(int)fz);
        for(int i=0;i<major;i++)
        {
            if(Under(gx,gy,sight,slack))return false;
            int next,z=(int)sight;
            if(error<1)
            {
                next=along?NextSight(gx,gy,cell,gx+sx,gy,z):NextSight(gx,gy,cell,gx,gy+sy,z);
                if(next==NONE)return false;
                if(along)gx+=sx;else gy+=sy;
                error+=minor*2;
            }
            else
            {
                int mid=NextSight(gx,gy,cell,gx+sx,gy,z);
                next=mid==NONE?NONE:NextSight(gx+sx,gy,mid,gx+sx,gy+sy,z);
                if(next==NONE)
                {
                    mid=NextSight(gx,gy,cell,gx,gy+sy,z);if(mid==NONE)return false;
                    next=NextSight(gx,gy+sy,mid,gx+sx,gy+sy,z);if(next==NONE)return false;
                }
                gx+=sx;gy+=sy;error+=(minor-major)*2;
            }
            cell=next;sight+=step;
        }
        return true;
    }
    bool Under(int gx,int gy,double sight,double slack)
    {
        if(slack<=0||!At(gx,gy).Known)return false;
        int z=(int)sight;return z<Base(gx,gy,z+(int)slack);
    }
    int NextSight(int fx,int fy,int fz,int tx,int ty,int sight)
    {
        int next=NextCell(fx,fy,fz,tx,ty,sight);if(next!=NONE)return next;
        int low=Base(tx,ty,sight);if(sight<low)return NONE;
        return NextCell(tx,ty,low,fx,fy,low)==fz?low:NONE;
    }
    int NextCell(int fx,int fy,int fz,int tx,int ty,int z)
    {
        if(Free(fx,fy,fz,Way(fx,fy,tx,ty)))return Base(tx,ty,z);
        int up=At(tx,ty).Upper(tx,ty,z);return up!=int.MaxValue&&up<=z+32?up:NONE;
    }

    // Steps
    /// <summary>Goes straight on until something stops it, and tells where that is.</summary>
    /// <summary>Further than the whole world is wide; nobody walks such a line cell by cell.</summary>
    static bool Beyond(double dx,double dy)=>Math.Max(Math.Abs(dx),Math.Abs(dy))>1<<20;
    Location Straight(int x,int y,int z,int tx,int ty)
    {
        if(Files==0)return new(tx,ty,z);
        double distance=double.Hypot((double)tx-x,(double)ty-y);if(distance<.001)return new(tx,ty,z);
        if(Beyond((double)tx-x,(double)ty-y))return new(x,y,z);
        double sx=(tx-x)/distance*16,sy=(ty-y)/distance*16,square=sx*sx+sy*sy,cx=x,cy=y,gone=0;
        int gx=GeoX(x),gy=GeoY(y);bool small=false,there=false;
        while(gone<distance&&!there)
        {
            if(!small&&distance-gone<16){small=true;sx*=.125;sy*=.125;square=sx*sx+sy*sy;}
            double nx=cx+sx,ny=cy+sy,rx=tx-cx,ry=ty-cy,rest=rx*rx+ry*ry;
            if(square>rest){nx=tx;ny=ty;square=rest;there=true;}
            int hx=GeoX((int)nx),hy=GeoY((int)ny);
            if(hx!=gx||hy!=gy)
            {
                int next=NextGround(gx,gy,z,hx,hy);if(next==NONE)return new((int)cx,(int)cy,z);
                z=next;gx=hx;gy=hy;
            }
            gone+=Math.Sqrt(square);cx=nx;cy=ny;
        }
        return new(tx,ty,z);
    }
    int NextGround(int fx,int fy,int fz,int tx,int ty)
    {
        if(fx==tx||fy==ty)return Free(fx,fy,fz,Way(fx,fy,tx,ty))?Base(tx,ty,fz):NONE;
        // Across a corner both ways round it must be free.
        int wx=Way(fx,fy,tx,fy),wy=Way(fx,fy,fx,ty);
        if(!Free(fx,fy,fz,wx)||!Free(fx,fy,fz,wy))return NONE;
        int byX=Base(tx,fy,fz),byY=Base(fx,ty,fz);
        return Free(tx,fy,byX,wy)&&Free(fx,ty,byY,wx)?Base(tx,ty,byY):NONE;
    }
    int Stand(int x,int y,int z)=>Files==0?z:Base(GeoX(x),GeoY(y),z);
    public Location getValidLocation(int x,int y,int z,int tx,int ty,int tz,int instance)
    {
        int from=Stand(x,y,z),to=Stand(tx,ty,tz);
        if(DoorData.getInstance().Between(x,y,from,tx,ty,to,instance,false)||FenceData.getInstance().Between(x,y,from,tx,ty,to,instance))return new(x,y,getHeight(x,y,from));
        var at=Straight(x,y,from,tx,ty);
        return at.getX()==tx&&at.getY()==ty&&!hasGeo(tx,ty)?new(tx,ty,to):at;
    }
    public Location getValidLocation(int x,int y,int z,int tx,int ty,int tz,WorldInstance? instance)=>getValidLocation(x,y,z,tx,ty,tz,instance?.getId()??0);
    public Location getValidLocation(IPositionable from,IPositionable to)=>getValidLocation(from.getX(),from.getY(),from.getZ(),to.getX(),to.getY(),to.getZ(),(from as WorldObject)?.InstanceId??0);
    public bool canMoveToTarget(int x,int y,int z,int tx,int ty,int tz,int instance)
    {
        int from=Stand(x,y,z);
        if(DoorData.getInstance().Between(x,y,from,tx,ty,Stand(tx,ty,tz),instance,false)||FenceData.getInstance().Between(x,y,from,tx,ty,Stand(tx,ty,tz),instance))return false;
        var at=Straight(x,y,from,tx,ty);
        return at.getX()==tx&&at.getY()==ty&&(!hasGeo(tx,ty)||Math.Abs(at.getZ()-tz)<=48);
    }
    public bool canMoveToTarget(int x,int y,int z,int tx,int ty,int tz,WorldInstance? instance)=>canMoveToTarget(x,y,z,tx,ty,tz,instance?.getId()??0);
    public bool canMoveToTarget(IPositionable from,IPositionable to)=>canMoveToTarget(from.getX(),from.getY(),from.getZ(),to.getX(),to.getY(),to.getZ(),(from as WorldObject)?.InstanceId??0);
}
/// <summary>A closed door in the way of a search.</summary>
internal sealed record Barrier(int[] X,int[] Y,int Low,int High)
{
    /// <summary>Whether the straight line crosses the outline between its lowest and highest point. A view must cross both sides.</summary>
    internal bool Cut(int x,int y,int z,int tx,int ty,int tz,bool twice)
    {
        bool once=false;
        for(int i=0;i<4;i++)
        {
            int j=(i+1)%4;
            long under=((long)ty-y)*(X[i]-X[j])-((long)tx-x)*(Y[i]-Y[j]);if(under==0)continue;
            float a=(float)(((long)X[j]-X[i])*(y-Y[i])-((long)Y[j]-Y[i])*(x-X[i]))/under,b=(float)(((long)tx-x)*(y-Y[i])-((long)ty-y)*(x-X[i]))/under;
            if(a is <0 or >1||b is <0 or >1)continue;
            int at=(int)Math.Floor(z+a*(tz-z)+.5f);
            if(at<=Low||at>=High)continue;
            if(!twice||once)return true;
            once=true;
        }
        return false;
    }
}
/// <summary>
/// Finds ways round walls, cell by cell (CellPathFinding and NodeBuffer). The ready-made node file of the retail server is
/// not supported; Java searches by cells too when that file is missing.
/// </summary>
internal sealed class CellPaths(GeoEngine geo)
{
    readonly int[] sizes=[..GeoEngineConfig.PATHFIND_BUFFERS.Split(';').Select(s=>int.Parse(s.Split('x')[0])).Order()];
    /// <summary>The world has one thread, so one buffer of each size is enough.</summary>
    readonly Dictionary<int,NodeBuffer> buffers=[];
    /// <summary>The longest way that can be looked for at once.</summary>
    internal int Longest=>(sizes[^1]-64)/2*16;
    internal List<Location>? Find(int x,int y,int z,int tx,int ty,int tz,int instance,bool playable)
    {
        if(!geo.hasGeo(x,y)||!geo.hasGeo(tx,ty))return null;
        int gx=GeoEngine.GeoX(x),gy=GeoEngine.GeoY(y),ex=GeoEngine.GeoX(tx),ey=GeoEngine.GeoY(ty),gz=geo.getHeight(x,y,z),ez=geo.getHeight(tx,ty,tz);
        int far=Math.Max(Math.Abs(gx-ex),Math.Abs(gy-ey));
        if(64+2*far>sizes[^1])
        {
            int limit=(sizes[^1]-64)/2;ex=gx+(ex-gx)*limit/far;ey=gy+(ey-gy)*limit/far;
            ez=geo.getHeight(GeoEngine.WorldX(ex),GeoEngine.WorldY(ey),gz+(ez-gz)*limit/far);far=limit;
        }
        int first=Array.FindIndex(sizes,s=>s>=64+2*far);if(first<0)first=sizes.Length-1;
        List<Location>? path=null;
        for(int i=first;path==null&&i<sizes.Length;i++)
        {
            if(!buffers.TryGetValue(sizes[i],out var buffer))buffers[sizes[i]]=buffer=new(geo,sizes[i]);
            int size=sizes[i],bx=gx+(ex-gx-size)/2,by=gy+(ey-gy-size)/2;
            var doors=DoorData.getInstance().Shut(GeoEngine.WorldX(bx),GeoEngine.WorldY(by),GeoEngine.WorldX(bx+size),GeoEngine.WorldY(by+size),instance);
            doors.AddRange(FenceData.getInstance().Shut(GeoEngine.WorldX(bx),GeoEngine.WorldY(by),GeoEngine.WorldX(bx+size),GeoEngine.WorldY(by+size),instance));
            // Only the largest search may end at the nearest point it could reach.
            path=buffer.Find(gx,gy,gz,ex,ey,ez,i==sizes.Length-1,doors);
        }
        return path==null||path.Count<3||GeoEngineConfig.MAX_POSTFILTER_PASSES<=0?path:Smooth(path,x,y,z,instance,playable);
    }
    /// <summary>Leaves out points that can be passed by straight on, with a cell to spare on both sides.</summary>
    List<Location> Smooth(List<Location> path,int x,int y,int z,int instance,bool playable)
    {
        bool Skip(int fx,int fy,int fz,Location to)
        {
            if(!geo.canMoveToTarget(fx,fy,fz,to.getX(),to.getY(),to.getZ(),instance))return false;
            int dx=to.getX()-fx,dy=to.getY()-fy;double length=double.Hypot(dx,dy);if(length<1)return true;
            int ox=(int)Math.Floor(-dy/length*16+.5),oy=(int)Math.Floor(dx/length*16+.5);
            return geo.canMoveToTarget(fx+ox,fy+oy,fz,to.getX()+ox,to.getY()+oy,to.getZ(),instance)&&geo.canMoveToTarget(fx-ox,fy-oy,fz,to.getX()-ox,to.getY()-oy,to.getZ(),instance);
        }
        for(int pass=1;;pass++)
        {
            bool changed=false;var (cx,cy,cz)=(x,y,z);var kept=new List<Location>();
            for(int i=0;i<path.Count-1;i++)
            {
                if(Skip(cx,cy,cz,path[i+1])){changed=true;continue;}
                kept.Add(path[i]);(cx,cy,cz)=(path[i].getX(),path[i].getY(),path[i].getZ());
            }
            kept.Add(path[^1]);path=kept;
            if(!playable||!changed||path.Count<=2||pass>=GeoEngineConfig.MAX_POSTFILTER_PASSES)return path;
        }
    }
}
internal sealed class NodeBuffer
{
    const int TURNS=7000,SCALE=1000,SAME_HEIGHT=64,STEP=16,DETOUR=3;
    const byte SEEN=1,OPEN=2,CLOSED=4;
    readonly GeoEngine geo;
    readonly int size,turns,low=(int)(GeoEngineConfig.LOW_WEIGHT*SCALE),medium=(int)(GeoEngineConfig.MEDIUM_WEIGHT*SCALE),high=(int)(GeoEngineConfig.HIGH_WEIGHT*SCALE),diagonal=(int)(GeoEngineConfig.DIAGONAL_WEIGHT*SCALE);
    readonly bool slant=GeoEngineConfig.ADVANCED_DIAGONAL_STRATEGY;
    readonly int[] parent,cost,walked,guess;
    readonly byte[] flags,ways;
    readonly short[] height;
    readonly List<int> touched=[];
    readonly PriorityQueue<(int Cell,int Cost),(int Whole,int Guess,int Turn)> open=new();
    int bx,by,tx,ty,tz,turn;
    List<Barrier> doors=[];
    internal NodeBuffer(GeoEngine geo,int size)
    {
        this.geo=geo;this.size=size;int all=size*size;turns=Math.Max(TURNS,all/4);
        parent=new int[all];cost=new int[all];walked=new int[all];guess=new int[all];flags=new byte[all];ways=new byte[all];height=new short[all];
    }
    internal List<Location>? Find(int x,int y,int z,int ex,int ey,int ez,bool partial,List<Barrier> shut)
    {
        bx=x+(ex-x-size)/2;by=y+(ey-y-size)/2;(tx,ty,tz)=(ex,ey,ez);doors=shut;turn=0;
        try
        {
            int start=Cell(x,y);if(start<0)return null;
            Touch(start,x,y,z);cost[start]=walked[start]=0;Push(start);
            int best=start,least=Settling(start);
            for(int count=0;count<turns;)
            {
                if(!open.TryDequeue(out var next,out _))break;
                int now=next.Cell;
                // A cheaper way to this cell was found after this entry was made.
                if((flags[now]&CLOSED)!=0||next.Cost!=cost[now])continue;
                count++;flags[now]=(byte)(flags[now]&~OPEN|CLOSED);
                int cx=X(now),cy=Y(now),cz=height[now];
                if(cx==tx&&cy==ty&&Math.Abs(cz-tz)<SAME_HEIGHT)return Trace(now);
                if(parent[now] is >=0 and var from)walked[now]=walked[from]+(X(from)!=cx&&Y(from)!=cy?diagonal:low);
                if(Settling(now) is var settle&&settle<least){least=settle;best=now;}
                Spread(now,cx,cy,cz);
            }
            return partial&&best!=start?Trace(best):null;
        }
        finally{foreach(int i in touched)flags[i]=0;touched.Clear();open.Clear();doors=[];}
    }
    int Cell(int x,int y){int ax=x-bx,ay=y-by;return ax<0||ay<0||ax>=size||ay>=size?-1:ay*size+ax;}
    int X(int i)=>bx+i%size;
    int Y(int i)=>by+i/size;
    int Settling(int i)=>walked[i]+DETOUR*(guess[i]+Math.Abs(height[i]-tz)*low/16);
    void Touch(int i,int x,int y,int z)
    {
        if((flags[i]&SEEN)!=0)return;
        int free=0;
        foreach(int way in (ReadOnlySpan<int>)[Region.NORTH,Region.EAST,Region.SOUTH,Region.WEST])if(geo.Free(x,y,z,way))free|=way;
        ways[i]=(byte)free;height[i]=(short)geo.Nearest(x,y,z);flags[i]=SEEN;parent[i]=-1;cost[i]=int.MaxValue;walked[i]=0;
        int dx=Math.Abs(x-tx),dy=Math.Abs(y-ty);guess[i]=Math.Max(dx,dy)*low+Math.Min(dx,dy)*(diagonal-low);touched.Add(i);
    }
    void Push(int i){flags[i]|=OPEN;open.Enqueue((i,cost[i]),(cost[i]+guess[i],guess[i],turn++));}
    void Spread(int now,int x,int y,int z)
    {
        int free=ways[now],e=-1,s=-1,w=-1,n=-1;
        if((free&Region.EAST)!=0)e=Try(now,x+1,y,z,false);
        if((free&Region.SOUTH)!=0)s=Try(now,x,y+1,z,false);
        if((free&Region.WEST)!=0)w=Try(now,x-1,y,z,false);
        if((free&Region.NORTH)!=0)n=Try(now,x,y-1,z,false);
        if(!slant)return;
        bool Both(int a,int wayA,int b,int wayB)=>a>=0&&b>=0&&(ways[a]&wayA)!=0&&(ways[b]&wayB)!=0;
        if(Both(e,Region.SOUTH,s,Region.EAST))Try(now,x+1,y+1,z,true);
        if(Both(w,Region.SOUTH,s,Region.WEST))Try(now,x-1,y+1,z,true);
        if(Both(e,Region.NORTH,n,Region.EAST))Try(now,x+1,y-1,z,true);
        if(Both(w,Region.NORTH,n,Region.WEST))Try(now,x-1,y-1,z,true);
    }
    int Try(int from,int x,int y,int z,bool across)
    {
        int i=Cell(x,y);if(i<0)return -1;
        Touch(i,x,y,z);
        foreach(var door in doors)if(door.Cut(GeoEngine.WorldX(X(from)),GeoEngine.WorldY(Y(from)),z,GeoEngine.WorldX(x),GeoEngine.WorldY(y),height[i],false))return -1;
        if((flags[i]&CLOSED)!=0)return i;
        int at=height[i];
        // Better in the open than along a wall.
        int weight=ways[i]!=Region.ALL||Math.Abs(at-z)>STEP?high:Tight(x+1,y,at)||Tight(x-1,y,at)||Tight(x,y+1,at)||Tight(x,y-1,at)?medium:across?diagonal:low;
        int sum=cost[from]+weight;
        if((flags[i]&OPEN)!=0&&sum>=cost[i])return i;
        parent[i]=from;cost[i]=sum;Push(i);return i;
    }
    bool Tight(int x,int y,int z){int i=Cell(x,y);if(i<0)return true;Touch(i,x,y,z);return ways[i]!=Region.ALL||Math.Abs(height[i]-z)>STEP;}
    /// <summary>The points at which the way turns.</summary>
    List<Location> Trace(int end)
    {
        var back=new List<Location>();int px=int.MinValue,py=int.MinValue;
        for(int now=end;parent[now]!=-1;now=parent[now])
        {
            int from=parent[now],before=parent[from],dx=X(now)-X(from),dy=Y(now)-Y(from);
            // Without diagonal steps, a staircase counts as one line.
            if(!slant&&before!=-1&&Math.Abs(X(now)-X(before))==Math.Abs(Y(now)-Y(before))){dx=X(now)-X(before);dy=Y(now)-Y(before);}
            if(dx==px&&dy==py)continue;
            (px,py)=(dx,dy);back.Add(new(GeoEngine.WorldX(X(now)),GeoEngine.WorldY(Y(now)),geo.Nearest(X(now),Y(now),height[now])));
        }
        back.Reverse();return back;
    }
}
/// <summary>How somebody gets from one place to another (the geodata part of Creature.moveToLocation).</summary>
internal static class Route
{
    /// <summary>The points to go through, the last one being the goal or the nearest place that can be reached. Null if there is nowhere to go.</summary>
    /// <param name="ledge">A monster that sees its prey far above or below climbs straight there.</param>
    internal static List<Location>? Plan(int x,int y,int z,int tx,int ty,int tz,int instance,bool player,bool playable,bool ledge=false,bool direct=false)
    {
        var geo=GeoEngine.getInstance();
        if(!geo.Finding)return [new(tx,ty,tz)];
        double Far(int ax,int ay)=>double.Hypot((double)ax-x,(double)ay-y);
        // Whoever wants to jump down may.
        bool Falls(int ax,int ay,int az){if(z-az<=300||Far(ax,ay)>=300)return false;var at=geo.getValidLocation(x,y,z,ax,ay,az,instance);return at.getX()==ax&&at.getY()==ay;}
        double whole=Far(tx,ty),far=whole;int gx=tx,gy=ty,gz=tz;
        bool swim=player&&ZoneManager.getInstance().InWater(tx,ty,tz);
        if(direct||!swim&&!(player&&whole>3000)&&!ledge&&!Falls(tx,ty,tz))
        {
            var at=geo.getValidLocation(x,y,z,tx,ty,tz,instance);(gx,gy)=(at.getX(),at.getY());if(!player)gz=at.getZ();
            far=Far(gx,gy);
        }
        if(!direct&&whole-far>30)
        {
            if(geo.Paths.Find(x,y,z,tx,ty,tz,instance,player) is {Count:>1} path)
            {
                var end=path[^1];
                if(Math.Abs(end.getX()-tx)<=16&&Math.Abs(end.getY()-ty)<=16)path[^1]=new(tx,ty,end.getZ());
                return path;
            }
            (gx,gy,gz)=(tx,ty,tz);far=whole;
        }
        if(playable&&!Falls(gx,gy,gz))
        {
            var at=geo.getValidLocation(x,y,z,gx,gy,gz,instance);(gx,gy,gz)=(at.getX(),at.getY(),at.getZ());far=Far(gx,gy);
        }
        return far<1?null:[new(gx,gy,gz)];
    }
    /// <summary>Where a flight, a push or a fall really ends.</summary>
    internal static Location End(Creature who,int x,int y,int z)=>GeoEngine.getInstance().getValidLocation(who.X,who.Y,who.Z,x,y,z,who.InstanceId);
}
