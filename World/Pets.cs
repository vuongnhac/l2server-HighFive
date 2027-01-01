using HighFiveQuests;
using static Wire;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>A creature that serves one player: a pet called with its collar or a servitor called with a skill.</summary>
internal abstract class Summon:Npc
{
    internal const int FAR=4000,CONTROL_GAP=20,ATTACK_RANGE=3000;
    /// <summary>Creatures that only keep company and never fight.</summary>
    static readonly HashSet<int> peaceful=[12564,12621,..Enumerable.Range(14702,35)];
    internal readonly Player Owner;
    public override bool isInvul()=>base.isInvul()||Owner.isSpawnProtected()||Owner.isTeleportProtected();
    /// <summary>The session's quests know the creature by this handle.</summary>
    internal bool Gone;
    /// <summary>Loaded beast shots.</summary>
    internal int Loaded;
    long lastFight=-15000;
    internal SummonAI AI=>(SummonAI)Brain!;
    protected Summon(Player owner,Species species):base(species)
    {
        Owner=owner;Brain=new SummonAI(this);setUndying(false);
        InstanceId=owner.InstanceId;Heading=owner.Heading;Running=true;
    }
    /// <summary>1 for servitors, 2 for pets.</summary>
    internal abstract int Type {get;}
    internal abstract int Soulshots {get;}
    internal abstract int Spiritshots {get;}
    internal virtual string Called=>"";
    internal virtual int Fed=>0;
    internal virtual int MaxFed=>0;
    internal virtual long Sp=>0;
    internal virtual (long Now,long This,long Next) Experience=>(0,0,0);
    internal virtual int Burden=>0;
    internal virtual int MaxBurden=>0;
    internal virtual int Weapon=>getRightHandItem();
    internal virtual int Armor=>0;
    internal virtual bool Hungry=>false;
    /// <summary>A starving pet does not listen.</summary>
    internal virtual bool Unwilling=>false;
    internal bool Betrayed=>Effects.Has(EffectFlag.BETRAYED);
    internal bool SiegeWeapon=>T.Race=="SIEGE_WEAPON";
    internal bool Mountable=>PetRides.TypeOf(getId())!=MountType.NONE;
    internal bool Passive=>peaceful.Contains(getId());

    public override bool isSummon()=>true;
    public override bool isPlayable()=>true;
    public override bool isAttackable()=>false;
    public override bool isMonster()=>false;
    public override Player? asPlayer()=>Owner;
    public override Player? getOwner()=>Owner;
    public override bool isInCombat()=>GameWorld.Now-lastFight<15000;
    public override int getClanId()=>Owner?.getClanId()??0;
    public override bool isInCategory(CategoryType type)=>HighFiveQuests.Player.InCategory(type.ToString(),getId());
    public override bool isAutoAttackable(Creature? by)=>by!=null&&by!=this&&by.asPlayer()!=Owner&&Owner.isAutoAttackable(by);
    public override void sendPacket(ServerPacket packet)=>Owner?.sendPacket(packet);
    public override void sendPacket(M id)=>Owner?.sendPacket(id);
    /// <summary>Companions follow orders; anger is nothing they keep.</summary>
    public override void addDamageHate(Creature? who,long damage,long threat){}
    internal void Fought(){lastFight=GameWorld.Now;Owner.FightUntil=Math.Max(Owner.FightUntil,GameWorld.Now+15000);}
    internal double Resistance(string basic)=>basic switch{"STR"=>T.Str,"DEX"=>T.Dex,"CON"=>T.Con,"INT"=>T.Int,"WIT"=>T.Wit,"MEN"=>T.Men,_=>0};

