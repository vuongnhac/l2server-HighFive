using HighFiveQuests;
using HighFiveWorld;
using M=SystemMessageId;

/// <summary>Hired guards of the castles, and what players leave standing in the world.</summary>
internal static partial class WorldPortChecks
{
    static void Hired()
    {
        Add("Mercenaries","the lord posts guards, takes a ticket back, they stay over a restart and fight one siege",()=>
        {
            var t=TestWorld.With();var c=CastleManager.getInstance().getCastleById(1)!;Mercenaries.Own.Open();
            var row=ResidenceData.Guards[1].First(r=>c.Zone.isInsideZone(int.Parse(r[2]),int.Parse(r[3]),int.Parse(r[4])));var at=At(int.Parse(row[2]),int.Parse(row[3]),int.Parse(row[4]));
            var (a,clan)=House(t,"Anna","Lords");clan.Castle=1;a.Walk(at);var b=new Seat(t,"Bert",80,at);Pass(t,1500,a,b);Same(clan.Id,c.getOwnerId(),"owner");
            t.W.Signs.OverrideTime=Contest.AddSeconds(5);var plain=Give(a,3960,9);bool Refused(Seat s,ItemStack i,M why){long had=i.Count;s.Packets.Clear();UseIt(s,i);Pass(t,250,s);return Told(s,why)&&i.Count==had;}
            Check(Refused(a,plain,M.THIS_MERCENARY_CANNOT_BE_POSITIONED_ANYMORE),"not while the sides compete");t.W.Signs.OverrideTime=Contest.AddSeconds(MONDAY);Check(t.W.Signs.isSealValidationPeriod(),"validation");
            Check(Refused(a,Give(a,6115,1),M.THIS_MERCENARY_CANNOT_BE_POSITIONED_ANYMORE),"guards of Dawn need Dawn's seal");Check(Refused(a,Give(a,3973,1),M.MERCENARIES_CANNOT_BE_POSITIONED_HERE),"a ticket for Dion");
            Check(Refused(b,Give(b,3960,1),M.YOU_DO_NOT_HAVE_THE_AUTHORITY_TO_POSITION_MERCENARIES),"not the lord");
            a.Packets.Clear();UseIt(a,plain);Pass(t,250,a);Same(8L,plain.Count,"used");Check(Told(a,M.PLACE_S1_IN_THE_CURRENT_LOCATION_AND_DIRECTION_DO_YOU_WISH_TO_CONTINUE),"placed");Same(1,t.Npcs(35010).Count(n=>n.Present),"shows himself");Pass(t,3500,a);Same(0,t.Npcs(35010).Count(n=>n.Present),"for three seconds");
            Check(Refused(a,plain,M.POSITIONING_CANNOT_BE_DONE_HERE_BECAUSE_THE_DISTANCE_BETWEEN_MERCENARIES_IS_TOO_SHORT),"too close");
            for(int i=1;i<5;i++){a.Walk(At(at.getX()+i*60,at.getY(),at.getZ()));UseIt(a,plain);Pass(t,250,a);}Same(4L,plain.Count,"five of a kind");a.Walk(At(at.getX()+360,at.getY(),at.getZ()));Check(Refused(a,plain,M.THIS_MERCENARY_CANNOT_BE_POSITIONED_ANYMORE),"no more");
            DroppedItem[] Lying()=>t.W.Objects.Values.OfType<DroppedItem>().Where(i=>i.Present&&i.getId()==3960).ToArray();Same(5,Lying().Length,"tickets on the ground");
            var one=Lying().MinBy(i=>i.calculateDistance3D(at))!;b.Walk(one);a.Walk(one);Pass(t,600,a,b);b.Packets.Clear();b.Send(ClientPackets.ACTION,one.ObjectId,0,0,0,(byte)0);Pass(t,600,a,b);Check(one.Present&&Told(b,M.S1_2),"nobody else takes them");
            a.Send(ClientPackets.ACTION,one.ObjectId,0,0,0,(byte)0);Pass(t,600,a,b);Check(!one.Present&&c.Data.Hired.Count==4,"dismissed");Same(5L,a.World.P.Bag.GetValueOrDefault(3960),"ticket back");
            t.Run(700_000,5000);Same(4,Lying().Length,"they do not rot");
            t=Restart(t);t.W.Activate();Mercenaries.Own.Open();c=CastleManager.getInstance().getCastleById(1)!;Same(4,Lying().Length,"after a restart");
            // The save of the test has no clans, so the lord is crowned again.
            (a,clan)=House(t,"Anna","Lords");clan.Castle=1;a.Walk(at);Pass(t,1500,a);t.W.Activate();Siege(t,c,true);
            Same(4,t.Npcs(35010).Count(n=>n.Present),"they stand");Same(0,Lying().Length,"tickets are gone");Check(!t.W.Objects.Values.OfType<HighFiveWorld.Npc>().Any(n=>n.Present&&n.getId().ToString()==row[1]),"the garrison of the kingdom stays away");
            var guard=t.Npcs(35010).First();a.Walk(guard);Pass(t,12_000,a);Check(guard.getHating(a.World)<=0,"spares the lord");Slay(t,guard,a);t.Run(30_000,500);Same(3,t.Npcs(35010).Count(n=>n.Present&&!n.isDead()),"the fallen stay down");
            Siege(t,c,false);Same(0,t.Npcs(35010).Count(n=>n.Present),"home");Same(0,c.Data.Hired.Count,"service over");
        });
        Add("Nevit","half a minute of hunting is a hundredth, a full measure blesses for three minutes, towns pause it, mornings renew it",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",60,Steppe);Pass(t,500,a);var p=a.World;Check(LastEx(a,ServerPackets.EX_NAVIT_ADVENT_POINT_INFO).Length==4,"shown at login");
            int before=p.P.NevitPoints;t.W.Activate();p.Learn(100,0);Pass(t,10_000,a);Same(before,p.P.NevitPoints,"not yet");p.Learn(100,0);Pass(t,21_000,a);Same(before+72,p.P.NevitPoints,"one percent");Same(30,p.P.NevitTime,"half a minute");Pass(t,40_000,a);Same(30,p.P.NevitTime,"no hunt, no time");
            t.W.Activate();p.P.Vitality=1;double plain=p.VigourRate;p.P.NevitPoints=7190;a.Packets.Clear();p.Learn(100,0);Pass(t,31_000,a);Check(Nevit.Blesses(p)&&p.P.NevitPoints==0,"blessed");Check(p.VigourRate>plain&&p.VigourRate==RatesConfig.RATE_VITALITY_LEVEL_4,"full vitality");
            Same(180,BitConverter.ToInt32(LastEx(a,ServerPackets.EX_NAVIT_ADVENT_EFFECT),0),"three minutes");Check((p.Effects.SpecialMask&0x80000)!=0,"glows");t.W.Activate();Same(0L,p.DeathLoss(p,false),"death takes nothing");
            int tired=p.P.Vitality;p.updateVitalityPoints(-50,true,true);Check(p.P.Vitality>tired,"fights refresh");Nevit.Gone(p);Check(p.P.NevitLeft>150&&!Nevit.Blesses(p),"kept while away");Nevit.Entered(p);Check(Nevit.Blesses(p),"goes on");
            Pass(t,185_000,a);Check(!Nevit.Blesses(p)&&(p.Effects.SpecialMask&0x80000)==0,"over");t.W.Activate();Check(p.DeathLoss(p,false)>0,"death costs again");
            int time=p.P.NevitTime;p.Learn(100,0);a.Walk(Giran);Pass(t,35_000,a);Same(time,p.P.NevitTime,"towns pause it");
            t.W.Activate();p.P.NevitTime=14400;a.Walk(Steppe);Pass(t,500,a);p.Learn(100,0);Check(p.Hunt==null,"four hours a day");p.P.NevitDay-=86400000;Nevit.Renew(p);Same(0,p.P.NevitTime,"a new day");
        });
        Add("Decoy","the likeness looks like its owner, draws monsters, and vanishes with the owner",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",60,Steppe);var b=new Seat(t,"Bert",60,Steppe);Pass(t,500,a,b);int kind=Zone.Types.Values.Where(x=>x.Kind=="Monster"&&x.Level==60&&x.Hostile&&x.Attackable&&x.SkillRows.Length<14).Select(x=>x.Id).Min();var wolf=Put(t,kind,Steppe,80);t.W.Activate();b.Packets.Clear();
            SkillData.getInstance().getSkill(525,3)!.applyEffects(a.World,a.World);var d=a.World.getDecoy();Check(d!=null&&d.Present&&d.getId()==13073,"stands");Pass(t,300,a,b);
            Check(b.Packets.Any(x=>x[0]==(byte)ServerPackets.CHAR_INFO&&BitConverter.ToInt32(x,17)==d!.ObjectId&&x.AsSpan().IndexOf(System.Text.Encoding.Unicode.GetBytes("Anna"))>0),"looks like Anna");Check(!d!.isAutoAttackable(a.World)&&!d.isAutoAttackable(b.World),"as safe as its owner");
            Pass(t,4500,a,b);Check(wolf.getHating(d)>=5657,"provoked "+wolf.getHating(d));double hp=d.getCurrentHp();Pass(t,6000,a,b);/* a run of misses is no failure */for(int i=0;i<5&&d.Present&&d.getCurrentHp()>=hp;i++)Pass(t,1000,a,b);Check(d.getCurrentHp()<hp,$"bitten instead {kind} {hp} {wolf.getAI().getIntention()} {wolf.Target==d} {wolf.calculateDistance2D(d)} max {d.getMaxHp()} inv {d.isInvul()} atk {wolf.getPAtk()} def {d.getPDef()} pack {string.Join(",",b.Packets.Where(x=>x.Length>9&&BitConverter.ToInt32(x,1)==wolf.ObjectId).Select(x=>x[0]))} dis {wolf.isAttackingDisabled()} geo {GeoEngine.getInstance().canSeeTarget(wolf,d)} range {wolf.T.Range}");Pass(t,12_000,a,b);Check(!d.Present&&a.World.getDecoy()==null,"twenty seconds");
            t.W.Activate();SkillData.getInstance().getSkill(525,3)!.applyEffects(a.World,a.World);d=a.World.getDecoy()!;d.doDie(wolf);Check(a.World.getDecoy()==null,"slain");SkillData.getInstance().getSkill(525,3)!.applyEffects(a.World,a.World);d=a.World.getDecoy()!;t.W.Leave(a.World);Check(!d.Present,"leaves with the owner");
        });
        Add("Symbols","seals on the ground work: friends are strengthened, foes cursed, and they fade",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",80,Steppe);var b=new Seat(t,"Bert",80,Steppe);var c=new Seat(t,"Cleo",80,Steppe);Band(0,a,b);Pass(t,500,a,b,c);t.W.Activate();c.World.updatePvPStatus();
            void Use(int id)=>SkillData.getInstance().getSkill(id,1)!.applyEffects(a.World,a.World);bool Under(Creature who,int id)=>who.Effects.getBuffInfoBySkillId(id)!=null;
            Use(454);Same(1,t.Npcs(13018).Count,"symbol");Pass(t,5500,a,b,c);Check(Under(a.World,5123)&&Under(b.World,5123)&&!Under(c.World,5123),"defends the party");b.Walk(At(Steppe.getX()+2000,Steppe.getY(),Steppe.getZ()));Pass(t,8000,a,b,c);Check(!Under(b.World,5123)&&Under(a.World,5123),"only near it");
            Pass(t,110_000,a,b,c);Same(0,t.Npcs(13018).Count(n=>n.Present),"two minutes");
            var wolf=Put(t,20120,At(Steppe.getX()+500,Steppe.getY(),Steppe.getZ()));t.W.Activate();a.World.Spot=At(Steppe.getX()+500,Steppe.getY(),Steppe.getZ());Use(1422);var seal=t.Npc(13028);Check(seal.calculateDistance2D(wolf)<100,"where it was thrown");Pass(t,2500,a,b,c);
            Check(Under(wolf,5145)&&!Under(a.World,5145)&&!Under(c.World,5145),"curses the monster alone");c.World.updatePvPStatus();c.Walk(wolf);Pass(t,2500,a,b,c);Check(Under(c.World,5145)&&a.World.Flagged,"and whoever fights");Pass(t,12_000,a,b,c);Check(!seal.Present,"fifteen seconds");
        });
        Add("QuestMonsters","others see, wound and are bitten by what a quest called up; the quest and the loot stay with its character",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",60,Steppe);var b=new Seat(t,"Bert",60,Steppe);var far=new Seat(t,"Cleo",60,At(Steppe.getX()+9000,Steppe.getY(),Steppe.getZ()));Pass(t,500,a,b,far);a.World.setInvul(true);b.World.setInvul(true);
            int kind=Zone.Types.Values.Where(x=>x.Kind=="Monster"&&x.Level==60&&x.Hostile&&x.Attackable&&x.Aggro==0&&x.SkillRows.Length<14).Select(x=>x.Id).Min();b.Packets.Clear();
            t.W.Activate();var beast=a.World.Q.Session!.Spawn(kind,new(Steppe.getX()+60,Steppe.getY(),Steppe.getZ()),false,0);Pass(t,600,a,b,far);var own=a.Game.OwnField.Single(m=>m.T.Id==kind);
            var image=b.World.Visible.Keys.OfType<Mirage>().Single();Check(image.Mob==own&&!a.World.Visible.ContainsKey(image)&&!far.World.Visible.ContainsKey(image),"shown to those near by, once to its own");Check(b.Packets.Any(x=>x[0]==12&&BitConverter.ToInt32(x,1)==image.ObjectId),"by its own id");
            b.Packets.Clear();a.Send(ClientPackets.ACTION,own.Id,0,0,0,(byte)0);a.Send(ClientPackets.ATTACK_REQUEST,own.Id,a.Hero.X,a.Hero.Y,a.Hero.Z,(byte)0);t.Until(()=>{a.Turn();b.Turn();return own.Hp<own.T.Hp;},15_000,250);Pass(t,2500,a,b);
            Check(b.Packets.Any(x=>x[0]==51&&BitConverter.ToInt32(x,1)==a.World.ObjectId&&BitConverter.ToInt32(x,5)==image.ObjectId),"sees Anna strike it");Check(t.Until(()=>{a.Turn();b.Turn();return b.Packets.Any(x=>x[0]==51&&BitConverter.ToInt32(x,1)==image.ObjectId);},15_000,250),"and it strike back");a.Game.Stop();
            own.Hp=own.T.Hp;t.W.Activate();a.World.setInvul(false);long xp=b.World.getExp(),mine=a.World.getExp();b.Send(ClientPackets.ACTION,image.ObjectId,0,0,0,(byte)0);b.Send(ClientPackets.ATTACK_REQUEST,image.ObjectId,b.Hero.X,b.Hero.Y,b.Hero.Z,(byte)0);Check(t.Until(()=>{a.Turn();b.Turn();return own.Strangers.Count>0;},15_000,250),"Bert strikes it");
            image.addDamageHate(b.World,0,1_000_000);b.Packets.Clear();Pass(t,5000,a,b);Check(b.Packets.Any(x=>x[0]==51&&BitConverter.ToInt32(x,1)==image.ObjectId&&BitConverter.ToInt32(x,5)==b.World.ObjectId),"it turns to Bert");
            own.OwnHarm=100;own.Strangers.Clear();own.Hp=100;image.reduceCurrentHp(5000,b.World,null);Pass(t,300,a,b);Check(own.Hp==0&&b.World.getExp()>xp&&a.World.getExp()>mine,"both learn from it");Check(b.Packets.Any(x=>x[0]==0&&BitConverter.ToInt32(x,1)==image.ObjectId),"falls before Bert's eyes");
            Pass(t,15_000,a,b);Check(!image.Present&&!t.W.Objects.ContainsKey(image.ObjectId),"decays");
            a.World.Q.Session!.Spawn(kind,new(Steppe.getX()+60,Steppe.getY(),Steppe.getZ()),false,0);Pass(t,600,a,b);image=b.World.Visible.Keys.OfType<Mirage>().Single();a.Quit();Pass(t,300,b);Check(!image.Present&&!b.World.Visible.ContainsKey(image),"goes with its character");
        });
    }
}
