using HighFiveWorld;

internal static partial class WorldPortChecks
{
    static void Frost()
    {
        Add("IceQueensCastleBattle","easy: channel, door, three stages, Glakias, support, last blow by Kegor, quest 10286, penalty",()=>Castle(false));
        Add("IceQueensCastleBattle","hard: six minutes without killing Glakias lose the castle",()=>Castle(true));
    }
    static void Castle(bool hard)
    {
        var t=TestWorld.With(typeof(IceQueensCastleBattle));var door=t.Npc(32781);var all=Squad(t,10,82,door);var a=all[0];string how=hard?"enterHardcore":"enterEasy";const int q=10286;
        Ask(t,how,door,a);Same(0,a.World.InstanceId,"alone");
        foreach(var s in all){s.Q.P.Stages[q]=5;s.Q.P.Vars[q+"/memo"]="2";s.World.setInvul(true);}
        Channel(TestWorld.Party(all[..5]),TestWorld.Party(all[5..]));Ask(t,how,door,all[5]);Same(0,all[5].World.InstanceId,"only the channel leader");
        Ask(t,how,door,a);var w=Inside(a);Same(hard?144:139,w.getTemplateId(),"castle");Check(all.All(s=>s.World.InstanceId==w.getId()),"everyone inside");
        void Gather(){foreach(var s in all)s.World.setXYZ(114694,-113700,-11200);}
        void Watch(){foreach(var s in all)s.World.setInvul(true);}
        var sirra=w.getNpc(32762);Check(sirra!=null,"Sirra inside");
        Ask(t,"openDoor",sirra,a);Check(w.getDoor(23140101)!.isOpen(),"door");if(!hard)Same(6,a.Q.P.Stages[q],"quest");
        foreach(var s in all)Ask(t,"portInside",sirra,s);
        t.Run(61_000);Check(!w.getDoor(23140101)!.isOpen()&&w.isStatus(1),"film, door shut");
        t.Run(54_000);Same(1,Living(w,29177).Length,"Freya on her throne");t.Run(3_000);
        int knight=hard?18856:18855;Check(Living(w,knight).Length>=11,"knights "+Living(w,knight).Length);Check(Living(w,18853).Length>=1,"glacier");
        Gather();t.Run(20_000);var first=Living(w,29177)[0];Hit(t,first,a,first.getMaxHp()*.985);Hit(t,first,a,10);t.Run(500);
        Same(0,Living(w,29177,knight,18853).Length,"first stage over");
        t.Run(24_000);Same(1,Living(w,29178).Length,"Freya casts above");t.Run(61_000);Check(Living(w,knight).Length>=3,"second stage");
        if(hard)
        {
            t.Run(6*60_000+23_000,500);t.Run(301_000,1000);Check(all.All(s=>s.World.InstanceId==0),"lost after six minutes");
            t.W.Activate();Check(InstanceManager.getInstance().getInstanceTime(a.World,144)>GameWorld.Millis,"penalty");return;
        }
        for(int k=0;k<40&&!w.isStatus(3);k++){Watch();foreach(var n in Living(w,knight))if(!w.isStatus(3))Kill(t,n,a,false);t.Run(5_100);}
        Check(w.isStatus(3),"ten knights");t.Run(8_000);Same(1,Living(w,25699).Length,"Glakias");t.Run(6_000);
        var glakias=Living(w,25699)[0];Gather();for(int i=0;i<30;i++){Watch();Hit(t,glakias,a,10);t.Run(1000);}
        Check(!glakias.isDead(),"he stands");Kill(t,glakias,a);
        t.Run(61_000);t.Run(22_000);Same(1,Living(w,29179).Length,"Freya comes down");Check(w.isStatus(4),"third stage");
        var freya=Living(w,29179)[0];Gather();t.Run(60_000);Watch();Hit(t,freya,a,freya.getMaxHp()*.79);Hit(t,freya,a,freya.getMaxHp()*.03);Hit(t,freya,a,10);Check(freya.isInvul(),"film of Kegor");
        t.Run(27_200);a.World.setXYZ(114751,-114700,-11200);t.Run(500);Check(!freya.isInvul()&&!a.World.isInvul(),"fight goes on");Same(1,Living(w,18850).Length,"Jinia");Same(1,Living(w,18851).Length,"Kegor");
        Watch();t.Run(5_000);Check(a.World.isAffectedBySkill(6288)||a.World.isAffectedBySkill(6289),"their support");
        Kill(t,freya,a);t.Run(17_000);Check(w.getNpc(18850)==null,"Jinia left");
        Ask(t,"killFreya",w.getNpc(18851)!,a);Same(7,a.Q.P.Stages[q],"quest done");Same("10",a.Q.P.Vars[q+"/memo"],"memo");
        t.Run(600_000,1000);Check(all.All(s=>s.World.InstanceId==0),"closed");
        t.W.Activate();Check(InstanceManager.getInstance().getInstanceTime(a.World,139)>GameWorld.Millis,"penalty");
    }
}
