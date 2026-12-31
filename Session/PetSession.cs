using HighFiveQuests;
using static Wire;
using W=HighFiveWorld;

/// <summary>A field monster of one session, seen by the shared world's skills and companions. Nobody else meets it.</summary>
internal class FieldPrey:W.Npc
{
    internal readonly Mob Mob;
    readonly Adventure home;
    readonly bool ready;
    internal FieldPrey(Mob mob,Adventure home,W.Player seenBy):base(mob.T)
    {
        Mob=mob;this.home=home;ObjectId=mob.Id;Present=true;ready=true;Sync(seenBy);
    }
    internal void Sync(W.Player by)
    {
        X=Mob.X;Y=Mob.Y;Z=Mob.Z;InstanceId=by.InstanceId;Present=Mob.Hp>0||home.CorpseLeft(Mob)>0;setUndying(Mob.Undying);
        // It turns to whomever it fights.
        Heading=Mob.Aggro&&Mob.Hp>0&&(X!=by.X||Y!=by.Y)?calculateHeadingTo(by):Mob.Aggro?Heading:Mob.Home.Heading;
    }
    internal override (int Id,long Count)[]? Sweep {get=>Mob.Sweep;set=>Mob.Sweep=value;}
    internal override bool Unlocked {get=>Mob.Unlocked;set=>Mob.Unlocked=value;}
    internal override long CorpseLeft=>home.CorpseLeft(Mob);
    internal override bool ShownTo(W.Player p)=>false;
    internal override IEnumerable<byte[]> Appearance(W.Player viewer)=>[];
    public override double getCurrentHp()=>ready?Mob.Hp:base.getCurrentHp();
    public override double getCurrentMp()=>ready?Mob.Mp:base.getCurrentMp();
    public override void setCurrentHp(double value)
    {
        if(!ready){base.setCurrentHp(value);return;}
        if(Mob.Hp<=0)return;
        Mob.Hp=Math.Clamp((int)value,1,getMaxHp());broadcastPacket(new W.RawPacket(Packet(24,Mob.Id,2,9,Mob.Hp,10,Mob.T.Hp)));
    }
    public override void setCurrentMp(double value){if(ready)Mob.Mp=(int)Math.Clamp(value,0,getMaxMp());else base.setCurrentMp(value);}
    public override bool isDead()=>ready?Mob.Hp<=0:base.isDead();
    public override bool isAutoAttackable(W.Creature? by)=>Mob.T.Hostile&&by is not W.Npc{} or W.Summon;
    public override bool isInCombat()=>Mob.Aggro;
    public override bool isMovementDisabled()=>true;
    public override double BaseStat(string stat)=>ready&&stat is "pDef" or "pAtk"?Mob.Auras.Modify(stat,stat=="pAtk"?Mob.AttackPower(home.Clock):base.BaseStat(stat),home.Clock):base.BaseStat(stat);
    public override void setXYZ(int x,int y,int z){X=Mob.X=x;Y=Mob.Y=y;Z=Mob.Z=z;}
    public override void teleToLocation(int x,int y,int z,int heading,int offset)=>setXYZ(x,y,z);
    public override void broadcastPacket(W.ServerPacket packet)=>home.Avatar?.Post(packet.Encode());
    public override void broadcastPacket(W.ServerPacket packet,int radius)=>broadcastPacket(packet);
    public override void addDamageHate(W.Creature? who,long damage,long threat){if(who!=null)home.Provoke(Mob,who is W.Summon,damage+threat*(getLevel()+7)/100);}
    public override long getHating(W.Creature? who)=>who==null||!Mob.Aggro?0:who is W.Summon?Mob.CompanionHarm:who==home.Avatar?Math.Max(1,Mob.OwnHarm):0;
    public override void stopHating(W.Creature? who){if(who!=null&&Mob.Aggro)home.Calm(Mob,who is not W.Summon,who is W.Summon);}
    public override void clearAggroList(){base.clearAggroList();if(ready&&Mob.Aggro)home.Calm(Mob,true,true);}
    internal override void ReduceHp(double amount,W.Creature? attacker,W.Skill? skill,bool overTime)
    {
        if(isDead()||Mob.Invulnerable||amount<=0)return;
        if(!overTime)Effects.OnDamaged(attacker,amount);
        home.Wound(Mob,Math.Max(1,(int)amount),attacker,skill,overTime);
    }
    public override bool doDie(W.Creature? killer){if(isDead())return false;home.Wound(Mob,Mob.Hp,killer,null,false);return true;}
    public override void onDecay()=>home.Vanish(Mob);
    public override bool deleteMe(){home.Dismiss(Mob);return true;}
}

