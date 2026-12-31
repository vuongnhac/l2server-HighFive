using HighFiveWorld;
using M=SystemMessageId;

internal static partial class WorldPortChecks
{
    /// <summary>Strikes with Ctrl held until the other lies there.</summary>
    static void Slay(TestWorld t,Seat by,Seat on)
    {
        var p=on.World;by.Send(ClientPackets.ACTION,on.Hero.Id,0,0,0,(byte)0);
        for(int i=0;i<600&&!p.isDead();i++)
        {
            if(i%20==0){p.setCurrentCp(0);p.setCurrentHp(1);by.World.setCurrentHp(by.World.getMaxHp());by.Send(ClientPackets.ATTACK_REQUEST,on.Hero.Id,by.Hero.X,by.Hero.Y,by.Hero.Z,(byte)1);}
            Pass(t,250,by,on);
        }
        Check(p.isDead(),on.Hero.Name+" did not die");
    }
    static void Wake(TestWorld t,Seat s,IPositionable at){t.W.Activate();s.World.doRevive();s.Walk(at);Fit(s);s.World.setCurrentCp(s.World.getMaxCp());Pass(t,250,s);s.Packets.Clear();}
    static int Relation(Seat viewer,Seat of,int field)
    {
        var p=viewer.Packets.LastOrDefault(b=>b[0]==(byte)ServerPackets.RELATION_CHANGED&&BitConverter.ToInt32(b,5)==of.Hero.Id);
        return p==null?-1:BitConverter.ToInt32(p,9+field*4);
    }
    static void OutlawRules()
    {
        Add("Settings","the format of the .ini files, and every class filled from them",()=>
        {
            var found=Settings.Parse(["# note","! note","","A = 1","  B:two words ","C 3","D = 1,2;\\","   3,4","E =","F = x = y"]);
            Same("1",found["A"],"plain");Same("two words ",found["B"],"colon");Same("3",found["C"],"space");Same("1,2;3,4",found["D"],"continued");Same("",found["E"],"empty");Same("x = y",found["F"],"second sign");Same(6,found.Count,"keys");
            Check(Settings.Keys.Count>1000,"keys known");
            Same(6,PvpConfig.KARMA_PK_LIMIT,"six, not the five of the source");Same(2000000000L,PlayerConfig.MAX_SP,"most sp");Same(.65,PlayerConfig.RESPAWN_RESTORE_HP,"percent");Same(1d,RatesConfig.RATE_KARMA_LOST,"as the rate of experience");
            Same(300000,GeneralConfig.INSTANCE_FINISH_TIME,"seconds");Same(1d,RatesConfig.RATE_DROP_AMOUNT_BY_ID[57],"by item");
            var was=PvpConfig.PVP_NORMAL_TIME;
            try
            {
                Settings.Fill(typeof(PvpConfig),_=>new(){["PvPVsNormalTime"]="5000",["PvPVsPvPTime"]="many",["AntiFeedInterval"]="3"});
                Same(5000,PvpConfig.PVP_NORMAL_TIME,"changed");Same(60000,PvpConfig.PVP_PVP_TIME,"nonsense falls back");Same(3000,PvpConfig.ANTIFEED_INTERVAL,"scaled");
            }
            finally{Settings.Fill(typeof(PvpConfig),f=>Settings.Parse(File.ReadLines(Path.Combine(AppContext.BaseDirectory,"Data","world","config","ini",f))));}
            Same(was,PvpConfig.PVP_NORMAL_TIME,"back");
        });
        Add("Outlaws","a forced blow makes the attacker purple for two minutes, blinking at the end",()=>
        {
            var t=TestWorld.With();var s=Crowd(t,40,Steppe,"Anna","Bert");var (a,b)=(s[0],s[1]);
            a.Send(ClientPackets.ACTION,b.Hero.Id,0,0,0,(byte)0);a.Send(ClientPackets.ACTION,b.Hero.Id,0,0,0,(byte)0);Pass(t,2000,a,b);Same(0,a.World.getPvpFlag(),"a click harms nobody");
            b.Packets.Clear();a.Send(ClientPackets.ATTACK_REQUEST,b.Hero.Id,a.Hero.X,a.Hero.Y,a.Hero.Z,(byte)1);Pass(t,500,a,b);
            Same(1,a.World.getPvpFlag(),"purple");Same(0,b.World.getPvpFlag(),"who was struck is not");Same(1,Relation(b,a,1),"may be struck back");Same(1,Relation(b,a,3),"seen purple");
            Check(a.World.isAutoAttackable(b.World)&&!b.World.isAutoAttackable(a.World),"fair game");a.Send(ClientPackets.REQUEST_TARGET_CANCELD,(short)1);a.Game.Stop();Pass(t,2000,a,b);
            t.Run(90_000,1000);Same(1,a.World.getPvpFlag(),"still");t.Run(12_000,1000);Same(2,a.World.getPvpFlag(),"blinks");t.Run(25_000,1000);Same(0,a.World.getPvpFlag(),"white again");
        });
        Add("Outlaws","murder brings karma, a fair fight honour, and killing a murderer nothing",()=>
        {
            var t=TestWorld.With();var s=Crowd(t,40,Steppe,"Anna","Bert","Carl");var (a,b,c)=(s[0],s[1],s[2]);
            Slay(t,a,b);Same((720,1,0),(a.World.getKarma(),a.World.getPkKills(),a.World.getPvpKills()),"first murder");c.Turn();Same(720,Relation(c,a,2),"others see it");
            Check(a.World.isAutoAttackable(c.World),"everyone may strike");Wake(t,b,Steppe);
            Slay(t,a,b);Same((720+1080,2),(a.World.getKarma(),a.World.getPkKills()),"the second costs more");Wake(t,b,Steppe);
            Slay(t,c,a);Same((0,0,0),(c.World.getKarma(),c.World.getPkKills(),c.World.getPvpKills()),"justice is free");Same(0,c.World.getPvpFlag(),"and leaves the name white");Same(1350,a.World.getKarma(),"a quarter is atoned for");
            a.World.setKarma(0);Wake(t,a,Steppe);t.Run(140_000,1000);b.World.updatePvPStatus();Slay(t,c,b);Same((0,1,0),(c.World.getPkKills(),c.World.getPvpKills(),c.World.getKarma()),"a purple name is a fair fight");
        });
        Add("Outlaws","the price of a murder and what atones for it, by the numbers",()=>
        {
            Same((720,1080,36000),(Player.KarmaGain(0,false),Player.KarmaGain(1,false),Player.KarmaGain(98,false)),"few");Same((int)((99*.125+37.75)*60*12),Player.KarmaGain(99,false),"many");Same(43200,Player.KarmaGain(180,false),"most");Same(10800,Player.KarmaGain(200,true),"creatures");
            var t=TestWorld.With();var a=new Seat(t,"Anna",40,Steppe);var p=a.World;t.W.Activate();p.setKarma(5000);
            long xp=100_000;int clean=(int)(xp/Realm.Data.KarmaModifier(40)/30);Check(clean>0,"something");p.addExpAndSp(xp,0);Same(5000-clean,p.getKarma(),"washed off");Check(Said(a,M.YOUR_KARMA_HAS_BEEN_CHANGED_TO_S1)||a.Got(ServerPackets.SYSTEM_MESSAGE),"told");
        });
        Add("Outlaws","in town nobody can be struck, whatever key is held",()=>
        {
            var t=TestWorld.With();var s=Two(t,40);var (a,b)=(s[0],s[1]);Check(a.World.isInsideZone(ZoneId.PEACE)&&a.GotEx(ServerPackets.EX_SET_COMPASS_ZONE_CODE),"in town, and the compass says so");
            a.Send(ClientPackets.ACTION,b.Hero.Id,0,0,0,(byte)0);a.Send(ClientPackets.ATTACK_REQUEST,b.Hero.Id,a.Hero.X,a.Hero.Y,a.Hero.Z,(byte)1);
            Check(Said(a,M.YOU_MAY_NOT_ATTACK_THIS_TARGET_IN_A_PEACEFUL_ZONE),"told");double hp=b.World.getCurrentHp();Pass(t,5000,a,b);Same(hp,b.World.getCurrentHp(),"unharmed");
            b.World.setKarma(500);Check(!b.World.isAutoAttackable(a.World),"not even a murderer");Same(0,a.World.getPvpFlag(),"white");
        });
        Add("Outlaws","death takes experience, a level and skills far above it; a resurrection gives a part back",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",40,Steppe);var p=a.World;Pass(t,1000,a);var wolf=Put(t,20001,Steppe,300);t.W.Activate();
            long start=p.getExp(),span=Realm.Data.ExpForLevel(41)-start,lost=Math.Min((long)Math.Round(span*Realm.Data.PercentLost(40)/100),span/10);Check(lost>0,"something to lose");
            p.doDie(wolf);Same((39,start-lost),(p.getLevel(),p.getExp()),"a level went");p.doRevive(50);
            Same(start-lost+(long)Math.Round(lost*50/100d),p.getExp(),"half came back");Same((int)(p.getMaxHp()*.65),(int)p.getCurrentHp(),"on weak legs");
            long before=p.getExp();p.doDie(null);Same(before,p.getExp(),"an accident takes nothing");p.doRevive();
            var tree=SkillTreeData.getInstance().getCompleteClassSkillTree(p.getPlayerClass()).Values.Where(k=>k.getSkillLevel()==1).MinBy(k=>-k.getGetLevel())!;
            p.P.Xp=Realm.Data.ExpForLevel(Math.Max(1,tree.getGetLevel()-10));p.addSkill(Learnt(tree.getSkillId()),true);p.Unlearn();Check(p.getKnownSkill(tree.getSkillId())==null,"too good for the level");
            p.P.Xp=Realm.Data.ExpForLevel(Math.Max(1,tree.getGetLevel()-9));p.addSkill(Learnt(tree.getSkillId()),true);p.Unlearn();Check(p.getKnownSkill(tree.getSkillId())!=null,"nine levels are forgiven");
        });
        Add("Outlaws","no loss in town, less against a clan at war, none for lucky beginners",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",40,Giran);var p=a.World;Pass(t,1000,a);var wolf=Put(t,20001,Giran,300);t.W.Activate();long xp=p.getExp();
            p.doDie(wolf);Same(xp,p.getExp(),"in town");Same(p.DeathLoss(wolf,false)/4,p.DeathLoss(wolf,true),"a quarter");
            var young=new Seat(t,"Bert",9,Steppe);Pass(t,1000,young);t.W.Activate();young.World.addSkill(Learnt(194),true);xp=young.World.getExp();young.World.doDie(wolf);Same(xp,young.World.getExp(),"lucky");
        });
        Add("Outlaws","monsters leave a death penalty of up to fifteen levels, players only on murderers",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",60,Steppe);var p=a.World;Pass(t,1000,a);var wolf=Put(t,20001,Steppe,300);t.W.Activate();int marks=0,steps=0;
            for(int i=0;i<400;i++){int was=p.P.DeathPenaltyLevel;p.P.Xp=Realm.Data.ExpForLevel(60);p.doDie(wolf);if(p.P.DeathPenaltyLevel>was)steps++;p.doRevive();if(was<15)marks++;}
            Same(15,p.P.DeathPenaltyLevel,"at most");Same(15,steps,"one at a time");Check(marks is >25 and <250,"about one in five: "+marks);Check(p.getSkillLevel(5076)==15,"felt as a skill");
            var b=new Seat(t,"Bert",60,Steppe);Pass(t,1000,b);t.W.Activate();for(int i=0;i<60;i++){b.World.doDie(p);b.World.doRevive();}Same(0,b.World.P.DeathPenaltyLevel,"no mark from players");
        });
        Add("Outlaws","a murderer loses belongings when dying, but no money and nothing bound",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",60,Steppe);var p=a.World;Pass(t,1000,a);var wolf=Put(t,20001,Steppe,300);t.W.Activate();
            p.P.Bag.Clear();p.P.Grant(57,5000);for(int i=0;i<40;i++)p.P.Bag.Add(SWORD,1);
            for(int i=0;i<30;i++){p.P.Xp=Realm.Data.ExpForLevel(60);p.doDie(wolf);p.doRevive();}Same(40,p.P.Bag.Items.Count(i=>i.Id==SWORD),"honest people keep all");
            p.P.PkKills=6;int fell=0;for(int i=0;i<30&&fell==0;i++){p.setKarma(9000);p.P.Xp=Realm.Data.ExpForLevel(60);p.doDie(wolf);p.doRevive();fell=40-p.P.Bag.Items.Count(x=>x.Id==SWORD);}
            Check(fell is >0 and <=10,"dropped "+fell);Same(5000L,p.getAdena(),"money stays");Same(fell,t.W.Objects.Values.OfType<DroppedItem>().Count(d=>d.getId()==SWORD),"on the ground");
        });
        Add("Outlaws","the dead of the fields wake in town, murderers outside of it, and gatekeepers turn them away",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",40,Steppe);var p=a.World;Pass(t,1000,a);t.W.Activate();p.doDie(null);
            a.Send(ClientPackets.REQUEST_RESTART_POINT,0);Pass(t,500,a);Check(!p.isDead()&&p.isInsideZone(ZoneId.PEACE)&&!Near(p,Steppe.getX(),Steppe.getY(),2000),"in town");Same((int)(p.getMaxHp()*.65),(int)p.getCurrentHp(),"on weak legs");
            a.Walk(Steppe);p.setKarma(5000);p.doDie(null);a.Send(ClientPackets.REQUEST_RESTART_POINT,0);Pass(t,500,a);Check(!p.isDead()&&!p.isInsideZone(ZoneId.PEACE),"outside");
            var gate=t.W.Objects.Values.OfType<Npc>().FirstOrDefault(n=>n.T.Kind=="Teleporter"&&HtmCache.getInstance().contains($"data/html/teleporter/{n.getId()}-pk.htm"))??Put(t,30059,p);
            t.W.Activate();Check(NpcDialogs.Outcast(p,gate)!=null,"turned away");p.setKarma(0);Check(NpcDialogs.Outcast(p,gate)==null,"welcome");
        });
        Add("Outlaws","skills with an area spare those who are not fair game, and helping a purple name colours one's own",()=>
        {
            var t=TestWorld.With();var s=Crowd(t,60,Steppe,"Anna","Bert","Carl");var (a,b,c)=(s[0].World,s[1].World,s[2].World);t.W.Activate();
            Check(!Outlaws.Foe(a,b)&&Outlaws.Friend(a,b),"neutral");b.updatePvPStatus();Check(Outlaws.Foe(a,b)&&!Outlaws.Friend(a,b),"purple");
            Outlaws.Cast(a,[c],Learnt(1204));Same(0,a.getPvpFlag(),"helping the innocent");Outlaws.Cast(a,[b],Learnt(1204));Same(1,a.getPvpFlag(),"helping the purple");
            b.stopPvPFlag();a.stopPvPFlag();b.setKarma(100);Outlaws.Cast(a,[b],Learnt(1177));Same(0,a.getPvpFlag(),"striking a murderer");Outlaws.Cast(a,[c],Learnt(1177));Same(1,a.getPvpFlag(),"striking the innocent");
        });
    }
}
