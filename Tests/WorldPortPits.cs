using HighFiveWorld;
using M=SystemMessageId;

/// <summary>Kratei's Cube and the Underground Coliseum.</summary>
internal static partial class WorldPortChecks
{
    static void Shut(TestWorld t,Seat a,Seat by){t.W.Activate();Check(!a.World.isDead(),"still standing");a.World.setInvul(false);a.World.reduceCurrentHp(a.World.getMaxHp()*5d+a.World.getMaxCp(),by.World,null);Check(a.World.isDead(),"fallen");}
    static void Pits()
    {
        Add("Cube","sign up, three minutes, points for monsters and players, back after ten seconds, the prizes",()=>
        {
            var t=TestWorld.With();var hall=CubeHall.Own;var entry=At(-70586,-71062,-1416);if(World.getNpc(32503)==null)Put(t,32503,entry);var host=World.getNpc(32503)!;hall.Open();
            var a=new Seat(t,"Anna",72,entry);var b=new Seat(t,"Bert",73,entry);var c=new Seat(t,"Cleo",74,entry);var d=new Seat(t,"Dora",40,entry);Seat[] all=[a,b,c,d];Pass(t,500,all);
            Check(Visit(t,a,host).Contains("SeeList")&&Click(a,host,"SeeList").Contains("Register 1"),"pages");Visit(t,d,host);Check(!Click(d,host,"SeeList").Contains("Register 1"),"too young");
            foreach(var s in new[]{a,b,c}){Visit(t,s,host);Click(s,host,"SeeList");Click(s,host,"Register 1");}var m=hall.Match(1)!;Same(3,m.Next.Count,"listed");Check(a.World.isRegisteredOnEvent(),"bound");
            Visit(t,a,host);Click(a,host,"SeeList");Check(Click(a,host,"Register 2").Contains("range"),"wrong cube");Visit(t,c,host);Check(Click(c,host,"Cancel").Contains("canceled")&&m.Next.Count==2,"changed the mind");
            t.Run(hall.Closes-GameWorld.Millis+1000);Check(!hall.Registering,"closed");a.Walk(host);b.Walk(host);Visit(t,c,host);Click(c,host,"SeeList");Check(Click(c,host,"Register 1").Contains("ended"),"too late");
            Pass(t,180_000,a,b);Same(2,m.Inside.Count,"called");Check(!m.Playing&&a.World.calculateDistance2D(At(-87200,-16400,-8320))<400,"in the room before the cube");
            Pass(t,12_000,a,b);Check(m.Playing&&!a.World.canStandUp(),"on");Same(25,t.Npcs(18601).Count,"watchers");foreach(var s in new[]{a,b})s.World.setInvul(true);Check(a.World.Effects.getBuffInfoBySkillId(1204)!=null,"blessings");string Ways()=>string.Concat(Enumerable.Range(17150007,88).Select(i=>DoorData.getInstance().getDoor(i)?.isOpen()==true?'1':'0'));string ways=Ways();Check(ways.Contains('1')&&ways.Contains('0'),"some doors are open");
            Pass(t,26_000,a,b);Check(ways!=Ways(),"doors turn");Pass(t,6_000,a,b);Same(25,t.Npcs(18602).Count,"watchers turn");
            Shut(t,b,a);Same(3,m.Board.Score(a.World.Q),"three for a player");b.Turn();Same(0,BitConverter.ToInt32(Last(b,ServerPackets.DIE),5),"nowhere else to go");b.Send(ClientPackets.REQUEST_RESTART_POINT,0);t.Run(200);b.Turn();Check(b.World.isDead(),"has to wait");
            Pass(t,11_000,a,b);Check(!b.World.isDead()&&b.World.calculateDistance2D(At(-87200,-16400,-8320))<400,"in the waiting room");Check(b.World.Effects.getBuffInfoBySkillId(1204)==null,"stripped");
            var gate=World.getNpc(32504)??Put(t,32504,At(-87148,-16396,-8336));Visit(t,b,gate);Click(b,gate,"TeleToArena");Pass(t,300,b);Check(b.World.Effects.getBuffInfoBySkillId(1204)!=null&&b.World.calculateDistance2D(gate)>1000,"back in");
            for(int i=0;i<70;i++)m.Board.addPoints(a.World.Q,false);Same(73,m.Board.Score(a.World.Q),"one for a monster");
            Check(hall.Registering||m.Playing,"on it goes");long xp=a.World.P.Xp;Pass(t,1_200_000,a,b);Check(!m.Playing&&m.Inside.Count==0,"over");
            // 73*0.05*(1+2/1*0.04) = 3
            Same(xp+5400,a.World.P.Xp,"experience");Same(3L,Has(a,13067),"tokens");Same(0L,Has(b,13067),"nothing below ten points");Check(a.World.calculateDistance2D(At(-70381,-70937,-1428))<300&&!a.World.isRegisteredOnEvent()&&a.World.canStandUp(),"outside, free");Same(0,t.Npcs(18601).Count+t.Npcs(18602).Count,"no watchers");
        });
        Add("Coliseum","two parties, closed rooms, towers that raise, victory and fame, the winner stays",()=>
        {
            int size=UndergroundColiseumConfig.UC_PARTY_SIZE;UndergroundColiseumConfig.UC_PARTY_SIZE=2;
            try
            {
                Same(new DateTimeOffset(new DateTime(2027,1,1,21,0,0)).ToUnixTimeMilliseconds(),Cron.Next("0 21 * * 5,6,7",new DateTimeOffset(new DateTime(2026,12,31,22,0,0)).ToUnixTimeMilliseconds()),"Friday at nine");
                var t=TestWorld.With();var pits=Coliseum.Own;pits.Open();var door=At(-84640,-45360,-10728);var host=World.getNpc(32513)??Put(t,32513,door);var all=new[]{"Anna","Bert","Cleo","Dora","Emma","Finn"}.Select(n=>new Seat(t,n,45,door)).ToArray();foreach(var s in all)s.World.setPlayerClass(2);
                foreach(var s in all)s.Walk(door);Pass(t,300,all);Band(0,all[0],all[1]);Band(0,all[2],all[3]);Band(0,all[4],all[5]);t.W.Activate();
                string Say(Seat s,string words){Visit(t,s,host);return Click(s,host,words);}
                {string no=Say(all[0],"register 1");Check(pits.Started||pits.Pits[0].Queue.Count==0&&no.Length>50,"closed on other days: "+no);};t.W.Activate();if(!pits.Started)pits.Switch(true);var pit=pits.Pits[0];
                Say(all[1],"register 1");Same(0,pit.Queue.Count,"leaders only");Say(all[0],"register 1");Same(1,pit.Queue.Count,"in the queue");Check(Say(all[0],"listTeams 1").Contains("Anna;Bert;"),"listed");Check(Say(all[0],"register 1").Length>0&&pit.Queue.Count==1,"once");
                Say(all[0],"cancel");Same(0,pit.Queue.Count,"withdrawn");
                foreach(int i in new[]{0,2,4})Say(all[i],"register 1");Pass(t,500,all);Check(pit.Busy&&pit.Queue.Count==1,"two are called, one waits");foreach(var s in all)s.Walk(host);Pass(t,61_000,all);
                Check(all[0].World.PitState==1&&all[0].World.getTeam()==Team.RED&&all[2].World.getTeam()==Team.BLUE,"sides");Same(2,t.Npcs(18539).Count,"towers");Check(all[0].World.calculateDistance2D(all[2].World)<200,"first pair in one room");
                Check(!DoorData.getInstance().getDoor(17160037)!.isOpen(),"closed room");Check(all[0].World.isAutoAttackable(all[2].World)&&!all[0].World.isAutoAttackable(all[1].World),"foes");
                Shut(t,all[2],all[0]);Check(DoorData.getInstance().getDoor(17160037)!.isOpen()&&all[0].World.PitState==2,"doors open");Same(1,pit.Teams[0].Kills,"counted");all[0].Turn();Same(1,BitConverter.ToInt32(LastEx(all[0],ServerPackets.EX_PVP_MATCH_USER_DIE),0),"shown");
                all[2].Send(ClientPackets.REQUEST_RESTART_POINT,0);Pass(t,200,all);Check(all[2].World.isDead(),"no way out");Pass(t,10_500,all);Check(!all[2].World.isDead()&&all[2].World.calculateDistance2D(pit.Teams[1].At)<200,"the tower raises");
                var tower=pit.Teams[1].Tower!;tower.reduceCurrentHp(100,all[2].World,null);Same((double)tower.getMaxHp(),tower.getCurrentHp(),"not by its own");tower.reduceCurrentHp(tower.getMaxHp()*2d,all[0].World,null);Check(pit.Teams[1].Tower==null,"tower falls");
                Shut(t,all[2],all[0]);Shut(t,all[3],all[1]);Check(pit.Teams[0].Fate==PitTeam.Result.WON,"won");Same(20,all[0].World.getFame(),"fame");Pass(t,1000,all);
                Check(!all[2].World.isDead()&&all[2].World.PitState==0&&all[2].World.calculateDistance2D(host)<1500,"brought back");Check(all[2].World.Q.Group!.Squad==null,"free to go");
                Check(pit.Busy&&pit.Teams[1].Squad?.Members.Contains(all[4].World)==true,"the next party");foreach(var s in all)s.Walk(host);Pass(t,61_000,all);Check(all[4].World.PitState==1&&pit.Teams[0].Kills==0,"next match");
                Shut(t,all[4],all[1]);Pass(t,600_000,all);Same(41,all[0].World.getFame(),"more for a second win");Same(2,t.W.Save.Coliseum.Best[1].Wins,"on the board");Check(!pit.Busy&&all[0].World.PitState==0&&all[0].World.Q.Group!.Squad==null,"nobody left to fight");
            }
            finally{UndergroundColiseumConfig.UC_PARTY_SIZE=size;}
        });
    }
}
