using HighFiveWorld;

/// <summary>The geodata files as they are shipped, tried where players really are. Skipped where the files are missing.</summary>
internal static partial class WorldPortChecks
{
    static void OnRealLand(Action work)
    {
        GeoEngine.Use(GeoEngineConfig.DataPath);
        try{if(GeoEngine.getInstance().Files==0){Console.WriteLine("SKIP: no files in "+GeoEngineConfig.DataPath);return;}work();}
        finally{GeoEngine.Use(null);}
    }
    static void RealLands()
    {
        Add("RealLand","the floors of the files are those measured in the maps of the client",()=>OnRealLand(()=>
        {
            var geo=GeoEngine.getInstance();Check(geo.Files>150,"files "+geo.Files);var off=new List<int>();
            foreach(var ((x,y,z),floor) in Ground.Spots)if(geo.hasGeo(x,y))off.Add(Math.Abs(geo.getHeight(x,y,floor+24)-24-floor));
            off.Sort();Console.WriteLine($"     {off.Count} places, median {off[off.Count/2]}, 95% within {off[off.Count*95/100]}");
            Check(off.Count>2000&&off[off.Count/2]<=8&&off[off.Count*95/100]<=40,"heights");
        }));
        Add("RealLand","monsters stand and wander on the ground everywhere",()=>OnRealLand(()=>
        {
            var t=new TestWorld();var geo=GeoEngine.getInstance();var all=t.W.Objects.Values.OfType<Npc>().Where(n=>n.isMonster()&&n.Present&&!n.T.Flying&&geo.hasGeo(n.X,n.Y)&&!ZoneManager.Wet(n.X,n.Y,n.Z)).ToArray();
            int Astray()=>all.Count(n=>!n.isDead()&&Math.Abs(geo.getHeight(n.X,n.Y,n.Z)+GeoEngine.Taller(n.T.Height)-n.Z)>32);
            int first=Astray();t.Run(20_000,1000);int later=Astray();Console.WriteLine($"     {all.Length} monsters, astray at first {first}, after wandering {later}");
            Check(all.Length>10000&&first<all.Length/50&&later<all.Length/50,"on the ground");
        }));
        Add("RealFight","who attacks a monster from some way off gets there and strikes",()=>OnRealLand(()=>
        {
            var t=new TestWorld();var geo=GeoEngine.getInstance();var rnd=new Random(5);var bad=new List<string>();int tried=0;
            var herd=t.W.Objects.Values.OfType<Npc>().Where(n=>n.T.Kind=="Monster"&&n.InstanceId==0&&n.Present&&!n.T.Flying&&geo.hasGeo(n.X,n.Y)&&!ZoneManager.Wet(n.X,n.Y,n.Z)).OrderBy(_=>rnd.Next()).ToArray();
            // The guards of the catacombs throw out whoever fights for neither side.
            t.W.Signs.OverrideTime=new DateTime(2024,1,1,18,0,0).AddDays(3);
            var a=new Seat(t,"Anna",85,herd[0]);a.World.setInvul(true);Pass(t,100,a);Check(t.W.Signs.Enroll(a.World.ObjectId,2,1),"one of Dawn");
            foreach(var m in herd.Take(70))
            {
                if(m.isDead()||!m.Present)continue;
                double angle=rnd.NextDouble()*Math.PI*2;var from=geo.getValidLocation(m.X,m.Y,m.Z,m.X+(int)(400*Math.Cos(angle)),m.Y+(int)(400*Math.Sin(angle)),m.Z,0);
                a.Walk(from);Pass(t,300,a);if(!m.Present||m.calculateDistance2D(a.World)>900)continue;tried++;double hp=m.getCurrentHp();
                a.Send(ClientPackets.ACTION,m.ObjectId,0,0,0,(byte)0);
                for(int i=0;i<40&&!m.isDead()&&m.getCurrentHp()>=hp;i++){if(i%8==0)a.Send(ClientPackets.ATTACK_REQUEST,m.ObjectId,a.Hero.X,a.Hero.Y,a.Hero.Z,(byte)0);Pass(t,250,a);}
                if(!m.isDead()&&m.getCurrentHp()>=hp)bad.Add($"{m.getId()} at {m.X},{m.Y},{m.Z} from {a.Hero.X},{a.Hero.Y},{a.Hero.Z}");
                a.World.onActionRequest();a.Game.Stop();
            }
            Console.WriteLine($"     {tried} attacked, {bad.Count} not reached {string.Join("; ",bad.Take(12))}");Check(tried>40&&bad.Count<=tried/12,string.Join("; ",bad.Take(12)));
        }));
        Add("RealTalk","townsfolk can be walked up to and talked to",()=>OnRealLand(()=>
        {
            var t=new TestWorld();var geo=GeoEngine.getInstance();var rnd=new Random(6);var bad=new List<string>();int tried=0;
            var folk=t.W.Objects.Values.OfType<Npc>().Where(n=>n.T.Kind is "Merchant" or "Warehouse" or "Teleporter" or "VillageMasterFighter" or "VillageMasterPriest" or "Trainer" or "Guard"&&n.InstanceId==0&&n.Present&&geo.hasGeo(n.X,n.Y)).OrderBy(_=>rnd.Next()).Take(70).ToArray();
            var a=new Seat(t,"Anna",85,folk[0]);
            foreach(var n in folk)
            {
                double angle=n.Heading/65536.0*Math.PI*2;var from=geo.getValidLocation(n.X,n.Y,n.Z,n.X+(int)(500*Math.Cos(angle)),n.Y+(int)(500*Math.Sin(angle)),n.Z,0);
                a.Walk(from);for(int i=0;i<4;i++)Pass(t,600,a);tried++;a.Packets.Clear();a.Send(ClientPackets.ACTION,n.ObjectId,0,0,0,(byte)0);a.Send(ClientPackets.ACTION,n.ObjectId,0,0,0,(byte)0);
                bool Talks()=>a.Packets.Any(x=>x[0]==(byte)ServerPackets.NPC_HTML_MESSAGE);for(int i=0;i<30&&!Talks();i++)Pass(t,250,a);
                if(!Talks())bad.Add($"{n.getId()} {n.T.Kind} at {n.X},{n.Y},{n.Z} from {a.Hero.X},{a.Hero.Y},{a.Hero.Z}");
            }
            Console.WriteLine($"     {tried} visited, {bad.Count} silent {string.Join("; ",bad.Take(12))}");Check(tried>50&&bad.Count<=tried/12,string.Join("; ",bad.Take(12)));
        }));
    }
}
