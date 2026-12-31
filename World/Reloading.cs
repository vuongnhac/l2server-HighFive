namespace HighFiveWorld;
using System.Reflection;
using System.Runtime.CompilerServices;
using HighFiveQuests;
/// <summary>Data that can be read from disk again while the server runs.</summary>
internal interface ITable
{
    /// <summary>Reads the data anew and returns how to go back to what was there before.</summary>
    Action Renew();
}
/// <summary>A table read on first use, like Lazy, that the staff may have read again.</summary>
internal sealed class Table<T>(Func<T> read):ITable where T:notnull
{
    volatile Tuple<T>? now;
    readonly object gate=new();
    internal T Value
    {
        get
        {
            if(now is {} known)return known.Item1;
            lock(gate)return (now??=new(read())).Item1;
        }
    }
    public Action Renew(){var before=now;now=new(read());return ()=>now=before;}
}
internal static class Reloading
{
    /// <summary>Who holds the tables behind a name, how the staff is told, and what has to be forgotten besides.</summary>
    sealed record Source(string Told,Type[] Owners,Action? Forget=null);
    static readonly Dictionary<string,Source> sources=new(StringComparer.OrdinalIgnoreCase)
    {
        ["access"]=new("Reloaded Access.",[typeof(Access)]),
        ["buylist"]=new("Reloaded Buylists.",[],BuyList.Forget),
        ["category"]=new("Reloaded Category data.",[typeof(CategoryData)]),
        ["classlist"]=new("Reloaded Class List data.",[typeof(PlayerClasses)]),
        ["config"]=new("Reloaded Configs.",[],Settings.Reload),
        ["cubic"]=new("Reloaded Cubic data.",[typeof(CubicTemplate)]),
        ["elementalattribute"]=new("Reloaded Elemental Attribute data.",[typeof(Attributes)]),
        ["enchant"]=new("Reloaded item enchanting data.",[typeof(Enchanting),typeof(Augmenting)]),
        ["enchantitemhpbonus"]=new("Reloaded Enchant Item HPBonus data.",[typeof(GearData)]),
        ["enchantskillgroups"]=new("Reloaded Enchant Skill Groups data.",[typeof(EnchantRoutes)],EnchantRoutes.Forget),
        ["fakeplayerchat"]=new("Reloaded Fake Player Chat data.",[typeof(FakePlayerChatManager)]),
        ["fence"]=new("Reloaded Fence data.",[],()=>FenceData.getInstance().Load()),
        ["fish"]=new("Reloaded Fish data.",[typeof(FishBook)]),
        ["fishingmonsters"]=new("Reloaded Fishing Monsters data.",[typeof(FishBook)]),
        ["fishingrods"]=new("Reloaded Fishing Rods data.",[typeof(FishBook)]),
        ["henna"]=new("Reloaded Henna data.",[typeof(Trade)]),
        ["instance"]=new("Reloaded Instances data.",[typeof(InstanceManager)]),
        ["item"]=new("Reloaded Items.",[typeof(ItemData)]),
        ["itemmall"]=new("Reloaded item mall data.",[typeof(PrimeShop)]),
        ["primeshop"]=new("Reloaded item mall data.",[typeof(PrimeShop)]),
        ["multisell"]=new("Reloaded Multisells.",[],MultisellData.Forget),
        ["options"]=new("Reloaded Options data.",[typeof(GearData)]),
        ["petdata"]=new("Reloaded Pet Data data.",[typeof(PetBook)]),
        ["petskill"]=new("Reloaded Pet Skill data.",[typeof(PetBook)]),
        ["recipe"]=new("Reloaded Recipe data.",[typeof(Crafting)]),
        ["sets"]=new("Reloaded Armor sets data.",[typeof(GearData)]),
        ["siegeschedule"]=new("Reloaded Siege Schedule data.",[typeof(SiegeCalendar)]),
        ["skill"]=new("Reloaded Skills.",[],SkillData.getInstance().Forget),
        ["skilllearn"]=new("Reloaded Skill Learn data.",[typeof(Species)]),
        ["teleport"]=new("Reloaded Teleports.",[typeof(TeleporterData)]),
        ["transform"]=new("Reloaded transform data.",[typeof(TransformData)]),
        ["walker"]=new("Reloaded Walkers.",[typeof(WalkingManager)])
    };
    /// <summary>What Java can read again and this server only reads when it starts, because living things or the program itself hold on to it.</summary>
    static readonly HashSet<string> fixedAtStart=new(StringComparer.OrdinalIgnoreCase){"crest","cw","door","dynamicexprate","effect","experience","experienceloss","handler","hitconditionbonus","initialequipment","initialshortcut",
        "karmaloss","levelupcrystal","localisations","mapregion","npc","playertemplate","secondaryauth","skilltree","spawn","staticobject","zone"};
    internal static bool Fixed(string name)=>fixedAtStart.Contains(name);
    /// <summary>Reads everything behind a name again. If anything is wrong with the files, the old data stays and null comes back.</summary>
    internal static string? Run(string name)
    {
        if(!sources.TryGetValue(name,out var source))return null;
        var undo=new List<Action>();
        try
        {
            foreach(var owner in source.Owners)
            {
                RuntimeHelpers.RunClassConstructor(owner.TypeHandle);
                foreach(var table in owner.GetFields(BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic).Select(f=>f.GetValue(null)).OfType<ITable>())undo.Add(table.Renew());
            }
            source.Forget?.Invoke();return source.Told;
        }
        catch(Exception e)
        {
            foreach(var back in Enumerable.Reverse(undo))back();
            Java.LOGGER.severe($"Reloading {name} failed, the old data stays: {e.Message}");return null;
        }
    }
    internal static bool Knows(string name)=>sources.ContainsKey(name);
    internal static IEnumerable<string> Names=>sources.Keys;
}
/// <summary>Sends the inhabitants of the open world away and lets them return.</summary>
internal sealed class Exile
{
    readonly List<Npc> gone=[];
    readonly List<(SpawnPoint At,Npc Who)> due=[];
    internal bool Closed {get;private set;}
    /// <summary>Its time to come back passed while nobody was let in.</summary>
    internal void Later(SpawnPoint at,Npc who)=>due.Add((at,who));
    static bool Resident(Npc n)=>n.InstanceId==0&&n is not Summon&&n.T.Kind is not("Decoy" or "Trap");
    internal int Begin()
    {
        if(Closed)return gone.Count;
        Closed=true;var world=GameWorld.Current;
        foreach(var n in world.Objects.Values.OfType<Npc>().Where(Resident).ToArray())
        {
            // The dead leave for good and return with their next spawn.
            if(n.isDead()){n.onDecay();continue;}
            world.Remove(n);gone.Add(n);
        }
        return gone.Count;
    }
    internal int End()
    {
        if(!Closed)return 0;
        Closed=false;var world=GameWorld.Current;int count=0;
        foreach(var n in gone)
        {
            if(n.Removed||n.Present)continue;
            n.Hate.Clear();n.setCurrentHp(n.getMaxHp());n.setCurrentMp(n.getMaxMp());world.Add(n);n.getAI().setIntentionActive();count++;
        }
        gone.Clear();
        foreach(var (at,who) in due.ToArray())at.respawnNpc(who);
        due.Clear();return count;
    }
}
internal static partial class Admin
{
    static readonly (string Label,string Command)[] reloads=[("Access","access"),("Armor Sets","sets"),("BuyList","buylist"),("Category","category"),("Class List","classlist"),("Config","config"),("Crests","crest"),("Cubic","cubic"),
        ("Cursed Weapons","cw"),("Doors","door"),("Dynamic Exp Rate","dynamicexprate"),("Effects","effect"),("Elem. Attribute","elementalattribute"),("Ench Item HP Bonus","enchantitemhpbonus"),("Ench Skill Groups","enchantskillgroups"),
        ("Enchant","enchant"),("Experience","experience"),("Experience Loss","experienceloss"),("Fake Player Chat","fakeplayerchat"),("Fence","fence"),("Fish","fish"),("Fishing Monsters","fishingmonsters"),("Fishing Rods","fishingrods"),
        ("Handler","handler"),("Henna","henna"),("Hit Condition Bonus","hitconditionbonus"),("HTM (path/x.htm)","htm $value"),("HTML (path/x.htm)","html $value"),("Initial Equipment","initialequipment"),("Initial Shortcut","initialshortcut"),
        ("Instance","instance"),("Item","item"),("Item Mall","itemmall"),("Karma Loss","karmaloss"),("L2Store","primeshop"),("LevelUp Crystal","levelupcrystal"),("Localisations","localisations"),("Map Region","mapregion"),("Multisell","multisell"),
        ("NPC","npc $value"),("Options","options"),("Pet Data","petdata"),("Pet Skill","petskill"),("Player Template","playertemplate"),("Quest","quest $value"),("Recipe","recipe"),("Secondary Auth","secondaryauth"),("Siege Schedule","siegeschedule"),
        ("Skill","skill"),("Skill Learn","skilllearn"),("Skill Tree","skilltree"),("Spawn","spawn"),("Static Objects","staticobject"),("Teleport","teleport"),("Transform","transform"),("Walker","walker"),("Zone","zone")];
    const string AT_OWN_RISK="WARNING: There are several known issues regarding this feature. Reloading server data during runtime is STRONGLY NOT RECOMMENDED for live servers, just for developing environments.";
    /// <summary>Data and scripts read again (AdminReload, AdminQuest).</summary>
    static void Afresh(Register On)
    {
        On("reload","Usage: //reload <type> [parameters]",c=>
        {
            if(c.Arg(1)?.ToLowerInvariant() is not {} what)return ReloadPage(c.GM,0);
            void Tell(string text)=>Access.Tell(c.GM.getName()+": "+text);
            if(what is "htm" or "html")
            {
                if(c.Arg(2) is not {} path){HtmCache.getInstance().Forget();Tell("Reloaded Htms.");}
                else if(HtmCache.getInstance().Forget("data/html/"+path))Tell($"Reloaded Htm File:{Path.GetFileName(path)}.");
                else c.Say("File or Directory does not exist.");
            }
            else if(what=="quest")
            {
                if(c.Arg(2) is {} name)Restart(c,name);
                else
                {
                    foreach(var s in GameWorld.Current.Scripts.Values.ToArray())Renew(s);
                    c.Say("All scripts have been reloaded.");Tell("Reloaded Quests.");
                }
            }
            else if(Reloading.Run(what) is {} told)Tell(told);
            else if(Reloading.Knows(what))c.Say($"The files of \"{what}\" could not be read. The old data stays; the console says why.");
            else if(Reloading.Fixed(what))c.Say($"\"{what}\" is only read when the server starts. Restart it to use changed files.");
            else return false;
            return c.Say(AT_OWN_RISK);
        });
        On("reload_itemmall",null,c=>Also(c.GM,"reload itemmall"));
        On("reload_menu",null,c=>ReloadPage(c.GM,0));
        On("reload_menu_page",null,c=>ReloadPage(c.GM,c.Int(1)??0));

        On("quest_reload","Usage: //quest_reload <questName> or <questId>",c=>{if(c.Arg(1) is not {} name)return false;Restart(c,name);return true;});
        On("script_unload","Usage: //script_unload <scriptName>",c=>
        {
            if(c.Arg(1) is not {} name)return false;
            if(GameWorld.Current.Scripts.GetValueOrDefault(name) is not {} script)return c.Say(Find(name)!=null?"Quests belong to the characters that do them and cannot be unloaded.":$"The script {name} couldn't be found!");
            script.unload();script.Dismiss();GameWorld.Current.Scripts.Remove(name);return c.Say("Script successfully unloaded!");
        });
        // Java compiles a source file here. The scripts of this server are part of the program, so one that was unloaded can be brought back.
        On("script_load","Usage: //script_load <scriptName>",c=>
        {
            if(c.Arg(1) is not {} name)return false;
            if(GameWorld.Current.Scripts.ContainsKey(name))return c.Say($"The script {name} is running already.");
            if(GameWorld.ScriptTypes.FirstOrDefault(t=>t.Name.Equals(name,StringComparison.OrdinalIgnoreCase)) is not {} type)return c.Say($"The script {name} couldn't be found!");
            return c.Say(GameWorld.Current.Launch(type)?"Script loaded successfully!":"Failed to load script!");
        });
    }
    static void Restart(Call c,string name)
    {
        if(GameWorld.Current.Scripts.GetValueOrDefault(name) is {} script)c.Say(Renew(script)?"Script successfully reloaded.":"Failed to load script!");
        else if(Find(name) is {} quest)c.Say($"The quest {quest.Name} is part of the program. There is nothing to read again.");
        else c.Say($"The script {name} couldn't be found!");
    }
    static bool Renew(WorldScript script){script.unload();script.Dismiss();return GameWorld.Current.Launch(script.GetType());}
    static bool ReloadPage(Player p,int page)
    {
        const int PER_PAGE=16;
        int pages=(reloads.Length+PER_PAGE-1)/PER_PAGE;page=Math.Clamp(page,0,pages-1);
        string Cell((string Label,string Command) r)=>$"<td>{Button(r.Label,"reload "+r.Command,125,22)}</td>";
        string Go(string text,int to)=>to<0||to>=pages?"":Button(text,"reload_menu_page "+to,75);
        return Show(p,"reload.htm",("buttons","<table width=260 cellspacing=0 cellpadding=0><tr><td fixwidth=50>Value:</td><td fixwidth=150 height=25><edit var=\"value\" width=148></td></tr></table><br><table width=260>"
            +string.Concat(reloads.Skip(page*PER_PAGE).Take(PER_PAGE).Chunk(2).Select(pair=>"<tr>"+string.Concat(pair.Select(Cell))+(pair.Length<2?"<td></td>":"")+"</tr>"))
            +$"</table><table width=260><tr><td width=80 align=center>{Go("Prev",page-1)}</td><td width=100 align=center><font color=\"LEVEL\">Page {page+1} / {pages}</font></td><td width=80 align=center>{Go("Next",page+1)}</td></tr></table>"));
    }

