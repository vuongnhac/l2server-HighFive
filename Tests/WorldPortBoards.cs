using System.Text;
using HighFiveWorld;
using M=SystemMessageId;

internal static partial class WorldPortChecks
{
    /// <summary>Follows a link of the community board and returns what its window shows.</summary>
    static string Board(Seat s,string link){s.Packets.Clear();s.Send(ClientPackets.REQUEST_BYPASS_TO_SERVER,link);return Shown(s);}
    static string Shown(Seat s)
    {
        s.Turn();var parts=s.Packets.Where(p=>p[0]==(byte)ServerPackets.SHOW_BOARD).Select(p=>Encoding.Unicode.GetString(p,2,p.Length-2).Split('\0')[8]).ToArray();
        return string.Concat(parts.Select(x=>x.Length>4&&x[3..].StartsWith('\b')?x[4..]:x.Length>5&&x[4]=='\b'?x[5..]:x));
    }
    static bool Writes(Seat s,params string[] form)=>Obeyed(s,ClientPackets.REQUEST_BBS_WRITE,[..form.Cast<object>()]);
    /// <summary>Whether a request was carried out instead of being refused.</summary>
    static bool Obeyed(Seat s,ClientPackets op,params object[] body){s.Packets.Clear();return s.Send(op,body)&&!s.Got(ServerPackets.ACTION_FAIL);}
    static void Pages()
    {
        Add("Boards","the window opens on the home page, walks through the regions and remembers bookmarks",()=>
        {
            var save=new WorldSave();var t=new TestWorld(_=>false,save);var a=new Seat(t,"Reader",40,Giran);Pass(t,1000,a);
            Check(a.Send(ClientPackets.REQUEST_SHOW_BOARD,0),"alt+b");string home=Shown(a);Check(home.Contains("<html")&&!home.Contains("%fav_count%")&&!home.Contains("%clan_count%"),"home");
            Check(Board(a,"bbs_add_fav").Contains("_bbsdelfav_"),"kept");Same(1,save.Boards.Bookmarks[a.World.ObjectId].Count,"one bookmark");
            Check(Board(a,"_bbsloc").Contains("_bbsloc;8"),"nine castles");string aden=Board(a,"_bbsloc;4");Check(aden.Contains(CastleManager.getInstance().getCastleById(5)!.getName())&&aden.Contains("NPC")&&!aden.Contains('%'+"lord"),"aden");
            Check(!Obeyed(a,ClientPackets.REQUEST_BYPASS_TO_SERVER,"_bbsloc;-1")&&!Obeyed(a,ClientPackets.REQUEST_BYPASS_TO_SERVER,"_bbsloc;99"),"no such region");
            Board(a,"_bbsloc;4");string list=Board(a,"bbs_add_fav");Check(list.Contains("_bbsloc;4"),"bookmark leads back");int id=save.Boards.Bookmarks[a.World.ObjectId][0].Id;Board(a,"_bbsdelfav_"+id);Same(1,save.Boards.Bookmarks[a.World.ObjectId].Count,"removed");
            Check(!Obeyed(a,ClientPackets.REQUEST_BYPASS_TO_SERVER,"_bbstop;../admin/main.html")&&!Obeyed(a,ClientPackets.REQUEST_BYPASS_TO_SERVER,"_bbsteleport;Giran"),"nothing from elsewhere, shop board is off");
            foreach(string page in new[]{"_bbslink","_maillist_0_1_0_","_friendlist_0_","_friendblocklist_0_"})Check(Board(a,page).Length>0,page);
        });
        Add("Boards","memos are private, limited and survive a restart",()=>
        {
            var save=new WorldSave();var t=new TestWorld(_=>false,save);var a=new Seat(t,"Writer",40,Giran);var b=new Seat(t,"Nosy",40,Giran);Pass(t,1000,a,b);
            Board(a,"_bbsmemo");int id=save.Boards.Boards.Single().Id;Check(Board(a,"_bbstopics;crea;"+id).Contains("Write Topic crea "+id),"form");
            Check(Writes(a,"Topic","crea",id.ToString(),"Shopping","buy <b>milk</b>","Shopping"),"written");Check(Board(a,$"_bbsposts;read;{id};1").Contains("buy milk"),"read, tags gone");
            Check(!Writes(b,"Topic","crea",id.ToString(),"x","x","x")&&!Writes(b,"Post",$"{id};1;0","_","x","x","x")&&!Writes(b,"Topic","del",id.ToString(),"1","1","1"),"not by others");Check(!Board(b,$"_bbsposts;read;{id};1").Contains("milk"),"nor read");
            Check(Writes(a,"Post",$"{id};1;0","_","bread","bread","bread")&&Shown(a).Contains("bread"),"changed");Check(Writes(a,"Topic","crea",id.ToString(),"t","<a action=\"bypass -h x\">y</a>","t"),"a link");Same("",save.Boards.Boards[0].Topics[1].Text,"is refused");
            for(int i=0;i<98;i++)Writes(a,"Topic","crea",id.ToString(),"t","t","t"+i);Same(100,save.Boards.Boards[0].Topics.Count,"a hundred");Check(!Writes(a,"Topic","crea",id.ToString(),"t","t","t")&&Said(a,M.THE_MEMO_BOX_IS_FULL_THERE_IS_A_100_MEMO_LIMIT),"full");
            Board(a,$"_bbstopics;del;{id};1");Same(99,save.Boards.Boards[0].Topics.Count,"torn out");
            var again=System.Text.Json.JsonSerializer.Deserialize<WorldSave>(System.Text.Json.JsonSerializer.Serialize(save))!;Same(99,again.Boards.Boards[0].Topics.Count,"saved");Same(save.Boards.LastBoard,again.Boards.LastBoard,"numbers go on");
        });
        Add("Boards","clans have a home, announcements of the leader, a free board and a notice at login",()=>
        {
            var save=new WorldSave();var t=new TestWorld(_=>false,save);var (chief,clan)=House(t,"Chief","Lions");var m=new Seat(t,"Member",40,Giran);var o=new Seat(t,"Other",40,Giran);Pass(t,1000,chief,m,o);Enroll(t,chief,m);Check(m.World.getClan()==clan,"joined");
            Check(Board(o,"_bbsclan").Contains("Lions"),"list");Check(Board(o,"_bbsclan_clanhome;"+clan.Id).Contains("CLAN LEADER"),"home");
            Board(chief,$"_bbsclan_clanhome;{clan.Id};announce");Board(m,$"_bbsclan_clanhome;{clan.Id};cbb");var news=save.Boards.Boards.Single(x=>x.Name=="Announcement");var free=save.Boards.Boards.Single(x=>x.Name=="Free Board");
            Check(Writes(chief,"Topic","crea",news.Id.ToString(),"War","tonight","War")&&!Writes(m,"Topic","crea",news.Id.ToString(),"No","no","No"),"announcements");Check(Writes(m,"Topic","crea",free.Id.ToString(),"Hi","hi","Hi")&&Writes(chief,"Topic","del",free.Id.ToString(),"1","1","1"),"free board, tidied by the leader");
            Check(Board(m,$"_bbsposts;read;{news.Id};1").Contains("tonight")&&!Board(o,$"_bbsposts;read;{news.Id};1").Contains("tonight"),"for members");
            Check(!Writes(m,"Notice","Set","_","mine","mine","mine")&&Writes(chief,"Notice","Set","_","Siege at eight","x","x")&&Said(chief,M.YOUR_CLAN_NOTICE_HAS_BEEN_SAVED),"notice");Board(m,"_bbsclan_clannotice_enable");Check(!save.Boards.Notices[clan.Id].On,"leader only");Board(chief,"_bbsclan_clannotice_enable");Check(save.Boards.Notices[clan.Id].On,"on");
            var known=m.Hero;m.Quit();var back=new Seat(t,"Member",40,Giran,0,known);back.Turn();Check(back.Page().Contains("Siege at eight"),"shown at login");
        });
        Add("Boards","the shop board teleports, blesses, heals and finds drops only when it is switched on",()=>
        {
            var t=new TestWorld(_=>false);var a=new Seat(t,"Rich",60,Giran);Pass(t,1000,a);Boards.Custom=true;
            try
            {
                Check(Board(a,"_bbshome").Length>100,"home");a.World.setCurrentHp(1);Board(a,"_bbsheal;home");Same(a.World.getMaxHp(),(int)a.World.getCurrentHp(),"healed");
                Board(a,"_bbsbuff;1204,2;1040,3;buffer/main");Check(a.World.isAffectedBySkill(1040)&&!a.World.isAffectedBySkill(1204),"only what is on the list");
                Check(Board(a,"_bbs_search_item Bone").Contains("_bbs_search_drop"),"items");Check(Board(a,"_bbs_search_drop 1864 1").Contains("%"),"droppers");
                a.World.doDie(null);Check(!Obeyed(a,ClientPackets.REQUEST_BYPASS_TO_SERVER,"_bbsteleport;Aden"),"not when dead");a.World.doRevive();Pass(t,2_000,a);Check(Obeyed(a,ClientPackets.REQUEST_BYPASS_TO_SERVER,"_bbsteleport;Aden"),"away");Pass(t,1000,a);Check(Near(a.World,147450,27064,200),"aden");
            }
            finally{Boards.Custom=false;}
        });
        Add("Boards","random links and forms neither break the board nor touch the notes of others",()=>
        {
            var save=new WorldSave();var t=new TestWorld(_=>false,save);var (a,clan)=House(t,"Chief","Lions");var b=new Seat(t,"Storm",40,Giran);Pass(t,1000,a,b);Board(a,"_bbsmemo");int id=save.Boards.Boards[0].Id;Writes(a,"Topic","crea",id.ToString(),"x","keep","x");
            var rnd=new Random(7);string[] heads=["_bbshome","_bbstop","_bbsgetfav","bbs_add_fav","_bbsdelfav_","_bbsloc","_bbsclan","_bbsclan_clanhome","_bbsclan_clanlist","_bbsclan_clannotice_edit","_bbsclan_clannotice_enable","_bbsmemo","_bbstopics","_bbsposts"],bits=["","read","crea","del","edit","-1","0","1","2","3","99999999999","announce","cbb","a\bb",";",id.ToString(),clan.Id.ToString()];
            string Bit()=>bits[rnd.Next(bits.Length)];
            for(int i=0;i<1500;i++)
            {
                if(i%3==0)Writes(b,new[]{"Topic","Post","Notice","Region","?"}[rnd.Next(5)],Bit(),Bit()+(i%2==0?";1;0":""),Bit(),Bit(),Bit());
                else b.Send(ClientPackets.REQUEST_BYPASS_TO_SERVER,string.Join(';',Enumerable.Range(0,rnd.Next(5)).Select(_=>Bit()).Prepend(heads[rnd.Next(heads.Length)])));
                if(i%100==0)b.Packets.Clear();
            }
            var mine=save.Boards.Boards.Single(x=>x.Id==id);Same("keep",mine.Topics.Single().Text,"untouched");
        });
    }
}
