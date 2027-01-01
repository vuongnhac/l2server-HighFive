using System.Globalization;
using System.Text;
using HighFiveQuests;
using static Wire;
using M=SystemMessageId;
namespace HighFiveWorld;

internal sealed record Favourite(int Id,string Title,string Link,long Added);
internal sealed class BoardTopic
{
    public int Id {get;set;}
    public string Title {get;set;}="";
    public string Text {get;set;}="";
    public string Author {get;set;}="";
    public int AuthorId {get;set;}
    public long Written {get;set;}
}
/// <summary>The memos of a character or one of the two boards of a clan.</summary>
internal sealed class BoardRecord
{
    public int Id {get;set;}
    public int Owner {get;set;}
    /// <summary>Empty for the memos of a character.</summary>
    public string Name {get;set;}="";
    public int Last {get;set;}
    public List<BoardTopic> Topics {get;set;}=[];
}
internal sealed class NoticeRecord
{
    public string Text {get;set;}="";
    public bool On {get;set;}
}
/// <summary>Everything written on the community board.</summary>
internal sealed class BoardArchive
{
    public int LastBoard {get;set;}=1;
    public int LastBookmark {get;set;}
    public List<BoardRecord> Boards {get;set;}=[];
    public Dictionary<int,List<Favourite>> Bookmarks {get;set;}=[];
    public Dictionary<int,NoticeRecord> Notices {get;set;}=[];
}
/// <summary>The community board (Alt+B): links are answered with pages the client shows in its own window.</summary>
internal static class Boards
{
    /// <summary>The board with shops, teleports and blessings, off unless the server owner wants it (CustomCommunityBoard).</summary>
    internal static bool Custom {get=>CommunityBoardConfig.CUSTOM_CB_ENABLED;set=>CommunityBoardConfig.CUSTOM_CB_ENABLED=value;}
    const string DIR="data/html/CommunityBoard/",ANNOUNCEMENT="Announcement",FREE="Free Board";
    const int PART=16250,FORM=8192,BOOKMARKS=100,MEMOS=100,PER_PAGE=12,CLANS=7,TITLE=128,MOST=16000;
    static readonly int[] regions=[1049,1052,1053,1057,1060,1059,1248,1247,1056];
    static BoardArchive All=>GameWorld.Current.Save.Boards;
    static void Keep()=>GameWorld.Current.SaveRequested=true;
    static string Read(Player p,string file)=>HtmCache.getInstance().getHtm(p,DIR+file)??"";
    static string Stamp(long ms,string format)=>DateTimeOffset.FromUnixTimeMilliseconds(ms).LocalDateTime.ToString(format,CultureInfo.InvariantCulture);
    static string Plain(string text)=>text.Replace("<","&lt;").Replace(">","&gt;");
    static string Clean(string text)=>text.Contains("action",StringComparison.OrdinalIgnoreCase)&&text.Contains("bypass",StringComparison.OrdinalIgnoreCase)?"":System.Text.RegularExpressions.Regex.Replace(text,"<.*?>","");
    static byte[] Window(string content)=>Packet((int)ServerPackets.SHOW_BOARD,(byte)1,"bypass _bbshome","bypass _bbsgetfav","bypass _bbsloc","bypass _bbsclan","bypass _bbsmemo","bypass _bbsmail","bypass _bbsfriends","bypass bbs_add_fav",content);
    internal static void Close(Player p)=>p.Post(Packet((int)ServerPackets.SHOW_BOARD,(byte)0,"bypass _bbshome","bypass _bbsgetfav","bypass _bbsloc","bypass _bbsclan","bypass _bbsmemo","bypass _bbsmail","bypass _bbsfriends","bypass bbs_add_fav",""));
    /// <summary>A page goes out in three parts. A part without content reads "null", as the client has always been told.</summary>
    internal static bool Send(Player p,string html)
    {
        if(html.Length>=PART*3)html="<html><body><br><center>Error: HTML was too long!</center></body></html>";
        for(int i=0;i<3;i++)p.Post(Window($"{101+i}\b{(html.Length>i*PART||i==0?html.Substring(i*PART,Math.Min(PART,html.Length-i*PART)):"null")}"));
        return true;
    }
    static bool Trouble(Player p,string text)=>Send(p,$"<html><body><br><br><center>{Plain(text)}</center><br><br></body></html>");
    /// <summary>A page with an input field and what the field shows at first.</summary>
    static bool Form(Player p,string html,string text=" ",string title=" ",string date="0")
    {
        if(html.Length<FORM)p.Post(Window("1001\b"+html));
        p.Post(Window("1002\b"+string.Concat(new[]{"0","0","0","0","0","0",p.getName(),p.ObjectId.ToString(),"","9",title,title,text,date,date,"0","0"}.Select(s=>s+"\b"))));return true;
    }
    static void Mark(Player p,string title,string command)=>p.Desk.BoardPage=(title,command);

