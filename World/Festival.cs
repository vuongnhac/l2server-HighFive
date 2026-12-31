using HighFiveQuests;
using M=SystemMessageId;
using S=HighFiveQuests.SevenSigns;
namespace HighFiveWorld;

/// <summary>One arena while a party fights in it (Java DarknessFestival).</summary>
internal sealed class FestivalArena
{
    internal readonly int Side,Level;
    readonly Location middle;readonly Npc? witch;
    readonly List<SpawnPoint> points=[];
    readonly Dictionary<int,Location> homes=[];
    bool harder;
    internal FestivalArena(int side,int level,IEnumerable<int> party)
    {
        Side=side;Level=level;middle=Festival.Middle(side,level);
        foreach(var p in party.Select(People.Playing).OfType<Player>())
        {
            homes[p.ObjectId]=p.getLocation();
            p.getAI().setIntentionIdle();p.teleToLocation(Somewhere(),true);p.stopAllEffectsExceptThoseThatLastThroughDeath();Festival.Discard(p);
        }
        var (id,at)=Festival.Places("WITCH",side,level)[0];witch=Raise(id,at,1,1);
        witch?.broadcastPacket(new MagicSkillUse(witch,witch,2003,1,1,0));witch?.broadcastPacket(new MagicSkillUse(witch,witch,2133,1,1,0));
        Say(NpcStringId.THE_MAIN_EVENT_WILL_START_IN_2_MINUTES_PLEASE_REGISTER_NOW);
    }
    Location Somewhere(){int way=Rnd.nextBoolean()?1:-1;return new(middle.getX()+way*Rnd.get(Festival.SPREAD),middle.getY()+way*Rnd.get(Festival.SPREAD),middle.getZ(),Rnd.get(65536));}
    Npc? Raise(int id,Location at,int respawn,int worth)
    {
        var point=new SpawnPoint(id);point.setXYZ(at);point.setHeading(at.getHeading()<0?Rnd.get(65536):at.getHeading());point.setAmount(1);point.setRespawnDelay(respawn);
        SpawnTable.getInstance().addSpawn(point);point.init();points.Add(point);
        var npc=point.getLastSpawn();if(npc!=null)npc.Offering=worth;return npc;
    }
    internal void Say(object words){if(homes.Count>0)witch?.broadcastSay(ChatType.NPC_GENERAL,words);}
    internal void Bring(string part,int respawn,int worth=1,bool archers=true)
    {
        foreach(var (id,at) in Festival.Places(part,Side,Level))if(archers||id is <18009 or >18108||id%10 is not (4 or 9))Raise(id,at,respawn,worth);
    }
    /// <summary>Everything idle walks to the middle, where the party is.</summary>
    internal void Swarm()
    {
        foreach(var n in points.SelectMany(p=>p.getSpawnedNpcs()).Where(n=>n!=witch&&n.Present&&!n.isDead()&&n.getAI().getIntention() is Intention.IDLE or Intention.ACTIVE).ToArray())
        {
            n.setRunning();n.getAI().setIntentionMoveTo(Somewhere());
        }
    }
    internal bool Harder(){if(harder)return false;harder=true;Bring("PRIMARY",Festival.RESPAWN,2,false);return true;}
    internal IEnumerable<Npc> Foes=>points.SelectMany(p=>p.getSpawnedNpcs()).Where(n=>n!=witch&&n.Present);
    internal Npc? Witch=>witch;
    internal void Release(Player p)
    {
        p.getAI().setIntentionIdle();
        if(homes.Remove(p.ObjectId,out var home))p.teleToLocation(home,true);else p.teleToLocation(TeleportWhereType.TOWN);
        p.sendMessage("You have been removed from the festival arena.");
    }
    internal void Close()
    {
        foreach(var point in points){point.stopRespawn();foreach(var n in point.getSpawnedNpcs())n.deleteMe();SpawnTable.getInstance().removeSpawn(point);}
        points.Clear();
    }
}
/// <summary>The Festival of Darkness: parties of Dawn and Dusk gather blood offerings (Java SevenSignsFestival).</summary>
internal sealed class Festival
{
    internal static Festival Own=>GameWorld.Current.Service<Festival>();
    internal const int SPREAD=230,RESPAWN=60,OFFERING=5901,OFFERING_VALUE=5,LEVELS=5;
    internal static readonly int[] Worth=[60,70,100,120,150];
    static readonly int[] tops=[31,42,53,64,int.MaxValue];
    static readonly string[] names=["Level 31 or lower","Level 42 or lower","Level 53 or lower","Level 64 or lower","No Level Limit"];
    static readonly Lazy<Dictionary<(string,string,int),(int,Location)[]>> places=new(()=>File.ReadLines(Path.Combine(AppContext.BaseDirectory,"Data","festival.tsv")).Where(l=>l.Length>0).Select(l=>l.Split('\t'))
        .ToDictionary(f=>(f[1],f[0],int.Parse(f[2])),f=>f[3].Split(' ').Select(p=>p.Split(',').Select(int.Parse).ToArray()).Select(v=>(v.Length>4?v[4]:0,new Location(v[0],v[1],v[2],v[3]))).ToArray()));
    internal static (int Id,Location At)[] Places(string part,int side,int level)=>places.Value[(part,side==S.CABAL_DAWN?"DAWN":"DUSK",level)];
    internal static Location Middle(int side,int level)=>Places("PLAYER",side,level)[0].At;
    static S Signs=>GameWorld.Current.Signs;
    /// <summary>How long parties may sign up.</summary>
    static long SignUp=>FeatureConfig.ALT_FESTIVAL_CYCLE_LENGTH-FeatureConfig.ALT_FESTIVAL_LENGTH-60000;

