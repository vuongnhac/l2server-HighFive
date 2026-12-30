namespace HighFiveQuests;
internal static class NpcBufferAI
{
    internal static bool Friendly(Player owner,Player p)=>owner==p||owner.Group!=null&&
        (owner.Group==p.Group||owner.Group.Channel!=null&&owner.Group.Channel==p.Group?.Channel)||
        owner.Guild!=null&&(p.Guild==owner.Guild||owner.Guild.AllyId!=0&&owner.Guild.AllyId==p.Guild?.AllyId)||
        owner.P.War.Side!=0&&owner.P.War.Side==p.P.War.Side;
    internal static bool Pulse(ScriptScene scene,Npc npc,NpcBufferSkillData data)
    {
        if(npc.isDead()||npc.Owner is not {} owner)return false;
        if(npc.Id==13007&&ZoneMap.Contains(ZoneId.PEACE,npc.getLocation()))return true;
        int range=(int)NpcBuffersData.Skills[data.Spell.Id].Element("affectRange")!;
        var party=owner.Group?.getMembers()??[owner];
        var targets=data.Party?party:scene.Estates.OnlinePlayers.Concat(party).Distinct();
        foreach(var p in targets)
        {
            if(p.isDead()||p.getInstanceId()!=npc.InstanceId||npc.calculateDistance3D(p)>range)continue;
            if(!data.Party&&(data.Friendly?!Friendly(owner,p):Friendly(owner,p)||!p.isInsideZone(ZoneId.PVP)))continue;
            if(data.Spell.Id==5134)p.Summon?.deleteMe();
            else p.Auras.Apply(data.Spell,scene.Now);
        }
        if(!data.Friendly&&!data.Party)
        foreach(var m in scene.Visible().Where(m=>m.T.Hostile&&m.Hp>0).ToArray())
        {
            var target=scene.Wrap(m);
            if(target==npc||target.InstanceId!=npc.InstanceId||LocationUtil.Distance(npc.getLocation(),target.getLocation(),true)>range)continue;
            if(data.Spell.Id==5272)target.attack(npc);
            else m.Auras.Apply(data.Spell,scene.Now);
        }
        return true;
    }
}
