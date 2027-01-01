using HighFiveQuests;
using static Wire;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>Kinds of attack and the resistance against them (TraitType, AttackTrait and DefenceTrait).</summary>
internal static class Traits
{
    static readonly HashSet<string> weapons=["SWORD","BLUNT","DAGGER","POLE","FIST","BOW","ETC","DUAL","DUALFIST","RAPIER","CROSSBOW","ANCIENTSWORD","DUALDAGGER"];
    internal static bool OfArms(string trait)=>weapons.Contains(trait);
    static bool Weakness(string trait)=>trait.EndsWith("_WEAKNESS",StringComparison.Ordinal)||trait is "VALAKAS" or "ANESTHESIA";
    static readonly string[] weak=["BUG_WEAKNESS","ANIMAL_WEAKNESS","PLANT_WEAKNESS","BEAST_WEAKNESS","DRAGON_WEAKNESS","GIANT_WEAKNESS","CONSTRUCT_WEAKNESS","VALAKAS","ANESTHESIA"];
    /// <summary>The sum of all running bonuses of one kind and whether there is any. A hundred percent makes immune.</summary>
    static (double Sum,bool Any) Of(Creature who,string effect,string trait)
    {
        double sum=0;bool any=false;
        foreach(var e in who.Effects.Working(effect))if(e.Text(trait).Length>0){sum+=e.Number(trait)/100;any=true;}
        return (sum,any);
    }
    static double Defence(Creature who,string trait)=>Of(who,"DefenceTrait",trait).Sum;
    /// <summary>The kind of blow a creature strikes with what it holds.</summary>
    internal static string Arm(Creature who)
    {
        var arm=who is Player p?p.P.Bag.Worn(Doll.RHAND)?.T:who is Npc n&&n.getRightHandItem()>0?ItemData.getInstance().getTemplate(n.getRightHandItem()):null;
        return arm is {} t&&t.isWeapon()&&weapons.Contains(t.GearType)?t.GearType:who is Npc bare?bare.T.getBaseAttackType().ToString():"FIST";
    }
    internal static double General(Creature from,Creature to,string trait,bool ignoreResistance)
    {
        if(trait is "NONE" or "")return 1;
        var guard=Of(to,"DefenceTrait",trait);
        if(guard.Sum>=1)return 0;
        var edge=Of(from,"AttackTrait",trait);
        if(Weakness(trait)){if(!edge.Any||!guard.Any)return 1;}
        else if(OfArms(trait)||ignoreResistance)return 1;
        return Math.Clamp(1+edge.Sum-guard.Sum,.05,2);
    }
    internal static double OfWeapon(Creature from,Creature to)=>1-Defence(to,Arm(from));
    /// <summary>What the weapon and the weaknesses of the target make of a blow.</summary>
    internal static double Blow(Creature from,Creature to)
    {
        double all=OfWeapon(from,to);
        foreach(string w in weak)all*=General(from,to,w,true);
        return Math.Clamp(all,.05,2);
    }
}
/// <summary>The formulas of a fight (Formulas).</summary>
internal static class Combat
{
    const int FRONT=0,SIDE=1,BACK=2;
    const double COUNTER_REACH=40;
    internal const int MISSED=0x80,SHIELDED=0x40;
    static readonly string[] elements=["fire","water","wind","earth","holy","dark"];
    static bool Pvp(Creature from,Creature to)=>from.isPlayable()&&to.isPlayable();
    static double Near(int side)=>side switch{BACK=>1.2,SIDE=>1.1,_=>1};
    /// <summary>What effects that ask for a side of the target make of a rate.</summary>
    static double Placed(Creature from,int side,string effect)
    {
        double all=1;string name=side switch{BACK=>"BACK",SIDE=>"SIDE",_=>"FRONT"};
        foreach(var e in from.Effects.Working(effect))if(e.Text("position","FRONT")==name)all*=1+e.Number("amount")/100;
        return all;
    }
    static double Spread(bool on)=>on?1+(Rnd.nextDouble()*2-1)*.1:1;

