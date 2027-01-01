using HighFiveQuests;
using HighFiveWorld;
using M=SystemMessageId;
using Npc=HighFiveWorld.Npc;
using Location=HighFiveWorld.Location;

/// <summary>Features servers add on their own: two sides, blessings for money, looks, rebirth, captcha and the large community board.</summary>
internal static partial class WorldPortChecks
{
    static bool Hears(Seat s,string text)=>Heard(s).Contains(text);
    static bool Asks(Seat s,string link)=>Obeyed(s,ClientPackets.REQUEST_BYPASS_TO_SERVER,link);
    static void Features()
    {
        Add("Factions","nobody notices them as shipped",()=>
        {
            var t=TestWorld.With(typeof(FactionSystem));var all=Two(t);t.W.Activate();Check(t.Npcs(500).Count()==0,"no manager");all[0].World.P.Faction=1;all[1].World.P.Faction=2;
            all[0].Walk(Steppe);all[1].Walk(Steppe);Pass(t,500,all);t.W.Activate();Check(!all[0].World.isAutoAttackable(all[1].World),"peace");all[1].Packets.Clear();all[0].Send(ClientPackets.SAY2,"hello there",0);all[1].Turn();Check(Heard(all[1],"hello there"),"plain words");
        });
        Add("Factions","two sides: chosen at the manager, at war outside, each in its own language",()=>Tuned(typeof(FactionSystemConfig),"Custom/FactionSystem.ini",()=>
        {
            var t=TestWorld.With(typeof(FactionSystem));var all=Two(t);var c=new Seat(t,"Cleo",80,Giran);Pass(t,500,c);var (a,b)=(all[0],all[1]);t.W.Activate();var script=t.Script<FactionSystem>();var jurek=t.Npcs(500).Single();
            string page=script.onFirstTalk(jurek,a.World)!;Check(page.Contains("Anna")&&page.Contains("\"I choose Good!\"")&&!page.Contains('%'),page);
            Check(!SocialAction(a),"neutrals cannot escape");
            script.onEvent("selectGoodFaction",jurek,a.World);Same(1,a.World.P.Faction,"good");Same("Good",a.World.P.Title,"title");Same(0x00FF00,a.World.P.NameColor,"green");Pass(t,500,all);Check(Near(a.World,45306,48878,300),"at the base");
            t.W.Activate();Check(script.onEvent("selectGoodFaction",jurek,c.World)!.Contains("more Good than Evil"),"crowded");Same(0,c.World.P.Faction,"not taken");
            script.onEvent("selectEvilFaction",jurek,b.World);Same(2,b.World.P.Faction,"evil");Pass(t,500,all);
            a.Walk(Steppe);b.Walk(Steppe);c.Walk(Steppe);Pass(t,1000,a,b,c);t.W.Activate();Check(a.World.isAutoAttackable(b.World)&&b.World.isAutoAttackable(a.World)&&!a.World.isAutoAttackable(c.World),"enemies, and a neutral");
            b.Packets.Clear();c.Packets.Clear();a.Send(ClientPackets.SAY2,"attack now",0);b.Turn();c.Turn();Check(!Hears(b,"attack now")&&b.Got(ServerPackets.SAY2)&&Hears(c,"attack now"),"gibberish for the enemy");
            b.Packets.Clear();c.Packets.Clear();a.Send(ClientPackets.SAY2,"sell sword",1);b.Turn();c.Turn();Check(!b.Got(ServerPackets.SAY2)&&!c.Got(ServerPackets.SAY2),"shouts stay on one side");
            a.Packets.Clear();a.Send(ClientPackets.SAY2,"psst",2,"Bert");Check(Hears(a,"opposing faction"),"no whispers");
            t.W.Activate();b.World.doDie(a.World);Same((0,0),(a.World.getKarma(),a.World.getPkKills()),"no murder");Check(!a.World.Flagged,"not purple");
            var home=MapRegionData.getInstance().getTeleToLocation(b.World,TeleportWhereType.TOWN);Same(-44037,home.getX(),"back to the base");
            c.World.P.Faction=1;t.W.Activate();c.World.doDie(a.World);Check(a.World.getKarma()>0&&a.World.getPkKills()==1,"murder among friends");
            var guard=Put(t,502,Steppe,200);guard.T.Clans.ToString();Check(Factions.Hunts(guard,a.World)||Factions.Hunts(guard,b.World),"guards take sides");
        },("EnableFactionSystem","True"),("BalancePlayerExceedLimit","1")));
        Add("SellBuffs","a seated healer sells blessings for adena and mana, and cheats get nothing",()=>Tuned(typeof(SellBuffsConfig),"Custom/SellBuffs.ini",()=>
        {
            var t=TestWorld.With();var all=Two(t,80,0,Market);var (a,b)=(all[0],all[1]);t.W.Activate();a.World.addSkill(SkillData.getInstance().getSkill(1040,3)!,true);a.World.addSkill(SkillData.getInstance().getSkill(1204,2)!,true);a.World.addSkill(SkillData.getInstance().getSkill(56,1)!,true);
            Speak(a,".sellbuff");Check(Shown(a).Contains("sellbuffstart"),"menu");Check(Board(a,"sellbuffadd").Contains("sellbuffaddskill 1040"),"choice");
            Check(!Asks(a,"sellbuffstart cheap"),"an empty list");Check(!Asks(a,"sellbuffaddskill 1040 5"),"too cheap");Check(!Asks(a,"sellbuffaddskill 1040 999999999999"),"too dear");Check(!Asks(a,"sellbuffaddskill 56 200000"),"not a blessing");
            Check(Asks(a,"sellbuffaddskill 1040 200000"),"added");Check(!Asks(a,"sellbuffchangeprice 1040 -5"),"no negative price");Check(Asks(a,"sellbuffchangeprice 1040 150000"),"cheaper");Check(Board(a,"sellbuffedit").Contains("150,000"),"edit");
            Check(!Asks(b,$"sellbuffbuyskill {a.Hero.Id} 1040 0"),"not open yet");Check(Asks(a,"sellbuffstart best buffs"),"open: "+Heard(a));Pass(t,500,all);Check(a.World.Sitting&&SellBuffs.Selling(a.World),"seated");Check(!Stores.Setup(a.World,true,false),"no other store");
            b.Packets.Clear();t.W.Activate();Check(Stores.Visit(b.World,a.World),"a click");Check(Shown(b).Contains("sellbuffbuyskill "+a.Hero.Id+" 1040"),"offer");
            double mana=a.World.getCurrentMp();Asks(b,$"sellbuffbuyskill {a.Hero.Id} 1040 0");Check(Hears(b,"Not enough items")&&!b.World.isAffectedBySkill(1040),"too poor");
            Give(b,57,500000);long before=Has(a,57);Check(Asks(b,$"sellbuffbuyskill {a.Hero.Id} 1040 0"),"bought");Check(b.World.isAffectedBySkill(1040),"blessed");Same((350000L,before+150000),(Has(b,57),Has(a,57)),"paid");Check(a.World.getCurrentMp()<mana,"mana");
            Check(!Asks(b,$"sellbuffbuyskill {a.Hero.Id} 1204 0"),"not for sale");a.World.setCurrentMp(0);Asks(b,$"sellbuffbuyskill {a.Hero.Id} 1040 0");Check(Hears(b,"has not enough mana"),"no mana");Same(350000L,Has(b,57),"not paid");
            b.Walk(Steppe);Pass(t,300,b);Check(!Asks(b,$"sellbuffbuyskill {a.Hero.Id} 1040 0"),"too far");Check(Asks(a,"sellbuffstop"),"stop");Pass(t,3000,all);Check(!a.World.Sitting&&a.World.Stall==null,"up again");
            a.Walk(Steppe);Pass(t,300,a);Asks(a,"sellbuffstart here");Check(Hears(a,"can't sell buffs here"),"only in town");
        },("SellBuffEnable","True")));
        Add("SellBuffs","a seller who left is there again after a restart",()=>Tuned(typeof(SellBuffsConfig),"Custom/SellBuffs.ini",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",80,Market);Pass(t,1000,a);t.W.Activate();a.World.addSkill(SkillData.getInstance().getSkill(1040,3)!,true);Asks(a,"sellbuffaddskill 1040 200000");Asks(a,"sellbuffstart hello");Pass(t,500,a);
            t.W.Activate();OfflineTrade.Begin(a.World);OfflineTrade.Forget(0);var row=t.W.Save.OfflineTraders.SingleOrDefault();Check(row is {Type:9,Rows.Count:1},"written down");
            a.World.Detached=false;a.World.Stall=null;a.World.Shelf.Buffs.Clear();Check(OfflineTrade.Restore(a.World),"again");Check(SellBuffs.Selling(a.World)&&a.World.Shelf.Buffs.Single()==(1040,200000L),"the same offer");
        },("SellBuffEnable","True")));
        Add("Transmog","new gear joins the collection and lends its look",()=>Tuned(typeof(TransmogConfig),"Custom/Transmog.ini",()=>
        {
            var t=TestWorld.With(typeof(Transmog));var a=new Seat(t,"Anna",80,Giran);Give(a,57,1000);var sword=Give(a,2);Pass(t,500,a);Same(0,Wardrobe.Of(a.World).Count(),"what was there before does not count");
            a.Packets.Clear();Give(a,1);Give(a,57,5);Pass(t,500,a);Same(1,Wardrobe.Of(a.World).Single(),"a short sword");Check(Hears(a,"appearance collection"),"told");
            var zumzi=Put(t,Transmog.ZUMZI,Giran);Pass(t,500,a);a.Send(ClientPackets.ACTION,zumzi.ObjectId,a.Hero.X,a.Hero.Y,a.Hero.Z,(byte)0);a.Send(ClientPackets.ACTION,zumzi.ObjectId,a.Hero.X,a.Hero.Y,a.Hero.Z,(byte)0);Pass(t,500,a);Check(a.Page().Contains("Script Transmog menu"),"Zumzi");
            Check(Board(a,"Script Transmog R_HAND").Contains("set!R_HAND!1!1"),"on the board");Asks(a,"Script Transmog set!FEET!1!1");Check(Hears(a,"No item equipped"),"bare feet");
            UseIt(a,sword);Pass(t,500,a);Asks(a,"Script Transmog set!R_HAND!1!77");Same(0,sword.Look,"not collected");Asks(a,"Script Transmog set!R_HAND!1!1");Same((1,995L),(sword.Look,Has(a,57)),"looks like the other");
            Check(WorldPackets.Worn(a.Hero).Contains(1)&&!WorldPackets.Worn(a.Hero).Contains(2),"for everyone to see");Asks(a,"Script Transmog rem!R_HAND!1");Same(0,sword.Look,"plain again");
            a.Walk(Steppe);Pass(t,300,a);Asks(a,"Script Transmog set!R_HAND!1!1");Same(0,sword.Look,"too far from Zumzi");
        },("TransmogEnabled","True"),("TransmogApplyCost","10")));
        Add("Rebirth","back to level 1, and tokens buy a lasting skill",()=>Tuned(typeof(RebirthConfig),"Custom/Rebirth.ini",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",70,Giran);Pass(t,500,a);t.W.Activate();var p=a.World;p.setPlayerClass(88);p.giveAvailableSkills(true,true,true);int skills=p.P.Learned.Count;Check(skills>10,"knows a lot");
            Asks(a,"rebirth_confirmrequest");Check(Hears(a,"minimum level"),"too young");p.P.Xp=Realm.Data.ExpForLevel(80);Asks(a,"rebirth_confirmrequest");Check(Hears(a,"You need at least"),"too poor");Asks(a,"rebirth_confirmSkill 1086");Check(Hears(a,"at least one Rebirth"),"no skill yet");
            Give(a,57,1000000);Asks(a,"rebirth_confirmrequest");Same((1,1,0L,10L),(p.P.Rebirths,p.getLevel(),Has(a,57),Has(a,1232)),"born again");Check(p.P.Learned.Count<skills,"forgot its skills");Check(a.Page().Contains("1/3"),a.Page());
            Check(Asks(a,"rebirth_selectskills")&&a.Page().Contains("rebirth_previewSkill 1086"),"choice");Asks(a,"rebirth_confirmSkill 1085");Check(p.getKnownSkill(1085)==null&&Has(a,1232)==10,"mages only");
            Asks(a,"rebirth_confirmSkill 1086");Check(p.getKnownSkill(1086)!=null&&Has(a,1232)==4,"bought");Asks(a,"rebirth_confirmSkill 1077");Check(Hears(a,"maximum number of skills"),"one skill for one rebirth");
            Asks(a,"rebirth_resetSkill 1086");Check(p.getKnownSkill(1086)==null&&Has(a,1232)==7,"half the price back");Check(!Asks(a,"rebirth_nonsense"),"nonsense");
        },("RebirthAllow","true")));
        Add("Captcha","after many kills letters must be typed, or the hunter goes to town",()=>Tuned(typeof(CaptchaConfig),"Custom/Captcha.ini",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",80,Steppe);var gm=Staff(t,"Boss");Pass(t,500,a);
            void Hunt(int n){for(int i=0;i<n;i++){var prey=Put(t,20120,a.World,60);prey.doDie(a.World);}Pass(t,100,a);}
            Hunt(3);Check(Captcha.Code(a.World)==null,"not yet");a.Packets.Clear();Hunt(1);string code=Captcha.Code(a.World)!;Same(5,code.Length,"five letters");Check(a.Got(ServerPackets.PLEDGE_CREST),"the picture");
            var art=CaptchaPicture.Draw(code);Same(128+256*64/2,art.Length,"size");Check(art[0]=='D'&&art[84]=='D'&&art[87]=='1',"DXT1");
            Pass(t,3000,a);Check(a.Page().Contains("report_continue"),"warned");Asks(a,"report_continue");Check(a.Page().Contains("Crest.crest_1_")&&a.Page().Contains("report_ $answer"),"asked");
            Asks(a,"report_ wrong");Check(Hears(a,"1 more attempt"),"once more");Asks(a,"report_ "+code.ToLowerInvariant());Check(Hears(a,"code matches"),"right");Check(!Asks(a,"report_ "+code),"over");
            Hunt(4);Check(Captcha.Code(a.World)!=null,"again");gm.Packets.Clear();for(int i=0;i<61;i++)Pass(t,1000,a);Check(Captcha.Code(a.World)==null&&Math.Abs(a.World.X-Steppe.getX())+Math.Abs(a.World.Y-Steppe.getY())>2000,"to town");gm.Turn();Check(Hears(gm,"Anna has been teleported"),"staff told");
            CaptchaConfig.PUNISHMENT=2;try{a.Walk(Steppe);Hunt(4);Asks(a,"report_ x");Asks(a,"report_ y");Check(Penalties.Jailed(a.World),"jail");}finally{CaptchaConfig.PUNISHMENT=0;}
        },("EnableCaptcha","True"),("KillCounter","3"),("KillCounterRandomization","1")));
        Add("Board","prices, switches and conditions of the large board",()=>Tuned(typeof(CommunityBoardConfig),"Custom/CommunityBoard.ini",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",40,Giran);Pass(t,500,a);var p=a.World;
            Asks(a,"_bbsteleport;Aden");Check(Hears(a,"Not enough currency"),"poor");Give(a,57,10000);Check(!Asks(a,"_bbsteleport;Nowhere"),"no such town");Same(10000L,Has(a,57),"nothing paid");
            Check(!Asks(a,"_bbsheal;buffer/main"),"no healing here");Board(a,"_bbsbuff;1040,9;1040,3;buffer/main");Check(p.getSkillLevel(1040)==0&&p.isAffectedBySkill(1040)&&Has(a,57)==9900,"one blessing, one price");
            Asks(a,"_bbsdelevel");Same((39,9900L),(p.getLevel(),Has(a,57)),"a level less");
            a.Packets.Clear();Check(Asks(a,"_bbssell;merchant/main"),"shop");Pass(t,500,a);Check(a.GotEx(ServerPackets.EX_BUY_SELL_LIST),"goods");Same(Boards.SHOP,p.Counter?.List,"the counter");t.W.Activate();Check(ItemDesk.Direct(p,Boards.SHOP)&&!ItemDesk.Direct(p,1),"this list only");
            p.setKarma(100);Asks(a,"_bbshome");Check(Hears(a,"with Karma cannot"),"no outlaws");p.setKarma(0);Check(Asks(a,"_bbshome"),"home");
            a.Walk(Steppe);Pass(t,300,a);Asks(a,"_bbshome");Check(Hears(a,"out of peace zone"),"peace only");a.Walk(Giran);Pass(t,300,a);Check(!Asks(a,"_bbspremium;3"),"nothing to buy");
            Tuned(typeof(PremiumSystemConfig),"Custom/PremiumSystem.ini",()=>{Check(Asks(a,"_bbspremium;3"),"three days");Check(Premium.Has(p)&&Has(a,57)==9870,"privileged");Check(!Asks(a,"_bbspremium;31"),"a month at most");},("EnablePremiumSystem","True"));
            Check(Asks(a,"_bbsteleport;Aden"),"away");Pass(t,1000,a);Check(Near(a.World,147450,27064,200),"Aden");Same(8870L,Has(a,57),"the fare");
        },("CustomCommunityBoard","True"),("CommunityTeleportPrice","1000"),("CommunityBuffPrice","100"),("CommunityEnableHeal","False"),("CommunityEnableDelevel","True"),("CommunityBoardPeaceOnly","True"),("CommunityPremiumSystem","True"),("CommunityPremiumPricePerDay","10")));
    }
    /// <summary>Whether /unstuck is allowed.</summary>
    static bool SocialAction(Seat s){s.Packets.Clear();bool done=s.Send(ClientPackets.BYPASS_USER_CMD,52);s.Turn();return done&&!Hears(s,"neutral");}
}
