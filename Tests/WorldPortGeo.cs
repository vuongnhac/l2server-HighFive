using HighFiveWorld;
using M=SystemMessageId;

/// <summary>Made-up ground round one place: a flat plain with whatever a test puts on it, written as the real files are.</summary>
internal sealed class Terrain(HighFiveWorld.Location centre)
{
    internal const int EAST=1,WEST=2,SOUTH=4,NORTH=8,ALL=15;
    readonly int cx=GeoEngine.GeoX(centre.getX()),cy=GeoEngine.GeoY(centre.getY());
    readonly Dictionary<(int,int),(int Height,int Ways)[]> cells=[];
    internal int Level=>centre.getZ()&~7;
    /// <summary>The middle of a cell, counted from the centre.</summary>
    internal HighFiveWorld.Location At(int x,int y,int up=0)=>new(GeoEngine.WorldX(cx+x),GeoEngine.WorldY(cy+y),Level+up);
    internal Terrain Set(int x,int y,params (int Up,int Ways)[] floors){cells[(cx+x,cy+y)]=[..floors.Select(f=>(Level+f.Up,f.Ways)).OrderByDescending(f=>f.Item1)];return this;}
    /// <summary>Cells nobody enters or leaves, as high as asked.</summary>
    internal Terrain Wall(int x0,int y0,int x1,int y1,int up=200)
    {
        bool In(int x,int y)=>x>=x0&&x<=x1&&y>=y0&&y<=y1;
        for(int x=x0-1;x<=x1+1;x++)for(int y=y0-1;y<=y1+1;y++)
        {
            if(In(x,y)){Set(x,y,(up,0));continue;}
            int ways=cells.TryGetValue((cx+x,cy+y),out var old)?old[0].Ways:ALL;if(ways==0)continue;
            if(In(x+1,y))ways&=~EAST;if(In(x-1,y))ways&=~WEST;if(In(x,y+1))ways&=~SOUTH;if(In(x,y-1))ways&=~NORTH;
            Set(x,y,(0,ways));
        }
        return this;
    }
    internal Terrain Ground(int x0,int y0,int x1,int y1,int up){for(int x=x0;x<=x1;x++)for(int y=y0;y<=y1;y++)Set(x,y,(up,ALL));return this;}
    internal byte[] Bytes()
    {
        var file=new MemoryStream();var w=new BinaryWriter(file);int left=cx/2048*2048,top=cy/2048*2048;
        static short Pack((int Height,int Ways) f)=>(short)(f.Height<<1&0xFFF0|f.Ways);
        var used=cells.Keys.Select(k=>(k.Item1/8,k.Item2/8)).ToHashSet();
        for(int bx=0;bx<256;bx++)for(int by=0;by<256;by++)
        {
            int gx=left+bx*8,gy=top+by*8;
            if(!used.Contains((gx/8,gy/8))){w.Write((byte)0);w.Write((short)Level);continue;}
            var all=Enumerable.Range(0,64).Select(i=>cells.GetValueOrDefault((gx+i/8,gy+i%8))??[(Level,ALL)]).ToArray();
            bool layered=all.Any(c=>c.Length>1);w.Write((byte)(layered?2:1));
            foreach(var c in all){if(layered)w.Write((byte)c.Length);foreach(var f in c)w.Write(Pack(f));}
        }
        return file.ToArray();
    }
    internal string Name=>$"{cx/2048}_{cy/2048}.l2j";
    /// <summary>Runs something on this ground and takes it away again.</summary>
    internal void Under(Action<string> work)
    {
        string folder=Path.Combine(Path.GetTempPath(),"hf-geo-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);
        try{File.WriteAllBytes(Path.Combine(folder,Name),Bytes());GeoEngine.Use(folder);work(folder);}
        finally{GeoEngine.Use(null);Directory.Delete(folder,true);}
    }
}
internal static partial class WorldPortChecks
{
    static void Terrains()
    {
        static bool Same2(IPositionable a,IPositionable b)=>a.getX()==b.getX()&&a.getY()==b.getY();
        static double Gap(IPositionable a,IPositionable b)=>double.Hypot((double)a.getX()-b.getX(),(double)a.getY()-b.getY());
        Add("Terrains","heights, floors, steps up and down, walls and sight",()=>
        {
            TestWorld.With();
            var land=new Terrain(Steppe).Wall(10,-20,10,20).Ground(-20,-3,-18,3,24).Ground(-30,-3,-28,3,400);
            for(int x=-3;x<=3;x++)for(int y=30;y<=34;y++)land.Set(x,y,(0,15),(160,15));
            for(int y=-3;y<=3;y++)land.Set(-27,y,(0,Terrain.ALL&~Terrain.WEST));
            land.Under(_=>
            {
                var geo=GeoEngine.getInstance();Same(1,geo.Files,"files");Check(geo.hasGeo(Steppe.getX(),Steppe.getY())&&!geo.hasGeo(Giran.getX(),Giran.getY()),"one region known");
                int H(int x,int y,int up){var a=land.At(x,y,up);return geo.getHeight(a)-land.Level;}
                Same(0,H(0,0,40),"plain");Same(24,H(-19,0,30),"step");Same(0,H(0,32,30),"under the bridge");Same(160,H(0,32,170),"on the bridge");Same(777,geo.getHeight(Giran.getX(),Giran.getY(),777),"unknown ground keeps the height");
                HighFiveWorld.Location Go(HighFiveWorld.Location a,HighFiveWorld.Location b)=>geo.getValidLocation(a,b);
                Check(Same2(Go(land.At(0,0),land.At(8,5)),land.At(8,5)),"open ground");Check(Same2(Go(land.At(0,0),land.At(30,0)),land.At(9,0)),"stops at the wall");
                Check(!geo.canMoveToTarget(land.At(0,0),land.At(30,0))&&geo.canMoveToTarget(land.At(0,0),land.At(0,15)),"beeline");
                Same(24,Go(land.At(-10,0),land.At(-19,0)).getZ()-land.Level,"up a small step");Check(!Same2(Go(land.At(-24,0),land.At(-29,0)),land.At(-29,0)),"not up a cliff");
                Same(0,Go(land.At(-29,0,400),land.At(-29,10,400)).getZ()-land.Level,"down it one falls");
                Same(0,Go(land.At(0,25),land.At(0,40)).getZ()-land.Level,"below the bridge");Check(Same2(Go(land.At(0,25),land.At(0,40)),land.At(0,40)),"through under it");
                bool See(HighFiveWorld.Location a,HighFiveWorld.Location b)=>geo.canSeeTarget(a.getX(),a.getY(),a.getZ(),b.getX(),b.getY(),b.getZ(),0);
                Check(!See(land.At(0,0),land.At(20,0))&&!See(land.At(20,0),land.At(0,0)),"no view through the wall");Check(See(land.At(0,0),land.At(0,20))&&See(land.At(0,30),land.At(20,30)),"free view");
                Check(See(land.At(-15,0),land.At(-24,0)),"over a low step");
            });
            Check(GeoEngine.getInstance().canMoveToTarget(land.At(0,0),land.At(30,0)),"without files the ground is open");
        });
        Add("Terrains","a way round a wall, none out of a closed yard, and one through a gap",()=>
        {
            TestWorld.With();
            new Terrain(Steppe).Wall(10,-15,10,15).Under(_=>
            {
                var land=new Terrain(Steppe);var geo=GeoEngine.getInstance();var from=land.At(0,0);var to=land.At(20,0);
                var path=geo.Paths.Find(from.getX(),from.getY(),from.getZ(),to.getX(),to.getY(),to.getZ(),0,true)!;Check(path is {Count:>1},"found");
                var at=from;double length=0;foreach(var p in path){Check(geo.canMoveToTarget(at,p),"each stretch is free: "+p);length+=Gap(at,p);at=p;}
                Check(Gap(at,to)<=16,"leads there");Check(length>Gap(from,to)&&length<Gap(from,to)*2.2,"without great detours: "+length);
                var plan=Route.Plan(from.getX(),from.getY(),from.getZ(),to.getX(),to.getY(),to.getZ(),0,true,true)!;Check(plan.Count>1&&Same2(plan[^1],to),"the plan ends at the very place");
                Same(1,Route.Plan(from.getX(),from.getY(),from.getZ(),from.getX(),from.getY()+300,from.getZ(),0,true,true)!.Count,"straight where nothing is in the way");
            });
            var yard=new Terrain(Steppe).Wall(-8,-8,8,-8).Wall(-8,8,8,8).Wall(-8,-8,-8,8).Wall(8,-8,8,8);
            yard.Under(_=>
            {
                var from=yard.At(0,0);var to=yard.At(30,0);var plan=Route.Plan(from.getX(),from.getY(),from.getZ(),to.getX(),to.getY(),to.getZ(),0,true,true)!;
                Same(1,plan.Count,"no way out");Check(Same2(plan[0],yard.At(7,0)),"up to the wall");
                var near=yard.At(7,0);Check(Route.Plan(near.getX(),near.getY(),near.getZ(),to.getX(),to.getY(),to.getZ(),0,true,true)==null,"no further");
            });
        });
        Add("Terrains","corrections to the ground, saved and read again; broken files are left out",()=>
        {
            TestWorld.With();var land=new Terrain(Steppe).Wall(10,-5,10,5);for(int x=0;x<8;x++)land.Set(x-30,30,(0,15),(160,15));
            land.Under(folder=>
            {
                var geo=GeoEngine.getInstance();int gx=GeoEngine.GeoX(Steppe.getX()),gy=GeoEngine.GeoY(Steppe.getY());var r=geo.At(gx,gy);
                Check(r.Free(gx,gy,land.Level,Region.ALL),"open");r.Change(gx,gy,land.Level,Region.EAST,false);Check(!r.Free(gx,gy,land.Level,Region.EAST)&&r.Free(gx,gy,land.Level,Region.WEST),"closed to the east");
                r.Change(gx-28,gy+30,land.Level+160,Region.NORTH,false);Check(r.Free(gx-28,gy+30,land.Level,Region.NORTH)&&!r.Free(gx-28,gy+30,land.Level+160,Region.NORTH),"upper floor only");
                string kept=Path.Combine(folder,"out",land.Name);Check(r.Save(kept),"saved");using var again=new GeoRegion(kept);
                for(int x=-40;x<=40;x++)for(int y=-40;y<=40;y++)foreach(int up in new[]{0,160})foreach(int way in new[]{1,2,4,8})
                    if(again.Free(gx+x,gy+y,land.Level+up,way)!=r.Free(gx+x,gy+y,land.Level+up,way)||again.Nearest(gx+x,gy+y,land.Level+up)!=r.Nearest(gx+x,gy+y,land.Level+up))throw new Exception($"differs at {x},{y}");
                Check(geo.Reload(18,22),"read again");Check(geo.Free(gx,gy,land.Level,Region.ALL),"as in the file");Check(!geo.Reload(5,5)&&!geo.Reload(-1,99),"nothing there");
            });
            string bad=Path.Combine(Path.GetTempPath(),"hf-geo-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(bad);
            try{File.WriteAllBytes(Path.Combine(bad,land.Name),new byte[1000]);GeoEngine.Use(bad);Check(!GeoEngine.getInstance().hasGeo(Steppe.getX(),Steppe.getY())&&GeoEngine.getInstance().canMoveToTarget(land.At(0,0),land.At(30,0)),"a short file counts as none");}
            finally{GeoEngine.Use(null);Directory.Delete(bad,true);}
        });
        Add("Terrains","a player walks round the wall, stops before one, and cannot click into rock",()=>
        {
            var land=new Terrain(Steppe).Wall(10,-15,10,15).Wall(-20,-6,-20,6).Wall(-30,-6,-20,-6).Wall(-30,6,-20,6).Wall(-30,-6,-30,6);
            land.Under(_=>
            {
                var t=TestWorld.With();var s=new Seat(t,"Anna",80,land.At(0,0));Pass(t,500,s);var to=land.At(20,0);s.Packets.Clear();
                void Click(IPositionable at){t.W.Activate();s.Game.Click(s.Hero,at.getX(),at.getY(),at.getZ(),GameWorld.Now);s.Turn();}
                Click(to);var move=s.Packets.First(p=>p[0]==47);Check(BitConverter.ToInt32(move,5)!=to.getX()||BitConverter.ToInt32(move,9)!=to.getY(),"first to a corner");
                double widest=0;for(int i=0;i<200&&Gap(s.World,to)>1;i++){Pass(t,100,s);widest=Math.Max(widest,Math.Abs(s.Hero.Y-to.getY()));Check(GeoEngine.GeoX(s.Hero.X)!=GeoEngine.GeoX(land.At(10,0).getX())||Math.Abs(s.Hero.Y-to.getY())>15*16,"never inside the wall");}
                Check(Gap(s.World,to)<=1,"arrived: "+Gap(s.World,to));Check(widest>15*16,"round the end of it: "+widest);Check(s.Packets.Count(p=>p[0]==47)>1,"each corner is told");
                s.Packets.Clear();Click(land.At(10,0,200));Check(s.Packets.Any(p=>p[0]==31)&&!s.Packets.Any(p=>p[0]==47),"rock");
                s.World.teleToLocation(land.At(-25,0));Pass(t,500,s);Click(land.At(-10,0));Pass(t,5000,s);Check(Same2(s.World,land.At(-21,0)),"stops inside the yard at "+s.World.getX());
            });
        });
        Add("Terrains","falling hurts by the depth and the class, but never kills",()=>
        {
            var land=new Terrain(Steppe).Ground(-10,-10,0,10,1000);
            land.Under(_=>
            {
                var t=TestWorld.With();var s=new Seat(t,"Anna",80,land.At(-3,0,1000));Pass(t,500,s);s.World.setCurrentHp(s.World.getMaxHp());s.Packets.Clear();
                void Jump(){t.W.Activate();var to=land.At(8,0);s.Game.Click(s.Hero,to.getX(),to.getY(),to.getZ(),GameWorld.Now);for(int i=0;i<30;i++)Pass(t,100,s);}
                int safe=(int)s.Game.Actor.P.Body!.Static.Element("baseSafeFall")!,most=(int)s.World.getMaxHp();
                Jump();Check(Math.Abs(s.World.getZ()-land.Level)<60,"down: "+(s.World.getZ()-land.Level));Check(Said(s,M.YOU_RECEIVED_S1_FALLING_DAMAGE),"told");
                double lost=most-s.World.getCurrentHp(),due=(1000-safe)*(double)most/1000;Check(lost>due*.8&&lost<due*1.1,$"lost {lost} of {most}, due {due}");
                s.World.teleToLocation(land.At(-3,0,1000));Pass(t,500,s);s.World.setCurrentHp(5);Jump();Check(!s.Game.Dead&&s.World.getCurrentHp()>=1,"alive");
                Tuned(typeof(GeneralConfig),"General.ini",()=>{s.World.teleToLocation(land.At(-3,0,1000));Pass(t,500,s);s.World.setCurrentHp(most);s.Packets.Clear();Jump();Check(!Said(s,M.YOU_RECEIVED_S1_FALLING_DAMAGE),"switched off");},("EnableFallingDamage","false"));
            });
        });
        Add("Terrains","walls hide from monsters, blows, spells and blasts",()=>
        {
            var land=new Terrain(Steppe).Wall(10,-25,10,25);
            land.Under(_=>
            {
                var t=TestWorld.With();var a=new Seat(t,"Anna",80,land.At(0,0));Pass(t,500,a);a.Walk(land.At(0,0));
                var kind=Zone.Types.Values.First(x=>x.Kind=="Monster"&&x.Hostile&&x.Aggro>=300&&x.Range<100&&x.Level is >60 and <80&&!x.Flying&&x.CanMove);
                var beast=Put(t,kind.Id,land.At(14,0));beast.setRandomWalking(false);Pass(t,6000,a);Check(!beast.Hate.ContainsKey(a.World),"unnoticed behind the wall");
                a.Packets.Clear();t.W.Activate();Combat.AutoAttack(beast,a.World);Same(false,beast.isAttackingNow(),"no blow through it");
                a.World.Target=beast;var spell=SkillData.getInstance().getSkill(1177,1)!;a.World.Skills[1177]=spell;bool cast=SkillCaster.Cast(a.World,spell);a.Turn();Check(!cast&&Said(a,M.CANNOT_SEE_TARGET),"no spell");
                var blast=Enumerable.Range(1000,900).Select(i=>SkillData.getInstance().getSkill(i,1)).First(x=>x is {Scope:"POINT_BLANK",Target:"SELF"}&&x.getAffectRange()>=200&&x.isBad())!;
                var open=Put(t,kind.Id,land.At(-12,0));t.W.Activate();var hit=SkillCaster.Targets(a.World,a.World,blast);Check(hit.Contains(open)&&!hit.Contains(beast),"the blast reaches only what is in the open");
                open.deleteMe();beast.addDamageHate(a.World,0,1000);beast.setRunning();beast.getAI().setIntentionAttack(a.World);
                for(int i=0;i<200&&!beast.isAttackingNow();i++){a.World.setCurrentHp(a.World.getMaxHp());Pass(t,100,a);}
                Check(beast.isAttackingNow()&&Gap(beast,a.World)<200,"angry, it comes round: "+Gap(beast,a.World));
            });
        });
        Add("Terrains","monsters, teleports and loot come to lie on the ground",()=>
        {
            var land=new Terrain(Steppe).Ground(-10,-10,10,10,64).Wall(14,-20,14,20);
            land.Under(_=>
            {
                var t=TestWorld.With();var wolf=Put(t,20120,land.At(0,0,150));Same(land.Level+64+GeoEngine.Taller(wolf.T.Height),wolf.getZ(),"wolf, smaller than a human");Same(land.Level+600,Put(t,20120,land.At(0,0,600)).getZ(),"too far off to be meant");
                var s=new Seat(t,"Anna",80,land.At(0,0,64));Pass(t,500,s);s.World.teleToLocation(land.At(30,0,200));Pass(t,500,s);Same(land.Level,s.World.getZ(),"set down");
                for(int i=0;i<60;i++){var d=new DroppedItem(Put(t,20120,land.At(12,0)),57,1,null,false);Check(d.getX()<land.At(14,0).getX(),"loot stays on this side");}
                for(int i=0;i<30;i++){s.World.teleToLocation(land.At(12,0),200);Pass(t,100,s);Check(s.World.getX()<land.At(14,0).getX(),"beside the place but not behind the wall");}
            });
        });
        Add("Terrains","a closed door bars way and view even on unknown ground",()=>
        {
            var t=TestWorld.With();var doors=DoorData.getInstance();doors.OpenAll();
            var d=t.W.Objects.Values.OfType<HighFiveWorld.Door>().First(x=>x.InstanceId==0&&!x.isOpen()&&x.Barrier!=null&&x.Bounds.MaxX-x.Bounds.MinX<x.Bounds.MaxY-x.Bounds.MinY&&t.W.Objects.Values.OfType<HighFiveWorld.Door>().Count(o=>o.InstanceId==0&&Gap(o,x)<600)==1);
            var (mx,my)=d.Middle;int z=d.LowEnd+30;var a=At(mx-300,my,z);var b=At(mx+300,my,z);var geo=GeoEngine.getInstance();
            bool See()=>geo.canSeeTarget(a.getX(),a.getY(),a.getZ(),b.getX(),b.getY(),b.getZ(),0);
            Check(!See(),"hidden");Check(!geo.canMoveToTarget(a,b),"barred");d.openMe();Check(See()&&geo.canMoveToTarget(a,b),"open");d.closeMe();Check(!See(),"shut again");
        });
        Add("Terrains","places far outside the map are answered at once instead of being walked to",()=>
        {
            var t=TestWorld.With();var a=t.Join("Yan",40,Giran);var clock=System.Diagnostics.Stopwatch.StartNew();var geo=GeoEngine.getInstance();
            for(int i=0;i<50;i++){a.World.teleToLocation(int.MaxValue,int.MaxValue,int.MaxValue,0,200);a.World.teleToLocation(int.MinValue,int.MinValue,0,0,200);}
            geo.canMoveToTarget(int.MinValue,int.MinValue,0,int.MaxValue,int.MaxValue,0,0);geo.canSeeTarget(int.MinValue,int.MinValue,0,int.MaxValue,int.MaxValue,0,0);
            Check(clock.ElapsedMilliseconds<3000,clock.ElapsedMilliseconds+" ms");
        });
        Add("Terrains","what the staff learns and changes about the ground",()=>
        {
            var land=new Terrain(Steppe).Wall(10,-15,10,15);
            land.Under(folder=>
            {
                var t=TestWorld.With();var gm=Staff(t,"Boss",at:land.At(0,0));Pass(t,500,gm);var wolf=Put(t,20120,land.At(20,0));gm.World.Target=wolf;
                Check(Told(gm,"geo_pos").Contains($"GeoZ: {land.Level}"),"height");Check(Told(gm,"geomap").Contains("18_22"),"map");Check(Told(gm,"geo_can_move").Contains("Can not move"),"no beeline");
                Order(gm,"geo_can_see");Check(Said(gm,M.CANNOT_SEE_TARGET),"hidden");Check(Told(gm,"path_find").Contains("x:"),"route");
                int gx=GeoEngine.GeoX(gm.World.getX()),gy=GeoEngine.GeoY(gm.World.getY());Order(gm,"geodisablenorth");Check(!GeoEngine.getInstance().Free(gx,gy,land.Level,Region.NORTH),"closed");
                Order(gm,"en");Check(GeoEngine.getInstance().Free(gx,gy,land.Level,Region.NORTH)&&gm.Got(ServerPackets.SHOW_BOARD),"open, with the page of the cell");
                Order(gm,"geoedit");Check(gm.Got(ServerPackets.SHOW_BOARD),"editor");Check(Told(gm,"geomap_reload").Contains("reloaded"),"read again");
                gm.World.teleToLocation(Giran);Pass(t,500,gm);Check(Told(gm,"geo_pos").Contains("no geodata"),"unknown ground");
            });
        });
    }
}
