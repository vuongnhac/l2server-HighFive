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
    }
    /// <param name="Where">Place of the goal, null once it is gone.</param>
    /// <param name="Reach">How close is close enough.</param>
    /// <param name="Near">The distance the client is told to keep.</param>
    sealed record Pursuit(int Id,Func<Location?> Where,double Reach,int Near,Func<Hero,long,Task> Act){internal Location? Seen;internal long Again;}
    Way? way;
    /// <summary>The client runs to an object. It goes on waiting for that until it is told to stop, even once it has arrived.</summary>
    bool toPawn;
    (int,int,int) spot;
    long settle;
    Pursuit? pursuit;
    long nextLook;
    sealed record Blow(Mob On,int Damage,bool Critical,long Due,int Weapon);
    Blow? blow;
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
    public bool Occupied(long now)=>!Dead&&(CastingNow||blow!=null||avatar is {} a&&a.isAttackingNow()&&a.AttackEnds-W.GameWorld.Now>250000/Math.Max(1,a.getPAtkSpd()));
    /// <summary>
    /// The client tells where it shows the character. The server follows it while the two are close, above all in height,
    /// for it knows no ground of its own. Reports from before a teleport are far off, or come too early, and are left out.
    /// </summary>
    public Location? Sync(Hero h,int x,int y,int z,long now)
    {
        if(Instant||Dead||Rooted||Bound||avatar?.Watching!=null)return null;
        if(way==null&&spot!=(h.X,h.Y,h.Z)){spot=(h.X,h.Y,h.Z);settle=now+1500;return null;}
        double off=double.Hypot((double)x-h.X,(double)y-h.Y);
        MoveLog.Note(h,x,y,z,off,way!=null);
        if(now<settle||off>600||Math.Abs((long)z-h.Z)>1500)return null;
        // Standing, a small difference is only the client coming to rest a little later.
        var to=way!=null||off>60?new Location(x,y,z):new Location(h.X,h.Y,z);
        if(way is {} w){w.X=x;w.Y=y;w.Z=z;w.At=now;w.Last=(x,y,z);}
        spot=(to.X,to.Y,to.Z);return spot==(h.X,h.Y,h.Z)?null:to;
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
    /// <summary>Goes on along the way. The new place, or null if the character has not moved.</summary>
    public Location? Advance(Hero h,long now)
    {
        if(way is not {} w)return null;
        // Moved by something else, a teleport for instance.
        if(w.Last!=(h.X,h.Y,h.Z)){way=null;return null;}
        if(Dead){way=null;return null;}
        if(Rooted||Bound){Halt(h);return null;}
        double dx=w.To.X-w.X,dy=w.To.Y-w.Y,left=double.Hypot(dx,dy),step=Pace*Math.Max(0,now-w.At)/1000;w.At=now;
        if(left<=step+.5){way=null;spot=(w.To.X,w.To.Y,w.To.Z);return (h.X,h.Y,h.Z)==(w.To.X,w.To.Y,w.To.Z)?null:w.To;}
        w.X+=dx*step/left;w.Y+=dy*step/left;w.Z+=(w.To.Z-w.Z)*step/left;
        var at=((int)w.X,(int)w.Y,(int)w.Z);if(at==w.Last)return null;
        w.Last=at;return new(at.Item1,at.Item2,at.Item3);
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
        pursuit=p;Run(h,p,at,now);return true;
    }
    void Run(Hero h,Pursuit p,Location at,long now)
    {
        // The goal may hang above the ground or lie in it. The height the client reports is right, so small differences are left alone.
        double far=Off(h,at),keep=Math.Min(far,Math.Max(0,p.Reach-15));
        p.Seen=at;p.Again=now+500;
        if(avatar!=null)avatar.Heading=W.LocationUtil.calculateHeadingFrom(h.X,h.Y,at.X,at.Y);
        var run=Packet((int)ServerPackets.MOVE_TO_PAWN,h.Id,p.Id,p.Near,h.X,h.Y,h.Z,at.X,at.Y,at.Z);
        player.Outbox.Enqueue(run);if(avatar!=null)shared!.Broadcast(avatar,run);
        Walk(h,at.X+(int)((h.X-at.X)*keep/Math.Max(1,far)),at.Y+(int)((h.Y-at.Y)*keep/Math.Max(1,far)),Math.Abs(at.Z-h.Z)<=180?h.Z:at.Z,now);toPawn=true;
    }
    /// <summary>Looks whether the goal has come into reach, or has moved on.</summary>
    async Task Chase(Hero h,long now)
    {
        if(pursuit is not {} p)return;
        if(Dead||Rooted||Bound||p.Where() is not {} at||Off(h,at)>StepLimit){pursuit=null;Halt(h);return;}
        if(Off(h,at)<=p.Reach){pursuit=null;Halt(h);Bind(h,now);await p.Act(h,now);return;}
        if(now>=p.Again&&(way==null||Off(h with {X=p.Seen!.X,Y=p.Seen.Y},at)>40))Run(h,p,at,now);
    }
    /// <summary>The same request once more, now that the goal is in reach.</summary>
    Func<Hero,long,Task> Repeat(ClientPackets op,int id,int force=0)=>(h,now)=>
    {
        var body=new MemoryStream();var w=new BinaryWriter(body);w.Write(id);w.Write(force);w.Write(new byte[9]);body.Position=0;
        return Handle(h,op,new BinaryReader(body),now);
    };
    /// <summary>A blow hurts in the middle of the swing, as in Java.</summary>
    async Task Land(Hero h,long now)
    {
        if(blow is not {} b||now<b.Due)return;
        blow=null;if(Dead||b.On.Hp<=0||nearby.GetValueOrDefault(b.On.Id)!=b.On)return;
        await Meet(h,b.On,now,b.Damage,b.Critical,b.Weapon);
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
    async Task Appear(Mob m){if(corpses.Remove(m.Id)){Forget(m.Id);await send(Packet(8,m.Id,0));}await send(m.Info());}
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