    readonly Dictionary<(int Side,int Level),List<int>> entered=[],before=[];
    readonly Dictionary<(int Side,int Level),FestivalArena> arenas=[];
    ScheduledFuture? timer,step;bool busy,missed;
    long nextCycle,nextStart;
    /// <summary>The parties are in their arenas.</summary>
    internal bool Gathered {get;private set;}
    /// <summary>The monsters are there.</summary>
    internal bool Fighting {get;private set;}

    // The course of an hour
    internal void Begin()
    {
        timer?.cancel(false);
        // A round that still waits for parties belongs to the contest before.
        if(!Gathered){step?.cancel(false);busy=missed=false;}
        Signs.Book.FestivalRound++;nextCycle=GameWorld.Millis+FeatureConfig.ALT_FESTIVAL_CYCLE_LENGTH;nextStart=GameWorld.Millis+FeatureConfig.ALT_FESTIVAL_MANAGER_START+SignUp;
        timer=ThreadPool.scheduleAtFixedRate(Open,FeatureConfig.ALT_FESTIVAL_MANAGER_START,FeatureConfig.ALT_FESTIVAL_CYCLE_LENGTH);
    }
    /// <summary>No more rounds. One that is being fought is fought out.</summary>
    internal void End(){timer?.cancel(false);timer=null;missed=false;if(!Gathered){step?.cancel(false);busy=false;entered.Clear();}}
    void After(long delay,Action run)=>step=ThreadPool.schedule(run,Math.Max(0,delay));
    void Open()
    {
        if(busy){missed=true;return;}
        if(Signs.isSealValidationPeriod()||Signs.MillisToChange<FeatureConfig.ALT_FESTIVAL_CYCLE_LENGTH)return;
        if(MinutesToStart==2)Shout(NpcStringId.THE_MAIN_EVENT_WILL_START_IN_2_MINUTES_PLEASE_REGISTER_NOW);
        busy=true;After(SignUp,()=>{before.Clear();Gather();});
    }
    void Gather()
    {
        if(entered.Count==0)
        {
            long wait=FeatureConfig.ALT_FESTIVAL_CYCLE_LENGTH-SignUp;
            nextCycle=GameWorld.Millis+FeatureConfig.ALT_FESTIVAL_CYCLE_LENGTH;nextStart=GameWorld.Millis+wait;After(wait,Gather);return;
        }
        foreach(var (key,party) in entered)arenas[key]=new(key.Side,key.Level,party);
        Gathered=true;nextStart=GameWorld.Millis+FeatureConfig.ALT_FESTIVAL_CYCLE_LENGTH;Shout(NpcStringId.THE_MAIN_EVENT_IS_NOW_STARTING);
        long first=FeatureConfig.ALT_FESTIVAL_FIRST_SPAWN,swarm=FeatureConfig.ALT_FESTIVAL_FIRST_SWARM,second=FeatureConfig.ALT_FESTIVAL_SECOND_SPAWN,again=FeatureConfig.ALT_FESTIVAL_SECOND_SWARM,chests=FeatureConfig.ALT_FESTIVAL_CHEST_SPAWN,end=FeatureConfig.ALT_FESTIVAL_LENGTH;
        void Everywhere(Action<FestivalArena> what){foreach(var a in arenas.Values.ToArray())what(a);}
        After(first,()=>
        {
            Fighting=true;Everywhere(a=>{a.Bring("PRIMARY",RESPAWN);a.Say(NpcStringId.THE_MAIN_EVENT_IS_NOW_STARTING);});
            After(swarm-first,()=>
            {
                Everywhere(a=>a.Swarm());
                After(second-swarm,()=>
                {
                    long left=(end-second)/60000;
                    Everywhere(a=>{a.Bring("SECONDARY",RESPAWN/2);a.Say(left==2?NpcStringId.THE_FESTIVAL_OF_DARKNESS_WILL_END_IN_TWO_MINUTES:$"The Festival of Darkness will end in {left} minute(s).");});
                    After(again-second,()=>
                    {
                        Everywhere(a=>a.Swarm());
                        After(chests-again,()=>{Everywhere(a=>{a.Bring("CHEST",RESPAWN,5);a.Say("The chests have spawned! Be quick, the festival will end soon.");});After(end-chests,Finish);});
                    });
                });
            });
        });
    }
    void Finish()
    {
        Fighting=false;
        foreach(var (key,arena) in arenas)
        {
            if(entered.GetValueOrDefault(key) is {Count:>0} party)
            {
                foreach(var p in party.Select(People.Playing).OfType<Player>())
                {
                    arena.Release(p);p.sendMessage("The festival has ended. Your party leader must now register your score before the next festival takes place.");
                }
                before[key]=party;
            }
            arena.Close();
        }
        arenas.Clear();entered.Clear();Gathered=false;Shout(NpcStringId.THAT_WILL_DO_I_LL_MOVE_YOU_TO_THE_OUTSIDE_SOON);
        busy=false;if(missed&&timer!=null){missed=false;Open();}
    }
    long MinutesToStart=>Signs.isSealValidationPeriod()?-1:(nextStart-GameWorld.Millis)/60000+1;
    internal string Outlook=>Signs.isSealValidationPeriod()?"<font color=\"FF0000\">This is the Seal Validation period. Festivals will resume next week.</font>":$"<font color=\"FF0000\">The next festival will begin in {MinutesToStart} minute(s).</font>";
    void Shout(NpcStringId words)
    {
        Npc?[] guides=[World.getNpc(31127),World.getNpc(31137)];
        if(guides.All(g=>g!=null))foreach(var g in guides)g!.broadcastSay(ChatType.NPC_SHOUT,words);
    }

