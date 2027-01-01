using HighFiveQuests;
using static Wire;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>The effects that do more than change a number: they give things, move people, call helpers or watch over a state.</summary>
internal static class MoreEffects
{
    // Upkeep of toggles
    internal static bool Drains(string name)=>name is "MpConsumePerLevel" or "SilentMove" or "Relax" or "ChameleonRest" or "FakeDeath";
    /// <summary>One beat of a toggle. False when it cannot go on.</summary>
    internal static bool Drain(BuffInfo b,EffectDef e)
    {
        var on=b.getEffected();var p=on as Player;
        double cost=e.Number("power")*e.Int("ticks",5)*PlayerConfig.EFFECT_TICK_RATIO/1000.0;
        if(e.Name=="MpConsumePerLevel"&&b.getSkill().getAbnormalTime()<=0)cost*=(on.getLevel()-1)/7.5;
        if(e.Name is "Relax" or "ChameleonRest"&&p is {Sitting:false})return false;
        if(e.Name=="Relax"&&b.getSkill().isToggle()&&on.getCurrentHp()+1>MostHp(on)){p?.sendPacket(M.THAT_SKILL_HAS_BEEN_DE_ACTIVATED_AS_HP_WAS_FULLY_RECOVERED);return false;}
        if(cost<=0)return true;
        if(cost>on.getCurrentMp()&&(b.getSkill().isToggle()||e.Name=="ChameleonRest")){p?.sendPacket(M.YOUR_SKILL_WAS_DEACTIVATED_DUE_TO_LACK_OF_MP);return false;}
        // Mana of characters comes in whole points; what is left over counts with the next beat.
        b.Owed+=cost;int whole=(int)b.Owed;b.Owed-=whole;on.setCurrentMp(on.getCurrentMp()-whole);return true;
    }
    static double MostHp(Creature c)=>Math.Min(c.getMaxHp(),(int)c.Effects.Modify("maxRecoverableHp",c.getMaxHp()));

