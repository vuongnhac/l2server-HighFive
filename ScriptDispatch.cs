using HighFiveQuests;
using static Wire;
internal sealed partial class Adventure
{
    internal void ConnectSigns(SevenSigns signs,SeedOfInfinity seed,ScriptGlobals globals)
    {
        scene.Signs=signs;
        scene.Seed=seed;
        scene.Globals=globals;
        scene.Estates=player.Clans??scene.Estates;
        signs.Register(player.getObjectId(),player.P);
    }
    internal Player Actor=>player;
    readonly HashSet<(Quest Script,int Unit,bool Sight)> entered=[];
    Quest[] observers=[];
    bool Watch(Hero h,long now)
    {
        bool changed=false;
        player.FacingX=facingX;player.FacingY=facingY;
        var present=new HashSet<(Quest,int,bool)>();
        foreach(var q in observers)
        {
            if(!Active(q))continue;
            foreach(var m in nearby.Values)
            {
                if(m.Hp<=0||Math.Abs(h.Z-m.Z)>400)continue;
                bool seen=q.Sight.Contains(m.T.Id)&&m.Distance(h)<=(q is DaggerBackAttack?100:1000);
                bool close=q.Proximity.Contains(m.T.Id)&&m.Distance(h)<=(q is TarBeetle?300:m.T.Aggro>0?m.T.Aggro:400);
                if(seen&&present.Add((q,m.Id,true))&&!entered.Contains((q,m.Id,true)))
                {
                    q.onCreatureSee(scene.Wrap(m),player);changed=true;
                }
                if(close&&present.Add((q,m.Id,false))&&!entered.Contains((q,m.Id,false)))
                {
                    scene.Wrap(m).setTarget(player);q.onAggroRangeEnter(scene.Wrap(m),player,false);changed=true;
                }
            }
        }
        entered.Clear();entered.UnionWith(present);
        foreach(var cast in scene.Casts.Where(x=>x.Due<=now).ToArray())
        {
            scene.Casts.Remove(cast);
            if(cast.Source.isDead())continue;
            if(cast.Source.Body is {} caster)
            {
                switch(cast.Spell.Id)
                {
                    case >=6367 and <=6369 when cast.Target is Player recipient:recipient.Plasma.Apply(cast.Spell);changed=true;break;
                    case >=4551 and <=4554 when cast.Target is Player sick:sick.Auras.Apply(cast.Spell,now);changed=true;break;
                    case 4020 or 4024 or 4516 when cast.Target is Npc patient&&!patient.isDead():
                        patient.setCurrentHpMp((int)patient.getCurrentHp()+(cast.Spell.Id==4516?5600:10846),patient.getCurrentMp());
                        changed=true;break;
                    case 4063 when cast.Target is Player victim:victim.Effects[4063]=now+120000;changed=true;break;
                    case 5435 when cast.Target is Player struck&&caster.Distance(h)<=900&&Random.Shared.Next(100)<90:struck.Effects[5435]=now+1000;changed=true;break;
                    case 4361 or 4362 or 4364 or 4365 when cast.Target is Player blessed:blessed.Auras.Apply(cast.Spell,now);changed=true;break;
                    case 5256 when cast.Target is Player marked:marked.Effects[5256]=now+30000;changed=true;break;
                    case 4632:caster.PainLevel=cast.Spell.Level;break;
                    case 6869 when !Dead&&caster.Distance(h)<=1000:SpellDamage(caster,250);changed=true;break;
                    case 6872 when !Dead&&caster.Distance(h)<=200:SpellDamage(caster,12670);changed=true;break;
                    case 6823:caster.ReflectUntil=now+30000;break;
                    case 6824 when !Dead&&cast.Target==player:SpellDamage(caster,219);changed=true;break;
                    case 6825 when !Dead&&cast.Target==player:
                        SpellDamage(caster,cast.Spell.Level==1?122:146);
                        player.ApplyWound(6825,now,8000,4000,cast.Spell.Level==1?100:120);
                        changed=true;break;
                    case 4243 when !Dead&&cast.Target==player:
                        player.ApplyWound(4243,now,3600000,5000,98);changed=true;break;
                    case 6326 when !Dead&&caster.Distance(h)<=200:SpellDamage(caster,20531);changed=true;break;
                    case 6833 when !Dead&&caster.Distance(h)<=200:SpellDamage(caster,6960);changed=true;break;
                    case 6834 when !Dead&&cast.Target==player:SpellDamage(caster,182);changed=true;break;
                    case 6757 when !Dead&&caster.Distance(h)<=900&&Random.Shared.Next(100)<80:
                        slowUntil=now+15000;changed=true;break;
                    case 4065 when caster.T.Id is 21432 or 21433:
                        caster.Hp=Math.Min(caster.T.Hp,caster.Hp+(cast.Spell.Level==9?826:743));
                        scene.Out.Add(Health(caster.Id,caster.Hp,caster.T.Hp));changed=true;break;
                    case 6752:caster.Hp=caster.T.Hp;scene.Out.Add(Health(caster.Id,caster.Hp,caster.T.Hp));break;
                    case 6755 when !Dead&&caster.Distance(h)<=200: SpellDamage(caster,100);changed=true;break;
                    case 4614 when !Dead&&caster.Distance(h)<=150: SpellDamage(caster,cast.Spell.Level switch{8=>328,9=>348,_=>364});changed=true;break;
                    case 5528:cast.Source.doDie(null);changed=true;break;
                    case 6842:caster.EnhanceLevel=cast.Spell.Level;caster.EnhanceUntil=now+300000;break;
                    case 6915:caster.AcumenUntil=now+600000;break;
                }
            }
            foreach(var q in scripts.Where(q=>q.Finished.Contains(cast.Source.Id)&&Active(q)))
            {q.onSpellFinished(cast.Source,player,cast.Spell);changed=true;}
        }
        return changed;
    }
    void SpellDamage(Mob source,int power)
    {
        int damage=Damage(source.AttackPower(scene.Now)+power,50+player.getLevel()*3,false);
        hp=Math.Max(0,hp-damage);
        scene.Out.Add(Health(player.getObjectId(),hp,TopHp));
        if(Dead){Stop();scene.Out.Add(Packet(0,player.getObjectId(),1,new int[6]));}
    }
    void SkillSeen(Mob? victim,int id,int level)
    {
        List<object> targets=victim==null?[player]:[scene.Wrap(victim)];
        foreach(var q in scripts.Where(q=>q.SkillSeen.Count>0&&Active(q)))
        foreach(var unit in nearby.Values)
        {
            if(unit.Hp<=0||!q.SkillSeen.Contains(unit.T.Id)||LocationUtil.Distance(new(unit.X,unit.Y,unit.Z),player.Position,true)>1000)continue;
            if(id==932&&unit!=victim)continue;
            q.onSkillSee(scene.Wrap(unit),player,new(id,level),targets,false);
        }
    }
    internal void Snapshot(Hero h)
    {
        player.Hp=hp;player.Mp=mp;
        player.MaxHp=TopHp;player.MaxMp=TopMp;
        NoticeDeath();
    }
    readonly ScriptScene scene=new();
    readonly ZoneWatcher zones=new();
    Quest[] zoneScripts=[];
    readonly Quest[] scripts=Quest.All.Concat(NpcScript.Dialogs)
        .Select(q=>(Quest)Activator.CreateInstance(q.GetType(),true)!).ToArray();
    void Bind(Hero h,long now)
    {
        Snapshot(h);scene.Now=now;scene.InstanceId=player.getInstanceId();
        player.Fighting=attacking||nearby.Values.Any(m=>m.Aggro);
        self=h;player.Position=new(h.X,h.Y,h.Z);Mirror();
    }
    bool Active(Quest q)=>q is AbstractSagaQuest&&player.Group?.Members.Any(m=>m.P.Stages.GetValueOrDefault(q.Id)>0)==true||q is NpcScript||q is TerritoryWarSuperClass&&player.P.War.Side>0||player.P.Stages.GetValueOrDefault(q.Id)>0;
    void SpawnHooks(Mob m)
    {
        NoRandomActivity.OnSpawn(m);
        if(m.Home.Leader!=0&&scene.Wrap(m).getLeader()?.getInt("minions",1)==0){scene.Wrap(m).deleteMe();return;}
        foreach(var script in scripts.Where(s=>s.Spawns.Contains(m.T.Id)&&(m.Temporary||s is not (RandomSpawn or RagnaOrcCommander or RagnaOrcHero or RagnaOrcSeer or GraveRobbers))))
            script.onSpawn(scene.Wrap(m));
    }
    async Task FlushScene()
    {
        foreach(var n in scene.Units.Values.ToArray())
        {
            var m=n.Body!;
            if(n.Removed)
            {
                scene.Forget(m.Id);
                if(nearby.Remove(m.Id))
                {
                    if(target==m){Stop();target=null;}
                    await send(Packet(8,m.Id,0));
                    if(!m.Temporary)cooldown[m.Id]=m.NoRespawn?long.MaxValue:scene.Now+m.Home.Delay;
                }
            }
            else if(m.Id>=0x40000000&&(n.InstanceId!=scene.InstanceId||LocationUtil.Distance(n.getLocation(),player.Position,true)>1800))
            {
                if(nearby.Remove(m.Id))
                {
                    if(target==m){Stop();target=null;}
                    await send(Packet(8,m.Id,0));
                }
            }
            else if(m.Id>=0x40000000&&nearby.TryAdd(m.Id,m))
            {
                SpawnHooks(m);
                await send(m.Info());
                if(m.Aggro)await send(Packet(37,m.Id));
            }
        }
        foreach(var packet in scene.Out)await send(packet);
        scene.Out.Clear();
    }
    async Task Duel(Npc n,long now)
    {
        if(n.Removed||n.Body is not {Hp:>0} a||a.Next>now||a.Aggro||
           n.Rival is not {Removed:false,Body:{Hp:>0} b})return;
        a.Next=now+1250;
        int damage=Damage((int)a.AttackPower(now),b.T.Defense,false);
        b.Hp=Math.Max(0,b.Hp-damage);
        await send(Hit(a.Id,b.Id,damage,false,a.X,a.Y,a.Z,b.X,b.Y,b.Z));
        await send(Health(b.Id,b.Hp,b.T.Hp));
        if(b.Hp==0){Servitors.Defeat(n,n.Rival);n.Rival.deleteMe();await send(Packet(0,b.Id,new int[7]));}
    }
}
