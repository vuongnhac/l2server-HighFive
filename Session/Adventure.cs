using HighFiveQuests;
using static Wire;
using static WorldPackets;
using System.Text.RegularExpressions;
using System.Net;
using W=HighFiveWorld;

internal sealed partial class Adventure
{
    readonly Func<byte[],Task> send;
    readonly Action save;
    readonly Player player;
    readonly Q00255_Tutorial tutorial;
    static bool TutorialEnabled=>!HighFiveWorld.PlayerConfig.DISABLE_TUTORIAL&&Environment.GetEnvironmentVariable("HF_DISABLE_TUTORIAL")!="1";
    public Location? TakeDestination()
    {
        var dest=player.Destination;
        player.Destination=null;
        return dest;
    }
    readonly Dictionary<int,Mob> nearby=[];
    /// <summary>Monsters only this character meets.</summary>
    internal IEnumerable<Mob> OwnField=>nearby.Values;
    readonly Dictionary<int,long> cooldown=[];
    readonly HashSet<string> links=[];
    Template stats=>Realm.Root(player.getClassId());
    int hp,mp;
    Mob? target;
    bool attacking;
    long swing,cast,regen,slowUntil;
    public int StepLimit=>(slowUntil>Environment.TickCount64?1750:2500)*(10-3*player.TarLevel(Environment.TickCount64))/10;
    public bool Rooted=>player.isAffectedBySkill(4063)||player.isAffectedBySkill(4082)||player.isAffectedBySkill(5435);
    Mob? bombTarget;
    Mob? bottleTarget;long bottleDue;
    Mob? crystalTarget;
    long crystalReuse;
    public bool Dead=>hp<=0;
    public Adventure(Hero h,Func<byte[],Task> output,Action commit,ScriptGlobals? globals=null)
    {
        send=packet=>{Relay(packet);return output(packet);};save=commit;player=new(h.Progress,h.Job,h.Id){Name=h.Name};
        h.Progress.Outfit(h.Job);
        if(player.P.ReturnPoint is {} back){player.P.InstanceId=0;player.P.ReturnPoint=null;player.teleToLocation(back);}
        scene.Hellbound=h.Progress.Hellbound=globals?.Island([h.Progress.Hellbound])??h.Progress.Hellbound;
        player.Session=scene;scene.Visible=()=>nearby.Values;scene.Viewer=player;
        scene.Now=Environment.TickCount64;scene.Globals=globals??new();
        scene.Handlers=scripts;
        scene.IslandScripts.Initialize(scene);scene.InitializeScripts(scripts);
        tutorial=scripts.OfType<Q00255_Tutorial>().Single();if(TutorialEnabled)tutorial.onEnterWorld(player);
        zoneScripts=scripts.Where(q=>q.Zones.Count>0).ToArray();
        observers=scripts.Where(q=>q.Sight.Count+q.Proximity.Count>0).ToArray();
        if(player.P.War.Side!=0)new TerritoryWarSuperClassLoader(scripts).Enter(player,player.P.War.Side);
        self=h;lastLevel=h.Level;
        Heal(h);
    }
    void Heal(Hero h){fallen=false;hp=TopHp;mp=TopMp;}
    /// <summary>Back on one's feet, with the share of life the settings grant.</summary>
    void Rise(){fallen=false;hp=Math.Clamp((int)(TopHp*W.PlayerConfig.RESPAWN_RESTORE_HP),1,TopHp);mp=Math.Clamp(Math.Max(mp,(int)(TopMp*W.PlayerConfig.RESPAWN_RESTORE_MP)),0,TopMp);}
    double facingX=1,facingY;
    public void Face(int x,int y)
    {
        if(x!=0||y!=0){facingX=x;facingY=y;}
    }
    public void Stop(){attacking=false;pursuit=null;links.Clear();}
    public static byte[] Journal(Hero h)
    {
        var active=h.Progress.Stages.Where(x=>x.Value>0&&x.Key>0&&!Quest.All.Any(q=>q.Custom&&q.Id==x.Key)).ToList();
        return Packet(134,(short)active.Count,active.SelectMany(x=>new[]{x.Key,x.Value}).ToArray(),new byte[128]);
    }
    readonly EilhalderVonHellmann nightBoss=new();
    bool night,showNightBoss;
    bool UpdateDayNight(long now)
    {
        bool phase=GameClock.Night(DateTime.Now);
        bool active=nightBoss.Enabled(phase,nearby.GetValueOrDefault(EilhalderVonHellmann.ObjectId),now);
        bool changed=phase!=night||active!=showNightBoss;
        if(!active)cooldown.Remove(EilhalderVonHellmann.ObjectId);
        night=phase;showNightBoss=active;return changed;
    }
    public async Task Refresh(Hero h)
    {
        Bind(h,Environment.TickCount64);
        UpdateDayNight(scene.Now);
        var visible=(scene.World==null&&player.P.InstanceId<HighFiveWorld.InstanceManager.FIRST?Zone.Near(h,night).Concat(nightBoss.Near(h,showNightBoss)).Concat(HellboundSpawns.Near(h,scene.Hellbound.Level)).Concat(scene.Estates.Battle.Near(player)):Enumerable.Empty<Spawn>()).Where(m=>!Elsewhere(m)).OrderBy(m=>double.Hypot(m.X-h.X,m.Y-h.Y)).Take(250).ToDictionary(m=>m.Id);
        foreach(var id in nearby.Keys.Except(visible.Keys).ToArray())
        {
            var old=nearby[id];
            if(old.Temporary&&old.Distance(h)<1800&&scene.Wrap(old).InstanceId==scene.InstanceId)continue;
            if(target==old){target=null;Stop();}
            if(old.Respawn!=0){if(id!=EilhalderVonHellmann.ObjectId||night)cooldown[id]=old.Respawn;}
            else await send(Packet(8,id,0));
            nearby.Remove(id);if(id<0x40000000)scene.Forget(id);
        }
        foreach(var start in visible.Values)
        {
            if(nearby.ContainsKey(start.Id))continue;
            var m=new Mob(start);
            nearby[m.Id]=m;
            if(cooldown.Remove(m.Id,out long until)&&until>Environment.TickCount64)
            {m.Hp=0;m.Respawn=until;continue;}
            SpawnHooks(m);await Appear(m);
        }
        await FlushScene();
    }
    /// <summary>Whether the shared world shows this spawn.</summary>
    bool Elsewhere(Spawn m)=>shared!=null&&(sharedSpawns.Contains(m.Id)||m.Id is >=EilhalderVonHellmann.ObjectId and <0x30000000&&shared.Events.Claimed.Contains(m.Type.Id));
    static byte[] Health(int id,int value,int max)=>Packet(24,id,2,9,value,10,max);
    static byte[] Hit(int from,int to,int damage,bool crit,int x,int y,int z,int tx,int ty,int tz)=>
        Packet(51,from,to,damage,(byte)(crit?32:0),x,y,z,(short)0,tx,ty,tz);
    static int Damage(double attack,double defense,bool crit)=>
        Math.Max(1,W.Java.Int(76*attack/Math.Max(1,defense)*(crit?2:1)*(.9+Random.Shared.NextDouble()*.2)));
    byte[]? toldJournal;
    byte[]? toldSelf;
    async Task ShowSelf(Hero h,bool always=true)
    {
        // Health and mana have a small packet of their own; they alone are no reason to describe the whole character again.
        var rest=Info(h,0,0,slowUntil!=0,Side,avatar);
        if(!always&&toldSelf is {} last&&last.AsSpan().SequenceEqual(rest))return;
        toldSelf=rest;await send(Info(h,hp,mp,slowUntil!=0,Side,avatar));
    }
    /// <summary>Tells the client the state of its character. A mere look after a script's timer leaves out what the client has already.</summary>
    async Task Update(Hero h,int oldLevel,bool changed=true)
    {
        if(oldLevel<h.Level||lastLevel<h.Level){if(!Dead)Heal(h);if(TutorialEnabled)tutorial.LevelChanged(player,h.Level);}
        if(!Dead)hp=Math.Min(TopHp,hp+player.Healing);
        player.Healing=0;
        Announce(h);
        save();
        await ShowSelf(h,changed);
        await TellItems(h);
        var journal=Journal(h);
        if(changed||toldJournal is not {} last||!last.AsSpan().SequenceEqual(journal)){toldJournal=journal;await send(journal);}
        foreach(string sound in player.Sounds)
            await send(Packet(158,0,sound.ToLowerInvariant().Replace("itemsound_","ItemSound."),new int[6]));
        foreach(var action in player.Actions)await send(Packet(39,action.ObjectId,action.ActionId));
        foreach(var packet in player.Pending)await send(packet);
        player.Pending.Clear();
        player.Actions.Clear();
        player.Sounds.Clear();player.Messages.Clear();
    }
    /// <summary>An item as the client knows it. The cell is left out: the client itself chose it.</summary>
    sealed record ShownItem(ItemStack Item,int Id,long Count,int Slot,int Enchant,bool Named,int Augment,int Mana,long Expires,int Element,int Power,string Guard);
    Dictionary<int,ShownItem>? shownItems;
    static Dictionary<int,ShownItem> Shown(Hero h)
    {
        var all=new Dictionary<int,ShownItem>();
        foreach(var i in Inventory(h))all[i.Oid]=new(i,i.Id,i.Count,i.Slot,i.Enchant,i.Named,i.Augment,i.Mana,i.Expires,i.Element,i.Power,string.Join(',',i.Defence()));
        return all;
    }
    /// <summary>The whole inventory, for a client that has none yet or asks for it. It lays out the window anew.</summary>
    internal async Task ShowItems(Hero h)
    {
        shownItems=Shown(h);await send(Items(h));await send(QuestItems(h));
    }
    /// <summary>Tells the client which items came, changed or went since it last heard of them (Java InventoryUpdate).</summary>
    async Task TellItems(Hero h)
    {
        if(shownItems is not {} old){await ShowItems(h);return;}
        var now=Shown(h);var news=new List<(int,ItemStack,long)>();
        foreach(var (oid,was) in old)if(!now.ContainsKey(oid))news.Add((3,was.Item,was.Count));
        foreach(var (oid,item) in now)if(!old.TryGetValue(oid,out var was))news.Add((1,item.Item,item.Count));else if(was!=item)news.Add((2,item.Item,item.Count));
        shownItems=now;
        if(news.Count>0)await send(ItemChanges(news));
    }
    async Task Kill(Hero h,Mob m,long now,bool summon=false)
    {
        int level=h.Level;
        m.Aggro=false;m.Respawn=m.NoRespawn?long.MaxValue:now+HellboundSpawns.Delay(m.Home);
        long others=m.Strangers.Values.Sum();double part=others==0?1:(double)(m.OwnHarm+m.CompanionHarm)/Math.Max(1,m.OwnHarm+m.CompanionHarm+others);
        // Who helped has a part of the experience. The loot and what the quest makes of it stay with the character it came for.
        if(others>0&&!m.Unlocked)foreach(var help in m.Strangers.Where(s=>s.Key.Present&&s.Key.asPlayer()!=null).GroupBy(s=>s.Key.asPlayer()!))
            if(!help.Key.isDead())help.Key.Savour(W.Rewards.Alone(help.Key,m.T,(1-part)*help.Sum(s=>s.Value)/others),m.Id);
        bool mine=target==m;m.OwnHarm=m.CompanionHarm=0;m.Strangers.Clear();
        if(mine){Stop();target=null;}
        if(preys.GetValueOrDefault(m)?.Spoiler is >0 and var who&&m.Spoiler==0)m.Spoiler=who;
        m.Sweep=avatar!=null&&m.Spoiler!=0?W.Leavings.Spoil(m.T,new(m.T.Kind=="RaidBoss",m.T.Level,avatar,h.Level)):null;
        await send(Packet(0,m.Id,0,0,0,0,m.Sweep==null?0:1,0,0));
        if(mine)await Lower(h);
        var p=h.Progress;
        p.Hellbound.Kill(m.T.Id);
        scene.Seed.Kill(m.T.Id);
        if(m.T.Id==29163)scene.Globals.TiatDefeated(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
        if(avatar!=null)
        {
            if(!m.Unlocked)avatar.Savour(W.Rewards.Alone(avatar,m.T,part),m.Id);
        }
        else {var (xp,sp)=W.Rewards.Worth(m.T,level,1);p.Xp+=DragonPet.Award(player,Penitent.Award(player,(long)xp));p.Sp+=(int)sp;}
        foreach(var (item,count) in W.Leavings.Drops(W.Rewards.Table(m.T,m.Unlocked),new(m.T.Kind=="RaidBoss",m.T.Level,avatar,level)))
        {
            // Loot lies on the ground until somebody picks it up; without a shared world there is no ground.
            if(avatar!=null&&W.ItemData.getInstance().getTemplate(item)!=null)_=new W.DroppedItem(avatar,m.Id,new(m.X,m.Y,m.Z),item,count);
            else p.Grant(item,count);
        }
        if(avatar!=null)foreach(var (item,count) in W.RunningEvents.Drops(m.T,avatar))_=new W.DroppedItem(avatar,m.Id,new(m.X,m.Y,m.Z),item,count);
        // The corpse stays for a while, or the client has nothing left to show the last blow on.
        corpses[m.Id]=now+((m.T.CorpseTime>0?m.T.CorpseTime:7)+(m.Spoiler!=0?W.NpcConfig.SPOILED_CORPSE_EXTEND_TIME:0))*1000L;
        Forget(m.Id);lastFallen=m.Id;
        if(avatar!=null)carcasses[m.Id]=new(m,this,avatar){Spoiler=m.Spoiler};
        foreach(var q in scripts.Where(q=>q.Kills.Contains(m.T.Id)&&(Active(q)||q.Id is 457 or 508 or 509 or 510)))
            q.onKill(scene.Wrap(m),player,summon);
        if(player.Guild?.getLeader().Online is {} leader&&leader!=player)leader.Dirty=true;
        if(player.Group!=null)
            foreach(var member in player.Group.Members)if(member!=player)member.Dirty=true;
        scene.Forget(m.Id);await FlushScene();
        if(m.Temporary)nearby.Remove(m.Id);

        await Update(h,level);
    }
    /// <summary>Without the shared world nothing else watches the stance.</summary>
    Task Lower(Hero h)=>avatar==null?send(Packet(38,h.Id)):Task.CompletedTask;
    async Task Strike(Hero h,Mob m,long now,bool magic=false,bool powerStrike=false,bool ordinary=false)
    {
        if(!magic&&!powerStrike&&m.T.Id is >=27185 and <=27188&&avatar?.Beast==null&&player.hasSummon()&&player.Summon!.Id is >=12311 and <=12313&&player.P.Stages.GetValueOrDefault(421)==2)
        {
            foreach(var q in scripts.OfType<Q00421_LittleWingsBigAdventure>())q.onAttack(scene.Wrap(m),player,1,true);
            await FlushScene();return;
        }
        bool crit=magic?Random.Shared.Next(100)<3:W.Shots.Critical(Sheet.Total("critRate"));
        if(ordinary&&avatar!=null){avatar.FightUntil=W.GameWorld.Now+STANCE;W.Shots.Ready(avatar);}
        bool soul=!magic&&avatar!=null&&W.Shots.Charged(avatar,W.Shots.SOUL);
        int spirit=!magic||avatar==null?1:W.Shots.Spend(avatar,W.Shots.BLESSED)?4:W.Shots.Spend(avatar,W.Shots.SPIRIT)?2:1;
        int damage=magic?Math.Max(1,W.Java.Int(91*Math.Sqrt(Sheet.Total("mAtk")*spirit)*12/Math.Max(1,m.T.MagicDefense)*(crit?2:1))):
            Damage(player.Auras.Modify("pAtk",Sheet.Total("pAtk")*(soul?2:1)+(powerStrike?30:0),now),m.Auras.Modify("pDef",m.T.Defense,now),crit);
        int mark=crit?32:0;var opponent=magic||powerStrike?null:AsPrey(m);
        if(opponent!=null&&avatar!=null)
        {
            // An ordinary blow goes by the same rules as in the shared world; only what quests lend stays with the session.
            (damage,crit,mark)=Round();
        }
        (int Damage,bool Critical,int Mark) Round()
        {
            double own=Sheet.Total("pAtk");avatar!.Boost=(soul,1);
            var (hurt,critical,how)=W.Combat.Swing(avatar,opponent!);avatar.Boost=(false,1);
            return (W.Java.Int(hurt*player.Auras.Modify("pAtk",own,now)/Math.Max(1,own)),critical,how);
        }
        bool astray=mark==W.Combat.MISSED;
        if(!magic&&!astray)damage+=player.TrialPower(m.T.Id);
        if(m.Invulnerable)damage=0;
        int span=(int)Math.Clamp(500000/Math.Max(1,Sheet.Total("pAtkSpd")),200,5000);
        int[] times=avatar==null?[(int)(span*.644)]:W.Combat.HitTimes(avatar,span,m.Distance(h));
        var hits=new List<(int Damage,bool Critical,int Mark)>{(damage,crit,mark)};
        if(ordinary&&times.Length>1&&opponent!=null&&avatar!=null)
        {
            var second=Round();
            if(second.Mark!=W.Combat.MISSED)second.Damage+=player.TrialPower(m.T.Id);
            if(m.Invulnerable)second.Damage=0;
            hits=[(damage/2,crit,mark),(second.Damage/2,second.Critical,second.Mark)];damage=hits[0].Damage+hits[1].Damage;
        }
        soul&=hits.Any(b=>b.Mark!=W.Combat.MISSED);// a blow that goes astray leaves the shot in the weapon
        if(soul)W.Shots.Spend(avatar!,W.Shots.SOUL);
        if(!magic&&m.ReflectUntil>now)
        {
            hp=Math.Max(1,hp-Math.Min(m.Hp,damage)/5);
            await send(Health(h.Id,hp,TopHp));
        }
        if(!magic)await send(W.Combat.Shown(h.Id,m.Id,[..hits],avatar==null?0:W.Shots.Mark(avatar,soul),(h.X,h.Y,h.Z),(m.X,m.Y,m.Z)));
        if(avatar!=null&&!ordinary)W.Shots.Recharge(avatar,!magic,magic);
        else if(avatar!=null&&soul)W.Shots.ReadyAfter(avatar,span);
        if(ordinary)
        {
            // An arrow may still be on its way when the next one leaves.
            for(int i=0;i<hits.Count;i++)blows.Enqueue(new(m,hits[i].Mark==W.Combat.MISSED?ASTRAY:hits[i].Damage,hits[i].Critical,now+times[hits.Count==1?^1:i],h.Progress.QuestWeapon));
            struck=now+W.Combat.Bound(times,span);return;
        }
        if(opponent!=null){await Meet(h,m,now,astray?ASTRAY:damage,crit,h.Progress.QuestWeapon);return;}
        await Harm(h,m,now,damage,magic?new Skill(1177,1):powerStrike?new Skill(3,1):null,false,powerStrike?Math.Max(0,damage-m.Hp):0,magic?0:h.Progress.QuestWeapon);
    }
    public async Task Tick(Hero h,long now)
    {
        if(avatar!=null){PlayAlone(h,now);W.Voiced.Purse(avatar);}
        await Chase(h,now);await Bury(now);
        Bind(h,now);PullStands();await Land(h,now);
        int previous=h.Level;
        int injury=player.QuestDamage(now)+Math.Min(player.WoundDamage(now),Math.Max(0,hp-1));
        if(injury>0&&!Dead)
        {
            hp=Math.Max(0,hp-injury);
            await send(Health(h.Id,hp,TopHp));
            if(Dead){Stop();player.Effects.Remove(4082);await send(Packet(0,h.Id,1,new int[6]));}
        }
        foreach(var unit in scene.Units.Values.ToArray()){unit.Advance(now);if(unit.Id==32299&&unit.Escorted)scripts.OfType<Quarry>().Single().OnEscort(unit);}
        scene.Hellbound.Tick(now);
        bool islandChanged=scene.UpdateIsland();
        if(islandChanged){
            foreach(int id in cooldown.Keys.Where(id=>id is >=0x2F000000 and <0x30000000).ToArray())cooldown.Remove(id);
            foreach(var unit in nearby.Values.Where(m=>m.Id is >=0x2F000000 and <0x30000000).ToArray()){
                if(unit==target){target=null;Stop();}
                nearby.Remove(unit.Id);scene.Forget(unit.Id);await send(Packet(8,unit.Id,0));
            }
        }
        if(islandChanged|UpdateDayNight(now))await Refresh(h);
        scene.Estates.TickFlights(now);
        scene.TickDoors(now);
        scene.TickHerbs(player);
        scene.Estates.ExpireClans(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
        await FinishOutpostCast(h,now);await AdvanceOwnSkill(h,now);
        if(bottleTarget is {} chimera&&now>=bottleDue)
        {
            bottleTarget=null;
            if(!Dead&&chimera.Hp>0&&chimera.Distance(h)<=400&&nearby.GetValueOrDefault(chimera.Id)==chimera){
                SkillSeen(chimera,2359,1);
                await FlushScene();
                await Update(h,h.Level);
            }
        }
        if(crystalTarget is {} soul&&now>=cast)
        {
            crystalTarget=null;
            if(!Dead&&soul.Hp>0&&soul.Distance(h)<=500&&nearby.GetValueOrDefault(soul.Id)==soul)SkillSeen(soul,2096,1);
        }
        if(bombTarget is {} pendingBomb && now>=cast)
        {
            bombTarget=null;
            if(!Dead&&pendingBomb.Hp>0&&pendingBomb.Distance(h)<=150&&
               nearby.GetValueOrDefault(pendingBomb.Id)==pendingBomb)
            {
                SkillSeen(pendingBomb,2342,1);
                await FlushScene();
                await Update(h,h.Level);
            }
        }
        bool fired=scene.World?.Tick()??false;fired|=scene.Run(now);
        if(!Dead)fired|=zones.Visit(zoneScripts,player);
        if(!Dead)fired|=Watch(h,now);
        foreach(var attack in scene.Slashes.Where(x=>x.Due<=now).ToArray())
        {
            scene.Slashes.Remove(attack);
            var boss=attack.Unit;
            if(Dead||boss.Hp<=0||!nearby.ContainsKey(boss.Id)||boss.Distance(h)>200)continue;
            int amount=Damage(boss.AttackPower(now)+24,Sheet.Total("pDef"),false);
            hp=Math.Max(0,hp-amount);
            await send(Health(h.Id,hp,TopHp));
            if(Dead){Stop();await send(Packet(0,h.Id,1,new int[6]));}
        }
        foreach(var n in scene.Units.Values.Where(n=>n.Rival!=null).ToArray())await Duel(n,now);
        PushStands();
        await FlushScene();
        if(fired||player.Dirty){bool changed=player.Dirty;player.Dirty=false;await Update(h,previous,changed);}
        if(!Dead&&attacking&&target==null)Swing();
        if(!Dead && attacking && target is {Hp:>0} t && now>=swing && !CastingNow && blows.Where(b=>b.On==t&&b.Damage>0).Sum(b=>(long)b.Damage)<t.Hp)
        {
            if(avatar!=null&&(avatar.Sitting||avatar.Stall!=null)){Stop();await Lower(h);}
            else if(t.Distance(h)<=Range+t.T.Radius)
            {
                // Counted from when it was due, or every blow of a fast fighter would lose the rest of a beat.
                swing=(now-swing<=60?swing:now)+(Math.Clamp((int)(500000/Math.Max(1,Sheet.Total("pAtkSpd"))),200,5000) is var one&&avatar!=null?Math.Max(one,W.Shots.Pause(avatar)):one);
                if(avatar==null||W.Shots.Draw(avatar))await Strike(h,t,now,ordinary:true);else {Stop();await Lower(h);}
            }
            else {Stop();await Lower(h);}
        }
        TickPreys(now);Pose(h);
        if(slowUntil!=0&&now>=slowUntil){slowUntil=0;await ShowSelf(h);}
        foreach(var m in nearby.Values.ToArray())
        {
            if(m.Hp<=0)
            {
                if(m.T.Id==18119||now<m.Respawn)continue;
                m.Transform(m.Home.Type);m.Respawn=0;m.OwnHarm=m.CompanionHarm=0;m.X=m.Home.X;m.Y=m.Home.Y;m.Z=m.Home.Z;
                SpawnHooks(m);await Appear(m);continue;
            }
            if(!m.T.Hostile||m.CoreDisabled||Held(m,out bool rooted))continue;
            var rival=m.Aggro?Rival(m):null;
            var (fx,fy,fz)=rival==null?(h.X,h.Y,h.Z):(rival.X,rival.Y,rival.Z);
            double distance=double.Hypot((double)m.X-fx,(double)m.Y-fy);
            // Nobody hunts what it takes for dead or cannot see.
            bool lost=avatar!=null&&(avatar.Feigning||avatar.isInvisible()||avatar.isSpawnProtected());
            if(lost&&m.Aggro&&rival==null){m.OwnHarm=0;m.Aggro=false;await send(Packet(38,m.Id));}
            if(!m.Aggro && !lost && !Dead && (m.DetectSilent||avatar?.Effects.Has(W.EffectFlag.SILENT_MOVE)!=true) && (m.DetectSilent||!player.isAffectedBySkill(221)) && m.T.Aggro>0 && distance<m.T.Aggro && Math.Abs(h.Z-m.Z)<180)
            {
                m.Aggro=true;m.Next=now+750;await send(Packet(37,m.Id));
            }
            if(!m.Aggro)continue;
            if(Dead&&rival==null||distance>1300||double.Hypot(fx-m.Home.X,fy-m.Home.Y)>1600||Math.Abs(fz-m.Z)>300)
            {
                m.Aggro=false;m.OwnHarm=m.CompanionHarm=0;m.Strangers.Clear();m.Hp=m.T.Hp;
                await send(Packet(38,m.Id));
                if(!m.CanReturn)continue;
                await send(Packet(47,m.Id,m.Home.X,m.Home.Y,m.Home.Z,m.X,m.Y,m.Z));
                m.X=m.Home.X;m.Y=m.Home.Y;m.Z=m.Home.Z;
                continue;
            }
            if(distance>m.T.Range+45)
            {
                if(m.Rooted||rooted||now<m.Move)continue;
                m.Move=now+500;
                double step=Math.Min(.5*m.T.Run/distance,.95);
                int x=m.X+(int)((fx-m.X)*step),y=m.Y+(int)((fy-m.Y)*step);
                await send(Packet(47,m.Id,x,y,fz,m.X,m.Y,m.Z));
                m.X=x;m.Y=y;m.Z=fz;m.Next=Math.Max(m.Next,m.Move);
            }
            else if(now>=m.Next)
            {
                m.Next=now+m.SwingDelay(now);
                bool crit=Random.Shared.Next(100)<4;
                if(rival!=null)
                {
                    if(AsPrey(m) is not {} biter)continue;
                    var (bite,_,how)=W.Combat.Swing(biter,rival);
                    await send(Packet(51,m.Id,rival.ObjectId,bite,(byte)how,m.X,m.Y,m.Z,(short)0,rival.X,rival.Y,rival.Z));
                    if(how!=W.Combat.MISSED){rival.reduceCurrentHp(bite,biter,null);W.Combat.Aftermath(biter,rival,bite);}
                    continue;
                }
                if(avatar!=null&&AsPrey(m) is {} hunter)
                {
                    var (hurt,_,how)=W.Combat.Swing(hunter,avatar);double guard=avatar.getPDef();
                    hurt=(int)(hurt*guard/Math.Max(1,player.Auras.Modify("pDef",guard,now)*(1-0.1*player.TarLevel(now))));
                    await send(Packet(51,m.Id,h.Id,hurt,(byte)how,m.X,m.Y,m.Z,(short)0,h.X,h.Y,h.Z));
                    if(how==W.Combat.MISSED){avatar.Effects.OnAvoided(hunter);continue;}
                    W.Combat.Break(avatar,hurt);avatar.reduceCurrentHp(hurt,hunter,null);W.Combat.Aftermath(hunter,avatar,hurt);
                    if(h.Level<6&&hp>0&&hp<=TopHp*0.3)tutorial.Notify(player,256);
                    await send(Health(h.Id,hp,TopHp));continue;
                }
                int damage=Damage(m.Auras.Modify("pAtk",m.AttackPower(now),now),player.Auras.Modify("pDef",Sheet.Total("pDef"),now)*(1-0.1*player.TarLevel(now)),crit);
                hp=Math.Max(0,hp-damage);
                if(h.Level<6&&hp>0&&hp<=TopHp*0.3)tutorial.Notify(player,256);
                await send(Hit(m.Id,h.Id,damage,crit,m.X,m.Y,m.Z,h.X,h.Y,h.Z));
                await send(Health(h.Id,hp,TopHp));
                if(Dead){Stop();await send(Packet(0,h.Id,1,new int[6]));}
            }
        }
        if(avatar!=null)
        {
            if(now>=regen&&!Dead){regen=now+3000;avatar.Recover(player.Auras.Modify("regHp",3,now)-3,player.Auras.Modify("regMp",2,now)-2);}
        }
        else if(now>=regen&&!Dead&&!attacking&&avatar?.isInCombat()!=true&&!nearby.Values.Any(m=>m.Aggro))
        {
            regen=now+3000;
            int before=hp+mp;
            hp=Math.Min(hp+(int)Math.Round(player.Auras.Modify("regHp",3,now)),TopHp);mp=Math.Min(mp+(int)Math.Round(player.Auras.Modify("regMp",2,now)),TopMp);
            if(hp+mp!=before)await send(Packet(24,h.Id,2,9,hp,11,mp));
        }
    }
    Task Html(Mob m,string html)
    {
        links.Clear();pageLinks.Clear();
        if(html.Length>7800)html="<html><body>Dialogue too long.</body></html>";
        foreach(Match a in Regex.Matches(html,"action=\u0022bypass (?:-h )?([^\u0022]+)\u0022",RegexOptions.IgnoreCase))
            links.Add(a.Groups[1].Value);
        return send(Packet(25,m.Id,html,0));
    }
    async Task Talk(Hero h,Mob m,string? command=null)
    {
        if(m.Distance(h)>230||Math.Abs(m.Z-h.Z)>180||m.T.Hostile){await send([31]);return;}
        var available=scripts.Where(q=>q!=tutorial||TutorialEnabled).Where(q=>q.Starts.Contains(m.T.Id)||
            ((q.First.Contains(m.T.Id)||q.Talk.Contains(m.T.Id))&&Active(q))).ToList();
        if(command==null)
        {
            string body=string.Join("<br>",available.Select(q=>$"<a action=\"bypass Script {q.Name}\">{q.Title}</a>"));
            await Html(m,$"<html><body>{WebUtility.HtmlEncode(m.T.Name)}<br>{body}</body></html>");
            return;
        }
        if(command.StartsWith("Script AllianceMaster create_ally ",StringComparison.Ordinal)&&links.Remove("Script AllianceMaster create_ally $name"))links.Add(command);
        if(command.StartsWith("Script ClanMaster create_clan ",StringComparison.Ordinal)&&links.Remove("Script ClanMaster create_clan $name"))links.Add(command);
        if(command.StartsWith("Script ClanMaster ",StringComparison.Ordinal))
        {
            var fields=command.Split(' ');
            if(fields.Length is 4 or 5&&fields.Skip(3).All(v=>Regex.IsMatch(v,@"^-?[A-Za-z0-9]{1,16}$")))
            {
                var suffix=fields[2] switch{
                    "create_academy" or "change_clan_leader" when fields.Length==4=>" $name",
                    "create_royal" or "create_knight" or "assign_subpl_leader" when fields.Length==5=>" $name $lname",
                    "rename_pledge" when fields.Length==5=>" "+fields[3]+" $name",_=>null};
                if(suffix!=null&&links.Remove("Script ClanMaster "+fields[2]+suffix))links.Add(command);
            }
        }
        if(!links.Remove(command)){await send([31]);return;}
        if(m.T.Id==32566&&command=="Script SecretAreaInTheKeucereusFortress1")command="Script SecretArea enter";
        var parts=command.Split(' ',3);
        if(parts.Length<2||parts[0]!="Script"){await send([31]);return;}
        var quest=available.Find(q=>q.Name==parts[1]);
        if(quest==null){await send([31]);return;}
        // The first answer is the greeting; the same link on that greeting asks for the talk itself.
        bool greet=welcomed!=(m.Id,quest);welcomed=greet&&parts.Length==2?(m.Id,quest):default;
        if(await Answer(h,m.T.Id,m.Id,scene.Wrap(m),quest,parts,greet) is {} html)await Html(m,html);
    }
    /// <summary>Runs one step of a quest dialog and finds the page to show. Null when the character left instead.</summary>
    (int Unit,Quest? Script) welcomed;
    async Task<string?> Answer(Hero h,int species,int objectId,Npc unit,Quest quest,string[] parts,bool greet)
    {
        tutorial.Page=null;
        int old=h.Level;
        string? page=parts.Length==2?(greet&&quest.First.Contains(species)?quest.onFirstTalk(unit,player):quest.onTalk(unit,player)):quest is (Q00457_LostAndFound or Q00693_DefeatingDragonkinRemnants)&&parts[2]=="openQuest"?quest.onTalk(unit,player):quest.onEvent(parts[2],unit,player);
        if(quest==tutorial&&tutorial.Page!=null)page=tutorial.Page;
        await FlushScene();
        await Update(h,old);
        string html="<html><body>"+WebUtility.HtmlEncode(page??"Done.")+"</body></html>";
        if(page==null&&quest is NpcScript&&parts.Length==2)page=species+".htm";
        if(page!=null&&Regex.IsMatch(page,@"^[a-zA-Z0-9_.-]+\.html?$"))
        {
            string path=Path.Combine(AppContext.BaseDirectory,"Data","dialog",quest.Name,page);
            if(File.Exists(path))html=File.ReadAllText(path).Replace("%objectId%",objectId.ToString());
        }
        if(player.Destination!=null){Stop();target=null;if(page==null)return null;}
        if(quest is Q00693_DefeatingDragonkinRemnants&&page=="32527-00.html")html=html.Replace("Script Q00693_DefeatingDragonkinRemnants\"", "Script Q00693_DefeatingDragonkinRemnants openQuest\"");
        if(quest is Q00457_LostAndFound&&page=="32759.html")html=html.Replace("Script Q00457_LostAndFound\"", "Script Q00457_LostAndFound openQuest\"");
        if(page?.TrimStart().StartsWith("<html",StringComparison.OrdinalIgnoreCase)==true)
            html=page.Replace("%objectId%",objectId.ToString());
        return html;
    }
    public async Task<bool> Handle(Hero h,ClientPackets op,BinaryReader r,long now)
    {
        Bind(h,now);
        if(Shared(h,op,r,now))return true;
        if(op==ClientPackets.SAY2){
            string message=r.Text(256);
            if(!scene.IslandScripts.Command(player,scene.Hellbound,message))return false;
            await Update(h,h.Level);return true;
        }
        if(op is ClientPackets.REQUEST_TUTORIAL_CLIENT_EVENT or ClientPackets.REQUEST_TUTORIAL_QUESTION_MARK or ClientPackets.REQUEST_TUTORIAL_PASS_CMD_TO_SERVER or ClientPackets.REQUEST_TUTORIAL_LINK_HTML)
        {
            string message=op switch{
                ClientPackets.REQUEST_TUTORIAL_CLIENT_EVENT=>"CE:"+r.ReadInt32(),
                ClientPackets.REQUEST_TUTORIAL_QUESTION_MARK=>"QM:"+r.ReadInt32(),
                ClientPackets.REQUEST_TUTORIAL_PASS_CMD_TO_SERVER=>"TC:"+r.Text(128),
                _=>"TL:"+r.Text(128)};
            if(player.P.Stages.GetValueOrDefault(255)>0&&Regex.IsMatch(message,@"^(?:CE|QM|TC|TL):(?:tutorial_close_|[a-zA-Z]{2})?[0-9]{1,9}$")){
                tutorial.onEvent(message,null!,player);
                await Update(h,h.Level);
            }
            return true;
        }
        if(op==ClientPackets.REQUEST_ACTION_USE&&r.ReadInt32()==0){
            tutorial.Notify(player,8388608);await Update(h,h.Level);return true;
        }
        if(op==ClientPackets.REQUEST_RESTART_POINT&&Dead)
        {
            Heal(h);await send(Packet(1,h.Id));await ShowSelf(h);return true;
        }
        if(Dead&&op!=ClientPackets.REQUEST_RESTART){await send([31]);return true;}
        switch(op)
        {
            case ClientPackets.USE_ITEM:
                int oid=r.ReadInt32();
                var item=h.Progress.Bag.Find(oid);
                if(item!=null&&Q00350_EnhanceYourWeapon.Crystals.ContainsKey(item.Id))
                {
                    if(target==null||!target.T.Hostile||target.Hp<=0||target.Distance(h)>300||
                       now<cast||now<crystalReuse||mp<26||player.isAffectedBySkill(6148)||!h.Progress.Bag.ContainsKey(item.Id))
                    {await send([31]);return true;}
                    crystalTarget=target;crystalReuse=now+3000;cast=now+1200;mp-=26;
                    await send(Packet(24,h.Id,1,11,mp));
                    await send(Packet(72,h.Id,target.Id,2096,1,1200,3000,h.X,h.Y,h.Z,0,target.X,target.Y,target.Z));
                    return true;
                }
                if(item!=null&&NpcBuffersData.Items.ContainsKey(item.Id))
                {
                    if(scripts.OfType<NpcBuffers>().Single().Use(player,item.Id))await Update(h,h.Level);
                    else await send([31]);
                    return true;
                }
                if(item?.Id is 13277 or 13278&&scene.Estates.Refuel(player,item.Id)){await Update(h,h.Level);return true;}
                if(item?.Id==9672)
                {
                    if(now<cast||target==null||target.Hp<=0||target.Distance(h)>40||target.T.Id is <22349 or >22353||
                       nearby.GetValueOrDefault(target.Id)!=target||h.Progress.Bag.GetValueOrDefault(9672)<1){await send([31]);return true;}
                    h.Progress.Grant(9672,-1);
                    bottleTarget=target;bottleDue=now+500;cast=now+3000;
                    await send(Packet(72,h.Id,target.Id,2359,1,500,3000,h.X,h.Y,h.Z,0,target.X,target.Y,target.Z));
                    await Update(h,h.Level);return true;
                }
                if(item?.Id is 6643 or 6644)
                {
                    if(target!=null&&target.Hp>0&&target.Distance(h)<=400&&nearby.GetValueOrDefault(target.Id)==target&&
                       scripts.OfType<FeedableBeasts>().Any(q=>q.SkillSeen.Contains(target.T.Id))&&h.Progress.Bag.GetValueOrDefault(item.Id)>0)
                    {
                        h.Progress.Grant(item.Id,-1);
                        SkillSeen(target,item.Id-4455,1);
                        await Update(h,h.Level);
                    }
                    else await send([31]);
                    return true;
                }
                if(item?.Id==15487&&h.Progress.Bag.GetValueOrDefault(15487)>0){SkillSeen(null,9060,1);return true;}
                if(item?.Id==9688)
                {
                    if(now<cast||bombTarget!=null||target==null||target.Hp<=0||target.Distance(h)>150||
                       !scripts.OfType<Ballista>().Any(script=>script.SkillSeen.Contains(target.T.Id))||
                       h.Progress.Bag.GetValueOrDefault(9688)<1)
                    {
                        await send([31]);
                        return true;
                    }
                    bombTarget=target;
                    cast=now+5000;
                    h.Progress.Grant(9688,-1);
                    await send(Packet(72,h.Id,target.Id,2342,1,5000,0,h.X,h.Y,h.Z,0,target.X,target.Y,target.Z));
                    await Update(h,h.Level);
                    return true;
                }
                var handler=item==null?null:scripts.FirstOrDefault(q=>q.ItemTalk.Contains(item.Id));
                if(item!=null&&handler!=null&&h.Progress.Bag.GetValueOrDefault(item.Id)>0)
                {
                    string? result=handler.onItemTalk(new Item(item.Id),player);
                    await Update(h,h.Level);
                    if(result!=null)
                    {
                        var path=Path.Combine(AppContext.BaseDirectory,"Data","dialog",handler.Name,Path.GetFileName(result));
                        string body=File.Exists(path)?File.ReadAllText(path):"<html><body>"+WebUtility.HtmlEncode(result)+"</body></html>";
                        await send(Packet(25,0,body,0));
                    }
                }
                else if(ToggleWeapon(h,oid))await Update(h,h.Level);
                else await send([31]);
                break;
            case ClientPackets.REQUEST_QUEST_LIST:await send(Journal(h));break;
            case ClientPackets.REQUEST_TARGET_CANCELD:
                Stop();target=null;await Lower(h);await send(Packet(36,h.Id,h.X,h.Y,h.Z,0));break;
            case ClientPackets.REQUEST_BYPASS_TO_SERVER:
                if(target!=null)await Talk(h,target,r.Text(512));else await send([31]);
                break;
            case ClientPackets.ACTION:
            case ClientPackets.ATTACK:
            case ClientPackets.ATTACK_REQUEST:
                if(!nearby.TryGetValue(r.ReadInt32(),out var m)||m.Hp<=0){await send([31]);break;}
                bool second=target==m;
                Stop();target=m;if(avatar!=null)avatar.Target=null;
                await send(Packet(185,m.Id,(short)(h.Level-m.T.Level),0));
                await send(Packet(35,h.Id,m.Id,h.X,h.Y,h.Z,0));
                await send(Health(m.Id,m.Hp,m.T.Hp));
                if(!second&&op==ClientPackets.ACTION)break;
        if(m.T.Id is >=36572 and <=36580&&m.Distance(h)<=100&&scene.Estates.Battle.Take(player,scene.Wrap(m))){await FlushScene();break;}
                if(!m.T.Hostile&&!m.EscortTarget){await Talk(h,m);break;}
                if(avatar is {Sitting:true} or {Stall:not null}||player.isTransformed()&&player.P.Shape is {CanAttack:false}){await send([31]);break;}
                if(m.Distance(h)>Arm(m.T.Radius)){if(!Pursue(h,new(m.Id,Place(m),Arm(m.T.Radius)-5,W.Shots.Reach(player.P),Repeat(ClientPackets.ATTACK,m.Id)),now))await send([31]);break;}
                if(Math.Abs(h.Z-m.Z)>180){await send([31]);break;}
                if(avatar is {} eyes&&!W.GeoEngine.getInstance().canSeeTarget(h.X,h.Y,h.Z,m.X,m.Y,m.Z,eyes.InstanceId)){eyes.sendPacket(SystemMessageId.CANNOT_SEE_TARGET);await send([31]);break;}
                Halt(h);
                attacking=true;if(avatar==null)await send(Packet(37,h.Id));else{avatar.FightUntil=W.GameWorld.Now+STANCE;Pose(h);}await Tick(h,now);break;
            case ClientPackets.REQUEST_MAGIC_SKILL_USE:
                if(player.isAffectedBySkill(6148)){await send([31]);return true;}
                int id=r.ReadInt32();SkillLog.Note(h.Id,"FLOW session");
                if(id is 844 or 845 or 847){await OutpostCast(h,id,now);break;}
                await BeginOwnSkill(h,id,now);break;
            default:return false;
        }
        return true;
    }
}
