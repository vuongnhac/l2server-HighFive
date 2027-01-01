using HighFiveWorld;
using Clan=HighFiveQuests.Clan;

internal static partial class WorldPortChecks
{
    static HighFiveQuests.Siege Field3(TestWorld t)=>t.W.Clans.getCastleById(3)!.getSiege();
    static HighFiveWorld.Siege War(TestWorld t,int id=3){t.W.Activate();return CastleManager.getInstance().getCastleById(id)!.getSiege();}
    static HighFiveWorld.Location Spot(ZoneId mark,ResidenceZone inside)
    {
        foreach(var z in ZoneManager.getInstance().All.Where(z=>z.Marks.Contains(mark)))
            for(int i=0;i<20;i++){var at=z.getRandomPoint();for(int h=-3600;h<=-1500;h+=300){var p=new HighFiveWorld.Location(at.getX(),at.getY(),h);if(z.isInsideZone(p)&&inside.isInsideZone(p))return p;}}
        throw new InvalidDataException("no place "+mark);
    }
    static bool Cast(Seat s,int skill)=>s.Send(ClientPackets.REQUEST_MAGIC_SKILL_USE,skill,0,(byte)0);
    /// <summary>Oaks hold Giran, Elms and Firs attack. The battle has just begun.</summary>
    static (TestWorld T,Seat Lord,Clan Oaks,Seat Rival,Clan Elms,Seat Third,Clan Firs) Battle(bool owned=true)
    {
        var t=TestWorld.With();var (a,own)=House(t,"Anna","Oaks");if(owned)own.Castle=3;var (b,two)=House(t,"Bert","Elms");var (d,three)=House(t,"Dora","Firs");
        War(t).Plan();Field3(t).NextUnix=(int)(GameWorld.Millis/1000)+3*86400;foreach(var s in new[]{b,d})s.Send(ClientPackets.REQUEST_JOIN_SIEGE,3,1,1);
        Same(2,Field3(t).Attackers.Count,"registered");Field3(t).NextUnix=(int)(GameWorld.Millis/1000)+5;t.Run(8000);foreach(var s in new[]{a,b,d})s.Turn();
        Check(War(t).isInProgress(),"begins at its hour");return (t,a,own,b,two,d,three);
    }
    static void Sieges()
    {
        Add("SiegeDate","every castle is fought over on a Sunday while the seals are valid, every second week",()=>
        {
            for(int day=0;day<60;day++)
            {
                var from=new DateTimeOffset(2026,12,1,17,30,0,TimeSpan.FromHours(7)).AddDays(day);
                foreach(int castle in new[]{1,2,3,9})
                {
                    var at=DateTimeOffset.FromUnixTimeSeconds(SiegeCalendar.Next(castle,from.ToUnixTimeMilliseconds()));var local=at.LocalDateTime;
                    Check(local.DayOfWeek==DayOfWeek.Sunday&&local.Hour==(castle==2?20:16)&&at>from&&at<from.AddDays(22)&&HighFiveQuests.SevenSigns.ValidAt(local),$"{from} {castle} {at}");
                }
            }
        });
        Add("SiegeDate","registration closes a day before, unanswered defenders are dropped and everything is saved",()=>
        {
            var t=TestWorld.With();var (a,own)=House(t,"Anna","Oaks");own.Castle=3;var (b,two)=House(t,"Bert","Elms");var (d,three)=House(t,"Dora","Firs");War(t).Plan();var s=Field3(t);
            Check(s.NextUnix>GameWorld.Millis/1000,"has a date");Check(t.W.Save.Castles[3].SiegeAt==s.NextUnix,"saved date");s.NextUnix=(int)(GameWorld.Millis/1000)+86400+20;
            b.Send(ClientPackets.REQUEST_JOIN_SIEGE,3,1,1);d.Send(ClientPackets.REQUEST_JOIN_SIEGE,3,0,1);Check(s.Attackers.Contains(two.Id)&&s.Volunteers.Contains(three.Id),"both registered");
            var again=new TestWorld(_=>false,System.Text.Json.JsonSerializer.Deserialize<WorldSave>(System.Text.Json.JsonSerializer.Serialize(t.W.Save)));War(again).Plan();
            Check(Field3(again).Attackers.Contains(two.Id)&&Field3(again).Volunteers.Contains(three.Id)&&Field3(again).NextUnix==s.NextUnix,"after a restart");
            t.Run(30_000);b.Turn();Check(s.Volunteers.Count==0&&s.Attackers.Contains(two.Id)&&War(t).RegistrationOver,"closed");Check(Said(b,SystemMessageId.THE_REGISTRATION_TERM_FOR_S1_HAS_ENDED),"announced");
        });
        Add("SiegeDate","without attackers it is called off, the lord is rewarded and a new date follows",()=>
        {
            var t=TestWorld.With();var (a,own)=House(t,"Anna","Oaks");own.Castle=3;War(t).Plan();var s=Field3(t);int old=s.NextUnix=(int)(GameWorld.Millis/1000)+3;t.Run(5000);a.Turn();
            Check(!War(t).isInProgress()&&s.NextUnix>old&&own.BloodAlliances==1&&Said(a,SystemMessageId.S1_S_SIEGE_WAS_CANCELED_BECAUSE_THERE_WERE_NO_CLANS_THAT_PARTICIPATED),"called off");Check(!War(t).RegistrationOver,"registration opens again");
        });
        Add("SiegeBattle","towers, guards and gates belong to the defenders; only attackers may strike them",()=>
        {
            var (t,a,own,b,two,d,_)=Battle();t.W.Activate();
            var tower=t.Npcs(13002);Same(3,tower.Count,"life towers");Same(3,War(t).getControlTowerCount(),"counted");Same(2,t.Npcs(13004).Count,"flame towers");
            Check(tower[0].isAutoAttackable(b.World)&&!tower[0].isAutoAttackable(a.World),"attackers only");
            double hp=tower[0].getCurrentHp();tower[0].reduceCurrentHp(50,a.World,null);Same(hp,tower[0].getCurrentHp(),"the lord cannot harm it");
            foreach(var n in tower){n.reduceCurrentHp(1e9,b.World,null);t.Run(300);}Same(0,War(t).getControlTowerCount(),"all fallen");Same(3,t.Npcs(13003).Count,"wrecks");
            a.Walk(War(t).getCastle().getResidenceZone().getSpawnLoc()!);t.Run(300);a.World.doDie(null);a.Turn();var die=Last(a,ServerPackets.DIE);Same(1,BitConverter.ToInt32(die,13),"may return to the castle");
            t.W.Activate();Check(HighFiveWorld.Siege.NoReturn(a.World)==SystemMessageId.THE_GUARDIAN_TOWER_HAS_BEEN_DESTROYED_AND_RESURRECTION_IS_NOT_POSSIBLE,"no resurrection without towers");
            a.Send(ClientPackets.REQUEST_RESTART_POINT,2);t.Run(500);a.Turn();Check(!a.Game.Dead&&War(t).getCastle().getResidenceZone().isInsideZone(a.World),"back in the castle");
        });
        Add("SiegeBattle","headquarters: where, what they cost, who returns there, and that they can be destroyed",()=>
        {
            var (t,a,own,b,two,d,three)=Battle();t.W.Activate();var zone=War(t).getCastle().Zone;var camp=Spot(ZoneId.HQ,zone);
            Check(b.World.getKnownSkill(247)!=null&&b.World.getKnownSkill(246)!=null,"a leader knows the siege skills");Give(b,2131,700);
            b.Walk(War(t).getCastle().getResidenceZone().getSpawnLoc()!);b.Turn();Cast(b,247);t.Run(6000);Same(0,t.Npcs(35062).Count,"not in the castle");Same(700L,Has(b,2131),"nothing paid");
            b.Walk(camp);b.Turn();Cast(b,247);t.Run(6000);b.Turn();Same(1,t.Npcs(35062).Count,"camp");Same(400L,Has(b,2131),"paid");
            Give(d,2131,300);d.Walk(camp);d.Turn();Cast(d,247);t.Run(6000);Same(1,t.Npcs(35062).Count,"not beside another");
            b.Walk(War(t).getCastle().getResidenceZone().getSpawnLoc()!);t.Run(300);b.World.doDie(null);b.Turn();b.Send(ClientPackets.REQUEST_RESTART_POINT,4);t.Run(500);b.Turn();Check(!b.Game.Dead&&b.World.calculateDistance2D(camp)<300,"returns to the camp");
            var flag=t.Npcs(35062).Single();flag.reduceCurrentHp(5,a.World,null);t.Run(300);b.Turn();Check(Said(b,SystemMessageId.YOUR_BASE_IS_BEING_ATTACKED),"warned");
            flag.reduceCurrentHp(1e9,a.World,null);t.Run(500);t.W.Activate();Check(War(t).CampOf(two)==null&&HighFiveWorld.Siege.Choices(b.World)[2]==0,"gone");
        });
        Add("SiegeBattle","engraving crowns a new lord, the old one becomes an attacker, and time decides",()=>
        {
            var (t,a,own,b,two,d,three)=Battle();var c=War(t).getCastle();own.Reputation=5000;t.W.Activate();var seal=Put(t,35147,new HighFiveWorld.Location(117950,145096,-2544));
            Cast(b,246);t.Run(185_000);Same(3,own.Castle,"nothing aimed at");b.Walk(new HighFiveWorld.Location(117930,145096,-2544));b.Turn();b.World.setTarget(seal);a.Packets.Clear();
            b.Send(ClientPackets.ACTION,seal.getObjectId(),0,0,0,(byte)0);Cast(b,246);a.Turn();Check(Said(a,SystemMessageId.THE_OPPOSING_CLAN_HAS_STARTED_TO_ENGRAVE_THE_HOLY_ARTIFACT),"defenders are warned");
            // The castle guard would cut down a lone leader, who stands here without the clan that would shield them.
            b.World.setInvul(true);void Hold(int ms)=>t.Run(ms);
            Hold(100_000);Same(3,own.Castle,"takes three minutes");Hold(85_000);b.Turn();Check(two.Castle==3&&own.Castle==0,"new lord");Check(War(t).isInProgress()&&War(t).checkIsAttacker(own)&&War(t).checkIsDefender(two)&&War(t).checkIsAttacker(three),"sides");
            Same(3,War(t).getControlTowerCount(),"towers stand again");Check(b.World.getKnownSkill(844)!=null,"castle skills");
            Field3(t).EndsAt=GameWorld.Now+1000;t.Run(3000);b.Turn();Check(!War(t).isInProgress()&&two.Castle==3,"kept to the end");Same(1500,two.Reputation,"won");Same(2000,own.Reputation,"lost");
            Check(t.Npcs(13002).Count==0&&Field3(t).Attackers.Count==0&&Field3(t).NextUnix>GameWorld.Millis/1000,"cleared, next date");Same(0,two.BloodAlliances,"no reward for a new lord");
        });
        Add("SiegeBattle","the only attacker of an empty castle ends the siege; a lord who holds out is rewarded",()=>
        {
            var (t,a,own,b,two,d,three)=Battle(false);Field3(t).Attackers.Remove(three.Id);var seal=Put(t,35147,new HighFiveWorld.Location(117950,145096,-2544));
            War(t).Engrave(two,seal);t.Run(2000);Check(two.Castle==3&&!War(t).isInProgress(),"over at once");Same(1500,two.Reputation,"points");
            var x=Battle();Field3(x.T).EndsAt=GameWorld.Now+1000;x.T.Run(3000);Check(x.Oaks.Castle==3&&x.Oaks.BloodAlliances==1&&x.Oaks.Reputation==750,"held");
        });
        Add("SiegeBattle","those who fight earn fame, bystanders are sent away",()=>
        {
            var (t,a,own,b,two,_,_)=Battle();Check(b.World.getLevel()>=40,"old enough");b.World.P.Profession=2;var camp=Spot(ZoneId.HQ,War(t).getCastle().Zone);b.Walk(camp);t.Run(290_000,1000);b.Turn();Same(0,b.World.getFame(),"not yet");t.Run(20_000,1000);Same(125,b.World.getFame(),"after five minutes");
            t.Run(280_000,1000);b.Walk(Giran);t.Run(30_000,1000);Same(125,b.World.getFame(),"leaving starts anew");
        });
    }
}