    // Life
    /// <summary>Steps into the world beside its master.</summary>
    internal void Enter(int x,int y,int z)
    {
        // Never inside a wall.
        var at=GeoEngine.getInstance().getValidLocation(Owner.X,Owner.Y,Owner.Z,x,y,z,Owner.InstanceId);
        X=at.getX();Y=at.getY();InstanceId=Owner.InstanceId;Z=Settle(X,Y,at.getZ()+Beside(Owner)-Owner.Z);Heading=Owner.Heading;SpawnTime=GameWorld.Now;
        Owner.Beast=this;
        GameWorld.Current.Add(this);
        Owner.Post(PetPackets.Info(this,true));
        PetPackets.Party(this,p=>p.Post(PetPackets.Window(ServerPackets.EX_PARTY_PET_WINDOW_ADD,this)),false);
        Owner.Session.Companion(this,"spawn",null);
        AI.setIntentionActive();
    }
    /// <summary>Called on every beat of the world while the master is around.</summary>
    internal virtual void Keep()
    {
        if(Gone||!Present)return;
        if(InstanceId==Owner.InstanceId&&calculateDistance2D(Owner)<=FAR&&Math.Abs(Z-Owner.Z)<=FAR)return;
        if(isDead())return;
        Rejoin();
    }
    internal void Rejoin()
    {
        abortCast();abortAttack();Destination=null;
        GameWorld.Current.Remove(this);
        var at=GeoEngine.getInstance().getValidLocation(Owner.X,Owner.Y,Owner.Z,Owner.X+Rnd.get(-60,60),Owner.Y+Rnd.get(-60,60),Owner.Z,Owner.InstanceId);
        X=at.getX();Y=at.getY();InstanceId=Owner.InstanceId;Z=Settle(X,Y,at.getZ()+Beside(Owner)-Owner.Z);
        GameWorld.Current.Add(this);AI.setIntentionActive();
    }
    public override void teleToLocation(int x,int y,int z,int heading,int offset)
    {
        base.teleToLocation(x,y,z,heading,offset);AI.setIntentionActive();
    }
    /// <summary>Leaves the world. What has to outlast it is written down first.</summary>
    internal virtual void Unsummon(bool quiet=false)
    {
        if(Gone)return;
        Gone=true;
        abortCast();
        PetPackets.Party(this,p=>p.Post(PetPackets.WindowGone(this)),true);
        GameWorld.Current.Remove(this);Removed=true;setDecayed(true);
        DecayTask?.cancel(false);Effects.stopAllEffects();GameWorld.Current.Forget(this);
        Owner.Post(Wired.Plain(ServerPackets.PET_DELETE,Type,ObjectId));
        if(Owner.Beast==this)Owner.Beast=null;
        Owner.Session.Companion(this,"gone",null);
        if(!quiet)BeastShots.StopAll(Owner);
        Owner.Changed();
    }
    public override void unSummon(Player? owner)=>Unsummon();
    public override bool deleteMe(){Unsummon();return true;}
    protected List<KeptBuff> Buffs()=>!PlayerConfig.SUMMON_STORE_SKILL_COOLTIME?[]:Effects.Active.Where(b=>!b.getSkill().isToggle()&&b.Until!=long.MaxValue&&b.getTime()>0).Select(b=>new KeptBuff(b.getSkill().getId(),b.getSkill().Rank,b.getTime())).ToList();
    protected void Restore(List<KeptBuff> kept)
    {
        foreach(var b in kept)if(SkillData.getInstance().getSkill(b.Id,b.Rank) is {} s)Effects.Add(new(this,this,s,GameWorld.Now+b.Seconds*1000L));
        kept.Clear();
    }
    internal override void ReduceHp(double amount,Creature? attacker,Skill? skill,bool overTime)
    {
        if(isDead()||Gone||isInvul()||amount<=0)return;
        Fought();
        if(attacker!=null&&attacker!=this&&!overTime)Owner.sendPacket(new SystemMessage(M.C1_HAS_RECEIVED_S3_DAMAGE_FROM_C2).addNpcName(this).addString(attacker.getName()).addInt((int)amount));
        base.ReduceHp(amount,attacker,skill,overTime);
        if(isDead()||Gone||attacker==null)return;
        Owner.Session.Companion(this,"hurt",attacker);
        AI.Evade(attacker);
    }
    public override bool doDie(Creature? killer)
    {
        if(isDead()||Gone)return false;
        // Whoever was after the creature turns to its master.
        foreach(var n in World.getVisibleObjectsInRange<Npc>(this,2000))
            if(n.Hate.Remove(this,out var grudge)&&n.isAttackable()&&grudge.Hate>0)n.addDamageHate(Owner,0,grudge.Hate);
        if(killer is Npc beast&&beast.isAttackable())beast.addDamageHate(Owner,0,500);
        base.doDie(killer);killer?.asPlayer()?.onKillUpdatePvPKarma(this);
        Owner.Session.Companion(this,"killed",killer);
        Publish();return true;
    }
    public override void onDecay(){if(!Gone)Unsummon();}
    /// <summary>Tells the master what a blow or a spell did.</summary>
    internal void Report(Creature target,double damage,bool critical)
    {
        if(target==Owner)return;
        if(critical)Owner.sendPacket(Type==1?M.SUMMONED_MONSTER_S_CRITICAL_HIT:M.PET_S_CRITICAL_HIT);
        if(target.isInvul())Owner.sendPacket(M.THE_ATTACK_HAS_BEEN_BLOCKED);
        else Owner.sendPacket(new SystemMessage(M.C1_HAS_DONE_S3_POINTS_OF_DAMAGE_TO_C2).addNpcName(this).addString(target.getName()).addInt(Java.Int(damage)));
    }

    // What the client is told
    public override void broadcastStatusUpdate(){base.broadcastStatusUpdate();if(Present&&!Gone)Publish();}
    internal void Publish()
    {
        if(Owner==null||Gone||!Present)return;
        Owner.Post(PetPackets.Status(this));
        PetPackets.Party(this,p=>p.Post(PetPackets.Window(ServerPackets.EX_PARTY_PET_WINDOW_UPDATE,this)),false);
    }
    internal void ShowBuffs()
    {
        if(Owner==null||!Present)return;
        List<object> fields=[Type==1?2:1,ObjectId,Effects.Active.Count];
        foreach(var b in Effects.Active)fields.AddRange([b.getSkill().getId(),(short)b.getSkill().getLevel(),b.Until==long.MaxValue?-1:b.getTime()]);
        var packet=Wired.Plain(ServerPackets.PARTY_SPELLED,[..fields]);
        PetPackets.Party(this,p=>p.Post(packet),true);
    }
    internal override IEnumerable<byte[]> Appearance(Player viewer)
    {
        if(viewer==Owner)yield return PetPackets.Info(this,false);
        else
        {
            yield return PetPackets.Stranger(this,viewer);
            yield return new RelationChanged(this,Owner,Owner.getRelation(viewer),isAutoAttackable(viewer)).Encode();
        }
        if(Destination is {} go)yield return Packets.MoveToLocation(ObjectId,go.getX(),go.getY(),go.getZ(),X,Y,Z);
    }

