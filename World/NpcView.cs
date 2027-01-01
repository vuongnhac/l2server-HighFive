using System.Globalization;
using HighFiveQuests;
namespace HighFiveWorld;

/// <summary>What a shift-click on a creature shows (Java NpcShiftClick, PlayerShiftClick and NpcViewMod).</summary>
internal static class NpcView
{
    const string VIEW="data/html/mods/NpcView/",COMMAND="NpcViewMod ",UNKNOWN="<font color=FF0000>--</font>";
    const int DROPS_PER_PAGE=10,LONGEST=16000,GAUGE=235;
    static readonly string[] elements=["Fire","Water","Wind","Earth","Holy","Dark"];
    static readonly Lazy<Dictionary<(string,int),string>> icons=new(()=>File.ReadLines(Path.Combine(AppContext.BaseDirectory,"Data","icons.tsv"))
        .Select(l=>l.Split('\t')).ToDictionary(c=>(c[0],int.Parse(c[1],CultureInfo.InvariantCulture)),c=>c[2]));
    internal static string Icon(string kind,int id,string otherwise)=>icons.Value.GetValueOrDefault((kind,id),otherwise);
    internal static bool Allowed(Player p)=>p.isGM()||NpcConfig.ALT_GAME_VIEWNPC;
    internal static bool Knows(string command)=>command.StartsWith(COMMAND,StringComparison.Ordinal);

    /// <summary>The staff see the page with the buttons to kill and delete, everybody else, if the settings allow it, the plain one.</summary>
    internal static void Open(Player p,Npc n)
    {
        if(p.isGM())Examine(p,n);else if(!n.isDead())Look(p,n);
    }
    /// <summary>A button of these pages.</summary>
    internal static bool Run(Player p,string command)
    {
        var words=command.Split(' ',StringSplitOptions.RemoveEmptyEntries);
        if(words.Length<2)return false;
        bool drops=words[1].Equals("dropList",StringComparison.OrdinalIgnoreCase);
        if(drops&&words.Length<4)return false;
        string? which=words.ElementAtOrDefault(drops?3:2);int id=0;
        if(which!=null&&!int.TryParse(which,out id))return false;
        var prey=p.Session.Prey();
        if((which==null?p.Aim():prey?.ObjectId==id?prey:World.findObject(id)) is not Npc n||n.InstanceId!=p.InstanceId)return false;
        switch(words[1].ToLowerInvariant())
        {
            case "view":Look(p,n);return true;
            case "skills":Skills(p,n);return true;
            case "aggrolist":Hated(p,n);return true;
            case "droplist":
                if(words[2] is not ("DROP" or "SPOIL"))return false;
                int page=0;if(words.Length>4&&!int.TryParse(words[4],out page))return false;
                Drops(p,n,words[2]=="SPOIL",page);return true;
            default:return false;
        }
    }

