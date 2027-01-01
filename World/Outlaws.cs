using HighFiveQuests;
using static Wire;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>What fighting other players costs: the purple name, karma, and what the dead lose.</summary>
internal sealed partial class Player
{
    /// <summary>For so long before it ends the purple name blinks.</summary>
    const long BLINKS=20000;
    const int LUCKY=194;
    int pvpFlag;long flagEnds;ScheduledFuture? flagWatch;
    /// <summary>0 for a white name, 1 for a purple one, 2 while it blinks. Some skills lend the colour too.</summary>
    public int getPvpFlag()=>pvpFlag>0?pvpFlag:Effects.Running("Flag")?1:0;
    /// <summary>Everyone may strike this character without becoming a murderer.</summary>
    internal bool Flagged=>getPvpFlag()>0;
    public int getKarma()=>P.Karma;
    public int getPvpKills()=>P.PvpKills;
    public void setPvpKills(int v){P.PvpKills=Math.Max(0,v);Changed();}
    void Colour(int flag){if(pvpFlag==flag)return;pvpFlag=flag;Changed();Relate();}
    internal void stopPvPFlag(){flagWatch?.cancel(false);flagWatch=null;flagEnds=0;Colour(0);}
    void FlagFor(long time)
    {
        flagEnds=GameWorld.Now+time;
        if(pvpFlag==0)Colour(1);
        flagWatch??=ThreadPool.scheduleAtFixedRate(()=>
        {
            if(Leaving||GameWorld.Now>flagEnds)stopPvPFlag();
            else Colour(GameWorld.Now>flagEnds-BLINKS?2:1);
        },1000,1000);
    }
    /// <summary>Helping someone who is fair game makes a character fair game.</summary>
    public void updatePvPStatus(){if(!isInsideZone(ZoneId.PVP))FlagFor(PvpConfig.PVP_NORMAL_TIME);}
    /// <summary>So does harming another player, for less time when the other was purple already.</summary>
    public void updatePvPStatus(Creature on)
    {
        if(Fakes.Counts(on)){updatePvPStatus();return;}
        if(on.asPlayer() is not {} foe||foe==this||DuelId!=0&&foe.DuelId==DuelId||Factions.Opposed(this,foe))return;
        if((!isInsideZone(ZoneId.PVP)||!foe.isInsideZone(ZoneId.PVP))&&foe.getKarma()==0)FlagFor(checkIfPvP(foe)?PvpConfig.PVP_PVP_TIME:PvpConfig.PVP_NORMAL_TIME);
    }
    public bool checkIfPvP(Creature? on)=>on is {} c&&c.isPlayable()&&c.asPlayer() is {} foe&&foe!=this&&getKarma()==0&&foe.getKarma()==0&&foe.Flagged;
    /// <summary>Shows everyone near what this character is to them, and the creature at its side with it.</summary>
    internal void Relate()
    {
        if(Beast!=null)sendPacket(new RelationChanged(Beast,this,getRelation(this),false));
        foreach(var other in GameWorld.Current.Everyone.Where(o=>o!=this&&o.Visible.ContainsKey(this)).ToArray())
        {
            int relation=getRelation(other);bool fair=isAutoAttackable(other);
            other.sendPacket(new RelationChanged(this,relation,fair));
            if(Beast is {} pet)other.sendPacket(new RelationChanged(pet,this,relation,fair));
        }
    }
    public void setKarma(int value)
    {
        int before=P.Karma;value=Math.Max(0,value);
        if(value==before)return;
        P.Karma=value;
        Post(Packet(24,ObjectId,1,KARMA_FIELD,value));Changed();Relate();
    }
    const int KARMA_FIELD=27;
    /// <summary>What one more murder adds. The second formula also overrules the one for creatures, as in the original.</summary>
    internal static int KarmaGain(int kills,bool summon)
    {
        int gain=43200;
        if(summon)
        {
            gain=(int)(((kills*.375+1)*60)*4)-150;
            if(gain>10800)return 10800;
        }
        if(kills<99)gain=(int)(((kills*.5+1)*60)*12);
        else if(kills<180)gain=(int)(((kills*.125+37.75)*60)*12);
        return gain;
    }
    /// <summary>What experience won washes off.</summary>
    internal static int KarmaLoss(int level,long exp)=>(int)(Math.Abs(exp/RatesConfig.RATE_KARMA_LOST)/Realm.Data.KarmaModifier(level)/30);
    internal static bool AtWar(Player a,Player b)=>a.getClan() is {} mine&&b.getClan() is {} theirs&&mine.Wars.Contains(theirs.Id)&&theirs.Wars.Contains(mine.Id)&&!a.P.AcademyMember&&!b.P.AcademyMember;
    /// <summary>The other side of the same siege.</summary>
    internal bool isSiegeEnemy(Player other)
    {
        var (state,side)=SiegeRole();var (theirs,where)=other.SiegeRole();
        return state!=0&&theirs!=0&&(TerritoryWarManager.getInstance().isTWInProgress()?side!=where:side==where&&state!=theirs);
    }
    /// <summary>The same side of the same siege. Attackers fall out with each other once one of them has taken the castle.</summary>
    internal bool isSiegeFriend(Player other)
    {
        var (state,side)=SiegeRole();var (theirs,where)=other.SiegeRole();
        if(state==0||other==this||!isInsideZone(ZoneId.SIEGE)||where!=side||theirs!=state||CastleManager.getInstance().getCastleById(side) is not {} castle)return false;
        return state!=1||!castle.getSiege().isFirstMidVictory()||castle.getOwner()==null;
    }
    /// <summary>What becomes of a character that killed another, or another's creature.</summary>
    internal void onKillUpdatePvPKarma(Creature victim)
    {
        if(!victim.isPlayable()||victim.asPlayer() is not {} dead||dead==this)return;
        if(isCursedWeaponEquipped()){if(victim is Player)Curses.Of(this)?.Killed();return;}
        if(InOlympiad||dead.InOlympiad||DuelId!=0&&dead.DuelId!=0)return;
        if(victim is Player&&(isInsideZone(ZoneId.SIEGE)&&dead.isInsideZone(ZoneId.SIEGE)||isSiegeEnemy(dead)))
        {
            if(!isSiegeFriend(dead)&&getClan() is {} ours&&dead.getClan() is {} theirs){ours.SiegeKills++;theirs.SiegeDeaths++;}
            return;
        }
        if(isInsideZone(ZoneId.PVP)||victim.isInsideZone(ZoneId.PVP))return;
        if(checkIfPvP(victim)||AtWar(this,dead)){Victory(victim);return;}
        if(dead.getKarma()>0){if(PvpConfig.KARMA_AWARD_PK_KILL)Victory(victim);}
        else if(!dead.Flagged&&Factions.Murder(this,dead))
        {
            int gain=KarmaGain(getPkKills(),victim is not Player);
            if(victim is Player)P.PkKills++;
            setKarma(P.Karma+gain);Changed();
        }
    }
    void Victory(Creature victim)
    {
        if(victim is not Player||!AntiFeed.Counts(this,victim))return;
        P.PvpKills++;PvpColours.Update(this);Changed();
    }