    // Orders
    /// <summary>Whether the creature listens to its master at the moment.</summary>
    internal bool Obeys(bool tell=true)
    {
        M? why=Unwilling||Betrayed?M.YOUR_PET_SERVITOR_IS_UNRESPONSIVE_AND_WILL_NOT_OBEY_ANY_ORDERS:isPet()&&getLevel()-Owner.getLevel()>CONTROL_GAP?M.YOUR_PET_IS_TOO_HIGH_LEVEL_TO_CONTROL:null;
        if(why is {} m&&tell)Owner.sendPacket(m);
        return why==null;
    }
    internal static new bool Allied(Player a,Player b)=>a.getSiegeState()!=0&&a.isInsideZone(ZoneId.SIEGE)&&b.isInsideZone(ZoneId.SIEGE)&&a.getSiegeState()==b.getSiegeState()
        &&(a.getSiegeState()==2||a.getClan()==b.getClan()||a.getClan()?.AllyId is >0 and var ally&&ally==b.getClan()?.AllyId);
    /// <summary>Whether an attack on the target is allowed; says why when it is not.</summary>
    internal bool CanAttack(Creature? target,bool force)
    {
        if(target==null||target==this||target==Owner||target.isDead())return false;
        if(Passive||!Obeys())return false;
        if(isAttackingDisabled()||target.InstanceId!=InstanceId)return false;
        if(target.asPlayer() is {} foe&&foe!=Owner)
        {
            if(Allied(Owner,foe)){Owner.sendPacket(M.FORCE_ATTACK_IS_IMPOSSIBLE_AGAINST_A_TEMPORARY_ALLIED_MEMBER_DURING_A_SIEGE);return false;}
            if(foe.isInsideZone(ZoneId.PEACE)||Owner.isInsideZone(ZoneId.PEACE)||isInsideZone(ZoneId.PEACE)){Owner.sendPacket(M.YOU_MAY_NOT_ATTACK_THIS_TARGET_IN_A_PEACEFUL_ZONE);return false;}
        }
        if(target is Door door)
        {
            if(!SiegeWeapon||!door.isEnemy()&&!door.AttackableBy(Owner)){Owner.sendPacket(M.INVALID_TARGET);return false;}
        }
        else if(SiegeWeapon&&!Siege.IsCamp(target)){Owner.sendPacket(M.INVALID_TARGET);return false;}
        else if(!(target switch{Npc n and not Summon=>n.isAutoAttackable(Owner)||force&&n.T.Attackable,_=>target.isPlayable()&&(target.asPlayer()!.isAutoAttackable(Owner)||force&&Outlaws.MayForce(Owner,target,false))}))
        {Owner.sendPacket(M.INVALID_TARGET);return false;}
        if(calculateDistance2D(target)>ATTACK_RANGE)
        {
            AI.Following=true;AI.setIntentionActive();Owner.sendPacket(M.YOUR_TARGET_IS_OUT_OF_RANGE);return false;
        }
        return true;
    }
    /// <summary>Lets the creature use one of its skills on what the skill calls for.</summary>
    internal bool UseMagic(Skill? skill,bool force)
    {
        if(skill==null||isDead()||skill.isPassive()||isCastingNow())return false;
        if(!Obeys())return false;
        Creature? on=skill.Target switch{"OWNER_PET"=>Owner,"SELF" or "NONE"=>this,"SUMMON"=>this,_=>skill.Scope is "POINT_BLANK" or "FAN" or "PARTY" or "SQUARE_PB"?this:Target as Creature};
        if(on==null||on.InstanceId!=InstanceId){Owner.sendPacket(M.YOUR_TARGET_CANNOT_BE_FOUND);return false;}
        if(isSkillDisabled(skill)){Owner.sendPacket(M.THAT_PET_SERVITOR_SKILL_CANNOT_BE_USED_BECAUSE_IT_IS_RECHARGING);return false;}
        if(getCurrentMp()<skill.getMpConsume()){Owner.sendPacket(M.NOT_ENOUGH_MP);return false;}
        if(skill.getHpConsume()>0&&getCurrentHp()<=skill.getHpConsume()){Owner.sendPacket(M.NOT_ENOUGH_HP);return false;}
        if(on!=this&&skill.isBad())
        {
            if(on==Owner||!CanAttack(on,force))return false;
        }
        else if(on!=this&&on!=Owner&&on is Npc other&&(other.isMonster()||other.isAutoAttackable(Owner))&&!force){Owner.sendPacket(M.INVALID_TARGET);return false;}
        if(!SkillCaster.checkUseConditions(this,skill))return false;
        AI.Cast(skill,on);return true;
    }
}

/// <summary>An animal bound to a collar. It grows, gets hungry and carries things.</summary>
internal class Pet:Summon
{
    internal readonly ItemStack Collar;
    internal readonly PetRecord Record=null!;
    internal readonly PetKind Kind=null!;
    int servings=int.MaxValue;
    long nextMeal;
    internal static Pet Make(Player owner,ItemStack collar,PetKind kind)
    {
        var species=Zone.Types[kind.Npc];
        return species.Kind=="BabyPet"?new BabyPet(owner,collar,kind):new Pet(owner,collar,kind);
    }
    protected Pet(Player owner,ItemStack collar,PetKind kind):base(owner,Zone.Types[kind.Npc])
    {
        Collar=collar;Kind=kind;
        bool fresh=collar.Beast==null;
        var record=collar.Beast??=PetBook.Born(owner,collar,kind);
        if(kind.FollowsOwnerLevel&&record.Level!=owner.getLevel()){record.Level=Math.Clamp(owner.getLevel(),kind.MinLevel,kind.MaxLevel);record.Xp=kind.XpFor(record.Level);}
        double hp=record.Hp,mp=record.Mp;int fed=record.Fed;
        Record=record;
        Weigh();
        if(fresh){hp=getMaxHp();mp=getMaxMp();fed=MaxFed;}
        // A pet that died in its master's absence comes back with little life left.
        setCurrentMp(mp);setCurrentHp(Math.Max(1,hp));record.Fed=Math.Clamp(fed,0,MaxFed);
        if(fresh)PetBook.Note(owner,collar,record);
        Collar.Enchant=record.Level;nextMeal=GameWorld.Now+10000;
    }
    internal PetLevel Row=>Kind.At(Record.Level);
    internal override int Type=>2;
    public override bool isPet()=>true;
    public override int getLevel()=>Record?.Level??base.getLevel();
    public override string getName()=>Record?.Name??base.getName();
    protected override string ShownName=>Called;
    internal override string Called=>Record?.Name??"";
    internal override int Fed=>Record.Fed;
    internal override int MaxFed=>Row.MaxFed;
    internal override long Sp=>Record.Sp;
    internal override (long,long,long) Experience{get{long low=Kind.XpFor(Record.Level);return (Record.Xp,Math.Min(low,Record.Xp),Kind.XpFor(Record.Level+1));}}
    internal override int Burden=>(int)Math.Min(int.MaxValue,Record.Items.Weight);
    internal override int MaxBurden=>Kind.Load;
    internal override int Soulshots=>Row.Soulshots;
    internal override int Spiritshots=>Row.Spiritshots;
    internal override int Weapon=>Record.Items.Worn(Doll.RHAND)?.Id??0;
    internal override int Armor=>Record.Items.Worn(Doll.CHEST)?.Id??0;
    internal override bool Hungry=>Record.Fed<Kind.HungryLimit/100.0*Row.MaxFed;
    internal override bool Unwilling=>Record.Fed<=0;
    double Gear(string stat)=>Record.Items.Wearing.Sum(i=>i.T?.Stat(stat,0)??0);
    public override double BaseStat(string stat)
    {
        if(Record==null)return base.BaseStat(stat);
        var row=Row;double grown=(Record.Level+89)/100.0,wit=GearData.Bonus("INT",T.Int)*grown;
        double slow=Hungry?.5:1;
        return stat switch
        {
            "maxHp"=>row.Hp*GearData.Bonus("CON",T.Con)+Gear("maxHp"),"maxMp"=>row.Mp*GearData.Bonus("MEN",T.Men)+Gear("maxMp"),
            "pAtk"=>(row.PAtk+Gear("pAtk"))*GearData.Bonus("STR",T.Str)*grown,"mAtk"=>(row.MAtk+Gear("mAtk"))*wit*wit,
            "pDef"=>(row.PDef+Gear("pDef"))*grown,"mDef"=>(row.MDef-(Record.Items.Worn(Doll.NECK)!=null?13:0)+Gear("mDef"))*GearData.Bonus("MEN",T.Men)*grown,
            "pAtkSpd"=>(Record.Items.Worn(Doll.RHAND)?.T?.Stat("pAtkSpd",0) is >0 and var swift?swift*GearData.Bonus("DEX",T.Dex):T.Speed)*slow,"mAtkSpd"=>T.CastSpeed*slow,
            "runSpd" or "walkSpd"=>base.BaseStat(stat)*(Record.Fed<=0?.5:1),"regHp"=>row.HpRegen,"regMp"=>row.MpRegen,_=>base.BaseStat(stat)
        };
    }
    public override void setCurrentHp(double value){base.setCurrentHp(value);if(Record!=null)Record.Hp=getCurrentHp();}
    public override void setCurrentMp(double value){base.setCurrentMp(value);if(Record!=null)Record.Mp=getCurrentMp();}
    internal Skill? Known(int id)=>Kind.SkillLevel(id,Record.Level) is >0 and var level?SkillData.getInstance().getSkill(id,level):null;

