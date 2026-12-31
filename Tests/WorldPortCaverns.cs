using HighFiveWorld;

/// <summary>The three ways through the Crystal Caverns and the demon at their end.</summary>
internal static partial class WorldPortChecks
{
    static void Caverns()
    {
        Add("CrystalCaverns","emerald square: keys, square, tourmalines, trap, four rooms, Darnel",()=>
        {
            var (t,w,all)=Descend();var a=all[0];Way(t,w,a,"EmeraldSteam");Check(w.getDoor(24220021)!.isOpen(),"first door");Same(2,w.getStatus(),"way chosen");
            Kill(t,Living(w,22275)[0],a);Same(1,Drops(t,9698),"key");Same(0,Living(w,22277).Length,"the other keeper leaves");Same(3,w.getStatus(),"square");
            var square=w.getParameters().getObject<Map<int,Map<Npc,bool>>>("npcList2")![0].Keys.ToArray();foreach(var n in square)Kill(t,n,a,false);t.Run(5_000);Same(4,w.getStatus(),"square cleared");
            int stage=4;foreach(int guard in new[]{22292,22301,22292,22299}){Kill(t,Living(w,guard)[0],a);Same(++stage,w.getStatus(),"after "+guard);}
            var trap=w.getNpcs().OfType<TrapNpc>().Single(n=>n.getId()==18378);t.W.Activate();t.W.Events.Trapped(trap,a.World,TrapAction.TRAP_DISARMED);Check(w.getDoor(24220001)!.isOpen(),"secret room");
            Npc[] Room(int n)=>w.getParameters().getObject<Map<int,Map<Npc,bool>>>("npcList2")!.TryGetValue(n,out var there)?[..there.Keys]:[];
            foreach(var n in Room(1))Kill(t,n,a,false);t.Run(5_000);
            foreach(var (room,x,y,z) in new[]{(2,144210,142490,-11850),(3,147440,143730,-12200),(4,149470,143530,-12080)})
            {
                a.World.setXYZ(x,y,z);t.Run(1_500);Same(0,Room(room).Length,"no key, no room "+room);a.World.setXYZ(146000,142900,-12000);t.Run(1_500);
                WorldScript.giveItems(a.World,9694,1);a.World.setXYZ(x,y,z);t.Run(1_500);Check(w.getDoor(24220000+room)!.isOpen(),"door of room "+room);Same(5,Room(room).Length,"room "+room);Same(0L,Bag(a,9694),"key used");
                foreach(var n in Room(room))Kill(t,n,a,false);t.Run(5_000);a.World.setXYZ(146000,142900,-12000);t.Run(1_500);if(room<4)Check(!w.getDoor(24220000+room)!.isOpen(),"door shuts behind the one who opened it");
            }
            Same(9,w.getStatus(),"all rooms");var lord=Living(w,25531)[0];Kill(t,lord,a);Reward(all,9695);Check(w.getNpc(32280)!=null,"oracle");t.Run(301_000,1000);Check(all.All(s=>s.World.InstanceId==0),"closed in five minutes");
        });
        Add("CrystalCaverns","steam corridor: time runs out, three oracles, Kechi and the henchmen",()=>
        {
            var (t,w,all)=Descend();var a=all[0];Way(t,w,a,"EmeraldSteam");Kill(t,Living(w,22277)[0],a);Same(1,Drops(t,9699),"key");Same(22,w.getStatus(),"corridor");Check(all.All(s=>s.World.isAffectedBySkill(5239)),"the steam");
            Kill(t,Living(w,22305)[0],a);t.Run(301_000,1000);Check(all.All(s=>Near(s.World,144653,152606,50)),"back to the start of the corridor");Same(4,Living(w,22305).Length,"and all of it again");
            var script=t.Script<CrystalCaverns>();int[][] kinds=[[22305,22418],[22306,22418,22419],[22307]];
            for(int i=0;i<3;i++)
            {
                foreach(var n in w.getParameters().getObject<Map<int,Map<Npc,bool>>>("npcList2")![0].Keys.ToArray())Kill(t,n,a,false);
                t.Run(5_000);var oracle=w.getNpc(32275+i);Check(oracle!=null,"oracle "+i);Talk(t,oracle!,a);Same(22+i,w.getStatus(),"asleep");
                foreach(var s in all){s.World.setXYZ(oracle!.getX()+40,oracle.getY(),oracle.getZ());WorldScript.giveItems(s.World,9692,1);}
                var heal=SkillData.getInstance().getSkill(1011,1)!;var woken=w.getParameters().getObject<bool[]>("OracleTriggered")!;
                for(int k=0;k<200&&!woken[i];k++){t.W.Activate();t.W.Events.SkillSeen(a.World,heal,[oracle!]);t.Run(50);}
                Check(woken[i],"a healing prayer wakes it");Talk(t,oracle!,a);Same(23+i,w.getStatus(),"further");Check(all.All(s=>Bag(s,9692)==0),"coral paid");t.Run(500);
            }
            foreach(var n in w.getParameters().getObject<Map<int,Map<Npc,bool>>>("npcList2")![0].Keys.ToArray())Kill(t,n,a,false);t.Run(5_000);Same(26,w.getStatus(),"end of the corridor");
            Check(w.getDoor(24220023)!.isOpen()&&w.getDoor(24220061)!.isOpen()&&!a.World.isAffectedBySkill(5239),"doors open, steam gone");
            var kechi=Living(w,25532)[0];foreach(var s in all)s.World.setXYZ(kechi.getX()+60,kechi.getY(),kechi.getZ());Hit(t,kechi,a,10);t.Run(3_000);Check(!w.getDoor(24220061)!.isOpen(),"shut in with Kechi");
            for(int i=0;i<61;i++){Hit(t,kechi,a,10);t.Run(1000);}Same(9,Living(w,25533).Length,"henchmen");Kill(t,kechi,a);Reward(all,9696);Check(w.getNpc(32280)!=null,"oracle");
        });
        Add("CrystalCaverns","coral garden: golems fed to the gate, Tears, then Baylor",()=>
        {
            var (t,w,all)=Descend(3);var a=all[0];Way(t,w,a,"CoralGarden");Check(w.getDoor(24220024)!.isOpen()&&w.getDoor(24220025)!.isOpen(),"doors");
            var garden=w.getParameters().getMap<bool>("npcList1").Keys.ToArray();Same(37,garden.Length,"garden");foreach(var n in garden)Kill(t,n,a,false);t.Run(5_000);Same(3,w.getStatus(),"garden cleared");
            var tears=Living(w,25534)[0];var golems=w.getNpcs(32328);Same(2,golems.Count,"golems");
            var hasty=all[2];Hit(t,tears,hasty,1);t.Run(500);Same(0,hasty.World.InstanceId,"whoever strikes too early is thrown out");hasty.Q.Group!.Members.Remove(hasty.Q);hasty.Q.Group=null;all=all[..2];
            foreach(var g in golems)
            {
                int goal=g.getX()<141000?139494:142999,z=g.getZ();
                for(int i=0;i<40&&Math.Abs(g.getX()-goal)>95;i++){int step=Math.Clamp(goal-g.getX(),-200,200);_=new DroppedItem(a.World,1,new Location(g.getX()+step,(goal==142999?151671:151668),z),9693,1);t.Run(9_000,250);}
                Check(Math.Abs(g.getX()-goal)<=100,$"golem led to its place: {g.getX()} {goal}");
            }
            t.Run(4_000);Same(4,w.getStatus(),"both there");Check(w.getDoor(24220026)!.isOpen(),"gate");
            foreach(var s in all)s.World.setXYZ(tears.getX()+60,tears.getY(),tears.getZ());Hit(t,tears,a,tears.getMaxHp()*.7);int blows=0;while(Living(w,25535).Length==0&&blows++<4000)Hit(t,tears,a,.01);Same(10,Living(w,25535).Length,"ten images");Hit(t,tears,a,.01);Same(0,Living(w,25535).Length,"a blow at the real one dispels them");
            Hit(t,tears,a,tears.getMaxHp()*.21);for(int i=0;i<30&&!tears.isInvul();i++)Hit(t,tears,a,5);Check(tears.isInvul(),"unassailable near the end");
            var scale=SkillData.getInstance().getSkill(2369,1)!;for(int i=0;i<40&&tears.isInvul();i++){foreach(var s in all){t.W.Activate();t.W.Events.SkillSeen(s.World,scale,[tears]);}t.Run(3_500);}
            Check(!tears.isInvul(),"dragon scales of the whole party");Kill(t,tears,a);Reward(all,9697);
            var oracle=w.getNpc(32280)!;Talk(t,oracle,a);Same(4,w.getStatus(),"needs three crystals each");foreach(var s in all){WorldScript.giveItems(s.World,9695,1);WorldScript.giveItems(s.World,9696,1);s.World.setXYZ(oracle.getX()+30,oracle.getY(),oracle.getZ());}
            Talk(t,oracle,a);Same(30,w.getStatus(),"gathered");Check(all.All(s=>s.World.isParalyzed()&&Near(s.World,153571,142075)),"held in the circle");
            t.Run(35_000);var baylor=Living(w,29099)[0];Check(baylor.isParalyzed()&&Living(w,29104).Length==10,"the show");t.Run(45_000);Check(!baylor.isParalyzed()&&all.All(s=>!s.World.isParalyzed()),"battle");Same(0,Living(w,29104).Length,"his guards fall");
            for(int i=0;i<45;i++){Hit(t,baylor,a,10);t.Run(1000);}var alarm=Living(w,18474);Same(1,alarm.Length,"alarm");Check(baylor.getSkillLevel(5244)>0,"stronger by it");Kill(t,alarm[0],a);Same(0,baylor.getSkillLevel(5244),"silenced");
            long shards=all.Sum(s=>Bag(s,9597)+Bag(s,9598));Kill(t,baylor,a);t.Run(3_000);Same(31,w.getStatus(),"won");Same(shards+2,all.Sum(s=>Bag(s,9597)+Bag(s,9598)),"shards");
            var guide=w.getNpc(32279)!;Check(Living(w,29116,29117).Length==1,"chest");Talk(t,guide,a);Check(Near(a.World,153522,144212),"upstairs");Ask(t,"TeleportOut",guide,a);t.Run(500);Same(0,a.World.InstanceId,"out");
        });
    }
    static (TestWorld,WorldInstance,TestSession[]) Descend(int count=2)
    {
        var t=TestWorld.With(typeof(CrystalCaverns));var guide=t.Npc(32281);var all=Squad(t,count,80,guide);var a=all[0];Talk(t,guide,a);Same(0,a.World.InstanceId,"alone");
        TestWorld.Party(all);Talk(t,guide,a);Same(0,a.World.InstanceId,"without the crystal");foreach(var s in all)WorldScript.giveItems(s.World,9690,1);Talk(t,guide,a);var w=Inside(a);Same(10,w.getTemplateId(),"caverns");
        Check(all.All(s=>s.World.InstanceId==w.getId()&&Near(s.World,143348,148707)),"together");foreach(var s in all)s.World.setInvul(true);return (t,w,all);
    }
    static void Way(TestWorld t,WorldInstance w,TestSession a,string which)
    {
        var oracle=w.getNpc(32281)!;Ask(t,which,oracle,a);t.Run(200);Check(w.getNpc(32281)==null||!oracle.Present,"the oracle has spoken");
    }
    static void Reward(TestSession[] all,int crystal)
    {
        foreach(var s in all){Same(1L,Bag(s,crystal),"crystal");Same(0L,Bag(s,9690),"for the contaminated one");Same(1L,Bag(s,9597)+Bag(s,9598),"shard");}
    }
}
