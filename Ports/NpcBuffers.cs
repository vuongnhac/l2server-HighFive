namespace HighFiveQuests;
internal sealed class NpcBuffers:NpcScript
{
    readonly Dictionary<int,long> reuse=[];
    public NpcBuffers()
    {
        var ids=NpcBuffersData.Buffers.Keys.ToArray();
        addStartNpc(ids);addSpawnId(ids);
    }
    internal bool Use(Player owner,int item)
    {
        if(!NpcBuffersData.Items.TryGetValue(item,out var spec)||owner.isDead()||owner.P.Bag.GetValueOrDefault(item)<1||reuse.GetValueOrDefault(item)>Scene.Now)return false;
        var unit=addSpawn(spec.Npc,owner.Position,false,spec.Duration);
        if(unit.Removed)return false;
        unit.Owner=owner;
        owner.P.Grant(item,-1);
        reuse[item]=Scene.Now+spec.Reuse;
        return true;
    }
    public override void onSpawn(Npc npc)
    {
        if(npc.Owner==null||npc.getBoolean("bufferStarted",false))return;
        npc.set("bufferStarted",true);
        var skills=NpcBuffersData.Buffers[npc.Id].Skills;
        for(int i=0;i<skills.Length;i++)startScriptTimer("BUFF_"+i,skills[i].Initial,npc);
    }
    public override void onTimerEvent(string evt,Npc npc,Player player)
    {
        if(!evt.StartsWith("BUFF_")||!int.TryParse(evt.AsSpan(5),out int i))return;
        var data=NpcBuffersData.Buffers[npc.Id].Skills[i];
        if(NpcBufferAI.Pulse(Scene,npc,data))startScriptTimer(evt,data.Delay,npc);
    }
}