    // The parties
    internal (int Side,int Level)? Of(Player p)
    {
        foreach(var (key,party) in entered)if(party.Contains(p.ObjectId))return key;
        return null;
    }
    internal static bool Takes(Player p)=>!Signs.isSealValidationPeriod()&&Own.Of(p)!=null;
    internal FestivalArena? Arena((int,int) key)=>arenas.GetValueOrDefault(key);
    internal void Enter(int side,int level,Party party)=>entered[(side,level)]=[..party.getMembers().Select(m=>m.ObjectId)];
    /// <summary>Somebody left the party. Those who stay fight on.</summary>
    internal static void Parted(HighFiveQuests.Player who)
    {
        if(GameWorld.Current is not {} world||world.Of(who) is not {} p)return;
        var f=Own;if(f.Of(p) is not {} key)return;
        f.Arena(key)?.Release(p);f.entered[key].Remove(p.ObjectId);
        if(f.entered[key].Count==0&&!f.Gathered)f.entered.Remove(key);
    }
    void Withdraw(Player p)
    {
        if(Of(p) is not {} key)return;
        foreach(var m in entered[key].Select(People.Playing).OfType<Player>().ToArray())Arena(key)?.Release(m);
        if(Gathered)entered[key].Clear();else entered.Remove(key);
    }
    /// <summary>Blood offerings last only as long as the festival they come from.</summary>
    internal static void Discard(Player p){if(p.P.Bag.GetValueOrDefault(OFFERING) is >0 and var n)p.destroyItemByItemId(ItemProcessType.FEE,OFFERING,n,null,false);}
    /// <summary>A monster of the festival fell: the leader of the party gets what it is worth. True lets the usual loot follow.</summary>
    internal static bool Bled(Npc n,Player? by)
    {
        if(by?.getParty()?.getLeader() is not {} leader)return false;
        leader.addItem(ItemProcessType.REWARD,OFFERING,n.Offering,n,false);return true;
    }
    /// <summary>The farther from the middle of the arena, the slower one recovers.</summary>
    internal static double Regain(Player p)
    {
        if(!Own.Fighting||Own.Of(p) is not {} key)return 1;
        var at=Middle(key.Side,key.Level);return Math.Max(.35,1-Math.Sqrt(Math.Pow(p.X-at.getX(),2)+Math.Pow(p.Y-at.getY(),2))*.0005);
    }

