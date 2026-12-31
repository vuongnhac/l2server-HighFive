using HighFiveWorld;
using M=SystemMessageId;

/// <summary>The cursed swords, the flags of the fortresses and what stands about in the world.</summary>
internal static partial class WorldPortChecks
{
    const int ZARICHE=8190,AKAMANAH=8689,FLAG=9819;
    static bool Told(Seat s,M id)=>s.Packets.Any(b=>b[0]==(byte)ServerPackets.SYSTEM_MESSAGE&&BitConverter.ToInt32(b,1)==(int)id);
    static void Wars()
    {
        Add("Curses","whoever takes the sword becomes its holder: form, karma, full strength, no party",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",70,Steppe);var b=new Seat(t,"Bert",70,Steppe);Pass(t,500,a,b);t.W.Activate();
            var p=a.World;p.P.Karma=77;p.P.PkKills=3;Band(0,a,b);Check(p.isInParty(),"a party");
            t.W.Activate();p.setCurrentHp(1);var lying=new DroppedItem(At(p.X+20,p.Y,p.Z),ZARICHE);Check(lying.PickUp(p),"taken");
            Check(p.isCursedWeaponEquipped()&&p.P.Bag.Any(ZARICHE) is {Worn:true}&&!p.isInParty(),"in hand, alone");Same(9999999,p.getKarma(),"karma");Same(0,p.getPkKills(),"murders");Same(301,p.getTransformationId(),"form");
            Same((double)p.getMaxHp(),p.getCurrentHp(),"healed");Same(1,p.getSkillLevel(3603),"skill");foreach(int s in new[]{3630,3631})Check(p.getKnownSkill(s)!=null,"skill "+s);Same("Zariche",p.ShownName,"name");
            Pass(t,500,a,b);Check(Told(b,M.THE_OWNER_OF_S2_HAS_APPEARED_IN_THE_S1_REGION),"everyone knows");
            b.SendEx(ExClientPackets.REQUEST_CURSED_WEAPON_LOCATION);Alike([1,ZARICHE,1,p.X,p.Y,p.Z],Ints(LastEx(b,ServerPackets.EX_CURSED_WEAPON_LOCATION),0),"on the map");
            var sword=p.P.Bag.Any(ZARICHE)!;a.Send(ClientPackets.REQUEST_UN_EQUIP_ITEM,HighFiveQuests.Part.LR_HAND);Check(sword.Worn,"cannot be put away");a.Send(ClientPackets.REQUEST_DROP_ITEM,sword.Oid,1L,p.X,p.Y,p.Z);Check(p.P.Bag.Any(ZARICHE)!=null,"nor thrown away");
            Check(!Invites(b,a)&&Told(b,M.INVALID_TARGET),"nobody wants the holder in a party");
        });
        Add("Curses","kills make it stronger, a second sword feeds it, others neither help nor are helped",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",70,Steppe);var b=new Seat(t,"Bert",70,Steppe);var c=new Seat(t,"Cleo",20,Steppe);Pass(t,500,a,b,c);t.W.Activate();
            var p=a.World;p.addItem(HighFiveQuests.ItemProcessType.QUEST,ZARICHE,1,null,true);for(int i=0;i<10;i++)p.onKillUpdatePvPKarma(b.World);
            Same(10,p.getPkKills(),"counted");Same(2,p.getSkillLevel(3603),"a stage further");Same(1,Curses.LevelOf(p),"shown");Same(9999999,p.getKarma(),"karma stays");p.Learn(1_000_000_000,0);Same(9999999,p.getKarma(),"experience washes nothing off");
            p.addItem(HighFiveQuests.ItemProcessType.QUEST,AKAMANAH,1,null,true);Same(null,p.P.Bag.Any(AKAMANAH),"eaten");Same(20,p.getPkKills(),"up to the next stage");Check(!Curses.Own.Of(AKAMANAH)!.Active,"gone");
            var heal=SkillData.getInstance().getSkill(1204,1)!;Check(Curses.Refuses(b.World,p,heal)&&Curses.Refuses(p,b.World,heal)&&!Curses.Refuses(p,p,heal),"no blessings");
            Check(Outlaws.Shielded(p,c.World)&&Outlaws.Shielded(c.World,p)&&!Outlaws.Shielded(p,b.World),"the young are safe");
            b.World.setCurrentCp(100);Curses.Pierce(p,b.World);Same(0d,b.World.getCurrentCp(),"courage breaks");
            var n=Put(t,30006,p,40);Pass(t,300,a);a.Packets.Clear();for(int i=0;i<2;i++)a.Send(ClientPackets.ACTION,n.ObjectId,0,0,0,(byte)0);Same("",a.Page(),"nobody talks to the holder");
        });
        Add("Curses","death frees the holder, who is as before; the sword lies there or is gone",()=>
        {
            bool fell=false,vanished=false;
            for(int i=0;i<60&&!(fell&&vanished);i++)
            {
                var t=TestWorld.With();var a=new Seat(t,"Anna",70,Steppe);Pass(t,300,a);t.W.Activate();var p=a.World;p.P.Karma=0;p.P.PkKills=3;long xp=p.P.Xp;
                p.addItem(HighFiveQuests.ItemProcessType.QUEST,ZARICHE,1,null,true);p.Fall(p);
                Check(!p.isCursedWeaponEquipped()&&!p.isTransformed()&&p.P.Bag.Any(ZARICHE)==null,"free");Same(0,p.getKarma(),"karma");Same(3,p.getPkKills(),"murders");Same(xp,p.P.Xp,"nothing else is lost");Same(0,p.getSkillLevel(3603),"skill gone");
                var w=Curses.Own.Of(ZARICHE)!;var lying=t.W.Objects.Values.OfType<DroppedItem>().FirstOrDefault(d=>d.getId()==ZARICHE);Same(w.OnGround,lying!=null,"in the world");
                if(lying==null){vanished=true;continue;}
                fell=true;Check(w.Active&&w.Left>8600*60000L,"the clock goes on");t.Run(20*60000,60000);Check(lying.Present,"it does not rot");
            }
            Check(fell&&vanished,"both happen");
        });
        Add("Curses","without a kill for a day it leaves, also from an absent holder; a restart changes nothing",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",70,Steppe);var b=new Seat(t,"Bert",70,Steppe);Pass(t,300,a,b);t.W.Activate();a.World.P.Karma=5;a.World.addItem(HighFiveQuests.ItemProcessType.QUEST,ZARICHE,1,null,true);
            var hero=a.Hero;a.Quit();t=Restart(t);b=new Seat(t,"Bert",70,Steppe);a=new Seat(t,"Anna",70,Steppe,known:hero);Pass(t,500,a,b);t.W.Activate();
            Check(a.World.isCursedWeaponEquipped()&&a.World.getTransformationId()==301&&a.World.getSkillLevel(3603)==1,"still holder");Check(Told(b,M.S2_S_OWNER_HAS_LOGGED_INTO_THE_S1_REGION)&&Told(a,M.S1_HAS_S2_MINUTE_S_OF_USAGE_TIME_REMAINING),"announced");
            t.Run(1441*60000L,60000);a.Turn();b.Turn();Check(!a.World.isCursedWeaponEquipped()&&a.World.P.Bag.Any(ZARICHE)==null,"hungry");Same(5,a.World.getKarma(),"old karma");Check(Told(b,M.S1_HAS_DISAPPEARED),"told");Same(0,t.W.Save.Curses.Count,"forgotten");
            a.World.P.Bag.Add(AKAMANAH,1);hero=a.Hero;a.Quit();t=Restart(t);a=new Seat(t,"Anna",70,Steppe,known:hero);Same(null,a.World.P.Bag.Any(AKAMANAH),"a sword nobody knows of is false");
        });
        Add("Curses","the staff can see, give, find and end them",()=>
        {
            var t=TestWorld.With();var a=Staff(t,"Anna");var p=a.World;
            Check(Order(a,"cw_add zariche"),"given");Check(p.isCursedWeaponEquipped(),"holds it");string page=Sheet(a,"cw_info_menu");Check(page.Contains("Zariche")&&page.Contains("admin_cw_remove 8190"),"listed "+page);
            Order(a,"cw_remove 8190");Check(!p.isCursedWeaponEquipped()&&!Curses.Own.Of(ZARICHE)!.Active,"ended");Check(Told(a,"cw_goto 8190").Contains("isn't in the World"),"nowhere");
        });
        Add("FortFlags","the last barracks brings the flags; the leader of an attacking clan carries one to the pole and wins",()=>
        {
            var t=TestWorld.With();var fort=FortManager.getInstance().getFortById(101)!;var (a,clan)=House(t,"Anna","Raiders");var b=new Seat(t,"Bert",70,Steppe);t.W.Activate();
            var pole=fort.Pole!;Same(StaticObject.POLE,pole.Type,"pole");Same(0,pole.getMeshIndex(),"no colours");var siege=fort.getSiege();
            fort.Data.Attackers.Add(clan.Id);siege.startSiege();DroppedItem[] Flags()=>[..t.W.Objects.Values.OfType<DroppedItem>().Where(d=>d.Present&&d.getId()==FLAG)];
            Same(0,Flags().Length,"none yet");foreach(var c in t.W.Objects.Values.OfType<HighFiveWorld.Npc>().Where(n=>n.T.Kind=="FortCommander"&&siege.Stands(n.getId())&&n.getFort()==fort).ToArray())siege.CommanderKilled(c);
            Same(0,siege.Standing,"all fell");Same(3,Flags().Length,"three flags");
            var one=Flags()[0];b.Walk(one);Check(!one.PickUp(b.World),"a stranger takes none");a.Walk(one);t.W.Activate();Check(one.PickUp(a.World),"the leader does");Check(a.World.P.Bag.Any(FLAG) is {Worn:true},"in hand");Same(2,Flags().Length,"two left");
            Check(!Flags()[0].PickUp(a.World),"one is enough");var held=a.World.P.Bag.Any(FLAG)!;UseIt(a,held);a.Send(ClientPackets.REQUEST_UN_EQUIP_ITEM,HighFiveQuests.Part.LR_HAND);Check(held.Worn,"not put away");
            t.W.Activate();a.World.Fall(b.World);Check(a.World.P.Bag.Any(FLAG)==null,"lost in death");Same(3,Flags().Length,"back in its place");
            one=Flags()[0];Wake(t,a,one);t.W.Activate();Check(one.PickUp(a.World),"again");Same(1,a.World.getSkillLevel(3318),"the skill of the flag");
            a.Walk(At(pole.X+40,pole.Y,pole.Z));a.World.setTarget(pole);Check(FortFlags.MayShow(a.World,SkillData.getInstance().getSkill(3318,1)!,pole),"at the pole");
            // The garrison would cut down a lone leader.
            a.World.setInvul(true);Check(Cast(a,3318),"shows it");for(int i=0;i<190&&siege.isInProgress();i++)Pass(t,1000,a,b);
            Same(101,clan.Fort,"the fortress is theirs");Check(!siege.isInProgress(),"over");Same(1,pole.getMeshIndex(),"their colours");Same(0,Flags().Length,"no flags left");Check(a.World.P.Bag.Any(FLAG)==null,"nor in the bag");
        });
        Add("Statics","maps, signs and the throne of a castle",()=>
        {
            var t=TestWorld.With();var (a,clan)=House(t,"Anna","Oaks");t.W.Activate();var all=StaticObjectData.getInstance().getStaticObjects();
            Same(FortManager.getInstance().getForts().Count,FortManager.getInstance().getForts().Count(f=>f.Pole!=null),"a pole for each fortress");
            StaticObject Near(int type){t.W.Activate();var o=all.First(o=>o.Type==type&&(type!=StaticObject.THRONE||o.getName()=="giran_castle_throne"));a.Walk(At(o.X+30,o.Y,o.Z));Pass(t,500,a);a.Packets.Clear();return o;}
            void Click(StaticObject o){for(int i=0;i<2;i++)a.Send(ClientPackets.ACTION,o.ObjectId,0,0,0,(byte)0);}
            var map=Near(StaticObject.MAP);Check(a.World.Visible.ContainsKey(map),"seen");Click(map);Check(a.Got(ServerPackets.SHOW_TOWN_MAP),"map");
            var sign=Near(StaticObject.SIGN);Click(sign);Check(a.Got(ServerPackets.NPC_HTML_MESSAGE),"sign");
            var throne=Near(StaticObject.THRONE);a.Send(ClientPackets.ACTION,throne.ObjectId,0,0,0,(byte)0);a.Send(ClientPackets.REQUEST_ACTION_USE,0,0,(byte)0);Check(a.World.Sitting&&!a.Got(ServerPackets.CHAIR_SIT),"a stranger sits on the floor");
            a.Send(ClientPackets.REQUEST_ACTION_USE,0,0,(byte)0);Check(!a.World.Sitting,"up");clan.Castle=3;t.Run(1500);Pass(t,3000,a);a.Send(ClientPackets.ACTION,throne.ObjectId,0,0,0,(byte)0);a.Send(ClientPackets.REQUEST_ACTION_USE,0,0,(byte)0);
            Check(a.Got(ServerPackets.CHAIR_SIT),"the lord on the throne");Same(throne.getId(),a.World.Throne,"this one");
        });
    }
}