    static void Show(Player p,string file,params (string Key,object? Value)[] values)
    {
        var html=new NpcHtmlMessage();html.setFile(p,file);
        foreach(var (key,value) in values)html.replace("%"+key+"%",Convert.ToString(value,CultureInfo.InvariantCulture)??"");
        p.sendPacket(html);
    }
    static int Resistance(Npc n,int element)=>(int)n.Stat(elements[element].ToLowerInvariant()+"Res");
    static (string Name,int Value) Edge(Npc n)
    {
        int at=-1,most=0;
        for(int e=0;e<elements.Length;e++)
        {
            int own=(n.T.Element==e?n.T.ElementPower:0)+(int)n.Effects.Modify(elements[e].ToLowerInvariant()+"Power",0);
            if(own>most){at=e;most=own;}
        }
        return (at<0?"None":elements[at],most);
    }
    static string Row(string name,object value,bool dark,string color="FFAA00")
        =>$"<tr><td><table width=270 border=0{(dark?" bgcolor=131210":"")}><tr><td width=100><font color={color}>{name}</font></td><td align=right width=170>{value}</td></tr></table></td></tr>";
    static void Examine(Player p,Npc n)
    {
        var spawn=n.getSpawn();var entry=spawn?.getNpcSpawnTemplate();var (edge,power)=Edge(n);
        string rest=spawn==null?UNKNOWN:spawn.getRespawnMinDelay()==0?"None"
            :spawn.getRespawnMinDelay()!=spawn.getRespawnMaxDelay()?$"{spawn.getRespawnMinDelay()/1000}-{spawn.getRespawnMaxDelay()/1000} sec":$"{spawn.getRespawnMinDelay()/1000} sec";
        // A monster of the character's own field has no mind of the shared world: its session leads it.
        bool own=World.findObject(n.ObjectId)!=n;
        Show(p,"data/html/admin/npcinfo.htm",
            ("objid",n.ObjectId),("class",(n.T.Look!=null?"Fake Player - ":"")+n.T.Kind),("race",n.T.Race==""?"NONE":n.T.Race),("id",n.getId()),("tmplid",n.getId()),("lvl",n.getLevel()),("name",n.getName()),
            ("aggro",n.isAttackable()?n.T.Aggro:0),("hp",(int)n.getCurrentHp()),("hpmax",n.getMaxHp()),("mp",(int)n.getCurrentMp()),("mpmax",n.getMaxMp()),
            ("patk",n.getPAtk()),("matk",n.getMAtk()),("pdef",n.getPDef()),("mdef",n.getMDef()),("accu",(int)n.Stat("accCombat")),("evas",(int)n.Stat("rEvas")),("crit",(int)n.Stat("critRate")),
            ("rspd",(int)n.getRunSpeed()),("aspd",n.getPAtkSpd()),("cspd",n.getMAtkSpd()),("atkType",n.T.getBaseAttackType()),("atkRng",n.T.Range),
            ("str",n.T.Str),("dex",n.T.Dex),("con",n.T.Con),("int",n.T.Int),("wit",n.T.Wit),("men",n.T.Men),
            ("loc",$"{n.X} {n.Y} {n.Z}"),("heading",n.Heading),("collision_radius",n.T.Radius),("collision_height",n.T.Height),("loc2d",(int)p.calculateDistance2D(n)),("loc3d",(int)p.calculateDistance3D(n)),
            ("ele_atk",edge),("ele_atk_value",power),("ele_dfire",Resistance(n,0)),("ele_dwater",Resistance(n,1)),("ele_dwind",Resistance(n,2)),("ele_dearth",Resistance(n,3)),("ele_dholy",Resistance(n,4)),("ele_ddark",Resistance(n,5)),
            ("territory",spawn==null?UNKNOWN:entry==null?"None":entry.getSpawnTemplate().getName()),("spawntype",spawn==null?UNKNOWN:spawn.HasTerritory?"Random":"Fixed"),
            ("spawnfile",UNKNOWN),("spawn",spawn==null?"<font color=FF0000>null</font>":$"{spawn.getX()} {spawn.getY()} {spawn.getZ()}"),("resp",rest),
            ("ai_intention",own?"":Row("Intention:",n.getAI().getIntention(),true)),("ai",""),("ai_type",Row("AIType",n.T.AiType,true)),
            ("ai_clan",Row("Clan & Range:",string.Join(", ",n.T.Clans)+" "+n.T.Help,false)),("ai_enemy_clan",Row("Aggro range:",n.T.AggroRange,true)),("route",""));
    }

