using System.Text;
using HighFiveQuests;
using HighFiveWorld;
using M=SystemMessageId;

/// <summary>Staff commands that work on the server itself: points, drawings, fences, the entrance, data read again, packets and events.</summary>
internal static partial class WorldPortChecks
{
    static bool Drew(Seat s,string name)=>s.GotEx(ServerPackets.EX_SERVER_PRIMITIVE)&&s.Packets.Any(p=>p.Length>5&&p[0]==254&&Encoding.Unicode.GetString(p,3,(p.Length-3)&~1).StartsWith(name+"\0",StringComparison.Ordinal));
    static void Backstage()
    {
        Add("Backstage","premium time, shop points and vitality",()=>
        {
            PremiumSystemConfig.PREMIUM_SYSTEM_ENABLED=true;
            try
            {
                var t=TestWorld.With();var gm=Staff(t,"Chief");var a=new Seat(t,"Anna",60,Giran);Pass(t,500,gm,a);Aim(gm,a.World);
                Check(Told(gm,"premium_info").Contains("valid account name"),"a name is needed");Check(Told(gm,"premium_info someone").Contains("has no premium status"),"nobody yet");
                Check(Told(gm,"premium_add2 someone").Contains("will now have premium status until"),"added");long until=Premium.Until("someone");Check(Math.Abs(until-GameWorld.Millis-60L*86400000)<60000,"sixty days");
                Check(Told(gm,"premium_remove someone").Contains("no longer")&&Premium.Until("someone")<=GameWorld.Millis,"taken away");
                Told(gm,"set_game_points 100");Told(gm,"add_game_points 50");Same(150L,PrimeShop.Points(a.World),"points");Check(Told(gm,"subtract_game_points 30").Contains("total of 120"),"less");Same(120L,PrimeShop.Points(a.World),"left");
                Check(Told(gm,"add_game_points -5").Contains("Invalid game point count"),"no trick with a minus");Same(120L,PrimeShop.Points(a.World),"unchanged");
                Told(gm,"pccafepoints set 500");Same(500,a.World.P.CafePoints,"cafe");Told(gm,"pccafepoints decrease 200");Same(300,a.World.P.CafePoints,"cafe less");
                Told(gm,"pccafepoints rewardOnline 10");Same(310,a.World.P.CafePoints,"everyone");Same(10,gm.World.P.CafePoints,"the giver too");
                Told(gm,"set_vitality_level 4");Same(17000,a.World.P.Vitality,"level four");Told(gm,"full_vitality");Same(20000,a.World.P.Vitality,"full");Told(gm,"empty_vitality");Same(1,a.World.P.Vitality,"empty");
                Check(Told(gm,"set_vitality_level 9").Contains("0-4"),"only five levels");
            }
            finally{PremiumSystemConfig.PREMIUM_SYSTEM_ENABLED=false;}
        });
        Add("Backstage","a new name and sex last, and nobody gets the name of another",()=>
        {
            var t=TestWorld.With();var gm=Staff(t,"Chief");var a=new Seat(t,"Anna",60,Giran);var b=new Seat(t,"Bert",60,Giran);Pass(t,500,gm,a,b);Aim(gm,a.World);
            Check(Told(gm,"changename Bert").Contains("already exists"),"taken");Check(Told(gm,"changename a!b").Contains("2 to 16"),"not a name");Same("Anna",a.World.getName(),"kept");
            b.Packets.Clear();Told(gm,"changename Clara");a.Turn();b.Turn();Same("Clara",a.World.getName(),"the world knows");Same("Clara",a.Hero.Name,"the save knows");
            Check(b.Packets.Any(p=>Encoding.Unicode.GetString(p,1,(p.Length-1)&~1).Contains("Clara")||p.Length>2&&Encoding.Unicode.GetString(p,2,(p.Length-2)&~1).Contains("Clara")),"those around see it");
            Told(gm,"setsex");a.Turn();Same(1,a.Hero.Sex,"a woman");Check(a.World.P.Female,"everywhere");Pass(t,400,a);Check(a.World.isTransformed(),"another shape for a moment");Pass(t,500,a);Check(!a.World.isTransformed(),"and back");
            Told(gm,"setpvp 7");Same(7,a.World.getPvpKills(),"kills");Told(gm,"set_pvp_flag");Check(a.World.getPvpFlag()>0,"purple");Told(gm,"set_pvp_flag");Same(0,(int)a.World.getPvpFlag(),"white");
            Told(gm,"set_cp 10");Same(10,(int)a.World.getCurrentCp(),"combat points");
        });
        Add("Backstage","addresses, cameras and the rest of the page of a character",()=>
        {
            var t=TestWorld.With();var gm=Staff(t,"Chief");var a=new Seat(t,"Anna",60,Giran);var b=new Seat(t,"Bert",60,Giran);Pass(t,500,gm,a,b);
            a.World.Address=b.World.Address="10.0.0.5";a.World.Trace=[..Enumerable.Range(1,20).Select(i=>(byte)i)];b.World.Trace=new byte[20];
            string page=Sheet(gm,"find_ip 10.0.0.5");Check(page.Contains("Anna")&&page.Contains("Bert"),"both from there");Check(Sheet(gm,"find_dualbox").Contains("10.0.0.5 (2)"),"two at once");
            Check(!Sheet(gm,"strict_find_dualbox").Contains("10.0.0.5"),"but not the same way");Check(Told(gm,"tracert Anna").Contains("Hop1: 5.6.7.8"),"the way");
            Aim(gm,a.World);Check(Told(gm,"cam 1 2").Contains("Usage"),"needs ten numbers");Order(gm,"cam 100 10 10 5 500 5000 0 0 1 0");Check(gm.Got(ServerPackets.SPECIAL_CAMERA),"the camera moves");
            Check(Told(gm,"freecam").Contains("enabled")&&gm.World.isInvisible(),"flies unseen");Check(Told(gm,"freecam on").Contains("already enabled"),"once");Check(Told(gm,"freecam off").Contains("disabled"),"lands");
            double old=RatesConfig.RATE_XP;try{Check(Told(gm,"setconfig RateXp 3").Contains("set to 3")&&RatesConfig.RATE_XP==3,"rate");}finally{RatesConfig.RATE_XP=old;}
            Check(Sheet(gm,"checkolympiad").Contains("Time Left"),"olympiad");var sword=Give(a,2);UseIt(a,sword);Told(gm,"augment 2 14561");Same(14561,sword.Augment,"augmented");
        });
        Add("Backstage","drawings, points of a zone and coins along a border",()=>
        {
            var t=TestWorld.With();var gm=Staff(t,"Chief");DoorData.getInstance().OpenAll();var gate=t.W.Objects.Values.OfType<HighFiveWorld.Door>().First(d=>d.InstanceId==0&&d.Corners.X.Length==4);gm.Walk(new HighFiveWorld.Location(gate.X,gate.Y,gate.Z));Pass(t,500,gm);
            Order(gm,"showregions");Check(Drew(gm,"DebugRegion"),"regions");Order(gm,"geogrid");Check(Drew(gm,"DebugGrid_1")&&Drew(gm,"DebugGrid_43"),"all cells");Order(gm,"geogrid off");Check(Drew(gm,"DebugGrid_43"),"wiped");
            Check(Told(gm,"showdoors").Contains("Found door")&&Drew(gm,"Door"+gate.getId()),"doors");Check(!Told(gm,"showdoors").Contains("Found door "+gate.getId()),"told once");
            Check(Told(gm,"debug doors").Contains("enabled")&&gm.World.Easel.Following.Count==1,"follows");Check(Told(gm,"debug doors").Contains("disabled")&&gm.World.Easel.Following.Count==0,"no more");
            Check(Told(gm,"zone_build_toggle").Contains("active")&&gm.World.Leaps==3,"draws");foreach(var (x,y) in new[]{(0,0),(100,0),(100,100)})Admin.Corner(gm.World,x,y,5);
            Check(Sheet(gm,"zone_build").Contains("X: 100 Y: 100"),"listed");Order(gm,"zone_build_delete 1");Same(2,gm.World.Easel.Corners.Count,"one less");
            var zone=ZoneManager.getInstance().Around(gm.World).FirstOrDefault();int before=t.W.Objects.Values.OfType<DroppedItem>().Count();
            var town=ZoneManager.getInstance().getZoneByName("giran_town_peace1")??zone;if(town!=null){Order(gm,"zone_visual "+town.getId());Check(t.W.Objects.Values.OfType<DroppedItem>().Count()>before+10,"coins");Order(gm,"zone_visual_clear");Same(before,t.W.Objects.Values.OfType<DroppedItem>().Count(),"gone");}
        });
        Add("Backstage","a zone drawn by hand is saved as a file the server can read",()=>
        {
            var t=TestWorld.With();var gm=Staff(t,"Drawer");Pass(t,500,gm);foreach(var (x,y) in new[]{(0,0),(100,0),(100,100)})Admin.Corner(gm.World,x,y,5);
            string folder=Path.Combine(AppContext.BaseDirectory,"Data","zones");Order(gm,"zone_build_save");var files=Directory.GetFiles(folder,"Drawer-*.xml");
            try{Same(1,files.Length,"saved");var x=System.Xml.Linq.XElement.Load(files[0]).Element("zone")!;Check(Shape.Parse(x).Contains(90,50,0),"the shape");Same(0,gm.World.Easel.Corners.Count,"done");}
            finally{foreach(string f in files)File.Delete(f);}
        });
        Add("Backstage","a fence stands in the way until it is opened",()=>
        {
            var t=TestWorld.With();var gm=Staff(t,"Chief",at:Steppe);var a=new Seat(t,"Anna",60,At(Steppe.getX()+50,Steppe.getY(),Steppe.getZ()));Pass(t,500,gm,a);var geo=GeoEngine.getInstance();
            int x=gm.World.X,y=gm.World.Y,z=gm.World.Z;bool Sees()=>geo.canSeeTarget(x,y,z,x+300,y,z,0);bool free=Sees();
            Check(Told(gm,"addfence 200 200").Contains("Format must be"),"three numbers");a.Packets.Clear();Check(Told(gm,"addfence 200 200 2").Contains("successfully"),"set up");Check(a.GotEx(ServerPackets.EX_COLOSSEUM_FENCE_INFO),"seen");
            var f=FenceData.getInstance().All.Single();Check(!Sees(),"shut");Order(gm,$"setfencestate {f.ObjectId} 1");Same(free,Sees(),"open");Order(gm,$"setfencestate {f.ObjectId} 3");Check(!Sees(),"hidden but shut");
            Check(Sheet(gm,"listfence").Contains("removefence "+f.ObjectId),"listed");a.Packets.Clear();Order(gm,"removefence "+f.ObjectId);a.Turn();Same(free,Sees(),"gone");Same(2,a.Packets.Count(p=>p[0]==8),"both storeys vanish");
        });
        Add("Backstage","the entrance: staff only, number, kind and age",()=>
        {
            var t=TestWorld.With();var gm=Staff(t,"Chief");Pass(t,500,gm);var r=t.W.Reception;Check(r.Admits(0,5),"open");
            Told(gm,"server_gm_only");Check(!r.Admits(0,0)&&r.Admits(100,99)&&r.Status(0)==0&&r.Status(100)==1,"staff only");Told(gm,"server_all");Check(r.Admits(0,5),"open again");
            Told(gm,"server_max_player 5");Check(!r.Admits(0,5)&&r.Admits(0,4),"full");Check(Told(gm,"server_max_player x").Contains("must be a number"),"a number");
            Check(Told(gm,"server_list_type relax test").Contains("Relax+Test")&&r.Kind==6,"kinds");Check(Told(gm,"server_list_age 18").Contains("changed to 18")&&r.Age==18&&r.Kind==6,"age");Check(Sheet(gm,"server_login").Contains("Relax+Test"),"page");
        });
        Add("Backstage","tables are read again, and broken files change nothing",()=>
        {
            var t=TestWorld.With();var gm=Staff(t,"Chief");Pass(t,500,gm);
            foreach(string name in Reloading.Names.Where(n=>n!="config"))Check(Told(gm,"reload "+name).Contains("Reloaded"),name);
            Check(ItemData.getInstance().getTemplate(57)?.getName()=="Adena"&&SkillData.getInstance().getSkill(3,1)!=null&&gm.World.isGM(),"all there");
            Check(Told(gm,"reload npc").Contains("Restart"),"honest");Check(Told(gm,"reload nonsense").Contains("Usage"),"unknown");Check(Sheet(gm,"reload_menu_page 3").Contains("Page 4 / 4"),"pages");
            string file=Path.Combine(AppContext.BaseDirectory,"Data","Recipes.xml");var good=File.ReadAllBytes(file);int some=(int)System.Xml.Linq.XElement.Load(file).Elements("item").First().Attribute("id")!;Check(Crafting.Find(some)!=null,"a recipe");
            try{File.WriteAllText(file,"<list><item");Check(!Told(gm,"reload recipe").Contains("Reloaded"),"broken");Check(Crafting.Find(some)!=null,"the old ones stay");}finally{File.WriteAllBytes(file,good);}
        });
        Add("Backstage","the settings are read again from their files",()=>
        {
            var t=TestWorld.With();var gm=Staff(t,"Chief");Pass(t,500,gm);double rate=RatesConfig.RATE_XP;int[] gaps=PlayerConfig.PARTY_XP_CUTOFF_GAPS;
            RatesConfig.RATE_XP=77;PlayerConfig.PARTY_XP_CUTOFF_GAPS=[];Check(Told(gm,"reload config").Contains("Reloaded Configs"),"told");
            Same(rate,RatesConfig.RATE_XP,"rate");Check(gaps.SequenceEqual(PlayerConfig.PARTY_XP_CUTOFF_GAPS),"lists");
        });
        Add("Backstage","a script goes, comes back and is started anew with its people",()=>
        {
            var t=TestWorld.With(typeof(Wedding));var gm=Staff(t,"Chief");Pass(t,500,gm);
            Check(Told(gm,"quest_reload Wedding").Contains("successfully reloaded"),"anew");Check(Told(gm,"script_unload Wedding").Contains("successfully unloaded")&&!t.W.Scripts.ContainsKey("Wedding"),"gone");
            Check(Told(gm,"quest_reload Wedding").Contains("couldn't be found"),"not there");Check(Told(gm,"script_load Wedding").Contains("loaded successfully")&&t.W.Scripts.ContainsKey("Wedding"),"back");Check(Told(gm,"quest_reload 1").Contains("part of the program"),"a quest");
        });
        Add("Backstage","the inhabitants leave the world and return",()=>
        {
            var t=TestWorld.With();var gm=Staff(t,"Chief",at:Steppe);var wolf=new HighFiveWorld.SpawnPoint(20120);wolf.setXYZ(At(Steppe.getX()+100,Steppe.getY(),Steppe.getZ()));wolf.setAmount(2);wolf.setRespawnDelay(2);wolf.init();var pack=wolf.getSpawnedNpcs();Pass(t,500,gm);
            pack[0].doDie(gm.World);Order(gm,"unspawnall");Check(Said(gm,M.THE_NPC_SERVER_IS_NOT_OPERATING_AT_THIS_TIME),"told");Same(0,t.W.Objects.Values.OfType<HighFiveWorld.Npc>().Count(n=>n.Present),"empty");
            Pass(t,20000,gm);Same(0,t.W.Objects.Values.OfType<HighFiveWorld.Npc>().Count(n=>n.Present),"stays empty");Order(gm,"respawnall");Same(2,t.W.Objects.Values.OfType<HighFiveWorld.Npc>().Count(n=>n.Present&&!n.isDead()),"the dead one, too");
        });
        Add("Backstage","packets made by hand and fights worked out beforehand",()=>
        {
            var t=TestWorld.With();var gm=Staff(t,"Chief");Pass(t,500,gm);
            Order(gm,"forge_send sc 0x4a dhcqs $oid -2 7 9 Hello");var made=gm.Packets.Single(p=>p[0]==0x4a&&p.Length==1+4+2+1+8+12);Same(gm.World.ObjectId,BitConverter.ToInt32(made,1),"own id");Same((short)-2,BitConverter.ToInt16(made,5),"short");
            Same("Hello",Encoding.Unicode.GetString(made,16,10),"text");Check(Told(gm,"forge_send sc 300 d 1").Contains("Invalid op codes"),"too large");Check(Told(gm,"forge_send sc 1 dd 1").Contains("Not enough values"),"too few");Check(Sheet(gm,"forge_values 0xfe 0x11 ; ds").Contains("$v1"),"fields");
            string page=Sheet(gm,"fight_calculator_show 20120 20120");Check(page.Contains("dmg per hit")&&page.Contains("sec"),"two wolves");Check(Sheet(gm,"fight_calculator lvl1 10 lvl2 10").Contains("Select first mob"),"choose");
            var wolf=Put(t,20120,gm.World.getLocation());Aim(gm,wolf);double hp=wolf.getCurrentHp();Check(Sheet(gm,"fcs").Contains("target")&&wolf.getCurrentHp()==hp,"only on paper");Check(gm.Packets.Count<20,"no flood of lines");
        });
        Add("Schedules","patterns of minutes, hours, days and weekdays",()=>
        {
            var day=new DateTime(2026,12,30,20,0,0);// a Wednesday
            Same(day.AddDays(1),new SchedulingPattern("0 20 * * *").Next(day)!.Value,"tomorrow");Same(day.AddMinutes(15),new SchedulingPattern("*/15 * * * *").Next(day)!.Value,"quarter");
            Same(new DateTime(2027,1,3,8,30,0),new SchedulingPattern("30 8 * * 7").Next(day)!.Value,"Sunday");Same(day.AddMinutes(5),new SchedulingPattern("0 3 * * *|5 20 * * *").Next(day)!.Value,"either");Check(new SchedulingPattern("0 0 31 2 *").Next(day)==null,"never");
        });
        Add("GameEvents","elpies overrun a town, skills do nothing to them, and they leave prizes",()=>
        {
            var t=TestWorld.With(typeof(Elpies));var gm=Staff(t,"Chief");Pass(t,500,gm);Check(Sheet(gm,"event_menu").Contains("event_start_menu Elpies"),"listed");
            Check(Told(gm,"event_start Elpies").Contains("started"),"on");var all=t.Npcs(900100).ToArray();Same(100,all.Length,"a hundred");Check(Told(gm,"event_start Elpies").Contains("problem"),"only once");
            gm.World.setTarget(all[0]);Check(!SkillCaster.CanReach(gm.World,SkillData.getInstance().getSkill(1177,1)!,true),"no skills");
            for(int i=0;i<30;i++)all[i].doDie(gm.World);t.Run(6000);Check(t.W.Objects.Values.OfType<DroppedItem>().Any(),"prizes");Same(70,t.Npcs(900100).Count(n=>!n.isDead()),"seventy left");
            t.Run(121_000);Same(0,t.Npcs(900100).Count(n=>n.Present&&!n.isDead()),"time is up");Check(Told(gm,"event_stop Elpies").Contains("problem"),"over already");
        });
        Add("GameEvents","rabbits find unseen chests",()=>
        {
            var t=TestWorld.With(typeof(Rabbits));var gm=Staff(t,"Chief",at:At(-59227,-56900,-2039));Pass(t,500,gm);Order(gm,"event_start Rabbits");
            var script=t.Script<Rabbits>();var snow=t.Npc(900101);var chests=t.Npcs(900102).ToArray();Same(76,chests.Length,"chests");Check(chests.All(c=>c.isInvisible()),"unseen");
            script.notifyEvent("transform",snow,gm.World);Pass(t,500,gm);Same(105,gm.World.getTransformationId(),"a rabbit");var one=chests[0];gm.Walk(one);Pass(t,500,gm);
            HighFiveWorld.Skill Of(int id)=>SkillData.getInstance().getSkill(id,1)!;script.onSkillSee(one,gm.World,Of(630),[one],false);Check(one.Present,"not before it is seen");
            script.onSkillSee(one,gm.World,Of(629),[],false);Check(!one.isInvisible(),"seen");script.onSkillSee(one,gm.World,Of(630),[one],false);Check(!one.Present,"opened");
            Order(gm,"event_stop Rabbits");Pass(t,500,gm);Check(!gm.World.isTransformed()&&t.Npcs(900102).Count(n=>n.Present)==0,"over");
        });
        Add("GameEvents","a race is won by the first at the goal in the right shape",()=>
        {
            var t=TestWorld.With(typeof(RaceEvent));var gm=Staff(t,"Chief");var a=new Seat(t,"Anna",60,At(18400,145861,-3090));var b=new Seat(t,"Bert",60,Giran);Pass(t,500,gm,a,b);Order(gm,"event_start Race");
            var script=t.Script<RaceEvent>();var host=t.Npc(900103);string? Ask(Seat s,HighFiveWorld.Npc n,string what)=>script.onEvent(what,n,s.World);
            Same("900103-signup.htm",Ask(a,host,"signup"),"on the list");Same("900103-onlist.htm",Ask(a,host,"signup"),"once");Ask(b,host,"signup");
            for(int i=0;i<310;i++)Pass(t,1000,a,b);
            var goal=t.Npc(900104);Check(a.World.isTransformed(),"a frog");Check(!b.World.isTransformed(),"too far away");Same("900104-0.htm",script.onFirstTalk(goal,b.World),"not in the race");
            a.World.untransform();a.World.Effects.stopAllEffects();Same("900104-notrans.htm",Ask(a,goal,"finish"),"wrong shape");Ask(a,host,"transform");Pass(t,500,a);long before=Pack(a).Items.Sum(i=>i.Count);
            Same("900104-winner.htm",Ask(a,goal,"finish"),"won");Check(Pack(a).Items.Sum(i=>i.Count)>before,"prize");Pass(t,1000,a);Check(a.World.isInsideRadius2D(At(18429,145861,-3090),300)&&!goal.Present,"back in Dion");
            Check(Sheet(gm,"event_bypass Race skill6202").Contains("Set Transform"),"its own page");
        });
    }
}
