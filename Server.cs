using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using static Wire;
using static WorldPackets;

internal sealed class Server(Realm realm,int loginPort=2106,int gamePort=7777)
{
    readonly HighFiveQuests.PartyLobby parties=new();
    readonly TcpListener login=new(IPAddress.Loopback,loginPort);
    readonly TcpListener game=new(IPAddress.Loopback,gamePort);
    /// <summary>The world ticks every 250 ms. Skills are launched on the beats between, or the client would see them too late.</summary>
    const int BeatLength=50,BeatsPerTick=5;
    public int LoginPort=>((IPEndPoint)login.LocalEndpoint).Port;
    public int GamePort=>((IPEndPoint)game.LocalEndpoint).Port;
    public async Task Run(CancellationToken ct)
    {
        // The shared world is complete before anyone can connect, and keeps running when nobody is.
        var shared=realm.OpenWorld();
        // A member of the staff may end the server, too. The start script reads the exit code: 2 asks for another start.
        using var ending=CancellationTokenSource.CreateLinkedTokenSource(ct);
        shared.Stop=code=>{Environment.ExitCode=code;_=Task.Run(async()=>{await Task.Delay(1000);ending.Cancel();});};
        ct=ending.Token;
        try
        {
            login.Start(); game.Start();
            Console.WriteLine($"High Five 127.0.0.1  Login {LoginPort}  Game {GamePort}");
            await Task.WhenAll(Listen(login,Login,ct),Listen(game,Game,ct),Pulse(shared,ct));
        }
        finally
        {
            login.Stop(); game.Stop();
            lock(realm.gate)shared.Close();
            realm.SaveWorld();
        }
    }
    async Task Pulse(HighFiveWorld.GameWorld shared,CancellationToken ct)
    {
        using var beat=new PeriodicTimer(TimeSpan.FromMilliseconds(BeatLength));
        try
        {
            for(int n=1;await beat.WaitForNextTickAsync(ct);n++)
                try{lock(realm.gate)if(n%BeatsPerTick==0)shared.Tick(Environment.TickCount64);else shared.Due(Environment.TickCount64);}
                catch(Exception e){Console.Error.WriteLine($"Shared world tick failed ({e.GetType().Name}: {e.Message})");}
        }
        catch(OperationCanceledException) when(ct.IsCancellationRequested){}
    }
    static async Task Listen(TcpListener listener,Func<Stream,CancellationToken,Task> handle,CancellationToken ct)
    {
        var tasks=new List<Task>();
        try
        {
            while(!ct.IsCancellationRequested)
            {
                var client=await listener.AcceptTcpClientAsync(ct);
                tasks.RemoveAll(t=>t.IsCompleted);
                if(tasks.Count>=32){client.Dispose();continue;}
                tasks.Add(Task.Run(async ()=>
                {
                    using(client)
                    try
                    {
                        client.NoDelay=true;
                        await handle(client.GetStream(),ct);
                    }
                    catch(Exception e) when(e is OperationCanceledException or EndOfStreamException or IOException){}
                    catch(Exception e){Console.Error.WriteLine($"Connection closed ({e.GetType().Name})");}
                }));
            }
        }
        catch(OperationCanceledException) when(ct.IsCancellationRequested){}
        finally {await Task.WhenAll(tasks);}
    }
    async Task Login(Stream s,CancellationToken stop)
    {
        using var deadline=CancellationTokenSource.CreateLinkedTokenSource(stop);
        deadline.CancelAfter(TimeSpan.FromSeconds(120));
        var ct=deadline.Token;
        var codec=new LoginCodec();
        int session=RandomId();
        Task Reply(byte[] body)=>s.Send(LoginCodec.Encode(body,codec.Key),ct);
        async Task<byte[]> Read()=>LoginCodec.Decode(await s.Receive(ct),codec.Key);
        await s.Send(codec.Init(session),ct);
        var guard=await Read();
        if(guard.Length<21||guard[0]!=7||BitConverter.ToInt32(guard,1)!=session){await Reply([1,6]);return;}
        await Reply(Packet(11,session,new int[4]));
        var (name,password)=codec.Credentials(await Read());
        name=name.ToLowerInvariant();
        if(!realm.Verify(name,password)){await Reply([1,2]);return;}
        int a=RandomId(),b=RandomId();
        await Reply(Packet(3,a,b,0,0,1002,new int[7]));
        while(true)
        {
            var msg=await Read();
            if(msg.Length<13||BitConverter.ToInt32(msg,1)!=a||BitConverter.ToInt32(msg,5)!=b)
            {await Reply([1,6]);return;}
            if(msg[0]==5)
            {
                await Reply(Packet(4,(byte)1,(byte)1,(byte)1,IPAddress.Loopback.GetAddressBytes(),
                    GamePort,false,true,(short)0,(short)32,true,1,false,(short)0,
                    (byte)1,(byte)1,(byte)realm.Heroes(name).Length,false));
                continue;
            }
            if(msg[0]!=2||msg[9]!=1){await Reply([6,1]);return;}
            var ticket=new Ticket(a,b,RandomId(),RandomId(),DateTime.UtcNow.AddSeconds(90));
            if(!realm.Issue(name,ticket)){await Reply([1,7]);return;}
            await Reply(Packet(7,ticket.Play1,ticket.Play2));
            return;
        }
    }
    async Task Game(Stream s,CancellationToken stop)
    {
        using var timeout=CancellationTokenSource.CreateLinkedTokenSource(stop);
        timeout.CancelAfter(TimeSpan.FromSeconds(60));
        var ct=timeout.Token;
        Task Send(byte[] payload)=>s.Send(payload,ct);
        var first=await s.Receive(ct);
        if(first.Length<5||first[0]!=14)return;
        int revision=BitConverter.ToInt32(first,1);
        bool accepted=revision is 267 or 268 or 271 or 273;
        await Send(Packet(46,accepted,RandomNumberGenerator.GetBytes(8),0,1,true,0));
        if(!accepted)return;
        using var auth=new BinaryReader(new MemoryStream(await s.Receive(ct)));
        if(auth.ReadByte()!=43)return;
        string name=auth.Text(64).ToLowerInvariant();
        int p2=auth.ReadInt32(),p1=auth.ReadInt32(),l1=auth.ReadInt32(),l2=auth.ReadInt32();
        if(!realm.Claim(name,p2,p1,l1,l2)){await Send(Packet(10,1));return;}
        Hero? hero=null;
        Adventure? world=null;
        // Script mutations and party transfers share the realm save lock.
        // Buffer all network writes until after releasing it.
        Task QueuePacket(byte[] packet){world!.Actor.Outbox.Enqueue(packet);return Task.CompletedTask;}
        void Follow(Adventure w)
        {
            if(w.TakeSlide() is {} slide)
            {
                hero=hero! with {X=slide.X,Y=slide.Y,Z=slide.Z};
                w.Refresh(hero).GetAwaiter().GetResult();
            }
            if(w.TakeDestination() is not {} dest)return;
            w.Stop();
            hero=hero! with {X=dest.X,Y=dest.Y,Z=dest.Z};
            realm.SavePosition(name,hero);
            w.Actor.Outbox.Enqueue(Packets.TeleportToLocation(hero.Id,hero.X,hero.Y,hero.Z,dest.Heading));
            w.Refresh(hero).GetAwaiter().GetResult();
        }
        async Task<bool> Dispatch(Func<Adventure,Task> action,ClientPackets? opcode=null,BinaryReader? reader=null)
        {
            bool handled=true;
            byte[][] packets;
            lock(realm.gate)
            {
                var w=world!;
                // Shared scripts may have moved the character since its last turn.
                Follow(w);
                if(w.Advance(hero!,Environment.TickCount64) is {} at)
                {
                    hero=hero! with {X=at.X,Y=at.Y,Z=at.Z};
                    if(w.LookDue(Environment.TickCount64))w.Refresh(hero).GetAwaiter().GetResult();
                }
                if(opcode.HasValue)
                {
                    if(realm.Clans.Handle(w.Actor,opcode.Value,reader!,Environment.TickCount64))realm.SavePosition(name,hero!);
                    else if(!parties.Handle(w.Actor,opcode.Value,reader!,Environment.TickCount64))
                        handled=w.Handle(hero!,opcode.Value,reader!,Environment.TickCount64).GetAwaiter().GetResult();
                }
                else action(w).GetAwaiter().GetResult();
                Follow(w);
                w.Snapshot(hero!);
                packets=w.Actor.Outbox.ToArray();w.Actor.Outbox.Clear();
            }
            await s.SendAll(packets,ct);
            foreach(var packet in packets)SkillLog.Sent(hero!.Id,packet);
            // Shown the door by the staff: the character is saved on the way out.
            if(world!.Avatar?.Kicked==true)throw new EndOfStreamException();
            return handled;
        }
        void Leave()
        {
            lock(realm.gate)
            {
                if(world!=null)
                {
                    world.LeaveWorld();
                    // Leaving a dungeon or battlefield may send the character elsewhere at the last moment.
                    if(world.TakeDestination() is {} dest&&hero!=null)hero=hero with {X=dest.X,Y=dest.Y,Z=dest.Z};
                    parties.Disconnect(world.Actor);realm.Clans.Disconnect(world.Actor);}
                world=null;
            }
        }
        try
        {
            var state=State.AUTHENTICATED;
            Task Characters(){realm.Bury(name);return Send(List(name,p1,realm.Heroes(name)));}
            await Characters();
            using var timer=new PeriodicTimer(TimeSpan.FromMilliseconds(BeatLength));int beats=0;
            Task<bool> tick=timer.WaitForNextTickAsync(ct).AsTask();
            Task<byte[]>? read=null;
            // The step or skill asked for in the middle of a swing or cast; the last one counts.
            byte[]? later=null;
            // What the client says about its own place comes with several requests.
            void Sync(byte[] body,int from)
            {
                if(body.Length<from+12)return;
                int I(int n)=>BitConverter.ToInt32(body,from+n*4);
                lock(realm.gate)if(world!.Sync(hero!,I(0),I(1),I(2),Environment.TickCount64) is {} at)hero=hero! with {X=at.X,Y=at.Y,Z=at.Z};
            }
            while(true)
            {
                timeout.CancelAfter(TimeSpan.FromMinutes(15));
                read??=s.Receive(ct);byte[]? bytes=null;
                while(world!=null && await Task.WhenAny(read,tick)==tick)
                {
                    if(!await tick)return;
                    tick=timer.WaitForNextTickAsync(ct).AsTask();
                    bool full=++beats%BeatsPerTick==0;
                    await Dispatch(w=>full?w.Tick(hero!,Environment.TickCount64):w.Beat(hero!,Environment.TickCount64));
                    if(later!=null&&!world.Occupied(Environment.TickCount64)){bytes=later;later=null;break;}
                }
                if(bytes==null){bytes=await read;read=null;}
                using var r=new BinaryReader(new MemoryStream(bytes));
                var op=(ClientPackets)r.ReadByte();
                if(op==ClientPackets.LOGOUT){await Send([132]);return;}
                if(!Network.CanDispatch(bytes,state)){await Send([31]);continue;}
                if(world!=null&&hero!=null&&op is ClientPackets.MOVE_TO_LOCATION or ClientPackets.REQUEST_MAGIC_SKILL_USE or ClientPackets.ACTION or ClientPackets.ATTACK or ClientPackets.ATTACK_REQUEST or ClientPackets.REQUEST_TARGET_CANCELD)
                {
                    later=null;
                    if(op is ClientPackets.MOVE_TO_LOCATION or ClientPackets.REQUEST_MAGIC_SKILL_USE&&world!.Occupied(Environment.TickCount64)){later=bytes;await Send([31]);continue;}
                    if(op==ClientPackets.MOVE_TO_LOCATION)Sync(bytes,13);
                    else if(op is ClientPackets.ACTION or ClientPackets.ATTACK or ClientPackets.ATTACK_REQUEST)Sync(bytes,5);
                }
                if(world!=null && hero!=null && await Dispatch(_=>Task.CompletedTask,op,r))
                {
                    continue;
                }
                switch(op)
                {
                    case ClientPackets.EX_PACKET:
                        var extension=(ExClientPackets)r.ReadUInt16();switch(extension)
                        {
                            case ExClientPackets.REQUEST_PLEDGE_SET_ACADEMY_MASTER when world!=null:
                                await Dispatch(w=>{if(realm.Clans.Sponsor(w.Actor,r.ReadInt32(),r.Text(32),r.Text(32)))realm.SavePosition(name,hero!);else w.Actor.Post([31]);return Task.CompletedTask;});break;
                            case ExClientPackets.REQUEST_EX_ASK_JOIN_MPCC or ExClientPackets.REQUEST_EX_ACCEPT_JOIN_MPCC or ExClientPackets.REQUEST_EX_OUST_FROM_MPCC when world!=null:
                                await Dispatch(w=>{parties.ChannelRequest(w.Actor,extension,r,Environment.TickCount64);return Task.CompletedTask;});break;
                            case ExClientPackets.REQUEST_EX_2ND_PASSWORD_CHECK:
                                // This local realm has no secondary-password feature.
                                await Send(Extended(ServerPackets.EX_2ND_PASSWORD_CHECK,2,0));break;
                            // Without the feature nothing is asked for, so nothing is answered either.
                            case ExClientPackets.REQUEST_EX_2ND_PASSWORD_VERIFY or ExClientPackets.REQUEST_EX_2ND_PASSWORD_REQ:break;
                            case ExClientPackets.REQUEST_GOTO_LOBBY when world==null:await Characters();break;
                            case ExClientPackets.REQUEST_KEY_MAPPING when hero!=null:
                                byte[] mapping=hero.Mapping??[];
                                await Send(Extended(ServerPackets.EX_UI_SETTING,mapping.Length,mapping));break;
                            case ExClientPackets.REQUEST_SAVE_KEY_MAPPING when hero!=null:
                                int size=r.ReadInt32();
                                if(size<0||size>8192||size!=bytes.Length-7)throw new InvalidDataException();
                                hero=hero with {Mapping=r.ReadBytes(size)};break;
                            default:
                                if(world==null)await Send([31]);
                                else await Dispatch(w=>{if(!w.Extension(hero!,extension,r))w.Actor.Outbox.Enqueue([31]);return Task.CompletedTask;});
                                break;
                        }
                        break;
                    case ClientPackets.NEW_CHARACTER:
                        await Send(Choices());break;
                    case ClientPackets.CHARACTER_CREATE:
                        int error=realm.Create(name,r);
                        if(error>=0){await Send(Packet(16,error));break;}
                        await Send(Packet(15,1));await Characters();break;
                    case ClientPackets.CHARACTER_DELETE:
                        int reason=realm.Doom(name,r.ReadInt32());
                        await Send(reason<0?Packets.CharDeleteSuccess():Packets.CharDeleteFail(reason));await Characters();break;
                    case ClientPackets.CHARACTER_RESTORE:
                        realm.Spare(name,r.ReadInt32());await Characters();break;
                    case ClientPackets.CHARACTER_SELECT:
                        if(bytes.Length<19)throw new InvalidDataException();
                        int slot=r.ReadInt32();
                        var heroes=realm.Heroes(name);
                        if((uint)slot>=heroes.Length||heroes[slot].DeleteAt!=0){await Send([31]);break;}
                        if(HighFiveWorld.Penalties.Barred(name,heroes[slot].Id)){await Send(Packets.LeaveWorld());return;}
                        hero=heroes[slot];
                        state=State.ENTERING;
                        await Send(Packet(115,(short)256));
                        await Send(Selected(hero,p1));break;
                    case ClientPackets.ENTER_WORLD when hero!=null:
                        if(bytes.Length<105)throw new InvalidDataException();
                        state=State.IN_GAME;
                        world=new Adventure(hero,QueuePacket,()=>realm.SavePosition(name,hero!),realm.Globals);
                        lock(realm.gate){parties.Register(world.Actor);realm.Clans.Enter(world.Actor,hero!);world.ConnectSigns(realm.Signs,realm.Seed,realm.Globals);}
                        foreach(var payload in Enter(hero))await Send(payload);
                        await Dispatch(w=>{if(realm.World!=null)w.JoinWorld(realm.World,hero);return w.Refresh(hero);});
                        Console.WriteLine($"EnterWorld {hero.Name} protocol {revision}");
                        break;
                    case ClientPackets.REQUEST_RESTART when hero!=null:
                        Leave();realm.SavePosition(name,hero);hero=null;later=null;
                        state=State.AUTHENTICATED;
                        await Send(Packet(113,1));await Characters();break;
                    case ClientPackets.REQUEST_ITEM_LIST when hero!=null:await Send(Items(hero));break;
                    case ClientPackets.REQUEST_SKILL_LIST when hero!=null:await Send(Skills(hero));break;
                    case ClientPackets.MOVE_TO_LOCATION when hero!=null:
                        if(world==null||world.Dead||world.Rooted||world.Bound){await Send([31]);break;}
                        int x=r.ReadInt32(),y=r.ReadInt32(),z=r.ReadInt32();
                        if(world.Avatar is {Leaps:>0} staff){await Dispatch(w=>{if(staff.Leaps==1)staff.Leaps=0;staff.teleToLocation(x,y,z);return Task.CompletedTask;});break;}
                        world.Stop();
                        if(bytes.Length<29||Math.Abs((long)x-hero.X)>world.WalkLimit||
                            Math.Abs((long)y-hero.Y)>world.WalkLimit||Math.Abs((long)z-hero.Z)>world.ClimbLimit)
                        {await Send([31]);break;}
                        world.Face(x-hero.X,y-hero.Y);
                        var origin=hero;
                        await Send(Packet(47,hero.Id,x,y,z,hero.X,hero.Y,hero.Z));
                        // The click is on the ground, the place of a character is its middle.
                        if(!Adventure.Instant){await Dispatch(w=>{w.Walk(hero,x,y,z+(int)(w.Avatar?.getCollisionHeight()??0),Environment.TickCount64);w.Stepped(origin,x,y,z);return Task.CompletedTask;});break;}
                        hero=hero with {X=x,Y=y,Z=z};await Dispatch(w=>{w.Stepped(origin,x,y,z);return w.Refresh(hero);});break;
                    case ClientPackets.VALIDATE_POSITION when world!=null&&hero!=null:Sync(bytes,1);break;
                    case ClientPackets.VALIDATE_POSITION:
                    case ClientPackets.NET_PING:break;
                    default:await Send([31]);break;
                }
            }
        }
        finally
        {
            try {Leave();if(hero!=null)realm.SavePosition(name,hero);}
            finally {realm.Release(name);}
        }
    }
}