    // Growth
    const int SIN_EATER=12564;
    internal void Earn(long xp,long sp)
    {
        if(isDead()||xp<=0&&sp<=0)return;
        xp=(long)Math.Round(xp*(getId()==SIN_EATER?RatesConfig.SINEATER_XP_RATE:RatesConfig.PET_XP_RATE));
        Record.Xp=Math.Min(Record.Xp+xp,Math.Max(Kind.XpFor(Kind.MaxLevel+1),Record.Xp));Record.Sp+=sp;
        Owner.sendPacket(new SystemMessage(M.YOUR_PET_GAINED_S1_EXPERIENCE_POINTS).addLong(xp));
        Settle(true);
    }
    /// <summary>Works out the level the experience is worth.</summary>
    internal void Settle(bool celebrate)
    {
        int level=Kind.LevelFor(Record.Xp);
        if(level!=Record.Level)
        {
            bool up=level>Record.Level;Record.Level=level;Collar.Enchant=level;
            if(up&&celebrate){broadcastPacket(new SocialAction(ObjectId,SocialAction.LEVEL_UP));setCurrentHp(getMaxHp());setCurrentMp(getMaxMp());}
            else {setCurrentHp(getCurrentHp());setCurrentMp(getCurrentMp());}
            Weigh();Owner.Session.Companion(this,"grown",null);broadcastInfo();Owner.Changed();
        }
        PetBook.Note(Owner,Collar,Record);Publish();
    }
    /// <summary>How much of what the master wins the pet takes.</summary>
    internal double Share=>1-Row.OwnerShare;

    // Hunger
    internal override void Keep()
    {
        base.Keep();
        if(Gone||isDead()||GameWorld.Now<nextMeal)return;
        nextMeal=GameWorld.Now+10000;GetHungry();
    }
    void GetHungry()
    {
        var row=Row;int cost=isAttackingNow()?row.FightCost:row.RestCost;
        bool wasEmpty=Record.Fed<=0;
        Feed(-Math.Min(cost,Record.Fed));
        if(Kind.Food.Length==0)
        {
            if(Record.Fed<=0){if(getId()==16050)Owner.P.PkKills=Math.Max(0,Owner.P.PkKills-Rnd.get(1,6));Owner.sendPacket(M.STARVING_GRUMPY_AND_FED_UP_YOUR_PET_HAS_LEFT);Leave();return;}
            if(Hungry)Owner.sendPacket(M.YOUR_PET_IS_VERY_HUNGRY_PLEASE_BE_CAREFUL);
            return;
        }
        if(Hungry&&Kind.Food.Select(Record.Items.Any).FirstOrDefault(f=>f!=null) is {} meal)
        {
            Owner.sendPacket(new SystemMessage(M.YOUR_PET_WAS_HUNGRY_SO_IT_ATE_S1).addItemName(meal.Id));
            PetFood.Eat(this,meal);
        }
        else if(Record.Fed<=0)
        {
            if(wasEmpty&&Rnd.get(100)<30){Owner.sendPacket(M.STARVING_GRUMPY_AND_FED_UP_YOUR_PET_HAS_LEFT);Leave();return;}
            Owner.sendPacket(wasEmpty?M.YOUR_PET_SERVITOR_IS_UNRESPONSIVE_AND_WILL_NOT_OBEY_ANY_ORDERS:M.YOUR_PET_IS_STARVING_AND_WILL_NOT_OBEY_UNTIL_IT_GETS_IT_S_FOOD_FEED_YOUR_PET);
        }
        else if(Hungry)Owner.sendPacket(M.YOUR_PET_IS_VERY_HUNGRY_PLEASE_BE_CAREFUL);
    }
    internal void Feed(int change)
    {
        bool empty=Record.Fed<=0;
        Record.Fed=Math.Clamp(Record.Fed+change,0,MaxFed);
        if(empty!=Record.Fed<=0&&Present)
        {
            // The client tints a starving animal.
            broadcastPacket(new RawPacket(WorldPackets.Extended(ServerPackets.EX_CHANGE_NPC_STATE,ObjectId,Record.Fed<=0?0x64:0x65)));
            broadcastInfo();
        }
        Publish();
    }
    /// <summary>Runs away for good: the collar is gone and with it the animal.</summary>
    void Leave()
    {
        HandBack();var collar=Collar;Unsummon();
        if(Owner.P.Bag.Take(collar,1)!=null){Owner.sendPacket(new SystemMessage(M.S1_HAS_DISAPPEARED).addItemName(collar.Id));Owner.Changed();}
    }