    static readonly string[] stock=["_bbshome","_bbstop","_bbsgetfav","bbs_add_fav","_bbsdelfav_","_bbsloc","_bbsclan","_bbslink","_maillist","_friendlist","_friendblocklist","_bbsmemo","_bbstopics","_bbsposts"],
        extra=["_bbsexcmultisell","_bbsmultisell","_bbsteleport","_bbsbuff","_bbsheal","_bbssell","_bbsdelevel","_bbspremium","_bbs_search_item","_bbs_search_drop","_bbs_npc_trace"];
    internal static bool Knows(string command)=>stock.Any(c=>command.StartsWith(c,StringComparison.OrdinalIgnoreCase))||Custom&&extra.Any(c=>command.StartsWith(c,StringComparison.OrdinalIgnoreCase));
    internal static bool Follow(Player p,string command)
    {
        if(command.Length>256||command.Any(char.IsControl))return false;
        if(!GeneralConfig.ENABLE_COMMUNITY_BOARD){p.sendPacket(SystemMessageId.THE_COMMUNITY_SERVER_IS_CURRENTLY_OFFLINE);return true;}
        var f=command.Split(';');
        if(Custom&&extra.Any(c=>command.StartsWith(c,StringComparison.Ordinal)))return Extra(p,command,f);
        if(f[0] is "_bbshome" or "_bbstop"&&Shut(p) is {} why){p.sendMessage(why);return false;}
        switch(f[0])
        {
            case "_bbshome" or "_bbstop" when f.Length==1:
                Mark(p,"Home",command);
                return Send(p,Custom?Framed(p,"home"):Read(p,"home.html").Replace("%fav_count%",(All.Bookmarks.GetValueOrDefault(p.ObjectId)?.Count??0).ToString()).Replace("%region_count%","0").Replace("%clan_count%",GameWorld.Current.Clans.All.Count().ToString()));
            case "_bbstop" when f.Length==2&&f[1].EndsWith(".html")&&!f[1].Contains(".."):
                string page=Custom?Framed(p,f[1][..^5]):Read(p,f[1]);return page.Length>0&&Send(p,page);
            case "_bbsgetfav":return Favourites(p);
            case "bbs_add_fav":return AddFavourite(p);
            case var one when one.StartsWith("_bbsdelfav_"):
                if(!int.TryParse(one["_bbsdelfav_".Length..],out int bookmark))return false;
                if(All.Bookmarks.GetValueOrDefault(p.ObjectId)?.RemoveAll(b=>b.Id==bookmark)>0)Keep();
                return Favourites(p);
            case "_bbsloc":return f.Length==1?Regions(p,command):int.TryParse(f[1],out int region)&&Region(p,command,region);
            case "_bbslink":return Send(p,Read(p,"homepage.html"));
            case var mail when mail.StartsWith("_maillist"):Mark(p,"Mail Command",command);return Send(p,Read(p,"mail.html"));
            case var friends when friends.StartsWith("_friendlist"):Mark(p,"Friends List",command);return Send(p,Read(p,"friends_list.html"));
            case var blocked when blocked.StartsWith("_friendblocklist"):Mark(p,"Ignore list",command);return Send(p,Read(p,"friends_block_list.html"));
            case "_bbsmemo" or "_bbstopics" or "_bbsposts":return Topics(p,command,f);
            case var clan when clan.StartsWith("_bbsclan"):return Clans(p,command,f);
        }
        return false;
    }
    /// <summary>What a character typed into a form of the board.</summary>
    internal static bool Write(Player p,string url,string a,string b,string c,string d,string e)
    {
        switch(url)
        {
            case "Topic":
                if(a is not ("crea" or "del")||Board(p,b) is not {} board)return false;
                if(a=="del")return Topic(board,c) is {} old&&MayWrite(p,board,old)&&Delete(p,board,old);
                if(!MayWrite(p,board,null))return false;
                if(board.Name.Length==0&&board.Topics.Count>=MEMOS){p.sendPacket(M.THE_MEMO_BOX_IS_FULL_THERE_IS_A_100_MEMO_LIMIT);return false;}
                board.Topics.Add(new(){Id=++board.Last,Title=Cut(e,TITLE),Text=Cut(Clean(d),MOST),Author=p.getName(),AuthorId=p.ObjectId,Written=GameWorld.Millis});Keep();return List(p,board,1);
            case "Post":
                var ids=a.Split(';');
                if(ids.Length<3||ids[2]!="0"||Board(p,ids[0]) is not {} place||Topic(place,ids[1]) is not {} topic||!MayWrite(p,place,topic))return false;
                topic.Text=Cut(Clean(d),MOST);Keep();return Show(p,place,topic);
            case "Region":return false;
            case "Notice":
                if(p.getClan() is not {} clan||!p.isClanLeader())return false;
                Notice(clan).Text=Cut(c,MOST);Keep();p.sendPacket(M.YOUR_CLAN_NOTICE_HAS_BEEN_SAVED);return true;
            default:return Trouble(p,"The command: "+url+" is not implemented yet.");
        }
    }
    static string Cut(string text,int most)=>text.Length>most?text[..most]:text;

    // Bookmarks
    static bool Favourites(Player p)
    {
        string row=Read(p,"favorite_list.html");
        return Send(p,Read(p,"favorite.html").Replace("%fav_list%",string.Concat((All.Bookmarks.GetValueOrDefault(p.ObjectId)??[]).OrderByDescending(b=>b.Added).ThenByDescending(b=>b.Id)
            .Select(b=>row.Replace("%fav_bypass%",b.Link).Replace("%fav_title%",b.Title).Replace("%fav_add_date%",Stamp(b.Added,"yyyy-MM-dd HH:mm:ss")).Replace("%fav_id%",b.Id.ToString())))));
    }
    static bool AddFavourite(Player p)
    {
        if(p.Desk.BoardPage is not {} page)return false;
        p.Desk.BoardPage=null;
        if(!All.Bookmarks.TryGetValue(p.ObjectId,out var own))All.Bookmarks[p.ObjectId]=own=[];
        if(own.Count<BOOKMARKS){own.Add(new(++All.LastBookmark,page.Title,page.Link,GameWorld.Millis));Keep();}
        return Favourites(p);
    }

