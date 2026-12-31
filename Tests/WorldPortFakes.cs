using HighFiveQuests;
using HighFiveWorld;
using M=SystemMessageId;
using Npc=HighFiveWorld.Npc;

/// <summary>Those who pass for players: their look, fights, talk and the people of Gludio. And what a profession makes of life and mana.</summary>
internal static partial class WorldPortChecks
{
    const int EVI=80000,GLADUS=81001;
    static void Pretend(Action run)
    {
        FakePlayersConfig.FAKE_PLAYERS_ENABLED=true;
        try{run();}
        finally{Settings.Fill(typeof(FakePlayersConfig));Settings.Fill(typeof(PvpAnnounceConfig));Settings.Fill(typeof(PvpRewardItemConfig));}
    }
    static byte[]? Sight(Seat s,Npc n,ServerPackets op=ServerPackets.CHAR_INFO)=>s.Packets.LastOrDefault(p=>p[0]==(byte)op&&BitConverter.ToInt32(p,op==ServerPackets.CHAR_INFO?17:1)==n.ObjectId);
    static bool Whisper(Seat s,string to,string text)=>s.Send(ClientPackets.SAY2,text,2,to);
    static void Impostors()
    {
        Add("Vitals","life, mana, combat points and recovery follow the profession, not the class one began with",()=>
        {
            Same(3643.2,Vitals.Of(88,"hp",85),"duelist");Same(1526.9,Vitals.Of(0,"hp",85),"human fighter");Same(103,PlayerClasses.values().Count(c=>Vitals.Known((int)c)),"professions");
            var t=TestWorld.With();var plain=new Seat(t,"Plain",85,Giran);
            var hero=new Hero(0x10300000,"Duel",0,0,0,0,0,Giran.getX(),Giran.getY(),Giran.getZ()){Progress=new(){Xp=Realm.Data.ExpForLevel(85),Profession=88}};var duelist=new Seat(t,"Duel",85,Giran,0,hero);Pass(t,500,plain,duelist);
            double con=GearData.Bonus("CON",duelist.World.Stat("CON"));Check(Math.Abs(duelist.World.getMaxHp()-3643.2*con)<2,"life "+duelist.World.getMaxHp());Check(Math.Abs(duelist.World.getMaxCp()-3278.88*con)<2,"combat points "+duelist.World.getMaxCp());
            Check(Math.Abs(plain.World.getMaxHp()-1526.9*GearData.Bonus("CON",plain.World.Stat("CON")))<2,"unchanged "+plain.World.getMaxHp());Check(duelist.World.getMaxMp()>plain.World.getMaxMp(),"mana");
        });
        Add("Skills","the skills of the custom folder exist",()=>
        {
            foreach(int id in new[]{10000,10001,24003,49900,100000})Check(SkillData.getInstance().getSkill(id,1)!=null,"skill "+id);Same("Unsummon",SkillData.getInstance().getSkill(24003,1)!.getName(),"replaces its namesake");
        });
        Add("Fakes","switched off they do not exist, switched on they look like players and keep their names",()=>
        {
            Check(Fakes.Named("Evi")==null&&Fakes.Hidden(Zone.Types[EVI]),"hidden");
            Pretend(()=>
            {
                Check(Fakes.Named("eVI")?.Id==EVI,"known");var t=TestWorld.With();var a=new Seat(t,"Anna",40,Giran);var evi=Put(t,EVI,Giran,60);Pass(t,1000,a);
                var look=Sight(a,evi);Check(look!=null,"seen as a player");Check(System.Text.Encoding.Unicode.GetString(look!,21,6)=="Evi","by name");Check(!a.Packets.Any(p=>p[0]==(byte)ServerPackets.NPC_INFO&&BitConverter.ToInt32(p,1)==evi.ObjectId),"not as a creature");
                int At(int i)=>BitConverter.ToInt32(look!,29+i*4);Same((2,1,107),(At(0),At(1),At(2)),"race, sex, class");Same((0,2419,5706,0,5774,2383,0,5786),(At(3),At(4),At(5),At(6),At(7),At(8),At(9),At(10)),"clothes");
                // The packet of a player and that of somebody who passes for one have the same layout.
                var b=new Seat(t,"Eva",40,Giran);Pass(t,1000,a,b);var real=a.Packets.Last(p=>p[0]==(byte)ServerPackets.CHAR_INFO&&BitConverter.ToInt32(p,17)==b.World.ObjectId);
                Same(real.Length-2*b.World.P.Title.Length,look!.Length-2*evi.T.Title.Length,"length of the packet");
                a.Send(ClientPackets.ACTION,evi.ObjectId,0,0,0,(byte)0);a.Send(ClientPackets.ATTACK_REQUEST,evi.ObjectId,a.Hero.X,a.Hero.Y,a.Hero.Z,(byte)1);Pass(t,2000,a);Check(a.World.getPvpFlag()==0&&evi.getCurrentHp()==evi.getMaxHp(),"nobody can hurt her");
            });
        });
        Add("Fakes","striking one makes purple, killing one counts, and it strikes back with shots",()=>Pretend(()=>
        {
            FakePlayersConfig.FAKE_PLAYER_AGGRO_MONSTERS=false;var t=TestWorld.With(typeof(PvpFlaggingStopTask));var a=new Seat(t,"Anna",85,Steppe);var foe=Put(t,GLADUS,Steppe,60);Pass(t,1000,a);Fit(a);
            Check(!foe.isAutoAttackable(a.World),"peaceful");Check(foe.isRunning(),"runs");a.Send(ClientPackets.ACTION,foe.ObjectId,0,0,0,(byte)0);a.Send(ClientPackets.ACTION,foe.ObjectId,0,0,0,(byte)0);Pass(t,1500,a);Same(0,a.World.getPvpFlag(),"clicks harm nobody");
            a.World.setInvul(true);a.Send(ClientPackets.ATTACK_REQUEST,foe.ObjectId,a.Hero.X,a.Hero.Y,a.Hero.Z,(byte)1);Pass(t,3000,a);Same(1,a.World.getPvpFlag(),"purple");
            a.Packets.Clear();Check(t.Until(()=>{a.Turn();return foe.isScriptValue(1);},20_000),"it hits back and turns purple");Check(foe.isAutoAttackable(a.World),"fair game");
            Check(t.Until(()=>{a.Turn();return a.Packets.Any(p=>p[0]==(byte)ServerPackets.MAGIC_SKILL_USE&&BitConverter.ToInt32(p,1)==foe.ObjectId&&BitConverter.ToInt32(p,9) is 2154 or 2159);},20_000),"loads shots");
            foe.setCurrentHp(1);long xp=a.World.getExp();t.W.Activate();foe.reduceCurrentHp(100,a.World,null);Pass(t,3000,a);Check(foe.isDead(),"dead");Same((1,0,0),(a.World.getPvpKills(),a.World.getPkKills(),a.World.getKarma()),"a fair fight");Same(xp,a.World.getExp(),"no experience");
        }));
        Add("Fakes","the purple name fades, and the peace of a town protects them",()=>Pretend(()=>
        {
            var t=TestWorld.With(typeof(PvpFlaggingStopTask));var a=new Seat(t,"Anna",85,Steppe);var foe=Put(t,GLADUS,Steppe,60);Pass(t,500,a);t.W.Activate();foe.setTarget(a.World);Fakes.Strikes(foe,a.World);Same(1,foe.getScriptValue(),"purple");
            foe.disableCoreAI(true);foe.clearAggroList();foe.setTarget(null);bool blinked=false;Check(t.Until(()=>{blinked|=foe.isScriptValue(2);return foe.isScriptValue(0);},200_000),"white again");Check(blinked,"blinks first");
            var b=new Seat(t,"Bert",85,Giran);var there=Put(t,GLADUS,Giran,60);Pass(t,1000,b);Check(b.World.isInsideZone(HighFiveWorld.ZoneId.PEACE),"in town");b.Send(ClientPackets.ACTION,there.ObjectId,0,0,0,(byte)0);b.Send(ClientPackets.ATTACK_REQUEST,there.ObjectId,b.Hero.X,b.Hero.Y,b.Hero.Z,(byte)1);Pass(t,2000,b);Check(b.World.getPvpFlag()==0&&there.getCurrentHp()==there.getMaxHp(),"not in town");
        }));
        Add("Fakes","bold ones hunt monsters, take what falls, and monsters turn on them",()=>Pretend(()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",85,At(Steppe.getX()-300,Steppe.getY(),Steppe.getZ()));var hunter=Put(t,GLADUS,Steppe);var prey=Put(t,20120,Steppe,200);Pass(t,500,a);a.Packets.Clear();
            Check(t.Until(()=>{a.Turn();return prey.isDead();},120_000),"it fights");
            // Drops are a matter of luck: here is one for certain.
            t.W.Activate();var lies=new DroppedItem(hunter,57,10,null,false);hunter.Spoils.Add(lies);Check(t.Until(()=>{a.Turn();return !lies.Present;},60_000),"picked up");Check(a.Packets.Any(p=>p[0]==(byte)ServerPackets.GET_ITEM&&BitConverter.ToInt32(p,1)==hunter.ObjectId),"seen doing so");
            int found=0;for(int i=0;i<60&&found==0;i++){t.W.Activate();var one=Put(t,20120,Steppe,100);one.reduceCurrentHp(one.getCurrentHp()+1,hunter,null);Check(one.isDead(),"slain");found=hunter.Spoils.Count;}
            Check(found>0,"what it kills leaves drops for it");Same(0L,a.World.P.Bag.GetValueOrDefault(57),"nothing for bystanders");
            var other=Put(t,GLADUS,Steppe,400);t.W.Activate();hunter.reduceCurrentHp(50,other,null);Check(hunter.getCurrentHp()==hunter.getMaxHp()&&hunter.getHating(other)==0,"they leave each other alone");
        }));
        Add("Fakes","a player killed by one leaves it with karma, and kills can be announced and paid",()=>Pretend(()=>
        {
            PvpAnnounceConfig.ANNOUNCE_PK_PVP=true;PvpRewardItemConfig.REWARD_PVP_ITEM=PvpRewardItemConfig.REWARD_PK_ITEM=true;
            var t=TestWorld.With();var s=Two(t,60,at:Steppe);var foe=Put(t,GLADUS,Steppe,60);Pass(t,500,s);t.W.Activate();s[0].World.doDie(foe);Pass(t,250,s);
            Same(150,foe.getKarma(),"murder");Check(Told(s[1],M.S1)&&Shows(s[1],"Gladus has slaughtered Anna"),"announced");
            t.W.Activate();s[0].World.doRevive();Fit(s[0]);s[1].Packets.Clear();s[0].World.doDie(s[1].World);Pass(t,250,s);Check(Shows(s[1],"Bert has slaughtered Anna"),"between players too");Same(500L,Has(s[1],57),"paid for a murder");
            t.W.Activate();s[1].Packets.Clear();foe.reduceCurrentHp(foe.getCurrentHp()+1,s[1].World,null);Pass(t,250,s);Check(Told(s[1],M.S1_3)&&Shows(s[1],"Bert has defeated Gladus"),"and over them");Same(1500L,Has(s[1],57),"paid for a victory");
        }));
        Add("Fakes","they answer whispers, chatter, and nobody may take their name",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",40,Giran);Pass(t,500,a);Whisper(a,"Evi","hello");Pass(t,500,a);Check(Said(a,M.THAT_PLAYER_IS_NOT_ONLINE),"switched off");
            Pretend(()=>
            {
                var evi=Put(t,EVI,Giran,60);Pass(t,500,a);a.Packets.Clear();Whisper(a,"evi","hello");Pass(t,250,a);Check(Heard(a,"->Evi")&&Heard(a,"hello"),"echo");int mine=a.Packets.Count(p=>p[0]==(byte)ServerPackets.SAY2);
                Pass(t,4000,a);Same(mine,a.Packets.Count(p=>p[0]==(byte)ServerPackets.SAY2),"thinks a while");Pass(t,12_000,a);var said=a.Packets.Where(p=>p[0]==(byte)ServerPackets.SAY2).ToArray();
                Check(said.Length>mine&&BitConverter.ToInt32(said[^1],1)==evi.ObjectId&&BitConverter.ToInt32(said[^1],5)==2,"answers by whisper");
                a.Packets.Clear();Whisper(a,"Evi","can you see me");Pass(t,16_000,a);Check(new[]{"i am not blind","of course i can","yes"}.Any(l=>Heard(a,l)),"sees");a.World.setInvisible(true);a.Packets.Clear();Whisper(a,"Evi","Can you see me?");Pass(t,16_000,a);
                Check(new[]{"i know you are around","not at the moment :P","no, where are you?"}.Any(l=>Heard(a,l)),"does not");a.World.setInvisible(false);
                a.Packets.Clear();Pass(t,245_000,a);Check(a.Packets.Any(p=>p[0]==(byte)ServerPackets.SAY2&&BitConverter.ToInt32(p,1)==evi.ObjectId&&BitConverter.ToInt32(p,5) is 0 or 1),"talks by herself");
                FakePlayersConfig.FAKE_PLAYER_CHAT=false;a.Packets.Clear();Whisper(a,"Evi","hello");Pass(t,250,a);Check(Said(a,M.THAT_PERSON_IS_IN_MESSAGE_REFUSAL_MODE),"chat off");
            });
        });
        Add("Fakes","three hundred made up at random are all fit to be seen",()=>
        {
            var t=TestWorld.With();var names=new HashSet<string>();
            for(int i=0;i<300;i++)
            {
                int id=i%10==0?RandomFakePlayerGenerator.Shopkeeper("WTS"):RandomFakePlayerGenerator.Make(i%7==0);var s=Zone.Types[id];var g=s.Look!;var job=(PlayerClass)g.ClassId;string who=$"{s.Name} {job} {s.Level}";
                Check(names.Add(s.Name)&&Fakes.Named(s.Name)==s&&s.Name.Length<=16,"name "+who);Check(s.Level is >=1 and <=85&&s.Hp>0&&s.Power>0&&s.Defense>0&&s.Radius>0,"body "+who);Same(job.getRace().ToString(),s.Race,"race "+who);
                string grade=RandomFakePlayerGenerator.Grade(s.Level);foreach(int worn in new[]{g.RHand,g.LHand,g.Head,g.Chest,g.Legs,g.Gloves,g.Feet})if(worn!=0)Same(grade,ItemData.getInstance().getTemplate(worn)!.getCrystalType(),"grade "+who);
                Check(g.Chest!=0&&g.RHand!=0,"dressed "+who);if(job.getRace()==Race.KAMAEL)Same("LIGHT",ItemData.getInstance().getTemplate(g.Chest)!.GearType,"leather "+who);if(i%10==0)Check(g.Sitting&&g.Store==1&&s.Race=="DWARF","shop "+who);
                if(i%25==0){var n=Put(t,s.Id,Steppe,i);Check(s.SkillRows.Length>0&&n.Present,"alive "+who);}
            }
        });
        Add("Fakes","Gludio is full of people: riders, walkers, a pair, idlers and traders",()=>Pretend(()=>
        {
            var t=TestWorld.With(typeof(GludioFakePlayers));t.Run(5000);var all=t.W.Guised.ToArray();Same(18,all.Length,"people");Same(3,all.Count(n=>n.Rides),"riders");Same(3,all.Count(n=>n.T.Look!.Store==1),"traders");Same(8,all.Count(n=>n.isWalker()),"on their way");
            var rider=all.First(n=>n.Rides);Same((170,80),(rider.T.Run,rider.T.Walk),"pace of a strider");var trader=all.First(n=>n.T.Look!.Store==1);var a=new Seat(t,"Anna",85,trader.getLocation());Pass(t,1000,a);
            Check(a.Packets.Any(p=>p[0]==(byte)ServerPackets.PRIVATE_STORE_SELL_MSG&&BitConverter.ToInt32(p,1)==trader.ObjectId),"the sign");
            a.Walk(rider.getLocation());Pass(t,500,a);a.Packets.Clear();t.W.Activate();rider.reduceCurrentHp(1,a.World,null);Pass(t,250,a);Check(!rider.Rides&&a.Packets.Any(p=>p[0]==(byte)ServerPackets.RIDE),"falls off");
            t.W.Activate();rider.doDie(null);Pass(t,60_000,a);Check(!rider.Present,"gone");t.Run(300_000,1000);Check(rider.Present&&rider.Rides&&rider.isWalker(),"back in the saddle and on the way");
        }));
        Add("Fakes","a whole world has them only when the settings ask for it",()=>
        {
            Same(0,new TestWorld().W.Guised.Count,"none");
            Pretend(()=>{var t=new TestWorld();Same(19,t.W.Guised.Count,"Gludio and Evi");var evi=t.Npc(EVI);Check(evi.isInsideRadius2D(new HighFiveWorld.Location(83485,147998,-3407),20),"at her place");t.Run(60_000,1000);Same(19,t.W.Guised.Count,"still");});
        });
        Add("Fakes","the staff makes one, looks it over and speaks for it",()=>Pretend(()=>
        {
            var t=TestWorld.With();var gm=Staff(t,"Chief",at:Steppe);var a=new Seat(t,"Anna",40,Steppe);Pass(t,500,gm,a);Check(Told(gm,"spawnfake").Contains("Spawned fake player"),"made");var made=t.W.Guised.Single();
            Check(Told(gm,"fakeinfo").Contains("Target a fake player first"),"needs a target");gm.World.setTarget(made);string sheet=Told(gm,"fakeinfo");Check(sheet.Contains(made.getName())&&sheet.Contains("Missing parts"),"sheet: "+sheet);
            Check(Told(gm,"fakechat Anna").Contains("Usage"),"usage");Check(Told(gm,"fakechat Nobody x y").Contains("Player not found"),"no player");Check(Told(gm,"fakechat Anna Nobody y").Contains("Fake player not found"),"no such fake");
            a.Packets.Clear();Check(Told(gm,$"fakechat Anna {made.getName()} hello there").Contains("has been sent"),"sent");a.Turn();Check(Heard(a,"hello there"),"heard");
        }));
    }
}
