using HighFiveQuests;
namespace HighFiveWorld;

/// <summary>Shares experience and drops among everyone who hurt a unit, following Attackable.calculateRewards.</summary>
internal static class Rewards
{
    /// <summary>A pet and the penance of a chaotic character take their part of experience won in battle.</summary>
    static void Earn(Player p,double xp,double sp){var (left,skill)=Divide(p,xp,sp);p.addExpAndSp(left,skill);}
    internal static (long Xp,long Sp) Divide(Player p,double xp,double sp)
    {
        double luck=Esteem.Rate(p);xp*=luck;sp*=luck;
        if(p.Beast is not {} s)return (DragonPet.Award(p.Q,Penitent.Award(p.Q,(long)Math.Round(xp))),(long)Math.Round(sp));
        if(s is Servitor servitor)return ((long)Math.Round(xp*servitor.XpRate),(long)Math.Round(sp));
        if(s is not Pet pet||pet.isDead()||pet.InstanceId!=p.InstanceId||pet.calculateDistance2D(p)>PlayerConfig.ALT_PARTY_RANGE)return ((long)Math.Round(xp),(long)Math.Round(sp));
        long hisXp=(long)Math.Round(xp*pet.Share),hisSp=(long)Math.Round(sp*pet.Share);
        pet.Earn(hisXp,hisSp);
        return ((long)Math.Round(xp)-hisXp,(long)Math.Round(sp)-hisSp);
    }
    static readonly double[] PartyBonus=[1.0,1.10,1.20,1.30,1.40,1.50,2.0,2.10,2.20];
    /// <summary>Party members further below the strongest member get nothing.</summary>
    const int PARTY_LEVEL_GAP=20;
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
        if(damage.Count==0)return;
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
        foreach(var side in sides)
        {
            long dealt=side.Sum(d=>d.Value);
            if(side.Key is Player solo)
            {
                if(solo.isDead())continue;
                double share=(double)dealt/total,scale=LevelScale(solo.getLevel(),npc.getLevel());
                double xp=npc.T.Xp*share*scale,sp=npc.T.Sp*share*scale;
                if(solo==best)xp*=1+extra;
                if(xp>0||sp>0)Earn(solo,xp,sp);
                continue;
            }
            var members=(side.Key is CommandChannel channel?channel.getMembers():((Party)side.Key).getMembers()).Where(m=>!m.isDead()&&Near(npc,m)).ToList();
            if(members.Count==0)continue;
            int top=members.Max(m=>m.getLevel());
            var level=LevelScale(top,npc.getLevel());
            double partyShare=(double)dealt/total;
            double partyXp=npc.T.Xp*partyShare*level,partySp=npc.T.Sp*partyShare*level;
            if(side.Any(d=>d.Key==best))partyXp*=1+extra;
            var valid=members.Where(m=>top-m.getLevel()<=PARTY_LEVEL_GAP).ToList();
            double bonus=PartyBonus[Math.Min(valid.Count,PartyBonus.Length)-1],weight=valid.Sum(m=>(double)m.getLevel()*m.getLevel());
            foreach(var m in valid)
            {
                double part=(double)m.getLevel()*m.getLevel()/weight*bonus;
                Earn(m,partyXp*part,partySp*part);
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
        return new(npc,item,amount,to,npc.isRaid());
    }
    internal static void Roll(Npc npc,Player? to)=>Roll(npc,Table(npc.T,npc.Unlocked),to);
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
    /// <summary>What a spoiled monster leaves for the one who searches it, null when there is nothing.</summary>
    internal static (int Id,long Count)[]? Spoil(Species of)
    {
        var all=of.Spoils.Where(l=>Rnd.nextDouble()*100<l.Probability).Select(l=>(l.Id,(long)Rnd.get(l.Min,l.Max))).Where(l=>l.Item2>0).ToArray();
        return all.Length>0?all:null;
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
    internal static void Hand(Player p,int id,long count,WorldObject from){if(!PartyLoot.Share(p,id,count,null,from))p.addItem(ItemProcessType.LOOT,id,count,from,true);}
    internal static void Roll(Npc npc,Species table,Player? to)
    {
        if(to==null)return;
        foreach(var group in table.Drops)
        {
            if(Rnd.nextDouble()*100>=group.Chance)continue;
            double at=Rnd.nextDouble()*100;
            foreach(var option in group.Options)
            {
                if(at>=option.Probability){at-=option.Probability;continue;}
                long count=Rnd.get((int)option.Min,(int)option.Max);
                Drop(npc,to,option.Id,count);
                if(npc.isRaid())
                    npc.broadcastPacket(new SystemMessage(SystemMessageId.C1_DIED_AND_DROPPED_S3_S2).addNpcName(npc).addItemName(option.Id).addLong(count));
                break;
            }
        }
    }
}