    // The scores
    static FestivalScore Best(int side,int level)=>Signs.Scores[level+(side==S.CABAL_DAWN?LEVELS:0)];
    static (FestivalScore Score,int Side)? Ever(int level)
    {
        (FestivalScore,int)? best=null;int top=0;
        foreach(var row in Signs.Book.Scores.Values)foreach(int side in new[]{S.CABAL_DUSK,S.CABAL_DAWN})
            if(row[level+(side==S.CABAL_DAWN?LEVELS:0)] is var s&&s.Score>top){top=s.Score;best=(s,side);}
        return best;
    }
    bool Record(int side,int level,int score)
    {
        var mine=Best(side,level);int other=Best(3-side,level).Score;
        if(score<=mine.Score)return false;
        bool ahead=mine.Score<=other&&score>other;
        mine.At=GameWorld.Millis;mine.Score=score;mine.Members=[..before[(side,level)].Select(id=>People.NameOf(id)??"")];
        if(ahead)Signs.Celebrate(side,Worth[level]);
        GameWorld.Current.SaveRequested=true;return true;
    }
    /// <summary>The clans of the best parties become better known.</summary>
    internal void Honour()
    {
        int points=FeatureConfig.FESTIVAL_WIN_POINTS;
        for(int level=0;level<LEVELS;level++)
            foreach(string name in Ever(level)?.Score.Members??[])
            {
                if(People.Find(name) is not {} who||GameWorld.Current.Clans.Get(People.ProgressOf(who.Id)?.ClanId??0) is not {} clan)continue;
                clan.addReputationScore(points);
                var said=new SystemMessage(M.CLAN_MEMBER_C1_WAS_AN_ACTIVE_MEMBER_OF_THE_HIGHEST_RANKED_PARTY_IN_THE_FESTIVAL_OF_DARKNESS_S2_POINTS_HAVE_BEEN_ADDED_TO_YOUR_CLAN_S_REPUTATION_SCORE).addString(name).addInt(points);
                foreach(var m in GameWorld.Current.Everyone.Where(m=>m.P.ClanId==clan.Id))m.sendPacket(said);
            }
    }
    /// <summary>A part of the stones the parties paid, for one of the best party of the winning side.</summary>
    static int Bonus(Player p)
    {
        if(Signs.getPlayerCabal(p.ObjectId)!=Signs.getCabalHighestScore())return 0;
        for(int i=0;i<Signs.Scores.Length;i++)
            if(Signs.Scores[i].Members is var party&&party.Contains(p.getName()))
            {
                int all=Signs.Book.Bonuses[i%LEVELS],part=all/party.Count;Signs.Book.Bonuses[i%LEVELS]=all-part;GameWorld.Current.SaveRequested=true;return part;
            }
        return 0;
    }

