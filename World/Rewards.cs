using HighFiveQuests;
namespace HighFiveWorld;

/// <summary>Shares experience and drops among everyone who hurt a unit, following Attackable.calculateRewards.</summary>
internal static class Rewards
{
    /// <summary>A pet and the penance of a chaotic character take their part of experience won in battle.</summary>
    static void Earn(Player p,double xp,double sp,bool bonuses){xp*=Premium.Xp(p);sp*=Premium.Sp(p);var (left,skill)=Divide(p,xp,sp,bonuses);p.addExpAndSp(left,skill);}
    internal static (long Xp,long Sp) Divide(Player p,double xp,double sp,bool bonuses=true)
    {
        if(bonuses){xp*=p.ExpBonus;sp*=p.SpBonus;}
        if(p.Beast is not Pet pet||pet.InstanceId!=p.InstanceId||pet.calculateDistance3D(p)>=PlayerConfig.ALT_PARTY_RANGE)
            return (DragonPet.Award(p.Q,Penitent.Award(p.Q,(long)Math.Round(xp))),(long)Math.Round(sp));
        if(!pet.isDead())pet.Earn((long)Math.Round(xp*pet.Share),(long)Math.Round(sp*pet.Share));
        double own=1-Math.Min(1,Math.Max(0,pet.Share));
        return ((long)Math.Round(xp*own),(long)Math.Round(sp*own));
    }
    /// <summary>What a servitor leaves its owner of the experience.</summary>
    static double Toll(Player p)=>p.Beast is Servitor s?s.XpRate:1;
    static readonly double[] PartyBonus=[1.0,1.30,1.39,1.50,1.54,1.58,1.63,1.67];
    internal static double Together(int members)=>members<2?1:PartyBonus[Math.Min(members,PartyBonus.Length)-1];
    /// <summary>Who of a group gets a part, by the rule of the configuration.</summary>
    static List<Player> Valid(List<Player> members,int top)
    {
        double sum=members.Sum(m=>(double)m.getLevel()*m.getLevel());
        double Square(Player m)=>(double)m.getLevel()*m.getLevel();
        return PlayerConfig.PARTY_XP_CUTOFF_METHOD switch
        {
            "LEVEL"=>members.FindAll(m=>top-m.getLevel()<=PlayerConfig.PARTY_XP_CUTOFF_LEVEL),
            "PERCENTAGE"=>members.FindAll(m=>Square(m)*100>=sum*PlayerConfig.PARTY_XP_CUTOFF_PERCENT),
            "AUTO"=>members.Count<2?members:members.FindAll(m=>Square(m)>=Math.Floor(sum/(members.Count*members.Count))),
            _=>members
        };
    }
    static double Cutoff(int behind)
    {
        if(PlayerConfig.PARTY_XP_CUTOFF_METHOD!="HIGHFIVE")return 1;
        var gaps=PlayerConfig.PARTY_XP_CUTOFF_GAPS;
        for(int i=0;2*i+1<gaps.Length&&i<PlayerConfig.PARTY_XP_CUTOFF_GAP_PERCENTS.Length;i++)
            if(behind>=gaps[2*i]&&behind<=gaps[2*i+1])return PlayerConfig.PARTY_XP_CUTOFF_GAP_PERCENTS[i]/100.0;
        return 0;
    }
    /// <summary>Experience and skill points of a kill by a character or group of a level that did a part of the damage.</summary>
    internal static (double Xp,double Sp) Worth(Species of,int level,double part)
    {
        int diff=level-of.Level;
        if(Math.Abs(diff)>=RatesConfig.MONSTER_EXP_MAX_LEVEL_DIFFERENCE)return (0,0);
        double scale=LevelScale(level,of.Level)*part;
        return (Math.Max(0,(long)(of.Xp*RatesConfig.RATE_XP))*scale,Math.Max(0,(int)(of.Sp*RatesConfig.RATE_SP))*scale);
    }
    /// <summary>Points of vitality a kill costs, as a negative number.</summary>
    internal static double Effort(Species of,double damage,double life)
    {
        double xp=(long)(of.Xp*RatesConfig.RATE_XP);
        return damage<=0||xp<=0||of.Level<=0||of.Hp<=0?0:-Math.Min(damage,life)*100*xp/(of.Hp*9.0*of.Level*of.Level);
    }
    static bool Tiring(Species of)=>of.Kind!="RaidBoss"||PlayerConfig.RAIDBOSS_USE_VITALITY;
    /// <summary>A creature that only its own character could fight.</summary>
    internal static long Alone(Player p,Species of,double part=1)
    {
        var (xp,sp)=Worth(of,p.getLevel(),part);bool tiring=Tiring(of);
        var (left,skill)=Divide(p,xp*Toll(p)*Premium.Xp(p),sp*Premium.Sp(p),tiring);p.Learn(left,skill);if(xp>0&&tiring)CafePoints.Hunted(p,xp);
        if(xp>0&&tiring)p.updateVitalityPoints(Effort(of,of.Hp,of.Hp)*part,true,false);
        return left;
    }
    internal static void Distribute(Npc npc,Creature killer)
    {
        var damage=new Dictionary<Player,long>();
        long total=0;
        foreach(var info in npc.Hate.Values.ToArray())
        {
            if(info.Damage<=1||info.getAttacker().asPlayer() is not {Present:true} p||!Near(npc,p))continue;
            damage[p]=damage.GetValueOrDefault(p)+info.Damage;total+=info.Damage;
        }
        if(killer.asPlayer() is {} last&&damage.Count==0&&Near(npc,last)){damage[last]=1;total=1;}
        if(damage.Count==0){if(killer is Npc{T.Look:not null} by)Fakes.Reap(npc,by);return;}
        var best=damage.MaxBy(d=>d.Value).Key;
        var sides=damage.GroupBy(d=>Side(d.Key)).ToArray();
        // Loot goes to the leader of the group that did most when it did more than any single player.
        var strongest=sides.Where(g=>g.Key is Party or CommandChannel).Select(g=>(Side:g.Key,Damage:g.Sum(d=>d.Value))).OrderByDescending(g=>g.Damage).FirstOrDefault();
        var winner=best;
        if(strongest.Side!=null&&strongest.Damage>damage[best])
        {
            var leader=strongest.Side is CommandChannel c?c.getLeader():((Party)strongest.Side).getLeader();
            if(leader!=null&&Near(npc,leader))winner=leader;
        }
        double extra=npc.Overhit>0&&npc.getMostDamager()==best?Math.Min(25,npc.Overhit*100/npc.getMaxHp())/100:0;
        bool tiring=Tiring(npc.T)&&(!npc.Champion||ChampionMonstersConfig.CHAMPION_ENABLE_VITALITY);double feat=npc.T.Look!=null?0:npc.Champion?ChampionMonstersConfig.CHAMPION_REWARDS_EXP_SP:1;
        foreach(var side in sides)
        {
            long dealt=side.Sum(d=>d.Value);double part=(double)dealt/total;
            if(side.Key is Player solo)
            {
                if(solo.isDead())continue;
                var (xp,sp)=Worth(npc.T,solo.getLevel(),part);
                xp*=feat;sp*=feat;double won=xp;xp*=Toll(solo);if(solo==best)xp*=1+extra;
                if(xp>0||sp>0)Earn(solo,xp,sp,tiring);
                if(xp>0&&tiring){solo.updateVitalityPoints(Effort(npc.T,dealt,npc.getMaxHp()),true,false);CafePoints.Hunted(solo,won);}
                continue;
            }
            var members=(side.Key is CommandChannel channel?channel.getMembers():((Party)side.Key).getMembers()).Where(m=>!m.isDead()&&Near(npc,m)).ToList();
            if(members.Count==0)continue;
            int top=members.Max(m=>m.getLevel());
            var (partyXp,partySp)=Worth(npc.T,top,part);
            // The server takes the part of the damage twice when others helped.
            partyXp*=part*feat;partySp*=part*feat;
            if(side.Any(d=>d.Key==best))partyXp*=1+extra;
            var valid=Valid(members,top);
            if(valid.Count==0)continue;
            bool several=valid.Count>1;double bonus=Together(valid.Count),weight=valid.Sum(m=>(double)m.getLevel()*m.getLevel());
            double tired=Effort(npc.T,dealt,npc.getMaxHp())*RatesConfig.RATE_PARTY_XP/valid.Count;
            foreach(var m in valid)
            {
                double share=(double)m.getLevel()*m.getLevel()/weight*bonus*Toll(m)*Cutoff(top-m.getLevel());
                double xp=partyXp*share*(several?RatesConfig.RATE_PARTY_XP:1),sp=partySp*share*(several?RatesConfig.RATE_PARTY_SP:1);
                if(xp>0||sp>0)Earn(m,xp,sp,tiring);
                if(xp>0){m.updateVitalityPoints(tired,true,false);CafePoints.Hunted(m,xp);}
            }
        }
        Roll(npc,winner);
    }
    static object Side(Player p)=>p.getParty() is not {} party?p:party.getCommandChannel() is {} channel?channel:party;
    static bool Near(Npc n,Player p)=>p.InstanceId==n.InstanceId&&n.calculateDistance3D(p)<=PlayerConfig.ALT_PARTY_RANGE;
    static double LevelScale(int player,int npc)
    {
        int diff=player-npc,free=player>=78?4:5;
        double scale=diff>free?Math.Pow(5.0/6,diff-free):1;
        if(player>84&&diff<=-3)scale*=diff switch{-3=>.97,-4=>.67,-5=>.42,-6=>.25,-7=>.15,-8=>.09,-9=>.05,_=>.03};
        return scale;
    }
    internal static DroppedItem? Drop(Npc npc,Player? to,int item,long amount)
    {
        if(amount<=0||ItemData.getInstance().getTemplate(item)==null)return null;
        var finders=npc.isRaid()&&!PlayerConfig.AUTO_LOOT_RAIDS?npc.Finders:null;
        // Things that do not stack fall one by one.
        if(amount>1&&GeneralConfig.MULTIPLE_ITEM_DROP&&!ItemStack.Stackable(item))for(;amount>1;amount--)_=new DroppedItem(npc,item,1,to,npc.isRaid(),finders);
        return new(npc,item,amount,to,npc.isRaid(),finders);
    }
    internal static void Roll(Npc npc,Player? to){if(npc.T.Kind!="FestivalMonster"||Festival.Bled(npc,to))Roll(npc,Table(npc.T,npc.Unlocked),to);}
    /// <summary>A treasure chest that was broken open instead of unlocked holds poorer things.</summary>
    internal static Species Table(Species chest,bool unlocked)
    {
        if(chest.Kind!="Chest"||unlocked)return chest;
        int other=chest.Id switch
        {
            >=18265 and <=18286=>chest.Id+3536,18287 or 18288=>21671,18289 or 18290=>21694,18291 or 18292=>21717,18293 or 18294=>21740,18295 or 18296=>21763,18297 or 18298=>21786,_=>chest.Id
        };
        return Zone.Types.GetValueOrDefault(other)??chest;
    }
    /// <summary>Whether a player may search a corpse: who spoiled it may, and the party.</summary>
    internal static bool Spoiled(Player p,Npc corpse,bool tell)
    {
        if(corpse.Spoiler==p.ObjectId||p.Q.Group is {} group&&group.Members.Any(m=>m.getObjectId()==corpse.Spoiler))return true;
        if(tell)p.sendPacket(SystemMessageId.THERE_ARE_NO_PRIORITY_RIGHTS_ON_A_SWEEPER);
        return false;
    }
    internal static bool Room(Player p,(int Id,long Count)[] loot,bool tell)
    {
        var bag=p.getInventory();
        SystemMessageId? why=!bag.validateCapacity((int)loot.Sum(l=>!ItemStack.Stackable(l.Id)?l.Count:p.P.Bag.GetValueOrDefault(l.Id)==0?1:0))?SystemMessageId.YOUR_INVENTORY_IS_FULL
            :!bag.validateWeight(loot.Sum(l=>(ItemData.getInstance().getTemplate(l.Id)?.getWeight()??0)*l.Count))?SystemMessageId.YOU_HAVE_EXCEEDED_THE_WEIGHT_LIMIT:null;
        if(why is {} said&&tell)p.sendPacket(said);
        return why==null;
    }
    /// <summary>Whether the settings bring loot straight to the bag. What flying creatures leave always goes there, nobody could reach it.</summary>
    internal static bool Fetched(Npc npc,int item)
    {
        bool herb=ItemData.getInstance().getTemplate(item)?.hasExImmediateEffect()==true;
        return PlayerConfig.AUTO_LOOT_ITEM_IDS.Contains(item)||npc.T.Flying||(herb?PlayerConfig.AUTO_LOOT_HERBS:npc.isRaid()?PlayerConfig.AUTO_LOOT_RAIDS:PlayerConfig.AUTO_LOOT);
    }
    internal static void Hand(Player p,int id,long count,WorldObject from)
    {
        if(ItemData.getInstance().getTemplate(id) is {} t&&t.hasExImmediateEffect()){foreach(var holder in t.Skills)holder.getSkill().applyEffects(p,p);return;}
        if(!PartyLoot.Share(p,id,count,null,from))p.addItem(ItemProcessType.LOOT,id,count,from,true);
    }
    internal static Leavings.Kill Of(Npc npc,Player? to)=>new(npc.isRaid(),npc.getLevel(),to,to?.getLevel()??npc.getLevel(),npc.Sown&&npc.Seed?.isAlternative()==false,npc.Champion);
    internal static void Roll(Npc npc,Species table,Player? to)
    {
        if(to==null)return;
        Curses.Fallen(npc,to);
        foreach(var (item,count) in Leavings.Drops(table,Of(npc,to)))
        {
            if(Fetched(npc,item))Hand(to,item,count,npc);else Drop(npc,to,item,count);
            if(npc.isRaid())npc.broadcastPacket(new SystemMessage(SystemMessageId.C1_DIED_AND_DROPPED_S3_S2).addNpcName(npc).addItemName(item).addLong(count));
        }
        if(npc.T.Look!=null)return;
        foreach(var (item,count) in RunningEvents.Drops(npc.T,to))if(npc.T.Flying||PlayerConfig.AUTO_LOOT||PlayerConfig.AUTO_LOOT_ITEM_IDS.Contains(item))Hand(to,item,count,npc);else Drop(npc,to,item,count);
    }
}