    // Healing
    static void Tell(Creature from,Creature to,M own,M by,double amount)
    {
        if(to is not Player p)return;
        p.sendPacket(from!=to?new SystemMessage(by).addString(from.getName()).addInt(Java.Int(amount)):new SystemMessage(own).addInt(Java.Int(amount)));
    }
    internal static void Heal(Creature from,Creature to,double amount,Skill? skill)
    {
        if(to.isDead()||to is Door||to.isInvul()&&skill?.isStatic()!=true)return;
        amount=Math.Max(0,Math.Min(amount,MostHp(to)-to.getCurrentHp()));
        if(amount>0)to.setCurrentHp(to.getCurrentHp()+amount);
        Tell(from,to,M.S1_HP_HAS_BEEN_RESTORED,M.S2_HP_HAS_BEEN_RESTORED_BY_C1,amount);
    }
    internal static void Refresh(Creature from,Creature to,double amount)
    {
        if(to.isDead()||to is Door)return;
        amount=Math.Max(0,Math.Min(amount,Math.Min(to.getMaxMp(),(int)to.Effects.Modify("maxRecoverableMp",to.getMaxMp()))-to.getCurrentMp()));
        if(amount>0)to.setCurrentMp(to.getCurrentMp()+amount);
        Tell(from,to,M.S1_MP_HAS_BEEN_RESTORED,M.S2_MP_HAS_BEEN_RESTORED_BY_C1,amount);
    }
    static void Brace(Creature from,Creature to,double amount)
    {
        if(to is not Player p||p.isDead())return;
        amount=Math.Max(0,Math.Min(amount,Math.Min(p.getMaxCp(),(int)p.Effects.Modify("maxRecoverableCp",p.getMaxCp()))-p.getCurrentCp()));
        if(amount>0)p.setCurrentCp(p.getCurrentCp()+amount);
        Tell(from,to,M.S1_CP_HAS_BEEN_RESTORED,M.S2_CP_HAS_BEEN_RESTORED_BY_C1,amount);
    }
    /// <summary>Whether a chain of healing may jump to a bystander.</summary>
    static bool Welcome(Player? by,Creature c)
    {
        if(c.asPlayer() is not {} other||by==null||by==other)return !(c.asPlayer()?.isAlikeDead()??false);
        if(c.isDead()||other.isAlikeDead()||other.Watching!=null||other.InOlympiad||by.DuelId!=0&&by.DuelId==other.DuelId)return false;
        var mine=by.getClan();var theirs=other.getClan();
        if(mine!=null&&theirs!=null&&mine.Wars.Contains(theirs.Id)&&theirs.Wars.Contains(mine.Id))return false;
        if(by.Q.Group!=null&&by.Q.Group==other.Q.Group)return true;
        if(other.isInsideZone(ZoneId.PVP))return false;
        if(mine!=null&&theirs!=null&&(mine==theirs||mine.AllyId!=0&&mine.AllyId==theirs.AllyId)||by.Q.Group?.Channel is {} channel&&channel==other.Q.Group?.Channel)return true;
        return !other.Flagged&&other.getKarma()<=0;
    }
    static void Chain(Skill skill,EffectDef e,Creature from,Creature to)
    {
        if(to.isDead()||to is Door)return;
        var by=from.asPlayer();var all=new List<Creature>{to};
        if(by?.isInOlympiadMode()!=true)all.AddRange(World.getVisibleObjectsInRange<Creature>(to,skill.getAffectRange()).Where(c=>c!=to&&c.isPlayable()&&!c.isDead()&&c.InstanceId==to.InstanceId&&Welcome(by,c)));
        all=[..all.OrderBy(c=>c.getCurrentHp()/c.getMaxHp())];
        for(int i=Math.Min(e.Int("count"),all.Count)-1;i>=0;i--)
        {
            int percent=Math.Max(e.Int("power")-e.Int("step")*i,e.Int("floor"));
            if(percent>0)Heal(from,all[i],all[i].getMaxHp()*percent/100.0,null);
        }
    }

    // Effects taken away
    /// <summary>What one skill takes from another creature: the latest first, as many as luck allows (calcCancelStealEffects).</summary>
    internal static List<BuffInfo> Loosened(Creature from,Creature to,Skill skill,string slot,int rate,int max)
    {
        var hit=new List<BuffInfo>();if(max<=0)return hit;
        double final=rate/Math.Max(.01,1-(to.Effects.Modify("cancelVuln",0)+from.Effects.Modify("cancelProf",0))/100);
        bool Goes(BuffInfo b)
        {
            var s=b.getSkill();
            if(slot=="DEBUFF")return s.isDebuff()&&s.Dispellable&&Rnd.get(100)<=rate;
            if(!s.Stealable)return false;
            int chance=(int)(final*(skill.getMagicLevel()>0?1+(skill.getMagicLevel()-s.getMagicLevel())/100.0:1));
            return Rnd.get(100)<Math.Clamp(chance,skill.LeastChance,skill.MostChance);
        }
        // Songs and dances are the last a cancel looks at in the list, so they are the first to go.
        foreach(var b in to.Effects.Active.Reverse().OrderByDescending(b=>b.getSkill().Dance).ToArray())
            if(Goes(b)){hit.Add(b);if(hit.Count>=max)break;}
        return hit;
    }
    /// <summary>The level a triggered skill grows to when its target already has it.</summary>
    internal static Skill Scaled(EffectDef e,Skill skill,Creature on)=>
        e.Int("skillLevelScaleTo") is >0 and var top&&on.Effects.getBuffInfoBySkillId(skill.getId()) is {} have&&SkillData.getInstance().getSkill(skill.getId(),Math.Min(top,have.getSkill().getLevel()+1)) is {} grown?grown:skill;
    /// <summary>Whether something with a chance of its own works on a target (calcProbability).</summary>
    static bool Takes(Creature from,Creature to,Skill skill,double chance)
    {
        int wit=(int)(to is Npc n?n.T.Int:to.Stat("INT"));
        return Rnd.get(100)<(skill.getMagicLevel()+chance-to.getLevel()+30-wit)*Combat.Attribute(from,to,skill)*Traits.General(from,to,skill.Trait,false);
    }

