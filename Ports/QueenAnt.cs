namespace HighFiveQuests;
internal sealed class QueenAnt : RaidEncounter
{
    Npc? larva;
    public QueenAnt():base(29001,new(-21610,181594,-5734),36,17){}
    protected override void Spawned(Npc n)
    {
        larva=addSpawn(29002,-21600,179482,-5846,getRandom(360));
        larva.setInvul(true);larva.setImmobilized(true);
    }
    protected override void Update(Npc n)
    {
        if(!RaidRooms.Room12012.Contains(n.getLocation()))n.teleToLocation(nest);
        foreach(var m in followers)
        {
            if(!RaidRooms.Room12012.Contains(m.getLocation()))m.teleToLocation(nest);
            if(m.getId()!=29003||m.isCastingNow())continue;
            var target=n.getCurrentHpPercent()<100?n:larva;
            if(target==null||target.getCurrentHpPercent()>=100)continue;
            m.setTarget(target);m.doCast(new Skill(target==n||getRandom(2)==0?4020:4024,1));
        }
    }
    protected override void Died(Npc n){larva?.deleteMe();larva=null;}
}
