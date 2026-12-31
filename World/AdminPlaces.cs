namespace HighFiveWorld;
using M=SystemMessageId;
/// <summary>Moving about, moving others, instances, and what stands in the world.</summary>
internal static partial class Admin
{
    static readonly (string Names,int X,int Y,int Z)[] spots=
    [
        ("gludio",-14225,123540,-3121),
        ("gludin",-83063,150791,-3133),
        ("giran",82698,148638,-3473),
        ("giranharbor",47938,186864,-3420),
        ("dion",18748,145437,-3132),
        ("hunter huntervillage hunters huntersvillage",116589,76268,-2734),
        ("oren",82321,55139,-1529),
        ("aden",147450,27064,-2208),
        ("ti talkingisland",-82687,243157,-3734),
        ("dwarf dwarfvillage dwarven dwarvenvillage",116551,-182493,-1525),
        ("orc orcvillage",-44211,-113521,-241),
        ("de delf darkelf darkelfvillage darkelven darkelvenvillage",12428,16551,-4588),
        ("elf elfvillage elven elvenvillage",45873,49288,-3064),
        ("kamael kamaelvillage",-116934,46616,368),
        ("floran",17144,170156,-3502),
        ("heine",111115,219017,-3547),
        ("rune",44070,-50243,-796),
        ("runeharbor",36839,-38435,-3640),
        ("goddard",147725,-56517,-2780),
        ("sc schuttgart",87358,-141982,-1341),
        ("arena racetrack racetrackarena gludioarena",12312,182752,-3558),
        ("gludinarena",-86979,142402,-3643),
        ("giranarena",73890,142656,-3778),
        ("coliseum coloseum",147451,46728,-3410),
        ("jail",80151,-15445,-1805),
        ("gm gmroom",-114542,-251005,-2992),
        ("misc",-113360,-244676,-15536),
        ("fg forbiddengateway",188611,20588,-3696),
        ("cemetary",167047,20304,-3328),
        ("toi1",121685,15749,-3852),
        ("toi2",114665,12697,-3609),
        ("toi3",111249,16031,-2127),
        ("toi4",114605,19371,-645),
        ("toi5",117996,16103,843),
        ("toi6",114743,19707,1947),
        ("toi7",114552,12354,2957),
        ("toi8",110963,16147,3967),
        ("toi9",117356,18462,4977),
        ("toi10",118250,15858,5897),
        ("toi11",115824,17242,6760),
        ("toi12",113288,14692,7997),
        ("toi13",115322,16756,9007),
        ("valleyofsaints",65797,-71510,-3744),
        ("forestofthedead",52107,-54328,-3158),
        ("beastfarm",43805,-88010,-2780),
        ("hotsprings",144880,-113468,-2560),
        ("rainbowsprings",139997,-124860,-1896),
        ("ketra",146990,-67128,-3640),
        ("varka",125740,-40864,-3736),
        ("it imperialtomb",186699,-75915,-2826),
        ("pagan pagantemple",36603,-51202,712),
        ("denofevil",68693,-110438,-1946),
        ("mithrilmines",171946,-173352,3440),
        ("pi primeval primevalisle primevalisland",10468,-24569,-3650),
        ("gracia",-186742,244167,2670),
        ("qa queenant antqueen",-21610,181594,-5734),
        ("core",17723,108915,-6493),
        ("orfen",55024,17368,-5412),
        ("zaken",55312,219168,-3223),
        ("baium",115213,16623,10080),
        ("antharas",183409,114824,-8020),
        ("valakas",213896,-115436,-1644),
        ("teza tezza frintezza",174238,-88011,-5115),
        ("tiat",-247012,251804,4340),
        ("freya",114712,-114811,-11210),
    ];
    static readonly Dictionary<string,Location> towns=spots.SelectMany(s=>s.Names.Split(' ').Select(n=>(n,s))).ToDictionary(t=>t.n,t=>new Location(t.s.X,t.s.Y,t.s.Z));
    static Location? Point(Call c,int from)=>c.Int(from) is {} x&&c.Int(from+1) is {} y&&c.Int(from+2) is {} z?new(x,y,z):null;
    static void Send(Player p,IPositionable to,int instance){p.getAI().setIntentionIdle();p.setInstanceId(instance);p.teleToLocation(to,true);}
    /// <summary>Takes a player to a place, unless a jail holds them.</summary>
    static void Fetch(Call c,Player p,IPositionable to,int instance)
    {
        if(Penalties.Jailed(p)){c.Say("Sorry, player "+p.getName()+" is in Jail.");return;}
        c.Say("You have recalled "+p.getName());p.sendMessage("Admin is teleporting you.");Send(p,to,instance);
    }
    static bool Visit(Call c,Player? to)
    {
        if(to==null)return c.Tell(M.INVALID_TARGET);
        if(to==c.GM)return c.Tell(M.YOU_CANNOT_USE_THIS_ON_YOURSELF);
        Send(c.GM,to,to.getInstanceId());return c.Say("You have teleported to character "+to.getName()+".");
    }
    static void Home(Player p)
    {
        string town=p.getRace() switch{HighFiveQuests.Race.ELF=>"elf_town",HighFiveQuests.Race.DARK_ELF=>"darkelf_town",HighFiveQuests.Race.ORC=>"orc_town",HighFiveQuests.Race.DWARF=>"dwarf_town",HighFiveQuests.Race.KAMAEL=>"kamael_town",_=>"talking_island_town"};
        p.P.InSevenSignsDungeon=false;Send(p,MapRegionData.getInstance().getSpawnLocByRegionName(town),0);
    }
    static Species? Kind(string text)=>int.TryParse(text,out int id)?Zone.Types.GetValueOrDefault(id) is {} known&&!Fakes.Hidden(known)?known:null:Zone.Types.Values.FirstOrDefault(t=>!Fakes.Hidden(t)&&t.Name.Equals(text.Replace('_',' '),StringComparison.OrdinalIgnoreCase));
    static void Places(Register On)
    {
        On("show_moves",null,c=>c.Show("teleports.htm"));
        On("show_moves_other",null,c=>c.Show("teleports/OtherLocations.htm"));
        On("tele",null,c=>c.Show("move.htm"));
        On("teleto instant_move",null,c=>
        {
            c.GM.Leaps=c.Arg(1) switch{"r"=>2,"end"=>0,_=>1};
            return c.GM.Leaps==0||c.Say("Instant move ready. Click where you want to go.");
        });
        On("gonorth gosouth goeast gowest goup godown","Usage: //go<north|south|east|west|up|down> [offset] (default 150)",c=>
        {
            if(c.Count>0&&c.Int(1)==null)return false;
            int by=c.Int(1)??150;var (x,y,z)=c.Name.ToLowerInvariant()[2..] switch{"east"=>(by,0,0),"west"=>(-by,0,0),"north"=>(0,-by,0),"south"=>(0,by,0),"up"=>(0,0,by),_=>(0,0,-by)};
            c.GM.teleToLocation(c.GM.X+x,c.GM.Y+y,c.GM.Z+z);return c.Show("move.htm");
        });
        On("move_to","Usage: //move_to <x> <y> <z>",c=>
        {
            if(Point(c,1) is not {} to){c.Show("teleports.htm");return c.Count==0;}
            c.GM.getAI().setIntentionIdle();c.GM.teleToLocation(to);return c.Say($"You have been teleported to {to.getX()} {to.getY()} {to.getZ()}");
        });
        On("walk",null,c=>{if(Point(c,1) is {} to)c.GM.MoveTo(to.getX(),to.getY(),to.getZ());return true;});
        On("goto","Usage: //goto <area name, player name, npc name or npc id>",c=>
        {
            if(c.Count==0)return false;
            string name=string.Concat(c.Words.Skip(1)).ToLowerInvariant();
            if(towns.TryGetValue(name,out var town)){c.GM.teleToLocation(town);return c.Say("You have been teleported.");}
            if(World.getPlayer(name) is {} p&&p!=c.GM){Send(c.GM,p,p.getInstanceId());return c.Say("You have been teleported.");}
            return Find(c,c.Rest,1,true);
        });
        On("teleport_to_character goto_char_menu",null,c=>Visit(c,c.Arg(1) is {} name?World.getPlayer(name):c.Target));
        On("teleportto",null,c=>c.Arg(1) is not {} name||Visit(c,World.getPlayer(name)));
        On("show_teleport",null,c=>
        {
            if(c.Target is not {} p)return c.Tell(M.INVALID_TARGET);
            string Field(string axis)=>$"Co-ordinate {axis}<edit var=\"char_cord_{axis}\" width=110>";
            return Html(c.GM,$"<html><title>Teleport Character</title><body>The character you will teleport is {p.getName()}.<br>{Field("x")}{Field("y")}{Field("z")}"
                +Button("Teleport","teleport_character $char_cord_x $char_cord_y $char_cord_z",60,15)+Button("Teleport near you",$"teleport_character {c.GM.X} {c.GM.Y} {c.GM.Z}",115,15)+"<center>"+Button("Back","current_player",40,15)+"</center></body></html>");
        });
        On("teleport_character_to_menu",null,c=>
        {
            if(c.Count==4&&World.getPlayer(c.Arg(1)!) is {} p&&c.Int(2) is {} x&&c.Int(3) is {} y&&c.Int(4) is {} z){p.sendMessage("Admin is teleporting you.");Send(p,new Location(x,y,z),p.getInstanceId());}
            return c.Show("charmanage.htm");
        });
        On("teleport_character",null,c=>
        {
            if(c.Target is not {} p)return c.Tell(M.INVALID_TARGET);
            if(Point(c,1) is not {} to){c.Say("Wrong or no Coordinates given.");return Also(c.GM,"show_teleport");}
            if(p==c.GM)return c.Tell(M.YOU_CANNOT_USE_THIS_ON_YOURSELF);
            Fetch(c,p,to,0);return true;
        });
        On("recall recall_char_menu","Usage: //recall <playername>",c=>
        {
            if((c.Arg(1)??c.Target?.getName()) is not {} name)return false;
            if(World.getPlayer(name) is {} p){if(p!=c.GM)Fetch(c,p,c.GM,c.GM.getInstanceId());return true;}
            return c.Say(GameWorld.Current.Realm?.Move(name,c.GM.X,c.GM.Y,c.GM.Z)==true?$"Player's [{name}] position is now set to ({c.GM.X},{c.GM.Y},{c.GM.Z}).":"Character not found or position unaltered.");
        });
        On("recall_party_menu","Usage: //recall_party_menu <playerName>",c=>
        {
            if(c.Arg(1) is not {} name)return false;
            if(World.getPlayer(name) is not {} p)return c.Tell(M.INVALID_TARGET);
            if(p.getParty() is not {} party)return c.Say("Player is not in party.");
            foreach(var m in party.getMembers().Where(m=>m!=c.GM).ToArray())Fetch(c,m,c.GM,c.GM.getInstanceId());return true;
        });
        On("recall_clan_menu","Usage: //recall_clan_menu <playerName>",c=>
        {
            if(c.Arg(1) is not {} name)return false;
            if(World.getPlayer(name) is not {} p)return c.Tell(M.INVALID_TARGET);
            if(p.getClan() is not {} clan)return c.Say("Player is not in a clan.");
            foreach(var m in GameWorld.Current.Everyone.Where(m=>m.getClan()==clan&&m!=c.GM).ToArray())Fetch(c,m,c.GM,c.GM.getInstanceId());return true;
        });
        On("sendhome","Usage: //sendhome <playername>",c=>
        {
            if(c.Count>1)return false;
            if(c.Arg(1) is {} name){if(World.getPlayer(name) is not {} p)return c.Tell(M.THAT_PLAYER_IS_NOT_ONLINE);Home(p);return true;}
            if(c.Target is not {} on)return c.Tell(M.INVALID_TARGET);
            Home(on);return true;
        });
        On("recall_npc",null,c=>
        {
            if(c.Aim is not Npc n||n.isMinion()||n.isGrandBoss())return c.Tell(M.INVALID_TARGET);
            if(n.getSpawn() is not {} spawn)return c.Say("Incorrect monster spawn.");
            double hp=n.getCurrentHp(),mp=n.getCurrentMp();bool raid=n.isRaid();int rest=raid?43200:spawn.getRespawnDelay()/1000;
            Placing.Raze(n);
            if(Put(c.GM,n.T,c.GM,1,c.GM.Heading,rest,true)?.getLastSpawn() is {} made&&raid)made.setCurrentHpMp(hp,mp);
            return c.Say($"Created {n.getName()} on {n.ObjectId}.");
        });
        On("show_spawns",null,c=>c.Show("spawns.htm"));
        On("show_npcs",null,c=>c.Show("npcs.htm"));
        On("spawn spawn_monster spawn_once",null,c=>
        {
            // A name may have more than one word. The longest one that is known counts.
            int used=1;Species? kind=c.Arg(1) is {} first?Kind(first):null;
            if(c.Arg(1) is {} word&&!int.TryParse(word,out _))
                for(int i=1;i<=c.Count;i++)if(Kind(string.Join(' ',c.Words.Skip(1).Take(i))) is {} longer){kind=longer;used=i;}
            if(c.Count==0)return c.Show("spawns.htm");
            int count=c.Int(used+1)??1,rest=c.Int(used+2)??60;
            if(c.Count>used&&c.Int(used+1)==null||c.Count>used+1&&c.Int(used+2)==null||count<1||count>MOST_AT_ONCE)return c.Show("spawns.htm");
            var at=c.Aim??c.GM;
            if(kind==null||Put(c.GM,kind,at,count,c.GM.Heading,rest,c.Name!="spawn_once")==null)return c.Tell(M.YOUR_TARGET_CANNOT_BE_FOUND);
            return c.Say($"Created {kind.Name} on {at.ObjectId}");
        });
        On("spawnat",null,c=>
        {
            if(c.Int(1) is not {} id||Point(c,2) is not {} at)return c.Show("spawns.htm");
            if(Zone.Types.GetValueOrDefault(id) is not {} kind||Fakes.Hidden(kind)||Put(c.GM,kind,at,1,c.Int(5)??c.GM.Heading,60,true)==null)return c.Tell(M.YOUR_TARGET_CANNOT_BE_FOUND);
            return c.Say($"Created {kind.Name} on {(c.Aim??c.GM).ObjectId}");
        });
        On("circlespawn","Usage: //circlespawn <npcId|npc_name> <count> <radius> [respawn] [permanent]",c=>
        {
            if(c.Int(2) is not (>0 and <=MOST_AT_ONCE and var count)||c.Int(3) is not (>=0 and <=3000 and var radius))return false;
            if(Kind(c.Arg(1)!) is not {} kind)return c.Say("NPC not found.");
            int rest=c.Int(4)??60;bool keep=c.Arg(5)==null||c.Arg(5)!.Equals("true",StringComparison.OrdinalIgnoreCase);
            for(int i=0;i<count;i++)
            {
                double angle=2*Math.PI*i/count;
                Put(c.GM,kind,new Location(c.GM.X+(int)(radius*Math.Cos(angle)),c.GM.Y+(int)(radius*Math.Sin(angle)),c.GM.Z),1,c.GM.Heading,rest,keep);
            }
            return c.Say($"Spawn circle created: {count} {kind.Name}");
        });
        On("spawn_index",null,c=>c.Int(1) is {} level?Choice(c,Zone.Types.Values.Where(t=>t.Kind=="Monster"&&t.Level==level&&!Fakes.Hidden(t)).ToArray(),$" Level : {level}<br>Total NPCs : ",$"spawn_index {level}","show_spawns"):c.Show("spawns.htm"));
        On("npc_index",null,c=>c.Arg(1) is {} start?Choice(c,Zone.Types.Values.Where(t=>t.Name.StartsWith(start,StringComparison.OrdinalIgnoreCase)&&!Fakes.Hidden(t)).ToArray(),$" Npcs whose name starts with {start}: ",$"npc_index {start}","show_npcs"):c.Show("npcs.htm"));
        On("list_spawns list_positions","Command format is //list_spawns <npcId|npc_name> [tele_index]",c=>
        {
            if(c.Count==0)return false;
            bool chosen=c.Count>1&&c.Int(c.Count)!=null;
            return Find(c,string.Join(' ',c.Words.Skip(1).Take(c.Count-(chosen?1:0))),chosen?c.Int(c.Count):null,c.Name=="list_positions");
        });
        On("topspawncount top_spawn_count",null,c=>
        {
            int count=c.Int(1)??5;if(count<=0)return true;
            c.Say($"Top {count} spawn count.");
            foreach(var g in GameWorld.Current.Objects.Values.OfType<Npc>().GroupBy(n=>n.T).OrderByDescending(g=>g.Count()).Take(count))c.Say($"{g.Key.Name} ({g.Key.Id}): {g.Count()}");
            return true;
        });
        On("instance_spawns","Usage //instance_spawns <instance_number>",c=>
        {
            if(c.Int(1) is not {} id)return false;
            if(InstanceManager.getInstance().getInstance(id) is not {} world)return c.Say("Cannot find instance "+id);
            var all=world.getAliveNpcs();
            return Html(c.GM,$"<html><table width=\"100%\"><tr><td width=45>{Button("Main","admin",45)}</td><td width=180><center><font color=\"LEVEL\">Spawns for {id}</font></center></td><td width=45>{Button("Back","current_player",45)}</td></tr></table><br><table width=\"100%\"><tr><td width=200>NpcName</td><td width=70>Action</td></tr>"
                +string.Concat(all.Take(50).Select(n=>$"<tr><td>{n.getName()}</td><td><a action=\"bypass -h admin_move_to {n.X} {n.Y} {n.Z}\">Go</a></td></tr>"))+$"<tr><td>Skipped:</td><td>{Math.Max(0,all.Count-50)}</td></tr></table></body></html>");
        });
        On("delete",null,c=>
        {
            if(c.Int(1) is >0 and var range){foreach(var n in World.getVisibleObjectsInRange<Npc>(c.GM,range).ToArray())Remove(c,n);return true;}
            return c.Aim is Npc on?Remove(c,on):c.Say("Incorrect target.");
        });
        On("delete_group",null,c=>
        {
            if(c.Aim is not Npc n||n.getSpawn()?.getNpcSpawnTemplate() is not {} row||!row.getSpawnTemplate().Territories.Concat(row.getGroup().Territories).Any())return c.Say("Incorrect target.");
            foreach(var one in row.getGroup().getSpawns().SelectMany(s=>s.getSpawnedNpcs()).ToArray())Placing.Raze(one);
            Placing.Raze(n);return c.Say($"Deleted {n.getName()} group from {n.ObjectId}.");
        });
        On("deleteNpcByObjectId","Usage: //deletenpcbyobjectid objectId=<object_id>",c=>
        {
            if(c.Count==0)return false;
            if(c.Named("objectId",0) is not (not 0 and var id))return c.Say("objectId is not set or invalid!");
            if(World.findObject(id) is not Npc n)return c.Say("NPC does not exist or object_id does not belong to an NPC");
            if(!Placing.Raze(n))n.deleteMe();
            c.GM.sendMessage(n.getName()+" has been deleted.");return true;
        });
        On("scan",null,c=>
        {
            int id=c.Named("id",0);string? name=c.Named("name");
            var all=World.getVisibleObjectsInRange<Npc>(c.GM,c.Named("radius",c.Named("range",1000)),n=>id>0?n.getId()==id:name==null||n.getName().StartsWith(name,StringComparison.OrdinalIgnoreCase));
            string more=$"bypass -h admin_scan id={id} radius={c.Named("radius",c.Named("range",1000))}"+(name==null?"":" name="+name);
            var (rows,pager)=Page(all.OrderBy(n=>c.GM.calculateDistance2D(n)).ToArray(),15,c.Page,more);
            return c.Show("scan.htm",("pages",pager),("data",string.Concat(rows.Select(n=>$"<tr><td width=\"45\">{n.getId()}</td><td><a action=\"bypass -h admin_move_to {n.X} {n.Y} {n.Z}\">{(n.getName().Length==0?"No name NPC":n.getName())}</a></td>"
                +$"<td width=\"60\">{c.GM.calculateDistance2D(n):N0}</td><td width=\"54\"><a action=\"bypass -h admin_deleteNpcByObjectId objectId={n.ObjectId}\"><font color=\"LEVEL\">Delete</font></a></td></tr>"))));
        });
        On("instance instances",null,c=>c.Show("instances.htm",("instCount",InstanceManager.getInstance().getInstances().Count),("tempCount",InstanceManager.getInstance().Templates.Count)));
        On("instancelist listinstances",null,c=>
        {
            if(c.Named("id",-1) is >=0 and var id)return Dungeon(c,id);
            var m=InstanceManager.getInstance();
            var (rows,pager)=Page(m.Templates.Where(t=>!hidden.Contains(t.getId())).OrderByDescending(t=>m.getWorldCount(t.getId())).ThenBy(t=>t.getId()).ToArray(),4,c.Page,"bypass -h admin_instancelist");
            return c.Show("instances_list.htm",("pages",pager),("data",string.Concat(rows.Select(t=>$"<table border=0 cellpadding=0 cellspacing=0 bgcolor=\"363636\"><tr><td align=center fixwidth=\"250\"><font color=\"LEVEL\">{t.getName()} ({t.getId()})</font></td></tr></table>"
                +$"<table border=0 cellpadding=0 cellspacing=0 bgcolor=\"363636\"><tr><td align=center fixwidth=\"83\">Active worlds:</td><td align=center fixwidth=\"83\"></td><td align=center fixwidth=\"83\">{m.getWorldCount(t.getId())} / Unlimited</td></tr>"
                +$"<tr><td align=center fixwidth=\"83\">Detailed info:</td><td align=center fixwidth=\"83\"></td><td align=center fixwidth=\"83\">{Button("Show me!","instancelist id="+t.getId(),85,20)}</td></tr></table><br>"))));
        });
        On("instancecreate createinstance",null,c=>
        {
            if(InstanceManager.getInstance().getInstanceTemplate(c.Int(1)??0) is not {} kind)return c.Say("Wrong parameters! Please try again.");
            List<Player>? group=(c.Arg(2)??"Alone") switch
            {
                "Alone"=>[c.GM],"Party"=>c.GM.getParty()?.getMembers()??[c.GM],
                "CommandChannel"=>c.GM.getParty()?.getCommandChannel()?.getMembers()??c.GM.getParty()?.getMembers()??[c.GM],_=>null
            };
            if(group==null)return c.Say("Wrong enter group usage! Please use those values: Alone, Party or CommandChannel.");
            if(InstanceManager.getInstance().createInstance(kind,c.GM) is not {} made)return true;
            if(made.getEnterLocation() is {} door)foreach(var p in group){made.addAllowed(p);p.teleToLocation(door,made);}
            return Dungeon(c,kind.getId());
        });
        On("instanceteleport setinstance",null,c=>
        {
            if(InstanceManager.getInstance().getInstance(c.Int(1)??-1) is not {} world||world.getEnterLocation() is not {} door)return true;
            if(!world.isAllowed(c.GM))world.addAllowed(c.GM);
            c.GM.teleToLocation(door,world);return Dungeon(c,world.getTemplateId());
        });
        On("instancedestroy destroyinstance",null,c=>
        {
            if(InstanceManager.getInstance().getInstance(c.Int(1)??-1) is not {} world)return true;
            var inside=world.getPlayers().ToArray();foreach(var p in inside)p.sendPacket(new ExShowScreenMessage("Your instance has been destroyed by Game Master!",10000));
            c.Say($"You destroyed Instance {world.getId()} with {inside.Length} players inside.");world.destroy();return Dungeon(c,world.getTemplateId());
        });
        On("instancezones",null,c=>
        {
            var (rows,pager)=Page(InstanceManager.getInstance().Templates.OrderBy(t=>t.getId()).ToArray(),10,c.Page,"bypass -h admin_instancezones");
            return c.Show("help/instancezones.htm",("pages",pager),("list",string.Concat(rows.Select(t=>$"<tr><td width=30 align=left>{t.getId()}</td><td width=200>{t.getName()}</td></tr>"))));
        });
        On("instancezone","Usage: //instancezone [playername]",c=>
        {
            var p=c.Arg(1) is {} name?World.getPlayer(name):TargetOrSelf(c);
            return p==null?c.Say("The player "+c.Arg(1)+" is not online"):Locks(c,p);
        });
        On("instancezone_clear","Usage: //instancezone_clear <playername> [instanceId]",c=>
        {
            if(c.Arg(1) is not {} name||c.Int(2) is not {} id)return false;
            if(World.getPlayer(name) is not {} p)return c.Say("The player "+name+" is not online");
            string shown=InstanceManager.getInstance().getInstanceName(id)??id.ToString();
            InstanceManager.getInstance().deleteInstanceTime(p,id);c.Say("Instance zone "+shown+" cleared for player "+p.getName());p.sendMessage("Admin cleared instance zone "+shown+" for you");
            return Locks(c,p);
        });
    }
    const int MOST_AT_ONCE=500;
    static readonly HashSet<int> hidden=[127,128,129,130,131,132,147,148,149,150];
    static SpawnPoint? Put(Player gm,Species kind,IPositionable at,int count,int heading,int rest,bool keep)
    {
        var place=new PlacedNpc{Npc=kind.Id,X=at.getX(),Y=at.getY(),Z=at.getZ(),Heading=heading,Amount=count,Respawn=keep?rest:0};
        // Only what stands in the open world outlives the server.
        int instance=gm.getInstanceId();
        if(Placing.Raise(place,instance) is not {} made)return null;
        if(instance>0)made.stopRespawn();
        else if(keep){GameWorld.Current.Save.Placed.Add(place);GameWorld.Current.SaveRequested=true;}
        return made;
    }
    static bool Remove(Call c,Npc n)
    {
        // A creature called by a quest has no spawn point and simply goes.
        if(!Placing.Raze(n))n.deleteMe();
        return c.Say($"Deleted {n.getName()} from {n.ObjectId}.");
    }
    static bool Choice(Call c,Species[] all,string title,string more,string back)
    {
        int from=Math.Max(0,c.Int(2)??0),next=from+50;
        return Html(c.GM,$"<html><title>Spawn Monster:</title><body><p>{title}{all.Length}<br>"+string.Concat(all.Skip(from).Take(50).Select(t=>$"<a action=\"bypass -h admin_spawn_monster {t.Id}\">{t.Name}</a><br1>"))
            +"<br><center>"+(next<all.Length?Button("Next",$"{more} {next}",40,15):"")+Button("Back",back,40,15)+"</center></body></html>");
    }
    /// <summary>Lists where a kind of creature stands, or goes to one of the places.</summary>
    static bool Find(Call c,string what,int? go,bool now)
    {
        int id=Kind(what)?.Id??0,index=0;
        foreach(var s in SpawnTable.getInstance().getSpawns(id))
        {
            index++;IPositionable at=now&&s.getLastSpawn() is {} n?n:s;
            if(go==null)c.GM.sendMessage($"{index} - {s.getTemplate().Name}: {at.getX()} {at.getY()} {at.getZ()}");
            else if(go==index){c.GM.teleToLocation(at,true);return c.Say("You have been teleported.");}
        }
        if(index>0)return true;
        if(id>0&&World.getNpc(id) is {} one){Send(c.GM,one,one.getInstanceId());c.GM.sendMessage("The current spawn is not stored.");}
        else c.GM.sendMessage("The specified teleport target does not exist.");
        return true;
    }
    static bool Dungeon(Call c,int id)
    {
        var m=InstanceManager.getInstance();
        if(m.getInstanceTemplate(id) is not {} t){c.GM.sendMessage($"Instance template with id {id} does not exist!");return Also(c.GM,"instance");}
        const string cell="<td fixwidth=\"83\">";
        return c.Show("instances_detail.htm",("templateId",id),("templateName",t.getName()),("activeWorlds",m.getWorldCount(id)+" / Unlimited"),("duration",t.Duration+" minutes"),("emptyDuration",t.EmptyDestroy/60000+" minutes"),
            ("ejectDuration",t.EjectMinutes+" minutes"),("removeBuff",t.Strips),("instanceList",$"<table border=0 cellpadding=2 cellspacing=0 bgcolor=\"363636\"><tr>{cell}<font color=\"LEVEL\">Instance ID</font></td>{cell}<font color=\"LEVEL\">Teleport</font></td>{cell}<font color=\"LEVEL\">Destroy</font></td></tr></table>"
            +string.Concat(m.getInstances().Where(w=>w.getTemplateId()==id&&!w.Destroyed).OrderBy(w=>w.getPlayersCount()).Select(w=>$"<table border=0 cellpadding=2 cellspacing=0 bgcolor=\"363636\"><tr>{cell}{w.getId()}</td>{cell}{Button("Teleport!","instanceteleport "+w.getId(),75,18)}</td>{cell}{Button("Destroy!","instancedestroy "+w.getId(),75,18)}</td></tr></table>"))));
    }
    static bool Locks(Call c,Player p)
    {
        var m=InstanceManager.getInstance();
        return Html(c.GM,$"<html><center><table width=260><tr><td width=40>{Button("Main","admin",40)}</td><td width=180><center>Character Instances</center></td><td width=40>{Button("Back","current_player",40)}</td></tr></table><br><font color=\"LEVEL\">Instances for {p.getName()}</font><center><br><table><tr><td width=150>Name</td><td width=50>Time</td><td width=70>Action</td></tr>"
            +string.Concat(m.getAllInstanceTimes(p).Select(t=>{long left=Math.Max(0,(t.Value-GameWorld.Millis)/60000);return $"<tr><td>{m.getInstanceName(t.Key)??t.Key.ToString()}</td><td>{left/60}:{left%60:00}</td><td>{Button("Clear",$"instancezone_clear {p.getName()} {t.Key}",60,15)}</td></tr>";}))+"</table></html>");
    }
}
