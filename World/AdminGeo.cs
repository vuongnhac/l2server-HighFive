namespace HighFiveWorld;
using System.Globalization;
using HighFiveQuests;
using M=SystemMessageId;
internal static partial class Admin
{
    /// <summary>What the ground is like around a staff member, and corrections to it (AdminGeodata, AdminPathNode).</summary>
    static void Ground(Register On)
    {
        const string none="There is no geodata at this position.";
        static (int X,int Y) Tile(Player p)=>((p.X>>15)+20,(p.Y>>15)+18);
        static bool Cell(int gx,int gy)=>gx is >=0 and <Region.SIDE*32&&gy is >=0 and <Region.SIDE*32;
        static bool Known(int gx,int gy)=>Cell(gx,gy)&&GeoEngine.getInstance().Files>0&&GeoEngine.getInstance().At(gx,gy).Known;
        void Place(string name,Func<GeoEngine,Player,int> height)=>On(name,null,c=>
        {
            var p=c.GM;var geo=GeoEngine.getInstance();
            return c.Say(geo.hasGeo(p.X,p.Y)?$"WorldX: {p.X}, WorldY: {p.Y}, WorldZ: {p.Z}, GeoX: {GeoEngine.GeoX(p.X)}, GeoY: {GeoEngine.GeoY(p.Y)}, GeoZ: {height(geo,p)}":none);
        });
        Place("geo_pos",(geo,p)=>geo.getHeight(p));
        Place("geo_spawn_pos",(geo,p)=>geo.getSpawnHeight(p.X,p.Y,p.Z));
        On("geo_can_move",null,c=>c.GM.getTarget() is not {} to?c.Tell(M.INVALID_TARGET):c.Say(GeoEngine.getInstance().canMoveToTarget(c.GM,to)?"Can move beeline.":"Can not move beeline!"));
        On("geo_can_see",null,c=>c.GM.getTarget() is not {} to?c.Tell(M.INVALID_TARGET):GeoEngine.getInstance().canSeeTarget(c.GM,to)?c.Say("Can see target."):c.Tell(M.CANNOT_SEE_TARGET));
        On("geomap",null,c=>{var (x,y)=Tile(c.GM);return c.Say($"GeoMap: {x}_{y} ({(x-20)*32768},{(y-18)*32768} to {(x-20)*32768+32767},{(y-18)*32768+32767})");});
        On("geomap_reload",null,c=>
        {
            var (x,y)=Tile(c.GM);
            if(c.Arg(1) is {} name&&(name.Split('_') is not [var a,var b,..]||!int.TryParse(a,out x)||!int.TryParse(b,out y)))return c.Say("Could not parse geomap_reload command parameters.");
            return c.Say(GeoEngine.getInstance().Reload(x,y)?$"GeoMap: {x}_{y} reloaded successfully.":$"Failed to reload GeoMap: {x}_{y}");
        });
        On("geocell",null,c=>
        {
            int gx=GeoEngine.GeoX(c.GM.X),gy=GeoEngine.GeoY(c.GM.Y);
            return c.Say($"GeoCell: {gx}, {gy}. XYZ ({GeoEngine.WorldX(gx)}, {GeoEngine.WorldY(gy)}, {GeoEngine.getInstance().Nearest(gx,gy,c.GM.Z)})");
        });
        static bool Keep(Call c,int x,int y)
        {
            string file=Path.Combine(GeoEngineConfig.EditPath,$"{x}_{y}.l2j");bool done=GeoEngine.getInstance().At(x*Region.SIDE,y*Region.SIDE).Save(file);
            c.Say(done?$"Saved region {x}_{y} at {file}":$"Could not save region {x}_{y}");return done;
        }
        On("geosave",null,c=>
        {
            var (x,y)=Tile(c.GM);if(!GeoEngine.getInstance().hasGeo(c.GM.X,c.GM.Y))return c.Say($"Could not find region: {x}_{y}");
            Keep(c,x,y);return true;
        });
        On("geosaveall",null,c=>
        {
            int count=0;
            for(int x=0;x<32;x++)for(int y=0;y<32;y++)if(Known(x*Region.SIDE,y*Region.SIDE)&&Keep(c,x,y))count++;
            return c.Say($"Saved {count} regions.");
        });
        foreach(var (name,way) in new[]{("north",Region.NORTH),("south",Region.SOUTH),("east",Region.EAST),("west",Region.WEST)})
            foreach(bool free in new[]{true,false})
            {
                string full=(free?"geoenable":"geodisable")+name,brief=(free?"e":"d")+name[0];
                On(full+" "+brief,null,c=>
                {
                    int gx=c.Int(1)??GeoEngine.GeoX(c.GM.X),gy=c.Int(2)??GeoEngine.GeoY(c.GM.Y);
                    if(!Known(gx,gy))return c.Say(none);
                    GeoEngine.getInstance().At(gx,gy).Change(gx,gy,c.GM.Z,way,free);
                    return c.Name.StartsWith("geo",StringComparison.OrdinalIgnoreCase)||Also(c.GM,$"ge {gx} {gy}");
                });
            }
        // The pages are turned the way the staff member looks.
        static int Look(Player p)=>p.Heading switch{<8192 or >57344=>0,<24576=>1,<40960=>2,_=>3};
        const string winds="NESW";
        static string Paint(bool open)=>open?"L2UI_CH3.minibar_food":"L2UI_CH3.minibar_arrow";
        static string Turned(Player p,string page)
        {
            int look=Look(p);for(int i=0;i<4;i++)page=page.Replace($"%{winds[i]}%",winds[(i+look)%4].ToString());return page;
        }
        static bool Page(Player p,string file,Func<string,string> fill)
        {
            if(HtmCache.getInstance().getHtm(p,"data/html/admin/"+file) is not {} page)return false;
            Boards.Send(p,fill(Turned(p,page)));return true;
        }
        On("geoedit",null,c=>Page(c.GM,"geoedit.htm",page=>
        {
            var p=c.GM;var geo=GeoEngine.getInstance();int cx=GeoEngine.GeoX(p.X),cy=GeoEngine.GeoY(p.Y);
            var filled=new Dictionary<string,string>();
            for(int dx=-9;dx<=9;dx++)for(int dy=-9;dy<=9;dy++)
            {
                var (tx,ty)=Look(p) switch{0=>(dx,dy),1=>(dy,-dx),2=>(-dx,-dy),_=>(-dy,dx)};
                int gx=cx+dx,gy=cy+dy;
                filled[$"xy_{tx}_{ty}"]=$"{gx} {gy}";filled[$"bg_{tx}_{ty}"]=Paint(!Cell(gx,gy)||geo.Free(gx,gy,geo.Nearest(gx,gy,p.Z),Region.ALL));
            }
            return System.Text.RegularExpressions.Regex.Replace(page,"(xy|bg)_-?[0-9]+_-?[0-9]+",m=>filled.GetValueOrDefault(m.Value,m.Value));
        }));
        On("ge",null,c=>
        {
            if(c.Int(1) is not {} gx||c.Int(2) is not {} gy)return Also(c.GM,"geoedit");
            if(!Cell(gx,gy))return c.Say(none);
            return Page(c.GM,"geoedit_cell.htm",page=>
            {
                var geo=GeoEngine.getInstance();int z=geo.Nearest(gx,gy,c.GM.Z),look=Look(c.GM);
                int[] ways=[Region.NORTH,Region.EAST,Region.SOUTH,Region.WEST];
                for(int i=0;i<4;i++)
                {
                    int real=(i+look)%4;char at=char.ToLowerInvariant(winds[i]);bool open=geo.Free(gx,gy,z,ways[real]);
                    page=page.Replace($"%bg_{at}%",Paint(open)).Replace($"%cmd_{at}%",$"{(open?'d':'e')}{char.ToLowerInvariant(winds[real])} {gx} {gy}");
                }
                return page;
            });
        });
        On("path_find",null,c=>
        {
            if(GeoEngineConfig.PATHFINDING<1)return c.Say("PathFinding is disabled.");
            if(c.GM.getTarget() is not {} to)return c.Say("No Target!");
            if(GeoEngine.getInstance().Paths.Find(c.GM.X,c.GM.Y,c.GM.Z,to.X,to.Y,to.Z,c.GM.InstanceId,true) is not {} path)return c.Say("No Route!");
            foreach(var at in path)c.Say($"x:{at.getX()} y:{at.getY()} z:{at.getZ()}");
            return true;
        });
    }
}
