using HighFiveWorld;

/// <summary>Kamaloka, Zaken, the chambers of delusion, the mansion, the caverns and the garden.</summary>
internal static partial class WorldPortChecks
{
    static void Depths()
    {
        Add("Kamaloka","hall: level, party, boss, penalty for the whole family of halls",()=>
        {
            var t=TestWorld.With(typeof(Kamaloka));var captain=t.Npc(30332);var all=Squad(t,3,23,captain);var a=all[0];
            Ask(t,"0",captain,a);Same(0,a.World.InstanceId,"alone");TestWorld.Party(all);Ask(t,"0",captain,all[1]);Same(0,all[1].World.InstanceId,"only the leader");
            Ask(t,"4",captain,a);Same(0,a.World.InstanceId,"level 36 hall");Ask(t,"0",captain,a);var w=Inside(a);Same(57,w.getTemplateId(),"hall");Check(all.All(s=>s.World.InstanceId==w.getId()),"party");
            var boss=w.getParameters().getObject<Npc>("boss");Check(boss is {Present:true},"boss");Kill(t,boss!,a);Check(InstanceManager.getInstance().getInstanceTime(a.World,57)>GameWorld.Millis,"penalty until 6:30");
            t.Run(301_000,1000);Check(all.All(s=>s.World.InstanceId==0),"closed");foreach(var s in all)s.World.Place(captain.getX(),captain.getY(),captain.getZ());Ask(t,"0",captain,a);Same(0,a.World.InstanceId,"not again today");
        });
        Add("Kamaloka","labyrinth: shaman, second room, lesser boss each weaken the boss, exit",()=>
        {
            var t=TestWorld.With(typeof(Kamaloka));var captain=t.Npc(30332);var all=Squad(t,4,29,captain);var a=all[0];TestWorld.Party(all);Ask(t,"2",captain,a);var w=Inside(a);Same(73,w.getTemplateId(),"labyrinth");
            foreach(var s in all)s.World.setInvul(true);var boss=w.getParameters().getObject<Npc>("boss");int shaman=w.getParameters().getInt("shaman",0);var pack=Living(w,22485,22486);Check(pack.Length>4,"first room");
            var plain=pack.First(n=>n.ObjectId!=shaman);Kill(t,plain,a);t.Run(32_000);Same(pack.Length,Living(w,22485,22486).Length,"they return while the shaman lives");
            Kill(t,pack.First(n=>n.ObjectId==shaman),a);Check(boss!.isAffectedBySkill(5699),"boss weakened by the shaman's death");int left=Living(w,22485,22486).Length;Kill(t,Living(w,22485,22486)[0],a);t.Run(32_000);Same(left-1,Living(w,22485,22486).Length,"nobody returns");
            Clear(t,w,a,22487);Check(boss.isAffectedBySkill(5700),"weakened by the second room");Clear(t,w,a,25616);Check(boss.isAffectedBySkill(5701),"weakened by the lesser boss");
            var gate=w.getNpc(32496)!;Talk(t,gate,all[1]);Check(all[1].World.InstanceId>0,"only the leader leads out");Talk(t,gate,a);t.Run(1000);Check(all.All(s=>s.World.InstanceId==0),"out");
        });
        Add("RimKamaloka","alone, kanabions, penalty after ten minutes, twenty minutes, grade and prize",()=>
        {
            // The Java script rolls the day within the month, so on the last day of one the lock lies in the past; the middle of a month shows the rule.
            var t=new TestWorld(x=>x==typeof(RimKamaloka),null,new DateTimeOffset(new DateTime(2026,6,15,12,0,0)));var guide=t.Npc(32484);var a=Squad(t,1,25,guide)[0];Ask(t,"3",guide,a);Same(0,a.World.InstanceId,"level");
            Ask(t,"0",guide,a);var w=Inside(a);a.World.setInvul(true);int kan=w.getParameters().getInt("KANABION",0),dop=w.getParameters().getInt("DOPPLER",0),voi=w.getParameters().getInt("VOIDER",0);Same(4,Living(w,kan).Length,"kanabions");
            int seen=0;for(int i=0;i<12;i++){foreach(var n in Living(w,kan))Kill(t,n,a,false);t.Run(6_000);var more=Living(w,dop,voi);seen+=more.Length;if(i%3!=0)foreach(var n in more)Kill(t,n,a,false);t.Run(29_000,500);Same(0,Living(w,dop,voi).Length,"doubles nobody fights go away");}
            Check(seen>0,"doubles came");
            var p=w.getParameters();int kills=p.getInt("kanabionsCount",0);Check(kills>=10,"kills "+kills);Check(p.getInt("dopplersCount",0)+p.getInt("voidersCount",0)>0,"their doubles");
            t.Run(5*60_000,1000);t.W.Activate();Check(InstanceManager.getInstance().getInstanceTime(a.World,46)>GameWorld.Millis,"penalty after ten minutes");
            t.Until(()=>w.getNpc(32485)!=null,12*60_000,1000);var giver=w.getNpc(32485);Check(giver!=null,"rewarder");Same(0,Living(w,kan,dop,voi).Length,"over");
            int grade=p.getInt("grade",0);Check(grade>=1,"grade");long before=a.Q.P.Bag.Values.Sum();Ask(t,"Reward",giver,a);long once=a.Q.P.Bag.Values.Sum();Check(once>before,"prize of grade "+grade);Ask(t,"Reward",giver,a);Same(once,a.Q.P.Bag.Values.Sum(),"only once");
            Ask(t,"Exit",giver,a);t.Run(1000);Same(0,a.World.InstanceId,"out");
        });
        Add("CavernOfThePirateCaptain","by day at 60: candles, wrong ones, four right ones, Zaken",()=>Pirate("enter60",133,60,9,29176,29023));
        Add("CavernOfThePirateCaptain","by day at 83",()=>Pirate("enter83",135,83,9,29181,29182));
        Add("ChamberOfDelusionEast","party, rooms, guardian, boxes, look for the party, way out",()=>
        {
            var t=TestWorld.With(typeof(ChamberOfDelusionEast));var gate=t.Npc(32658);var all=Squad(t,3,80,gate);var a=all[0];Talk(t,gate,a);Same(0,a.World.InstanceId,"alone");
            var home=(a.World.getX(),a.World.getY());TestWorld.Party(all);Talk(t,gate,a);var w=Inside(a);foreach(var s in all)s.World.setInvul(true);Same(127,w.getTemplateId(),"chamber");Same(1L,Bag(a,15311),"mark of the leader");Same(0L,Bag(all[1],15311),"nobody else");
            int room=w.getParameters().getInt("currentRoom",0);var keeper=w.getNpcs(32664,32665,32666,32667,32668).MinBy(n=>n.calculateDistance2D(a.World))!;Check(keeper.calculateDistance2D(a.World)<400,"keeper of the room");
            Ask(t,"next_room",keeper,all[1]);Same(room,w.getParameters().getInt("currentRoom",0),"leader only");Ask(t,"next_room",keeper,a);Check(room!=w.getParameters().getInt("currentRoom",0),"another room");Same(0L,Bag(a,15311),"mark used");
            room=w.getParameters().getInt("currentRoom",0);all[2].World.setXYZ(keeper.getX(),keeper.getY(),keeper.getZ());Ask(t,"look_party",keeper,all[2]);Check(all[2].World.calculateDistance2D(a.World)<300,"finds the party");
            bool moved=false;for(int i=0;i<11*60&&!moved;i++){t.Run(1000);moved=w.getParameters().getInt("currentRoom",0)!=room;}Check(moved||room==4,"moved by the dungeon within ten minutes");
            var lord=Living(w,25690);Same(1,lord.Length,"Aenkinel");int boxes=Living(w,18838).Length;Kill(t,lord[0],a);Check(Living(w,18838).Length>boxes,"boxes");
            var box=Living(w,18838)[0];foreach(var s in all)s.World.setXYZ(box.getX()+50,box.getY(),box.getZ());Hit(t,box,a,box.getMaxHp()*.95);if(!box.isDead())Hit(t,box,a,1);t.Run(6_000);Check(Living(w,18838).Length<=1,"the boxes burst; on a bad draw the struck one is left");
            var near=w.getNpcs(32664,32665,32666,32667,32668)[0];Ask(t,"go_out",near,a);t.Run(1000);Check(all.All(s=>s.World.InstanceId==0),"out");Check(Near(a.World,home.Item1,home.Item2,300),"where they came from");
        });
        Add("ChamberOfDelusionSquare","guardian of the great chamber: penalty, five minutes; who leaves the party is sent out",()=>
        {
            var t=TestWorld.With(typeof(ChamberOfDelusionSquare));var gate=t.Npc(32662);var all=Squad(t,3,80,gate);var a=all[0];var party=TestWorld.Party(all);Talk(t,gate,a);var w=Inside(a);foreach(var s in all)s.World.setInvul(true);
            party.Members.Remove(all[2].Q);all[2].Q.Group=null;t.Run(61_000,500);Same(0,all[2].World.InstanceId,"no stranger stays");
            var lord=Living(w,25694)[0];Kill(t,lord,a);t.W.Activate();Check(InstanceManager.getInstance().getInstanceTime(a.World,131)>GameWorld.Millis,"penalty");t.Run(301_000,1000);Check(all.All(s=>s.World.InstanceId==0),"closed");
            foreach(var s in all[..2])s.World.Place(gate.getX(),gate.getY(),gate.getZ());Talk(t,gate,a);Same(0,a.World.InstanceId,"not again");
        });
        foreach(var (type,gate,id) in new[]{(typeof(ChamberOfDelusionWest),32659,128),(typeof(ChamberOfDelusionSouth),32660,129),(typeof(ChamberOfDelusionNorth),32661,130),(typeof(ChamberOfDelusionTower),32663,132)})
            Add(type.Name,"party enters its own chamber",()=>{var t=TestWorld.With(type);var g=t.Npc(gate);var all=Squad(t,2,80,g);TestWorld.Party(all);Talk(t,g,all[0]);Same(id,Inside(all[0]).getTemplateId(),"chamber");Check(Living(Inside(all[0])).Length>10,"inhabited");});
        Add("DarkCloudMansion","ten stages: halls, monoliths, columns, Beleth's samples, crystal",Mansion);
        Add("NornilsGarden","conditions, gates, guards and what they hold, last gates, way out",Garden);
        Add("NornilsGardenQuest","quest 236: enter, way back",()=>
        {
            var t=TestWorld.With(typeof(NornilsGardenQuest));var from=new Location(-84728,60089,-2576);var s=t.Join("Kama",75,from);s.Toughness=100000;s.Hp=s.MaxHp;
            var n=Put(t,32237,from,50);Ask(t,"enter",n,s);Same(0,s.World.InstanceId,"without the quest");s.Q.P.Stages[236]=15;s.Q.P.Vars["236/memo"]="40";Ask(t,"enter",n,s);var w=Inside(s);Same(12,w.getTemplateId(),"garden");Same(16,s.Q.P.Stages[236],"quest");
            Check(Near(s.World,-119538,87177),"place");var nornil=w.getNpc(32239)!;Ask(t,"exit",nornil,s);Check(s.World.InstanceId>0,"not finished");s.Q.P.Stages[236]=-1;Ask(t,"exit",nornil,s);t.Run(1000);Same(0,s.World.InstanceId,"out");Check(Near(s.World,from.getX(),from.getY(),100),"where it began");
        });
    }
    static void Pirate(string how,int template,int level,int size,int captain,int doll)
    {
        var t=TestWorld.With(typeof(CavernOfThePirateCaptain));var guide=t.Npc(32713);var all=Squad(t,size,level,guide);var a=all[0];
        Ask(t,how,guide,a);Same(0,a.World.InstanceId,"alone");TestWorld.Party(all[..^1]);Ask(t,how,guide,a);Same(0,a.World.InstanceId,"one too few");foreach(var s in all)s.Q.Group=null;TestWorld.Party(all);
        Ask(t,how,guide,a);var w=Inside(a);Same(template,w.getTemplateId(),"cavern");foreach(var s in all)s.World.setInvul(true);var candles=w.getNpcs(32705);Same(36,candles.Count,"candles");
        var zaken=w.getNpc(captain)!;Check(zaken.isInvisible()&&zaken.isParalyzed(),"Zaken hides");var right=candles.Where(n=>n.getVariables().getInt("isBlue",0)==1).ToArray();Same(4,right.Length,"candles around his room");
        var wrong=candles.First(n=>!right.Contains(n));t.W.Activate();t.Script<CavernOfThePirateCaptain>().notifyFirstTalk(wrong,a.World);t.Run(1_000);Same(15280,wrong.getRightHandItem(),"burns");t.Run(3_500);Same(15281,wrong.getRightHandItem(),"red");
        Check(Living(w,doll).Length>0,"guards of an empty room");foreach(var n in right){t.W.Activate();t.Script<CavernOfThePirateCaptain>().notifyFirstTalk(n,a.World);t.Run(300);}
        t.Run(4_000);Check(right.All(n=>n.getRightHandItem()==15302),"blue");t.Run(3_000);Check(!zaken.isInvisible()&&!zaken.isParalyzed(),"Zaken appears");
        foreach(var s in all)s.World.setXYZ(zaken.getX()+60,zaken.getY(),zaken.getZ());Kill(t,zaken,a);t.W.Activate();Check(InstanceManager.getInstance().getInstanceTime(a.World,template)>GameWorld.Millis,"penalty");
        if(captain==29181)Check(all.Sum(s=>Bag(s,15763))>0,"rings for a kill within five minutes");
        t.Run(301_000,1000);Check(all.All(s=>s.World.InstanceId==0),"closed");
    }
    static void Mansion()
    {
        var t=TestWorld.With(typeof(DarkCloudMansion));var yiyen=t.Npc(32282);var all=Squad(t,2,80,yiyen);var a=all[0];Talk(t,yiyen,a);Same(0,a.World.InstanceId,"alone");TestWorld.Party(all);Talk(t,yiyen,a);var w=Inside(a);
        foreach(var s in all)s.World.setInvul(true);var script=t.Script<DarkCloudMansion>();int[] minions=[22272,22273,22274];
        void All(int next,params int[] ids){for(int i=0;i<4&&w.getStatus()!=next;i++)Clear(t,w,a,ids);Same(next,w.getStatus(),"stage");}
        All(1,minions);Check(w.getDoor(24230001)!.isOpen(),"start room");All(2,minions);Check(w.getDoor(24230002)!.isOpen(),"first room");All(3,22264);All(4,minions);Check(w.getDoor(24230005)!.isOpen(),"second room");
        var stones=w.getNpcs(32324);Same(6,stones.Count,"monoliths");for(int round=0;round<6&&w.getStatus()==4;round++)foreach(var n in stones)if(n.Present){t.W.Activate();script.notifyFirstTalk(n,a.World);}
        Same(5,w.getStatus(),"monoliths in order");All(6,minions);Check(w.getDoor(24230003)!.isOpen(),"third room");All(7,minions);Check(w.getDoor(24230004)!.isOpen(),"fourth room");
        for(int row=0;row<7;row++){var n=Living(w,22402).Where(n=>!n.isInvul()&&Math.Abs(n.getSpawn()!.getLocation().getY()-(179280-125*row))<10).First();Kill(t,n,a);Check(w.getDoor(24230007+row)!.isOpen(),"wall "+row);}
        Same(8,w.getStatus(),"columns");All(9,minions);Check(w.getDoor(24230006)!.isOpen(),"fifth room");int[] samples=[18371,18372,18373,18374,18375,18376,18377];
        DarkCloudMansion.DMCRoom Row()=>w.getParameters().getObject<DarkCloudMansion.DMCRoom>("FifthRoom")!;var before=Row();Same(7,before.npcList.Count,"samples");Same(3,before.npcList.Count(m=>m.status==1),"real ones");
        var fake=before.npcList.First(m=>m.status!=1).npc;Hit(t,fake,a,1);t.Run(5_000);Same(1,Living(w,samples).Length,"a wrong choice: the others vanish");Kill(t,fake,a);t.Run(7_000);Check(Row()!=before&&Living(w,samples).Length==7,"seven new ones");
        foreach(var m in Row().npcList.Where(m=>m.status==1).ToArray()){Hit(t,m.npc,a,1);t.Run(2_000);}
        Same(10,w.getStatus(),"the three real ones");var truth=w.getNpc(32291)!;t.W.Activate();script.notifyFirstTalk(truth,a.World);Same(1L,Bag(a,9690),"crystal");Talk(t,truth,a);t.Run(1000);Same(0,a.World.InstanceId,"out");
    }
    static void Garden()
    {
        var t=TestWorld.With(typeof(NornilsGarden));var guard=t.Npc(32330);var all=Squad(t,2,18,guard);var a=all[0];var script=t.Script<NornilsGarden>();void Greet(){t.W.Activate();foreach(var s in all)script.notifyFirstTalk(guard,s.World);}
        Greet();Ask(t,"enter_instance",guard,a);Same(0,a.World.InstanceId,"alone");foreach(var s in all)t.W.Leave(s.World);
        all=[t.Join("Kama",18,guard,123),t.Join("Kamo",18,guard,124)];a=all[0];foreach(var s in all){s.Toughness=900_000_000;s.Hp=s.MaxHp;}
        TestWorld.Party(all);Greet();Ask(t,"enter_instance",guard,a);Same(0,a.World.InstanceId,"without the quest");foreach(var s in all)s.Q.P.Stages[179]=1;Ask(t,"enter_instance",guard,a);var w=Inside(a);Same(11,w.getTemplateId(),"garden");
        Check(all.All(s=>s.World.InstanceId==w.getId()),"both inside");foreach(var s in all)s.World.setInvul(true);
        var first=w.getParameters().getObject<Npc>("first_npc")!;int crowd=Living(w).Length;Hit(t,first,a,1);Same(crowd+4,Living(w).Length,"an ambush");
        var keeper=Living(w,18356);if(keeper.Length>0){Kill(t,keeper[0],a);Check(w.getDoor(16200024)!.isOpen(),"its gate");Same(1,Drops(t,9707),"its key");}
        crowd=Living(w).Length;Kill(t,Living(w,18355)[0],a);Same(crowd-1+8,Living(w).Length,"second ambush");
        foreach(var (id,need,door) in new[]{(32260,3,16200014),(32261,3,16200015),(32262,4,16200016)})
        {
            var n=w.getNpc(id)!;Talk(t,n,a);Ask(t,id+"-02.html",n,a);Ask(t,"check",n,a);Check(!w.getDoor(door)!.isOpen(),"unanswered");for(int i=0;i<need;i++)Ask(t,"1",n,a);Ask(t,"check",n,a);Check(w.getDoor(door)!.isOpen(),"gate of "+id);
        }
        var jar=Living(w,18478);if(jar.Length>0){int herbs=Drops(t,8600)+Drops(t,8601)+Drops(t,8602);for(int i=0;i<Math.Min(8,jar.Length);i++)Hit(t,jar[i],a,1);Check(jar[0].isDead(),"jar breaks");Check(Drops(t,8600)+Drops(t,8601)+Drops(t,8602)>herbs,"herbs");}
        var last=w.getNpc(32258)!;Ask(t,"exit",last,a);t.Run(1000);Same(0,a.World.InstanceId,"out");Check(Near(a.World,-74058,52040),"exit");
    }
}
