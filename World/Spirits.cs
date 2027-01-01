using HighFiveQuests;
using static Wire;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>What skills build up in a character besides life and mana: combat points, force, souls and vitality.</summary>
internal sealed partial class Player
{
    const long FADES=600000;
    const int SHARE_REACH=1000;
    internal const int MOST_VITALITY=20000;
    // Combat points. A full pool until something is taken from it, whatever equipment does to its size.
    double? cp;
    public int getMaxCp()=>Math.Max(0,Java.Int(Stat("maxCp")));
    public double getCurrentCp()=>Math.Min(cp??getMaxCp(),getMaxCp());
    public void setCurrentCp(double v)
    {
        int most=getMaxCp(),before=(int)getCurrentCp();
        double now=Math.Clamp(v,0,most);cp=now>=most?null:now;
        if((int)now!=before)ShowCp();
    }
    void ShowCp(){Post(Packet(24,ObjectId,2,33,(int)getCurrentCp(),34,getMaxCp()));if(DuelId!=0)Duels.Show(this);}
    double spareHp,spareMp;
    /// <summary>Near the own camp a besieger recovers half as fast again.</summary>
    double AtCamp=>Camps.For(this) is {} tent&&calculateDistance3D(tent)<=200?1.5:1;
    double Rate(string row,string stat,string by,double more)
    {
        int level=getLevel();double pace=Sitting?1.5:!Session.Moving?1.1:Running?.7:1;
        return Effects.Modify(stat,Math.Max(1,Vitals.Of(P.Profession??Q.InitialJob,row,level)*(level+89)/100.0*GearData.Bonus(by,(int)Stat(by))))*pace*more;
    }
    /// <summary>What three seconds give back to the life (calcHpRegen).</summary>
    internal double HpRecovery()
    {
        double arena=Festival.Regain(this);
        return Rate("hpRegen","regHp","CON",PlayerConfig.HP_REGEN_MULTIPLIER*(arena<1?arena:AtCamp)*Stewards.Comfort(this,ClanHall.FUNC_RESTORE_HP,Castle.FUNC_RESTORE_HP))+(ZoneManager.getInstance().getZone<MotherTreeZone>(this)?.Hp??0);
    }
    /// <summary>Three seconds of recovery: by level, constitution or spirit, and faster at rest than on the run.</summary>
    internal void Recover(double extraHp=0,double extraMp=0)
    {
        if(isDead())return;
        double camp=AtCamp,arena=Festival.Regain(this);var tree=ZoneManager.getInstance().getZone<MotherTreeZone>(this);
        if(getCurrentHp()<getMaxHp()){spareHp+=HpRecovery()+extraHp;int whole=(int)spareHp;spareHp-=whole;if(whole!=0)setCurrentHp(getCurrentHp()+whole);}else spareHp=0;
        if(getCurrentMp()<getMaxMp()){spareMp+=Rate("mpRegen","regMp","MEN",PlayerConfig.MP_REGEN_MULTIPLIER*camp*arena*Stewards.Comfort(this,ClanHall.FUNC_RESTORE_MP,Castle.FUNC_RESTORE_MP))+(tree?.Mp??0)+extraMp;int whole=(int)spareMp;spareMp-=whole;if(whole!=0)setCurrentMp(getCurrentMp()+whole);}else spareMp=0;
        if(getCurrentCp()<getMaxCp())setCurrentCp(getCurrentCp()+Rate("cpRegen","regCp","CON",PlayerConfig.CP_REGEN_MULTIPLIER));
    }

    // Force and souls fade when ten minutes pass without a change.
    int charges,souls;long chargesEnd,soulsEnd;
    internal int Charges=>chargesEnd>GameWorld.Now?charges:0;
    internal int Souls=>soulsEnd>GameWorld.Now?souls:0;
    void ShowForce()=>Post(WorldPackets.Status(P,Desk.CharmUntil>GameWorld.Now,this));
    void SetCharges(int count){charges=count;chargesEnd=GameWorld.Now+FADES;long mine=chargesEnd;ThreadPool.schedule(()=>{if(chargesEnd==mine&&charges>0&&Present){charges=0;ShowForce();}},FADES);ShowForce();}
    void SetSouls(int count){souls=count;soulsEnd=GameWorld.Now+FADES;long mine=soulsEnd;ThreadPool.schedule(()=>{if(soulsEnd==mine&&souls>0&&Present){souls=0;ShowForce();}},FADES);ShowForce();}
    internal void Charge(int count,int most)
    {
        if(Charges>=most){sendPacket(M.YOUR_FORCE_HAS_REACHED_MAXIMUM_CAPACITY);return;}
        SetCharges(Math.Min(most,Charges+count));
        if(charges==most)sendPacket(M.YOUR_FORCE_HAS_REACHED_MAXIMUM_CAPACITY);
        else sendPacket(new SystemMessage(M.YOUR_FORCE_HAS_INCREASED_TO_LEVEL_S1).addInt(charges));
    }
    internal void Absorb(int count)
    {
        SetSouls(Souls+count);
        sendPacket(new SystemMessage(M.YOUR_SOUL_COUNT_HAS_INCREASED_BY_S1_IT_IS_NOW_AT_S2).addInt(count).addInt(souls));
    }
    internal int MostSouls=>(int)Effects.Modify("maxSouls",0);
    int owed;
    /// <summary>Takes the force a skill burns. False when there is not enough.</summary>
    internal bool Pay(Skill skill)
    {
        owed=Math.Min(skill.Souls,Souls);
        if(skill.Charges<=0)return true;
        if(Charges<skill.Charges)return false;
        SetCharges(Charges-skill.Charges);return true;
    }
    /// <summary>The souls go once they have strengthened the skill.</summary>
    internal void Paid(){if(owed>0)SetSouls(Math.Max(0,Souls-owed));owed=0;}