    // The pack on its back
    internal void Weigh()
    {
        if(Record==null)return;
        double share=Kind.Load<=0?0:(double)Record.Items.Weight/Kind.Load;
        int level=share<.5?0:share<.666?1:share<.8?2:share<1?3:4;
        if(level==servings)return;
        servings=level;
        if(level==0)Skills.Remove(4270);else if(SkillData.getInstance().getSkill(4270,level) is {} s)Skills[4270]=s;
        Effects.Passives=null;setOverloaded(share>=1);if(Present)broadcastInfo();
    }
    /// <summary>Gives everything it carries back to the master.</summary>
    internal void HandBack()
    {
        var bag=Record.Items;
        foreach(int slot in bag.Wearing.Select(i=>i.Slot).ToArray())bag.Strip(slot);
        foreach(var i in bag.Items.ToArray())if(bag.Take(i,i.Count) is {} all)Owner.P.Bag.Put(all);
        Weigh();Owner.Changed();
    }
    public override bool doDie(Creature? killer)
    {
        if(!base.doDie(killer))return false;
        if(!(isInsideZone(ZoneId.PVP)&&!isInsideZone(ZoneId.SIEGE))&&!Owner.isInDuel())
        {
            // Java: -0.07 * level + 6.5 percent of the level, of which pets lose three tenths.
            double percent=Math.Max(0,-.07*Record.Level+6.5)*.3;
            Record.XpBeforeDeath=Record.Xp;
            Record.Xp=Math.Max(0,Record.Xp-(long)((Kind.XpFor(Record.Level+1)-Kind.XpFor(Record.Level))*percent/100));
            Settle(false);
        }
        Owner.sendPacket(M.THE_PET_HAS_BEEN_KILLED_IF_YOU_DON_T_RESURRECT_IT_WITHIN_24_HOURS_THE_PET_S_BODY_WILL_DISAPPEAR_ALONG_WITH_ALL_THE_PET_S_ITEMS);
        DecayTask?.cancel(false);DecayTask=ThreadPool.schedule(onDecay,86400000);
        return true;
    }
    public override void onDecay(){if(!Gone)Leave();}
    internal void Revive(double percent)
    {
        if(!isDead())return;
        doRevive();
        if(Record.XpBeforeDeath>Record.Xp)Record.Xp+=(long)Math.Round((Record.XpBeforeDeath-Record.Xp)*percent/100);
        Record.XpBeforeDeath=0;Settle(false);AI.setIntentionActive();broadcastInfo();Publish();
    }
    internal override void Unsummon(bool quiet=false)
    {
        if(Gone)return;
        bool dead=isDead();
        Record.Hp=dead?0:getCurrentHp();Record.Mp=getCurrentMp();Record.Buffs=dead?[]:Buffs();
        PetBook.Note(Owner,Collar,Record);
        if(!quiet)
        {
            Owner.P.CalledPet=0;
            if(Record.Items.Count>0)Owner.sendPacket(M.THERE_ARE_ITEMS_IN_YOUR_PET_INVENTORY_RENDERING_YOU_UNABLE_TO_SELL_TRADE_DROP_PET_SUMMONING_ITEMS_PLEASE_EMPTY_YOUR_PET_INVENTORY);
        }
        base.Unsummon(quiet);
    }
    /// <summary>Brings the pet out beside its master.</summary>
    internal void Come()
    {
        Owner.P.CalledPet=Collar.Oid;
        bool dead=Record.Hp<=0;
        Enter(Owner.X+50,Owner.Y+100,Owner.Z);
        if(dead)setCurrentHp(1);
        Owner.Post(PetPackets.Items(this));Restore(Record.Buffs);Owner.Changed();
    }
    internal void Sent(IEnumerable<(int Change,ItemStack Item,long Count)> rows)
    {
        Owner.Post(PetPackets.Updated(rows));Weigh();Publish();
    }
}

/// <summary>A young animal that looks after its master on its own.</summary>
internal sealed class BabyPet(Player owner,ItemStack collar,PetKind kind):Pet(owner,collar,kind)
{
    const int BUFF_CONTROL=5771,AWAKENING=5753;
    long nextCare=GameWorld.Now+3000;
    /// <summary>In support mode the pet also takes orders to use its skills.</summary>
    internal bool Support=true;
    internal override void Keep()
    {
        base.Keep();
        if(Gone||isDead()||GameWorld.Now<nextCare)return;
        nextCare=GameWorld.Now+2000;Care();
    }
    IEnumerable<Skill> Spells()=>Kind.Skills.Select(s=>s.Id).Distinct().Where(id=>id is not (BUFF_CONTROL or AWAKENING)&&Kind.Skills.Any(s=>s.Id==id&&s.MinLevel<=Record.Level)).Select(Known).OfType<Skill>();
    bool Try(Skill s)
    {
        if(isSkillDisabled(s)||getCurrentMp()<s.getMpConsume()||!LocationUtil.checkIfInRange(s.getCastRange(),this,Owner,true)||!SkillCaster.checkUseConditions(this,s))return false;
        AI.Cast(s,Owner);
        Owner.sendPacket(new SystemMessage(M.YOUR_PET_USES_S1).addSkillName(s));return true;
    }
    void Care()
    {
        if(Owner.isDead()||Owner.isInvul()||isCastingNow()||Betrayed||isMuted()||isControlBlocked()||Unwilling||Owner.InstanceId!=InstanceId)return;
        double hp=Owner.getCurrentHpPercent()/100;bool young=HighFiveQuests.Player.InCategory("BABY_PET_GROUP",getId());
        var heals=Spells().Where(s=>s.Has("Heal","HealPercent")).OrderBy(s=>s.getPower()+s.Effects.Max(e=>e.Number("power"))).ToArray();
        if(heals.Length>0)
        {
            if(hp<(young?.30:.15)&&Rnd.get(100)<75&&Try(heals[^1]))return;
            if(hp<(young?.70:.80)&&Rnd.get(100)<25&&Try(heals[0]))return;
        }
        if(!Support||Owner.isAffectedBySkill(BUFF_CONTROL)||isAffectedBySkill(BUFF_CONTROL))return;
        foreach(var s in Spells().Where(s=>s.isContinuous()&&!s.isDebuff()&&s.HasAbnormalType))
            if((Owner.Effects.getBuffInfoByAbnormalType(s.getAbnormalType())?.getSkill().getAbnormalLevel()??-1)<s.getAbnormalLevel()&&Try(s))return;
        if(Owner.isInCombat()&&Owner.getCurrentMp()<Owner.getMaxMp()*.6&&Rnd.get(100)<60)
            foreach(var s in Spells().Where(s=>s.Has("ManaHealByLevel","ManaHeal","ManaHealPercent")))if(Try(s))return;
    }
}

