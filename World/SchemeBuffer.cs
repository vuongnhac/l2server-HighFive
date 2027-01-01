using System.Globalization;
using System.Text;
using System.Xml.Linq;
using HighFiveQuests;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>An NPC that blesses people, one skill at a time or by the sets they put together (SchemeBuffer, SchemeBufferTable).</summary>
internal static class SchemeBuffer
{
    internal const string KIND="SchemeBuffer";
    const int PER=6,LONGEST=14,ACROSS=4,WIDE=256,ICON=40,BUTTON=32,TEXT=WIDE-ICON-BUTTON,SIDE=70,MIDDLE=WIDE-2*SIDE;
    const string MAGE="MAGE_GROUP",FIGHTER="FIGHTER_GROUP",NO_PET="You don't have a pet.",LINE="<img src=\"L2UI.SquareGray\" width=256 height=1>";
    sealed record Row(int Id,int Level,int Price,string About);
    static readonly Table<(string Type,Row[] Rows)[]> groups=new(()=>[..XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data","world","SchemeBufferSkills.xml")).Elements("category").Select(c=>((string)c.Attribute("type")!,
        c.Elements("buff").Select(b=>new Row((int)b.Attribute("id")!,(int?)b.Attribute("level")??1,(int?)b.Attribute("price")??0,(string?)b.Attribute("desc")??"")).ToArray()))]);
    static Row[] Of(string type)=>groups.Value.FirstOrDefault(g=>g.Type.Equals(type,StringComparison.OrdinalIgnoreCase)).Rows??[];
    static Row? Find(int id)=>groups.Value.SelectMany(g=>g.Rows).FirstOrDefault(r=>r.Id==id);
    static Dictionary<string,List<int>> Sets(Player p)=>p.P.BuffSchemes;
    static int Price(List<int> ids)=>SchemeBufferConfig.BUFFER_STATIC_BUFF_COST>0?ids.Count*SchemeBufferConfig.BUFFER_STATIC_BUFF_COST:ids.Sum(i=>Find(i)?.Price??0);
    static int Count(List<int> ids,bool dances)=>ids.Count(i=>SkillData.getInstance().getSkill(i,1)?.Dance==dances);
    static bool Number(string s,out int n)=>int.TryParse(s,NumberStyles.None,CultureInfo.InvariantCulture,out n);
    static void Page(Player p,Npc n,int part,params (string Key,string Value)[] fields)
    {
        var html=new NpcHtmlMessage(n.ObjectId);html.setFile(p,$"data/html/mods/SchemeBuffer/{n.getId()}{(part==0?"":"-"+part)}.htm");
        foreach(var (key,value) in fields)html.replace(key,value);
        html.replace("%objectId%",n.ObjectId);p.sendPacket(html);p.sendPacket(ActionFailed.STATIC_PACKET);
    }
    internal static void Greet(Player p,Npc n)=>Page(p,n,0);
    static void Bless(Npc n,Creature to,int id,int level){if(SkillData.getInstance().getSkill(id,level) is {} s)s.applyEffects(n,to);}
    /// <summary>The player, or its pet when the link asks for it.</summary>
    static Creature? Whom(Player p,string word)
    {
        if(!word.Equals("pet",StringComparison.OrdinalIgnoreCase))return p;
        if(p.Beast is {} pet)return pet;
        p.sendMessage(NO_PET);return null;
    }
    internal static bool Run(Player p,Npc n,string command)
    {
        var f=command.Replace("createscheme ","createscheme;").Split(';',StringSplitOptions.RemoveEmptyEntries);
        if(f.Length==0)return false;
        string A(int at,string usual="")=>at<f.Length?f[at]:usual;
        int page;
        switch(f[0])
        {
            case "menu":Greet(p,n);return true;
            case "cleanup":p.stopAllEffects();p.Beast?.stopAllEffects();Greet(p,n);return true;
            case "heal":
                p.setCurrentHp(p.getMaxHp());p.setCurrentMp(p.getMaxMp());p.setCurrentCp(p.getMaxCp());
                if(p.Beast is {} tired){tired.setCurrentHp(tired.getMaxHp());tired.setCurrentMp(tired.getMaxMp());}
                Greet(p,n);return true;
            case "support":List(p,n);return true;
            case "givebuffs" when f.Length>1:Give(p,n,f[1],A(3));return true;
            case "editschemes" when f.Length>3&&Number(f[3],out page):Edit(p,n,f[1],f[2],page);return true;
            case "skillselect" or "skillunselect" when f.Length>4&&Number(f[3],out int id)&&Number(f[4],out page):
                if(!Sets(p).TryGetValue(f[2],out var set)){p.sendMessage($"Invalid scheme name: {f[2]}.");List(p,n);return true;}
                if(f[0]=="skillunselect")set.Remove(id);
                else if(Find(id)!=null&&!set.Contains(id)&&SkillData.getInstance().getSkill(id,1) is {} chosen)
                {
                    bool dance=chosen.Dance;
                    if(Count(set,dance)<(dance?PlayerConfig.DANCES_MAX_AMOUNT:p.Effects.BuffLimit))set.Add(id);
                    else p.sendMessage($"This scheme has reached the maximum amount of {(dance?"dances/songs":"buffs")}.");
                }
                Edit(p,n,f[1],f[2],page);return true;
            case "createscheme":Create(p,n,A(1).Trim());return true;
            case "deletescheme":if(f.Length>1)Sets(p).Remove(f[1]);else p.sendMessage("This scheme name is invalid.");List(p,n);return true;
            case "manual":if(Number(A(2,"1"),out page))Manual(p,n,A(1,"Buffs"),page,A(3,"me"));else Greet(p,n);return true;
            case "castbuff" when f.Length>4&&Number(f[1],out int cast)&&Number(f[3],out page):
                if(Of(f[2]).FirstOrDefault(r=>r.Id==cast) is {} row&&Whom(p,f[4]) is {} to)Bless(n,to,cast,row.Level);
                Manual(p,n,f[2],page,f[4]);return true;
            case "autobuff":
                if(Whom(p,A(1,"me")) is {} whole)
                {
                    var rows=Of(p.isMageClass()?MAGE:FIGHTER);
                    foreach(var r in rows)Bless(n,whole,r.Id,r.Level);
                    p.sendMessage(rows.Length==0?"Auto buff configuration is not available.":"Auto buff applied successfully!");
                }
                Greet(p,n);return true;
        }
        return false;
    }
    static void Give(Player p,Npc n,string name,string whom)
    {
        if(!Sets(p).TryGetValue(name,out var set)){p.sendMessage($"Invalid scheme name: {name}.");List(p,n);return;}
        if(Whom(p,whom) is not {} to)return;
        int cost=Price(set);
        if(cost>0&&!(SchemeBufferConfig.BUFFER_ITEM_ID==57?p.reduceAdena(ItemProcessType.FEE,cost,n,true):p.destroyItemByItemId(ItemProcessType.FEE,SchemeBufferConfig.BUFFER_ITEM_ID,cost,n,true)))return;
        foreach(int id in set)if(Find(id) is {} r)Bless(n,to,id,r.Level);
    }
    static void Create(Player p,Npc n,string name)
    {
        if(name.Length is 0 or >LONGEST){p.sendMessage($"Scheme's name must contain up to {LONGEST} chars.");return;}
        if(!name.All(c=>char.IsAsciiLetterOrDigit(c)||" .,-+!?".Contains(c))||!name.Any(char.IsAsciiLetterOrDigit)){p.sendMessage("Please use plain alphanumeric characters.");return;}
        if(Sets(p).Count>=SchemeBufferConfig.BUFFER_MAX_SCHEMES){p.sendMessage("Maximum schemes amount is already reached.");return;}
        if(Sets(p).Keys.Any(k=>k.Equals(name,StringComparison.OrdinalIgnoreCase))){p.sendMessage($"The scheme name already exists: {name}.");return;}
        Sets(p)[name]=[];List(p,n);
    }
    static void List(Player p,Npc n)
    {
        var b=new StringBuilder();
        if(Sets(p).Count==0)b.Append("<font color=\"LEVEL\">You haven't defined any scheme.</font>");
        foreach(var (name,ids) in Sets(p).OrderBy(s=>s.Key,StringComparer.OrdinalIgnoreCase))
        {
            int cost=Price(ids);string at="<a action=\"bypass -h npc_%objectId%_";
            b.Append($"<font color=\"LEVEL\">{name} [{ids.Count} skill(s)]{(cost>0?" - cost: "+cost.ToString("N0",CultureInfo.InvariantCulture):"")}</font><br1>{at}givebuffs;{name};{cost}\">Use on Me</a>&nbsp;|&nbsp;{at}givebuffs;{name};{cost};pet\">Use on Pet</a>&nbsp;|&nbsp;")
                .Append($"{at}editschemes;Buffs;{name};1\">Edit</a>&nbsp;|&nbsp;{at}deletescheme;{name}\">Delete</a><br>");
        }
        Page(p,n,1,("%schemes%",b.ToString()),("%max_schemes%",SchemeBufferConfig.BUFFER_MAX_SCHEMES.ToString()));
    }
    static (Row[] Rows,int Page,int Pages) Slice(Row[] all,int page)
    {
        int pages=Math.Max(1,(all.Length+PER-1)/PER);page=Math.Clamp(page,1,pages);return (all.Skip((page-1)*PER).Take(PER).ToArray(),page,pages);
    }
    static void Line(StringBuilder b,int at,Row r,int level,string link,string look)
    {
        if(SkillData.getInstance().getSkill(r.Id,level) is not {} s)return;
        b.Append($"<table width=\"{WIDE}\"{(at%2==0?" bgcolor=\"000000\"":"")}><tr><td height=40 width={ICON} align=center><img src=\"{NpcView.Icon("skill",r.Id,"icon.skill0000")}\" width=32 height=32></td><td width={TEXT}>{s.getName()}<br1><font color=\"B09878\">{r.About}</font></td>")
            .Append($"<td width={BUTTON} align=center><button action=\"bypass -h npc_%objectId%_{link}\" width=32 height=32 back=\"L2UI_CH3.mapbutton_{look}2\" fore=\"L2UI_CH3.mapbutton_{look}1\"></td></tr></table>{LINE}");
    }
    static void Foot(StringBuilder b,int page,int pages,Func<int,string> link)
    {
        string To(int other,string word)=>other>=1&&other<=pages?$"<a action=\"bypass -h npc_%objectId%_{link(other)}\">{word}</a>":word;
        b.Append($"<br1>{LINE}<table width=\"{WIDE}\" bgcolor=000000><tr><td align=left width={SIDE}>{To(page-1,"Previous")}</td><td align=center width={MIDDLE}>Page {page}</td><td align=right width={SIDE}>{To(page+1,"Next")}</td></tr></table>{LINE}");
    }
    static void Edit(Player p,Npc n,string type,string name,int wanted)
    {
        var set=Sets(p).GetValueOrDefault(name)??[];var b=new StringBuilder();
        if(Of(type) is {Length:>0} all)
        {
            var (rows,page,pages)=Slice(all,wanted);int at=0;
            foreach(var r in rows){bool on=set.Contains(r.Id);Line(b,at++,r,1,$"{(on?"skillunselect":"skillselect")};{type};{name};{r.Id};{page}",on?"zoomout":"zoomin");}
            Foot(b,page,pages,o=>$"editschemes;{type};{name};{o}");
        }
        else b.Append("That group doesn't contain any skills.");
        var types=new StringBuilder("<table>");int cell=0;
        foreach(var (one,_) in groups.Value.Where(g=>g.Type is not (MAGE or FIGHTER)))
        {
            if(cell%ACROSS==0)types.Append("<tr>");
            types.Append("<td width=65>").Append(one.Equals(type,StringComparison.OrdinalIgnoreCase)?one:$"<a action=\"bypass -h npc_%objectId%_editschemes;{one};{name};1\">{one}</a>").Append("</td>");
            if(++cell%ACROSS==0)types.Append("</tr>");
        }
        if(cell%ACROSS!=0)types.Append("</tr>");
        Page(p,n,2,("%schemename%",name),("%count%",$"{Count(set,false)} / {p.Effects.BuffLimit} buffs, {Count(set,true)} / {PlayerConfig.DANCES_MAX_AMOUNT} dances/songs"),("%typesframe%",types+"</table>"),("%skilllistframe%",b.ToString()));
    }
    static void Manual(Player p,Npc n,string type,int wanted,string whom)
    {
        if(Of(type) is not {Length:>0} all){p.sendMessage("That category doesn't contain any skills.");return;}
        whom=whom.Equals("pet",StringComparison.OrdinalIgnoreCase)?"pet":"me";type=groups.Value.First(g=>g.Type.Equals(type,StringComparison.OrdinalIgnoreCase)).Type;
        var (rows,page,pages)=Slice(all,wanted);var b=new StringBuilder();
        string Tab(string key,string word)=>$"<td width=\"{WIDE/2}\" align=\"center\">{(key==whom?$"<font color=\"LEVEL\">{word}</font>":$"<a action=\"bypass -h npc_%objectId%_manual;{type};{page};{key}\">{word}</a>")}</td>";
        b.Append($"<table width=\"{WIDE}\"><tr>{Tab("me","Me")}{Tab("pet","Pet")}</tr></table><br1>");int at=0;
        foreach(var r in rows)Line(b,at++,r,r.Level,$"castbuff;{r.Id};{type};{page};{whom}","zoomin");
        Foot(b,page,pages,o=>$"manual;{type};{o};{whom}");b.Append("<br1><center><a action=\"bypass -h npc_%objectId%_menu\">Back</a></center>");
        Page(p,n,3,("%category%",type),("%skills%",b.ToString()));
    }
}