    const int ALTERED=0x08,BATTLE=0x0B,PEACEFUL=0x0C,SIGNS=0x0D,ARENA=0x0E,GENERAL=0x0F;
    int compass;
    /// <summary>The colour of the client's compass. Whoever leaves a battlefield stays fair game for a while.</summary>
    internal void Compass()
    {
        int now=isInsideZone(ZoneId.ALTERED)?ALTERED:isInsideZone(ZoneId.SIEGE)?BATTLE:isInsideZone(ZoneId.PVP)?ARENA:P.InSevenSignsDungeon?SIGNS:isInsideZone(ZoneId.PEACE)?PEACEFUL:GENERAL;
        if(now==compass)return;
        if(compass==BATTLE&&now==GENERAL)updatePvPStatus();
        compass=now;Post(WorldPackets.Extended(ServerPackets.EX_SET_COMPASS_ZONE_CODE,now));
    }

    // Experience
    /// <summary>Whether a beginner's luck spares this character.</summary>
    internal bool isLucky()=>getLevel()<=9&&(getKnownSkill(LUCKY)!=null||isAffectedBySkill(LUCKY));
    /// <summary>Experience won in battle or for a deed; it washes off karma outside arenas.</summary>
    internal void Learn(long xp,long sp)
    {
        if(P.Karma>0&&xp>0&&!isCursedWeaponEquipped()&&!isInsideZone(ZoneId.PVP)&&KarmaLoss(getLevel(),xp) is >0 and var clean)
        {
            int before=P.Karma;
            setKarma(before-clean);
            if(P.Karma>0)sendPacket(new SystemMessage(M.YOUR_KARMA_HAS_BEEN_CHANGED_TO_S1).addInt(P.Karma));
        }
        if(xp>0&&getVariables().getBoolean(Voiced.NO_EXP))xp=0;
        // No more is learned at the last level than brings it to its end.
        if(xp>0)xp=Math.Clamp(Realm.Data.ExpForLevel((isSubClassActive()?Math.Min(PlayerConfig.MAX_SUBCLASS_LEVEL,Realm.Data.MaxLevel):Realm.Data.MaxLevel)+1)-1-P.Xp,0,xp);
        P.Xp=Math.Max(0,P.Xp+xp);P.Sp=(int)Math.Clamp(P.Sp+sp,0,Math.Min(int.MaxValue,PlayerConfig.MAX_SP));if(xp>0)Nevit.Hunting(this);Changed();
    }
    /// <summary>Takes experience, a level with it when there is not enough left.</summary>
    internal void Forfeit(long xp)
    {
        int before=getLevel();
        P.Xp=P.Xp-xp<0?Math.Min(P.Xp,1):P.Xp-xp;
        if(getLevel()<before)Unlearn();
        Changed();
    }
    /// <summary>Skills far above the level reached fall back to what the level allows.</summary>
    internal void Unlearn()
    {
        if(isGM()||!PlayerConfig.DECREASE_SKILL_LEVEL)return;
        const int EXPERTISE=239,GRACE=9;
        var tree=SkillTreeData.getInstance().getCompleteClassSkillTree(getPlayerClass()).Values.GroupBy(s=>s.getSkillId()).ToDictionary(g=>g.Key,g=>g.ToArray());
        foreach(var (id,rank) in P.Learned.ToArray())
        {
            if(!tree.TryGetValue(id,out var lessons))continue;
            int grace=id==EXPERTISE?0:GRACE,level=getLevel();
            // An enchanted skill is worth its highest ordinary level.
            int plain=rank>100?lessons.Max(s=>s.getSkillLevel()):rank;
            if(lessons.FirstOrDefault(s=>s.getSkillLevel()==plain) is not {} learned||level>=learned.getGetLevel()-grace)continue;
            int left=lessons.Where(s=>s.getSkillLevel()<plain&&level>=s.getGetLevel()-grace).Select(s=>s.getSkillLevel()).DefaultIfEmpty(0).Max();
            if(left>0&&SkillData.getInstance().getSkill(id,left) is {} lesser)addSkill(lesser,true);else removeSkill(id);
        }
    }
    static string Kind(Creature killer)=>killer.isRaid()?"Raid":killer.isPlayable()?"Pvp":"Mob";
    /// <summary>The share of the level a death takes (calculateDeathExpPenalty).</summary>
    internal long DeathLoss(Creature killer,bool war)
    {
        if(Nevit.Blesses(this))return 0;
        int level=getLevel();
        double percent=Realm.Data.PercentLost(level)*Effects.Modify("reduceExpLostBy"+Kind(killer),1);
        if(getKarma()>0)percent*=RatesConfig.RATE_KARMA_EXP_LOST;
        long span=Realm.Data.ExpForLevel(level+1)-Realm.Data.ExpForLevel(level);
        long lost=Math.Min((long)Math.Round(span*percent/100),span/10);
        return war||Festival.Takes(this)?lost/4:lost;
    }
    /// <summary>Gives back part of what the last death took.</summary>
    internal void restoreExp(double percent)
    {
        long before=P.XpBeforeDeath;P.XpBeforeDeath=0;
        if(before>P.Xp){P.Xp+=(long)Math.Round((before-P.Xp)*percent/100);Changed();}
    }
    /// <summary>Everything a death costs (Player.doDie).</summary>
    void PayForDeath(Creature? killer)
    {
        P.XpBeforeDeath=0;
        var foe=killer?.asPlayer();
        // Whoever bears a cursed sword or a flag loses that and nothing else.
        bool spared=false;
        if(killer!=null&&Curses.Of(this) is {} curse){curse.Fall(this);spared=true;}
        else if(killer!=null)spared=FortFlags.Lost(this);
        if(killer!=null&&!spared&&foe?.isCursedWeaponEquipped()!=true&&!isCursedWeaponEquipped())
        {
            bool siege=isInsideZone(ZoneId.SIEGE),arena=isInsideZone(ZoneId.PVP),peace=PlayerConfig.PEACE_ZONE_DEATH_NO_PENALTY&&isInsideZone(ZoneId.PEACE),war=foe!=null&&foe!=this&&AtWar(this,foe);
            if(!peace&&!isInsideZone(ZoneId.ONLY_PVE))Scatter(killer,foe,siege,arena);
            if(!arena||siege)Dishonour(foe,war,siege);
            if(PlayerConfig.PLAYER_DELEVEL&&!isLucky()&&(siege||!arena)&&!isOnEvent()&&!isInsideZone(ZoneId.ONLY_PVE)&&!peace&&!InOlympiad)
            {
                long lost=DeathLoss(killer,war||siege&&isInSiege());
                P.XpBeforeDeath=P.Xp;Forfeit(lost);
            }
        }
        if(killer!=null)Weaken(killer);
        // Dying is a penance of its own.
        if(P.Karma>0)setKarma(P.Karma<200?0:P.Karma-P.Karma/4);
    }
    /// <summary>A kill between clans at war, or in a siege, moves their names up and down.</summary>
    void Dishonour(Player? foe,bool war,bool siege)
    {
        if(foe==null||foe==this||getClan() is not {} mine||foe.getClan() is not {} theirs||mine==theirs||P.AcademyMember||foe.P.AcademyMember)return;
        if(!war&&!(siege&&isInSiege()&&foe.isInSiege()&&isSiegeEnemy(foe)))return;
        if(!AntiFeed.Counts(foe,this))return;
        int points=FeatureConfig.REPUTATION_SCORE_PER_KILL;bool gains=mine.Reputation>0,loses=theirs.Reputation>0;
        if(gains){theirs.addReputationScore(points);theirs.broadcastClanStatus();}
        if(loses){mine.addReputationScore(-points);mine.broadcastClanStatus();}
    }
    const int PENALTY=5076,MOST_PENALTY=15;
    /// <summary>Monsters leave a mark on the dead that only time in a temple, or a scroll, takes away.</summary>
    void Weaken(Creature killer)
    {
        if(Effects.Running("ResurrectionSpecial")||isLucky()||isOnEvent()||isInsideZone(ZoneId.PVP)||isInsideZone(ZoneId.SIEGE)||isGM()||P.DeathPenaltyLevel>=MOST_PENALTY)return;
        double percent=Effects.Modify("reduceDeathPenaltyBy"+Kind(killer),1);
        if(!(getKarma()>0||Rnd.get(1,100)<=PlayerConfig.DEATH_PENALTY_CHANCE*percent)||killer.isPlayable()&&getKarma()<=0)return;
        P.DeathPenaltyLevel++;WearSkills();ShowForce();
        sendPacket(new SystemMessage(M.YOUR_DEATH_PENALTY_IS_NOW_LEVEL_S1).addInt(P.DeathPenaltyLevel));Changed();
    }
    /// <summary>What falls from the bag of the dead: a murderer's belongings, and more rarely anyone's.</summary>
    void Scatter(Creature killer,Player? foe,bool siege,bool arena)
    {
        if(isOnEvent()||InOlympiad||DuelId!=0||getKarma()<=0&&foe?.getClan() is {} his&&getClan() is {} own&&his.Wars.Contains(own.Id))return;
        if(siege&&getKarma()<=0||arena&&foe!=null&&!siege||isGM()&&!PvpConfig.KARMA_DROP_GM)return;
        int chance,item,equip,weapon,limit;bool murderer=getKarma()>0&&getPkKills()>=PvpConfig.KARMA_PK_LIMIT;
        if(murderer)(chance,item,equip,weapon,limit)=(RatesConfig.KARMA_RATE_DROP,RatesConfig.KARMA_RATE_DROP_ITEM,RatesConfig.KARMA_RATE_DROP_EQUIP,RatesConfig.KARMA_RATE_DROP_EQUIP_WEAPON,RatesConfig.KARMA_DROP_LIMIT);
        else if(!killer.isPlayable()&&getLevel()>4&&!Festival.Takes(this))(chance,item,equip,weapon,limit)=(RatesConfig.PLAYER_RATE_DROP,RatesConfig.PLAYER_RATE_DROP_ITEM,RatesConfig.PLAYER_RATE_DROP_EQUIP,RatesConfig.PLAYER_RATE_DROP_EQUIP_WEAPON,RatesConfig.PLAYER_DROP_LIMIT);
        else return;
        if(siege)chance/=4;
        if(chance<=0||Rnd.get(100)>=chance)return;
        int dropped=0;
        foreach(var i in P.Bag.Items.ToArray())
        {
            if(i.T is not {} t||i.Mana>=0||i.Expires!=0||i.Augment!=0||!t.Dropable||i.Id==57||t.IsQuestItem||Beast is Pet pet&&pet.Collar==i
                ||PvpConfig.KARMA_LIST_NONDROPPABLE_ITEMS.Contains(i.Id)||PvpConfig.KARMA_LIST_NONDROPPABLE_PET_ITEMS.Contains(i.Id))continue;
            if(Rnd.get(100)>=(i.Worn?t.isWeapon()?weapon:equip:item))continue;
            if(i.Worn)ItemDesk.TakeOff(this,i.Slot);
            if(P.Bag.Take(i,i.Count) is not {} part)continue;
            _=new DroppedItem(this,part,new Location(X+Rnd.get(-25,25),Y+Rnd.get(-25,25),Z+20));
            sendPacket(new SystemMessage(M.YOU_HAVE_DROPPED_S1).addItemName(part.Id));
            if(++dropped>=limit)break;
        }
        if(dropped>0)Changed();
    }
}
/// <summary>Whether one player may lay a hand on another who is not fair game: with the Ctrl key held, and outside towns.</summary>
internal static class Outlaws
{
    internal static bool Peaceful(Creature a,Creature b)=>(a.isPlayable()||a is Npc{T.Look:not null})&&(b.isPlayable()||b is Npc{T.Look:not null})&&GeneralConfig.PEACE_ZONE_MODE!=2&&(Calm(a)||Calm(b))&&!Hunted(a,b);
    /// <summary>Should the settings say so, no peaceful ground shelters murderers, and they may strike back at the flagged.</summary>
    static bool Hunted(Creature by,Creature on)=>PlayerConfig.ALT_GAME_KARMA_PLAYER_CAN_BE_KILLED_IN_PEACEZONE&&by.asPlayer() is {} a&&on.asPlayer() is {} b&&(b.getKarma()>0||a.getKarma()>0&&b.Flagged);
    /// <summary>Both in an arena, which a battlefield is not.</summary>
    internal static bool Arena(Creature a,Creature b)=>a.isInsideZone(ZoneId.PVP)&&!a.isInsideZone(ZoneId.SIEGE)&&b.isInsideZone(ZoneId.PVP)&&!b.isInsideZone(ZoneId.SIEGE);
    static bool Calm(Creature c)=>c.isInsideZone(ZoneId.PEACE)||c.isInsideZone(ZoneId.NO_PVP);
    /// <summary>A forced blow at another player or its creature.</summary>
    internal static bool MayForce(Player by,Creature on,bool tell)
    {
        if(on is Npc{T:{Look:not null} kind})
        {
            if(!kind.Attackable||on.isDead())return false;
            if(!Peaceful(by,on))return true;
            if(tell)by.sendPacket(M.YOU_MAY_NOT_ATTACK_THIS_TARGET_IN_A_PEACEFUL_ZONE);
            return false;
        }
        if(on.asPlayer() is not {} foe||foe==by||!on.isPlayable()||on.isDead()||by.getBlockCheckerArena()!=-1||foe.Watching!=null)return false;
        if(by.InOlympiad||foe.InOlympiad)return foe.isAutoAttackable(by);
        if(Peaceful(by,on)){if(tell)by.sendPacket(M.YOU_MAY_NOT_ATTACK_THIS_TARGET_IN_A_PEACEFUL_ZONE);return false;}
        return true;
    }
    /// <summary>A blessing keeps murderers ten levels above from the weak, and the weak from them.</summary>
    internal static bool Shielded(Creature from,Creature to)
    {
        static bool Blessed(Creature c,Creature other)=>c.asPlayer() is {} weak&&other.asPlayer() is {} strong&&weak.Effects.Running("ProtectionBlessing")&&strong.getKarma()>0&&strong.getLevel()-weak.getLevel()>=10&&!weak.isInsideZone(ZoneId.PVP);
        return from.isPlayable()&&to.isPlayable()&&(Blessed(to,from)||Blessed(from,to)||from.asPlayer() is {} a&&to.asPlayer() is {} b&&a!=b&&Curses.TooYoung(a,b));
    }
    /// <summary>The same for a harmful skill.</summary>
    internal static bool MayCurse(Player by,Creature on,bool force)
    {
        if(on.asPlayer() is not {} foe||foe==by||foe.Watching!=null||!(foe.isAutoAttackable(by)||force&&!by.InOlympiad&&!foe.InOlympiad))return false;
        if(Shielded(by,on))return false;
        if(Peaceful(by,on)){by.sendPacket(M.A_MALICIOUS_SKILL_CANNOT_BE_USED_IN_A_PEACE_ZONE);return false;}
        if(force&&Summon.Allied(by,foe)){by.sendPacket(M.FORCE_ATTACK_IS_IMPOSSIBLE_AGAINST_A_TEMPORARY_ALLIED_MEMBER_DURING_A_SIEGE);return false;}
        return true;
    }
    /// <summary>Those a harmful skill with an area spares and those it does not (affectobject/NotFriend).</summary>
    internal static bool Foe(Creature from,Creature to)
    {
        var me=from.asPlayer();var other=to.asPlayer();
        if(from==to)return false;
        if(me==null||other==null)return to is Player p?p.isAutoAttackable(from):to is not Npc n||(from is Npc a and not Summon&&n is not Summon?a.isMonster()!=n.isMonster():n.isAutoAttackable(from));
        if(me==other||Peaceful(from,to)||me.Q.Group!=null&&me.Q.Group==other.Q.Group||me.isOnEvent()&&!me.isOnSoloEvent()&&me.getTeam()==other.getTeam()||other.Watching!=null)return false;
        if(to.isInsideZone(ZoneId.SIEGE))return !Summon.Allied(me,other);
        if(from.isInsideZone(ZoneId.PVP)&&to.isInsideZone(ZoneId.PVP)||me.DuelId!=0&&me.DuelId==other.DuelId||me.InOlympiad&&other.InOlympiad&&me.OlympiadGame==other.OlympiadGame)return true;
        var mine=me.getClan();var theirs=other.getClan();
        if(mine!=null&&mine==theirs)return false;
        if(mine!=null&&theirs!=null&&mine.Wars.Contains(theirs.Id)&&theirs.Wars.Contains(mine.Id))return true;
        if(mine!=null&&theirs!=null&&mine.AllyId!=0&&mine.AllyId==theirs.AllyId)return false;
        if(from is Summon&&to==from.getTarget())return true;
        return other.Flagged||other.getKarma()>0;
    }
    /// <summary>Those a helpful skill with an area reaches (affectobject/Friend).</summary>
    internal static bool Friend(Creature from,Creature to)
    {
        var me=from.asPlayer();var other=to.asPlayer();
        if(from==to)return true;
        if(me==null)return to is Player p?!p.isAutoAttackable(from):to is not Npc n||(from is Npc a&&n is not Summon?a.isMonster()==n.isMonster():!n.isAutoAttackable(from));
        if(other==null)return to is Npc npc&&!npc.isMonster()&&!npc.isAutoAttackable(me);
        if(me==other||me.Q.Group!=null&&me.Q.Group==other.Q.Group)return true;
        if(from.isInsideZone(ZoneId.PVP)&&to.isInsideZone(ZoneId.PVP)||me.DuelId!=0&&me.DuelId==other.DuelId||me.InOlympiad&&other.InOlympiad)return false;
        var mine=me.getClan();var theirs=other.getClan();
        if(mine!=null&&mine==theirs)return true;
        if(mine!=null&&theirs!=null&&mine.Wars.Contains(theirs.Id)&&theirs.Wars.Contains(mine.Id))return false;
        if(mine!=null&&theirs!=null&&mine.AllyId!=0&&mine.AllyId==theirs.AllyId)return true;
        if(to.isInsideZone(ZoneId.SIEGE))return Summon.Allied(me,other);
        return !other.Flagged&&other.getKarma()==0;
    }
    /// <summary>What a skill makes of the caster in the eyes of others.</summary>
    internal static void Cast(Creature from,IEnumerable<Creature> hits,Skill skill)
    {
        if(from is Npc{T.Look:not null}){if(skill.isBad())foreach(var c in hits)Fakes.Strikes(from,c);return;}
        if(from.asPlayer() is not {} who)return;
        foreach(var c in hits)
        {
            if(skill.isBad()){if(c.isPlayable()||Fakes.Counts(c))who.updatePvPStatus(c);else if(c.isRaid()&&PvpConfig.FLAG_PLAYER_ON_RAID_ATTACK||c is Npc {Champion:true}&&PvpConfig.FLAG_PLAYER_ON_CHAMPION_ATTACK){if(from==who||PvpConfig.FLAG_PLAYER_ON_SUMMON_PET_RAID_CHAMPION_ATTACK)who.updatePvPStatus();}continue;}
            if(c.asPlayer()==who)continue;
            // Helping one of those is a crime only when it fights or has murdered.
            if(c is Npc{T.Look:not null} odd){if(Fakes.Counts(odd)&&(odd.getScriptValue()!=0||odd.getKarma()>0))who.updatePvPStatus();continue;}
            bool guarded=c.asPlayer() is {} ally&&PvpConfig.SUPPORT_FLAGGED_ALLY_NO_FLAG&&(who.Q.Group!=null&&who.Q.Group==ally.Q.Group||who.getClan()!=null&&who.getClan()==ally.getClan()||who.isInSiege());
            if(skill.getEffectPoint()>0&&c.isMonster()||c.asPlayer() is {} other&&c.isPlayable()&&(other.Flagged&&!guarded||other.getKarma()>0))who.updatePvPStatus();
        }
    }
}