/// <summary>A creature called with a skill. It stays for a time and may ask for upkeep.</summary>
internal sealed class Servitor:Summon
{
    const int SAY_WHILE_SITTING=4230;
    internal readonly Skill Source;
    internal readonly double XpRate=1;
    readonly (int Id,int Count,int Every) upkeep;
    internal readonly int Life;
    internal int Left;
    int nextPay;
    long nextBeat;
    long switching;
    internal bool Emplaced;
    internal Servitor(Player owner,Species species,Skill source,EffectDef e):base(owner,species)
    {
        Source=source;Life=Left=e.Int("lifeTime",3600)<=0?int.MaxValue:e.Int("lifeTime",3600)*1000;
        XpRate=e.Number("expMultiplier",1);
        upkeep=(e.Int("consumeItemId"),e.Int("consumeItemCount",1),e.Int("consumeItemInterval") is >0 and var each?each*1000:SiegeWeapon?60000:240000);
        nextPay=Life==int.MaxValue?upkeep.Every:Life-upkeep.Every;nextBeat=GameWorld.Now+5000;
        setCurrentMp(getMaxMp());setCurrentHp(getMaxHp());
    }
    internal override int Type=>1;
    public override bool isServitor()=>true;
    internal override int Soulshots=>Math.Max(1,T.Soulshots);
    internal override int Spiritshots=>Math.Max(1,T.Spiritshots);
    /// <summary>Some masters lend a part of their own strength.</summary>
    public override double BaseStat(string stat)
    {
        double own=base.BaseStat(stat);
        if(Owner is not {} m)return own;
        foreach(var s in m.Effects.Active.Select(b=>b.getSkill()).Concat(m.getAllSkills().Where(s=>s.isPassive())).ToArray())
            foreach(var e in s.Effects)if(e.Name=="ServitorShare"&&e.Number(stat) is >1 and var share)own+=m.Stat(stat)*(share-1);
        return own;
    }
    internal Skill? Known(int id)=>PetBook.ServitorSkill(getId(),getLevel(),id) is >0 and var level?SkillData.getInstance().getSkill(id,level):null;
    internal override void Keep()
    {
        base.Keep();
        if(Gone||isDead()||GameWorld.Now<nextBeat)return;
        nextBeat=GameWorld.Now+5000;
        if(Life!=int.MaxValue)
        {
            Left-=isInCombat()||SiegeWeapon?5000:1250;
            if(Left<0){Owner.sendPacket(M.YOUR_SERVITOR_PASSED_AWAY);Unsummon();return;}
        }
        else Left-=5000;
        if(upkeep.Id>0&&upkeep.Count>0&&Left<=nextPay&&!Pay())return;
        Owner.Post(Wired.Plain(ServerPackets.SET_SUMMON_REMAIN_TIME,Life,Math.Max(0,Left)));
    }
    bool Pay()
    {
        nextPay-=upkeep.Every;
        long held=Owner.P.Bag.GetValueOrDefault(upkeep.Id);
        if(!Owner.destroyItemByItemId(ItemProcessType.FEE,upkeep.Id,upkeep.Count,this,false))
        {
            Owner.sendPacket(M.SINCE_YOU_DO_NOT_HAVE_ENOUGH_ITEMS_TO_MAINTAIN_THE_SERVITOR_S_STAY_THE_SERVITOR_HAS_DISAPPEARED);
            Unsummon();return false;
        }
        Owner.sendPacket(new SystemMessage(M.A_SUMMONED_MONSTER_USES_S1).addItemName(upkeep.Id));
        if(SiegeWeapon&&held<2*upkeep.Count)Owner.sendMessage("You come to lack in power.");
        return true;
    }
    public override bool doDie(Creature? killer)
    {
        if(!base.doDie(killer))return false;
        Owner.sendPacket(M.YOUR_SERVITOR_PASSED_AWAY);
        return true;
    }
    /// <summary>Digs a siege weapon in or gets it ready to move. Either takes half a minute.</summary>
    internal bool SwitchSiege()
    {
        if(!SiegeWeapon)return false;
        if(switching>GameWorld.Now){Owner.sendMessage("The siege weapon is already switching its state.");return false;}
        Emplaced=!Emplaced;switching=GameWorld.Now+30000;AI.setIntentionIdle();setImmobilized(true);bool mode=Emplaced;
        ThreadPool.schedule(()=>{if(!Gone&&!isDead())setImmobilized(mode);},30000);
        broadcastInfo();return true;
    }
    internal bool CanFire()
    {
        if(!SiegeWeapon)return true;
        if(Emplaced&&switching<=GameWorld.Now)return true;
        Owner.Post(Wired.Plain(ServerPackets.SAY2,Owner.ObjectId,0,getName(),-1,"You can use skills even while sitting."));return false;
    }
    internal ServitorRecord Written()=>new(){Skill=Source.getId(),Rank=Source.Rank,Hp=getCurrentHp(),Mp=getCurrentMp(),Left=Left,Buffs=Buffs()};
    internal void Resume(ServitorRecord r)
    {
        Left=r.Left;while(Left<=nextPay)nextPay-=upkeep.Every;
        Restore(r.Buffs);setCurrentMp(r.Mp);setCurrentHp(Math.Max(1,r.Hp));
    }
}