    // Castles and halls
    static string Link(Clan? clan,string none)=>clan==null?none:$"<a action=\"bypass _bbsclan_clanhome;{clan.Id}\">{clan.Name}</a>";
    static string Tax(double percent)=>percent.ToString("0.0###",CultureInfo.InvariantCulture)+"%";
    static bool Regions(Player p,string command)
    {
        Mark(p,"Region",command);string row=Read(p,"region_list.html");
        var castles=CastleManager.getInstance().getCastles().OrderBy(c=>c.getResidenceId()).ToArray();
        return Send(p,Read(p,"region.html").Replace("%region_list%",string.Concat(castles.Take(regions.Length).Select((c,i)=>
        {
            var owner=c.getOwner();
            return row.Replace("%region_id%",i.ToString()).Replace("%region_name%",regions[i].ToString()).Replace("%region_owning_clan%",Link(owner,"NPC")).Replace("%region_owning_clan_alliance%",owner?.AllianceName??"None").Replace("%region_tax_rate%",Tax(c.getTaxPercent()));
        }))));
    }
    static bool Region(Player p,string command,int id)
    {
        Mark(p,"Region>",command);
        if(CastleManager.getInstance().getCastles().OrderBy(c=>c.getResidenceId()).ElementAtOrDefault(id) is not {} castle||id<0)return false;
        var owner=castle.getOwner();var halls=ClanHallTable.getInstance().getAuctionable().Where(h=>h.getLocation()==castle.getName()).ToArray();
        var list=new StringBuilder("<br><br><table width=610 bgcolor=A7A19A><tr><td width=5></td><td width=200>Clan Hall Name</td><td width=200>Owning Clan</td><td width=200>Clan Leader Name</td><td width=5></td></tr></table><br1>");
        if(halls.Length==0)list.Append("<table width=610><tr><td align=\"left\">There are no clan halls in this region.</td></tr></table>");
        foreach(var h in halls)
            list.Append($"<table><tr><td width=5></td><td width=150>{h.getName()}</td><td width=150>{Link(h.getOwner(),"None")}</td><td width=150>{h.getOwner()?.getLeaderName()??"None"}</td><td width=150>None</td><td width=5></td></tr></table><br1><img src=\"L2UI.Squaregray\" width=605 height=1><br1>");
        return Send(p,Read(p,"region_show.html").Replace("%regionName%",castle.getName()).Replace("%tax%",Tax(castle.getTaxPercent())).Replace("%nextTax%",Tax(castle.getNextTaxPercent())).Replace("%lord%",owner?.getLeaderName()??"NPC")
            .Replace("%clanName%",Link(owner,"NPC")).Replace("%allyName%",owner?.AllianceName??"None").Replace("%siegeDate%",Stamp(castle.getSiegeDate().getTimeInMillis(),"dd-MM-yyyy HH:mm")).Replace("%hallsList%",list.ToString()));
    }

