namespace HighFiveWorld;

/// <summary>What the newbie guides give to those still learning (the bypasses SupportMagic and SupportBlessing).</summary>
internal static class Novices
{
    const int LOWEST=6,HIGHEST=75,CUBIC=4338,PROTECTION=5182;
    // Wind Walk, Shield and Magic Barrier for all; the rest by what they fight with.
    static readonly int[] everybody=[4322,4323,5637],fighter=[4324,4325,4326],mage=[4328,4329,4330,4331];
    static bool Page(Player p,Npc n,string page){n.showChatWindow(p,"data/html/default/"+page+".htm");return true;}
    static void Give(Creature from,Creature to,int id)=>SkillCaster.triggerCast(from,to,SkillData.getInstance().getSkill(id,1));
    internal static bool Bless(Player p,Npc n,bool servitor)
    {
        if(p.isCursedWeaponEquipped())return false;
        int level=p.getLevel();var beast=p.Beast as Servitor;
        if(servitor&&beast==null)return Page(p,n,"SupportMagicNoSummon");
        if(level>HIGHEST)return Page(p,n,"SupportMagicHighLevel");
        if(level<LOWEST)return Page(p,n,"SupportMagicLowLevel");
        if(p.Q.classTier()==3){p.sendMessage("Only adventurers who have not completed their 3rd class transfer may receive these buffs.");return true;}
        int haste=level>=40?5632:4327;Creature to=servitor?beast!:p;n.setTarget(to);
        int[] gifts=servitor?[..everybody,..fighter,..mage,haste]:p.isInCategory(CategoryType.BEGINNER_MAGE)?[..everybody,..mage]:[..everybody,..fighter,haste];
        foreach(int id in gifts)Give(n,to,id);
        if(!servitor&&level is >=16 and <=34)Give(p,p,CUBIC);
        return true;
    }
    internal static bool Protect(Player p,Npc n)
    {
        if(p.getLevel()>39||p.Q.classTier()>=2)return Page(p,n,"SupportBlessingHighLevel");
        n.setTarget(p);if(SkillData.getInstance().getSkill(PROTECTION,1) is {} skill)n.doCast(skill);return true;
    }
}