    /// <summary>Whoever eats souls gains one with every prey worth the while.</summary>
    internal void Savour(double xp,int prey)
    {
        foreach(var e in Effects.Working("SoulEating").ToArray())
        {
            if(xp<e.Number("expNeeded"))continue;
            if(Souls>=MostSouls){sendPacket(M.SOUL_CANNOT_BE_ABSORBED_ANYMORE);continue;}
            Absorb(1);
            if(prey!=0)broadcastPacket(new RawPacket(WorldPackets.Extended(ServerPackets.EX_SPAWN_EMITTER,prey,ObjectId,0)));
        }
    }
    internal void Enliven(int points)
    {
        int now=Math.Clamp(P.Vitality+points,0,MOST_VITALITY);
        if(now==P.Vitality)return;
        sendPacket(now==MOST_VITALITY?M.YOUR_VITALITY_IS_AT_MAXIMUM:M.YOU_HAVE_GAINED_VITALITY_POINTS);
        P.Vitality=now;Post(WorldPackets.Extended(ServerPackets.EX_VITALITY_POINT_INFO,now));Changed();
    }
    /// <summary>The spirit in the bracelet, the npc id of its looks, 0 without one.</summary>
    internal int Agathion {get;private set;}
    internal void Call(int agathion){Agathion=agathion;Changed();}
    /// <summary>Lying on the ground and pretending.</summary>
    internal bool Feigning {get;private set;}
    /// <summary>Until when monsters take no notice of someone who has just stood up from feigned death.</summary>
    long risenUntil;
    internal bool JustRisen=>risenUntil>GameWorld.Now;
    internal void Feign()
    {
        if(Feigning||isDead())return;
        Feigning=true;Sitting=false;abortCast();abortAttack();Session.Halt();Pose(2);
    }
    /// <summary>Stands up again, and the skill ends if it has not.</summary>
    internal void Arise()
    {
        if(!Feigning)return;
        Feigning=false;if(PlayerConfig.PLAYER_FAKEDEATH_UP_PROTECTION>0)risenUntil=GameWorld.Now+PlayerConfig.PLAYER_FAKEDEATH_UP_PROTECTION*1000L;Effects.Remove(b=>(b.Flags&EffectFlag.FAKE_DEATH)!=0);
        Pose(3);broadcastPacket(new RawPacket(Packet(1,ObjectId)));
    }
    /// <summary>Whether the one hit by a blow of a player loses combat points first, and who takes a part of it instead. Returns what life has to bear.</summary>
    double Spread(double amount,Creature? attacker,bool overTime)
    {
        if(attacker==null||attacker==this||overTime)return amount;
        if(Beast is {} s&&!s.isDead()&&calculateDistance3D(s)<=SHARE_REACH&&Effects.Modify("transDam",0) is >0 and var borne)
        {
            int part=(int)Math.Min(s.getCurrentHp()-1,(int)amount*(int)borne/100);
            if(part>0){s.reduceCurrentHp(part,attacker,null);amount-=part;}
        }
        if(Effects.Modify("manaShield",0) is >0 and var shield)
        {
            double part=amount*shield/100;
            if(part>getCurrentMp())
            {
                sendPacket(M.MP_BECAME_0_AND_THE_ARCANE_SHIELD_IS_DISAPPEARING);
                Effects.Remove(b=>b.Effects.Any(e=>EffectNames.Touches(e,"manaShield")));part=getCurrentMp();setCurrentMp(0);
            }
            else {setCurrentMp(getCurrentMp()-part);sendPacket(new SystemMessage(M.ARCANE_SHIELD_DECREASED_YOUR_MP_BY_S1_INSTEAD_OF_HP).addInt((int)part));}
            amount-=part;
        }
        if(Guardian() is {} friend&&friend!=this&&!friend.isDead()&&friend.Q.Group!=null&&friend.Q.Group==Q.Group&&friend.InstanceId==InstanceId&&calculateDistance3D(friend)<=SHARE_REACH&&Effects.Modify("transDamToPlayer",0) is >0 and var given)
        {
            int part=(int)Math.Min(friend.getCurrentHp()-1,(int)amount*(int)given/100);
            if(part>0){friend.reduceCurrentHp(part,attacker,null);amount-=part;}
        }
        if(!attacker.isPlayable()&&attacker is not Npc{T.Look:not null}||amount<=0)return amount;
        double guard=getCurrentCp(),taken=Math.Min(guard,amount);
        if(taken>0)setCurrentCp(guard-taken);
        return amount-taken;
    }
    /// <summary>The friend who bears a part of the blows.</summary>
    Player? Guardian()=>Effects.Active.FirstOrDefault(b=>b.Effects.Any(e=>e.Name=="TransferDamage"))?.getEffector() as Player;
}