/// <summary>Follows its master, fights on command and steps aside when it is hit.</summary>
internal sealed class SummonAI(Summon s):CreatureAI(s)
{
    const int KEEP=70,PICK=36;
    /// <summary>The follow switch in the pet window.</summary>
    internal bool Following=true;
    Skill? spell;Creature? on;long until,nextStep;
    internal override void Teleported(){spell=null;Goal=null;}
    public override void setIntentionIdle(){spell=null;base.setIntentionIdle();}
    public override void setIntentionActive()
    {
        spell=null;Goal=null;
        State=Following&&!s.Betrayed?Intention.FOLLOW:Intention.IDLE;
        if(State==Intention.FOLLOW)Goal=s.Owner;
    }
    public override void setIntentionFollow(WorldObject? who){if(who==s.Owner)Following=true;base.setIntentionFollow(who);}
    public override void setIntentionMoveTo(IPositionable to){Following=false;spell=null;base.setIntentionMoveTo(to);}
    public override void setIntentionAttack(WorldObject? target)
    {
        if(target is not Creature c||c.isDead())return;
        spell=null;base.setIntentionAttack(target);nextStep=0;Think(GameWorld.Now);
    }
    public override void setIntentionCast(Skill? skill,WorldObject? target){if(skill!=null&&target is Creature c)Cast(skill,c);}
    internal void Fetch(DroppedItem item){spell=null;State=Intention.PICK_UP;Goal=item;nextStep=0;}
    internal void ToggleFollow()
    {
        Following=!Following;
        if(State is Intention.ACTIVE or Intention.FOLLOW or Intention.IDLE or Intention.MOVE_TO or Intention.PICK_UP)
        {
            setIntentionActive();if(!Following)s.Halt();
        }
    }
    /// <summary>Walks into range if need be and casts. What it did before goes on afterwards.</summary>
    internal void Cast(Skill skill,Creature target)
    {
        s.setTarget(target);spell=skill;on=target;until=GameWorld.Now+10000;nextStep=0;TryCast(GameWorld.Now);
    }
    void TryCast(long now)
    {
        if(spell is not {} skill||on is not {} target)return;
        if(now>until||target.InstanceId!=s.InstanceId||target!=s&&!target.Present||target.isDead()&&!skill.Has("Resurrection")){spell=null;return;}
        int range=skill.getCastRange();
        if(target!=s&&range>0&&s.calculateDistance2D(target)>range+s.getCollisionRadius()+target.getCollisionRadius())
        {
            Approach(target,range,now);return;
        }
        spell=null;s.setTarget(target);
        SkillCaster.Cast(s,skill);
        if(skill.isBad())s.Fought();
    }
    void Approach(WorldObject to,int range,long now)
    {
        if(now<nextStep||s.isMovementDisabled())return;
        nextStep=now+500;s.setRunning();s.MoveTo(to,Math.Max(10,range-20));
    }
    internal override void Arrived(){if(State==Intention.MOVE_TO)State=Intention.IDLE;}
    internal override void Aggression(WorldObject? target,long hate){}
    /// <summary>A creature that is only following steps out of the way of its attacker.</summary>
    internal void Evade(Creature attacker)
    {
        if(State is not (Intention.FOLLOW or Intention.IDLE)||s.isMoving()||s.isMovementDisabled()||s.isCastingNow()||s.calculateDistance2D(s.Owner)>=2*KEEP||attacker==s.Owner)return;
        double angle=Rnd.nextDouble()*2*Math.PI;
        s.MoveTo(s.Owner.X+(int)(KEEP*Math.Cos(angle)),s.Owner.Y+(int)(KEEP*Math.Sin(angle)),s.Beside(s.Owner));
        nextStep=GameWorld.Now+1500;
    }
    bool betrayed;
    internal override void Think(long now)
    {
        if(s.isDead()||!s.Present||s.Gone||s.isControlBlocked()||s.isAfraid())return;
        if(s.Betrayed!=betrayed)
        {
            betrayed=s.Betrayed;
            if(betrayed)setIntentionAttack(s.Owner);else {s.setTarget(null);setIntentionActive();}
            return;
        }
        if(s.isCastingNow())return;
        if(spell!=null){TryCast(now);return;}
        switch(State)
        {
            case Intention.ATTACK:Strike(now);break;
            case Intention.PICK_UP:Take(now);break;
            case Intention.FOLLOW:
                if(now<nextStep)return;
                nextStep=now+500;
                if(s.Owner.InstanceId==s.InstanceId&&s.calculateDistance2D(s.Owner)>KEEP+s.getCollisionRadius()+s.Owner.getCollisionRadius()&&!s.isMovementDisabled())s.MoveTo(s.Owner,KEEP);
                break;
        }
    }
    void Strike(long now)
    {
        if(Goal is not Creature foe||foe.isDead()||!foe.Present||foe.InstanceId!=s.InstanceId||s.Unwilling||foe==s.Owner&&!s.Betrayed){s.setTarget(null);setIntentionActive();return;}
        s.setTarget(foe);
        double range=s.T.Range+s.getCollisionRadius()+foe.getCollisionRadius();
        if(s.calculateDistance2D(foe)>range*(s.isMoving()?1.1:1)||Math.Abs(s.Z-foe.Z)>300+s.getCollisionHeight()){Approach(foe,(int)range,now);return;}
        if(s.isMoving())s.Halt();
        if(!s.isAttackingNow()&&!s.isAttackingDisabled()){s.Fought();Combat.AutoAttack(s,foe);}
    }
    void Take(long now)
    {
        if(Goal is not DroppedItem{Present:true} loot||s is not Pet pet){setIntentionActive();return;}
        if(s.calculateDistance2D(loot)>PICK+s.getCollisionRadius()){if(now>=nextStep){nextStep=now+500;s.MoveTo(loot.X,loot.Y,loot.Z);}return;}
        s.Halt();loot.PickUp(pet);setIntentionActive();
    }
}