    // Clans
    internal static NoticeRecord Notice(Clan clan){if(!All.Notices.TryGetValue(clan.Id,out var n))All.Notices[clan.Id]=n=new();return n;}
    internal static bool HasNotice(Player p)=>p.getClan() is {} clan&&All.Notices.GetValueOrDefault(clan.Id) is {On:true};
    /// <summary>Members read the notice of their leader when they enter the game.</summary>
    internal static void Entered(Player p)
    {
        if(p.getClan() is not {} clan||All.Notices.GetValueOrDefault(clan.Id) is not {On:true} notice)return;
        var html=new NpcHtmlMessage(0);html.setFile(p,"data/html/clanNotice.htm");
        html.replace("%clan_name%",clan.Name);html.replace("%notice_text%",Clean(notice.Text).Replace("\r\n","<br>").Replace("\n","<br>"));p.sendPacket(html);
    }
    static bool Clans(Player p,string command,string[] f)
    {
        switch(f[0])
        {
            case "_bbsclan" when f.Length==1:Mark(p,"Clan",command);return p.getClan() is {Level:>=2} own?Home(p,own):ClanList(p,1);
            case "_bbsclan_clanlist":Mark(p,"Clan List",command);return ClanList(p,f.Length>1&&int.TryParse(f[1],out int page)?page:1);
            case "_bbsclan_clanhome":
                Mark(p,"Clan Home",command);
                var clan=f.Length>1&&int.TryParse(f[1],out int id)?GameWorld.Current.Clans.Get(id):p.getClan();
                if(clan==null)return ClanList(p,1);
                return f.Length>2&&clan==p.getClan()&&f[2] is "announce" or "cbb"?List(p,Board(clan,f[2]=="announce"?ANNOUNCEMENT:FREE),1):Home(p,clan);
            case "_bbsclan_clannotice_edit":Mark(p,"Clan Edit",command);return NoticePage(p);
            case "_bbsclan_clannotice_enable" or "_bbsclan_clannotice_disable":
                bool on=f[0].EndsWith("enable");Mark(p,on?"Clan Notice Enable":"Clan Notice Disable",command);
                if(p.getClan() is {} mine&&p.isClanLeader()){Notice(mine).On=on;Keep();}
                return NoticePage(p);
            default:return Trouble(p,"Command "+command+" need development.");
        }
    }
    static bool TooSmall(Player p){p.sendPacket(M.THERE_ARE_NO_COMMUNITIES_IN_MY_CLAN_CLAN_COMMUNITIES_ARE_ALLOWED_FOR_CLANS_WITH_SKILL_LEVELS_OF_2_AND_HIGHER);return ClanList(p,1);}
    static string Heading(int clan)=>$"<td width=600 align=left><a action=\"bypass _bbshome\">HOME</a>&nbsp;&gt;<a action=\"bypass _bbsclan_clanlist\">CLAN COMMUNITY</a>&nbsp;&gt;<a action=\"bypass _bbsclan_clanhome;{clan}\">&amp;$802;</a></td>";
    static bool NoticePage(Player p)
    {
        if(p.getClan() is not {} clan)return ClanList(p,1);
        if(clan.Level<2)return TooSmall(p);
        var note=Notice(clan);string top=$"<html><body><br><br><table border=0 width=610><tr><td width=10></td>{Heading(clan.Id)}</tr></table>";
        if(!p.isClanLeader())
            return Send(p,top+"<img src=\"L2UI.squareblank\" width=\"1\" height=\"10\"><center><table border=0 cellspacing=0 cellpadding=0><tr><td>You are not your clan's leader, and therefore cannot change the clan notice</td></tr></table>"
                +(note.On?$"<table border=0 cellspacing=0 cellpadding=0><tr><td>The current clan notice:</td></tr><tr><td fixwidth=5></td><td FIXWIDTH=600 align=left>{Clean(note.Text)}</td><td fixqqwidth=5></td></tr></table>":"")+"</center></body></html>");
        string change=note.On?"on&nbsp;&nbsp;&nbsp;/&nbsp;&nbsp;&nbsp;<a action=\"bypass _bbsclan_clannotice_disable\">off</a>":"<a action=\"bypass _bbsclan_clannotice_enable\">on</a>&nbsp;&nbsp;&nbsp;/&nbsp;&nbsp;&nbsp;off";
        return Form(p,top+"<br><br><center><table width=610 border=0 cellspacing=0 cellpadding=0><tr><td fixwidth=610><font color=\"AAAAAA\">The Clan Notice function allows the clan leader to send messages through a pop-up window to clan members at login.</font></td></tr><tr><td height=20></td></tr>"
            +$"<tr><td fixwidth=610>Clan Notice Function:&nbsp;&nbsp;&nbsp;{change}</td></tr></table><img src=\"L2UI.Squaregray\" width=\"610\" height=\"1\"><br><br><table width=610 border=0 cellspacing=2 cellpadding=0><tr><td>Edit Notice: </td></tr><tr><td height=5></td></tr><tr><td><MultiEdit var=\"Content\" width=610 height=100></td></tr></table><br>"
            +$"<table width=610 border=0 cellspacing=0 cellpadding=0><tr><td height=5></td></tr><tr><td align=center FIXWIDTH=65>{Button("&$140;","Write Notice Set _ Content Content Content")}</td><td align=center FIXWIDTH=45></td><td align=center FIXWIDTH=500></td></tr></table></center></body></html>",note.Text.Replace("<br>","\r\n"));
    }
    static string Button(string text,string action)=>$"<button value=\"{text}\" action=\"{action}\" back=\"L2UI_CT1.Button_DF_Down\" width=65 height=20 fore=\"L2UI_CT1.Button_DF\">";
    /// <summary>Arrows and page numbers.</summary>
    static string Pager(int at,int pages,string link)
    {
        string Arrow(string name,int to)=>$"<td><button action=\"{(to<1||to>pages?"":"bypass "+link+to)}\" back=\"l2ui_ch3.{name}1_down\" fore=\"l2ui_ch3.{name}1\" width=16 height=16></td>";
        // Far away pages are left out: a server full of clans would not fit into the window.
        return Arrow("prev",at-1)+string.Concat(Enumerable.Range(1,pages).Where(i=>i==1||i==pages||Math.Abs(i-at)<=15).Select(i=>i==at?$"<td> {i} </td>":$"<td><a action=\"bypass {link}{i}\"> {i} </a></td>"))+Arrow("next",at+1);
    }
    static bool ClanList(Player p,int page)
    {
        var all=GameWorld.Current.Clans.All.OrderBy(c=>c.Id).ToArray();int pages=Math.Max(1,(all.Length+CLANS-1)/CLANS);page=Math.Clamp(page,1,pages);
        var html=new StringBuilder("<html><body><br><br><center><br1><br1><table border=0 cellspacing=0 cellpadding=0><tr><td FIXWIDTH=15>&nbsp;</td><td width=610 height=30 align=left><a action=\"bypass _bbshome\">HOME</a>&nbsp;&gt;<a action=\"bypass _bbsclan_clanlist\">CLAN COMMUNITY</a></td></tr></table>");
        html.Append($"<table border=0 cellspacing=0 cellpadding=0 width=610 bgcolor=434343><tr><td height=10></td></tr><tr><td fixWIDTH=5></td><td fixWIDTH=600><a action=\"bypass _bbsclan_clanhome;{p.getClanId()}\">[GO TO MY CLAN]</a>&nbsp;&nbsp;</td><td fixWIDTH=5></td></tr><tr><td height=10></td></tr></table><br>");
        html.Append("<table border=0 cellspacing=0 cellpadding=2 bgcolor=5A5A5A width=610><tr><td FIXWIDTH=5></td><td FIXWIDTH=200 align=center>CLAN NAME</td><td FIXWIDTH=200 align=center>CLAN LEADER</td><td FIXWIDTH=100 align=center>CLAN LEVEL</td><td FIXWIDTH=100 align=center>CLAN MEMBERS</td><td FIXWIDTH=5></td></tr></table><img src=\"L2UI.Squareblank\" width=\"1\" height=\"5\">");
        foreach(var c in all.Skip((page-1)*CLANS).Take(CLANS))
            html.Append($"<img src=\"L2UI.SquareBlank\" width=\"610\" height=\"3\"><table border=0 cellspacing=0 cellpadding=0 width=610><tr><td FIXWIDTH=5></td><td FIXWIDTH=200 align=center>{Link(c,"")}</td><td FIXWIDTH=200 align=center>{c.getLeaderName()}</td><td FIXWIDTH=100 align=center>{c.Level}</td><td FIXWIDTH=100 align=center>{GameWorld.Current.Clans.Members(c).Length}</td><td FIXWIDTH=5></td></tr><tr><td height=5></td></tr></table><img src=\"L2UI.SquareBlank\" width=\"610\" height=\"3\"><img src=\"L2UI.SquareGray\" width=\"610\" height=\"1\">");
        html.Append($"<img src=\"L2UI.SquareBlank\" width=\"610\" height=\"2\"><table cellpadding=0 cellspacing=2 border=0><tr>{Pager(page,pages,"_bbsclan_clanlist;")}</tr></table><table border=0 cellspacing=0 cellpadding=0><tr><td width=610><img src=\"sek.cbui141\" width=\"610\" height=\"1\"></td></tr></table>");
        html.Append($"<table border=0><tr><td><combobox width=65 var=keyword list=\"Name;Ruler\"></td><td><edit var=\"Search\" width=130 height=11 length=\"16\"></td><td>{Button("&$420;","Write 5 -1 0 Search keyword keyword")}</td></tr></table><br><br></center></body></html>");
        return Send(p,html.ToString());
    }
    static bool Home(Player p,Clan c)
    {
        if(c.Level<2)return TooSmall(p);
        string Row(string name,object value)=>$"<tr><td fixWIDTH=100 align=left>{name}</td><td fixWIDTH=195 align=left height=16>{value}</td></tr><tr><td height=7></td></tr>";
        string home="bypass _bbsclan_clanhome;"+c.Id;
        return Send(p,$"<html><body><center><br><br><br1><br1><table border=0 cellspacing=0 cellpadding=0><tr><td FIXWIDTH=15>&nbsp;</td>{Heading(c.Id)}</tr></table><table border=0 cellspacing=0 cellpadding=0 width=610 bgcolor=434343><tr><td height=10></td></tr><tr><td fixWIDTH=5></td>"
            +$"<td fixwidth=600><a action=\"{home};announce\">[CLAN ANNOUNCEMENT]</a> <a action=\"{home};cbb\">[CLAN BULLETIN BOARD]</a><a action=\"{home};cmail\">[CLAN MAIL]</a>&nbsp;&nbsp;<a action=\"bypass _bbsclan_clannotice_edit;{c.Id};cnotice\">[CLAN NOTICE]</a>&nbsp;&nbsp;</td><td fixWIDTH=5></td></tr><tr><td height=10></td></tr></table>"
            +"<table border=0 cellspacing=0 cellpadding=0 width=610><tr><td height=10></td></tr><tr><td fixWIDTH=5></td><td fixwidth=290 valign=top></td><td fixWIDTH=5></td><td fixWIDTH=5 align=center valign=top><img src=\"l2ui.squaregray\" width=2 height=128></td><td fixWIDTH=5></td><td fixwidth=295><table border=0 cellspacing=0 cellpadding=0 width=295>"
            +Row("CLAN NAME",c.Name)+Row("CLAN LEVEL",c.Level)+Row("CLAN MEMBERS",GameWorld.Current.Clans.Members(c).Length)+Row("CLAN LEADER",c.getLeaderName())+Row("ALLIANCE",c.AllianceName??"")
            +"</table></td><td fixWIDTH=5></td></tr><tr><td height=10></td></tr></table><img src=\"L2UI.squareblank\" width=\"1\" height=\"5\"><img src=\"L2UI.squaregray\" width=\"610\" height=\"1\"><br></center><br><br></body></html>");
    }

