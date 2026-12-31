using HighFiveWorld;
using PlayerClass=HighFiveQuests.PlayerClass;
using System.Text.RegularExpressions;

internal static partial class WorldPortChecks
{
    static void First(TestWorld t,Npc n,TestSession s){t.W.Activate();s.Page="";Sole(t).notifyFirstTalk(n,s.World);}
    /// <summary>The page on screen is this file, whatever was filled into its blanks.</summary>
    static void Shown(TestWorld t,TestSession s,string file)
    {
        t.W.Activate();string? raw=Sole(t).getHtm(s.World,file);Check(raw!=null,"no page "+file);
        string Plain(string x)=>Regex.Replace(x,@"\s+"," ").Trim();string page=Plain(s.Page);
        foreach(string part in Regex.Split(Plain(raw!),@"%[A-Za-z0-9_]+%"))
            if(!page.Contains(part.Trim()))throw new InvalidDataException($"{file} expected, got: {(page.Length>160?page[..160]:page)}");
    }
    static void Page(TestWorld t,Npc n,TestSession s,string e,string file){Ask(t,e,n,s);Shown(t,s,file);}
    static HighFiveQuests.Clan Clan(TestSession s,string name,int level=5)
    {
        Check(s.Q.Clans!.Create(s.Q,name),"clan "+name);s.Q.Guild!.Level=level;return s.Q.Guild;
    }
    static Castle Lord(TestWorld t,TestSession s,int castle){t.W.Activate();Clan(s,"Lords"+castle).Castle=castle;t.Run(1500);var c=CastleManager.getInstance().getCastleById(castle)!;Same(s.Q.Guild!.Id,c.getOwnerId(),"owner");return c;}
    static void Siege(TestWorld t,Castle c,bool on,int towers=3){t.W.Activate();var s=c.Inner.getSiege();s.Towers=towers;s.EndsAt=on?GameWorld.Now+7200000:0;t.Run(1500);Same(on,c.getSiege().isInProgress(),"siege");}
    static long Adena(TestSession s)=>Bag(s,57);