    /// <summary>How the shield of the target does: 0 not at all, 1 it takes part of the blow, 2 all of it.</summary>
    internal static int Shield(Creature from,Creature to,bool critical)
    {
        if(to is not Player p||p.P.Bag.Worn(Doll.LHAND)?.T?.GearType!="SHIELD")return 0;
        double rate=p.Stat("rShld")*GearData.Bonus("DEX",(int)p.Stat("DEX"));
        if(rate<=1e-6)return 0;
        int angle=(int)p.Effects.Modify("shieldDefAngle",0)+120;
        if(angle<360&&Math.Abs(Math.IEEERemainder(p.calculateDirectionTo(from)-LocationUtil.convertHeadingToDegree(p.Heading),360))>angle/2)return 0;
        if(Traits.Arm(from)=="BOW")rate*=1.3;
        if(critical)rate*=3;
        int perfect=PlayerConfig.ALT_PERFECT_SHLD_BLOCK;
        int result=100-perfect<Rnd.get(100)?2:rate>Rnd.get(100)?1:0;
        if(result>0)p.sendPacket(result==1?M.YOUR_SHIELD_DEFENSE_HAS_SUCCEEDED:M.YOUR_EXCELLENT_SHIELD_DEFENSE_WAS_A_SUCCESS);
        return result;
    }
    static double Armour(Creature from,Creature to,Skill? skill,int shield)
    {
        double def=to.getPDef();
        if(shield==1&&!PlayerConfig.ALT_GAME_SHIELD_BLOCKS)def+=to.Stat("sDef");
        if(Pvp(from,to))def*=to.Effects.Modify(skill==null?"pvpPhysDef":"pvpPhysSkillsDef",1);
        return Math.Max(1,def);
    }
    static readonly Dictionary<string,double[]> gaps=[];
    static double[] Rows(string key,string usual)
    {
        lock(gaps)return gaps.TryGetValue(key,out var row)?row:gaps[key]=[..Settings.Text("NPC.ini",key,usual).Split(',').Select(v=>double.Parse(v.Trim(),System.Globalization.CultureInfo.InvariantCulture))];
    }
    /// <summary>Monsters of 78 and above are hard on whoever is well below them (the ...ForLvLDifferences rows of NPC.ini).</summary>
    static double Gap(Creature from,Creature to,string row,string usual,bool resist=false)
    {
        int near=resist?3:2;
        if(to is not Npc prey||!prey.isAttackable()||prey.isRaid()||prey.isRaidMinion()||from.asPlayer() is not {} hunter)return 1;
        int gap=to.getLevel()-hunter.getLevel();
        if(gap<near||to.getLevel()<(resist?NpcConfig.MIN_NPC_LEVEL_MAGIC_PENALTY:NpcConfig.MIN_NPC_LEVEL_DMG_PENALTY))return 1;
        // As in Java the first entry is skipped for damage: two levels take the second one.
        var steps=Rows(row,usual);return steps[Math.Min(gap-near+1,steps.Length-1)];
    }
    internal static double BlowGap(Creature from,Creature to,bool critical)=>critical?Gap(from,to,"CritDmgPenaltyForLvLDifferences","0.75, 0.65, 0.6, 0.58"):Gap(from,to,"DmgPenaltyForLvLDifferences","0.7, 0.6, 0.6, 0.55");
    static double SkillGap(Creature from,Creature to)=>Gap(from,to,"SkillDmgPenaltyForLvLDifferences","0.8, 0.7, 0.65, 0.62");
    internal static double Physical(Creature from,Creature to,Skill? skill,bool critical,int shield=0)
    {
        if(shield==2)return 1;
        int side=from.Facing(to);double ss=from.Boost.Soul?2:1,def=Armour(from,to,skill,shield);
        double power=skill==null?from.getPAtk()*ss:skill.ShotBoost?(from.getPAtk()+skill.getPower())*ss:from.getPAtk()*ss+skill.getPower();
        double damage=76*power*Near(side)/def;
        if(critical)
        {
            damage*=2*from.Effects.Modify("critDmg",1)*Placed(from,side,"CriticalDamagePosition")*to.Effects.Modify("defCritDamage",1);
            damage+=from.Effects.Modify("critDmgAdd",0)*77/def+to.Effects.Modify("defCritDamageAdd",0);
        }
        damage*=Traits.Blow(from,to)*Spread(skill==null?PlayerConfig.RANDOMIZE_AUTO_ATTACK_DAMAGE:PlayerConfig.RANDOMIZE_PHYSICAL_SKILL_DAMAGE);
        if(shield>0&&PlayerConfig.ALT_GAME_SHIELD_BLOCKS)damage=Math.Max(0,damage-to.Stat("sDef"));
        if(skill!=null)damage*=from.Effects.Modify("physicalSkillPower",1);
        if(Pvp(from,to))damage*=from.Effects.Modify(skill==null?"pvpPhysDmg":"pvpPhysSkillsDmg",1);
        damage*=skill!=null?SkillGap(from,to):BlowGap(from,to,critical);
        return Math.Max(1,damage*Attribute(from,to,skill));
    }
    /// <summary>Blows fed by energy charges carry their own power; the charges they burn add a fifth each after the first.</summary>
    internal static double Energy(Creature from,Creature to,Skill skill,double power)
    {
        int shield=Shield(from,to,false);if(shield==2)return 1;
        double damage=(from.getPAtk()+power)*(from.Boost.Soul?2:1)*(1+Math.Max(0,skill.Charges-1)*.2)*77/Armour(from,to,skill,shield)*Attribute(from,to,skill)*Traits.Blow(from,to);
        return Math.Max(1,damage*(Pvp(from,to)?from.Effects.Modify("pvpPhysSkillsDmg",1):1)*SkillGap(from,to));
    }
    /// <summary>Whether a deadly blow finds its mark: dexterity and standing behind the target help.</summary>
    internal static bool BlowLands(Creature from,Creature to,Skill skill)
    {
        double side=from.Facing(to) switch{BACK=>2,SIDE=>1.5,_=>1};
        return Rnd.get(100)<from.Effects.Modify("blowRate",skill.BlowChance*GearData.Bonus("DEX",Agility(from))*side);
    }
    static int Agility(Creature c)=>(int)(c is Npc n?n.T.Dex:c.Stat("DEX"));
    static int Strength(Creature c)=>(int)(c is Npc n?n.T.Str:c.Stat("STR"));
    internal static double Blow(Creature from,Creature to,Skill skill,bool backstab)
    {
        int shield=Shield(from,to,false);if(shield==2)return 1;
        int side=from.Facing(to);double def=Armour(from,to,skill,shield);
        double power=backstab?(skill.getPower()+from.getPAtk())*(from.Boost.Soul?1.458:1):skill.getPower()+from.getPAtk()*(from.Boost.Soul?1.458:1);
        double sharp=from.Effects.Modify("critDmg",1)*((Placed(from,side,"CriticalDamagePosition")-1)/2+1)*to.Effects.Modify("defCritDamage",1);
        double damage=77*power/def*sharp*Near(side)*(Pvp(from,to)?from.Effects.Modify("pvpPhysSkillsDmg",1):1)
            +from.Effects.Modify("critDmgAdd",0)*6.1*77/def+to.Effects.Modify("defCritDamageAdd",0);
        if(!backstab)damage*=Traits.OfWeapon(from,to);
        return Math.Max(1,damage*Traits.General(from,to,skill.Trait,false)*Attribute(from,to,skill)*Spread(PlayerConfig.RANDOMIZE_PHYSICAL_SKILL_DAMAGE)*SkillGap(from,to));
    }
    /// <summary>Whether a blow, or a skill of the body with a rate of its own, strikes a weak point.</summary>
    internal static bool Critical(Creature from,Creature to,Skill? skill)
    {
        double rate=skill!=null?skill.CritRate*10*GearData.Bonus("STR",Strength(from)):from.Stat("critRate")*Placed(from,from.Facing(to),"CriticalRatePositionBonus");
        if(skill==null)rate=Math.Min(PlayerConfig.MAX_PCRIT_RATE,rate);
        rate=to.Effects.Modify("defCritRate",rate)+to.Effects.Modify("defCritRateAdd",0);
        return rate>Rnd.get(1000);
    }
    /// <summary>Whether a spell or a heal is a critical one; never more than one in five.</summary>
    internal static bool MagicCritical(Creature from)=>Math.Min(PlayerConfig.MAX_MCRIT_RATE,(int)from.Effects.Modify("mCritRate",from.BaseStat("mCritRate")/10)*10)>Rnd.get(1000);
    static bool Takes(Creature from,Creature to,Skill skill)=>skill.ActivateRate>99||
        Rnd.get(100)<100-(int)Math.Round(Math.Pow(1.3,to.getLevel()-(PlayerConfig.CALCULATE_MAGIC_SUCCESS_BY_SKILL_MAGIC_LEVEL&&skill.getMagicLevel()>0?skill.getMagicLevel():from.getLevel()))*to.Effects.Modify("magicSuccRes",1)*Gap(from,to,"SkillChancePenaltyForLvLDifferences","2.5, 3.0, 3.25, 3.5",true));
    /// <summary>The spell of a cubic: its own power counts in full and the strength of its owner not at all.</summary>
    internal static double Cubed(Creature owner,Creature to,Skill skill,int power,bool critical)=>Spell(owner,to,skill,power,critical,true);
    internal static double Magical(Creature from,Creature to,Skill skill,bool critical)=>Spell(from,to,skill,from.getMAtk(),critical);
    internal static double Spell(Creature from,Creature to,Skill skill,double might,bool critical,bool cubic=false)
    {
        bool pvp=Pvp(from,to),magic=skill.isMagic();int shield=Shield(from,to,false);
        if(shield==2)return 1;
        double def=to.getMDef()+(shield==1?to.Stat("sDef"):0);
        if(pvp)def*=to.Effects.Modify(magic?"pvpMagicalDef":"pvpPhysSkillsDef",1);
        double damage=cubic?91*(might+skill.getPower())/Math.Max(1,def):91*Math.Sqrt(Math.Max(1,might)*from.Boost.Spirit)/Math.Max(1,def)*skill.getPower();
        if(PlayerConfig.ALT_GAME_MAGICFAILURES&&!Takes(from,to,skill))
        {
            bool drain=skill.Has("HpDrain");
            if(from is Player caster)
            {
                if(Takes(from,to,skill)&&to.getLevel()-from.getLevel()<=9){caster.sendPacket(drain?M.DRAIN_WAS_ONLY_50_PERCENT_SUCCESSFUL:M.YOUR_ATTACK_HAS_FAILED);damage/=2;}
                else {caster.sendPacket(new SystemMessage(M.C1_HAS_RESISTED_YOUR_S2).addString(to.getName()).addSkillName(skill));damage=1;}
            }
            (to as Player)?.sendPacket(new SystemMessage(drain?M.YOU_RESISTED_C1_S_DRAIN:M.YOU_RESISTED_C1_S_MAGIC).addString(from.getName()));
        }
        else if(critical)damage*=(from.isPlayer()&&to.isPlayer()?2.5:3)*from.Effects.Modify("mCritPower",1);
        if(!cubic&&damage>1)damage*=Spread(PlayerConfig.RANDOMIZE_MAGICAL_SKILL_DAMAGE);
        if(pvp)damage*=from.Effects.Modify(magic?"pvpMagicalDmg":"pvpPhysSkillsDmg",1);
        return Math.Max(1,damage*Attribute(from,to,skill)*SkillGap(from,to));
    }
    /// <summary>What an attribute of the blow makes of it, against the resistance to that attribute.</summary>
    internal static double Attribute(Creature from,Creature to,Skill? skill)
    {
        int own=skill==null?-1:Array.IndexOf(elements,skill.AttributeType.ToLowerInvariant());
        var arm=(from as Player)?.P.Bag.Worn(Doll.RHAND);
        double Edge(int e)=>from.Effects.Modify(elements[e]+"Power",0)+(arm!=null&&arm.Element==e?arm.Power:0)+(from is Npc n&&n.T.Element==e?n.T.ElementPower:0);
        int at=own>=0?own:arm is {Element:>=0}?arm.Element:-1;
        if(at<0)
        {
            double best=0;
            for(int e=0;e<6;e++)if(Edge(e) is var v&&v>best){best=v;at=e;}
            // A blow without attribute is measured against no resistance at all.
            if(at<0)return 1;
        }
        double difference=(int)(Edge(at)+(own>=0?skill!.AttributeValue:0))-(int)to.Stat(elements[at]+"Res");
        double Curve(double d)=>Math.Sqrt(d*d*d/2)*.0001;
        return difference>0?Math.Min(1.025+Curve(difference),1.25):difference<0?Math.Max(.975-Curve(-difference),.75):1;
    }
    /// <summary>Whether an ordinary blow goes astray (calcHitMiss).</summary>
    internal static bool Misses(Creature from,Creature to)
    {
        if(to is Npc{T.Kind:"Block"} or Door)return false;
        double chance=(80+2*((int)from.Stat("accCombat")-Math.Min(PlayerConfig.MAX_EVASION,(int)to.Stat("rEvas"))))*10,terms=100;
        if(from.Z-to.Z>50)terms+=3;else if(from.Z-to.Z<-50)terms-=3;
        if(GameTimeTaskManager.getInstance().isNight())terms-=10;
        terms+=from.Facing(to) switch{BACK=>10,SIDE=>5,_=>0};
        return Math.Clamp(chance*terms/100,200,980)<Rnd.get(1000);
    }
    /// <summary>Whether the target slips away from a skill of the body.</summary>
    internal static bool Dodges(Creature from,Creature to,Skill skill)
    {
        if(skill.isMagic()||skill.isDebuff()||to.Effects.Modify("pSkillEvas",0)<=Rnd.get(100))return false;
        (from as Player)?.sendPacket(new SystemMessage(M.C1_DODGES_THE_ATTACK).addString(to.getName()));
        (to as Player)?.sendPacket(new SystemMessage(M.YOU_HAVE_AVOIDED_C1_S_ATTACK_2).addString(from.getName()));
        to.Effects.OnAvoided(from);
        return true;
    }
    /// <summary>A skill deals its damage, unless the target turns it back on whoever used it.</summary>
    internal static void Hurt(Creature from,Creature to,Skill skill,double amount,bool critical)
    {
        if(from==to||to.isDead()){to.reduceCurrentHp(amount,from,skill);return;}
        if(skill.isMagic())
        {
            // The mirror takes the whole spell; the one behind it stays unharmed.
            if(!skill.isStatic()&&to.Effects.Modify("vengeanceMdam",0)>Rnd.get(100)&&!from.isInvul()){Told(from,to);from.reduceCurrentHp(amount,to,skill);return;}
        }
        else if(!skill.isStatic()&&skill.getCastRange()<=COUNTER_REACH&&to.Effects.Modify("vengeancePdam",0)>Rnd.get(100))
        {
            Told(from,to);
            double back=to.getPAtk()*700.0/from.getPDef()*Traits.OfWeapon(from,to)*Traits.General(from,to,skill.Trait,false)*Attribute(from,to,skill);
            from.reduceCurrentHp(back,to,skill);if(critical)from.reduceCurrentHp(back,to,skill);
        }
        Break(to,amount);
        (from as Summon)?.Report(to,Java.Int(amount),critical);
        from.Effects.OnDamageDealt(to,amount,critical,skill);
        to.reduceCurrentHp(amount,from,skill);
    }
    static void Told(Creature from,Creature to)
    {
        (to as Player)?.sendPacket(new SystemMessage(M.YOU_COUNTERED_C1_S_ATTACK).addString(from.getName()));
        (from as Player)?.sendPacket(new SystemMessage(M.C1_IS_PERFORMING_A_COUNTERATTACK).addString(to.getName()));
    }
    /// <summary>A hard blow breaks the concentration of someone casting a spell.</summary>
    internal static void Break(Creature to,double damage)
    {
        if(to.isRaid()||to.isInvul())return;
        bool spell=PlayerConfig.ALT_GAME_CANCEL_CAST&&to.isCastingNow()&&!to.Launched&&to.Casting is {Channelled:false} cast&&cast.isMagic();
        bool draw=PlayerConfig.ALT_GAME_CANCEL_BOW&&to.StrikesUntil>GameWorld.Now&&Traits.Arm(to)=="BOW";
        if(!spell&&!draw)return;
        int calm=(int)(to is Npc n?n.T.Men:to.Stat("MEN"));
        double rate=to.Effects.Modify("cancel",15+Math.Sqrt(13*damage)-(GearData.Bonus("MEN",calm)*100-100));
        if(Rnd.get(100)>=Math.Clamp(rate,1,99))return;
        if(spell)to.abortCast();
        if(draw&&to is Player archer){archer.sendPacket(ActionFailed.STATIC_PACKET);archer.sendPacket(M.YOUR_ATTACK_HAS_FAILED);}
    }
    /// <summary>What an ordinary blow gives back to both sides once it has struck: thorns, life and mana taken.</summary>
    internal static void Aftermath(Creature from,Creature to,double damage)
    {
        bool bow=Traits.Arm(from) is "BOW" or "CROSSBOW";
        if(!bow&&!from.isInvul()&&to.Effects.Modify("reflectDam",0) is >0 and var thorns)
            from.reduceCurrentHp(Math.Min(Java.Int(thorns/100*damage),to.getMaxHp()),to,true,false,null);
        if(bow||from.isDead())return;
        if(from.Effects.Modify("absorbDam",0) is >0 and var thirst&&Java.Int(thirst/100*damage) is >0 and var blood)from.setCurrentHp(from.getCurrentHp()+blood);
        if(from.Effects.Modify("absorbDamMana",0) is >0 and var hunger&&Java.Int(hunger/100*damage) is >0 and var spirit)from.setCurrentMp(from.getCurrentMp()+spirit);
    }
    /// <summary>One ordinary blow worked out: what it takes, whether it is critical, missed or caught by the shield.</summary>
    internal static (int Damage,bool Critical,int Mark) Swing(Creature from,Creature to)
    {
        if(Misses(from,to))
        {
            (from as Player)?.sendPacket(new SystemMessage(M.C1_S_ATTACK_WENT_ASTRAY).addString(from.getName()));
            (to as Player)?.sendPacket(new SystemMessage(M.C1_HAS_EVADED_C2_S_ATTACK).addString(to.getName()).addString(from.getName()));
            return (0,false,MISSED);
        }
        bool critical=Critical(from,to,null);int shield=Shield(from,to,critical);
        double damage=Physical(from,to,null,critical,shield);
        if(PlayerConfig.CALCULATE_DISTANCE_BOW_DAMAGE&&Traits.Arm(from) is "BOW" or "CROSSBOW")damage*=from.calculateDistance3D(to)/4000+.8;
        return (Java.Int(damage),critical,(critical?32:0)|(shield>0?SHIELDED:0));
    }
    internal static void AutoAttack(Creature from,Creature to)
    {
        if(from.Effects.Has(EffectFlag.ATTACK_MUTED|EffectFlag.PASSIVE))return;
        // The blow on its way will do: a second one would only hit a corpse.
        if(from.isPlayable()&&to is Npc&&to.Coming>=to.getCurrentHp())return;
        var player=from as Player;
        if(!GeoEngine.getInstance().canSeeTarget(from,to)){if(player!=null){player.sendPacket(SystemMessageId.CANNOT_SEE_TARGET);player.Session.Halt();}return;}
        if(player!=null&&!Shots.Draw(player)){player.Session.Halt();return;}
        int interval=(int)Math.Clamp(500000.0/from.getPAtkSpd(),200,5000);
        // Counted from when it was due, or every blow of a fast fighter would lose the rest of a beat.
        long begin=player!=null&&GameWorld.Now-from.AttackEnds<=60?from.AttackEnds:GameWorld.Now;
        from.AttackEnds=begin+Math.Max(interval,player==null?0:Shots.Pause(player));
        from.Heading=from.calculateHeadingTo(to);
        from.Effects.OnAction();
        if(from.asPlayer() is {} fighter&&fighter.Beast!=to&&!fighter.isInsideZone(ZoneId.PVP))fighter.updatePvPStatus(to);
        Fakes.Strikes(from,to);
        var summon=from as Summon;var fake=from as Npc;if(fake?.T.Look==null)fake=null;
        Shots.Ready(from);
        bool soul=player!=null?Shots.Charged(player,Shots.SOUL):summon!=null&&(summon.Loaded&Shots.SOUL)!=0||fake?.SoulLit==true;
        var times=HitTimes(from,interval,from.calculateDistance2D(to));from.StrikesUntil=GameWorld.Now+Bound(times,interval);
        var hits=new (int Damage,bool Critical,int Mark)[times.Length];
        from.Boost=(soul,1);
        for(int i=0;i<hits.Length;i++){hits[i]=Swing(from,to);hits[i].Damage/=hits.Length;}
        from.Boost=(false,1);
        // A blow that goes astray leaves the shot in the weapon.
        soul&=hits.Any(b=>b.Mark!=MISSED);
        if(soul){if(player!=null)Shots.Spend(player,Shots.SOUL);else if(fake!=null)fake.SoulLit=false;else BeastShots.Spend(summon!,Shots.SOUL);Shots.ReadyAfter(from,interval);}
        from.broadcastPacket(new RawPacket(Shown(from.ObjectId,to.ObjectId,hits,!soul?0:player==null?16:Shots.Mark(player,true),(from.X,from.Y,from.Z),(to.X,to.Y,to.Z))));
        foreach(var hit in hits)to.Coming+=hit.Damage;
        foreach(var ((damage,critical,mark),after) in hits.Zip(times))ThreadPool.schedule(()=>
        {
            to.Coming-=damage;
            if(from.isDead()||!from.Present||to.isDead()||!to.Present||from.InstanceId!=to.InstanceId)return;
            if(mark==MISSED){to.Effects.OnAvoided(from);if(to is Npc missed)missed.addDamageHate(from,0,1);return;}
            from.Effects.OnDamageDealt(to,damage,critical);
            summon?.Report(to,damage,critical);
            Break(to,damage);Curses.Pierce(from,to);
            to.reduceCurrentHp(damage,from,null);
            Aftermath(from,to,damage);
            if(player!=null)Shots.Struck(player,to,critical);
        },after);
    }
    // The client plays 46 frames at 30 a second, 1.1 times faster than the server counts: a swing is over after .836 of the interval.
    // The weapon connects, or the arrow leaves, at the latest at these parts of the interval over all races (AnimNotify_AttackShot).
    const double MELEE=.5,FIRST=.42,SECOND=.55,RELEASE=.62;
    /// <summary>An arrow or bolt starts at 1500 a second and gains 3000 a second each second (NArrow and Nbolt of the client).</summary>
    internal static int Flight(double distance)=>(int)(500*(Math.Sqrt(1+4*Math.Max(0,distance)/1500)-1));
    /// <summary>What the way to the client and the change of pose take, so that the hit is seen before what comes of it.</summary>
    internal const int SEEN=120;
    /// <summary>
    /// When the hits of a swing land. Java (calculateTimeToHit) gives a part of the interval only, so the faster the fighter, the
    /// earlier a monster falls: before the arrow, and the light of the shot, has reached it. Here a hit never comes before the
    /// client shows it. Two weapons strike twice.
    /// </summary>
    internal static int[] HitTimes(Creature from,int interval,double distance)
    {
        int At(double java,double shown,int way=0)=>(int)Math.Max(interval*java,interval*shown+way+SEEN);
        switch(Traits.Arm(from))
        {
            case "BOW" or "CROSSBOW":return [At(.95,RELEASE,Flight(distance))];
            case "DUAL" or "DUALFIST" or "DUALDAGGER":int first=At(.2726,FIRST);return [first,Math.Max(first+50,At(.6,SECOND))];
        }
        var held=(from is Player p?p.P.Bag.Worn(Doll.RHAND)?.T:from is Npc n&&n.getRightHandItem()>0?ItemData.getInstance().getTemplate(n.getRightHandItem()):null);
        return [At(held?.getBodyPart()==Part.LR_HAND?.735:.644,MELEE)];
    }
    /// <summary>How long the swing binds the fighter. An arrow on its way no longer does.</summary>
    internal static int Bound(int[] times,int interval)=>Math.Min(times[^1],(int)(interval*.95));
    /// <summary>The attack packet. The light of a shot belongs to every hit that does not miss.</summary>
    internal static byte[] Shown(int from,int to,(int Damage,bool Critical,int Mark)[] hits,int shot,(int X,int Y,int Z) at,(int X,int Y,int Z) there)
    {
        byte Flags(int mark)=>(byte)(mark==MISSED?mark:mark|shot);
        return Packet(51,[from,to,hits[0].Damage,Flags(hits[0].Mark),at.X,at.Y,at.Z,(short)(hits.Length-1),..hits.Skip(1).SelectMany(b=>new object[]{to,b.Damage,Flags(b.Mark)}),there.X,there.Y,there.Z]);
    }
}
/// <summary>The highest values the settings allow. The staff may run and strike faster (Java PlayerStat).</summary>
internal static class StatCaps
{
    internal static double Of(string stat,double value,bool player,bool staff)=>stat switch
    {
        "runSpd" or "walkSpd" when player&&!staff=>Math.Min(value,PlayerConfig.MAX_RUN_SPEED),
        "pAtkSpd" when player&&!staff=>Math.Min(value,PlayerConfig.MAX_PATK_SPEED),
        "mAtkSpd"=>Math.Min(value,PlayerConfig.MAX_MATK_SPEED),
        "rEvas"=>Math.Min(value,PlayerConfig.MAX_EVASION),
        "critRate"=>Math.Min(value,PlayerConfig.MAX_PCRIT_RATE),
        _=>value
    };
}