    // Memos and the boards of a clan
    static BoardRecord Board(int owner,string name)
    {
        if(All.Boards.Find(b=>b.Owner==owner&&b.Name==name) is {} known)return known;
        var made=new BoardRecord{Id=++All.LastBoard,Owner=owner,Name=name};All.Boards.Add(made);return made;
    }
    static BoardRecord Board(Clan clan,string name)=>Board(clan.Id,name);
    static BoardRecord Memo(Player p)=>Board(p.ObjectId,"");
    /// <summary>A board this character may open.</summary>
    static BoardRecord? Board(Player p,string id)=>int.TryParse(id,out int n)&&All.Boards.Find(b=>b.Id==n) is {} b&&(b.Name.Length==0?b.Owner==p.ObjectId:p.getClanId()!=0&&b.Owner==p.getClanId())?b:null;
    static BoardTopic? Topic(BoardRecord b,string id)=>int.TryParse(id,out int n)?b.Topics.Find(t=>t.Id==n):null;
    static bool MayWrite(Player p,BoardRecord b,BoardTopic? t)=>b.Name.Length==0||p.isClanLeader()||b.Name==FREE&&(t==null||t.AuthorId==p.ObjectId);
    static string Address(BoardRecord b)=>b.Name.Length==0?"_bbsmemo":"_bbstopics;read;"+b.Id;
    static string Top(BoardRecord b)=>$"<html><body><br><br><table border=0 width=610><tr><td width=10></td><td width=600 align=left><a action=\"bypass _bbshome\">HOME</a>&nbsp;>&nbsp;<a action=\"bypass {Address(b)}\">{(b.Name.Length==0?"Memo Form":b.Name)}</a></td></tr></table><img src=\"L2UI.squareblank\" width=\"1\" height=\"10\"><center>";
    static bool Topics(Player p,string command,string[] f)
    {
        Mark(p,"Memo Command",command);
        if(f.Length<3||Board(p,f[2]) is not {} b)return List(p,Memo(p),1);
        var topic=f.Length>3?Topic(b,f[3]):null;
        switch(f[0],f[1])
        {
            case ("_bbstopics","read"):return List(p,b,f.Length>3&&int.TryParse(f[3],out int page)?page:1);
            case ("_bbstopics","crea") when MayWrite(p,b,null):return Editor(p,b,null);
            case ("_bbstopics","del") when topic!=null&&MayWrite(p,b,topic):return Delete(p,b,topic);
            case ("_bbsposts","read") when topic!=null:return Show(p,b,topic);
            case ("_bbsposts","edit") when topic!=null&&MayWrite(p,b,topic):return Editor(p,b,topic);
        }
        return List(p,b,1);
    }
    static bool Delete(Player p,BoardRecord b,BoardTopic t){b.Topics.Remove(t);Keep();return List(p,b,1);}
    static bool List(Player p,BoardRecord b,int page)
    {
        int pages=Math.Max(1,(b.Topics.Count+PER_PAGE-1)/PER_PAGE);page=Math.Clamp(page,1,pages);
        return Send(p,Top(b)+"<table border=0 cellspacing=0 cellpadding=2 bgcolor=888888 width=610><tr><td FIXWIDTH=5></td><td FIXWIDTH=415 align=center>&$413;</td><td FIXWIDTH=120 align=center></td><td FIXWIDTH=70 align=center>&$418;</td></tr></table>"
            +string.Concat(b.Topics.OrderByDescending(t=>t.Id).Skip((page-1)*PER_PAGE).Take(PER_PAGE).Select(t=>$"<table border=0 cellspacing=0 cellpadding=5 WIDTH=610><tr><td FIXWIDTH=5></td><td FIXWIDTH=415><a action=\"bypass _bbsposts;read;{b.Id};{t.Id}\">{Plain(t.Title)}</a></td><td FIXWIDTH=120 align=center></td><td FIXWIDTH=70 align=center>{Stamp(t.Written,"M/d/yy, h:mm tt")}</td></tr></table><img src=\"L2UI.Squaregray\" width=\"610\" height=\"1\">"))
            +$"<br><table width=610 cellspace=0 cellpadding=0><tr><td width=50>{Button("&$422;","bypass "+Address(b))}</td><td width=510 align=center><table border=0><tr>{Pager(page,pages,$"_bbstopics;read;{b.Id};")}</tr></table></td><td align=right>{Button("&$421;","bypass _bbstopics;crea;"+b.Id)}</td></tr><tr><td><img src=\"l2ui.mini_logo\" width=5 height=10></td></tr>"
            +$"<tr><td></td><td align=center><table border=0><tr><td></td><td><edit var=\"Search\" width=130 height=11></td><td>{Button("&$420;","Write 5 -2 0 Search _ _")}</td></tr></table></td></tr></table><br><br><br></center></body></html>");
    }
    static bool Show(Player p,BoardRecord b,BoardTopic t)=>Send(p,Top(b)
        +$"<table border=0 cellspacing=0 cellpadding=0 bgcolor=333333><tr><td height=10></td></tr><tr><td fixWIDTH=55 align=right valign=top>&$413; : &nbsp;</td><td fixWIDTH=380 valign=top>{Plain(t.Title)}</td><td fixwidth=5></td><td fixwidth=50></td><td fixWIDTH=120></td></tr><tr><td height=10></td></tr>"
        +$"<tr><td align=right><font color=\"AAAAAA\">&$417; : &nbsp;</font></td><td><font color=\"AAAAAA\">{t.Author}</font></td><td></td><td><font color=\"AAAAAA\">&$418; : </font></td><td><font color=\"AAAAAA\">{Stamp(t.Written,"dddd, MMMM d, yyyy")}</font></td></tr><tr><td height=10></td></tr></table><br>"
        +$"<table border=0 cellspacing=0 cellpadding=0><tr><td fixwidth=5></td><td FIXWIDTH=600 align=left>{Plain(t.Text).Replace("\r\n","<br1>").Replace("\n","<br1>")}</td><td fixqqwidth=5></td></tr></table><br><img src=\"L2UI.squareblank\" width=\"1\" height=\"5\"><img src=\"L2UI.squaregray\" width=\"610\" height=\"1\"><img src=\"L2UI.squareblank\" width=\"1\" height=\"5\">"
        +$"<table border=0 cellspacing=0 cellpadding=0 FIXWIDTH=610><tr><td width=50>{Button("&$422;","bypass "+Address(b))}</td><td width=560 align=right><table border=0 cellspacing=0><tr><td FIXWIDTH=300></td><td>{Button("&$424;",$"bypass _bbsposts;edit;{b.Id};{t.Id};0")}</td>&nbsp;<td>{Button("&$425;",$"bypass _bbstopics;del;{b.Id};{t.Id}")}</td>&nbsp;<td>{Button("&$421;",$"bypass _bbstopics;crea;{b.Id}")}</td>&nbsp;</tr></table></td></tr></table><br><br><br></center></body></html>");
    static bool Editor(Player p,BoardRecord b,BoardTopic? t)
    {
        const string logo="<td><img src=\"l2ui.mini_logo\" width=5 height=1></td>",gap="<tr><td><img src=\"l2ui.mini_logo\" width=5 height=10></td></tr>",table="<table fixwidth=610 border=0 cellspacing=0 cellpadding=0>";
        string html=Top(b)+"<table border=0 cellspacing=0 cellpadding=0><tr><td width=610><img src=\"sek.cbui355\" width=\"610\" height=\"1\"><br1><img src=\"sek.cbui355\" width=\"610\" height=\"1\"></td></tr></table>"
            +$"{table}<tr><td><img src=\"l2ui.mini_logo\" width=5 height=20></td></tr><tr>{logo}<td align=center FIXWIDTH=60 height=29>&$413;</td><td FIXWIDTH=540>{(t==null?"<edit var=\"Title\" width=540 height=13>":Plain(t.Title))}</td>{logo}</tr></table>"
            +$"{table}{gap}<tr>{logo}<td align=center FIXWIDTH=60 height=29 valign=top>&$427;</td><td align=center FIXWIDTH=540><MultiEdit var=\"Content\" width=535 height=313></td>{logo}</tr>{gap}</table>"
            +$"{table}{gap}<tr>{logo}<td align=center FIXWIDTH=60 height=29>&nbsp;</td><td align=center FIXWIDTH=70>{Button("&$140;",t==null?$"Write Topic crea {b.Id} Title Content Title":$"Write Post {b.Id};{t.Id};0 _ Content Content Content")}</td><td align=center FIXWIDTH=70>{Button("&$141;","bypass "+Address(b))}</td><td align=center FIXWIDTH=400>&nbsp;</td>{logo}</tr></table></center></body></html>";
        return t==null?Form(p,html):Form(p,html,t.Text,t.Title,Stamp(t.Written,"M/d/yy, h:mm tt"));
    }

    // The board of servers that sell comfort
    static string Framed(Player p,string page)=>page.Contains("..")?"":Read(p,"Custom/"+page+".html").Replace("%navigation%",Read(p,"Custom/navigation.html"));
    static bool Shown(Player p,string page)=>Framed(p,page) is {Length:>0} html&&Send(p,html);
    internal const int SHOP=423;
    static bool Offers(string verb)=>verb switch
    {
        "_bbsmultisell" or "_bbsexcmultisell" or "_bbssell"=>CommunityBoardConfig.COMMUNITYBOARD_ENABLE_MULTISELLS,"_bbsteleport"=>CommunityBoardConfig.COMMUNITYBOARD_ENABLE_TELEPORTS,"_bbsbuff"=>CommunityBoardConfig.COMMUNITYBOARD_ENABLE_BUFFS,
        "_bbsheal"=>CommunityBoardConfig.COMMUNITYBOARD_ENABLE_HEAL,"_bbsdelevel"=>CommunityBoardConfig.COMMUNITYBOARD_ENABLE_DELEVEL,"_bbspremium"=>PremiumSystemConfig.PREMIUM_SYSTEM_ENABLED&&CommunityBoardConfig.COMMUNITY_PREMIUM_SYSTEM_ENABLED,_=>false
    };
    /// <summary>Why the board stays shut for somebody, or null.</summary>
    static string? Shut(Player p)=>CommunityBoardConfig.COMMUNITYBOARD_KARMA_DISABLED&&p.getKarma()>0?"Players with Karma cannot use the Community Board."
        :CommunityBoardConfig.COMMUNITYBOARD_PEACE_ONLY&&!p.isInsideZone(ZoneId.PEACE)?"Community Board cannot be used out of peace zone.":null;
    static bool Busy(Player p)=>p.InOlympiad||p.Watching!=null||p.InstanceId!=0||Penalties.Jailed(p)||p.isDead()
        ||CommunityBoardConfig.COMMUNITYBOARD_COMBAT_DISABLED&&(p.isCastingNow()||p.isInCombat()||p.isInDuel()||p.isInsideZone(ZoneId.SIEGE)||p.isInsideZone(ZoneId.PVP)||p.Flagged||p.isAlikeDead()||p.isOnEvent()||p.Stall!=null);
    /// <summary>Whether the shop of the board serves somebody right now.</summary>
    internal static bool Sells(Player p)=>Custom&&Offers("_bbssell")&&!Busy(p)&&Shut(p)==null;
    static bool Pay(Player p,long price,int coin)
    {
        if(price<=0)return true;
        if(p.P.Bag.GetValueOrDefault(coin)>=price&&p.destroyItemByItemId(ItemProcessType.FEE,coin,price,p,true))return true;
        p.sendMessage("Not enough currency!");return false;
    }
    static bool Pay(Player p,long price)=>Pay(p,price,CommunityBoardConfig.COMMUNITYBOARD_CURRENCY);
    static Creature[] Cared(Player p)=>p.Beast is {} beast?[p,beast]:[p];
    static bool Extra(Player p,string command,string[] f)
    {
        if(command.StartsWith("_bbs_"))return Finds(p,command.Split(' '));
        if(!Offers(f[0]))return false;
        if(Busy(p)){p.sendMessage("You can't use the Community Board right now.");return false;}
        if(Shut(p) is {} why){p.sendMessage(why);return false;}
        if(f[0]=="_bbsdelevel")
        {
            int level=p.getLevel();
            if(level<=1){p.sendMessage("You are at minimum level!");return false;}
            if(!Pay(p,CommunityBoardConfig.COMMUNITYBOARD_DELEVEL_PRICE))return false;
            p.Forfeit(p.getExp()-Realm.Data.ExpForLevel(level-1));p.setCurrentHp(p.getMaxHp());p.setCurrentMp(p.getMaxMp());p.setCurrentCp(p.getMaxCp());p.broadcastUserInfo();return Shown(p,"delevel/complete");
        }
        if(f.Length<2)return false;
        switch(f[0])
        {
            case "_bbsmultisell" or "_bbsexcmultisell":
                var shop=f[1].Split(',');
                if(shop.Length!=2||!int.TryParse(shop[0],out int list)||!Shown(p,shop[1]))return false;
                ThreadPool.schedule(()=>{if(p.isOnline())MultisellData.getInstance().separateAndSend(list,p,null,f[0]=="_bbsexcmultisell");},100);return true;
            case "_bbssell":
                if(!Shown(p,f[1]))return false;
                ThreadPool.schedule(()=>{if(p.isOnline()&&Sells(p))BuyList.Show(null,p,SHOP);},100);return true;
            case "_bbsteleport":
                if(!CommunityBoardConfig.COMMUNITY_AVAILABLE_TELEPORTS.TryGetValue(f[1],out var to)||p.isMovementDisabled()||!Pay(p,CommunityBoardConfig.COMMUNITYBOARD_TELEPORT_PRICE))return false;
                Close(p);p.P.InSevenSignsDungeon=false;p.setInstanceId(0);p.teleToLocation(to.getX(),to.getY(),to.getZ(),0,0);return true;
            case "_bbsbuff":
                // Only blessings the page offers at that level: the client could ask for any.
                string page=Framed(p,f[^1]);
                var skills=f[1..^1].Where(one=>page.Contains("_bbsbuff;"+one+";")||page.Contains(";"+one+";")).Select(one=>one.Split(',')).Where(one=>one.Length==2&&int.TryParse(one[0],out int id)&&int.TryParse(one[1],out _)&&CommunityBoardConfig.COMMUNITY_AVAILABLE_BUFFS.Contains(id))
                    .Select(one=>SkillData.getInstance().getSkill(int.Parse(one[0]),int.Parse(one[1]))).OfType<Skill>().ToArray();
                if(skills.Length>0&&Pay(p,(long)CommunityBoardConfig.COMMUNITYBOARD_BUFF_PRICE*skills.Length))
                    foreach(var skill in skills)foreach(var on in Cared(p))
                    {
                        skill.applyEffects(p,on);
                        if(CommunityBoardConfig.COMMUNITYBOARD_CAST_ANIMATIONS)p.sendPacket(new MagicSkillUse(p,on,skill.getId(),skill.getLevel(),skill.getHitTime(),skill.getReuseDelay()));
                    }
                return page.Length>0&&Send(p,page);
            case "_bbsheal":
                if(Pay(p,CommunityBoardConfig.COMMUNITYBOARD_HEAL_PRICE))
                {
                    foreach(var on in Cared(p)){on.setCurrentHp(on.getMaxHp());on.setCurrentMp(on.getMaxMp());}
                    p.setCurrentCp(p.getMaxCp());p.sendMessage("You used heal!");
                }
                return Shown(p,f[1]);
            case "_bbspremium":
                if(!int.TryParse(f[1],out int days)||days is <1 or >30){p.sendMessage("Not enough currency!");return false;}
                if(!Pay(p,(long)CommunityBoardConfig.COMMUNITY_PREMIUM_PRICE_PER_DAY*days,CommunityBoardConfig.COMMUNITY_PREMIUM_COIN_ID))return false;
                Premium.Add(Premium.Key(p),days);p.sendMessage("You will now have premium status until "+Stamp(Premium.Until(Premium.Key(p)),"dd.MM.yyyy HH:mm")+".");return Shown(p,"premium/thankyou");
        }
        return false;
    }
    sealed record Find(Species Npc,Loot Loot,double Chance);
    static readonly Lazy<Dictionary<int,Find[]>> finds=new(()=>Zone.Types.Values.SelectMany(n=>n.Drops.SelectMany(g=>g.Options.Select(o=>new Find(n,o,o.Probability*g.Chance/100)))).Where(f=>f.Loot.Id!=57)
        .GroupBy(f=>f.Loot.Id).ToDictionary(g=>g.Key,g=>g.OrderBy(f=>f.Npc.Level).ToArray()));
    static bool Finds(Player p,string[] f)
    {
        const int ROWS=14;
        switch(f[0])
        {
            case "_bbs_search_item":
                string name=string.Join(' ',f.Skip(1));
                var items=ItemData.All.Where(i=>finds.Value.ContainsKey(i.Id)&&i.getName().Contains(name,StringComparison.OrdinalIgnoreCase)).Take(ROWS).Select(i=>$"<td width=30><button value=\" \" action=\"bypass _bbs_search_drop {i.Id} 1\" width=30 height=30 back=\"\" fore=\"\"></td><td width=200>&#{i.Id};</td>").ToArray();
                string table=items.Length==0?"<tr><td width=100 align=CENTER>No Match</td></tr>":string.Concat(items.Chunk(2).Select(r=>"<tr>"+string.Concat(r)+"</tr>"))+string.Concat(Enumerable.Repeat("<tr><td height=36></td></tr>",7-(items.Length+1)/2));
                return Send(p,Framed(p,"dropsearch/main").Replace("%searchResult%",table).Replace("%pages%",""));
            case "_bbs_search_drop":
                if(f.Length<3||!int.TryParse(f[1],out int id)||!int.TryParse(f[2],out int page)||!finds.Value.TryGetValue(id,out var all))return false;
                int pages=(all.Length+ROWS-1)/ROWS;page=Math.Clamp(page,1,pages);
                return Send(p,Framed(p,"dropsearch/main").Replace("%searchResult%",string.Concat(all.Skip((page-1)*ROWS).Take(ROWS).Select(x=>
                    $"<tr><td width=30>{x.Npc.Level}</td><td width=170><a action=\"bypass _bbs_npc_trace {x.Npc.Id}\">&@{x.Npc.Id};</a></td><td width=80 align=CENTER>{x.Loot.Min}-{x.Loot.Max}</td><td width=50 align=CENTER>{x.Chance.ToString("0.00##",CultureInfo.InvariantCulture)}%</td><td width=50 align=CENTER>Drop</td></tr>")))
                    .Replace("%pages%","<tr>"+string.Concat(Enumerable.Range(1,pages).Select(i=>$"<td><a action=\"bypass _bbs_search_drop {id} {i}\">{i}</a></td>"))+"</tr>"));
            case "_bbs_npc_trace":
                if(f.Length<2||!int.TryParse(f[1],out int npc))return false;
                if(Zone.FindSpawn(npc) is not {} spot){p.sendMessage("Cannot find any spawn. Maybe dropped by a boss or instance monster.");return false;}
                ItemUses.Map(p,-1);p.Post(Packets.RadarControl(2,2,spot.X,spot.Y,spot.Z));p.Post(Packets.RadarControl(0,1,spot.X,spot.Y,spot.Z));return true;
        }
        return false;
    }
}
