using System.Globalization;
using System.Xml.Linq;
using HighFiveQuests;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>One step of an enchantment route: its price and its odds by character level.</summary>
internal sealed record EnchantStep(int Adena,int Sp,int[] Chances)
{
    internal int Chance(Player p)=>p.getLevel()<76?0:Chances[Math.Min(p.getLevel()-76,Chances.Length-1)];
}
/// <summary>The routes one skill can be enchanted along.</summary>
internal sealed class EnchantRoutes(int top,SortedDictionary<int,int> routes)
{
    static readonly Table<Dictionary<int,EnchantStep[]>> table=new(()=>XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data","EnchantSkillGroups.xml")).Elements("group").ToDictionary(g=>(int)g.Attribute("id")!,
        g=>g.Elements("enchant").Select(e=>new EnchantStep((int?)e.Attribute("adena")??0,(int?)e.Attribute("sp")??0,Enumerable.Range(76,24).Select(l=>(int?)e.Attribute("chance"+l)??0).ToArray())).ToArray()));
    static Dictionary<int,EnchantStep[]> groups=>table.Value;
    internal static void Forget()=>known.Clear();
    static readonly Dictionary<int,EnchantRoutes?> known=[];
    internal static EnchantRoutes? Of(int skill)
    {
        if(known.TryGetValue(skill,out var r))return r;
        var ways=SkillData.getInstance().Routes(skill);
        foreach(var way in ways.Where(w=>!groups.ContainsKey(w.Value)).ToArray())ways.Remove(way.Key);
        return known[skill]=ways.Count==0?null:new(SkillData.getInstance().getMaxLevel(skill),ways);
    }
    internal int Top=>top;
    internal IEnumerable<int> Ways=>routes.Keys;
    internal int Before(int level)=>level%100==1?top:level-1;
    internal bool Last(int level)=>routes.TryGetValue(level/100,out int g)&&level%100>=groups[g].Length;
    internal EnchantStep? At(int level)=>routes.TryGetValue(level/100,out int g)&&level>100?groups[g][Math.Clamp(level%100-1,0,groups[g].Length-1)]:null;
    internal EnchantStep First=>groups[routes.First().Value][0];
}
/// <summary>The skill enchantment windows.</summary>
internal static class SkillEnchanting
{
    internal const int NORMAL=0,SAFE=1,UNTRAIN=2,CHANGE=3;
    /// <summary>How many times the price of a step is asked for.</summary>
    static int Price(bool safe)=>safe?GeneralConfig.SAFE_ENCHANT_COST_MULTIPLIER:GeneralConfig.NORMAL_ENCHANT_COST_MULTIPLIER;
    static readonly int[] books=[6622,9627,9625,9626];
    static bool No(Player p,M id){p.sendPacket(id);return false;}
    static int Rank(Player p,int skill)=>p.Skills.GetValueOrDefault(skill)?.Rank??0;
    static bool Ready(Player p)
    {
        if(SellBuffs.Selling(p))return false;
        if(p.getPlayerClass().level()<3)return No(p,M.YOU_CANNOT_USE_THE_SKILL_ENHANCING_FUNCTION_IN_THIS_CLASS_YOU_CAN_USE_CORRESPONDING_FUNCTION_WHEN_COMPLETING_THE_THIRD_CLASS_CHANGE);
        if(p.getLevel()<76)return No(p,M.YOU_CANNOT_USE_THE_SKILL_ENHANCING_FUNCTION_ON_THIS_LEVEL_YOU_CAN_USE_THE_CORRESPONDING_FUNCTION_ON_LEVELS_HIGHER_THAN_76LV);
        if(p.isTransformed()||p.isInStance()||p.isInCombat()||p.isCastingNow()||p.isInVehicle())
            return No(p,M.YOU_CANNOT_USE_THE_SKILL_ENHANCING_FUNCTION_IN_THIS_CLASS_YOU_CAN_USE_THE_SKILL_ENHANCING_FUNCTION_UNDER_OFF_BATTLE_STATUS_AND_CANNOT_USE_THE_FUNCTION_WHILE_TRANSFORMING_BATTLING_AND_ON_BOARD);
        return true;
    }
    static void Tell(Player p,M id,int skill,int? count=null)
    {
        var text=new SystemMessage(id).addSkillName(skill);if(count is {} n)text.addInt(n);p.sendPacket(text);
    }
    internal static bool Show(Player p,int skill,int level)
    {
        if(level<1||p.getLevel()<76||EnchantRoutes.Of(skill) is not {} routes||Rank(p,skill)!=level)return false;
        Window(p,skill,level,routes);return true;
    }
    static void Window(Player p,int skill,int level,EnchantRoutes routes)
    {
        List<int> ways=[];bool enchanted=level>100;
        if(enchanted)ways.Add(level);
        ways.AddRange(routes.Ways.Select(w=>w*100+(enchanted?level%100:1)).Where(w=>w!=level));
        p.Post(WorldPackets.Extended(ServerPackets.EX_ENCHANT_SKILL_INFO,[skill,level,enchanted&&routes.Last(level)?0:1,enchanted?1:0,ways.Count,..ways.Cast<object>()]));
    }
    internal static bool Price(Player p,int kind,int skill,int level)
    {
        int known=Rank(p,skill);
        if(kind is <NORMAL or >CHANGE||level<1||known==0||EnchantRoutes.Of(skill) is not {} routes)return false;
        int needed=kind switch{UNTRAIN=>level+1,CHANGE=>level,_=>level-1};
        if(needed%100==0){if(known!=routes.Top)return false;}
        else if(known!=needed&&kind==CHANGE&&known%100!=level%100)return false;
        return Detail(p,kind,skill,level,routes);
    }
    static bool Detail(Player p,int kind,int skill,int level,EnchantRoutes routes)
    {
        // The step past the last one and the plain level have no price of their own.
        var step=level>100?routes.At(level):routes.First;
        if(step==null)return false;
        int times=kind is SAFE or NORMAL?Price(kind==SAFE):1,sp=kind==UNTRAIN?(int)(.8*step.Sp):step.Sp;
        p.Post(WorldPackets.Extended(ServerPackets.EX_ENCHANT_SKILL_INFO_DETAIL,kind,skill,level,sp*times,step.Chance(p),2,Inventory.ADENA_ID,step.Adena*times,books[kind],kind==SAFE||PlayerConfig.ES_SP_BOOK_NEEDED&&(kind!=NORMAL||level%100<2)?1:0));
        return true;
    }
    static bool Pay(Player p,EnchantStep step,int times,int book,bool usesBook,bool sp,M missing)
    {
        if(sp&&p.getSp()<step.Sp*times)return No(p,M.YOU_DO_NOT_HAVE_ENOUGH_SP_TO_ENCHANT_THAT_SKILL);
        if(usesBook&&p.P.Bag.GetValueOrDefault(book)<1)return No(p,missing);
        if(p.P.Bag.GetValueOrDefault(Inventory.ADENA_ID)<(long)step.Adena*times)return No(p,M.YOU_DO_NOT_HAVE_ALL_OF_THE_ITEMS_NEEDED_TO_ENCHANT_THAT_SKILL);
        if(sp)p.addExpAndSp(0,-(double)step.Sp*times);
        if(usesBook)p.destroyItemByItemId(ItemProcessType.FEE,book,1,p,true);
        if(step.Adena>0)p.destroyItemByItemId(ItemProcessType.FEE,Inventory.ADENA_ID,(long)step.Adena*times,p,true);
        return true;
    }
    static void Learn(Player p,Skill skill)
    {
        p.addSkill(skill,true);
        var keys=p.P.Keys(p.Q.InitialJob);
        for(int i=0;i<keys.Count;i++)
            if(keys[i] is {Kind:ShortcutKind.SKILL} key&&key.Id==skill.getId()){keys[i]=key with{Level=skill.Rank};p.Post(WorldPackets.ShortcutAdded(keys[i]));}
    }
    static void Refresh(Player p,int kind,int skill,EnchantRoutes routes)
    {
        int level=Rank(p,skill);Window(p,skill,level,routes);
        Detail(p,kind,skill,kind switch{UNTRAIN=>level-1,CHANGE=>level,_=>level+1},routes);
    }
    static void Result(Player p,bool won)=>p.Post(WorldPackets.Extended(ServerPackets.EX_ENCHANT_SKILL_RESULT,won?1:0));
    /// <summary>One step up, either risking the whole route or paying five times as much to keep it.</summary>
    internal static bool Enchant(Player p,int skill,int level,bool safe)
    {
        if(skill<1||level<1||!Ready(p))return false;
        if(EnchantRoutes.Of(skill) is not {} routes||level<=100||SkillData.getInstance().getSkill(skill,level) is not {} next||Rank(p,skill)!=routes.Before(level)||routes.At(level) is not {} step)return false;
        if(!Pay(p,step,Price(safe),books[safe?SAFE:NORMAL],safe||PlayerConfig.ES_SP_BOOK_NEEDED&&level%100==1,true,M.YOU_DO_NOT_HAVE_ALL_OF_THE_ITEMS_NEEDED_TO_ENCHANT_THAT_SKILL))return false;
        bool won=Rnd.get(100)<=step.Chance(p);
        if(won)
        {
            Learn(p,next);Result(p,true);Tell(p,M.SKILL_ENCHANT_WAS_SUCCESSFUL_S1_HAS_BEEN_ENCHANTED,skill);
        }
        else
        {
            if(safe)Tell(p,M.SKILL_ENCHANT_FAILED_CURRENT_LEVEL_OF_ENCHANT_SKILL_S1_WILL_REMAIN_UNCHANGED,skill);
            else {Learn(p,SkillData.getInstance().getSkill(skill,routes.Top)!);p.sendPacket(M.SKILL_ENCHANT_FAILED_THE_SKILL_WILL_BE_INITIALIZED);}
            Result(p,false);
        }
        Refresh(p,safe?SAFE:NORMAL,skill,routes);return true;
    }
    /// <summary>One step down for the adena of the step; four fifths of its SP come back.</summary>
    internal static bool Untrain(Player p,int skill,int level)
    {
        if(skill<1||level<1||!Ready(p)||EnchantRoutes.Of(skill) is not {} routes)return false;
        if(level%100==0)level=routes.Top;
        int before=Rank(p,skill);
        if(before<=100||before-1!=level&&(before%100!=1||level!=routes.Top)||SkillData.getInstance().getSkill(skill,level) is not {} next||routes.At(before) is not {} step)return false;
        if(!Pay(p,step,1,books[UNTRAIN],PlayerConfig.ES_SP_BOOK_NEEDED,false,M.YOU_DO_NOT_HAVE_ALL_OF_THE_ITEMS_NEEDED_TO_ENCHANT_THAT_SKILL))return false;
        p.addExpAndSp(0,(int)(step.Sp*.8));Learn(p,next);Result(p,true);
        Tell(p,level>100?M.UNTRAIN_OF_ENCHANT_SKILL_WAS_SUCCESSFUL_CURRENT_LEVEL_OF_ENCHANT_SKILL_S1_HAS_BEEN_DECREASED_BY_1:M.UNTRAIN_OF_ENCHANT_SKILL_WAS_SUCCESSFUL_CURRENT_LEVEL_OF_ENCHANT_SKILL_S1_BECAME_0_AND_ENCHANT_SKILL_WILL_BE_INITIALIZED,skill);
        Refresh(p,UNTRAIN,skill,routes);return true;
    }
    /// <summary>To the same step of another route, at the risk of losing up to three steps.</summary>
    internal static bool Change(Player p,int skill,int level)
    {
        if(skill<1||level<1||!Ready(p)||EnchantRoutes.Of(skill) is not {} routes)return false;
        int before=Rank(p,skill);
        if(before<=100||before%100!=level%100||SkillData.getInstance().getSkill(skill,level)==null||routes.At(level) is not {} step)return false;
        if(!Pay(p,step,1,books[CHANGE],PlayerConfig.ES_SP_BOOK_NEEDED,true,M.YOU_DO_NOT_HAVE_ALL_OF_THE_ITEMS_NEEDED_TO_ENCHANT_SKILL_ROUTE_CHANGE))return false;
        int lost=Rnd.get(Math.Min(4,before%100));level-=lost;
        if(level%100==0)level=routes.Top;
        if(SkillData.getInstance().getSkill(skill,level) is {} next){Learn(p,next);Result(p,true);}
        if(lost==0)Tell(p,M.ENCHANT_SKILL_ROUTE_CHANGE_WAS_SUCCESSFUL_LV_OF_ENCHANT_SKILL_S1_WILL_REMAIN,skill);
        else Tell(p,M.ENCHANT_SKILL_ROUTE_CHANGE_WAS_SUCCESSFUL_LV_OF_ENCHANT_SKILL_S1_HAS_BEEN_DECREASED_BY_S2,skill,lost);
        Refresh(p,CHANGE,skill,routes);return true;
    }
}