internal sealed partial class Adventure
{
    readonly Dictionary<Mob,FieldPrey> preys=[];
    Npc? companion;
    int companionHp;
    bool companionDown;
    /// <summary>Shared view of a field monster; it lives as long as the monster does.</summary>
    FieldPrey? AsPrey(Mob? m)
    {
        if(m==null||avatar==null||m.Hp<=0||nearby.GetValueOrDefault(m.Id)!=m)return null;
        if(!preys.TryGetValue(m,out var prey)||prey.T!=m.T)preys[m]=prey=new(m,this,avatar);
        prey.Sync(avatar);return prey;
    }
    W.Creature? W.IWorldSession.Prey()=>AsPrey(target);
    IEnumerable<W.Creature> W.IWorldSession.Field(W.WorldObject around,int range)=>avatar==null||around.InstanceId!=avatar.InstanceId?[]:
        nearby.Values.Where(m=>m.Hp>0&&m.T.Hostile&&m!=(around as FieldPrey)?.Mob&&double.Hypot((double)m.X-around.X,(double)m.Y-around.Y)<=range+m.T.Radius).Select(AsPrey)
            .Concat(carcasses.Keys.Select(Carcass).Where(c=>c!=null&&c!=around&&c.calculateDistance2D(around)<=range+c.T.Radius)).OfType<W.Creature>().ToArray();
    /// <summary>A skill of the shared book was used; quest creatures of the field may have been waiting for it.</summary>
    void W.IWorldSession.Used(W.Skill skill,W.Creature on)=>SkillSeen((on as FieldPrey)?.Mob,skill.getId(),skill.getLevel());
    internal void Provoke(Mob m,bool byCompanion,long damage)
    {
        if(m.Hp<=0||!m.T.Hostile||m.CoreDisabled)return;
        if(byCompanion)m.CompanionHarm+=Math.Max(1,damage);else m.OwnHarm+=Math.Max(1,damage);
        if(m.Aggro)return;
        m.Aggro=true;m.Next=scene.Now+700;player.Outbox.Enqueue(Packet(37,m.Id));Alert(m,scene.Now).GetAwaiter().GetResult();
    }
    internal long Clock=>scene.Now;
    /// <summary>A monster forgets the character, its companion or both, and gives up when nobody is left.</summary>
    internal void Calm(Mob m,bool own,bool companion)
    {
        if(own)m.OwnHarm=0;if(companion)m.CompanionHarm=0;
        if(!m.Aggro||m.OwnHarm+m.CompanionHarm>0||m.Strangers.Count>0)return;
        m.Aggro=false;m.Next=scene.Now+3000;player.Outbox.Enqueue(Packet(38,m.Id));
    }
    internal void Dismiss(Mob m){scene.Wrap(m).deleteMe();FlushScene().GetAwaiter().GetResult();}
    internal void Wound(Mob m,int damage,W.Creature? from,W.Skill? skill,bool overTime)
    {
        bool summon=from is W.Summon;var other=from?.asPlayer() is {} by&&by!=avatar?from:null;
        Harm(self,m,scene.Now,damage,Own(skill),summon,skill!=null&&!overTime?Math.Max(0,damage-m.Hp):0,other!=null||summon||skill?.isMagic()==true?0:player.P.QuestWeapon,other).GetAwaiter().GetResult();
    }
    /// <summary>What follows from any blow against a field monster: quests, anger or death.</summary>
    async Task Harm(Hero h,Mob m,long now,int damage,Skill? skill,bool summon,double overhit,int weapon,W.Creature? other=null)
    {
        if(other!=null){await Helped(h,m,now,damage,other,weapon);return;}
        foreach(var q in scripts.Where(q=>q.Attacks.Contains(m.T.Id)&&Active(q)&&q is TerritoryWarSuperClass))
            q.onAttack(scene.Wrap(m),player,damage,summon,skill);
        if(damage>0&&m.T.Id is 25725 or 25726 or 25727)scene.Wrap(m).Contributors.Add(player);
        m.Overhit=overhit;
        m.Hp=Math.Max(m.Undying?1:0,m.Hp-damage);
        if(summon)m.CompanionHarm+=damage;else m.OwnHarm+=damage;
        foreach(var q in scripts.Where(q=>q.Attacks.Contains(m.T.Id)&&Active(q)&&q is not TerritoryWarSuperClass))
            q.onAttack(scene.Wrap(m),player,damage,summon,skill);
        await send(Health(m.Id,m.Hp,m.T.Hp));
        await FlushScene();
        if(!nearby.ContainsKey(m.Id))return;
        if(m.Hp==0){m.KillingWeapon=weapon;await Kill(h,m,now,summon);}
        else if(m.CoreDisabled){if(!summon)Stop();}
        else if(!m.Aggro){m.Aggro=true;m.Next=now+700;await send(Packet(37,m.Id));await Alert(m,now);}
    }
    /// <summary>A blow by somebody else. The quest hears of the death only, as if its own character had struck it.</summary>
    async Task Helped(Hero h,Mob m,long now,int damage,W.Creature other,int weapon)
    {
        m.Strangers[other]=m.Strangers.GetValueOrDefault(other)+Math.Min(damage,m.Hp);
        m.Hp=Math.Max(m.Undying?1:0,m.Hp-damage);
        await send(Health(m.Id,m.Hp,m.T.Hp));
        if(m.Hp==0){m.KillingWeapon=weapon;await Kill(h,m,now);}
        else if(!m.CoreDisabled&&!m.Aggro){m.Aggro=true;m.Next=now+700;await send(Packet(37,m.Id));}
    }
    void TickPreys(long now)
    {
        Reflect();
        foreach(var (m,prey) in preys.ToArray())
        {
            if(avatar==null||m.Hp<=0||nearby.GetValueOrDefault(m.Id)!=m||prey.T!=m.T)
            {
                prey.Present=false;prey.Effects.stopAllEffects();preys.Remove(m);
                if(avatar?.Beast is {} s&&s.Target==prey)s.setTarget(null);
                continue;
            }
            prey.Sync(avatar);
            if(prey.Spoiler!=0&&m.Spoiler==0)m.Spoiler=self.Id;
            if(!prey.Effects.isEmpty())prey.Effects.Tick(W.GameWorld.Now);
        }
    }
    bool Held(Mob m,out bool rooted)
    {
        var prey=preys.GetValueOrDefault(m);var image=mirages.GetValueOrDefault(m.Id);
        rooted=prey?.isRooted()==true||image?.isRooted()==true;
        static bool Tied(FieldPrey? p)=>p!=null&&(p.isControlBlocked()||p.isAfraid()||p.Effects.Has(W.EffectFlag.PASSIVE));
        return Tied(prey)||Tied(image);
    }