/// <summary>Everything the client is told about pets and servitors.</summary>
internal static class PetPackets
{
    /// <summary>Visits the master's party, which has a small window for every companion.</summary>
    internal static void Party(Summon s,Action<Player> visit,bool owner)
    {
        if(owner)visit(s.Owner);
        if(s.Owner?.Q.Group is {} party)foreach(var m in party.Members)if(m!=s.Owner.Q&&GameWorld.Current.Of(m) is {} p)visit(p);
    }
    static object[] Speeds(Summon s)
    {
        int run=s.T.Run,walk=s.T.Walk,fr=s.T.Flying?run:0,fw=s.T.Flying?walk:0;
        return [run,walk,run,walk,fr,fw,fr,fw];
    }
    static short Ridable(Summon s)=>(short)(s.Mountable?1:0);
    /// <summary>Animals change their looks as they grow.</summary>
    static int Form(Summon s)=>s.getId() is 16041 or 16042 or 16025 or 16037?s.getLevel() switch{>69=>3,>64=>2,>59=>1,_=>0}:0;
    static string Title(Summon s)=>s.Owner.getName();
    internal static byte[] Info(Summon s,bool appears)
    {
        var (now,low,next)=s.Experience;
        return Wired.Plain(ServerPackets.PET_INFO,[s.Type,s.ObjectId,s.T.Display+1000000,0,s.X,s.Y,s.Z,s.Heading,0,s.getMAtkSpd(),s.getPAtkSpd(),..Speeds(s),s.MoveHaste,s.AttackHaste,s.getCollisionRadius(),s.getCollisionHeight(),
            s.Weapon,s.Armor,0,true,s.Running,s.isInCombat(),s.isDead(),(byte)(appears?2:1),-1,s.Called,-1,Title(s),1,s.Owner.getPvpFlag(),s.Owner.getKarma(),
            s is Servitor v?Math.Max(0,v.Left):s.Fed,s is Servitor w?w.Life:s.MaxFed,(int)s.getCurrentHp(),s.getMaxHp(),(int)s.getCurrentMp(),s.getMaxMp(),(int)Math.Min(int.MaxValue,s.Sp),s.getLevel(),now,low,next,
            s.Burden,s.MaxBurden,s.getPAtk(),s.getPDef(),s.getMAtk(),s.getMDef(),(int)s.Stat("accCombat"),(int)Math.Min(PlayerConfig.MAX_EVASION,s.Stat("rEvas")),(int)Math.Min(PlayerConfig.MAX_PCRIT_RATE,s.Stat("critRate"))/10,(int)s.getMoveSpeed(),s.getPAtkSpd(),s.getMAtkSpd(),
            s.Effects.VisualMask,Ridable(s),(byte)(s.T.Flying?2:0),(short)0,(byte)s.Owner.getTeam(),s.Soulshots,s.Spiritshots,Form(s),0]);
    }
    internal static byte[] Stranger(Summon s,Player viewer)=>Wired.Plain(ServerPackets.NPC_INFO,[s.ObjectId,s.T.Display+1000000,s.isAutoAttackable(viewer)?1:0,s.X,s.Y,s.Z,s.Heading,0,s.getMAtkSpd(),s.getPAtkSpd(),..Speeds(s),s.MoveHaste,s.AttackHaste,s.getCollisionRadius(),s.getCollisionHeight(),
        s.Weapon,s.Armor,0,true,true,s.isInCombat(),s.isDead(),(byte)1,-1,s.Called,-1,Title(s),1,s.Owner.getPvpFlag(),s.Owner.getKarma(),
        s.Effects.VisualMask,new int[4],(byte)(s.T.Flying?2:0),(byte)s.Owner.getTeam(),s.getCollisionRadius(),s.getCollisionHeight(),0,s.T.Flying?1:0,0,Form(s),true,true,0]);
    internal static byte[] Status(Summon s)
    {
        var (now,low,next)=s.Experience;
        return Wired.Plain(ServerPackets.PET_STATUS_UPDATE,s.Type,s.ObjectId,s.X,s.Y,s.Z,Title(s),s is Servitor v?Math.Max(0,v.Left):s.Fed,s is Servitor w?w.Life:s.MaxFed,(int)s.getCurrentHp(),s.getMaxHp(),(int)s.getCurrentMp(),s.getMaxMp(),s.getLevel(),now,low,next);
    }
    internal static byte[] Items(Pet s)=>Wired.Plain(ServerPackets.PET_ITEM_LIST,[(short)s.Record.Items.Count,..s.Record.Items.Items.SelectMany(i=>WorldPackets.Entry(i))]);
    internal static byte[] Updated(IEnumerable<(int Change,ItemStack Item,long Count)> rows)
    {
        var all=rows.ToArray();
        return Wired.Plain(ServerPackets.PET_INVENTORY_UPDATE,[(short)all.Length,..all.SelectMany(r=>(object[])[(short)r.Change,..WorldPackets.Entry(r.Item,r.Count)])]);
    }
    internal static byte[] Window(ServerPackets op,Summon s)=>WorldPackets.Extended(op,s.ObjectId,s.T.Display+1000000,s.Type,s.Owner.ObjectId,s.Called,(int)s.getCurrentHp(),s.getMaxHp(),(int)s.getCurrentMp(),s.getMaxMp(),s.getLevel());
    internal static byte[] WindowGone(Summon s)=>WorldPackets.Extended(ServerPackets.EX_PARTY_PET_WINDOW_DELETE,s.ObjectId,s.Owner.ObjectId,s.Called);
}
