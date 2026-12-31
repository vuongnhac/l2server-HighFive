namespace HighFiveWorld;
using System.Globalization;
using HighFiveQuests;
/// <summary>Points and lines drawn into the world of one client (ExServerPrimitive). A drawing with the same name replaces the one before.</summary>
internal sealed class Sketch(string name,int x,int y,int z)
{
    internal const int RED=0xFF0000,GREEN=0x00FF00,BLUE=0x0000FF,ORANGE=0xFFC800,BLACK=0;
    /// <summary>Far below any ground: the client draws from there however far the character walks.</summary>
    internal const int DEEP=-16000;
    const byte POINT=1,LINE=2;
    readonly List<object> points=[],lines=[];
    int count;
    static object[] Ink(string text,int colour,bool coloured)=>[text,colour>>16&255,colour>>8&255,colour&255,coloured?1:0];
    internal void Point(string text,int colour,int x,int y,int z){points.Add(POINT);points.AddRange([..Ink(text,colour,text.Length>0),x,y,z]);count++;}
    internal void Line(int colour,int x,int y,int z,int x2,int y2,int z2){lines.Add(LINE);lines.AddRange([..Ink("",colour,false),x,y,z,x2,y2,z2]);count++;}
    internal byte[] Encode()=>WorldPackets.Extended(ServerPackets.EX_SERVER_PRIMITIVE,[name,x,y,z,65535,65535,count,..points,..lines]);
    /// <summary>Wipes a drawing: a black dot out of sight takes its place.</summary>
    internal static void Wipe(Player p,string name){var s=new Sketch(name,p.X,p.Y,DEEP);s.Line(BLACK,p.X,p.Y,DEEP,p.X,p.Y,DEEP);p.Post(s.Encode());}
}
/// <summary>What one member of the staff has had drawn, and which drawings follow the character.</summary>
internal sealed class Easel
{
    internal readonly HashSet<int> Doors=[];
    internal readonly Dictionary<string,ScheduledFuture> Following=[];
    internal readonly List<Location> Corners=[];
    internal HighFiveQuests.Location? Route;
    internal void Close(){foreach(var f in Following.Values)f.cancel(false);Following.Clear();}
}
/// <summary>Names and lengths of the packets on the console. Never their contents: a login or a letter is nobody else's business.</summary>
internal static class PacketTrace
{
    internal static volatile bool On;
    static readonly Dictionary<int,string> names=Enum.GetValues<ServerPackets>().GroupBy(op=>(int)op).ToDictionary(g=>g.Key,g=>g.First().ToString());
    internal static void Sent(byte[] packet)
    {
        if(!On||packet.Length==0)return;
        int key=packet[0]==0xFE&&packet.Length>2?254|packet[1]<<8|packet[2]<<16:packet[0];
        Console.WriteLine($"[S] {names.GetValueOrDefault(key)??packet[0].ToString("X2",CultureInfo.InvariantCulture)} {packet.Length}");
    }
    internal static void Received(byte[] packet)
    {
        if(!On||packet.Length==0)return;
        Console.WriteLine($"[C] {(packet[0]==0xD0&&packet.Length>2?((ExClientPackets)BitConverter.ToUInt16(packet,1)).ToString():((ClientPackets)packet[0]).ToString())} {packet.Length}");
    }
}
internal static partial class Admin
{
    const int DRAWS=3,FOLLOWS=15,GRID=20,PER_SHEET=40,ADENA=57;
    static readonly List<DroppedItem> marks=[];
    /// <summary>Regions, doors, geodata and zones made visible (AdminRegions, AdminDoorControl, AdminGeodata, AdminZone, AdminZoneBuild, AdminDebug).</summary>
    static void Drawn(Register On)
    {
        On("region regions show_region show_regions showregion showregions",null,c=>{Regions(c.GM);return true;});
        On("region_clear regions_clear regionclear regionsclear",null,c=>{Sketch.Wipe(c.GM,"DebugRegion");return true;});
        On("showdoors",null,c=>{DrawDoors(c.GM,c.Arg(1)!="off");return true;});
        On("geogrid",null,c=>{Grid(c.GM,c.Arg(1)!="off");return true;});

        On("zone_visual","Usage: //zone_visual all|<zone id>|<zone name>",c=>
        {
            if(c.Count==0)return false;
            var zones=ZoneManager.getInstance();
            if(c.Arg(1)!.Equals("all",StringComparison.OrdinalIgnoreCase)){foreach(var z in zones.Around(c.GM).ToArray())Mark(z,c.GM);return Also(c.GM,"zone_check");}
            var zone=c.Int(1) is {} id?zones.getZoneById(id):zones.getZoneByName(c.Rest);
            if(zone==null){c.GM.sendMessage($"Zone {c.Rest} not found.");return true;}
            Mark(zone,c.GM);return true;
        });
        On("zone_visual_clear",null,c=>{foreach(var m in marks)m.decayMe();marks.Clear();return Also(c.GM,"zone_check");});

        On("zone_build",null,c=>Builder(c.GM));
        On("zone_build_toggle",null,c=>
        {
            bool on=c.GM.Leaps!=DRAWS;c.GM.Leaps=on?DRAWS:0;
            c.GM.sendMessage(on?"Draw zone active. Click on point to record.":"Draw zone disabled. You can move.");return Builder(c.GM);
        });
        On("zone_build_clear",null,c=>{Erase(c.GM);return Builder(c.GM);});
        On("zone_build_delete","Usage: //zone_build_delete <entry>",c=>
        {
            if(c.Int(1) is not {} n)return false;
            var at=c.GM.Easel.Corners;
            if(n>=0&&n<at.Count)
            {
                // The old sheets go first, or a shorter outline would leave the last of them behind.
                var kept=at.Where((_,i)=>i!=n).ToArray();Erase(c.GM);
                if(kept.Length>1){at.AddRange(kept);Outline(c.GM);}
            }
            return Builder(c.GM);
        });
        On("zone_build_save",null,c=>{c.GM.Ask(new SystemMessage(SystemMessageId.S1_3).addString("Do you wish to save the zone?"),0,0,yes=>{if(yes)Keep(c.GM);});return true;});

        On("debug","Usage: //debug <parameter> <value>",c=>
        {
            var p=c.GM;string? what=c.Arg(1)?.ToLowerInvariant();
            if(what==null)return Watching(p);
            bool Wanted(bool now)=>c.Arg(2)==null?!now:c.Arg(2)=="on";
            void Follow(string key,string named,int every,Action draw,Action wipe)
            {
                bool on=Wanted(p.Easel.Following.ContainsKey(key));
                if(on&&!p.Easel.Following.ContainsKey(key))
                {
                    draw();var last=(p.X,p.Y);
                    p.Easel.Following[key]=ThreadPool.scheduleAtFixedRate(()=>
                    {
                        if(!p.Present){if(p.Easel.Following.Remove(key,out var f))f.cancel(false);return;}
                        if(key=="movement"){draw();return;}
                        if(double.Hypot(p.X-last.X,p.Y-last.Y)<=FOLLOWS)return;
                        last=(p.X,p.Y);draw();
                    },every,every);
                }
                else if(!on&&p.Easel.Following.Remove(key,out var task)){task.cancel(false);wipe();}
                c.Say($"{named} debugging is {(on?"enabled.":"disabled.")}");
            }
            switch(what)
            {
                case "packet" or "packets":PacketTrace.On=Wanted(PacketTrace.On);c.Say("Packet debugging on console is "+(PacketTrace.On?"enabled.":"disabled."));break;
                case "door" or "doors":Follow("doors","Door",3000,()=>DrawDoors(p,true),()=>DrawDoors(p,false));break;
                case "geo" or "geodata":Follow("geodata","Geodata",1500,()=>Grid(p,true),()=>Grid(p,false));break;
                case "move" or "movement" or "path" or "pathfind":Follow("movement","Movement",100,()=>DrawWay(p),()=>Sketch.Wipe(p,"DebugMove"));break;
                default:return false;
            }
            if(c.Words.Contains("menu"))Watching(p);
            return true;
        });
    }
    static bool Watching(Player p)
    {
        var rows=new List<(string,object)>();
        foreach(string key in new[]{"packets","doors","geodata","movement"})
        {
            bool on=key=="packets"?PacketTrace.On:p.Easel.Following.ContainsKey(key);
            rows.Add((key+"_status",on?"Disable":"Enable"));rows.Add((key,key+(on?" off":" on")));
        }
        return Show(p,"debug.htm",[..rows]);
    }
    static void Regions(Player p)
    {
        const int SIZE=2048;
        var s=new Sketch("DebugRegion",p.X,p.Y,Sketch.DEEP);int z=p.Z,rx=p.X>>11,ry=p.Y>>11;
        for(int i=-1;i<=1;i++)for(int j=-1;j<=1;j++)
        {
            int x=(rx+i)*SIZE,y=(ry+j)*SIZE,X=x+SIZE,Y=y+SIZE,colour=i==0&&j==0?Sketch.ORANGE:Sketch.GREEN;
            s.Line(colour,x,y,z,X,y,z);s.Line(colour,X,y,z,X,Y,z);s.Line(colour,X,Y,z,x,Y,z);s.Line(colour,x,Y,z,x,y,z);
        }
        p.Post(s.Encode());
    }
    static void DrawDoors(Player p,bool on)
    {
        var known=p.Easel.Doors;
        if(!on){foreach(int id in known)Sketch.Wipe(p,"Door"+id);known.Clear();return;}
        foreach(var d in p.Visible.Keys.OfType<Door>().ToArray())
        {
            var (xs,ys,low,high)=d.Corners;int id=d.getId();if(xs.Length!=4)continue;
            var s=new Sketch("Door"+id,p.X,p.Y,Sketch.DEEP);int colour=d.isOpen()?Sketch.GREEN:Sketch.RED;
            for(int i=0;i<4;i++)
            {
                int j=(i+1)%4;
                s.Line(colour,xs[i],ys[i],low,xs[j],ys[j],low);s.Line(colour,xs[i],ys[i],high,xs[j],ys[j],high);s.Line(colour,xs[i],ys[i],low,xs[i],ys[i],high);
                s.Point((i+1).ToString(CultureInfo.InvariantCulture),colour,xs[i],ys[i],low);
            }
            s.Point($"{id} h={high-low} z={low}..{high}",colour,d.X,d.Y,high);p.Post(s.Encode());
            if(known.Add(id))Said(p,"Found door "+id);
        }
    }
    /// <summary>For every cell around, an arrow to each side: green where one can go, red where not (GeoUtils.debugGrid).</summary>
    static void Grid(Player p,bool on)
    {
        int cells=(2*GRID+1)*(2*GRID+1),sheets=(cells+PER_SHEET-1)/PER_SHEET;
        if(!on){for(int i=1;i<=sheets;i++)Sketch.Wipe(p,"DebugGrid_"+i);return;}
        var geo=GeoEngine.getInstance();int gx=GeoEngine.GeoX(p.X),gy=GeoEngine.GeoY(p.Y),n=0;Sketch? s=null;
        for(int i=-GRID;i<=GRID;i++)for(int j=-GRID;j<=GRID;j++)
        {
            if(n%PER_SHEET==0){if(s!=null)p.Post(s.Encode());s=new("DebugGrid_"+(n/PER_SHEET+1),p.X,p.Y,Sketch.DEEP);}
            n++;
            int cx=gx+i,cy=gy+j,x=GeoEngine.WorldX(cx),y=GeoEngine.WorldY(cy),z=geo.Nearest(cx,cy,p.Z);
            foreach(var (way,dx,dy) in new[]{(Region.NORTH,0,-1),(Region.EAST,1,0),(Region.SOUTH,0,1),(Region.WEST,-1,0)})
            {
                int colour=geo.Free(cx,cy,z,way)?Sketch.GREEN:Sketch.RED;
                // The head of an arrow: four strokes, wider towards the middle of the cell.
                for(int k=1;k<=4;k++){int far=8-k,ax=x+dx*far,ay=y+dy*far;s!.Line(colour,ax-dy*k,ay-dx*k,z,ax+dy*k,ay+dx*k,z);}
            }
        }
        p.Post(s!.Encode());
    }
    static void DrawWay(Player p)
    {
        var way=p.Session.Route;var e=p.Easel;
        if(way.Length==0){if(e.Route!=null){e.Route=null;Sketch.Wipe(p,"DebugMove");}return;}
        var goal=way[^1];
        if(e.Route is {} last&&double.Hypot(goal.X-last.X,goal.Y-last.Y)<=FOLLOWS)return;
        e.Route=goal;
        var s=new Sketch("DebugMove",p.X,p.Y,Sketch.DEEP);
        s.Line(Sketch.GREEN,p.X,p.Y,p.Z,way[0].X,way[0].Y,way[0].Z);
        for(int i=0;i+1<way.Length;i++)s.Line(Sketch.BLUE,way[i].X,way[i].Y,way[i].Z,way[i+1].X,way[i+1].Y,way[i+1].Z);
        p.Post(s.Encode());
    }
    /// <summary>Lays coins along the border of a zone, at the height of whoever asked.</summary>
    static void Mark(ZoneType zone,Player p){foreach(var (x,y) in zone.Shape.Rim(10))marks.Add(new(new Location(x,y,p.Z+5),ADENA));}

