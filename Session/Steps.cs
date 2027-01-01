using HighFiveQuests;
using static Wire;
using W=HighFiveWorld;

/// <summary>
/// Where the character really is while the client shows it walking, and what it wants to do once it is close enough. The
/// server has it at the point the client shows, so that nobody strikes or is struck across the way still to go.
/// </summary>
internal sealed partial class Adventure
{
    /// <summary>Steps end at once. Only for test clients that cross half a continent.</summary>
    internal static bool Instant;
    sealed class Way(double x,double y,double z,Location to,long since)
    {
        internal double X=x,Y=y,Z=z;internal readonly Location To=to;internal long At=since;
        internal (int,int,int) Last=((int)x,(int)y,(int)z);
        /// <summary>The points still to go through after this one, on the way round something.</summary>
        internal Queue<Location> Next=[];
    }
    /// <param name="Where">Place of the goal, null once it is gone.</param>
    /// <param name="Reach">How close is close enough.</param>
    /// <param name="Near">The distance the client is told to keep.</param>
    /// <param name="Thing">Not a creature. The client only runs after creatures by itself; to anything else it must be given the way.</param>
    sealed record Pursuit(int Id,Func<Location?> Where,double Reach,int Near,Func<Hero,long,Task> Act,bool Thing=false){internal Location? Seen;internal long Again;}
    Way? way;
    Location[] W.IWorldSession.Route=>way==null?[]:[way.To,..way.Next];
    /// <summary>The client runs to an object. It goes on waiting for that until it is told to stop, even once it has arrived.</summary>
    bool toPawn;
    (int,int,int) spot;
    long settle;
    Pursuit? pursuit;
    long nextLook;
    sealed record Blow(Mob On,int Damage,bool Critical,long Due,int Weapon);
    readonly Queue<Blow> blows=[];
    long struck;
    readonly Dictionary<int,long> corpses=[];
    /// <summary>The shared world's view of those that still lie there, and the last one to fall.</summary>
    readonly Dictionary<int,FieldPrey> carcasses=[];
    int lastFallen;
    FieldPrey? Carcass(int id)
    {
        if(avatar==null||!corpses.ContainsKey(id)||carcasses.GetValueOrDefault(id) is not {} body)return null;
        body.Sync(avatar);return body.isDead()?body:null;
    }
    internal long CorpseLeft(Mob m)=>corpses.TryGetValue(m.Id,out long due)?due-scene.Now:0;
    internal void Vanish(Mob m){if(corpses.ContainsKey(m.Id))corpses[m.Id]=0;}
    void Forget(int id)
    {
        if(!carcasses.Remove(id,out var body))return;
        body.Present=false;if(avatar?.Target==body)avatar.Target=null;
    }