    static void Services()
    {
        Add("Venom","siege wakes him, fallen towers send him to the throne, end of siege, death and cube",()=>
        {
            var t=TestWorld.With(typeof(Venom));t.Run(1000);var c=CastleManager.getInstance().getCastleById(8)!;
            var v=t.Npc(29054);var keeper=t.Npc(35506);var a=Lone(t,80,v);
            First(t,keeper,a);Shown(t,a,"35506.html");Siege(t,c,true);Check(Timer(t,"tower_check",v),"watches the towers");
            v.setCurrentHp(v.getMaxHp());t.Run(31_000);Check(!Near(v,11025,-49152),"stays while towers stand");
            c.Inner.getSiege().Towers=1;t.Run(31_000);Check(Near(v,11025,-49152,1500),$"throne, not {v.getX()},{v.getY()}");
            a.World.teleToLocation(v.getLocation());Lucky(400,"teleports an attacker away",_=>{Hit(t,v,a,1);t.Run(3000);return !Near(a.World,v.getX(),v.getY(),900);});
            Siege(t,c,false);Check(Near(v,11882,-49216,300),"back to the prison");Check(!Timer(t,"tower_check",v),"no more watch");
            Kill(t,v,a);var cube=t.Npc(29055);Check(Near(cube,12047,-49211),"cube");a.World.teleToLocation(cube.getLocation());int moves=a.Moves;Talk(t,cube,a);Check(a.Moves>moves,"cube leads out");
            t.Run(121_000,1000);Same(0,t.Npcs(29055).Count,"cube goes after two minutes");
            var r=Restart(t,typeof(Venom));r.Run(1000);Same(0,r.Npcs(29054).Count,"dead until the next siege");
        });
        Add("AltarsOfSacrifice","raid boss comes and goes every four hours, not while it fights",()=>
        {
            var t=TestWorld.With(typeof(AltarsOfSacrifice));int Bosses()=>t.W.Objects.Values.OfType<Npc>().Count(n=>n.Present&&(n.getSpawn()==null||n.getId() is >=25735 and <=25800)&&n.isRaid());
            int natural=Bosses();t.Run(239*60_000,5000);Same(natural,Bosses(),"nobody before four hours");t.Run(61_000);int came=Bosses()-natural;Same(12,came,"one per altar with bosses");
            var b=t.Npc(25750);Check(Math.Sqrt(Math.Pow(b.getX()-1851,2)+Math.Pow(b.getY()-21697,2)) is >200 and <700,"near its altar");
            t.Run(238*60_000,5000);var a=Lone(t,80,b);for(int i=0;i<13;i++){b.setCurrentHp(b.getMaxHp());Hit(t,b,a,1);t.Run(10_000);}
            Check(b.Present,"stays while it fights");Same(natural+1,Bosses(),"others left");a.World.teleToLocation(Field);t.Run(120_000);Check(!b.Present,"leaves when calm");
        });
        Add("AvantGarde","pages, transformation, certificates cancelled for a fee",()=>
        {
            var t=TestWorld.With(typeof(AvantGarde),typeof(SubClassSkills));var n=t.Npc(32323);var a=Lone(t,80,n,88);var low=Lone(t,30,n,0);
            First(t,n,a);Shown(t,a,"32323-01.html");Page(t,n,a,"32323-05.html","32323-05.html");Page(t,n,low,"LearnTransformationSkill","32323-03.html");Page(t,n,low,"BuyTransformationItems","32323-04.html");
            Page(t,n,a,"CancelCertification","32323-07.html");a.World.addSubClass(5,1);Page(t,n,a,"CancelCertification","32323-08no.html");
            a.Q.P.Grant(57,20_000_000);Page(t,n,a,"CancelCertification","32323-10no.html");Same(20_000_000L,Adena(a),"nothing to cancel, nothing paid");
            t.W.Activate();a.World.addSkill(SkillData.getInstance().getSkill(631,1)!,true);a.World.getVariables().set("EmergentAbility65-1","631;");Page(t,n,a,"CancelCertification","32323-09no.html");
            Same(20_000_000L-PlayerConfig.FEE_DELETE_SUBCLASS_SKILLS,Adena(a),"fee");Check(a.World.getKnownSkill(631)==null&&a.World.getVariables().getString("EmergentAbility65-1","")=="0","skill and mark gone");
            Page(t,n,a,"LearnSubClassSkill","32323-08.html");
        });
        Add("CastleAmbassador","contract, refusal and the hour without an answer",()=>
        {
            var t=TestWorld.With(typeof(CastleAmbassador));var a=Lone(t,80,Field);var b=Lone(t,80,At(-80000,151000,-3000));Lord(t,b,5);
            var fort=FortManager.getInstance().getFortById(107)!;Clan(a,"Knights").Fort=107;t.Run(1500);
            Npc Envoy()=>t.W.Objects.Values.OfType<Npc>().First(n=>n.Present&&fort.getCastleIdByAmbassador(n.getId())==5&&n.getFort()==fort);
            var e=Envoy();First(t,e,b);Shown(t,b,"ambassador-03.html");First(t,e,a);Shown(t,a,fort.isBorderFortress()?"ambassador-01.html":"ambassador.html");
            Page(t,e,a,"signed","ambassador-05.html");Same(2,fort.getFortState(),"state");Same(5,fort.getContractedCastleId(),"contract");Same(5,a.Q.Guild!.ContractedCastle,"clan");t.Run(3_605_000,1000);Check(!e.Present,"envoy leaves");
            a.Q.Guild.Fort=0;a.Q.Guild.ContractedCastle=0;t.Run(1500);a.Q.Guild.Fort=107;t.Run(1500);e=Envoy();Page(t,e,a,"rejected","ambassador-02.html");Same(1,fort.getFortState(),"independent");t.Run(3_605_000,1000);
            a.Q.Guild.Fort=0;t.Run(1500);a.Q.Guild.Fort=107;t.Run(1500);e=Envoy();t.Run(3_605_000,1000);Same(1,fort.getFortState(),"silence means independence");Check(!e.Present,"envoy left");
        });
        Add("CastleCourtMagician","only owners, ten epaulettes for one talisman",()=>
        {
            var t=TestWorld.With(typeof(CastleCourtMagician));var n=t.Npc(35648);var a=Lone(t,80,n);First(t,n,a);Shown(t,a,"courtmagician-01.html");Page(t,n,a,"giveTalisman","courtmagician-01.html");
            Lord(t,a,n.getCastle().getResidenceId());First(t,n,a);Shown(t,a,"courtmagician.html");Page(t,n,a,"giveTalisman","courtmagician-06.html");
            a.Q.P.Grant(9912,205);for(int i=0;i<20;i++)Page(t,n,a,"giveTalisman","courtmagician-04.html");Same(5L,Bag(a,9912),"ten each");
            Same(20L,a.Q.P.Bag.Where(x=>x.Key!=9912).Sum(x=>x.Value),"one talisman each");
        });
        Add("ClassMaster","off in the shipped configuration",()=>
        {
            var t=TestWorld.With(typeof(ClassMaster));Same(0,t.Npcs(31756).Count+t.Npcs(31757).Count,"not spawned");
            var n=Put(t,31756,Field);var a=Lone(t,80,n);Ask(t,"firstclass",n,a);Same("",a.Page,"disabled");Ask(t,"setclass 88",n,a);Same(0,a.World.getClassId(),"class kept");
        });
        Add("ClassMaster","switched on: class change with its price, noblesse, level limits",()=>
        {
            TestWorld t;
            // The option is read once, when the world starts.
            try{WorldScript.Amend=(path,file)=>{var o=file.Descendants("classMaster").Single();o.SetAttributeValue("classChangeEnabled","true");o.SetAttributeValue("spawnClassMasters","true");return file;};t=TestWorld.With(typeof(ClassMaster));}
            finally{WorldScript.Amend=null;}
            Same(26,t.Npcs(31756).Count,"masters");Same(26,t.Npcs(31757).Count,"masters");var n=t.Npc(31756);var low=Lone(t,19,n);First(t,n,low);Shown(t,low,"test_server_helper001.html");
            Ask(t,"setclass 1",n,low);Same(0,low.World.getClassId(),"too young");var a=Lone(t,76,n);Ask(t,"setclass 1",n,a);Shown(t,a,"test_server_helper021.html");Same(1,a.World.getClassId(),"warrior for free");
            Ask(t,"setclass 2",n,a);Shown(t,a,"cc_options.html");Ask(t,"setclass 2 1",n,a);Same(1,a.World.getClassId(),"no money");a.Q.P.Grant(57,1_500_000);Ask(t,"setclass 5 1",n,a);Same(1,a.World.getClassId(),"not a child class");Ask(t,"setclass 2 1",n,a);Same(2,a.World.getClassId(),"gladiator");Same(500_000L,Adena(a),"a million");
            Page(t,n,low,"setnoble","test_server_helper025a.html");Page(t,n,a,"setnoble","test_server_helper025.html");Check(a.World.isNoble(),"noble");
        });
        Add("EquipmentSetPack","one pack by profession, then the checker goes",()=>
        {
            var t=TestWorld.With(typeof(EquipmentSetPack));
            foreach(var (npc,job,pack) in new[]{(32702,90,15194),(32703,94,15202),(13284,88,16970),(32702,88,15196),(32702,53,15210)})
            {
                var a=Lone(t,80,Field,job);var n=Put(t,npc,Field);n.setSummoner(a.World);t.Run(500);Same(1L,Bag(a,pack),$"pack {pack} for {job}: "+string.Join(',',a.Q.P.Bag.Keys));t.Run(5000);Check(!n.Present,"gone");Same(1L,a.Q.P.Bag.Values.Sum(),"only once");
            }
        });
        Add("FortressSiegeManager","every refusal, the fee, registration and withdrawal",()=>
        {
            var t=TestWorld.With(typeof(FortressSiegeManager));var fort=FortManager.getInstance().getFortById(102)!;fort.Populate();var n=t.Npc(35690);Check(n.getFort()==fort,"his fortress");var a=Lone(t,80,n);
            Page(t,n,a,"register","FortressSiegeManager-02.html");var clan=Clan(a,"Raiders",3);Page(t,n,a,"register","FortressSiegeManager-04.html");clan.Level=5;Page(t,n,a,"register","FortressSiegeManager-03.html");
            a.Q.P.Grant(57,1_000_000);Ask(t,"register",n,a);Check(fort.getSiege().checkIsAttacker(clan),"registered");Same(750_000L,Adena(a),"fee");Page(t,n,a,"register","FortressSiegeManager-06.html");
            t.Run(2_990_000,1000);Check(n.Present,"merchant waits");t.Run(20_000);Check(!n.Present&&t.Npcs(35690).Count==0,"and leaves ten minutes before the battle");Check(Told(a,ServerPackets.SYSTEM_MESSAGE),"countdown");Check(!t.Until(()=>fort.getSiege().isInProgress(),580_000,1000),"not within the hour");Check(t.Until(()=>fort.getSiege().isInProgress(),20_000,1000),"starts after an hour");t.W.Activate();fort.getSiege().endSiege();Check(!fort.getSiege().checkIsAttacker(clan),"list cleared");
            t.Run(10_790_000,2000);Same(0,t.Npcs(35690).Count,"away for three hours");t.Run(20_000);n=t.Npc(35690);Ask(t,"register",n,a);Ask(t,"cancel",n,a);Check(!fort.getSiege().checkIsAttacker(clan),"withdrawn");
            clan.Fort=fort.getResidenceId();t.Run(1500);Ask(t,"register",n,a);Shown(t,a,"FortressSiegeManager-12.html");
        });
        Add("HealerTrainer","skill transfer: who may learn, price of forgetting",()=>
        {
            var t=TestWorld.With(typeof(HealerTrainer));var n=t.Npc(30022);var a=Lone(t,80,n,97);var fighter=Lone(t,80,n,88);var young=Lone(t,60,n,16);
            First(t,n,a);Shown(t,a,"30022.html");Page(t,n,a,"SkillTransfer","main.html");Page(t,n,fighter,"SkillTransferLearn","30022-noteach.html");Page(t,n,young,"SkillTransferLearn","learn-lowlevel.html");Page(t,n,young,"SkillTransferCleanse","cleanse-no.html");
            a.Q.Outbox.Clear();Ask(t,"SkillTransferLearn",n,a);Check(Told(a,ServerPackets.ACQUIRE_SKILL_LIST),"list of skills");
            t.W.Activate();var learn=SkillTreeData.getInstance().getTransferSkillTree(PlayerClass.CARDINAL).values().First();int need=(int)learn.getRequiredItems()[0].getCount();
            a.World.addSkill(SkillData.getInstance().getSkill(learn.getSkillId(),learn.getSkillLevel())!,true);a.Q.P.Grant(57,PlayerConfig.FEE_DELETE_TRANSFER_SKILLS+5);Ask(t,"SkillTransferCleanse",n,a);
            Same(5L,Adena(a),"fee");Same((long)need,Bag(a,15307),"book returned");Check(a.World.getKnownSkill(learn.getSkillId())==null,"forgotten");a.Q.P.Grant(57,PlayerConfig.FEE_DELETE_TRANSFER_SKILLS);Page(t,n,a,"SkillTransferCleanse","cleanse-no_skills.html");
        });
        Add("MercenaryCaptain","level, striders for badges, certificates, siege pages",()=>
        {
            var t=TestWorld.With(typeof(MercenaryCaptain));t.Run(1000);var n=t.Npcs(36481).FirstOrDefault()??Put(t,36481,CastleManager.getInstance().getCastleById(1)!.getZone().Shape.RandomPoint());
            var a=Lone(t,80,n,88);var low=Lone(t,39,n,1);First(t,n,low);Shown(t,low,"36481-08.html");First(t,n,a);Shown(t,a,"36481-01.html");Page(t,n,a,"36481-02.html","36481-02.html");Page(t,n,a,"36481-03.html","36481-03.html");Check(a.Page.Contains("50")&&a.Page.Contains("80"),"prices");
            Page(t,n,a,"strider 0","36481-07.html");a.Q.P.Grant(13757,135);Page(t,n,a,"strider 1","36481-09.html");Same(1L,Bag(a,4423),"star strider");Page(t,n,a,"strider 3","36481-09.html");Same(1L,Bag(a,14819),"guardian strider");Same(5L,Bag(a,13757),"50 + 80 badges");
            Page(t,n,a,"elite","36481-10.html");a.Q.Outbox.Clear();a.Q.P.Grant(13767,1);Ask(t,"elite",n,a);Check(Told(a,ServerPackets.MULTI_SELL_LIST),"shop");
            var c=Lord(t,a,1);First(t,n,a);Shown(t,a,"36481-04.html");Siege(t,c,true);First(t,n,a);Shown(t,a,"36481-05.html");
            a.Q.Outbox.Clear();a.World.teleToLocation(n.getLocation());t.Run(3_600_000,1000);Check(Timer(t,"say",n),"calls every hour");
        });
        Add("Minigame","torch, order shown and repeated, mistakes, chest",()=>
        {
            var t=TestWorld.With(typeof(Minigame));t.Run(1000);var n=t.Npc(32758);var a=Lone(t,80,n);var b=Lone(t,80,n);
            First(t,n,a);Shown(t,a,"32758.html");Page(t,n,a,"restart","32758-05.html");
            var pots=t.Npcs(18913).Where(p=>p.calculateDistance2D(n)<1000).ToArray();Same(9,pots.Length,"furnaces");
            var script=t.Script<Minigame>();var f=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Instance;
            object room=((System.Collections.IEnumerable)typeof(Minigame).GetField("_rooms",f)!.GetValue(script)!).Cast<object>().First(r=>r.GetType().GetField("_manager",f)!.GetValue(r)==n);
            T Of<T>(string field)=>(T)room.GetType().GetField(field,f)!.GetValue(room)!;
            void Begin(){a.Q.P.Grant(15540,1);Ask(t,"restart",n,a);Same(0L,Bag(a,15540),"unlit torch taken");t.Run(40_000);}
            Begin();Same(1L,Bag(a,15485),"torch");First(t,n,b);Shown(t,b,"32758-04.html");First(t,n,a);Shown(t,a,"32758-07.html");Page(t,n,b,"restart",Bag(b,15540)==0&&!Of<bool>("_started")?"32758-05.html":"32758-04.html");
            void Light(int pot){var p=Of<Npc[]>("_burners")[pot];a.World.teleToLocation(p.getLocation());t.W.Activate();a.World.setTarget(p);var torch=a.World.getInventory().getItemByItemId(15485)!;Check(ItemHandler.getInstance().getHandler(new(15485))!.onItemUse(a.World,torch,false),"torch is raised");t.Run(3500);}
            int[] order=Of<int[]>("_order");Light((order[0]+1)%9);Same(2,Of<int>("_attemptNumber"),"one mistake");Same(0,t.Npcs(18911).Count,"no chest");
            t.Run(3000);foreach(int pot in order.ToArray())Light(pot);Same(1,t.Npcs(18911).Count,"chest for the right order");
            t.Run(5000);Check(!Of<bool>("_started"),"room is free");First(t,n,b);Shown(t,b,"32758.html");t.Run(180_000,1000);Same(0,t.Npcs(18911).Count,"chest leaves after three minutes");
        });
        Add("NevitsHerald","dragon's death: heralds in eleven towns for four hours, one blessing at a time",()=>
        {
            var t=TestWorld.With(typeof(NevitsHerald));var d=Put(t,29068,Field);var a=Lone(t,85,Field);a.Q.Outbox.Clear();Kill(t,d,a);Same(11,t.Npcs(4326).Count,"heralds");Check(a.Q.Outbox.Any(p=>p[0]==0xfe),"announced");
            var second=Put(t,29028,Field);Kill(t,second,a);Same(11,t.Npcs(4326).Count,"not twice");
            var n=t.Npcs(4326)[0];a.World.teleToLocation(n.getLocation());First(t,n,a);Shown(t,a,"4326.htm");Ask(t,"buff",n,a);t.Run(6000);Check(a.World.isAffectedBySkill(23312),"blessing");a.World.stopAllEffects();SkillCaster.triggerCast(a.World,a.World,SkillData.getInstance().getSkill(9115,1));Page(t,n,a,"buff","4326-1.htm");
            t.Run(14_400_000,1000);Same(0,t.Npcs(4326).Count,"gone after four hours");
        });
        Add("NewbieGuide","pages by race and level, buffs, travel",()=>
        {
            var t=TestWorld.With(typeof(NewbieGuide));var n=t.Npc(30598);var a=Lone(t,5,n);var elf=Lone(t,8,n,18);
            Page(t,n,a,"-7;1","30598-f05.htm");Page(t,n,elf,"-7;1","30598-003.htm");Page(t,n,a,"-7;2","buffs-low-level.htm");
            foreach(var (level,job,page) in new[]{(10,0,"30598-f10.htm"),(15,0,"30598-f15.htm"),(20,0,"30598-f20.htm"),(7,10,"30598-m07.htm"),(14,10,"30598-m14.htm"),(20,10,"30598-m20.htm"),(21,0,"30598-002.htm")})Page(t,n,Lone(t,level,n,job),"-7;1",page);
            var c=Lone(t,20,n);Ask(t,"-7;2",n,c);Check(new[]{4322,4323,5637,4324,4325,4326,4327}.All(c.World.isAffectedBySkill),"fighter's blessings: "+string.Join(',',new[]{4322,4323,5637,4324,4325,4326,4327}.Where(i=>!c.World.isAffectedBySkill(i))));
            var m=Lone(t,20,n,10);Ask(t,"-7;2",n,m);Check(new[]{4322,4323,4328,4329,4330,4331}.All(m.World.isAffectedBySkill)&&!m.World.isAffectedBySkill(4327),"mystic's blessings");
            Page(t,n,c,"teleport_1","teleport-big-level.htm");var y=Lone(t,19,n);Page(t,n,y,"teleport","30598-teleport.htm");Ask(t,"teleport_1",n,y);Check(y.Moves==1&&Near(y.World,115632,-177996),"to the dwarves");
        });
        Add("PriestOfBlessing","voice and hourglass, price by level, twenty hours apart, kept over a restart",()=>
        {
            var t=TestWorld.With(typeof(PriestOfBlessing));Same(17,t.Npcs(32783).Count,"priests");var n=t.Npc(32783);var a=Lone(t,45,n);First(t,n,a);Check(a.Page.Contains("110,000")||a.Page.Contains("110000"),"price in the page");
            Page(t,n,a,"buy_voice","32783-adena.htm");a.Q.P.Grant(57,1_000_000);Ask(t,"buy_voice",n,a);Same(1L,Bag(a,17094),"voice");Same(900_000L,Adena(a),"price");Ask(t,"buy_voice",n,a);Same(1L,Bag(a,17094),"once");
            Ask(t,"buy_hourglass",n,a);Same(790_000L,Adena(a),"hourglass price");Same(1L,Enumerable.Range(17105,5).Sum(i=>Bag(a,i)),"hourglass of level 40-51");
            t.Run(19*3_600_000,60_000);Ask(t,"buy_voice",n,a);Same(1L,Bag(a,17094),"still too early");t.Run(3_660_000,60_000);Ask(t,"buy_voice",n,a);Same(2L,Bag(a,17094),"after twenty hours");
        });
        Add("PrisonGuards","timer holders are hated and may win stamps, others turn to stone",()=>
        {
            var t=TestWorld.With(typeof(PrisonGuards));t.Run(1000);var g=t.Npc(18368);var h=t.Npc(18367);var a=Lone(t,80,g);Check(h.isImmobilized()&&h.isInvul(),"head stands still");
            t.Run(15_000);Check(g.getHating(a.World)<=0,"ignores strangers");Hit(t,g,a,1);t.Run(8000);Check(a.World.isAffectedBySkill(4578),"stone");Check(g.getHating(a.World)<=0,"forgets");
            t.W.Activate();a.World.stopAllEffects();Cast(t,a,g,1011);t.Run(8000);Check(a.World.isAffectedBySkill(4098),"silence for casting");a.World.stopAllEffects();
            t.W.Activate();SkillCaster.triggerCast(a.World,a.World,SkillData.getInstance().getSkill(5239,1));Check(a.World.isAffectedBySkill(5239),"timer");a.World.teleToLocation(h.getLocation());h.setInvul(false);
            Lucky(300,"stamp",_=>{Hit(t,h,a,1);return Bag(a,10013)>0;});for(int i=0;i<100;i++)Hit(t,h,a,1);Same(1L,Bag(a,10013),"one per ten minutes");
            a.World.teleToLocation(Field);g.teleToLocation(new HighFiveWorld.Location(g.getSpawn()!.getX()+800,g.getSpawn()!.getY(),g.getZ()));t.Run(60_000);Check(g.calculateDistance2D(g.getSpawn()!)<=60,"comes home");
        });
        Add("Selina","badges open the shop, coins leave when the spell lands",()=>
        {
            var t=TestWorld.With(typeof(Selina));var n=t.Npc(31556);var a=Lone(t,80,n);First(t,n,a);Shown(t,a,"31556-09.html");a.Q.P.Grant(7246,1);First(t,n,a);Shown(t,a,"31556-01.html");a.Q.P.Grant(7247,1);First(t,n,a);Shown(t,a,"31556-08.html");
            Page(t,n,a,"4359","31556-02.html");a.Q.P.Grant(7251,9);Ask(t,"4356",n,a);t.Run(8000);Check(a.World.isAffectedBySkill(4356),"buff");Same(3L,Bag(a,7251),"six coins");Page(t,n,a,"4357","31556-02.html");
        });
        Add("SiegeGuards","guards chase intruders, spare the garrison, leave with the siege",()=>
        {
            var t=TestWorld.With(typeof(SiegeGuards));t.Run(1000);var c=CastleManager.getInstance().getCastleById(1)!;var lord=Lone(t,80,Field);Siege(t,c,true);
            var ids=ResidenceData.Guards[1].Select(r=>int.Parse(r[1])).ToHashSet();var guards=t.W.Objects.Values.OfType<Npc>().Where(n=>n.Present&&ids.Contains(n.getId())&&n.getScriptValue()==1).ToArray();Check(guards.Length>5,"guards "+guards.Length);
            var g=guards.First(x=>x.getAggroRange()>100);var spy=Lone(t,80,g);t.Run(18_000);Check(guards.Any(x=>x.getHating(spy.World)>0),"attack an outsider");
            // Only a castle without a lord has this garrison. They now belong to whoever takes it.
            Lord(t,lord,1);lord.World.teleToLocation(g.getLocation());t.Run(18_000);Check(guards.All(x=>x.getHating(lord.World)<=0),"spare the defenders");
            Siege(t,c,false);t.Run(1000);Check(guards.All(x=>!x.Present),"dismissed");
        });
        Add("SubclassCertification","certificates per level, once each",()=>
        {
            var t=TestWorld.With(typeof(SubclassCertification));var n=t.Npc(30026);var a=Lone(t,80,n,88);Talk(t,n,a);Shown(t,a,"Main.html");Page(t,n,a,"GetCertified","NotSubclass.html");
            t.W.Activate();Check(a.World.addSubClass(9,1)&&a.World.setActiveClass(1),"subclass");Page(t,n,a,"GetCertified","NotMinLevel.html");a.Q.P.Xp=Realm.Data.ExpForLevel(70);Same(70,a.World.getLevel(),"level");
            Page(t,n,a,"GetCertified","CertificationList.html");Page(t,n,a,"lvl65Emergent","GetAbility.html");Page(t,n,a,"lvl65Emergent","AlreadyReceived.html");Page(t,n,a,"lvl70Emergent","GetAbility.html");Same(2L,Bag(a,10280),"two certificates");
            Page(t,n,a,"lvl75Class","LowLevel.html");a.Q.P.Xp=Realm.Data.ExpForLevel(80);Page(t,n,a,"lvl75Class","GetAbility.html");Same(1L,Bag(a,10283),"rogue ability");Page(t,n,a,"lvl75Master","AlreadyReceived.html");Page(t,n,a,"lvl80Class","GetAbility.html");Same(1L,Bag(a,10290),"rogue transformation");
        });
        Add("TerritoryManagers","badges, noblesse with its quests, rewards of the war",()=>
        {
            var t=TestWorld.With(typeof(TerritoryManagers));t.Run(1000);var n=t.Npcs(36490).FirstOrDefault()??Put(t,36490,CastleManager.getInstance().getCastleById(1)!.getZone().Shape.RandomPoint());
            var a=Lone(t,80,n,88);First(t,n,Lone(t,30,n));First(t,n,a);Shown(t,a,"36490.html");Page(t,n,a,"BuyProducts","36490-02.html");Page(t,n,a,"MakeMeNoble","36490-02.html");a.Q.P.Grant(13757,130);a.Q.P.Grant(7678,1);
            a.Q.Outbox.Clear();Ask(t,"BuyProducts",n,a);Check(Told(a,ServerPackets.MULTI_SELL_LIST),"shop");Ask(t,"MakeMeNoble",n,a);Check(a.World.isNoble(),"noble");Same(30L,Bag(a,13757),"hundred badges");Same(1L,Bag(a,7694),"tiara");Same(0L,Bag(a,7678),"quest item gone");
            Page(t,n,a,"MakeMeNoble","36490-02.html");a.Q.P.Grant(13757,100);Page(t,n,a,"MakeMeNoble","36490-05.html");Ask(t,"CalcRewards",n,a);Shown(t,a,"reward-0a.html");
        });
        Add("TurekOrcs","hurt ones flee to their friends and come back with them",()=>
        {
            var t=TestWorld.With(typeof(TurekOrcs));t.Run(1000);var o=t.W.Objects.Values.OfType<Npc>().First(n=>n.Present&&n.getId() is 20494 or 20495 or 20497 or 20498 or 20499 or 20500);
            // The spawn data of this release names no place to flee to, so the test gives one.
            foreach(var (k,v) in new[]{("fleeX",o.getX()+600),("fleeY",o.getY()),("fleeZ",o.getZ())})o.getParameters().set(k,v);
            var a=Lone(t,20,o);int x=o.getParameters().getInt("fleeX"),y=o.getParameters().getInt("fleeY"),z=o.getParameters().getInt("fleeZ");
            Hit(t,o,a,1);o.setCurrentHp(o.getMaxHp()*0.4);Lucky(400,"flees",_=>{o.setCurrentHp(o.getMaxHp()*0.4);Hit(t,o,a,1);return o.getVariables().getInt("state",0)==1;});
            var friend=Put(t,o.getId(),new HighFiveWorld.Location(x,y,z),60);a.World.teleToLocation(new HighFiveWorld.Location(x+2500,y,z));
            Check(t.Until(()=>o.getVariables().getInt("state",0)!=1,180_000),"arrives");Check(friend.getHating(a.World)>0,"friend is warned");
        });
        Add("ValakasTeleporters","floating stone, permission, waiting time of the dragon, doors",()=>
        {
            var t=TestWorld.With(typeof(ValakasTeleporters),typeof(Valakas));t.Run(1000);var s=t.Script<ValakasTeleporters>();var n=t.Npcs(31540).FirstOrDefault()??Put(t,31540,At(183813,-115157,-3303));var heart=t.Npcs(31385).FirstOrDefault()??Put(t,31385,At(183813,-115157,-3303));
            var a=Lone(t,85,n);Talk(t,n,a,s);Check(a.Page.Length>50,"klein");
            Ask(t,"ENTER",n,a,s);Check(a.Page.Length>50,"no stone");Same(0,a.Moves,"no way in");Ask(t,"ENTER_LAIR",heart,a,s);Same(0,a.Moves,"no permission");Same(0,Boss(t,29028),"asleep");
            a.Q.P.Grant(7267,1);Ask(t,"ENTER",n,a,s);Check(Near(a.World,183813,-115157),"hall of flames");Ask(t,"ENTER_LAIR",heart,a,s);Check(a.World.getX() is >=204328 and <=204928,"lair");Same(1,Boss(t,29028),"waiting");
            Ask(t,"ENTER_LAIR",heart,a,s);Check(a.Moves==2,"permission used once");foreach(int d in new[]{24210004,24210005,24210006})Check(!Open(d),"closed");for(int i=1;i<4;i++)Ask(t,"OPEN_DOOR_"+i,n,a,s);foreach(int d in new[]{24210004,24210005,24210006})Check(Open(d),"open");
            Ask(t,"EXIT",heart,a,s);Check(Near(a.World,150287,-57470,300),"out");
        });
        Add("VarkaKetra","allies are not hated; killing one costs a rank and the quests",()=>
        {
            var t=TestWorld.With(typeof(VarkaKetra));var o=Put(t,21324,Field,100);var a=Lone(t,80,Field);var b=Lone(t,80,Field);a.Q.P.Grant(7213,1);
            var s=t.Script<VarkaKetra>();Check(!s.onNpcHate(o,a.World,false)&&s.onNpcHate(o,b.World,false),"marks");
            t.W.Activate();var q=ScriptManager.getInstance().getQuest(605)!.newQuestState(a.World);q.setState(HighFiveQuests.Phase.STARTED);Check(a.World.getQuestState("Q00605_AllianceWithKetraOrcs")?.isStarted()==true,"quest");
            Kill(t,o,b);Same(1L,Bag(a,7213),"others' kills do not matter");o=Put(t,21324,Field,100);Kill(t,o,a);Check(Bag(a,7213)==0&&Bag(a,7212)==1,"one rank down");Check(a.World.getQuestState("Q00605_AllianceWithKetraOrcs")?.isStarted()!=true,"alliance quest ends");
            var v=Put(t,21350,Field,100);Kill(t,v,a);Same(1L,Bag(a,7212),"the enemy may be killed");
        });
        Add("FirstClassTransferTalk","page by race, kind and class",()=>
        {
            var t=TestWorld.With(typeof(FirstClassTransferTalk));
            foreach(var (npc,job,page) in new[]{(30026,0,"fighter"),(30026,10,"no"),(30031,10,"mystic"),(30026,1,"transfer_1"),(30026,2,"transfer_2"),(30026,18,"no"),(30154,18,"fighter"),(30154,25,"mystic"),(30358,31,"fighter"),(30565,49,"mystic"),(30520,53,"fighter"),(30525,56,"transfer_1")})
            {
                var n=t.Npcs(npc).FirstOrDefault()??Put(t,npc,Field);var a=Lone(t,20,n,job);Talk(t,n,a);Shown(t,a,$"{npc}_{page}.html");
            }
        });
        Add("GuildMaster","adding, changing and replacing a subclass",()=>
        {
            var t=TestWorld.With(typeof(GuildMaster));var n=t.Npc(30109);var low=Lone(t,74,n,2);var a=Lone(t,80,n,88);First(t,n,a);Shown(t,a,"30109.htm");
            Ask(t,"Subclass 2",n,a);Check(a.Page.Length>50&&a.World.getTotalSubClasses()==0,"nothing to change");Ask(t,"Subclass 1",n,a);Check(a.Page.Contains("Subclass 4 9\"")||a.Page.Contains("Subclass 4 5\""),"choice: "+a.Page);Check(!a.Page.Contains("Subclass 4 2\"")&&!a.Page.Contains("Subclass 4 51\""),"neither own class nor overlord");
            Ask(t,"Subclass 4 5",n,low);Same(0,low.World.getTotalSubClasses(),"level 75");long xp=a.Q.P.Xp;t.Run(30_000);Ask(t,"Subclass 4 5",n,a);Same(0,a.World.getTotalSubClasses(),"needs the quests or noblesse");a.World.setNoble(true);t.Run(30_000);Ask(t,"Subclass 4 5",n,a);Same(1,a.World.getTotalSubClasses(),"added");Same(5,a.World.getClassId(),"paladin now");Same(40,a.World.getLevel(),"starts at 40");
            t.Run(30_000);Ask(t,"Subclass 5 0",n,a);Same(88,a.World.getClassId(),"main class");Same(xp,a.Q.P.Xp,"experience of the main class");t.Run(30_000);Ask(t,"Subclass 5 1",n,a);Same(5,a.World.getClassId(),"back");
            t.Run(30_000);Ask(t,"Subclass 5 0",n,a);t.Run(30_000);Ask(t,"Subclass 7 1 9",n,a);Check(a.World.getSubClasses().get(1)!.getId()==9,"replaced");
        });
        Add("WyvernManager","lord on a strider pays 25 crystals",()=>
        {
            var t=TestWorld.With(typeof(WyvernManager));var n=t.Npc(35101);var a=Lone(t,80,n);First(t,n,a);Shown(t,a,"wyvernmanager-02.html");Page(t,n,a,"Help","wyvernmanager-03.html");Lord(t,a,1);First(t,n,a);Shown(t,a,"wyvernmanager-01.html");
            Page(t,n,a,"RideWyvern","wyvernmanager-05.html");a.World.mount(12526,0,false);Check(a.World.isMounted(),"strider");a.Q.P.Grant(1460,30);
            Ask(t,"RideWyvern",n,a);if(a.World.getMountLevel()<55)Shown(t,a,"wyvernmanager-05.html");else{Shown(t,a,"wyvernmanager-04.html");Same(5L,Bag(a,1460),"fee");Same(12621,a.World.getMountNpcId(),"wyvern");}
        });
        Add("ManorManager","lord and visitor, all lists",()=>
        {
            var t=TestWorld.With(typeof(ManorManager));var n=t.Npc(35644);var a=Lone(t,80,n);First(t,n,a);Shown(t,a,"manager.htm");int id=n.getTemplate().getParameters().getInt("manor_id",-1);Check(id>0,"manor");
            for(int ask=2;ask<10;ask++){if(ask is 7 or 8)continue;a.Q.Outbox.Clear();t.W.Activate();t.W.Creatures.Raise(EventType.ON_NPC_MANOR_BYPASS,n,new OnNpcManorBypass(a.World,n,ask,ask==9?5:id,false));Check(a.Q.Outbox.Count>0,"answer to "+ask);}
            Lord(t,a,id);First(t,n,a);Shown(t,a,"manager-lord.htm");
        });
        Add("CastleChamberlain","rights, doors, tax, treasury, functions, crown, restart",()=>
        {
            var t=TestWorld.With(typeof(CastleChamberlain));var n=t.Npc(35100);var a=Lone(t,80,n);foreach(string e in new[]{"siege_functions","doors","manage_vault","functions","give_crown","set_tax 5","recovery"})Page(t,n,a,e,"chamberlain-21.html");
            var c=Lord(t,a,1);Page(t,n,a,"chamberlain-01.html","chamberlain-01.html");Page(t,n,a,"receive_report","chamberlain-02.html");Check(a.Page.Contains("Lords1"),"clan name");Page(t,n,a,"siege_functions","chamberlain-27.html");
            var door=DoorData.getInstance().Inside(c.Zone).First(d=>c.getDoor(d.getId())!=null);string open=$"operate_door 1 {door.getId()}";Page(t,n,a,open,"chamberlain-05.html");Check(door.isOpen(),"door opens");Page(t,n,a,$"operate_door 0 {door.getId()}","chamberlain-06.html");Check(!door.isOpen(),"door closes");
            a.Q.P.Grant(57,100_000_000);Page(t,n,a,"deposit 1000000","chamberlain-01.html");Same(1_000_000L,c.getTreasury(),"treasury");Same(99_000_000L,Adena(a),"purse");Page(t,n,a,"withdraw 2000000","castlenotenoughbalance.html");Page(t,n,a,"withdraw 400000","chamberlain-01.html");Same(600_000L,c.getTreasury(),"treasury");
            Ask(t,"set_tax 99",n,a);Shown(t,a,"castletoohightaxrate.html");Page(t,n,a,"set_tax 5","castleaftersettaxrate.html");Same(5,c.getNextTaxPercent(),"next tax");
            Page(t,n,a,"HP 300","castledeco-02.html");long before=Adena(a);Ask(t,"set_func 2 300",n,a);Same(300,c.getFunction(2)?.getLvl()??0,"function");Same(before-FeatureConfig.CS_HPREG1_FEE,Adena(a),"lease");Page(t,n,a,"HP 300","castledecoalreadyset.html");Page(t,n,a,"teleport","castlefuncdisabled.html");
            Ask(t,"set_func 5 5",n,a);Page(t,n,a,"buffer","castlebuff-05.html");Page(t,n,a,"cast_buff 0","castleafterbuff.html");t.Run(8000);Check(a.World.isAffectedBySkill(4342),"buff");
            Page(t,n,a,"give_crown","chamberlain-25.html");Same(1L,Bag(a,6841),"crown");Page(t,n,a,"give_crown","chamberlain-24.html");
            long price=Adena(a);Page(t,n,a,$"upgrade_doors_confirm 1 2 {door.getId()}","chamberlain-16.html");Check(Adena(a)<price&&door.getStat().getUpgradeHpRatio()==2,"stronger door");Page(t,n,a,"upgrade_trap_confirm 0 1","chamberlain-20.html");Same(1,c.getTrapUpgradeLevel(0),"trap");
            Siege(t,c,true);foreach(string e in new[]{open,"manage_functions","set_tax 1","give_crown","banish_foreigner"})Page(t,n,a,e,"chamberlain-08.html");Siege(t,c,false);
            var stranger=Lone(t,80,c.getResidenceZone().Shape.RandomPoint());Page(t,n,a,"banish_foreigner","chamberlain-11.html");Check(stranger.Moves==1,"thrown out");
            var founded=a.Q.P;int owner=a.Q.getObjectId();var r=Restart(t,typeof(CastleChamberlain));r.W.Clans.Load([new(owner,"Lord",0,0,0,0,0,0,0,0){Progress=founded}]);r.W.Activate();r.Run(1500);var k=CastleManager.getInstance().getCastleById(1)!;
            Same(600_000L,k.getTreasury(),"treasury kept");Same(300,k.getFunction(2)?.getLvl()??0,"function kept");Same(5,k.getNextTaxPercent(),"tax kept");Same(1,k.getTrapUpgradeLevel(0),"trap kept");Same(2,k.getDoor(door.getId())!.getStat().getUpgradeHpRatio(),"door kept");
        });
        Add("AerialCleft","registration rules, battle, compressors, reward and way out",()=>
        {
            var t=TestWorld.With(typeof(AerialCleft));var m=AerialCleftManager.getInstance();var n=t.Npcs(32518).FirstOrDefault()??Put(t,32518,Field);var a=Lone(t,80,n);First(t,n,a);Shown(t,a,"32518.html");Page(t,n,a,"register","32518-03.html");
            bool was=AerialCleftConfig.CLEFT_IGNORE_SEED_STATE;AerialCleftConfig.CLEFT_IGNORE_SEED_STATE=true;
            try
            {
                TestSession Pilot(int i){var s=Lone(t,80,n,i%2==0?88:89);t.W.Activate();s.World.addSkill(SkillData.getInstance().getSkill(840,1)!,true);return s;}
                var all=Enumerable.Range(0,18).Select(Pilot).ToArray();if(!m.isRegistrationOpen())Page(t,n,all[0],"register","32518-04.html");Check(t.Until(m.isRegistrationOpen,7_200_000,1000),"registration opens");
                Ask(t,"register",n,all[0]);Check(m.isParticipant(all[0].World.getObjectId()),"registered");Page(t,n,all[0],"register","32518-02.html");Ask(t,"leave",n,all[0]);Check(!m.isParticipant(all[0].World.getObjectId()),"left");
                foreach(var s in all)Ask(t,"register",n,s);Same(18,m.getParticipantCount(),"two teams");Check(t.Until(m.isBattleStarted,3_600_000,1000),"battle");Check(all.All(s=>s.Moves>0),"taken to the field");
                Same(9,all.Count(s=>m.getParticipantTeamId(s.World.getObjectId())==0),"blue");t.Run(20_000);var core=t.Npc(22553);Kill(t,core,all[0]);Check(t.Until(()=>m.isCollecting()||!m.isBattleStarted(),2_400_000,1000),"battle ends");
                Check(all.Sum(s=>Bag(s,13749))>0,"reward");Check(t.Until(()=>m.getParticipantCount()==0,900_000,1000),"field is cleared");
            }
            finally{AerialCleftConfig.CLEFT_IGNORE_SEED_STATE=was;}
        });
        Add("DestroyedTumors","first pages and examination inside the four dungeons",()=>
        {
            var t=TestWorld.With(typeof(DestroyedTumors));var n=Put(t,32535,Field);var m=Put(t,32536,Field);var a=Lone(t,80,Field);var b=Lone(t,80,Field);TestWorld.Party(a,b);First(t,n,a);Shown(t,a,"32535.htm");First(t,m,a);Shown(t,a,"32536.htm");
            foreach(var (template,leader,heart) in new[]{(119,"32535-1.htm",""),(120,"32535-1.htm",""),(121,"32535-7.htm","32536-1.htm")})
            {
                t.W.Activate();var w=InstanceManager.getInstance().createInstance(template,null)!;w.addAllowed(a.World);w.addAllowed(b.World);a.World.setInstanceId(w.getId());b.World.setInstanceId(w.getId());
                Page(t,n,a,"examine_tumor",leader);Page(t,n,b,"examine_tumor","32535-2.htm");if(heart!="")Page(t,m,a,"examine_tumor",heart);
                a.Q.P.Bag.Remove(13797);Page(t,n,a,"showcheckpage","32535-6.htm");a.Q.P.Grant(13797,3);t.Run(61_000);Page(t,n,a,"showcheckpage","32535-3.htm");w.getParameters().set("tag",1);Page(t,n,a,"showcheckpage",template==119?"32535-5a.htm":template==120?"32535-5b.htm":"32535-5.htm");
                if(template==121)Page(t,n,a,"reenter","32535-8.htm");
                w.removeAllowed(a.World);w.removeAllowed(b.World);
            }
        });
    }
}