    // The guides
    static (int Side,int Level) Guide(Npc n)=>(n.getId()<31137?S.CABAL_DAWN:S.CABAL_DUSK,(n.getId()-31127)%5);
    static int Fee(int level,int stone){int blue=new[]{900,1500,3000,4500,6000}[level];return stone switch{6360=>blue,6361=>blue*3/5,6362=>blue*3/10,_=>0};}
    static void Page(Player p,Npc n,int page,string suffix="",bool about=false)
    {
        var (_,level)=Guide(n);var html=new NpcHtmlMessage(n.ObjectId);html.setFile(p,$"data/html/seven_signs/festival/{(about?"desc":"festival")}_{page}{suffix}.htm");
        html.replace("%festivalType%",names[level]);html.replace("%cycleMins%",Signs.isSealValidationPeriod()?-1:(Own.nextCycle-GameWorld.Millis)/60000);html.replace("%minFestivalPartyMembers%",FeatureConfig.ALT_FESTIVAL_MIN_PLAYER);
        html.replace("%blueStoneNeeded%",Fee(level,6360));html.replace("%greenStoneNeeded%",Fee(level,6361));html.replace("%redStoneNeeded%",Fee(level,6362));
        html.replace("%statsTable%",string.Concat(Enumerable.Range(0,LEVELS).Select(i=>
        {
            int dawn=Best(S.CABAL_DAWN,i).Score,dusk=Best(S.CABAL_DUSK,i).Score;
            return $"<tr><td width=\"100\" align=\"center\">{names[i]}</td><td align=\"center\" width=\"35\">{dusk}</td><td align=\"center\" width=\"35\">{dawn}</td><td align=\"center\" width=\"130\">{(dawn>dusk?"Children of Dawn":dawn==dusk?"None":"Children of Dusk")}</td></tr>";
        })));
        html.replace("%bonusTable%",string.Concat(Enumerable.Range(0,LEVELS).Select(i=>$"<tr><td align=\"center\" width=\"150\">{names[i]}</td><td align=\"center\" width=\"150\">{Signs.Book.Bonuses[i]}</td></tr>")));
        html.replace("%objectId%",n.ObjectId);p.sendPacket(html);p.sendPacket(ActionFailed.STATIC_PACKET);
    }
    /// <summary>The highest magic level among the skills of the own class.</summary>
    static int Skilled(Player p)=>SkillTreeData.getInstance().getCompleteClassSkillTree(p.getPlayerClass()).Values.Where(s=>p.P.Learned.GetValueOrDefault(s.getSkillId())==s.getSkillLevel())
        .Select(s=>SkillData.getInstance().getSkill(s.getSkillId(),s.getSkillLevel())?.getMagicLevel()??0).DefaultIfEmpty(0).Max();
    internal static bool Run(Player p,Npc n,string verb,string rest)
    {
        if(n.T.Kind!="FestivalGuide")return false;
        var w=rest.Split(' ',StringSplitOptions.RemoveEmptyEntries);
        if(w.Length==0||!int.TryParse(w[0],out int what))return false;
        if(verb=="festivaldesc"){Page(p,n,what,"",true);return true;}
        Own.Serve(p,n,what,w.Length>1&&int.TryParse(w[1],out int stone)?stone:0);p.sendPacket(ActionFailed.STATIC_PACKET);return true;
    }
    void Serve(Player p,Npc n,int what,int stone)
    {
        var (side,level)=Guide(n);var party=p.getParty();bool leads=party?.isLeader(p)==true;
        switch(what)
        {
            case 0:
                if(!Signs.isSealValidationPeriod()){p.sendMessage("Bonuses cannot be paid during the competition period.");break;}
                int bonus=Bonus(p);if(bonus>0)p.addItem(ItemProcessType.REWARD,5575,bonus,n,true);else p.sendMessage("There is no bonus for you.");break;
            case 1 or 2:
                if(Signs.isSealValidationPeriod()){Page(p,n,2,"a");break;}
                if(Gathered){p.sendMessage("You cannot sign up while a festival is in progress.");break;}
                if(party==null||leads&&party.getMemberCount()<FeatureConfig.ALT_FESTIVAL_MIN_PLAYER){Page(p,n,2,"b");break;}
                if(!leads){Page(p,n,2,"c");break;}
                if(party.getMembers().FirstOrDefault(m=>Signs.getPlayerCabal(m.ObjectId)!=side) is {} stranger){p.sendMessage(stranger.getName()+" does not belong to the cabal of this Oracle.");break;}
                if(party.getMembers().Any(m=>m.getLevel()>tops[level]||Skilled(m)>tops[level])){Page(p,n,2,"d");break;}
                // Whoever paid once may correct the list.
                if(Of(p) is {} old){entered.Remove(old);Enter(side,level,party);Page(p,n,2,"f");break;}
                if(what==1){Page(p,n,1);break;}
                int fee=Fee(level,stone);if(fee==0)break;
                if(!p.destroyItemByItemId(ItemProcessType.FEE,stone,fee,n,true))break;
                p.sendPacket(new SystemMessage(M.S2_S1_HAS_DISAPPEARED).addItemName(stone).addLong(fee));
                Enter(side,level,party);Signs.Book.Bonuses[level]+=fee*S.Worth(stone);GameWorld.Current.SaveRequested=true;Page(p,n,2,"e");break;
            case 3:
                if(Signs.isSealValidationPeriod()){Page(p,n,3,"a");break;}
                if(Fighting){p.sendMessage("You cannot register a score while a festival is in progress.");break;}
                if(party==null||before.GetValueOrDefault((side,level)) is not [var first,..]||first!=p.ObjectId){Page(p,n,3,"b");break;}
                long blood=p.P.Bag.GetValueOrDefault(OFFERING);
                if(blood==0){p.sendMessage("You do not have any blood offerings to contribute.");break;}
                Discard(p);int score=(int)Math.Min(int.MaxValue,blood*OFFERING_VALUE);bool best=Record(side,level,score);
                p.sendPacket(new SystemMessage(M.YOUR_CONTRIBUTION_SCORE_HAS_INCREASED_BY_S1).addLong(score));Page(p,n,3,best?"c":"d");break;
            case 4:Tops(p,n,level);break;
            case 8:
                if(party==null||!Fighting)break;
                if(!leads){Page(p,n,8,"a");break;}
                if(Arena((side,level)) is {} arena)Page(p,n,8,arena.Harder()?"b":"c");
                break;
            case 9:
                if(party==null)break;
                if(leads)Withdraw(p);else if(party.getMemberCount()>FeatureConfig.ALT_FESTIVAL_MIN_PLAYER)party.Inner.Leave(p.Q);
                else p.sendMessage("Only the party leader can leave a festival when a party has minimum number of members.");
                break;
            default:Page(p,n,what);break;
        }
    }
    static void Tops(Player p,Npc n,int level)
    {
        string Day(FestivalScore s){var d=DateTimeOffset.FromUnixTimeMilliseconds(s.At).LocalDateTime;return $"{d.Year}/{d.Month}/{d.Day}";}
        string Line(string title,FestivalScore? s,string more="")=>s is not {Score:>0}?title+": No record exists. Score 0<br>":$"{title}: {Day(s)}. Score {s.Score}<br>{more}{string.Join(",",s.Members)}<br>";
        var ever=Ever(level);var html=new NpcHtmlMessage(n.ObjectId);
        html.setHtml("<html><body>Festival Guide:<br>These are the top scores of the week, for the "+names[level]+" festival.<br>"+Line("Dawn",Best(S.CABAL_DAWN,level))+Line("Dusk",Best(S.CABAL_DUSK,level))
            +Line("Consecutive top scores",ever?.Score,$"Affilated side: {(ever?.Side==S.CABAL_DAWN?"Children of Dawn":"Children of Dusk")}<br>")+$"<a action=\"bypass -h npc_{n.ObjectId}_Chat 0\">Go back.</a></body></html>");
        p.sendPacket(html);
    }
}
