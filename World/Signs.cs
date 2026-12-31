using HighFiveQuests;
using static Wire;
using M=SystemMessageId;
using S=HighFiveQuests.SevenSigns;
namespace HighFiveWorld;

/// <summary>Tells the world what changes with the periods of the Seven Signs, and who stands in it because of them.</summary>
internal sealed class SignsKeeper
{
    internal static SignsKeeper Own=>GameWorld.Current.Service<SignsKeeper>();
    static S Signs=>GameWorld.Current.Signs;
    internal const int VICTOR=5074,VANQUISHED=5075;
    internal void Open()
    {
        // What happened while the server was down needs no announcement: nobody is here yet.
        Watch();AutoSpawns.Own.Open();
        if(!Signs.isSealValidationPeriod())Festival.Own.Begin();
        ThreadPool.scheduleAtFixedRate(Watch,1000,1000);
    }
    /// <summary>Colours the sky while the seals are valid.</summary>
    internal static byte[] Sky(S signs){int winner=signs.isSealValidationPeriod()?signs.getCabalHighestScore():0;return Packet((int)ServerPackets.SSQ_INFO,(short)(256+winner));}
    static void Tell(M id)=>World.broadcastToAllOnlinePlayers(new SystemMessage(id));
    internal void Watch()
    {
        Signs.getCurrentPeriod();
        while(Signs.Ended.TryDequeue(out int over))Passed(over);
    }
    void Passed(int over)
    {
        var all=GameWorld.Current.Everyone.ToArray();
        switch(over)
        {
            case S.PERIOD_COMP_RECRUITING:
                Festival.Own.Begin();Tell(M.SEVEN_SIGNS_THE_COMPETITION_PERIOD_HAS_BEGUN_VISIT_A_PRIEST_OF_DAWN_OR_PRIESTESS_OF_DUSK_TO_PARTICIPATE_IN_THE_EVENT);break;
            case S.PERIOD_COMPETITION:
                Tell(M.SEVEN_SIGNS_THE_COMPETITION_PERIOD_HAS_ENDED_THE_NEXT_QUEST_EVENT_WILL_START_IN_ONE_WEEK);
                Festival.Own.End();Festival.Own.Honour();Seals();
                if(Signs.getPreviousWinner() is >0 and var winner)Tell(winner==S.CABAL_DAWN?M.SEVEN_SIGNS_THE_LORDS_OF_DAWN_HAVE_WON:M.SEVEN_SIGNS_THE_REVOLUTIONARIES_OF_DUSK_HAVE_WON);
                foreach(var c in CastleManager.getInstance().getCastles())c.setTicketBuyCount(0);
                break;
            case S.PERIOD_COMP_RESULTS:
                int strife=Signs.getSealOwner(S.SEAL_STRIFE);
                foreach(var p in all)if(Signs.getPlayerCabal(p.ObjectId) is >0 and var side)Mark(p,side==strife?VICTOR:VANQUISHED);
                Tell(M.SEVEN_SIGNS_THE_SEAL_VALIDATION_PERIOD_HAS_BEGUN);break;
            case S.PERIOD_SEAL_VALIDATION:
                Tell(M.SEVEN_SIGNS_THE_SEAL_VALIDATION_PERIOD_HAS_ENDED);
                foreach(var p in all){Mark(p,0);Festival.Discard(p);}
                break;
        }
        bool decided=Signs.isSealValidationPeriod()||Signs.isCompResultsPeriod();int ahead=Signs.getCabalHighestScore();
        foreach(var p in all)
        {
            int side=Signs.getPlayerCabal(p.ObjectId);
            if(decided?side!=ahead||side==0:side!=0||!Signs.Known(p.ObjectId))SendOut(p,decided);
        }
        var sky=Sky(Signs);foreach(var p in all)p.Post(sky);
        AutoSpawns.Own.Govern();GameWorld.Current.SaveRequested=true;
    }
    static void SendOut(Player p,bool decided)
    {
        if(p.isGM()||!p.P.InSevenSignsDungeon)return;
        p.teleToLocation(TeleportWhereType.TOWN);p.P.InSevenSignsDungeon=false;
        p.sendMessage(decided?"You have been teleported to the nearest town due to the beginning of the Seal Validation period.":"You have been teleported to the nearest town because you have not signed for any cabal.");
    }
    static void Seals()
    {
        M[] dawn=[M.SEVEN_SIGNS_THE_LORDS_OF_DAWN_HAVE_OBTAINED_THE_SEAL_OF_AVARICE,M.SEVEN_SIGNS_THE_LORDS_OF_DAWN_HAVE_OBTAINED_THE_SEAL_OF_GNOSIS,M.SEVEN_SIGNS_THE_LORDS_OF_DAWN_HAVE_OBTAINED_THE_SEAL_OF_STRIFE],
            dusk=[M.SEVEN_SIGNS_THE_REVOLUTIONARIES_OF_DUSK_HAVE_OBTAINED_THE_SEAL_OF_AVARICE,M.SEVEN_SIGNS_THE_REVOLUTIONARIES_OF_DUSK_HAVE_OBTAINED_THE_SEAL_OF_GNOSIS,M.SEVEN_SIGNS_THE_REVOLUTIONARIES_OF_DUSK_HAVE_OBTAINED_THE_SEAL_OF_STRIFE];
        for(int seal=1;seal<=3;seal++)
        {
            int owner=Signs.getSealOwner(seal);if(owner!=0)Tell((owner==S.CABAL_DAWN?dawn:dusk)[seal-1]);
        }
        // The Seal of Strife also says how much the lords may ask of their towns.
        int most=Signs.getSealOwner(S.SEAL_STRIFE) switch{S.CABAL_DUSK=>5,S.CABAL_DAWN=>25,_=>15};
        foreach(var c in CastleManager.getInstance().getCastles())c.CapTax(most);
    }
    static void Mark(Player p,int skill){if(p.P.StrifeMark==skill)return;p.P.StrifeMark=skill;p.WearSkills();p.Changed();}
    internal static void Entered(Player p)
    {
        Signs.Register(p.ObjectId,p.P);
        int side=Signs.getPlayerCabal(p.ObjectId),strife=Signs.getSealOwner(S.SEAL_STRIFE),ahead=Signs.getCabalHighestScore();
        Mark(p,Signs.isSealValidationPeriod()&&strife!=0&&side!=0?side==strife?VICTOR:VANQUISHED:0);
        p.sendPacket(Signs.getCurrentPeriod() switch
        {
            S.PERIOD_COMP_RECRUITING=>M.SEVEN_SIGNS_PREPARATIONS_HAVE_BEGUN_FOR_THE_NEXT_QUEST_EVENT,
            S.PERIOD_COMPETITION=>M.SEVEN_SIGNS_THE_QUEST_EVENT_PERIOD_HAS_BEGUN_SPEAK_WITH_A_PRIEST_OF_DAWN_OR_DUSK_PRIESTESS_IF_YOU_WISH_TO_PARTICIPATE_IN_THE_EVENT,
            S.PERIOD_COMP_RESULTS=>M.SEVEN_SIGNS_QUEST_EVENT_HAS_ENDED_RESULTS_ARE_BEING_TALLIED,
            _=>M.SEVEN_SIGNS_THIS_IS_THE_SEAL_VALIDATION_PERIOD_A_NEW_QUEST_EVENT_PERIOD_BEGINS_NEXT_MONDAY
        });
        bool decided=Signs.isSealValidationPeriod()||Signs.isCompResultsPeriod();
        if(decided?side!=ahead:side==0)SendOut(p,decided);
    }
    /// <summary>The servants of Dusk get no siege golem while the Seal of Strife belongs to Dawn (checkSummonConditions).</summary>
    internal static bool Forbids(Player p)=>Signs.isSealValidationPeriod()&&Signs.getSealOwner(S.SEAL_STRIFE)==S.CABAL_DAWN&&Signs.getPlayerCabal(p.ObjectId)==S.CABAL_DUSK;
    /// <summary>What the Seal of Strife does to the gates of the castles.</summary>
    internal static double Gates(bool magic)=>Signs.getSealOwner(S.SEAL_STRIFE) switch
    {
        S.CABAL_DAWN=>magic?FeatureConfig.ALT_SIEGE_DAWN_GATES_MDEF_MULT:FeatureConfig.ALT_SIEGE_DAWN_GATES_PDEF_MULT,
        S.CABAL_DUSK=>magic?FeatureConfig.ALT_SIEGE_DUSK_GATES_MDEF_MULT:FeatureConfig.ALT_SIEGE_DUSK_GATES_PDEF_MULT,_=>1
    };
}
/// <summary>The priests of Dawn and Dusk, the three servants of Mammon and the spirits at the dungeon gates.</summary>
internal static class Priests
{
    const string PAGES="data/html/seven_signs/";
    const int RECORD=5707,RECORD_COST=500,ANCIENT=5575,BLUE=6360,GREEN=6361,RED=6362;
    static S Signs=>GameWorld.Current.Signs;
    static readonly string[] sides=["No Cabal","dusk","dawn"],titles=["No Cabal","Revolutionaries of Dusk","Lords of Dawn"],seals=["","Avarice","Gnosis","Strife"];
    static bool Priest(Npc n)=>n.T.Kind is "DawnPriest" or "DuskPriest" or "SignsPriest";
    static string Side(Npc n)=>n.T.Kind=="DawnPriest"?"dawn":"dusk";
    static int Cabal(Npc n)=>n.T.Kind=="DawnPriest"?S.CABAL_DAWN:S.CABAL_DUSK;
    /// <summary>What a priest says first. True when it was all there is to say.</summary>
    internal static bool Greet(Player p,Npc n)
    {
        int id=n.getId();
        // Preachers and crests have nothing to say.
        if(id is >=31093 and <=31094 or >=31172 and <=31201 or >=31239 and <=31254)return true;
        if(n.T.Kind is "DawnPriest" or "DuskPriest"){n.showChatWindow(p,PAGES+Side(n)+"_priest_"+Mood(Signs.getPlayerCabal(p.ObjectId),Cabal(n))+".htm");return true;}
        return id is 31113 or 31126&&FeatureConfig.ALT_STRICT_SEVENSIGNS&&!Serves(p,id==31113?S.SEAL_AVARICE:S.SEAL_GNOSIS);
    }
    static string Mood(int side,int own)
    {
        int winner=Signs.getCabalHighestScore();bool valid=Signs.isSealValidationPeriod();
        if(side!=0&&side!=own)return valid?"3a":"3b";
        if(Signs.isCompResultsPeriod())return "5";
        if(Signs.getCurrentPeriod()==S.PERIOD_COMP_RECRUITING)return "6";
        if(!valid)return side==0?"1a":"1b";
        return winner==0?"2d":winner!=own?"2b":side==0?"4":Signs.getSealOwner(S.SEAL_GNOSIS)==winner?"2a":"2c";
    }
    static bool Serves(Player p,int seal)
    {
        int winner=Signs.getCabalHighestScore();
        if(winner==0){p.sendPacket(M.THE_SSQ_COMPETITION_PERIOD_IS_UNDERWAY);return false;}
        int side=Signs.getPlayerCabal(p.ObjectId);if(side==winner&&side==Signs.getSealOwner(seal))return true;
        p.sendPacket(winner==S.CABAL_DAWN?M.ONLY_A_LORD_OF_DAWN_MAY_USE_THIS:M.ONLY_A_REVOLUTIONARY_OF_DUSK_MAY_USE_THIS);return false;
    }
    /// <summary>The spirit at the gate of a catacomb or necropolis.</summary>
    internal static bool Gate(Player p,Npc n,string verb,string rest)
    {
        if(n.T.Kind!="DungeonGatekeeper"||!int.TryParse(rest.Split(' ')[0],out int to))return false;
        bool necro=verb=="necro",down=necro||verb=="cata";
        if(down&&!(necro?FeatureConfig.ALT_SEVENSIGNS_OPEN_NECROPOLIS:FeatureConfig.ALT_SEVENSIGNS_OPEN_CATACUMBS)&&!MayEnter(p,necro?S.SEAL_AVARICE:S.SEAL_GNOSIS)){n.showChatWindow(p,PAGES+(necro?"necro_no.htm":"cata_no.htm"));return true;}
        TeleporterData.getInstance().getHolder(n.getId(),"OTHER")?.doTeleport(p,n,to);
        if(verb!="goto")p.P.InSevenSignsDungeon=down;
        return true;
    }
    internal static bool MayEnter(Player p,int seal)
    {
        int side=Signs.getPlayerCabal(p.ObjectId),owner=Signs.getSealOwner(seal);
        return Signs.getCurrentPeriod() switch{S.PERIOD_COMP_RECRUITING=>true,S.PERIOD_COMPETITION=>side!=0,_=>side!=0&&(owner==0||side==owner)};
    }
    static long Has(Player p,int item)=>p.P.Bag.GetValueOrDefault(item);
    static bool Take(Player p,Npc n,int item,long count)
    {
        if(!p.destroyItemByItemId(ItemProcessType.FEE,item,count,n,false))return false;
        p.sendPacket(new SystemMessage(M.S2_S1_HAS_DISAPPEARED).addItemName(item).addLong(count));return true;
    }
    static bool PayAncient(Player p,Npc n,long count)
    {
        if(Has(p,ANCIENT)<count){p.sendPacket(M.YOU_DO_NOT_HAVE_ENOUGH_ADENA);return false;}
        return count==0||Take(p,n,ANCIENT,count);
    }
    internal static bool Run(Player p,Npc n,string verb,string rest)
    {
        if(!Priest(n))return false;
        var w=rest.Split(' ',StringSplitOptions.RemoveEmptyEntries);
        if(w.Length==0||!int.TryParse(w[0],out int what))return false;
        if(verb=="sevensignsdesc"){n.showChatWindow(p,PAGES+$"desc_{what}.htm");return true;}
        long Number(int at)=>w.Length>at&&long.TryParse(w[at],out long v)?v:-1;
        string side=Side(n);int cabal=(int)Math.Clamp(Number(1),0,2),mine=Signs.getPlayerCabal(p.ObjectId),tier=p.getPlayerClass().level();
        void Page(int number,string? suffix){n.showChatWindow(p,PAGES+"signs_"+number+(suffix==null?"":"_"+suffix)+".htm");}
        void File(string name)=>n.showChatWindow(p,PAGES+name+".htm");
        bool castle=p.getClan() is {} clan&&clan.getCastleId()>0;
        switch(what)
        {
            case 2:
                if(!p.getInventory().validateCapacity(1)){p.sendPacket(M.YOUR_INVENTORY_IS_FULL);break;}
                if(!p.reduceAdena(ItemProcessType.FEE,RECORD_COST,n,true))break;
                p.addItem(ItemProcessType.REWARD,RECORD,1,n,true);Page(2,side);break;
            case 33:
                if(mine!=0)Page(33,side+"_member");else if(tier==0)Page(33,side+"_firstclass");
                else if(cabal==S.CABAL_DUSK&&FeatureConfig.ALT_GAME_CASTLE_DUSK&&castle)File("signs_33_dusk_no");
                else if(cabal==S.CABAL_DAWN&&FeatureConfig.ALT_GAME_CASTLE_DAWN&&tier>=2&&!castle)File("signs_33_dawn_fee");
                else Page(33,side);
                break;
            case 34:File(tier>0&&(p.getAdena()>=FeatureConfig.SSQ_JOIN_DAWN_ADENA_FEE||Has(p,FeatureConfig.SSQ_MANORS_AGREEMENT_ID)>0)?"signs_33_dawn":"signs_33_dawn_no");break;
            case 3 or 8:Page(what,sides[cabal]);break;
            case 4:Join(p,n,cabal,(int)Math.Clamp(Number(2),0,4),mine,tier,castle);break;
            case 5:Page(5,mine==0?side+"_no":side);break;
            case 21:Hand(p,n,(int)Number(1),Number(2),mine);break;
            case 6:Offer(p,n,(int)Number(1),mine);break;
            case 7:
                long sum=Number(1);
                if(sum<1)File("blkmrkt_3");else if(Has(p,ANCIENT)<sum)File("blkmrkt_4");
                else if(PayAncient(p,n,sum)){p.addItem(ItemProcessType.BUY,Inventory.ADENA_ID,sum,n,true);File("blkmrkt_5");}
                break;
            case 9:
                if(!Signs.isSealValidationPeriod()||mine!=Signs.getCabalHighestScore())break;
                int due=Signs.Fetch(p.ObjectId);
                if(due<3)Page(9,side+"_b");else{p.addItem(ItemProcessType.REWARD,ANCIENT,due,n,true);Page(9,side+"_a");}
                break;
            case 11 when w.Length==5&&int.TryParse(w[1],out int x)&&int.TryParse(w[2],out int y)&&int.TryParse(w[3],out int z)&&Number(4)>=0:if(PayAncient(p,n,Number(4)))p.teleToLocation(x,y,z);break;
            case 16:Page(16,side);break;
            case 17 or 18 when !Signs.isSealValidationPeriod()||mine!=Cabal(n)||Signs.getCabalHighestScore()!=mine:n.showChatWindow(p);break;
            case 17:Exchange(p,n,(int)Number(1));break;
            case 18:
                int stone=(int)Number(1);long count=Number(2);
                if(w.Length<3||count<0)Page(18,side+"_failed");
                else if(S.Worth(stone)==0||Has(p,stone)==0)Page(18,side+"_no_stones");
                else if(count<1||count>Has(p,stone)||!Take(p,n,stone,count))Page(18,side+"_low_stones");
                else{p.addItem(ItemProcessType.REWARD,ANCIENT,count*S.Worth(stone),n,true);Page(18,side);}
                break;
            case 19 when Number(2) is >=1 and <=3 and var seal:Page(19,seals[seal]+"_"+sides[cabal]);break;
            case 20:
                var html=new NpcHtmlMessage(n.ObjectId);
                html.setHtml("<html><body>"+(side=="dawn"?"Priest of Dawn:<br><font color=\"LEVEL\">[ Seal Status ]</font><br>":"Dusk Priestess:<br><font color=\"LEVEL\">[ Status of the Seals ]</font><br>")
                    +string.Concat(Enumerable.Range(1,3).Select(i=>$"[Seal of {seals[i]}: {(Signs.getSealOwner(i) is >0 and var o?titles[o]:"Nothingness")}]<br>"))+$"<a action=\"bypass -h npc_{n.ObjectId}_Chat 0\">Go back.</a></body></html>");
                p.sendPacket(html);break;
            default:Page(what,null);break;
        }
        p.sendPacket(ActionFailed.STATIC_PACKET);return true;
    }
    static void Join(Player p,Npc n,int cabal,int seal,int mine,int tier,bool castle)
    {
        string side=Side(n);void Page(string name)=>n.showChatWindow(p,PAGES+name+".htm");
        if(tier==0){Page($"signs_33_{side}_firstclass");return;}
        if(seal is <1 or >3||cabal!=Cabal(n))return;
        if(!Signs.isCompetitionPeriod()){n.showChatWindow(p);return;}
        if(mine!=0){Page($"signs_33_{side}_member");return;}
        if(!p.isInventoryUnder80(false)||p.P.Bag.Weight>=p.getMaxLoad()*.8){p.sendMessage("Progress in a quest is possible only when your inventory's weight and volume are less than 80 percent of capacity.");return;}
        // Whoever returns to the winners gets what the last contest left.
        if(cabal==Signs.getPreviousWinner()&&Signs.Waiting(p.ObjectId)>0)p.addItem(ItemProcessType.REWARD,ANCIENT,Signs.Fetch(p.ObjectId),n,true);
        if(cabal==S.CABAL_DUSK&&FeatureConfig.ALT_GAME_CASTLE_DUSK&&castle){Page("signs_33_dusk_no");return;}
        if(cabal==S.CABAL_DAWN&&FeatureConfig.ALT_GAME_CASTLE_DAWN&&tier>=2&&!castle&&!(Has(p,FeatureConfig.SSQ_MANORS_AGREEMENT_ID)>0&&Take(p,n,FeatureConfig.SSQ_MANORS_AGREEMENT_ID,1))
            &&!p.reduceAdena(ItemProcessType.FEE,FeatureConfig.SSQ_JOIN_DAWN_ADENA_FEE,n,true)){Page("signs_33_dawn_fee");return;}
        if(!Signs.Enroll(p.ObjectId,cabal,seal))return;
        GameWorld.Current.SaveRequested=true;
        p.sendPacket(cabal==S.CABAL_DAWN?M.YOU_WILL_PARTICIPATE_IN_THE_SEVEN_SIGNS_AS_A_MEMBER_OF_THE_LORDS_OF_DAWN:M.YOU_WILL_PARTICIPATE_IN_THE_SEVEN_SIGNS_AS_A_MEMBER_OF_THE_REVOLUTIONARIES_OF_DUSK);
        p.sendPacket(seal switch{S.SEAL_AVARICE=>M.YOU_VE_CHOSEN_TO_FIGHT_FOR_THE_SEAL_OF_AVARICE_DURING_THIS_QUEST_EVENT_PERIOD,S.SEAL_GNOSIS=>M.YOU_VE_CHOSEN_TO_FIGHT_FOR_THE_SEAL_OF_GNOSIS_DURING_THIS_QUEST_EVENT_PERIOD,_=>M.YOU_VE_CHOSEN_TO_FIGHT_FOR_THE_SEAL_OF_STRIFE_DURING_THIS_QUEST_EVENT_PERIOD});
        Page("signs_4_"+sides[cabal]);
    }
    /// <summary>How many stones of a kind still fit under the limit of what one may hand in.</summary>
    static long Room(int stone,long given)=>Math.Max(0,(FeatureConfig.ALT_MAXIMUM_PLAYER_CONTRIB-given)/S.Worth(stone));
    static bool Give(Player p,int stone,long count)
    {
        if(count<=0||!Signs.Deposit(p.ObjectId,stone,(int)Math.Min(count,int.MaxValue)))return false;
        p.sendPacket(new SystemMessage(M.S2_S1_HAS_DISAPPEARED).addItemName(stone).addLong(count));p.Changed();return true;
    }
    static void Thank(Player p,Npc n,long points)
    {
        GameWorld.Current.SaveRequested=true;
        p.sendPacket(new SystemMessage(M.YOUR_CONTRIBUTION_SCORE_HAS_INCREASED_BY_S1).addLong(points));n.showChatWindow(p,PAGES+$"signs_6_{Side(n)}.htm");
    }
    static void Hand(Player p,Npc n,int stone,long count,int mine)
    {
        void Page(string how)=>n.showChatWindow(p,PAGES+$"signs_6_{Side(n)}_{how}.htm");
        if(!Signs.isCompetitionPeriod()||mine==0){n.showChatWindow(p);return;}
        if(count<0||S.Worth(stone)==0){Page("failure");return;}
        long fits=Math.Min(count,Room(stone,Signs.Contributed(p.ObjectId)));
        if(count>0&&fits<=0){p.sendPacket(M.CONTRIBUTION_LEVEL_HAS_EXCEEDED_THE_LIMIT_YOU_MAY_NOT_CONTINUE);return;}
        if(Give(p,stone,fits))Thank(p,n,fits*S.Worth(stone));else Page("low_stones");
    }
    static void Offer(Player p,Npc n,int kind,int mine)
    {
        if(!Signs.isCompetitionPeriod()||mine==0){n.showChatWindow(p);return;}
        if(Signs.Contributed(p.ObjectId)>=FeatureConfig.ALT_MAXIMUM_PLAYER_CONTRIB){p.sendPacket(M.CONTRIBUTION_LEVEL_HAS_EXCEEDED_THE_LIMIT_YOU_MAY_NOT_CONTINUE);return;}
        if(kind==4)
        {
            int[] stones=[RED,GREEN,BLUE];bool any=stones.Any(s=>Has(p,s)>0);long points=0;
            foreach(int s in stones){long part=Math.Min(Has(p,s),Room(s,Signs.Contributed(p.ObjectId)));if(Give(p,s,part))points+=part*S.Worth(s);}
            if(points>0)Thank(p,n,points);
            else if(any)p.sendPacket(M.CONTRIBUTION_LEVEL_HAS_EXCEEDED_THE_LIMIT_YOU_MAY_NOT_CONTINUE);else n.showChatWindow(p,PAGES+$"signs_6_{Side(n)}_no_stones.htm");
            return;
        }
        if(kind is <1 or >3)return;
        var (colour,item)=Stone(kind);var html=new NpcHtmlMessage(n.ObjectId);html.setFile(p,PAGES+$"signs_6_{Side(n)}_contribute.htm");
        html.replace("%contribStoneColor%",colour);html.replace("%stoneColor%",colour.ToLowerInvariant());html.replace("%stoneCount%",Has(p,item));html.replace("%stoneItemId%",item);html.replace("%objectId%",n.ObjectId);p.sendPacket(html);
    }
    static (string Colour,int Item) Stone(int kind)=>kind switch{1=>("Blue",BLUE),2=>("Green",GREEN),_=>("Red",RED)};
    static void Exchange(Player p,Npc n,int kind)
    {
        if(kind==4)
        {
            long worth=0;foreach(int s in new[]{BLUE,GREEN,RED}){long count=Has(p,s);if(count>0&&Take(p,n,s,count))worth+=count*S.Worth(s);}
            if(worth>0)p.addItem(ItemProcessType.REWARD,ANCIENT,worth,n,true);
            n.showChatWindow(p,PAGES+$"signs_18_{Side(n)}{(worth>0?"":"_no_stones")}.htm");return;
        }
        if(kind is <1 or >3)return;
        var (colour,item)=Stone(kind);var html=new NpcHtmlMessage(n.ObjectId);html.setFile(p,PAGES+$"signs_17_{Side(n)}.htm");
        html.replace("%stoneColor%",colour.ToLowerInvariant());html.replace("%stoneValue%",S.Worth(item));html.replace("%stoneCount%",Has(p,item));html.replace("%stoneItemId%",item);html.replace("%objectId%",n.ObjectId);p.sendPacket(html);
    }
}
/// <summary>When somebody may not leave the game (Player.canLogout, RequestRestart).</summary>
internal static class Farewell
{
    internal static bool Refuses(Player p,bool restart)
    {
        GameWorld.Current.Activate();
        if(p.Desk.Scroll!=null||p.Desk.Stone!=null)return true;
        if(restart&&OfflineTrade.Open(p)){p.sendMessage("Cannot restart while trading.");return true;}
        if(p.isInCombat()&&!(p.isGM()&&GeneralConfig.GM_RESTART_FIGHTING)){p.sendPacket(restart?M.YOU_CANNOT_RESTART_WHILE_IN_COMBAT:M.YOU_CANNOT_EXIT_THE_GAME_WHILE_IN_COMBAT);return true;}
        if(p.isRegisteredOnEvent()){p.sendMessage("A superior power doesn't allow you to leave.");return true;}
        if(!Festival.Takes(p))return false;
        if(Festival.Own.Gathered){p.sendMessage(restart?"You cannot restart while you are a participant in a festival.":"You cannot log out while you are a participant in a Festival.");return true;}
        p.getParty()?.broadcastPacket(new SystemMessage(M.S1_2).addString(p.getName()+" has been removed from the upcoming festival."));return false;
    }
}
