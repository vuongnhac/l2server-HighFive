using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using static Wire;
using static WorldPackets;

internal sealed class Server(Realm realm,int loginPort=2106,int gamePort=7777)
{
    /// <summary>Characters whose player has gone.</summary>
    readonly Stayers stayers=new(realm);
    HighFiveQuests.PartyLobby parties=>stayers.Parties;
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
        lock(realm.gate)stayers.Restore();
        // A member of the staff may end the server, too. The start script reads the exit code: 2 asks for another start.
        using var ending=CancellationTokenSource.CreateLinkedTokenSource(ct);
        shared.Stop=code=>{Environment.ExitCode=code;_=Task.Run(async()=>{await Task.Delay(1000);ending.Cancel();});};
        ct=ending.Token;
        try
        {
            login.Start(); game.Start();
            Console.WriteLine($"High Five 127.0.0.1  Login {LoginPort}  Game {GamePort}");
            await Task.WhenAll(Listen(login,Login,()=>HighFiveWorld.Reception.USUAL,ct),Listen(game,Game,()=>Math.Max(HighFiveWorld.Reception.USUAL,shared.Reception.MaxPlayers),ct),Pulse(shared,ct));
        }
        finally
        {
            login.Stop(); game.Stop();
            lock(realm.gate){stayers.Close();shared.Close();}
            realm.SaveWorld();
        }
    }
    async Task Pulse(HighFiveWorld.GameWorld shared,CancellationToken ct)
    {
        using var beat=new PeriodicTimer(TimeSpan.FromMilliseconds(BeatLength));
        try
        {
            for(int n=1;await beat.WaitForNextTickAsync(ct);n++)
                try{lock(realm.gate){if(n%BeatsPerTick==0)shared.Tick(Environment.TickCount64);else shared.Due(Environment.TickCount64);stayers.Beat(n,BeatsPerTick);}}
                catch(Exception e){Console.Error.WriteLine($"Shared world tick failed ({e.GetType().Name}: {e.Message})");}
        }
        catch(OperationCanceledException) when(ct.IsCancellationRequested){}
    }
    static async Task Listen(TcpListener listener,Func<Stream,CancellationToken,Task> handle,Func<int> most,CancellationToken ct)
    {
        var tasks=new List<Task>();
        try
        {
            while(!ct.IsCancellationRequested)
            {
                var client=await listener.AcceptTcpClientAsync(ct);
                tasks.RemoveAll(t=>t.IsCompleted);
                if(tasks.Count>=most()){client.Dispose();continue;}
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
                var here=realm.World!.Reception;int rank=realm.RankOf(name);
                await Reply(Packet(4,(byte)1,(byte)1,(byte)1,IPAddress.Loopback.GetAddressBytes(),
                    GamePort,(byte)here.Age,true,(short)realm.Playing,(short)Math.Min(here.MaxPlayers,short.MaxValue),(byte)here.Status(rank),here.Kind,HighFiveWorld.ServerConfig.SERVER_LIST_BRACKET,(short)0,
                    (byte)1,(byte)1,(byte)realm.Heroes(name).Length,false));
                continue;
            }
            if(msg[0]!=2||msg[9]!=1){await Reply([6,1]);return;}
            // Too many players, or none wanted besides the staff.
            if(!realm.World!.Reception.Admits(realm.RankOf(name),realm.Playing)){await Reply([6,15]);return;}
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
        Task Send(byte[] payload){HighFiveWorld.PacketTrace.Sent(payload);return s.Send(payload,ct);}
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
        var me=new Playing(realm,parties,name);bool kept=false;
        // Script mutations and party transfers share the realm save lock.
        // Buffer all network writes until after releasing it.
        Task QueuePacket(byte[] packet){me.World!.Actor.Outbox.Enqueue(packet);return Task.CompletedTask;}
        async Task<bool> Dispatch(Func<Adventure,Task> action,ClientPackets? opcode=null,BinaryReader? reader=null)
        {
            bool handled=true;
            byte[][] packets;
            lock(realm.gate)
            {
                var w=me.World!;
                // Shared scripts may have moved the character since its last turn.
                me.Follow();me.Advance();
                if(opcode.HasValue)
                {
                    if(realm.Clans.Handle(w.Actor,opcode.Value,reader!,Environment.TickCount64))realm.SavePosition(name,me.Hero!);
                    else if(!parties.Handle(w.Actor,opcode.Value,reader!,Environment.TickCount64))
                        handled=w.Handle(me.Hero!,opcode.Value,reader!,Environment.TickCount64).GetAwaiter().GetResult();
                }
                else action(w).GetAwaiter().GetResult();
                me.Follow();
                w.Snapshot(me.Hero!);
                packets=w.Actor.Outbox.ToArray();w.Actor.Outbox.Clear();
            }
            await s.SendAll(packets,ct);
            if(HighFiveWorld.PacketTrace.On)foreach(var packet in packets)HighFiveWorld.PacketTrace.Sent(packet);
            foreach(var packet in packets)SkillLog.Sent(me.Hero!.Id,packet);
            // The player leaves, but not the character.
            if(me.World!.Avatar?.Quits==true){await Send(Remain()?Packets.ServerClose():Packets.LeaveWorld());throw new EndOfStreamException();}
            // Shown the door by the staff: the character is saved on the way out.
            if(me.World!.Avatar?.Kicked==true)throw new EndOfStreamException();
            return handled;
        }
        void Leave(){lock(realm.gate)me.Leave();}
        // Hands the character over to those who play without a client, if it has a reason to stay.
        bool Remain()
        {
            lock(realm.gate)
            {
                if(kept||me.World?.Avatar is not {} p||!p.Hunts&&!HighFiveWorld.OfflineTrade.Stays(p))return false;
                if(p.Hunts)HighFiveWorld.AutoPlay.Begin(p);else HighFiveWorld.OfflineTrade.Begin(p);
                stayers.Add(me);return kept=true;
            }
        }
        try
        {
            var state=State.AUTHENTICATED;
            Task Characters(){lock(realm.gate)stayers.Returned(name);realm.Bury(name);return Send(List(name,p1,realm.Heroes(name)));}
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
                lock(realm.gate)if(me.World!.Sync(me.Hero!,I(0),I(1),I(2),Environment.TickCount64) is {} at)me.Hero=me.Hero! with {X=at.X,Y=at.Y,Z=at.Z};
            }
            while(true)
            {
                timeout.CancelAfter(TimeSpan.FromMinutes(15));
                read??=s.Receive(ct);byte[]? bytes=null;
                while(me.World!=null && await Task.WhenAny(read,tick)==tick)
                {
                    if(!await tick)return;
                    tick=timer.WaitForNextTickAsync(ct).AsTask();
                    bool full=++beats%BeatsPerTick==0;
                    await Dispatch(w=>full?w.Tick(me.Hero!,Environment.TickCount64):w.Beat(me.Hero!,Environment.TickCount64));
                    if(later!=null&&!me.World.Occupied(Environment.TickCount64)){bytes=later;later=null;break;}
                }
                if(bytes==null){bytes=await read;read=null;HighFiveWorld.PacketTrace.Received(bytes);}
                using var r=new BinaryReader(new MemoryStream(bytes));
                var op=(ClientPackets)r.ReadByte();
                if(op is ClientPackets.LOGOUT or ClientPackets.REQUEST_RESTART&&me.World?.Avatar is {} staying)
                {
                    bool stays;lock(realm.gate)stays=HighFiveWorld.Farewell.Refuses(staying,op==ClientPackets.REQUEST_RESTART);
                    if(stays){await Dispatch(_=>Task.CompletedTask);await Send(op==ClientPackets.REQUEST_RESTART?Packet(113,0):[31]);continue;}
                }
                if(op==ClientPackets.LOGOUT){await Send(Remain()?Packets.ServerClose():Packets.LeaveWorld());return;}
                if(!Network.CanDispatch(bytes,state)){await Send([31]);continue;}
                if(me.World!=null&&me.Hero!=null&&op is ClientPackets.MOVE_TO_LOCATION or ClientPackets.REQUEST_MAGIC_SKILL_USE or ClientPackets.ACTION or ClientPackets.ATTACK or ClientPackets.ATTACK_REQUEST or ClientPackets.REQUEST_TARGET_CANCELD)
                {
                    later=null;
                    if(op is ClientPackets.MOVE_TO_LOCATION or ClientPackets.REQUEST_MAGIC_SKILL_USE&&me.World!.Occupied(Environment.TickCount64)){later=bytes;await Send([31]);continue;}
                    if(op==ClientPackets.MOVE_TO_LOCATION)Sync(bytes,13);
                    else if(op is ClientPackets.ACTION or ClientPackets.ATTACK or ClientPackets.ATTACK_REQUEST)Sync(bytes,5);
                }
                if(me.World!=null && me.Hero!=null && await Dispatch(_=>Task.CompletedTask,op,r))
                {
                    continue;
                }
                switch(op)
                {
                    case ClientPackets.EX_PACKET:
                        var extension=(ExClientPackets)r.ReadUInt16();switch(extension)
                        {
                            case ExClientPackets.REQUEST_PLEDGE_SET_ACADEMY_MASTER when me.World!=null:
                                await Dispatch(w=>{if(realm.Clans.Sponsor(w.Actor,r.ReadInt32(),r.Text(32),r.Text(32)))realm.SavePosition(name,me.Hero!);else w.Actor.Post([31]);return Task.CompletedTask;});break;
                            case ExClientPackets.REQUEST_EX_ASK_JOIN_MPCC or ExClientPackets.REQUEST_EX_ACCEPT_JOIN_MPCC or ExClientPackets.REQUEST_EX_OUST_FROM_MPCC when me.World!=null:
                                await Dispatch(w=>{parties.ChannelRequest(w.Actor,extension,r,Environment.TickCount64);return Task.CompletedTask;});break;
                            case ExClientPackets.REQUEST_EX_2ND_PASSWORD_CHECK:
                                // This local realm has no secondary-password feature.
                                await Send(Extended(ServerPackets.EX_2ND_PASSWORD_CHECK,2,0));break;
                            // Without the feature nothing is asked for, so nothing is answered either.
                            case ExClientPackets.REQUEST_EX_2ND_PASSWORD_VERIFY or ExClientPackets.REQUEST_EX_2ND_PASSWORD_REQ:break;
                            case ExClientPackets.REQUEST_GOTO_LOBBY when me.World==null:await Characters();break;
                            case ExClientPackets.REQUEST_KEY_MAPPING when me.Hero!=null:
                                byte[] mapping=HighFiveWorld.PlayerConfig.STORE_UI_SETTINGS?me.Hero.Mapping??[]:[];
                                await Send(Extended(ServerPackets.EX_UI_SETTING,mapping.Length,mapping));break;
                            case ExClientPackets.REQUEST_SAVE_KEY_MAPPING when me.Hero!=null:
                                int size=r.ReadInt32();
                                if(size<0||size>8192||size!=bytes.Length-7)throw new InvalidDataException();
                                if(HighFiveWorld.PlayerConfig.STORE_UI_SETTINGS)me.Hero=me.Hero with {Mapping=r.ReadBytes(size)};break;
                            default:
                                if(me.World==null)await Send([31]);
                                else await Dispatch(w=>{if(!w.Extension(me.Hero!,extension,r))w.Actor.Outbox.Enqueue([31]);return Task.CompletedTask;});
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
                        int doomed=r.ReadInt32();if((uint)doomed<realm.Heroes(name).Length)lock(realm.gate)stayers.End(realm.Heroes(name)[doomed].Id);
                        int reason=realm.Doom(name,doomed);
                        await Send(reason<0?Packets.CharDeleteSuccess():Packets.CharDeleteFail(reason));await Characters();break;
                    case ClientPackets.CHARACTER_RESTORE:
                        realm.Spare(name,r.ReadInt32());await Characters();break;
                    case ClientPackets.CHARACTER_SELECT:
                        if(bytes.Length<19)throw new InvalidDataException();
                        int slot=r.ReadInt32();
                        var heroes=realm.Heroes(name);
                        if((uint)slot>=heroes.Length||heroes[slot].DeleteAt!=0){await Send([31]);break;}
                        if(HighFiveWorld.Penalties.Barred(name,heroes[slot].Id)){await Send(Packets.LeaveWorld());return;}
                        byte[]? crowded;lock(realm.gate)crowded=HighFiveWorld.Factions.Crowded(heroes[slot].Progress.Faction)?HighFiveWorld.Factions.Refusal(heroes[slot].Progress.Faction):null;
                        if(crowded!=null){await Send(crowded);break;}
                        string from=((s as NetworkStream)?.Socket.RemoteEndPoint as IPEndPoint)?.Address.ToString()??"";
                        lock(realm.gate)crowded=from.Length>0?HighFiveWorld.Doorway.Crowded(from):null;
                        if(crowded!=null){await Send(crowded);break;}
                        // Whoever stayed behind comes back as the saved character.
                        lock(realm.gate)stayers.End(heroes[slot].Id);
                        me.Hero=realm.Heroes(name)[slot];
                        state=State.ENTERING;
                        await Send(HighFiveWorld.SignsKeeper.Sky(realm.Signs));
                        await Send(Selected(me.Hero,p1));break;
                    case ClientPackets.ENTER_WORLD when me.Hero!=null:
                        if(bytes.Length<105)throw new InvalidDataException();
                        state=State.IN_GAME;
                        me.Enter(QueuePacket);
                        foreach(var payload in Enter(me.Hero))await Send(payload);
                        await Dispatch(w=>
                        {
                            if(realm.World!=null)w.JoinWorld(realm.World,me.Hero);
                            // The client sends the first five hops on its way here near the end of this packet.
                            if(w.Avatar is {} arrived){arrived.Address=((s as NetworkStream)?.Socket.RemoteEndPoint as IPEndPoint)?.Address.ToString()??"";arrived.Trace=bytes[85..105];}
                            return w.Refresh(me.Hero);
                        });
                        Console.WriteLine($"EnterWorld {me.Hero.Name} protocol {revision}");
                        break;
                    case ClientPackets.REQUEST_RESTART when me.Hero!=null:
                        Leave();me.Hero=null;later=null;
                        state=State.AUTHENTICATED;
                        await Send(Packet(113,1));await Characters();break;
                    case ClientPackets.REQUEST_ITEM_LIST when me.Hero!=null:await Dispatch(w=>w.ShowItems(me.Hero));break;
                    case ClientPackets.REQUEST_SKILL_LIST when me.Hero!=null:await Send(Skills(me.Hero));break;
                    case ClientPackets.MOVE_TO_LOCATION when me.Hero!=null:
                        if(me.World==null||me.World.Dead||me.World.Rooted||me.World.Bound){await Send([31]);break;}
                        int x=r.ReadInt32(),y=r.ReadInt32(),z=r.ReadInt32();
                        // The last number says whether the mouse led the way.
                        if(!HighFiveWorld.PlayerConfig.ENABLE_KEYBOARD_MOVEMENT&&bytes.Length>=29&&BitConverter.ToInt32(bytes,25)==0){await Send([31]);break;}
                        if(HighFiveWorld.PlayerConfig.PLAYER_MOVEMENT_BLOCK_TIME>0&&me.World.Avatar is {} listener&&!listener.isGM()&&listener.StillUntil>HighFiveWorld.GameWorld.Now)
                        {await Dispatch(_=>{listener.sendPacket(SystemMessageId.YOU_CANNOT_MOVE_WHILE_SPEAKING_TO_AN_NPC_ONE_MOMENT_PLEASE);listener.Post([31]);return Task.CompletedTask;});break;}
                        if(me.World.Avatar is {Leaps:3} artist){await Dispatch(_=>{HighFiveWorld.Admin.Corner(artist,x,y,z);artist.Post([31]);return Task.CompletedTask;});break;}
                        if(me.World.Avatar is {Leaps:>0} staff){await Dispatch(w=>{if(staff.Leaps==1)staff.Leaps=0;staff.teleToLocation(x,y,z);return Task.CompletedTask;});break;}
                        me.World.Stop();
                        if(bytes.Length<29||Math.Abs((long)x-me.Hero.X)>me.World.WalkLimit||
                            Math.Abs((long)y-me.Hero.Y)>me.World.WalkLimit||Math.Abs((long)z-me.Hero.Z)>me.World.ClimbLimit)
                        {await Send([31]);break;}
                        me.World.Face(x-me.Hero.X,y-me.Hero.Y);
                        var origin=me.Hero;
                        if(!Adventure.Instant){await Dispatch(w=>{w.Click(me.Hero,x,y,z,Environment.TickCount64);return Task.CompletedTask;});break;}
                        await Send(Packet(47,me.Hero.Id,x,y,z,me.Hero.X,me.Hero.Y,me.Hero.Z));
                        me.Hero=me.Hero with {X=x,Y=y,Z=z};await Dispatch(w=>{w.Stepped(origin,x,y,z);return w.Refresh(me.Hero);});break;
                    case ClientPackets.VALIDATE_POSITION when me.World!=null&&me.Hero!=null:Sync(bytes,1);break;
                    case ClientPackets.VALIDATE_POSITION:
                    case ClientPackets.NET_PING:break;
                    default:await Send([31]);break;
                }
            }
        }
        finally
        {
            try
            {
                // Pulling the plug does not save anybody from a fight.
                lock(realm.gate)if(!kept&&me.World?.Avatar is {Kicked:false} p&&!stop.IsCancellationRequested&&(p.isInCombat()||p.isRegisteredOnEvent())&&!p.isDead()){p.Session.Halt();stayers.Add(me,Stayers.COMBAT);kept=true;}
                if(!kept)Leave();
            }
            finally {realm.Release(name);}
        }
    }
}