    internal static string Gauge(long now,long most,string kind)
    {
        long current=Math.Min(now,most);int half=(GAUGE-10)/2;
        return $"<table width={GAUGE} cellpadding=0 cellspacing=0><tr><td background=\"L2UI_CT1.Gauges.Gauge_DF_Large_{kind}_bg_Center\"><img src=\"L2UI_CT1.Gauges.Gauge_DF_Large_{kind}_Center\" width={(long)((double)current/Math.Max(1,most)*GAUGE)} height=17></td></tr>"
            +$"<tr><td align=center><table cellpadding=0 cellspacing=-13><tr><td><table cellpadding=0 cellspacing=0><tr><td width={half} align=right>{current}</td><td width=10 align=center>/</td><td width={half}>{most}</td></tr></table></td></tr></table></td></tr></table>";
    }
    static string Rest(SpawnPoint? spawn)
    {
        if(spawn==null||spawn.getRespawnMinDelay()==0)return "None";
        long low=spawn.getRespawnMinDelay(),high=spawn.getRespawnMaxDelay();
        // The largest unit that expresses both without a remainder.
        var (size,name)=new[]{(86400000L,"Days"),(3600000L,"Hours"),(60000L,"Minutes"),(1000L,"Seconds"),(1L,"Milliseconds")}.First(u=>low%u.Item1==0&&high%u.Item1==0);
        low/=size;high/=size;
        return low==high?$"{low} {name}":$"{low}-{high} {name}";
    }
    static string Tab(string text,string command)=>$"<td align=center><button value=\"{text}\" width=62 height=21 action=\"bypass {COMMAND}{command}\" back=\"L2UI_CT1.Button_DF_Calculator_Down\" fore=\"L2UI_CT1.Button_DF_Calculator\"></td>";
    static string Tabs(Npc n)=>n.T.Drops.Length==0&&n.T.Spoils.Length==0?"":"<table width=270 border=0 bgcolor=\"444444\"><tr>"+Tab("Info","view "+n.ObjectId)
        +(n.T.Drops.Length>0?Tab("Drop","dropList DROP "+n.ObjectId):"")+(n.T.Spoils.Length>0?Tab("Spoil","dropList SPOIL "+n.ObjectId):"")+Tab("Aggro","aggrolist "+n.ObjectId)+"</tr></table><br>";
    static void Look(Player p,Npc n)
    {
        var (edge,power)=Edge(n);string arm=Traits.Arm(n);
        Show(p,VIEW+"Info.htm",("name",n.getName()),("npcId",n.getId()),("hpGauge",Gauge((long)n.getCurrentHp(),n.getMaxHp(),"HP")),("mpGauge",Gauge((long)n.getCurrentMp(),n.getMaxMp(),"MP")),
            ("respawn",Rest(n.getSpawn())),("atktype",arm[..1]+arm[1..].ToLowerInvariant()),("atkrange",n.T.Range),("patk",n.getPAtk()),("pdef",n.getPDef()),("matk",n.getMAtk()),("mdef",n.getMDef()),
            ("atkspd",n.getPAtkSpd()),("castspd",n.getMAtkSpd()),("critrate",(int)n.Stat("critRate")),("evasion",(int)n.Stat("rEvas")),("accuracy",(int)n.Stat("accCombat")),("speed",(int)n.getMoveSpeed()),
            ("attributeatktype",edge),("attributeatkvalue",power),("attributefire",Resistance(n,0)),("attributewater",Resistance(n,1)),("attributewind",Resistance(n,2)),("attributeearth",Resistance(n,3)),
            ("attributeholy",Resistance(n,4)),("attributedark",Resistance(n,5)),("menuButtons",Tabs(n)));
    }
    const string TIP="cellspacing=0 background=\"L2UI_CT1.Windows.Windows_DF_TooltipBG\">";
    static void Skills(Player p,Npc n)
        =>Show(p,VIEW+"Skills.htm",("npc_name",n.getName()),("npcId",n.getId()),("skills",string.Concat(n.T.SkillRows.Select(s=>
            $"<table width=260 height=32 {TIP}<tr><td width=32><img src=\"{Icon("skill",s.Id,"icon.skill0000")}\" width=32 height=32></td><td width=110>{SkillData.getInstance().getSkill(s.Id,s.Level)?.getName()??"Skill "+s.Id}</td><td width=45 align=center>{s.Id}</td><td width=35 align=center>{s.Level}</td></tr></table>"))));
    static void Hated(Player p,Npc n)
    {
        // The session itself knows whom a monster of its field is after.
        var all=World.findObject(n.ObjectId)==n?n.getAggroList().Values.Select(a=>(Who:a.getAttacker(),Hate:a.getHate(),Damage:a.getDamage()))
            :new Creature?[]{p,p.Beast}.OfType<Creature>().Select(c=>(Who:c,Hate:n.getHating(c),Damage:n.getHating(c))).Where(a=>a.Hate>0);
        Show(p,VIEW+"AggroList.htm",("npc_name",n.getName()),("npcId",n.getId()),("objid",n.ObjectId),("menuButtons",Tabs(n)),("aggrolist",string.Concat(all.OrderByDescending(a=>a.Hate).ThenByDescending(a=>a.Damage).Select(a=>
            $"<table width=260 height=32 {TIP}<tr><td width=10></td><td width=100>{a.Who.getName()}</td><td width=70 align=center>{a.Hate}</td><td width=70 align=center>{a.Damage}</td><td width=10></td></tr></table>"))));
    }
    static void Drops(Player p,Npc n,bool spoil,int page)
    {
        var all=(spoil?n.T.Spoils.AsEnumerable():n.T.Drops.SelectMany(g=>g.Options.Select(o=>o with{Probability=o.Probability*g.Chance/100}))).OrderBy(o=>o.Id).ToArray();
        if(all.Length==0)return;
        int pages=(all.Length+DROPS_PER_PAGE-1)/DROPS_PER_PAGE;page=Math.Clamp(page,0,pages-1);
        string bar=pages<2?"":"<table><tr>"+string.Concat(Enumerable.Range(0,pages).Select(i=>$"<td align=center><button value=\"{i+1}\" width=20 height=20 action=\"bypass {COMMAND}dropList {(spoil?"SPOIL":"DROP")} {n.ObjectId} {i}\" back=\"L2UI_CT1.Button_DF_Calculator_Down\" fore=\"L2UI_CT1.Button_DF_Calculator\"></td>"))+"</tr></table>";
        var text=new System.Text.StringBuilder();string more="";var plain=CultureInfo.InvariantCulture;
        foreach(var one in all.Skip(page*DROPS_PER_PAGE).Take(DROPS_PER_PAGE))
        {
            var (chance,amount)=Leavings.Rates(p,n.isRaid(),one.Id,spoil);
            if(chance==0)continue;
            long low=(long)(one.Min*amount),high=(long)(one.Max*amount);string count=low.ToString("#,##0",plain)+(low==high?"":" - "+high.ToString("#,##0",plain));
            string row=$"<table width=332 cellpadding=2 {TIP}<tr><td width=32 valign=top><img src=\"{Icon("item",one.Id,"icon.etc_question_mark_i00")}\" width=32 height=32></td><td fixwidth=300 align=center><font name=\"hs9\" color=\"CD9000\">&#{one.Id};</font></td></tr>"
                +$"<tr><td width=32></td><td width=300><table width=295 cellpadding=0 cellspacing=0><tr><td width=48 align=right valign=top><font color=\"LEVEL\">Amount:</font></td><td width=247 align=center>{count}</td></tr>"
                +$"<tr><td width=48 align=right valign=top><font color=\"LEVEL\">Chance:</font></td><td width=247 align=center>{Math.Min(one.Probability*chance,100).ToString("0.00##",plain)}%</td></tr></table></td></tr><tr><td width=32></td><td width=300>&nbsp;</td></tr></table>";
            // The client cuts longer pages off.
            if(text.Length+row.Length<LONGEST)text.Append(row);else more="<br><center>Too many drops! Could not display them all!</center>";
        }
        Show(p,VIEW+"DropList.htm",("name",n.getName()),("menuButtons",Tabs(n)),("pages",bar),("items",$"<table><tr><td>{text}</td></tr></table>{more}"));
    }
}