    // Moving people
    static void Fly(Creature who,int x,int y,int z,FlyType type)
    {
        who.abortAttack();var end=Route.End(who,x,y,z);(x,y,z)=(end.getX(),end.getY(),who.Settle(end.getX(),end.getY(),end.getZ()));
        who.broadcastPacket(new FlyToLocation(who,x,y,z,type));
        if(who is Player p)p.Session.Shift(new(x,y,z,p.Heading));else who.setXYZ(x,y,z);
        who.broadcastPacket(new RawPacket(Packet((int)ServerPackets.VALIDATE_LOCATION,who.ObjectId,x,y,z,who.Heading)));
    }
    static void Charge(Skill skill,Creature from,Creature to)
    {
        if(from.isMovementDisabled())return;
        double dx=(double)to.X-from.X,dy=(double)to.Y-from.Y,distance=double.Hypot(dx,dy);
        if(distance>2000)return;
        int offset=Math.Max(5,Math.Max(skill.FlyRadius,30)-Math.Abs(to.Z-from.Z));
        if(distance<1||distance<=offset)return;
        Fly(from,from.X+(int)((distance-offset)*dx/distance),from.Y+(int)((distance-offset)*dy/distance),to.Z,FlyType.CHARGE);
    }
    static void Summon(Player caller,Player called,int item,int count)
    {
        if(called==caller||!SummonRequestHolder.checkSummonTargetStatus(called,caller))return;
        if(item!=0&&count!=0)
        {
            if(!called.destroyItemByItemId(ItemProcessType.FEE,item,count,caller,false)){called.sendPacket(new SystemMessage(M.S1_IS_REQUIRED_FOR_SUMMONING).addItemName(item));return;}
            called.sendPacket(new SystemMessage(M.S1_HAS_DISAPPEARED).addItemName(item));
        }
        long until=GameWorld.Now+30000;
        called.Ask(new SystemMessage(M.C1_WISHES_TO_SUMMON_YOU_FROM_S2_DO_YOU_ACCEPT).addString(caller.getName()).addZoneName(caller.X,caller.Y,caller.Z),30000,caller.ObjectId,yes=>
        {
            if(!yes||GameWorld.Now>until||!caller.Present||!SummonRequestHolder.checkSummonTargetStatus(called,caller))return;
            called.setInstanceId(caller.InstanceId);called.teleToLocation(caller.getLocation(),true);
        });
    }

