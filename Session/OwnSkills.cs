using HighFiveQuests;
using static Wire;
using W=HighFiveWorld;

/// <summary>
/// The four skills a session casts itself at its own field monsters: Power Strike, Spoil, Wind Strike and Self Heal. They
/// go through the phases of the Java SkillCaster: the cast begins, is launched shortly before the bar is full and works
/// when it is. A launch that comes together with the beginning leaves the client nothing to animate.
/// </summary>
internal sealed partial class Adventure
{
    const int PowerStrikeId=3,SpoilId=254,WindStrikeId=1177,SelfHealId=1216;
    sealed record OwnCast(int Skill,Mob? Aim,long Launch,long Hit){internal bool Launched;}
    OwnCast? ownCast;
    bool CastingNow=>ownCast!=null||avatar?.isCastingNow()==true;
    static double OwnReach(int id,Mob m)=>id switch{PowerStrikeId=>40+m.T.Radius,SpoilId=>100,_=>600};
    string? OwnObstacle(Hero h,int id,long now,bool anywhere=false)
    {
        if(id is not (PowerStrikeId or SpoilId or WindStrikeId or SelfHealId))return "skill not known";
        if(ownCast!=null||now<cast)return $"own skill still busy for {cast-now} ms";
        if(mp<(id switch{PowerStrikeId=>9,SpoilId=>10,_=>5}))return "not enough MP";
        bool known=id switch{PowerStrikeId=>player.P.PowerStrike,SpoilId=>WorldPackets.CanSpoil(h),_=>Realm.Jobs[player.InitialJob].Skills.Any(s=>s.Id==id)};
        if(!known)return "skill not known";
        if(id==PowerStrikeId&&player.getActiveWeaponInstance()?.getItemType() is not (WeaponType.SWORD or WeaponType.BLUNT))return "needs a sword or blunt weapon";
        if(id==SelfHealId)return null;
        if(target is not {Hp:>0} m||!m.T.Hostile)return "no living enemy picked";
        if(id==SpoilId&&m.Spoiler!=0)return "already spoiled";
        if(anywhere)return null;
        double reach=OwnReach(id,m);
        return m.Distance(h)>reach||Math.Abs(h.Z-m.Z)>(id==WindStrikeId?200:180)?$"target out of range, {(int)m.Distance(h)} of {(int)reach}":null;
    }
    async Task BeginOwnSkill(Hero h,int id,long now)
    {
        if(id!=SelfHealId&&target is {} far&&far.Distance(h)>OwnReach(id,far)&&OwnObstacle(h,id,now,true)==null
            &&Pursue(h,new(far.Id,Place(far),OwnReach(id,far)-5,(int)Math.Max(10,OwnReach(id,far)-far.T.Radius),Repeat(ClientPackets.REQUEST_MAGIC_SKILL_USE,id)),now))
        {SkillLog.Note(h.Id,"RUNS to the target");return;}
        if(OwnObstacle(h,id,now) is {} why){SkillLog.Note(h.Id,"REFUSED "+why);await send([31]);return;}
        Halt(h);
        if(avatar is {ReloadAt:not 0})W.Shots.Ready(avatar);
        var aim=id==SelfHealId?null:target;
        var (launch,hit)=W.SkillCaster.Timing(W.SkillData.getInstance().getSkill(id,1)!,Sheet.Total("pAtkSpd"),Sheet.Total("mAtkSpd"));
        // Haste shortens the time until the next use as well.
        int reuse=(int)((id is PowerStrikeId or SpoilId?3000:1500)*(avatar?.Effects.Modify(id is PowerStrikeId or SpoilId?"pReuse":"mReuse",1)??1));
        mp-=id switch{PowerStrikeId=>9,SpoilId=>10,_=>5};
        cast=now+Math.Max(reuse,hit);if(id==PowerStrikeId)swing=now+Math.Max((int)(1800*Math.Min(1,300/Math.Max(1,Sheet.Total("pAtkSpd")))),hit);
        ownCast=new(id,aim,now+launch,now+hit);
        if(avatar!=null)avatar.CastEnds=W.GameWorld.Now+hit;
        await send(Packet(24,h.Id,1,11,mp));
        await send(Packet((int)ServerPackets.MAGIC_SKILL_USE,h.Id,aim?.Id??h.Id,id,1,hit,reuse,h.X,h.Y,h.Z,0,aim?.X??h.X,aim?.Y??h.Y,aim?.Z??h.Z));
        await send(Packets.SetupGauge(h.Id,0,hit,hit));
    }
    /// <summary>Runs the phases of a cast that are due; the server calls it more often than <see cref="Tick"/>.</summary>
    public async Task Beat(Hero h,long now)
    {
        await Chase(h,now);await Bury(now);
        if(blows.TryPeek(out var b)&&now>=b.Due){Bind(h,now);await Land(h,now);}
        if(FightDue(h,now)){await Tick(h,now);return;}
        if(ownCast is not {} c||!Dead&&now<(c.Launched?c.Hit:c.Launch))return;
        Bind(h,now);await AdvanceOwnSkill(h,now);
    }
    /// <summary>Whether a blow or a step of a fight is due, so that it does not wait for the next full tick.</summary>
    bool FightDue(Hero h,long now)
    {
        if(Dead)return false;
        if(attacking&&!CastingNow)
        {
            if(target is {Hp:>0}&&now>=swing)return true;
            if(target==null&&avatar is {} a&&!a.isAttackingNow()&&!a.isCastingNow()&&!a.isAttackingDisabled())return true;
        }
        foreach(var m in nearby.Values)
            if(m.Aggro&&m.Hp>0&&now>=(m.Distance(h)>m.T.Range+45?m.Move:m.Next))return true;
        return false;
    }
    async Task AdvanceOwnSkill(Hero h,long now)
    {
        if(ownCast is not {} c)return;
        if(Dead){await StopOwnSkill(h);return;}
        if(!c.Launched&&now>=c.Launch)
        {
            if(c.Aim is {} far&&far.Distance(h)>W.SkillData.getInstance().getSkill(c.Skill,1)!.getEffectRange()+far.T.Radius)
            {
                avatar?.sendPacket(SystemMessageId.THE_DISTANCE_IS_TOO_FAR_AND_SO_THE_CASTING_HAS_BEEN_STOPPED);
                SkillLog.Note(h.Id,"STOPPED target too far");await StopOwnSkill(h);return;
            }
            c.Launched=true;await send(Packet((int)ServerPackets.MAGIC_SKILL_LAUNCHED,h.Id,c.Skill,1,1,c.Aim?.Id??h.Id));
        }
        if(!c.Launched||now<c.Hit)return;
        ownCast=null;
        if(c.Aim is {} m&&(m.Hp<=0||nearby.GetValueOrDefault(m.Id)!=m)){SkillLog.Note(h.Id,"NO EFFECT target gone");return;}
        if(c.Skill==SpoilId)c.Aim!.Spoiler=h.Id;
        SkillSeen(c.Aim,c.Skill,1);
        if(c.Skill is PowerStrikeId or WindStrikeId)await Strike(h,c.Aim!,now,c.Skill==WindStrikeId,c.Skill==PowerStrikeId);
        else if(c.Skill==SelfHealId)hp=Math.Min(hp+25,TopHp);
        if(c.Skill!=SpoilId)await send(Packet(24,h.Id,2,9,hp,11,mp));
    }
    async Task StopOwnSkill(Hero h)
    {
        ownCast=null;if(avatar!=null)avatar.CastEnds=0;
        await send(Packets.MagicSkillCanceled(h.Id));await send([31]);
    }
}
