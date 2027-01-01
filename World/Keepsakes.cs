using System.Text.Json.Serialization;
using HighFiveQuests;
namespace HighFiveQuests
{
    /// <summary>What a class of a character had at work when it left the world: buffs, and skills that were not ready again.</summary>
    internal sealed class Keepsake
    {
        public List<HighFiveWorld.KeptBuff> Buffs {get;set;}=[];
        /// <summary>Skill to the time it is ready again (unix ms). It passes while the character is away.</summary>
        public Dictionary<int,long> Rests {get;set;}=[];
        [JsonIgnore] public bool Empty=>Buffs.Count==0&&Rests.Count==0;
    }
    internal sealed partial class Progress
    {
        /// <summary>By class: 0 is the main class.</summary>
        public Dictionary<int,Keepsake> Keepsakes {get;set;}=[];
        /// <summary>Items, and groups of items under negative numbers, to the time they can be used again (unix ms).</summary>
        public Dictionary<int,long> ItemRests {get;set;}=[];
    }
}
namespace HighFiveWorld
{
    /// <summary>Buffs and reuse times that outlast a stay in the world (Player.storeEffect, restoreEffects).</summary>
    internal static class Keepsakes
    {
        /// <summary>Shorter waits are not worth keeping.</summary>
        const int LEAST=10;
        static long Unix(long tick)=>GameWorld.Millis+tick-GameWorld.Now;
        internal static void Store(Player p,bool buffs=true)
        {
            if(PlayerConfig.STORE_RECIPE_SHOPLIST)p.P.Workshop=new(p.Shelf.Crafts);
            if(!PlayerConfig.STORE_SKILL_COOLTIME)return;
            var kept=new Keepsake{Rests=p.Waits().ToDictionary(w=>w.Id,w=>Unix(w.Until))};
            if(buffs)
                foreach(var b in p.Effects.Active)
                {
                    var s=b.getSkill();
                    if(b.OnSelf||s.HasAbnormalType&&s.getAbnormalType()==AbnormalType.LIFE_FORCE_OTHERS||s.isToggle()&&!PlayerConfig.ALT_STORE_TOGGLES||s.Dance&&!PlayerConfig.ALT_STORE_DANCES)continue;
                    bool endless=b.Until==long.MaxValue;if(!endless&&b.getTime()<=0)continue;
                    kept.Buffs.Add(new(s.getId(),s.Rank,endless?-1:b.getTime()));
                }
            if(kept.Empty)p.P.Keepsakes.Remove(p.P.ClassIndex);else p.P.Keepsakes[p.P.ClassIndex]=kept;
            p.P.ItemRests=p.Desk.Waits().ToDictionary(w=>w.Id,w=>Unix(w.Until));
        }
        internal static void Restore(Player p)
        {
            if(PlayerConfig.STORE_RECIPE_SHOPLIST)foreach(var (id,price) in p.P.Workshop)if(p.P.Recipes.Contains(id))p.Shelf.Crafts.TryAdd(id,price);
            if(!PlayerConfig.STORE_SKILL_COOLTIME)return;
            long now=GameWorld.Millis;
            foreach(var (id,until) in p.P.ItemRests)if(until-now>LEAST)p.Desk.Wait(id,GameWorld.Now+until-now);
            p.P.ItemRests.Clear();
            if(!p.P.Keepsakes.Remove(p.P.ClassIndex,out var kept))return;
            p.Waking=true;
            foreach(var (id,until) in kept.Rests)if(until-now>LEAST)p.Wait(id,GameWorld.Now+until-now);
            if(!p.isDead())
                foreach(var b in kept.Buffs)
                    if(SkillData.getInstance().getSkill(b.Id,b.Rank) is {} s)
                    {
                        p.Effects.Add(new(p,p,s,b.Seconds<0?long.MaxValue:GameWorld.Now+b.Seconds*1000L));
                        if(s.Effects.FirstOrDefault(e=>e.Name=="Transformation") is {} form)p.transform(form.Int("id"),b.Seconds);
                    }
            p.Waking=false;
            if(p.Resting().Any())p.Post(p.CoolTime());
        }
        /// <summary>A character takes up another class. Its waits go with the old one, except those of heroes and nobles, which belong to the character.</summary>
        internal static void Switch(Player p,Action change)
        {
            Store(p,PlayerConfig.SUBCLASS_STORE_SKILL_COOLTIME);
            var own=p.Waits().Where(w=>SkillTreeData.CharacterWide(w.Id)).ToArray();
            p.abortCast();p.Effects.stopAllEffects();p.getCubicList().stopAll();p.Rested();
            change();
            Restore(p);foreach(var (id,until) in own)p.Wait(id,until);
            p.Post(p.CoolTime());
        }
    }
}
