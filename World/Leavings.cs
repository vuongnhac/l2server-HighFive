namespace HighFiveWorld;

/// <summary>What a slain unit leaves behind (NpcTemplate.calculateDrops): rates, the level gap and the limit of chance drops.</summary>
internal static class Leavings
{
    const int ADENA=57;
    /// <summary>Raid, level of the victim, and who gets it. The killer is null for a character outside the shared world.</summary>
    internal readonly record struct Kill(bool Raid,int Level,Player? Killer,int KillerLevel,bool Seeded=false,bool Champion=false);
    static bool Herb(int item)=>ItemData.getInstance().getTemplate(item)?.hasExImmediateEffect()==true;
    /// <summary>Chance in percent that a killer above the victim gets anything from one entry.</summary>
    internal static double Gap(int difference,int most,int least,double chance)=>difference<=-most?chance:difference>=-least?100:chance+(difference+most)*(100-chance)/(most-least);
    static bool Withheld(Kill k,int item)
    {
        int apart=k.Level-k.KillerLevel;
        return Rnd.nextDouble()*100>(item==ADENA?Gap(apart,RatesConfig.DROP_ADENA_MAX_LEVEL_DIFFERENCE,RatesConfig.DROP_ADENA_MIN_LEVEL_DIFFERENCE,RatesConfig.DROP_ADENA_MIN_LEVEL_GAP_CHANCE)
            :Gap(apart,RatesConfig.DROP_ITEM_MAX_LEVEL_DIFFERENCE,RatesConfig.DROP_ITEM_MIN_LEVEL_DIFFERENCE,RatesConfig.DROP_ITEM_MIN_LEVEL_GAP_CHANCE));
    }
    static double Skill(Kill k,string stat)=>k.Killer==null?1:1+k.Killer.Effects.Modify(stat,0)/100;
    static double ChanceRate(Kill k,int item)
    {
        double rate=RatesConfig.RATE_DROP_CHANCE_BY_ID.TryGetValue(item,out var own)?item==ADENA?Math.Min(100,own*(k.Champion?ChampionMonstersConfig.CHAMPION_ADENAS_REWARDS_CHANCE:1)):own
            :Herb(item)?RatesConfig.RATE_HERB_DROP_CHANCE_MULTIPLIER:k.Raid?RatesConfig.RATE_RAID_DROP_CHANCE_MULTIPLIER:RatesConfig.RATE_DEATH_DROP_CHANCE_MULTIPLIER*(k.Champion?ChampionMonstersConfig.CHAMPION_REWARDS_CHANCE:1);
        return rate*Premium.Drop(k.Killer,item,!k.Raid&&!Herb(item),false)*Skill(k,"bonusDropRate");
    }
    static double AmountRate(Kill k,int item)
    {
        double rate=RatesConfig.RATE_DROP_AMOUNT_BY_ID.TryGetValue(item,out var own)?own*(k.Champion&&item==ADENA?ChampionMonstersConfig.CHAMPION_ADENAS_REWARDS_AMOUNT:1)
            :Herb(item)?RatesConfig.RATE_HERB_DROP_AMOUNT_MULTIPLIER:k.Raid?RatesConfig.RATE_RAID_DROP_AMOUNT_MULTIPLIER:RatesConfig.RATE_DEATH_DROP_AMOUNT_MULTIPLIER*(k.Champion?ChampionMonstersConfig.CHAMPION_REWARDS_AMOUNT:1);
        rate*=Premium.Drop(k.Killer,item,!k.Raid&&!Herb(item),true)*Skill(k,"bonusDropAmount");
        return item==ADENA?rate*Skill(k,"bonusDropAdena"):rate;
    }
    /// <summary>What the settings and the character's skills make of a chance and an amount, for the page that lists the drops.</summary>
    internal static (double Chance,double Amount) Rates(Player p,bool raid,int item,bool spoil)
    {
        var k=new Kill(raid,0,p,0);
        return spoil?(RatesConfig.RATE_SPOIL_DROP_CHANCE_MULTIPLIER*Premium.Spoil(p,false)*Skill(k,"bonusSpoilRate"),RatesConfig.RATE_SPOIL_DROP_AMOUNT_MULTIPLIER*Premium.Spoil(p,true)):(ChanceRate(k,item),AmountRate(k,item));
    }
    static (int Id,long Count) Portion(Kill k,global::Loot of)
    {
        return (of.Id,(long)(Rnd.get((int)of.Min,(int)of.Max)*AmountRate(k,of.Id)));
    }
    /// <summary>
    /// Counts the drops that were a matter of luck. Once there are as many as allowed, the earliest makes room for the next one,
    /// and comes back when no other took its place. Certain drops do not count.
    /// </summary>
    sealed class Luck(bool raid)
    {
        int left=raid?RatesConfig.DROP_MAX_OCCURRENCES_RAIDBOSS:RatesConfig.DROP_MAX_OCCURRENCES_NORMAL;
        readonly List<object> chosen=[],lucky=[];object? aside;
        internal bool None=>left<=0;
        internal void Room(double chance,bool plain)
        {
            if(left!=0||chance>=100||chosen.Count==0)return;
            if(plain&&lucky.Count>0){aside=lucky[0];lucky.RemoveAt(0);chosen.Remove(aside);}
            left=1;
        }
        internal void Add((int,long) drop,double chance,bool plain)
        {
            object kept=drop;
            if(chance<100){left--;if(plain)lucky.Add(kept);}
            chosen.Add(kept);
        }
        internal IEnumerable<(int Id,long Count)> End(){if(left>0&&aside!=null)chosen.Add(aside);return chosen.Select(c=>((int,long))c);}
    }
    static double OwnRate(int item)=>RatesConfig.RATE_DROP_CHANCE_BY_ID.GetValueOrDefault(item,1);
    internal static List<(int Id,long Count)> Drops(Species of,Kill k)
    {
        var all=new List<(int Id,long Count)>();
        var luck=new Luck(k.Raid);
        if(!luck.None)
        {
            // A group above 100 % is several rolls of the same group, the last with the rest.
            foreach(var group in of.Drops.Where(g=>!g.Loose))
                for(double chance=group.Chance;chance>0;chance-=100)One(luck,group.Options,Math.Min(chance,100),k);
            all.AddRange(luck.End());
        }
        luck=new Luck(k.Raid);
        if(!luck.None)
        {
            var loose=of.Drops.Where(g=>g.Loose).SelectMany(g=>g.Options);
            if(RatesConfig.BOSS_DROP_ENABLED&&of.Kind=="RaidBoss"&&of.Level>=RatesConfig.BOSS_DROP_MIN_LEVEL&&of.Level<=RatesConfig.BOSS_DROP_MAX_LEVEL)loose=loose.Concat(RatesConfig.BossDrops);
            foreach(var item in loose)
            {
                luck.Room(item.Probability,true);
                if(Withheld(k,item.Id)||Rnd.nextDouble()*100>=item.Probability*ChanceRate(k,item.Id))continue;
                luck.Add(Portion(k,item),item.Probability*OwnRate(item.Id),true);
            }
            all.AddRange(luck.End());
        }
        if(k.Champion&&Rnd.get(100)<(k.Level<k.KillerLevel?ChampionMonstersConfig.CHAMPION_REWARD_LOWER_LEVEL_ITEM_CHANCE:ChampionMonstersConfig.CHAMPION_REWARD_HIGHER_LEVEL_ITEM_CHANCE))
            all.AddRange(ChampionMonstersConfig.CHAMPION_REWARD_ITEMS.Select(r=>(r.Key,(long)r.Value)));
        // Ordinary seeds leave only adena and seal stones.
        if(k.Seeded)all.RemoveAll(d=>d.Id is not(ADENA or >=6360 and <=6362));
        return all.FindAll(d=>d.Count>0);
    }
    static void One(Luck luck,global::Loot[] options,double group,Kill k)
    {
        double total=0;
        foreach(var item in options)
        {
            double rate=ChanceRate(k,item.Id);bool plain=rate==1;
            // Only without rates do the chances of a group add up to a hundred.
            total=plain?total+item.Probability:item.Probability;
            double chance=total*group/100*rate;
            luck.Room(chance,plain);
            if(Withheld(k,item.Id)||Rnd.nextDouble()*100>=chance)continue;
            luck.Add(Portion(k,item),chance*OwnRate(item.Id),plain);
            if(plain)return;
        }
    }
    /// <summary>What a spoiled monster leaves for the one who searches it, null when there is nothing.</summary>
    internal static (int Id,long Count)[]? Spoil(Species of,Kill k)
    {
        var luck=new Luck(k.Raid);
        if(luck.None)return null;
        double rate=RatesConfig.RATE_SPOIL_DROP_CHANCE_MULTIPLIER*Premium.Spoil(k.Killer,false)*Skill(k,"bonusSpoilRate");
        foreach(var item in of.Spoils)
        {
            luck.Room(item.Probability,true);
            if(Withheld(k,item.Id)||Rnd.nextDouble()*100>=item.Probability*rate)continue;
            luck.Add((item.Id,(long)(Rnd.get((int)item.Min,(int)item.Max)*RatesConfig.RATE_SPOIL_DROP_AMOUNT_MULTIPLIER*Premium.Spoil(k.Killer,true))),item.Probability*OwnRate(item.Id),true);
        }
        var all=luck.End().Where(d=>d.Count>0).ToArray();
        return all.Length>0?all:null;
    }
}
/// <summary>How the configuration changes what quests give.</summary>
internal static class QuestRates
{
    /// <summary>What a privileged account makes of the experience of a quest.</summary>
    internal static (long Xp,int Sp) Privileged(Player p,long xp,int sp)=>Premium.Has(p)?((long)(xp*PremiumSystemConfig.PREMIUM_RATE_QUEST_XP),(int)(sp*PremiumSystemConfig.PREMIUM_RATE_QUEST_SP)):(xp,sp);
    internal static long Given(int item,long count)=>count>0&&RatesConfig.QUEST_ITEM_DROP_AMOUNT_MULTIPLIER!=1&&ItemData.getInstance().getTemplate(item)?.IsQuestItem==true?(long)(count*RatesConfig.QUEST_ITEM_DROP_AMOUNT_MULTIPLIER):count;
    internal static long Reward(int item,long count)
    {
        if(count<=0)return 0;
        double rate=item==57?RatesConfig.RATE_QUEST_REWARD_ADENA:!RatesConfig.RATE_QUEST_REWARD_USE_MULTIPLIERS?RatesConfig.RATE_QUEST_REWARD
            :ItemData.getInstance().getTemplate(item) is not {} t||t.isWeapon()||t.isArmor()?1:t.EtcType switch
        {
            "POTION"=>RatesConfig.RATE_QUEST_REWARD_POTION,"SCRL_ENCHANT_WP" or "SCRL_ENCHANT_AM" or "SCROLL"=>RatesConfig.RATE_QUEST_REWARD_SCROLL,
            "RECIPE"=>RatesConfig.RATE_QUEST_REWARD_RECIPE,"MATERIAL"=>RatesConfig.RATE_QUEST_REWARD_MATERIAL,_=>RatesConfig.RATE_QUEST_REWARD
        };
        return rate==1?count:(long)(count*rate);
    }
}