    // Things given
    static void Give(Player p,int id,long count,int low=0,int high=0)
    {
        if(ItemData.getInstance().getTemplate(id)==null||count<=0)return;
        var made=p.P.Bag.Add(id,count);
        if(high>0&&count==1)made.Enchant=Rnd.get(low,high);
        p.sendPacket(made.Enchant>0&&count==1?new SystemMessage(M.YOU_HAVE_OBTAINED_A_S1_S2).addInt(made.Enchant).addItemName(id):count>1?new SystemMessage(M.YOU_HAVE_OBTAINED_S2_S1).addItemName(id).addLong(count):new SystemMessage(M.YOU_HAVE_OBTAINED_S1).addItemName(id));
        p.Changed();
    }
    static void Unpack(Player p,EffectDef e)
    {
        double roll=Rnd.nextDouble()*100,sum=0;
        foreach(var (chance,items) in e.Boxes)
        {
            if(roll>=sum&&roll<sum+chance){foreach(var i in items)Give(p,i.Id,(int)(i.Count*RatesConfig.RATE_EXTRACTABLE),i.Low,i.High);return;}
            sum+=chance;
        }
        p.sendPacket(M.THERE_WAS_NOTHING_FOUND_INSIDE);
    }
    static void Convert(Player p)
    {
        if(p.isAlikeDead()||p.Desk.Enchanting||p.P.Bag.Worn(Doll.RHAND) is not {T:{} t} old||old.Augment!=0)return;
        int to=t.Field("change_weaponId");if(to<=0)return;
        int element=old.Element,power=old.Power,enchant=old.Enchant;
        if(!ItemDesk.TakeOff(p,Doll.RHAND)||p.P.Bag.Take(old,1)==null)return;
        var made=p.P.Bag.Add(to,1);made.Enchant=enchant;if(element>=0){made.Element=element;made.Power=power;}
        p.P.Bag.Wear(made);
        p.sendPacket(enchant>0?new SystemMessage(M.EQUIPPED_S1_S2).addInt(enchant).addItemName(to):new SystemMessage(M.YOU_HAVE_EQUIPPED_YOUR_S1).addItemName(to));
        p.Changed();
    }
    static readonly double[][] keys=[[.0002,.0264,.7695],[.0003,.0279,.7568],[.0003,.0269,.7334],[.0003,.0284,.8034],[.0005,.0356,.9065],[.0009,.0373,.8572],[.0043,.0671,.9593]];
    static void Unlock(Skill skill,Player p,Npc chest)
    {
        if(chest.T.Kind!="Chest"||chest.isDead()||chest.InstanceId!=p.InstanceId)return;
        int level=p.getLevel(),its=chest.getLevel(),gap=Math.Abs(its-level),rank=skill.getLevel(),chance=100;
        switch(skill.getId())
        {
            case 27:chance=100-gap*(its-rank*4+(level<=77?22:21)<=0?3:6);break;
            case 2065:chance=Math.Min(60,60-(its-(rank-1)*15));break;
            case 22271:chance=100-gap*3;break;
            case 2229:
                int above=its-(19+(rank-1)*10);
                if(rank<=keys.Length&&above>0){var k=keys[rank-1];chance=(int)((k[0]*above*above-k[1]*above+k[2])*100);}
                break;
            case 3155:chance=90;break;
        }
        if(gap>(level<=77?6:5))chance=0;
        // Even a perfect hand finds the real treasure once in ten times only.
        if(Rnd.get(100)<chance*10/100){p.broadcastSocialAction(3);chest.Unlocked=true;chest.reduceCurrentHp(chest.getMaxHp(),p,skill);}
        else {p.broadcastSocialAction(13);chest.deleteMe();}
    }

