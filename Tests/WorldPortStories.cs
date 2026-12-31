using HighFiveWorld;
using System.Text.RegularExpressions;

/// <summary>
/// The dungeons of the quests, played by a connected character: it clicks units and follows only the links
/// their windows offer, so the quest, its pages and the dungeon are checked together.
/// </summary>
internal static partial class WorldPortChecks
{
    static HighFiveQuests.Progress Log(Seat s)=>s.Game.Actor.P;
    static int Stage(Seat s,int quest)=>Log(s).Stages.GetValueOrDefault(quest);
    static int Memo(Seat s,int quest,string key="memo")=>int.TryParse(Log(s).Vars.GetValueOrDefault(quest+"/"+key),out int n)?n:0;
    static long Held(Seat s,int item)=>Log(s).Bag.GetValueOrDefault(item);
    static WorldInstance Within(Seat s,int template)
    {
        var w=s.World.getWorldInstance();Check(w!=null,$"{s.World.getName()} is not in dungeon {template}, page: {Brief(s)}");Same(template,w!.getTemplateId(),"dungeon");return w;
    }
    static string Brief(Seat s){string p=Regex.Replace(s.Page(),"<[^>]*>"," ");return p[..Math.Min(160,p.Length)].Trim();}
    static List<string> Links(Seat s)=>[..Regex.Matches(s.Page(),"action=\"bypass (?:-h )?([^\"]+)\"",RegexOptions.IgnoreCase).Select(m=>m.Groups[1].Value)];
    /// <summary>Follows a link of the window on the screen: the whole link, or the one that ends in the given words.</summary>
    static void Pick(TestWorld t,Seat s,string words)
    {
        var all=Links(s);string? link=all.Find(l=>l==words)??all.Find(l=>l.EndsWith(" "+words))??all.Find(l=>l.Contains(words));
        Check(link!=null,$"no link '{words}' on the page, only [{string.Join("; ",all)}]: {Brief(s)}");
        s.Send(ClientPackets.REQUEST_BYPASS_TO_SERVER,link!);Pass(t,300,s);
        // The unit lists its quests when it has several; the tale being told is the one to choose.
        if(words=="Script"&&Links(s).Find(l=>l.StartsWith($"Script Q{tale:D5}_")&&l.Split(' ').Length==2) is {} own&&Links(s).All(l=>l.StartsWith("Script ")&&l.Split(' ').Length==2)){s.Send(ClientPackets.REQUEST_BYPASS_TO_SERVER,own);Pass(t,300,s);}
    }
    static int tale;
    /// <summary>Walks up to a unit, opens its window and follows links.</summary>
    static Npc Chat(TestWorld t,Seat s,int id,params string[] picks)
    {
        var n=t.Npcs(id).Where(n=>n.getInstanceId()==s.World.getInstanceId()).MinBy(n=>n.calculateDistance2D(s.World));
        Check(n!=null,$"{id} is not in {s.World.getInstanceId()}");return Chat(t,s,n!,picks);
    }
    static Npc Chat(TestWorld t,Seat s,Npc n,params string[] picks)
    {
        s.Walk(At(n.getX()+30,n.getY(),n.getZ()));Pass(t,300,s);for(int i=0;i<10&&!s.World.Visible.ContainsKey(n);i++)Pass(t,300,s);s.Packets.Clear();
        s.Send(ClientPackets.ACTION,n.getObjectId(),0,0,0,0);if(s.Page()=="")s.Send(ClientPackets.ACTION,n.getObjectId(),0,0,0,0);
        Check(s.Page()!="",$"{n.getId()} says nothing: {s.World.calculateDistance2D(n):0} away, height {n.Z-s.Hero.Z}, {n.T.Kind}, target {s.World.Target==n}, dungeon {n.InstanceId}/{s.World.InstanceId}");
        foreach(string p in picks)Pick(t,s,p);
        return n;
    }
    static void Slay(TestWorld t,Seat s,Npc n)
    {
        t.W.Activate();n.setInvul(false);n.setUndying(false);n.reduceCurrentHp(n.getCurrentHp()+n.getMaxHp(),s.World,null);Check(n.isDead(),n.getId()+" did not die");
    }
    static Seat Pilgrim(TestWorld t,IPositionable at,int level,int job=0)
    {
        var s=new Seat(t,"Anna",level,at,job);Pass(t,1000,s);Fit(s);s.World.setInvul(true);return s;
    }
    static void Stories()
    {
        Add("JiniaGuildHideout1","quest 10284: hideout, three stories, mine, Kegor saved, reward",()=>
        {
            var t=TestWorld.With(typeof(JiniaGuildHideout1),typeof(MithrilMine));var s=Pilgrim(t,t.Npc(32020),82);const int q=10284;tale=q;
            Log(s).Stages[10283]=-1;Chat(t,s,32020,"Script","32020-02.html","JiniaGuildHideout1");
            var w=Within(s,140);Same(2,Stage(s,q),"inside the hideout");
            Chat(t,s,32760,"Script","32760-02a.html","32760-02b.html","32760-02c.html","another_story","32760-03a.html","32760-03b.html","32760-03c.html","another_story","32760-04a.html","32760-04b.html","32760-04c.html","another_story","32760-06.html","32760-07.html");
            Same(3,Stage(s,q),"told everything");Same(2,Memo(s,q),"memo");Pass(t,1000,s);
            Same(0,s.World.getInstanceId(),"outside");Check(Near(s.World,113793,-109342),"at the exit");t.Run(1000);t.W.Activate();Check(InstanceManager.getInstance().getInstance(w.getId())==null,"the hideout is closed");
            Chat(t,s,32654,"Script","32654-02.html","32654-03.html","MithrilMine");w=Within(s,138);Same(4,Stage(s,q),"in the mine");Same(1L,Held(s,15514),"potion");
            var kegor=Chat(t,s,18846,"MithrilMine");Same(5,Stage(s,q),"Kegor drank");Same(0L,Held(s,15514),"potion used");
            t.Run(3_500);var worms=Living(w,22766).Where(n=>n.isScriptValue(1)).ToArray();Same(5,worms.Length,"millipedes");Check(worms.All(n=>n.asAttackable()!.getMostHated()==kegor),"they are after Kegor");
            foreach(var n in worms)Slay(t,s,n);Pass(t,6_000,s);Same(6,Stage(s,q),"saved");Check(kegor.Present&&!kegor.isDead(),"Kegor lives");
            long adena=Held(s,57);Chat(t,s,kegor);Same(-1,Stage(s,q),"finished: "+Brief(s));Same(296425L,Held(s,57)-adena,"adena");
            Pass(t,1000,s);t.Run(2000);Same(0,s.World.getInstanceId(),"taken out");
        });
        Add("MithrilMine","Kegor falls and the mine closes",()=>
        {
            var t=TestWorld.With(typeof(MithrilMine));var s=Pilgrim(t,t.Npc(32653),82);const int q=10284;tale=q;Log(s).Stages[q]=3;Log(s).Vars[q+"/memo"]="2";
            Chat(t,s,32653,"Script","32653-02.html","32653-03.html","MithrilMine");var w=Within(s,138);var kegor=Chat(t,s,18846,"MithrilMine");t.Run(3_500);
            var worm=Living(w,22766).First(n=>n.isScriptValue(1));t.W.Activate();kegor.setInvul(false);double life=kegor.getCurrentHp();t.Run(60_000);Check(kegor.getCurrentHp()<life||kegor.isDead(),"the millipedes hurt Kegor");
            if(!kegor.isDead()){t.W.Activate();kegor.reduceCurrentHp(kegor.getMaxHp()*2,worm,null);}t.Run(65_000,1000);Pass(t,1000,s);Same(0,s.World.getInstanceId(),"closed after a minute");Same(5,Stage(s,q),"quest goes on");
        });
        Add("JiniaGuildHideout2","quest 10285: Sirra in the hideout",()=>Hideout(typeof(JiniaGuildHideout2),10285,10284,141));
        Add("JiniaGuildHideout3","quest 10286: Sirra in the hideout",()=>Hideout(typeof(JiniaGuildHideout3),10286,10285,145));
        Add("JiniaGuildHideout4","quest 10287: Jinia's last thanks",()=>Hideout(typeof(JiniaGuildHideout4),10287,10286,146));
        Add("SSQDisciplesNecropolisPast","quest 196: emperor, staff, doors by kills, gate, four seals, way back",()=>
        {
            var t=TestWorld.With(typeof(SSQDisciplesNecropolisPast));var s=Pilgrim(t,t.Npc(32585),82);const int q=196;tale=q;
            Log(s).Stages[q]=1;Chat(t,s,32585,"SSQDisciplesNecropolisPast");Same(0,s.World.getInstanceId(),"too early");
            Log(s).Stages[q]=3;Chat(t,s,32585,"SSQDisciplesNecropolisPast");var w=Within(s,112);
            Chat(t,s,32586,"Script","_02.html","_03.html","_04.html","_05a.html","_06.html");Same(4,Stage(s,q),"task");Same(1L,Held(s,13808),"water");Same(1L,Held(s,15310),"sword");
            Chat(t,s,32598,"Script","_02.html");Same(1L,Held(s,13809),"staff");
            int[] foes=[27371,27372,27373,27374,27375,27376,27377,27378,27379],doors=[17240102,17240104,17240106,17240108,17240110],need=[4,10,18,28,40];int slain=0;
            for(int i=0;i<5;i++)
            {
                Check(!w.getDoor(doors[i])!.isOpen(),"door "+doors[i]+" is shut");
                while(slain<need[i])
                {
                    var n=Living(w,foes).MinBy(n=>n.calculateDistance2D(s.World));Check(n!=null,$"only {slain} foes");s.Walk(n!);Slay(t,s,n!);slain++;t.Run(100);
                }
                t.Run(5_500);Check(w.getDoor(doors[i])!.isOpen(),$"door {doors[i]} opens after {need[i]}");
            }
            Chat(t,s,32657,"SSQDisciplesNecropolisPast");Check(w.getDoor(17240111)!.isOpen(),"gate of the seal");t.Run(5000);
            Check(w.getNpc(32718)!.isScriptValue(1)&&w.getNpc(32715)!.isScriptValue(1),"Anakim and Lilith quarrel");
            var seals=Living(w,27384);Same(4,seals.Length,"seals");
            foreach(var n in seals){s.Walk(n);t.W.Activate();n.reduceCurrentHp(n.getMaxHp()*.95,s.World,null);Pass(t,300,s);n.reduceCurrentHp(5,s.World,null);Check(!n.isDead(),"a seal does not break");}
            Same(4L,Held(s,13846),"seals of binding");Pass(t,1500,s);t.Run(28_000);Pass(t,500,s);Check(Near(s.World,-89554,216078,300),$"back at the entrance: {s.World.getX()} {s.World.getY()}");
            Chat(t,s,32586,"Script","_10.html","_11.html","_12.html","_13.html");Same(5,Stage(s,q),"done");
            Chat(t,s,32587,"SSQDisciplesNecropolisPast");Pass(t,2000,s);Same(0,s.World.getInstanceId(),"outside");
        });
        Add("SSQSanctumOfTheLordsOfDawn","quest 195: disguise, devices, guards, password, contract, way out",()=>
        {
            var t=TestWorld.With(typeof(SSQSanctumOfTheLordsOfDawn));var s=Pilgrim(t,t.Npc(32575),82);const int q=195;tale=q;
            Log(s).Stages[q]=3;Log(s).Grant(13822,1);Chat(t,s,32575,"SSQSanctumOfTheLordsOfDawn");Same(0,s.World.getInstanceId(),"without disguise");
            void Disguise(){t.W.Activate();SkillData.getInstance().getSkill(6204,1)!.applyEffects(s.World,s.World);Pass(t,500,s);Same(113,s.World.getTransformationId(),"disguise");}
            Disguise();Chat(t,s,32575,"SSQSanctumOfTheLordsOfDawn");var w=Within(s,111);
            Chat(t,s,32578,"SSQSanctumOfTheLordsOfDawn");Check(w.getDoor(17240001)!.isOpen(),"first door");Same(1,w.getStatus(),"stage");
            Chat(t,s,32578,"SSQSanctumOfTheLordsOfDawn");Check(w.getDoor(17240003)!.isOpen(),"second door");int crowd=Living(w).Length;t.Run(36_000);Check(Living(w).Length>crowd,"priests after the film");
            var guard=Living(w,18834,18835,27351).First(n=>n.getScriptValue()==2);s.Walk(At(guard.getX()+40,guard.getY(),guard.getZ()));for(int i=0;i<20&&!Near(s.World,-77699,208905,300);i++)Pass(t,500,s);
            Check(Near(s.World,-77699,208905,300),$"a guard sends intruders to the save point: {s.World.getX()} {s.World.getY()}");
            Chat(t,s,32577,"SSQSanctumOfTheLordsOfDawn");Check(w.getDoor(17240005)!.isOpen(),"third door");
            Chat(t,s,32580,"Script");Same(1L,Held(s,13823),"contract");Pick(t,s,"02a.html");Pick(t,s,"SSQSanctumOfTheLordsOfDawn");Pass(t,2000,s);
            Check(Near(s.World,-75925,213399,300),$"back at the start: {s.World.getX()} {s.World.getY()}");Chat(t,s,32579,"SSQSanctumOfTheLordsOfDawn");Pass(t,2000,s);Same(0,s.World.getInstanceId(),"outside");
        });
        Add("SSQHideoutOfTheDawn","quests 198 and 10292: hideout, stranger, sculpture, way out",()=>
        {
            var t=TestWorld.With(typeof(SSQHideoutOfTheDawn));var s=Pilgrim(t,t.Npc(32593),82);const int q=198;tale=q;Log(s).Stages[197]=-1;
            Chat(t,s,32593,"Script","priest_wood_q0198_04.html","SSQHideoutOfTheDawn 32593-01.html");var w=Within(s,113);Same(1,Stage(s,q),"started");
            Chat(t,s,32597,"Script","_02.html","_03.html","_04.html","fight");Pass(t,500,s);var foe=t.W.Objects.Values.OfType<Npc>().FirstOrDefault(n=>n.getId()==27346);Check(foe!=null,"stranger");
            Same(w.getId(),foe!.getInstanceId(),"in the hideout");s.Walk(foe);Slay(t,s,foe);Pass(t,6000,s);Same(2,Stage(s,q),"beaten");Same(1L,Held(s,14355),"sculpture");
            Chat(t,s,32597,"Script","_09.html","_10.html","_11.html","_12.html");Same(3,Stage(s,q),"handed over");
            Chat(t,s,32617,"32617-01.html","32617-02.html");Pass(t,1000,s);Same(0,s.World.getInstanceId(),"outside");Check(Near(s.World,147072,23743,300),"Aden");
        });
        Add("SSQElcadiasTent","quests 10292 and 10293: tent, two creatures, way out",()=>
        {
            var t=TestWorld.With(typeof(SSQElcadiasTent));var s=Pilgrim(t,t.Npc(32862),82);const int q=10292;tale=q;Chat(t,s,32862,"SSQElcadiasTent");Same(0,s.World.getInstanceId(),"stranger");
            Log(s).Stages[q]=2;Log(s).Vars[q+"/memo"]="2";Chat(t,s,32862,"SSQElcadiasTent");Within(s,158);Chat(t,s,32784,"Script","32784-02.html","32784-03.html");Same(3,Stage(s,q),"marks wanted");
            Log(s).Grant(17226,10);Chat(t,s,32784,"Script","32784-05.html","32784-06.html","SPAWN");Same(5,Stage(s,q),"creatures come");Pass(t,500,s);
            foreach(int id in new[]{27422,27424}){var n=t.W.Objects.Values.OfType<Npc>().FirstOrDefault(n=>n.getId()==id&&n.Present);Check(n!=null&&n.getInstanceId()==s.World.getInstanceId(),"creature "+id);s.Walk(n!);Slay(t,s,n!);Pass(t,6000,s);}
            Same(6,Stage(s,q),"beaten");Chat(t,s,32784,"Script","32784-11.html","32784-12.html","32784-13.html");Same(7,Stage(s,q),"on to Hardin");
            Chat(t,s,32784,"SSQElcadiasTent");Pass(t,2000,s);Same(0,s.World.getInstanceId(),"outside");
        });
        Add("SSQLibraryOfSages","quest 10293: Sophia, Elcadia follows, the right pile of books",()=>
        {
            var t=TestWorld.With(typeof(SSQLibraryOfSages));var s=Pilgrim(t,t.Npc(32596),82);const int q=10293;tale=q;Log(s).Stages[q]=1;
            Chat(t,s,32596,"Script","32596-03.html","32596-04.html","SSQLibraryOfSages");var w=Within(s,156);Pass(t,3500,s);
            var guide=w.getNpc(32785)!;s.Walk(At(s.World.getX()+500,s.World.getY(),s.World.getZ()));for(int i=0;i<30;i++)Pass(t,500,s);Check(guide.calculateDistance2D(s.World)<250,"Elcadia follows: "+(int)guide.calculateDistance2D(s.World));
            Chat(t,s,32861,"Script","32861-02.html","32861-03.html","32861-04.html");Same(2,Stage(s,q),"Sophia");
            Chat(t,s,32785,"Script");Same(3,Stage(s,q),"Elcadia");Chat(t,s,32861,"Script","32861-07.html","32861-08.html");Same(4,Stage(s,q),"permission");
            Chat(t,s,32785,"Script","32785-07.html");Same(5,Stage(s,q),"idea");Chat(t,s,32861,"Script","32861-11.html");Same(6,Stage(s,q),"way");
            Chat(t,s,32861,"Script","TELEPORT2");Pass(t,1000,s);Check(Near(s.World,37355,-50065,300),"in the library");
            Chat(t,s,32810,"Script","32810-02.html");Same(6,Stage(s,q),"wrong books");Chat(t,s,32809,"Script","32809-02.html");Same(7,Stage(s,q),"biography");Same(1L,Held(s,17213),"book");
            t.Run(12_000);Chat(t,s,32785,"Script");Same(8,Stage(s,q),"shown to Elcadia");Chat(t,s,32863,"ENTER");Pass(t,1000,s);Check(Near(s.World,37063,-49813,300),"back in the hall");
            Chat(t,s,32861,"exit");Pass(t,2000,s);Same(0,s.World.getInstanceId(),"outside");Check(!guide.Present,"Elcadia left");
        });
        Add("SSQMonasteryOfSilence","quest 10294: four rooms, four books, watchers",()=>
        {
            var t=TestWorld.With(typeof(SSQMonasteryOfSilence));var s=Pilgrim(t,t.Npc(32815),82);const int q=10294;tale=q;Log(s).Stages[q]=1;
            Chat(t,s,32815,"Script","SSQMonasteryOfSilence");var w=Within(s,151);Pass(t,2000,s);Check(w.getDoors().Count(d=>d.isOpen())>=16,"doors of the rooms");
            Chat(t,s,32792,"Script","32792-02.html","32792-03.html","32792-04.html","32792-05.html","TELE2");Same(2,Stage(s,q),"search");Pass(t,2500,s);Check(Near(s.World,85794,-249788,300),"central room");
            foreach(var (gate,desk,book,watch,done) in new[]{(32817,32821,"RIGHT_BOOK1",32804,"DONE1"),(32818,32825,"RIGHT_BOOK2",32805,"DONE2"),(32819,32829,"RIGHT_BOOK3",32806,"DONE3"),(32820,32833,"RIGHT_BOOK4",32807,"DONE4")})
            {
                Chat(t,s,gate);Pick(t,s,Links(s)[0]);Pass(t,1000,s);Chat(t,s,desk,"Script",book);Chat(t,s,watch,"Script",done,"-06.html","-07.html","CENTER");Pass(t,1000,s);
                Check(Near(s.World,85794,-249788,300),$"back in the centre after {book}: {s.World.getX()} {s.World.getY()}");
            }
            Pass(t,25_000,s);Check(t.Npcs(32888).Count==1&&t.Npcs(32797).Count>=1&&t.Npcs(32793).Count>=1,$"thoughts of Jude and Solina: {t.Npcs(32888).Count} {t.Npcs(32797).Count} {t.Npcs(32793).Count}");Chat(t,s,32803,"Script");Same(3,Stage(s,q),"all books");Chat(t,s,32803,"Script","BACK");Pass(t,1000,s);
            Chat(t,s,32792,"Script","32792-08.html");Same(-1,Stage(s,q),"finished");
            var guide=w.getNpc(32787)!;Chat(t,s,32792,"EXIT");Pass(t,2000,s);Same(0,s.World.getInstanceId(),"outside");Check(!guide.Present,"Elcadia left");
        });
        Add("SSQMonasteryOfSilence","quest 10295: relics, four guards, tomb, four guards, Solina",()=>
        {
            var t=TestWorld.With(typeof(SSQMonasteryOfSilence));var s=Pilgrim(t,t.Npc(32815),82);const int q=10295;tale=q;Log(s).Stages[10294]=2;tale=10294;
            Chat(t,s,32815,"Script","SSQMonasteryOfSilence");tale=q;var w=Within(s,151);Log(s).Stages[10294]=-1;
            Chat(t,s,32792,"Script","32792-02.htm","32792-03.htm");Same(1,Stage(s,q),"started");Chat(t,s,32792,"Script","ENTER_Q10295");Pass(t,2500,s);Check(Near(s.World,45545,-249423,300),"tomb");
            foreach(var (altar,item) in new[]{(32857,17231),(32858,17230),(32859,17228),(32860,17229)}){Chat(t,s,altar,"Script",altar+"-02.html");Same(1L,Held(s,item),"relic "+item);}
            foreach(var (device,use,foe) in new[]{(32838,"USE_SCROLL",18952),(32839,"USE_SHIELD",18953),(32840,"USE_SWORD",18954),(32841,"USE_STAFF",18955)})
            {
                Chat(t,s,device,"Script",device+"-02.html",use);var n=Living(w,foe);Same(1,n.Length,"guard "+foe);s.Walk(n[0]);Slay(t,s,n[0]);Pass(t,6000,s);
            }
            Same(2,Memo(s,q),"four guards");Chat(t,s,32837,"Script","32837-02.html","CASKET_ROOM");Pass(t,1000,s);Chat(t,s,32843,"Script","TOMB_GUARDIAN_SPAWN");Pass(t,500,s);
            Same(8,Living(w,27403).Length,"trainees");Same(8,Living(w,27404).Length,"supplicants");foreach(var n in Living(w,18956,18957,18958,18959)){s.Walk(n);Slay(t,s,n);Pass(t,6000,s);}
            Same(3,Memo(s,q),"tomb open");Check(w.getDoor(21100018)!.isOpen(),"door of the tomb");Chat(t,s,32842,"Script","SOLINAS_RESTING_PLACE");Pass(t,1000,s);
            Chat(t,s,32793,"Script","32793-02.html","32793-03.html","32793-04.html","32793-05.html","32793-06.html","32793-07.html","32793-08.html","ERIS_OFFICE");Pass(t,1000,s);Same(3,Stage(s,q),"Solina");
            Chat(t,s,32792,"Script");Same(-1,Stage(s,q),"finished");
        });
        Add("SSQMonasteryOfSilence","quest 10296: Etis van Etina",()=>
        {
            var t=TestWorld.With(typeof(SSQMonasteryOfSilence));var s=Pilgrim(t,t.Npc(32815),82);const int q=10296;tale=q;Log(s).Stages[10295]=-1;
            Chat(t,s,32815,"Script","SSQMonasteryOfSilence");var w=Within(s,151);Chat(t,s,32792,"Script","32792-02.htm","32792-03.htm");Same(1,Stage(s,q),"started");
            Chat(t,s,32792,"Script","START_MOVIE_Q10296");Same(2,Stage(s,q),"on the way");t.Run(61_000);Pass(t,1000,s);Check(Near(s.World,76736,-241021,400),$"in space after the film: {s.World.getX()} {s.World.getY()}");
            var etis=Living(w,18949);Same(1,etis.Length,"Etis");s.Walk(etis[0]);Slay(t,s,etis[0]);Pass(t,6000,s);Same(3,Memo(s,q),"beaten");t.Run(63_000);Pass(t,500,s);
            Check(w.getNpc(32787)!.calculateDistance2D(s.World)<300,"Elcadia comes back");Chat(t,s,32787,"Script","EXIT");Pass(t,2000,s);Same(0,s.World.getInstanceId(),"outside");Same(3,Stage(s,q),"on to Elcadia");
        });
    }
    static void Hideout(Type type,int q,int before,int template)
    {
        var t=TestWorld.With(type);var s=Pilgrim(t,t.Npc(32020),82);Log(s).Stages[before]=-1;tale=q;
        Chat(t,s,32020,"Script");while(Links(s).Find(l=>l.StartsWith("Script Q")) is {} on&&Links(s).All(l=>!l.Contains("JiniaGuildHideout")))Pick(t,s,on);
        Pick(t,s,type.Name);var w=Within(s,template);Same(2,Stage(s,q),"inside");
        void Tell(int id){Chat(t,s,id,"Script");for(int i=0;i<30&&Links(s).Find(l=>l.StartsWith("Script Q"+q)) is {} on&&s.World.getInstanceId()==w.getId();i++)Pick(t,s,on);}
        for(int i=0;i<6&&s.World.getInstanceId()==w.getId();i++){Tell(32760);if(s.World.getInstanceId()==w.getId()&&t.Npcs(32761).Any(n=>n.getInstanceId()==w.getId()))Tell(32761);if(s.World.getInstanceId()==w.getId()&&t.Npcs(32762).Any(n=>n.getInstanceId()==w.getId()))Tell(32762);}
        Pass(t,1500,s);Same(0,s.World.getInstanceId(),$"outside; stage {Stage(s,q)}, memo {Memo(s,q)}: {Brief(s)}");Check(Stage(s,q)==-1||Stage(s,q)>=4,"stage "+Stage(s,q));
        t.Run(2000);t.W.Activate();Check(InstanceManager.getInstance().getInstance(w.getId())==null,"closed");
    }
}
