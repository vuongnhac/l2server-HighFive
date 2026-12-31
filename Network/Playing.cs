/// <summary>A character in the game on behalf of an account. It may outlive the connection that brought it: as a store that stays open, a hunter who goes on alone, or somebody cut off in the middle of a fight.</summary>
internal sealed class Playing(Realm realm,HighFiveQuests.PartyLobby parties,string name)
{
    internal string Account=>name;
    internal Hero? Hero;
    internal Adventure? World;
    /// <summary>When a character nobody controls any more leaves the game (ticks), 0 when it stays as long as it can.</summary>
    internal long Until;

    internal void Enter(Func<byte[],Task> output)
    {
        World=new Adventure(Hero!,output,()=>realm.SavePosition(name,Hero!),realm.Globals);
        lock(realm.gate){parties.Register(World.Actor);realm.Clans.Enter(World.Actor,Hero!);World.ConnectSigns(realm.Signs,realm.Seed,realm.Globals);}
    }
    /// <summary>Takes the character where shared scripts have sent it.</summary>
    internal void Follow()
    {
        var w=World!;
        if(w.Avatar?.Recasting(Hero!) is {} other)
        {
            string before=Hero!.Name;Hero=other;realm.SavePosition(name,other);parties.Renamed(w.Actor,before);
            w.Refresh(other).GetAwaiter().GetResult();realm.World?.Reshow(w.Avatar);
        }
        if(w.TakeSlide() is {} slide)
        {
            Hero=Hero! with {X=slide.X,Y=slide.Y,Z=slide.Z};
            w.Refresh(Hero).GetAwaiter().GetResult();
        }
        if(w.TakeDestination() is not {} dest)return;
        w.Stop();
        Hero=Hero! with {X=dest.X,Y=dest.Y,Z=dest.Z};
        realm.SavePosition(name,Hero);
        if(w.Avatar!=null)w.Avatar.Arriving=true;
        w.Actor.Outbox.Enqueue(Packets.TeleportToLocation(Hero.Id,Hero.X,Hero.Y,Hero.Z,dest.Heading));
        w.Refresh(Hero).GetAwaiter().GetResult();
    }
    /// <summary>Moves the character along its way.</summary>
    internal void Advance()
    {
        var w=World!;
        if(w.Advance(Hero!,Environment.TickCount64) is not {} at)return;
        Hero=Hero! with {X=at.X,Y=at.Y,Z=at.Z};
        if(w.LookDue(Environment.TickCount64))w.Refresh(Hero).GetAwaiter().GetResult();
    }
    /// <summary>A beat without a client. Nobody reads the packets, and nobody reports the end of a journey. The caller holds the gate.</summary>
    internal void Alone(bool full)
    {
        var w=World!;long now=Environment.TickCount64;
        Follow();Advance();
        (full?w.Tick(Hero!,now):w.Beat(Hero!,now)).GetAwaiter().GetResult();
        Follow();w.Snapshot(Hero!);w.Actor.Outbox.Clear();
        if(w.Avatar?.Arriving==true)w.Handle(Hero!,ClientPackets.APPEARING,new BinaryReader(Stream.Null),now).GetAwaiter().GetResult();
    }
    /// <summary>The character leaves the game and is saved. The caller holds the gate.</summary>
    internal void Leave()
    {
        if(World!=null)
        {
            World.LeaveWorld();
            // Leaving a dungeon or battlefield may send the character elsewhere at the last moment.
            if(World.TakeDestination() is {} dest&&Hero!=null)Hero=Hero with {X=dest.X,Y=dest.Y,Z=dest.Z};
            parties.Disconnect(World.Actor);realm.Clans.Disconnect(World.Actor);
        }
        World=null;
        if(Hero!=null)realm.SavePosition(name,Hero);
    }
}
/// <summary>The characters in the game without a client. All calls happen under the realm gate.</summary>
internal sealed class Stayers(Realm realm)
{
    internal readonly HighFiveQuests.PartyLobby Parties=new();
    /// <summary>How long somebody cut off in a fight still stands there.</summary>
    internal const int COMBAT=15000;
    readonly List<Playing> all=[];
    internal int Count=>all.Count;
    internal void Add(Playing one,int time=0){one.Until=time==0?0:Environment.TickCount64+time;all.Add(one);}
    internal void Beat(int n,int perTick)
    {
        if(all.Count==0)return;
        long now=Environment.TickCount64;
        foreach(var one in all.ToArray())
        {
            // A store has nothing to do between two ticks.
            bool full=n%perTick==0;if(!full&&one.World?.Avatar is {Hunts:false}&&one.Until==0)continue;
            try{one.Alone(full);}
            catch(Exception e){Console.Error.WriteLine($"Character without a client failed ({e.GetType().Name}: {e.Message})");End(one);continue;}
            if(one.World?.Avatar?.Kicked==true||one.Until!=0&&now>=one.Until)End(one);
        }
    }
    void End(Playing one){all.Remove(one);one.Leave();}
    /// <summary>The owner is back, or plays somebody else.</summary>
    internal void End(int hero)
    {
        if(all.Find(o=>o.Hero?.Id==hero) is {} one)End(one);
        HighFiveWorld.OfflineTrade.Forget(hero);HighFiveWorld.AutoPlay.Forget(hero);
    }
    /// <summary>An account logs in: some servers allow nobody to stay besides the character played.</summary>
    internal void Returned(string account)
    {
        foreach(var one in all.Where(o=>o.Account==account).ToArray())
            if(one.World?.Avatar is {Detached:true} p&&(p.Hunts?HighFiveWorld.OfflinePlayConfig.OFFLINE_PLAY_DISCONNECT_SAME_ACCOUNT:HighFiveWorld.OfflineTradeConfig.OFFLINE_DISCONNECT_SAME_ACCOUNT))
                End(one.Hero!.Id);
    }
    /// <summary>Opens the stores again that were open when the server stopped.</summary>
    internal void Restore()
    {
        foreach(int id in HighFiveWorld.OfflineTrade.Waiting())
        {
            if(Raise(id) is not {} one)continue;
            if(HighFiveWorld.OfflineTrade.Restore(one.World!.Avatar!))all.Add(one);else one.Leave();
        }
        foreach(int id in HighFiveWorld.AutoPlay.Waiting())
            if(Raise(id) is {} one){if(HighFiveWorld.AutoPlay.Restore(one.World!.Avatar!))all.Add(one);else one.Leave();}
        HighFiveWorld.AutoPlay.Regroup();
        if(all.Count>0)Console.WriteLine($"{all.Count} characters without their players are back.");
    }
    Playing? Raise(int id)
    {
        if(realm.NameOfAccount(id) is not {} account||realm.Heroes(account).FirstOrDefault(h=>h.Id==id) is not {DeleteAt:0} hero||HighFiveWorld.Penalties.Barred(account,id))
        {HighFiveWorld.OfflineTrade.Forget(id);HighFiveWorld.AutoPlay.Forget(id);return null;}
        var one=new Playing(realm,Parties,account){Hero=hero};
        one.Enter(_=>Task.CompletedTask);one.World!.JoinWorld(realm.World!,hero);return one;
    }
    /// <summary>The server ends. The stores are remembered.</summary>
    internal void Close()
    {
        var away=all.Select(o=>o.World?.Avatar).OfType<HighFiveWorld.Player>().Where(p=>p.Detached).ToArray();
        HighFiveWorld.OfflineTrade.Shut(away);HighFiveWorld.AutoPlay.Shut(away);
        foreach(var one in all.ToArray()){all.Remove(one);one.Leave();}
    }
}