    // What begins and ends with a lasting effect
    internal static void Began(BuffInfo b)
    {
        var on=b.getEffected();var p=on as Player;
        foreach(var e in b.Effects)
            switch(e.Name)
            {
                case "Relax":case "ChameleonRest":p?.SitDown(true);break;
                case "FakeDeath":if(p!=null){p.Feign();Vanish(p,PlayerConfig.FAKE_DEATH_UNTARGET);}break;
                case "Hide":if(p!=null){p.setInvisible(true);Vanish(p);}break;
                case "Disarm":if(p?.P.Bag.Worn(Doll.RHAND) is {} arm&&arm.Id!=ItemDesk.COMBAT_FLAG)ItemDesk.TakeOff(p,Doll.RHAND);break;
                case "Passive":if(on is Npc calm&&calm.isAttackable()&&!calm.isRaid()){calm.clearAggroList();calm.setTarget(null);calm.setWalking();calm.getAI().setIntentionActive();}break;
                case "Distrust":Confuse(b.getEffector(),on);break;
                case "Grow":if(on is Npc big&&big.T.GrownRadius>0){big.setCollisionRadius(big.T.GrownRadius);big.setCollisionHeight(big.T.GrownHeight);if(big.Present)big.broadcastInfo();}break;
                case "NevitsHourglass":if(p!=null)Esteem.Hold(p);break;
                case "CrystalGradeModify":if(p!=null){p.P.GradeBonus=e.Int("grade");p.WearSkills();p.Changed();}break;
                case "BlockChat":Mute(p,PenaltyType.CHAT_BAN,b);break;
                case "BlockParty":Mute(p,PenaltyType.PARTY_BAN,b);break;
                case "Flag":p?.Changed();p?.Relate();break;
                case "ClanGate":if(p?.getClan() is {} clan)foreach(var m in clan.Online.Values.ToArray())if(GameWorld.Current.Of(m) is {} mate&&mate!=p)mate.sendPacket(M.COURT_MAGICIAN_THE_PORTAL_HAS_BEEN_CREATED);break;
            }
    }
    internal static void Over(BuffInfo b)
    {
        var on=b.getEffected();var p=on as Player;
        foreach(var e in b.Effects)
            switch(e.Name)
            {
                case "FakeDeath":p?.Arise();break;
                case "Transformation":p?.FormOver(e.Int("id"));break;
                case "Hide":if(p!=null&&!p.Hiding&&!p.Effects.Running("Hide"))p.setInvisible(false);break;
                case "Distrust" or "Passive":if(on is Npc{Removed:false} n&&!n.isDead()){n.clearAggroList();n.setTarget(null);n.setWalking();n.getAI().setIntentionActive();}break;
                case "Grow":if(on is Npc small&&small.T.GrownRadius>0){small.setCollisionRadius(small.T.Radius);small.setCollisionHeight(small.T.Height);if(small.Present)small.broadcastInfo();}break;
                case "NevitsHourglass":if(p!=null)Esteem.Release(p);break;
                case "CrystalGradeModify":if(p!=null){p.P.GradeBonus=0;p.WearSkills();p.Changed();}break;
                case "BlockChat":Unmute(p,PenaltyType.CHAT_BAN);break;
                case "BlockParty":Unmute(p,PenaltyType.PARTY_BAN);break;
                case "Flag":if(p is {Present:true}){p.Changed();p.Relate();}break;
                case "ResurrectionSpecial":
                    if(on.asPlayer() is {Present:true,InOlympiad:false} lost&&on is Player or Pet)
                    {
                        // The offer follows the death that ended the blessing.
                        var by=on is Pet?lost:b.getEffector().asPlayer()??lost;double power=e.Number("power");
                        ThreadPool.schedule(()=>{if(on.Present&&on.isDead())Revival.Offer(by,on,power);},1);
                    }
                    break;
            }
    }
    /// <summary>A ban by a skill ends with the skill at the latest, even if its bearer has left by then.</summary>
    static void Mute(Player? p,PenaltyType type,BuffInfo b)
    {
        if(p!=null)Penalties.Start(new(){Key=p.ObjectId.ToString(),Affect=PenaltyAffect.CHARACTER,Type=type,Expires=b.Until==long.MaxValue?0:GameWorld.Millis+Math.Max(0,b.Until-GameWorld.Now)});
    }
    static void Unmute(Player? p,PenaltyType type){if(p!=null&&Penalties.Find(p.ObjectId.ToString(),PenaltyAffect.CHARACTER,type) is {} ban)Penalties.Stop(ban);}
    /// <summary>Whoever was after someone who is gone from sight gives up.</summary>
    static void Vanish(Player p,bool untarget=true)
    {
        foreach(var c in GameWorld.Current.Objects.Values.OfType<Creature>().Where(c=>c!=p&&c.Present&&c.InstanceId==p.InstanceId&&(c.getTarget()==p||(c as Npc)?.getHating(p)>0)).ToArray())
        {
            if(c is Npc{} n and not HighFiveWorld.Summon){n.stopHating(p);if(n.Target==p){n.setTarget(null);n.abortCast();n.abortAttack();}if(n.getMostHated()==null)n.getAI().setIntentionActive();}
            else {if(untarget)c.setTarget(null);c.abortAttack();c.abortCast();if(c is Player hunter)hunter.Session.Halt();}
        }
    }
    static void Confuse(Creature from,Creature on)
    {
        bool Fit(Npc n)=>n.isMonster()&&!n.isDead()&&n.T.Kind!="Chest"&&!n.isRaid()&&!n.isRaidMinion()&&n.isAttackable();
        // Monsters only one player meets have nobody to turn against.
        if(on is not Npc odd||!Fit(odd)||odd is FieldPrey){(from as Player)?.sendPacket(M.INVALID_TARGET);return;}
        if(World.getVisibleObjectsInRange<Npc>(odd,1100).Where(n=>n!=odd&&Fit(n)).ToList() is not {Count:>0} near)return;
        odd.clearAggroList();odd.addDamageHate(near[Rnd.get(near.Count)],0,int.MaxValue);
        (from as Player)?.sendPacket(M.YOU_HAVE_SUCCEEDED_IN_CONFUSING_THE_ENEMY);
    }

