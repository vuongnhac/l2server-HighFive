namespace HighFiveWorld;

/// <summary>Dialog files and script data copied from the datapack, addressed by their Java path.</summary>
internal sealed class HtmCache
{
    static readonly HtmCache instance=new();
    public static HtmCache getInstance()=>instance;
    static readonly string root=Path.Combine(AppContext.BaseDirectory,"Data");
    readonly Dictionary<string,string?> cache=new(StringComparer.Ordinal);
    static readonly Lazy<Dictionary<string,string>> scripts=new(()=>File.ReadLines(Path.Combine(root,"world","scripts.tsv")).Select(l=>l.Split('\t')).Where(f=>f.Length>1)
        .GroupBy(f=>f[0]).ToDictionary(g=>g.Key,g=>g.First()[1]));
    /// <summary>Directory below data/scripts that holds a script's files.</summary>
    internal static string ScriptPath(string name)=>scripts.Value.GetValueOrDefault(name)??"ai/"+name;
    /// <summary>Location on disk of a datapack or configuration file.</summary>
    internal static string Resolve(string path)
    {
        path=path.Replace('\\','/');
        if(path.StartsWith("./"))path=path[2..];
        if(path.Split('/').Contains("..")||Path.IsPathRooted(path))throw new InvalidDataException("Refused path "+path);
        if(path.StartsWith("data/"))path=path[5..];
        return Path.Combine(root,"world",path);
    }
    public bool contains(string path)=>Read(path)!=null;
    string? Read(string path)
    {
        if(cache.TryGetValue(path,out var known))return known;
        if(path.Split('/','\\').Contains(".."))return null;
        string file=Resolve(path);
        return cache[path]=File.Exists(file)?File.ReadAllText(file):null;
    }
    internal void Forget()=>cache.Clear();
    /// <summary>Forgets one page or a whole folder. False when there is no such file.</summary>
    internal bool Forget(string path)
    {
        if(path.Split('/','\\').Contains("..")||Resolve(path) is var file&&!File.Exists(file)&&!Directory.Exists(file))return false;
        foreach(string key in cache.Keys.Where(k=>k.Replace('\\','/').StartsWith(path,StringComparison.Ordinal)).ToArray())cache.Remove(key);
        return true;
    }
    public string? getHtm(Player? player,string path)
    {
        // The staff sees which file a page comes from.
        if(GeneralConfig.GM_DEBUG_HTML_PATHS&&player?.isGM()==true)player.Post(Wire.Packet((int)ServerPackets.SAY2,0,0,"HTML",-1,path.StartsWith("data/",StringComparison.Ordinal)?path[5..]:path));
        return Read(path);
    }
}
/// <summary>Which dialog file each kind of town NPC opens.</summary>
internal static class NpcDialogs
{
    static string? Folder(string kind)=>kind switch
    {
        "Adventurer"=>"adventurer_guildsman","Teleporter" or "DungeonGatekeeper"=>"teleporter","Fisherman"=>"fisherman","Guard"=>"guard","Merchant"=>"merchant",
        "PetManager"=>"petmanager","Trainer"=>"trainer","Warehouse"=>"warehouse",_ when kind.StartsWith("Kratei")=>"krateisCube",_ when kind.StartsWith("UC")=>"undergroundColiseum",_=>null
    };
    /// <summary>The page on which some traders send a murderer away, when the settings say so and there is one.</summary>
    internal static string? Outcast(Player p,Npc npc)
    {
        if(p.getKarma()<=0)return null;
        string? folder=npc.T.Kind switch
        {
            "Merchant" when !PlayerConfig.ALT_GAME_KARMA_PLAYER_CAN_SHOP=>"merchant","Teleporter" when !PlayerConfig.ALT_GAME_KARMA_PLAYER_CAN_USE_GK=>"teleporter",
            "Warehouse" when !PlayerConfig.ALT_GAME_KARMA_PLAYER_CAN_USE_WAREHOUSE=>"warehouse","Fisherman" when !PlayerConfig.ALT_GAME_KARMA_PLAYER_CAN_SHOP=>"fisherman",_=>null
        };
        string page=$"data/html/{folder}/{npc.getId()}-pk.htm";
        return folder!=null&&HtmCache.getInstance().contains(page)?page:null;
    }
    internal static string PathFor(Npc npc,int value)
    {
        int id=npc.getId();
        switch(id)
        {
            case >=31127 and <=31131:return "data/html/seven_signs/festival/dawn_guide.htm";
            case >=31137 and <=31141:return "data/html/seven_signs/festival/dusk_guide.htm";
            case >=31132 and <=31136 or >=31142 and <=31146:return "data/html/seven_signs/festival/festival_witch.htm";
            case 31092:return "data/html/seven_signs/blkmrkt_1.htm";
            case 31113:return "data/html/seven_signs/mammmerch_1.htm";
            case 31126:return "data/html/seven_signs/mammblack_1.htm";
            case >=31865 and <=31918:return "data/html/seven_signs/rift/GuardianOfBorder"+(value==0?"":"-"+value)+".htm";
        }
        if(npc.T.Kind=="BroadcastingTower")return Audience.TowerPage(npc,value);
        if(npc.T.Kind=="FortLogistics")return "data/html/fortress/logistics"+(value==0?"":"-"+value)+".htm";
        string page=value==0?id.ToString():id+(npc.T.Kind.StartsWith("Kratei")?"-0":"-")+value;
        if(Folder(npc.T.Kind) is {} folder)return $"data/html/{folder}/{page}.htm";
        string plain="data/html/default/"+page+".htm";
        return HtmCache.getInstance().contains(plain)?plain:"data/html/npcdefault.htm";
    }
    /// <summary>What a trainer says to someone of the wrong profession; null when only the built-in text exists.</summary>
    static string? NoTeach(Npc npc)
    {
        int id=npc.getId();
        if(npc.T.Kind is "Warehouse" or "Trainer")
        {
            string own=$"data/html/{Folder(npc.T.Kind)}/{id}-noteach.htm";
            if(HtmCache.getInstance().contains(own))return own;
        }
        string healer=$"data/scripts/ai/others/HealerTrainer/{id}-noteach.html";
        return HtmCache.getInstance().contains(healer)?healer:null;
    }
    internal static void ShowNoTeach(Npc npc,Player p)
    {
        var html=new NpcHtmlMessage(npc.ObjectId);
        if(NoTeach(npc) is {} file)html.setFile(p,file);
        else html.setHtml("<html><body>I cannot teach you any skills.<br>You must find your current class teachers.</body></html>");
        html.replace("%objectId%",npc.ObjectId);p.sendPacket(html);
    }
}