    /// <summary>How far one click may lead.</summary>
    public int WalkLimit=>Instant?StepLimit:9900;
    public int ClimbLimit=>Instant?500:3000;
    /// <summary>
    /// In the middle of a cast, or of a swing that has not hurt yet. Java keeps the next step or skill until that is over;
    /// carried out at once it would cut the animation short, and dropped it would look as if the click was lost.
    /// </summary>
    public bool Occupied(long now)=>!Dead&&(CastingNow||struck>now||avatar is {} a&&a.isAttackingNow()&&a.StrikesUntil>W.GameWorld.Now);
    /// <summary>
    /// The client tells where it shows the character. The server follows it while the two are close, above all in height,
    /// for it knows no ground of its own. Reports from before a teleport are far off, or come too early, and are left out.
    /// </summary>
    public Location? Sync(Hero h,int x,int y,int z,long now)
    {
        if(Instant||Dead||Rooted||Bound||avatar?.Watching!=null)return null;
        if(way==null&&spot!=(h.X,h.Y,h.Z)){spot=firm=(h.X,h.Y,h.Z);reported=h.Z;settle=now+1500;return null;}
        double off=double.Hypot((double)x-h.X,(double)y-h.Y);
        MoveLog.Note(h,x,y,z,off,way!=null);
        if(now>=settle&&off<=2000&&!Rescued(h,x,y,z))return null;
        // Somebody very fast gets farther between two reports.
        if(now<settle||off>Math.Max(600,Pace*1.5)||Math.Abs((long)z-h.Z)>1500)return null;
        if(avatar is {} seen&&W.DoorData.getInstance().Between(h.X,h.Y,h.Z,x,y,z,seen.InstanceId,false))return null;
        // Standing, a small difference is only the client coming to rest a little later.
        var to=way!=null||off>60?new Location(x,y,z):new Location(h.X,h.Y,z);
        if(way is {} w){w.X=x;w.Y=y;w.Z=z;w.At=now;w.Last=(x,y,z);}
        spot=(to.X,to.Y,to.Z);return spot==(h.X,h.Y,h.Z)?null:to;
    }
    /// <summary>The last place where the client was not falling, and the height it reported last.</summary>
    (int X,int Y,int Z) firm;int reported;
    const int ABYSS=2500;
    /// <summary>
    /// False for a character that has fallen through the map of the client, which goes on for ever: it is sent back to where it
    /// last stood on something. The deepest real drops are shorter. The sea reaches under the land, so being in water says nothing;
    /// a diver goes down slowly and counts as steady.
    /// </summary>
    bool Rescued(Hero h,int x,int y,int z)
    {
        bool steady=Math.Abs((long)z-reported)<150;reported=z;
        if(avatar==null||avatar.isFlying()||avatar.Vessel!=null||firm==default){firm=(x,y,z);return true;}
        if((long)firm.Z-z>ABYSS&&!steady)
        {
            var (a,b,c)=firm;Stop();avatar.teleToLocation(a,b,c);return false;
        }
        if(steady)firm=(x,y,z);
        return true;
    }
    double Pace
    {
        get
        {
            double pace=(avatar?.getMoveSpeed()??Sheet.Total("runSpd"))*(slowUntil!=0?.7:1);
            // The client applies the same haste to the 50 it swims at.
            if(avatar?.isInsideZone(W.ZoneId.WATER)==true)return 50*(Sheet.BarePace(avatar.Walking?"walkSpd":"runSpd") is >0 and var bare?pace/bare:1);
            return pace;
        }
    }
    public void Walk(Hero h,int x,int y,int z,long now){toPawn=false;way=new(h.X,h.Y,h.Z,new(x,y,z),now);nextLook=now+250;}
    /// <summary>Whether the ground decides where this character can go: not in the air or in deep water.</summary>
    bool Grounded=>avatar is {Vessel:null} a&&!a.isFlying()&&(!a.isInsideZone(W.ZoneId.WATER)||a.isInsideZone(W.ZoneId.CASTLE))&&W.GeoEngine.getInstance().Files>0;
    List<W.Location>? Plan(Hero h,int x,int y,int z)
        =>Grounded&&W.GeoEngine.getInstance().Finding?W.Route.Plan(h.X,h.Y,h.Z,x,y,z,avatar!.InstanceId,true,true)?.ConvertAll(p=>new W.Location(p.getX(),p.getY(),avatar.Settle(p.getX(),p.getY(),p.getZ()))):[new(x,y,z)];
    /// <summary>Walks where the player pointed, round what is in the way or as far as it goes.</summary>
    public void Click(Hero h,int x,int y,int z,long now)
    {
        // The click is on the ground, the place of a character is its middle.
        if(avatar is {} porter&&GearSheet.Burden(player.P)==4&&player.P.Bag.Weight>porter.getMaxLoad()){avatar.sendPacket(SystemMessageId.YOU_CANNOT_MOVE_YOU_ARE_TOO_ENCUMBERED);player.Outbox.Enqueue([31]);return;}
        int middle=z+(int)(avatar?.getCollisionHeight()??0);
        if(avatar!=null&&W.GeoEngine.getInstance().Blocked(x,y,z)||Plan(h,x,y,middle) is not {} path){Halt(h);player.Outbox.Enqueue([31]);return;}
        var first=path[0];int shown=first.getZ()-(middle-z);
        player.Outbox.Enqueue(Packet(47,h.Id,first.getX(),first.getY(),shown,h.X,h.Y,h.Z));
        Follow(h,path,now);Stepped(h,first.getX(),first.getY(),shown);
    }
    void Follow(Hero h,List<W.Location> path,long now)
    {
        Walk(h,path[0].getX(),path[0].getY(),path[0].getZ(),now);
        foreach(var at in path.Skip(1))way!.Next.Enqueue(new(at.getX(),at.getY(),at.getZ()));
    }
    /// <summary>The next stretch of the way, shown to everybody.</summary>
    void Turn(Hero h,Location to,Queue<Location> next,long now)
    {
        Walk(h,to.X,to.Y,to.Z,now);way!.Next=next;
        if(avatar!=null)avatar.Heading=W.LocationUtil.calculateHeadingFrom(h.X,h.Y,to.X,to.Y);
        var move=Packet(47,h.Id,to.X,to.Y,to.Z,h.X,h.Y,h.Z);player.Outbox.Enqueue(move);if(avatar!=null)shared!.Broadcast(avatar,move);
    }
    /// <summary>A step on known ground: it ends at walls, follows the height and may be a fall.</summary>
    Location Ground(Hero h,Location to)
    {
        if(!Grounded||!W.GeoEngine.getInstance().hasGeo(to.X,to.Y))return to;
        var at=W.GeoEngine.getInstance().getValidLocation(h.X,h.Y,h.Z,to.X,to.Y,to.Z,avatar!.InstanceId);
        if(h.Z-at.getZ()>100)Fall(h,h.Z-at.getZ());
        return new(at.getX(),at.getY(),avatar.Settle(at.getX(),at.getY(),at.getZ()));
    }
    void Fall(Hero h,int height)
    {
        int deep=height-((int?)player.P.Body?.Static.Element("baseSafeFall")??333);
        if(deep<=0||!W.GeneralConfig.ENABLE_FALLING_DAMAGE||avatar?.isInvul()==true)return;
        int hurt=(int)Sheet.Final("fall",(int)((long)deep*TopHp/1000));if(hurt<=0)return;
        hp=Math.Max(1,hp-hurt);
        player.Outbox.Enqueue(Health(h.Id,hp,TopHp));
        avatar?.sendPacket(new W.SystemMessage(SystemMessageId.YOU_RECEIVED_S1_FALLING_DAMAGE).addInt(hurt));
    }
    /// <summary>Goes on along the way. The new place, or null if the character has not moved.</summary>
    public Location? Advance(Hero h,long now)
    {
        if(way is not {} w)return null;
        // Moved by something else, a teleport for instance.
        if(w.Last!=(h.X,h.Y,h.Z)){way=null;return null;}
        if(Dead){way=null;return null;}
        if(Rooted||Bound){Halt(h);return null;}
        double dx=w.To.X-w.X,dy=w.To.Y-w.Y,left=double.Hypot(dx,dy),step=Pace*Math.Max(0,now-w.At)/1000;w.At=now;
        bool there=left<=step+.5;
        if(!there)
        {
            double x=w.X+dx*step/left,y=w.Y+dy*step/left,z=w.Z+(w.To.Z-w.Z)*step/left;
            if(avatar is {} a&&!a.isFlying()&&a.Vessel==null&&!a.isInsideZone(W.ZoneId.WATER))z=W.Land.Along(w.X,w.Y,w.Z,x,y,z,new(w.To.X,w.To.Y,w.To.Z),a.getCollisionHeight());
            (w.X,w.Y,w.Z)=(x,y,z);
        }
        var want=there?w.To:new Location((int)w.X,(int)w.Y,(int)w.Z);
        if(!there&&(want.X,want.Y,want.Z)==w.Last)return null;
        var at=Ground(h,want);var now3=(at.X,at.Y,at.Z);
        if((at.X,at.Y)!=(want.X,want.Y))StandStill(h with {X=at.X,Y=at.Y,Z=at.Z});
        else if(there)
        {
            way=null;spot=now3;
            if(w.Next.TryDequeue(out var turn))Turn(h with {X=at.X,Y=at.Y,Z=at.Z},turn,w.Next,now);
        }
        else{w.Z=at.Z;w.Last=now3;}
        return (h.X,h.Y,h.Z)==now3?null:at;
    }
    /// <summary>Whether it is time to look for what has come into view on the way.</summary>
    public bool LookDue(long now){if(way!=null&&now<nextLook)return false;nextLook=now+250;return true;}
    /// <summary>Stands still where it is, in the client as well.</summary>
    void Halt(Hero h)
    {
        if(way==null&&!toPawn)return;
        StandStill(h);
    }
    void StandStill(Hero h)
    {
        way=null;toPawn=false;spot=(h.X,h.Y,h.Z);var stand=Packet((int)ServerPackets.STOP_MOVE,h.Id,h.X,h.Y,h.Z,avatar?.Heading??0);
        player.Outbox.Enqueue(stand);if(avatar!=null)shared!.Broadcast(avatar,stand);
    }
    static double Off(Hero h,Location at)=>double.Hypot((double)h.X-at.X,(double)h.Y-at.Y);
    Func<Location?> Place(Mob m)=>()=>m.Hp>0&&nearby.GetValueOrDefault(m.Id)==m?new Location(m.X,m.Y,m.Z):null;
    Func<Location?> Place(W.WorldObject o,bool corpse=false)=>()=>avatar!=null&&o.Present&&o.InstanceId==avatar.InstanceId&&(corpse||(o as W.Creature)?.isDead()!=true)?new Location(o.X,o.Y,o.Z):null;
    /// <summary>How close the character goes to strike something of this size.</summary>
    double Arm(double radius)=>W.Shots.Reach(player.P)+radius+20;
    /// <summary>Runs to something out of reach and then acts on it. False if it cannot get there.</summary>
    bool Pursue(Hero h,Pursuit p,long now)
    {
        Stop();
        if(Rooted||Bound||p.Where() is not {} at||Off(h,at)>StepLimit||Math.Abs((long)at.Z-h.Z)>500||Pace<=0)return false;
        pursuit=p;if(Run(h,p,at,now))return true;
        pursuit=null;return false;
    }
    bool Run(Hero h,Pursuit p,Location at,long now)
    {
        // The goal may hang above the ground or lie in it. The height the client reports is right, so small differences are left alone.
        double far=Off(h,at),keep=Math.Min(far,Math.Max(0,p.Reach-15));
        p.Seen=at;p.Again=now+500;
        if(avatar!=null)avatar.Heading=W.LocationUtil.calculateHeadingFrom(h.X,h.Y,at.X,at.Y);
        int x=at.X+(int)((h.X-at.X)*keep/Math.Max(1,far)),y=at.Y+(int)((h.Y-at.Y)*keep/Math.Max(1,far)),z=Math.Abs(at.Z-h.Z)<=180?h.Z:at.Z;
        if(Plan(h,x,y,z) is not {} path)return false;
        if(path.Count>1||(path[0].getX(),path[0].getY())!=(x,y))
        {
            // Not straight to it: the client is led from corner to corner.
            Follow(h,path,now);Turn(h,way!.To,way.Next,now);return true;
        }
        if(p.Thing){Turn(h,new(x,y,z),new(),now);toPawn=true;return true;}
        var run=Packet((int)ServerPackets.MOVE_TO_PAWN,h.Id,p.Id,p.Near,h.X,h.Y,h.Z,at.X,at.Y,at.Z);
        player.Outbox.Enqueue(run);if(avatar!=null)shared!.Broadcast(avatar,run);
        Walk(h,x,y,z,now);toPawn=true;return true;
    }
    /// <summary>Looks whether the goal has come into reach, or has moved on.</summary>
    async Task Chase(Hero h,long now)
    {
        if(pursuit is not {} p)return;
        if(Dead||Rooted||Bound||p.Where() is not {} at||Off(h,at)>StepLimit){pursuit=null;Halt(h);return;}
        if(Off(h,at)<=p.Reach){pursuit=null;Halt(h);Bind(h,now);await p.Act(h,now);return;}
        if(now>=p.Again&&(way==null||Off(h with {X=p.Seen!.X,Y=p.Seen.Y},at)>40)&&!Run(h,p,at,now)){pursuit=null;Halt(h);player.Outbox.Enqueue([31]);}
    }
    /// <summary>The same request once more, now that the goal is in reach.</summary>
    Func<Hero,long,Task> Repeat(ClientPackets op,int id,int force=0)=>(h,now)=>
    {
        var body=new MemoryStream();var w=new BinaryWriter(body);w.Write(id);w.Write(force);w.Write(new byte[9]);body.Position=0;
        return Handle(h,op,new BinaryReader(body),now);
    };
    /// <summary>A blow hurts when the weapon arrives, not when the arm is raised.</summary>
    async Task Land(Hero h,long now)
    {
        while(blows.TryPeek(out var b)&&now>=b.Due)
        {
            blows.Dequeue();if(Dead||b.On.Hp<=0||nearby.GetValueOrDefault(b.On.Id)!=b.On)continue;
            await Meet(h,b.On,now,b.Damage,b.Critical,b.Weapon);
        }
    }
    const int ASTRAY=-1;
    /// <summary>An ordinary blow reaches a field monster, with all that such a blow brings about.</summary>
    async Task Meet(Hero h,Mob m,long now,int damage,bool critical,int weapon)
    {
        var prey=AsPrey(m);
        if(damage==ASTRAY){Provoke(m,false,0);if(prey!=null&&avatar!=null)prey.Effects.OnAvoided(avatar);await FlushScene();return;}
        await Harm(h,m,now,damage,null,false,0,weapon);
        if(prey==null||avatar==null||damage<=0)return;
        if(m.Hp>0)avatar.Effects.OnDamageDealt(prey,damage,critical);
        W.Combat.Aftermath(avatar,prey,damage);
    }
    async Task Bury(long now){foreach(var (id,due) in corpses.ToArray())if(now>=due){corpses.Remove(id);Forget(id);await send(Packet(8,id,0));}}
    /// <summary>Shows a monster, whose corpse may still be lying there.</summary>
    async Task Appear(Mob m){if(corpses.Remove(m.Id)){Forget(m.Id);await send(Packet(8,m.Id,0));}if(avatar?.Arriving!=true)await send(m.Info());}
}
/// <summary>Differences between the place the client shows and the one the server knows, written to HF_MOVE_LOG ("1" for move-log.txt).</summary>
internal static class MoveLog
{
    static readonly object gate=new();
    static readonly string? file=Environment.GetEnvironmentVariable("HF_MOVE_LOG") switch{null or "" or "0"=>null,"1"=>Path.GetFullPath("move-log.txt"),var path=>Path.GetFullPath(path)};
    internal static void Note(Hero h,int x,int y,int z,double off,bool walking)
    {
        if(file==null)return;
        try{lock(gate)File.AppendAllText(file,$"{DateTime.Now:HH:mm:ss.fff} char={h.Id} {(walking?"walks":"stands")} client={x},{y},{z} server={h.X},{h.Y},{h.Z} off={off:F0} height={z-h.Z}{Environment.NewLine}");}
        catch(IOException e){Console.Error.WriteLine($"Move log: {e.Message}");}
    }
}
