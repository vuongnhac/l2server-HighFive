namespace HighFiveQuests;
internal sealed class Core : RaidEncounter
{
    static readonly ZoneMap.Polygon room=new(0,-6688,-6188,[new(17066,108039,0),new(18357,108039,0),new(19223,108832,0),new(19232,110389,0),new(16203,110401,0),new(16203,108861,0)]);
    public Core():base(29006,new(17726,108915,-6480),60,24)
    {
        addStartNpc(899099);addTalkId(899099);addFirstTalkId(899099);
    }
    protected override void Spawned(Npc n)=>n.setImmobilized(true);
    long next;
    protected override void Update(Npc n)
    {
        if(Scene.Now<next)return;
        next=Scene.Now+10000;
        foreach(var m in followers)if(!room.Contains(m.getLocation()))m.teleToLocation(nest);
    }
    public override void onAttack(Npc n,Player p,int damage,bool summon,Skill? skill)
    {
        if(n!=boss)return;
        Save(n);
        if(Scene.Globals.getLong("coreAlert")==0)
        {
            Scene.Globals.set("coreAlert",1);
            n.broadcastSay(ChatType.NPC_GENERAL,NpcStringId.A_NON_PERMITTED_TARGET_HAS_BEEN_DISCOVERED);
            n.broadcastSay(ChatType.NPC_GENERAL,NpcStringId.INTRUDER_REMOVAL_SYSTEM_INITIATED);
        }
        else if(getRandom(100)==0)n.broadcastSay(ChatType.NPC_GENERAL,NpcStringId.REMOVING_INTRUDERS);
    }
    protected override void Died(Npc n)
    {
        Scene.Globals.set("coreAlert",0);
        n.broadcastSay(ChatType.NPC_GENERAL,NpcStringId.A_FATAL_ERROR_HAS_OCCURRED);
        n.broadcastSay(ChatType.NPC_GENERAL,NpcStringId.SYSTEM_IS_BEING_SHUT_DOWN);
        n.broadcastSay(ChatType.NPC_GENERAL,NpcStringId.EMPTY);
        addSpawn(899099,16502,110165,-6394,0,false,900000);
        addSpawn(899099,18948,110166,-6397,0,false,900000);
    }
    public override string onFirstTalk(Npc n,Player p)=>"899099.html";
    public override string? onEvent(string evt,Npc n,Player p)
    {
        if(n.getId()!=899099)return null;
        if(evt=="TELEPORT floor3")p.teleToLocation(new Location(17719,115590,-6584));
        if(evt=="TELEPORT ground")p.teleToLocation(new Location(17253,114232,-3440));
        return null;
    }
}