    /// <summary>Works off an effect that happens at once. False when it is none of these.</summary>
    internal static bool Instant(Skill skill,EffectDef e,Creature from,Creature to)
    {
        var on=to as Player;var by=from as Player;double power=e.Number("power");
        switch(e.Name)
        {
            // Given and learned
            case "RestorationRandom":if(on!=null)Unpack(on,e);return true;
            case "Restoration":
                int gift=e.Int("itemId"),many=e.Int("itemCount"),plus=e.Int("itemEnchantmentLevel");
                if(gift<=0||many<=0)on?.sendPacket(M.THERE_WAS_NOTHING_FOUND_INSIDE);
                else if(on!=null)Give(on,gift,many,plus,plus);
                else if(to is Pet pet){pet.Record.Items.Add(gift,many);pet.Owner.Changed();}
                return true;
            case "SetSkill":if(on!=null&&SkillData.getInstance().getSkill(e.Int("skillId"),e.Int("skillLevel",1)) is {} lesson)on.addSkill(lesson,true);return true;
            case "GiveSp":by?.addExpAndSp(0,e.Number("sp"));return true;
            case "ConvertItem":if(on!=null)Convert(on);return true;
            case "Recovery":on?.Q.ReduceDeathPenalty();return true;
            case "VitalityPointUp":on?.Enliven(e.Int("value"));return true;
            case "ChangeHairStyle":if(on!=null){on.P.HairStyle=e.Int("value");on.Changed();}return true;
            case "ChangeHairColor":if(on!=null){on.P.HairColor=e.Int("value");on.Changed();}return true;
            case "ChangeFace":if(on!=null){on.P.FaceStyle=e.Int("value");on.Changed();}return true;
            case "SummonAgathion":on?.Call(e.Int("npcId"));return true;
            case "UnsummonAgathion":by?.Call(0);return true;
            case "OpenDwarfRecipeBook":case "OpenCommonRecipeBook":
                if(by==null)return true;
                if(by.Stall!=null){by.sendPacket(M.ITEM_CREATION_IS_NOT_POSSIBLE_WHILE_ENGAGED_IN_A_TRADE);return true;}
                Crafting.Book(by,e.Name=="OpenDwarfRecipeBook");return true;
            case "Ride":on?.mount(e.Int("npcId"),0,false);return true;
            // Life, mana and combat points
            case "CpHeal":Brace(from,to,power);return true;
            case "CpHealPercent":if(on!=null)Brace(from,to,on.getMaxCp()*power/100);return true;
            case "CpDamPercent":if(on!=null&&!on.isDead())on.setCurrentCp(on.getCurrentCp()-on.getCurrentCp()*power/100);return true;
            case "HpByLevel":case "MpByLevel":
                bool life=e.Name=="HpByLevel";double had=life?from.getCurrentHp():from.getCurrentMp(),room=(life?from.getMaxHp():from.getMaxMp())-had,gain=Math.Max(0,Math.Min(power,room));
                if(life)from.setCurrentHp(had+gain);else from.setCurrentMp(had+gain);
                by?.sendPacket(new SystemMessage(life?M.S1_HP_HAS_BEEN_RESTORED:M.S1_MP_HAS_BEEN_RESTORED).addInt((int)gain));return true;
            case "ChainHeal":Chain(skill,e,from,to);return true;
            case "ManaHealByLevel":
                double mana=to.Effects.Modify("manaCharge",power);
                int over=to.getLevel()-skill.getMagicLevel();
                if(over>5)mana*=over>=15?0:1-(over-5)*.1;
                Refresh(from,to,mana);return true;
            case "StaticDamage":Combat.Hurt(from,to,skill,power,false);return true;
            case "MagicalDamageByAbnormal":
                bool wild=Combat.MagicCritical(from);
                Combat.Hurt(from,to,skill,Math.Max(1,(int)Combat.Magical(from,to,skill,wild)*(to.Effects.getBuffs().Count*.3+1.3)/4),wild);return true;
            // Force and souls
            case "FocusEnergy":on?.Charge(1,e.Int("charge"));return true;
            case "FocusMaxEnergy":
                if(on!=null&&(on.getSkillLevel(992) is >0 and var sonic?sonic:on.getSkillLevel(993)) is >0 and var most)on.Charge(Math.Max(0,most-on.Charges),most);
                return true;
            case "FocusSouls":
                if(on==null||on.isAlikeDead()||on.MostSouls<=0)return true;
                if(on.Souls>=on.MostSouls)on.sendPacket(M.SOUL_CANNOT_BE_INCREASED_ANYMORE);else on.Absorb(Math.Min(e.Int("charge"),on.MostSouls-on.Souls));
                return true;
            // Effects of others
            case "DispelAll":var lost=to.Effects.Active.ToList();to.stopAllEffects();CancelReturn.Plan(from,to,lost);return true;
            case "StealAbnormal":
                if(on==null||from==to)return true;
                foreach(var b in Loosened(from,to,skill,e.Text("slot","BUFF"),e.Int("rate"),e.Int("max")))
                {
                    to.Effects.stopSkillEffects(b.getSkill().getId());
                    from.Effects.Add(new(to,from,b.getSkill(),b.Until){Effects=b.Effects});
                }
                return true;
            case "Detection":
                if(by!=null&&on!=null&&on.isInvisible()&&!(by.Q.Group!=null&&by.Q.Group==on.Q.Group)&&!(by.getClan() is {} own&&on.getClan() is {} other&&(own==other||own.AllyId!=0&&own.AllyId==other.AllyId)))on.Effects.stopEffects(AbnormalType.HIDE);
                return true;
            case "SkillTurning":if(!to.isRaid()&&to.isCastingNow()&&Takes(from,to,skill,e.Int("chance",100)))to.abortCast();return true;
            case "TransferHate":
                if(!Takes(from,to,skill,e.Int("chance",100)))return true;
                foreach(var n in World.getVisibleObjectsInRange<Npc>(from,skill.getAffectRange()))
                    if(!n.isDead()&&n.getHating(from) is >0 and var hate){n.stopHating(from);n.addDamageHate(to,0,hate);}
                return true;
            // Places
            case "EnemyCharge":Charge(skill,from,to);return true;
            case "Blink":
                double turn=LocationUtil.convertHeadingToDegree(to.Heading)*Math.PI/180+Math.PI+skill.FlyCourse*Math.PI/180;
                if(from!=to)to.abortCast();
                Fly(to,to.X+(int)(Math.Cos(turn)*skill.FlyRadius),to.Y+(int)(Math.Sin(turn)*skill.FlyRadius),to.Z,FlyType.DUMMY);return true;
            case "TeleportToTarget":
                double back=(LocationUtil.convertHeadingToDegree(to.Heading)+180)*Math.PI/180;
                Fly(from,to.X+(int)(25*Math.Cos(back)),to.Y+(int)(25*Math.Sin(back)),to.Z,FlyType.DUMMY);return true;
            case "Bluff":
                if(Siege.IsCamp(to)||to.isRaid()||to.isRaidMinion()||!Takes(from,to,skill,e.Int("chance",100)))return true;
                to.broadcastPacket(new RawPacket(Packet((int)ServerPackets.START_ROTATING,to.ObjectId,to.Heading,1,65535)));
                to.broadcastPacket(new RawPacket(Packet((int)ServerPackets.FINISH_ROTATING,to.ObjectId,from.Heading,65535,0)));
                to.Heading=from.Heading;return true;
            case "RunAway":
                if(to is Npc coward&&!coward.isRaid()&&Rnd.get(100)<power){coward.abortCast();coward.abortAttack();coward.getAI().setIntentionActive();SkillEffects.Flee(from,coward);}
                return true;
            case "CallPc":if(by!=null&&on!=null)Summon(by,on,e.Int("itemId"),e.Int("itemCount"));else if(on!=null&&from!=to){var aim=on.Target;on.teleToLocation(from.getLocation(),0);on.Target=aim;}return true;
            case "CallParty":
                if(by?.getParty() is {} party)foreach(var m in party.getMembers().Where(m=>m!=by&&SummonRequestHolder.checkSummonTargetStatus(m,by)))
                {
                    if(m.Beast is {T.Race:"SIEGE_WEAPON"} engine)engine.unSummon(m);
                    m.setInstanceId(by.InstanceId);m.teleToLocation(by.getLocation(),true);
                }
                return true;
            // Traps, chests, corpses and doors
            case "SummonTrap":if(by!=null)TrapNpc.Lay(by,skill,e);return true;
            case "TrapDetect":if(to is TrapNpc hidden&&hidden.getLevel()<=power&&by!=null)hidden.setDetected(by);return true;
            case "TrapRemove":
                if(to is not TrapNpc trap)return true;
                if(by!=null&&!trap.ShownTo(by)){by.sendPacket(M.INVALID_TARGET);return true;}
                if(trap.getLevel()>power)return true;
                if(by!=null)GameWorld.Current.Events.Trapped(trap,by,TrapAction.TRAP_DISARMED);
                trap.deleteMe();by?.sendPacket(M.THE_TRAP_DEVICE_HAS_BEEN_STOPPED);return true;
            case "OpenChest":if(by!=null&&to is Npc chest)Unlock(skill,by,chest);return true;
            case "Sweeper":
                if(by!=null&&to is Npc{Sweep:{} loot} corpse&&Rewards.Spoiled(by,corpse,false)&&Rewards.Room(by,loot,false)){corpse.Sweep=null;foreach(var (id,count) in loot)Rewards.Hand(by,id,count,corpse);}
                return true;
            case "DetectHiddenObjects":(to as Door)?.Reveal();return true;
            case "SummonCubic":if(on!=null)Cubics.Call(by??on,on,skill,e);return true;
            // Fortresses
            case "TakeFortStart":if(by?.getClan() is {} trying)FortOf(by)?.getSiege().Announce(new SystemMessage(M.S1_CLAN_IS_TRYING_TO_DISPLAY_A_FLAG).addString(trying.Name));return true;
            case "TakeFort":if(by?.getClan() is {} winner&&FortOf(by) is {} fort&&fort.getSiege().isInProgress()&&fort.getSiege().checkIsAttacker(winner))fort.Take(winner);return true;
        }
        return false;
    }
    static Fort? FortOf(Creature c)=>FortManager.getInstance().Near(c.X,c.Y,c.Z);
}