    // The companion as the character's own quests know it
    void W.IWorldSession.Companion(W.Summon s,string what,W.Creature? by)
    {
        if(what=="spawn")
        {
            companionDown=false;
            companion=new(s.getId(),new Mob(new Spawn(s.ObjectId,s.T,s.X,s.Y,s.Z,s.Heading,0))){Context=scene,Owner=player};
            if(s is W.Pet pet)companion.set("control",pet.Collar.Id);
            player.Summon=companion;PullCompanion(s);
            foreach(var q in scripts.Where(q=>q.Spawns.Contains(companion.Id)))q.onSpawn(companion);
            return;
        }
        if(companion is not {} handle)return;
        PullCompanion(s);
        switch(what)
        {
            case "hurt":
                foreach(var q in scripts.Where(q=>q.Attacks.Contains(handle.Id)&&Active(q)))q.onAttack(handle,player,Math.Max(0,companionHp-handle.Body!.Hp),false,null);
                break;
            case "killed":
                if(!companionDown&&by is W.Npc killer&&!by.isSummon())Servitors.Defeat(killer is FieldPrey prey?scene.Wrap(prey.Mob):Shadow(killer),handle);
                companionDown=true;player.Dirty=true;
                foreach(var q in scripts.Where(q=>q.Kills.Contains(handle.Id)&&Active(q)))q.onKill(handle,player,false);
                break;
            case "gone":handle.Removed=true;companion=null;if(player.Summon==handle)player.Summon=null;player.Dirty=true;break;
        }
    }
    void PullCompanion(W.Summon s)
    {
        if(companion?.Body is not {} b)return;
        companion.InstanceId=player.P.InstanceId;companion.Grown=s.getLevel();
        b.X=s.X;b.Y=s.Y;b.Z=s.Z;companionHp=b.Hp;b.Hp=s.isDead()?0:Math.Clamp((int)(s.getCurrentHp()*b.T.Hp/s.getMaxHp()),1,Math.Max(1,b.T.Hp));
        if(!companionDown||s.isDead())companionDown=s.isDead();
        companionHp=b.Hp;
    }
    /// <summary>What quests did to their view of the companion happens to the real one.</summary>
    void PushCompanion()
    {
        if(companion?.Body is not {} b||avatar?.Beast is not {} s)return;
        if(b.Hp<=0&&!s.isDead()){companionDown=true;s.doDie(null);}
        else if(companion.Removed)s.Unsummon();
        else if(b.Hp<companionHp&&!s.isDead())s.setCurrentHp(Math.Max(1,s.getCurrentHp()-(double)(companionHp-b.Hp)*s.getMaxHp()/Math.Max(1,b.T.Hp)));
        if(companion!=null)PullCompanion(s);
    }
}
