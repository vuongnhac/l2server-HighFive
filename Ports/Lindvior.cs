namespace HighFiveQuests;
internal sealed class Lindvior:NpcScript
{
    internal static DateTime Next(DateTime now)
    {
        var next=now.Date.AddHours(18).AddMinutes(58);
        while(next<=now||next.DayOfWeek is not (DayOfWeek.Tuesday or DayOfWeek.Friday))next=next.AddDays(1);
        return next;
    }
    public override void Initialize()
    {
        var now=DateTime.Now;
        startScriptTimer("start",(long)(Next(now).ToUniversalTime()-now.ToUniversalTime()).TotalMilliseconds);
    }
    public override void onTimerEvent(string evt,Npc n,Player p)
    {
        if(evt=="start"){
            startScriptTimer("tomaris_shout1",1000);
            startScriptTimer("artius_shout",60000);
            startScriptTimer("tomaris_shout2",90000);
            startScriptTimer("lindvior_scene",120000);
            Initialize();return;
        }
        if(Scene.InstanceId!=0||Scene.Viewer is not {} viewer)return;
        int id=evt switch{"artius_shout"=>32559,"lindvior_scene"=>18669,_=>32552};
        if(Zone.FindSpawn(id) is not {} spawn||LocationUtil.Distance(viewer.Position,new(spawn.X,spawn.Y,spawn.Z),true)>4000)return;
        if(id==18669){
            if(viewer.Position.Z is >=1100 and <=3100)Scene.Out.Add(WorldPackets.Extended(ServerPackets.EX_START_SCENE_PLAYER,1));
            return;
        }
        var msg=evt switch{
            "tomaris_shout1"=>NpcStringId.HUH_THE_SKY_LOOKS_FUNNY_WHAT_S_THAT,
            "artius_shout"=>NpcStringId.A_POWERFUL_SUBORDINATE_IS_BEING_HELD_BY_THE_BARRIER_ORB_THIS_REACTION_MEANS,
            _=>NpcStringId.BE_CAREFUL_SOMETHING_S_COMING};
        Scene.Out.Add(new NpcSay(spawn.Id,ChatType.NPC_SHOUT,id,msg).Encode());
    }
}