    /// <summary>All inhabitants of the world at once (AdminSpawn).</summary>
    static void Census(Register On)
    {
        On("unspawnall",null,c=>
        {
            foreach(var p in World.getPlayers())p.sendPacket(SystemMessageId.THE_NPC_SERVER_IS_NOT_OPERATING_AT_THIS_TIME);
            GameWorld.Current.Exile.Begin();Access.Tell("NPC unspawn completed!");return true;
        });
        On("respawnall spawn_reload",null,c=>{var exile=GameWorld.Current.Exile;exile.Begin();exile.End();Access.Tell("NPC respawn completed!");return true;});
        On("spawn_debug_menu",null,c=>c.Show("spawns_debug.htm"));
        On("spawn_debug_print spawn_debug_print_menu",null,c=>
        {
            if(c.GM.getTarget() is not Npc {} n||n.getSpawn() is not {} at)return c.Tell(SystemMessageId.INVALID_TARGET);
            if(c.Int(1) is not {} kind)return true;
            int id=n.getId(),x=at.getX(),y=at.getY(),z=at.getZ(),h=at.getHeading();
            Java.LOGGER.info(kind switch{1=>$"<spawn npcId=\"{id}\" x=\"{x}\" y=\"{y}\" z=\"{z}\" heading=\"{h}\" respawn=\"0\" />",2=>$"{{ {id}, {x}, {y}, {z}, {h} }},",_=>$"('',1,{id},{x},{y},{z},0,0,{h},60,0,0),"});
            return !c.Name.EndsWith("_menu",StringComparison.OrdinalIgnoreCase)||c.Show("spawns_debug.htm");
        });
        On("spawn_misc spawnmisc",null,c=>
        {
            const int LEFT=-128670,TOP=-230115,FLOOR=-15536,RIGHT=-100432,APART=200,AT_ONCE=200;
            c.Say("WARNING: There are several known issues regarding this feature. Spawning all NPCs during runtime is STRONGLY NOT RECOMMENDED for live servers, just for developing environments.");
            var all=Zone.Types.Values.Where(t=>t.Look==null&&t.Id==t.Display&&t.Kind is not("GrandBoss" or "Pet" or "Decoy" or "Trap" or "Door")).OrderBy(t=>t.Id).ToArray();
            int columns=(RIGHT-LEFT)/APART+1;Location Spot(int i)=>new(LEFT+i%columns*APART,TOP-i/columns*APART,FLOOR);
            var p=c.GM;int next=0;
            // In portions, so that nobody else has to wait for it.
            void More()
            {
                for(int n=0;n<AT_ONCE&&next<all.Length;n++,next++)
                {
                    var spawn=new SpawnPoint(all[next]);spawn.setXYZ(Spot(next));spawn.setAmount(1);SpawnTable.getInstance().addSpawn(spawn);spawn.init();
                    if(spawn.getLastSpawn() is not {} npc)continue;
                    npc.setImmobilized(true);npc.disableCoreAI(true);foreach(var m in npc.getMinionList().getSpawnedMinions().ToArray())m.deleteMe();
                }
                if(next<all.Length)ThreadPool.schedule(More,250);
                else if(p.Present){p.teleToLocation(Spot(all.Length));Said(p,$"{all.Length} NPCs stand in the misc room.");}
            }
            More();return true;
        });
    }
}