    const int PER_OUTLINE=10;
    internal static void Corner(Player p,int x,int y,int z){var at=new Location(x,y,z);p.Easel.Corners.Add(at);p.sendMessage($"Point saved [{x}, {y}, {z}]");Outline(p);Builder(p);}
    static bool Builder(Player p)
    {
        var at=p.Easel.Corners;
        string rows=at.Count==0?"":"<table width=300>"+string.Concat(at.Select((l,i)=>$"<tr><td width=20>{i}</td><td width=120>X: {l.getX()} Y: {l.getY()} Z: {l.getZ()}</td><td width=80>{Button("Delete","zone_build_delete "+i,65)}</td></tr>"))+"</table>";
        return Show(p,"zone_builder.htm",("paths",rows),("movement",p.Leaps==DRAWS?"Disable Draw":"Enable Draw"));
    }
    static void Outline(Player p)
    {
        var at=p.Easel.Corners;Sketch? s=null;
        for(int i=0;i<at.Count;i++)
        {
            var now=at[i];var from=at[Math.Max(0,i-1)];
            if(i%PER_OUTLINE==0){if(s!=null)p.Post(s.Encode());s=new("ZoneBuilder"+(i/PER_OUTLINE+1),from.getX(),from.getY(),65535+from.getZ());}
            s!.Point(i.ToString(CultureInfo.InvariantCulture),Sketch.RED,now.getX(),now.getY(),now.getZ());
            if(i>0)s.Line(Sketch.GREEN,from.getX(),from.getY(),from.getZ(),now.getX(),now.getY(),now.getZ());
        }
        if(s!=null)p.Post(s.Encode());
    }
    static void Erase(Player p){var at=p.Easel.Corners;for(int i=0;i<at.Count;i+=PER_OUTLINE)Sketch.Wipe(p,"ZoneBuilder"+(i/PER_OUTLINE+1));at.Clear();}
    static void Keep(Player p)
    {
        var at=p.Easel.Corners;if(at.Count==0){p.sendMessage("No path entries to save.");return;}
        long now=GameWorld.Millis;string folder=DataFile.At("zones"),file=Path.Combine(folder,$"{p.getName()}-{now}.xml");
        try
        {
            Directory.CreateDirectory(folder);
            new System.Xml.Linq.XElement("list",new System.Xml.Linq.XAttribute("enabled","true"),new System.Xml.Linq.XElement("zone",
                new System.Xml.Linq.XAttribute("name",$"{p.getName()}_Zone_{now}"),new System.Xml.Linq.XAttribute("type","ScriptZone"),new System.Xml.Linq.XAttribute("shape","NPoly"),
                new System.Xml.Linq.XAttribute("minZ",at[0].getZ()-1000),new System.Xml.Linq.XAttribute("maxZ",at[0].getZ()+1000),
                at.Select(l=>new System.Xml.Linq.XElement("node",new System.Xml.Linq.XAttribute("X",l.getX()),new System.Xml.Linq.XAttribute("Y",l.getY()))))).Save(file);
        }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException){p.sendMessage("Failed to save zone: "+e.Message);return;}
        p.sendMessage($"Zone saved at data/zones/{Path.GetFileName(file)}");Erase(p);Builder(p);
    }
}
