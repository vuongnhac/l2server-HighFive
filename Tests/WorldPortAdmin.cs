using System.Text;
using HighFiveWorld;
using HighFiveQuests;
using M=SystemMessageId;
using Location=HighFiveWorld.Location;
using Player=HighFiveWorld.Player;

internal static partial class WorldPortChecks
{
    static Seat Staff(TestWorld t,string name,int access=100,int level=85,Location? at=null)
    {
        var place=at??Giran;int id=0x10300000+Math.Abs(name.GetHashCode(StringComparison.Ordinal))%0x100000;
        var s=new Seat(t,name,level,place,0,new Hero(id,name,0,0,0,0,0,place.getX(),place.getY(),place.getZ()){Progress=new(){Xp=Realm.Data.ExpForLevel(level),AccessLevel=access}});
        Pass(t,1000,s);return s;
    }
    /// <summary>Gives an order, and says yes where the client asks whether it is meant.</summary>
    static bool Order(Seat s,string line){s.Packets.Clear();bool done=s.Send(ClientPackets.SEND_BYPASS_BUILD_CMD,line);s.Turn();if(done&&s.World.Asked(M.S1_3)){done=s.Send(ClientPackets.DLG_ANSWER,(int)M.S1_3,1,0);s.Turn();}return done&&!s.Got(ServerPackets.ACTION_FAIL);}
    /// <summary>All text a character was sent since the last order.</summary>
    static string Heard(Seat s){s.Got(ServerPackets.SAY2);return string.Join('\n',s.Packets.Where(p=>p[0]==(byte)ServerPackets.SAY2||p[0]==(byte)ServerPackets.SYSTEM_MESSAGE).Select(p=>Encoding.Unicode.GetString(p,1,(p.Length-1)&~1)+Encoding.Unicode.GetString(p,2,(p.Length-2)&~1)));}
    static string Told(Seat s,string line){Order(s,line);return Heard(s);}
    static string Sheet(Seat s,string line){Order(s,line);return s.Page();}
    static void Aim(Seat gm,WorldObject? on){gm.World.setTarget(on);}
    /// <summary>Asks for a party the way the server does, through its lobby. Tells whether the guest got the question.</summary>
    static bool Invites(Seat host,Seat guest)
    {
        var lobby=new PartyLobby();lobby.Register(host.World.Q);lobby.Register(guest.World.Q);
        host.Turn();guest.Turn();host.Packets.Clear();guest.Packets.Clear();
        lobby.Handle(host.World.Q,ClientPackets.REQUEST_JOIN_PARTY,new BinaryReader(new MemoryStream([..Encoding.Unicode.GetBytes(guest.World.getName()+"\0"),0,0,0,0])),GameWorld.Millis);
        host.Turn();guest.Turn();return guest.Got(ServerPackets.ASK_JOIN_PARTY);
    }
    static void Admins()
    {
        Add("Admin","only the staff gives orders, and only those its level allows",()=>
        {
            var t=new TestWorld(_=>false);var gm=Staff(t,"Boss");var low=Staff(t,"Helper",70);var p=new Seat(t,"Player",40,Giran);Pass(t,1000,p);
            Check(!Order(p,"admin")&&p.Page().Length==0,"a player");Check(!Order(p,"create_item 57 100")&&Pack(p).GetValueOrDefault(57)==0,"no items for players");
            Check(Sheet(gm,"admin").Contains("<html"),"main page");Check(Told(gm,"nonsense").Contains("does not exist"),"unknown");
            Check(gm.World.isInvisible()&&gm.World.isInvul(),"arrives hidden");Check(!p.World.Visible.ContainsKey(gm.World),"unseen");
            Order(gm,"hide off");Pass(t,1500,p,gm);Check(p.World.Visible.ContainsKey(gm.World),"seen");
            string barred=Admin.Names.First(n=>!Access.May(low.World,n)&&!Access.Confirms(n));Check(!Order(low,barred)&&Heard(low).Contains("access rights"),"beyond the level: "+barred);
            Aim(gm,p.World);Order(gm,"changelvl 100");Check(p.World.isGM(),"made staff");Order(gm,"changelvl Player 0");Check(!p.World.isGM(),"and back");
            Check(!Access.May(low.World,"changelvl")||Told(low,"changelvl 100").Contains("access rights"),"nobody rises above the own level");
            foreach(string n in Admin.Names)Check(n.Length>0&&!n.StartsWith("admin_",StringComparison.Ordinal),n);
        });
        const int PARTS=8;
        foreach(int part in Enumerable.Range(0,PARTS))Add("Sweep"+part,"every command survives missing, wrong and extreme arguments, and answers quickly",()=>
        {
            // These end the session or the server and have cases of their own.
            var closing=new HashSet<string>{"server_shutdown","server_restart","gm","kick_non_gm"};var broken=new List<string>();string now="";
            // Names a command that never comes back, which the check below cannot.
            using var guard=new Timer(_=>Console.WriteLine("still busy with "+now),null,10_000,10_000);
            foreach(int set in Enumerable.Range(0,3))
            {
                var t=new TestWorld(_=>false);var gm=Staff(t,"Boss");var p=new Seat(t,"Target",40,Giran);var n=Put(t,30080,Giran,100);Pass(t,1000,p);
                foreach(string name in Admin.Names.Order(StringComparer.Ordinal).Where((x,i)=>i%PARTS==part&&!closing.Contains(x)))
                foreach(string words in new[]{""," x"," -1 -1 -1"," 0"," 99999999999999999999 1"," 2147483647 2147483647 2147483647"," Target"," ../../x"," 1 x y z w"," page=99999"})
                {
                    WorldObject? aim=set switch{0=>null,1=>p.World.Present?p.World:null,_=>n.Present?n:null};
                    Aim(gm,aim);now=$"//{name}{words} on {aim?.getName()??"nothing"}";t.W.Activate();var watch=System.Diagnostics.Stopwatch.StartNew();
                    try{Admin.Run(gm.World,"admin_"+name+words);if(gm.World.Asked(M.S1_3))gm.World.Reply((int)M.S1_3,1,0);}catch(Exception e){broken.Add($"//{name}{words} on {aim?.getName()??"nothing"}: {e.GetType().Name} {e.Message} {string.Join(" < ",(e.StackTrace??"").Split('\n').Where(l=>l.Contains("HighFive")).Take(2).Select(l=>l.Split('\\')[^1].Trim()))}");}
                    if(watch.ElapsedMilliseconds>3000)broken.Add($"//{name}{words} on {aim?.getName()??"nothing"} takes {watch.ElapsedMilliseconds} ms");
                    if(broken.Count>25)throw new InvalidDataException(string.Join("\n",broken));
                    gm.Game.Actor.Outbox.Clear();
                }
                Closing.Abort();
            }
            Check(broken.Count==0,string.Join("\n",broken));
        });
        Add("Admin","items are made, taken, enchanted and searched for",()=>
        {
            var t=new TestWorld(_=>false);var gm=Staff(t,"Boss");var p=new Seat(t,"Player",80,Giran);Pass(t,1000,p);
            Check(Told(gm,"create_item 57 5000").Contains("5000"),"told");Same(5000L,Pack(gm).GetValueOrDefault(57),"adena");Check(gm.Page().Contains("<html"),"menu follows");
            Check(Told(gm,"create_item 1 11").Contains("does not stack")&&Pack(gm).GetValueOrDefault(1)==0,"eleven swords");Check(Told(gm,"create_item 9999999").Contains("doesn't exist"),"no such item");
            Order(gm,"create_coin ancientadena 7");Same(7L,Pack(gm).GetValueOrDefault(5575),"coin");
            long had=Pack(p).GetValueOrDefault(57);Aim(gm,p.World);Order(gm,"give_item_target 57 100");Check(Heard(gm).Contains("spawned 100"),"told: "+Heard(gm));Same(had+100,Pack(p).GetValueOrDefault(57),"given");Order(gm,"give_item_to_all 1864 3");Same(3L,Pack(p).GetValueOrDefault(1864),"everybody");Same(0L,Pack(gm).GetValueOrDefault(1864),"but the giver");
            var sword=Give(p,79);Pack(p).Wear(sword);Order(gm,"setew 40");Same(15,sword.Enchant,"players are capped");Check(sword.Worn,"still worn");Order(gm,"setlw fire 300");Same((0,300),(sword.Element,sword.Power),"fire");Order(gm,"setlw none 0");Same(-1,sword.Element,"put out");
            Aim(gm,gm.World);var own=Give(gm,79);Pack(gm).Wear(own);Order(gm,"setew 99");Same(99,own.Enchant,"staff is not");
            Aim(gm,p.World);string bag=Sheet(gm,"show_inv 0 EQUIP");Check(bag.Contains("delete_item "+sword.Oid),"inventory");var stem=Pack(p).Any(1864)!;Order(gm,$"item_count_inc {stem.Oid} 0 ALL");Same(4L,stem.Count,"one more");
            Order(gm,$"add_item_count {stem.Oid} 6 0 ALL");Same(10L,stem.Count,"six more");Order(gm,$"add_item_count {stem.Oid} 0 ALL");Same(10L,stem.Count,"empty field");Order(gm,$"delete_item {sword.Oid} 0 EQUIP");Check(Pack(p).Find(sword.Oid)==null,"thrown away");
            string found=Sheet(gm,"search stem");Check(found.Contains("create_item 1864"),"search");
            Order(gm,"destroy_items");Check(Pack(gm).Items.All(i=>i.Worn)&&own.Worn,"worn things stay");Order(gm,"destroy_all_items");Same(0,Pack(gm).Items.Count,"nothing left");
        });
        Add("Admin","the shop of the staff sells and buys back, and other shops send their sell list",()=>
        {
            var t=new TestWorld(_=>false);var gm=Staff(t,"Boss");Order(gm,"create_item 57 1000000000");
            int list=Directory.GetFiles(Path.Combine(AppContext.BaseDirectory,"Data","buylists"),"*.xml",SearchOption.AllDirectories).Select(f=>int.TryParse(Path.GetFileNameWithoutExtension(f),out int n)?n:0).Where(n=>n>0).Order().First();
            Order(gm,"buy "+list);Same(2,gm.Packets.Count(x=>x.AsSpan().StartsWith(WorldPackets.Extended(ServerPackets.EX_BUY_SELL_LIST))),"both halves of the window");
            var window=gm.Packets.First(x=>x.AsSpan().StartsWith(WorldPackets.Extended(ServerPackets.EX_BUY_SELL_LIST)));int item=BitConverter.ToInt32(window,3+4+8+4+2);
            Check(Obeyed(gm,ClientPackets.REQUEST_BUY_ITEM,list,1,item,1L)&&Pack(gm).ContainsKey(item),"bought");
            var p=new Seat(t,"Player",80,Giran);Pass(t,1000,p);Give(p,57,100000000);p.World.Counter=(null,list);Check(!Obeyed(p,ClientPackets.REQUEST_BUY_ITEM,list,1,item,1L),"not for players");
        });
        Add("Admin","levels, experience, classes, titles and life of a player change",()=>
        {
            var t=new TestWorld(_=>false);var gm=Staff(t,"Boss");var p=new Seat(t,"Player",40,Giran);Pass(t,1000,p);Aim(gm,p.World);
            Order(gm,"set_level 76");Same(76,p.World.getLevel(),"level");Check(Told(gm,"set_level 99").Contains("between 1 and"),"too high");Order(gm,"add_level -6");Same(70,p.World.getLevel(),"down");
            long xp=p.World.getExp();Order(gm,"add_exp_sp 1000 50");Same(xp+1000,p.World.getExp(),"experience");int sp=p.World.getSp();Order(gm,"remove_exp_sp 1000 50");Same((xp,sp-50),(p.World.getExp(),p.World.getSp()),"taken");Check(gm.Page().Contains("Player"),"page");
            Order(gm,"settitle Hello there");Same("Hello there",p.World.P.Title,"title");Order(gm,"setcolor FF00AA");Same(0xFF00AA,p.World.P.NameColor,"colour");Order(gm,"setpk 7");Same(7,p.World.getPkKills(),"murders");Order(gm,"setnoble");Check(p.World.isNoble(),"noble");
            Order(gm,"setclass 9");Same(9,p.World.getClassId(),"class");
            Order(gm,"set_hp 5");Same(5,(int)p.World.getCurrentHp(),"wounded");Order(gm,"heal");Same(p.World.getMaxHp(),(int)p.World.getCurrentHp(),"healed");
            Order(gm,"kill");Check(p.World.isDead(),"killed");Order(gm,"res");Pass(t,1000,p);Check(!p.World.isDead(),"raised");
            double speed=p.World.getRunSpeed();Order(gm,"gmspeed 3");Check(speed*3>PlayerConfig.MAX_RUN_SPEED,"three times would be too fast");Same((double)PlayerConfig.MAX_RUN_SPEED,p.World.getRunSpeed(),"as fast as a player may run");p.World.P.AccessLevel=100;Check(Math.Abs(speed*3-p.World.getRunSpeed())<1,"staff three times as fast");p.World.P.AccessLevel=0;Order(gm,"gmspeed 0");Same(speed,p.World.getRunSpeed(),"ordinary again");
            Order(gm,"setinvul");double hp=p.World.getCurrentHp();p.World.reduceCurrentHp(100,null,null);Same(hp,p.World.getCurrentHp(),"untouchable");Order(gm,"setinvul");
            Order(gm,"transform 106");Same(106,p.World.getTransformationId(),"a horse");Order(gm,"untransform");Check(!p.World.isTransformed(),"a man");
            Order(gm,"ride_strider");Check(p.World.isMounted(),"rides");Order(gm,"unride");Check(!p.World.isMounted(),"walks");
            string info=Sheet(gm,"character_info Player");Check(info.Contains("Player")&&!info.Contains("%name%")&&!info.Contains("%maxhp%"),"info");
        });
        Add("Admin","a new class brings its race, body and attributes, and a subclass leaves the race alone",()=>
        {
            var t=new TestWorld(_=>false);var gm=Staff(t,"Boss");var p=new Seat(t,"Player",85,Giran,10);Pass(t,1000,p);Aim(gm,p.World);
            Same(HighFiveQuests.Race.HUMAN,p.World.getRace(),"human");int wit=(int)p.World.Stat("WIT");
            // UserInfo: position, vehicle, id, name, then race, sex and main class.
            (int Race,int Class) Shown(){var b=WorldPackets.Info(p.World.Session.Self,seen:p.World);int at=21+2*(p.World.getName().Length+1);return (BitConverter.ToInt32(b,at),BitConverter.ToInt32(b,at+8));}
            Same((0,10),Shown(),"shown human");Order(gm,"setclass 103");Same(HighFiveQuests.Race.ELF,p.World.getRace(),"elf");Same((1,103),Shown(),"shown as an elf");
            Same(Realm.Jobs[25].Stat("WIT")-Realm.Jobs[10].Stat("WIT"),(int)p.World.Stat("WIT")-wit,"wit of an elf");
            var look=WorldPackets.List("x",0,[p.World.Session.Self]);int from=1+4+4+1+2*(p.World.getName().Length+1)+4+4+4+4+4+4;Same((1,103),(BitConverter.ToInt32(look,from),BitConverter.ToInt32(look,from+4)),"elf in the list");
            Check(p.World.addSubClass(118,1)&&p.World.setActiveClass(1),"subclass");Same(118,p.World.getClassId(),"at work");Same((1,103),Shown(),"still an elf");
            Same(Realm.Jobs[53].Stat("WIT")-Realm.Jobs[10].Stat("WIT"),(int)p.World.Stat("WIT")-wit,"attributes of the subclass");
        });
        Add("Admin","monsters appear, die and vanish, and people travel",()=>
        {
            var t=new TestWorld(_=>false);var gm=Staff(t,"Boss",at:Steppe);var p=new Seat(t,"Player",40,Giran);Pass(t,1000,p);
            Order(gm,"spawn_once 20120 3");Same(3,t.Npcs(20120).Count,"three");var one=t.Npcs(20120)[0];Aim(gm,one);Order(gm,"kill");Check(one.isDead(),"dead");Order(gm,"kill 2000");Check(t.Npcs(20120).All(n=>n.isDead()),"all dead");
            Order(gm,"spawn_once 20121 1");var two=t.Npc(20121);Aim(gm,two);Order(gm,"delete");Pass(t,500,gm);Same(0,t.Npcs(20121).Count,"gone");
            Order(gm,"recall Player");Pass(t,500,p);Check(p.World.isInsideRadius2D(gm.World,300),"recalled");
            Order(gm,"teleport_character_to_menu Player 83400 147943 -3404");Pass(t,500,p);Check(p.World.isInsideRadius2D(83400,147943,0,300),"sent away");
            Order(gm,"goto_char_menu Player");Pass(t,500,gm);Check(gm.World.isInsideRadius2D(p.World,300),"followed");
        });
        Add("Admin","skills are taught, forgotten, borrowed and shown, and clan skills reach the members",()=>
        {
            var t=new TestWorld(_=>false);var gm=Staff(t,"Boss");var (chief,clan)=House(t,"Chief","Lions",8);var m=new Seat(t,"Member",80,Giran);Pass(t,1000,m);Enroll(t,chief,m);
            Aim(gm,m.World);Order(gm,"add_skill 1204 2");Same(2,m.World.getSkillLevel(1204),"wind walk");Order(gm,"remove_skill 1204");Same(0,m.World.getSkillLevel(1204),"gone");
            var before=new Dictionary<int,int>(gm.World.P.Learned);Order(gm,"add_skill 1068 3");Order(gm,"get_skills");Same(3,gm.World.getSkillLevel(1068),"borrowed");Order(gm,"reset_skills");Check(before.OrderBy(x=>x.Key).SequenceEqual(gm.World.P.Learned.OrderBy(x=>x.Key)),"given back");Same(3,m.World.getSkillLevel(1068),"the lender keeps his");
            var due=SkillTreeData.getInstance().getAllAvailableSkills(m.World,false,true,false).Select(x=>x.getId()).Order().ToArray();Check(due.Length>0,"something to learn");Order(gm,"give_all_skills");Check(due.All(m.World.P.Learned.ContainsKey),"everything of the class");Order(gm,"remove_all_skills");Same(0,m.World.P.Learned.Count,"nothing");
            Aim(gm,m.World);Order(gm,"add_clan_skill 370 1");Check(Said(gm,M.S1_IS_NOT_A_CLAN_LEADER),"needs the leader");
            Aim(gm,chief.World);double hp=chief.World.Stat("maxHp");chief.Packets.Clear();Order(gm,"add_clan_skill 370 3");Same(3,clan.PledgeSkills[370],"known to the clan");chief.Turn();Check(chief.GotEx(ServerPackets.PLEDGE_SKILL_LIST)&&Said(chief,M.THE_CLAN_SKILL_S1_HAS_BEEN_ADDED),"announced");
            Check(chief.World.Stat("maxHp")>hp,"works on the leader");clan.Reputation=5;clan.addReputationScore(-5);chief.Turn();Check(Said(chief,M.SINCE_THE_CLAN_REPUTATION_SCORE_HAS_DROPPED_TO_0_OR_LOWER_YOUR_CLAN_SKILL_S_WILL_BE_DE_ACTIVATED),"told");Same(hp,chief.World.Stat("maxHp"),"not without reputation");clan.addReputationScore(1);chief.Turn();Check(chief.World.Stat("maxHp")>hp,"back again");
            Aim(gm,m.World);Order(gm,"buff 1204 2");Check(m.World.isAffectedBySkill(1204),"blessed");string page=Sheet(gm,"getbuffs Member");Check(page.Contains("1204")&&!page.Contains("%buffs%"),"list");Check(Sheet(gm,$"viewskilleffects {m.World.ObjectId} 1204 2").Contains("runSpd")||gm.Page().Contains("Speed"),"inside");
            Order(gm,$"stopbuff {m.World.ObjectId} 1204");Check(!m.World.isAffectedBySkill(1204),"lifted");
        });
        Add("Admin","a clan leader buys clan skills with reputation from the clan master",()=>
        {
            var t=new TestWorld(_=>false);var (chief,clan)=House(t,"Chief","Lions",5);var p=chief.World;Pass(t,500,chief);
            var offer=SkillTreeData.getInstance().getAvailablePledgeSkills(clan).First();var npc=Put(t,30026,Giran,50);clan.Reputation=0;
            RequestAcquireSkill.Learn(p,npc,offer.getSkillId(),offer.getSkillLevel(),AcquireSkillType.PLEDGE);chief.Turn();Check(!clan.PledgeSkills.ContainsKey(offer.getSkillId())&&Said(chief,M.THE_ATTEMPT_TO_ACQUIRE_THE_SKILL_HAS_FAILED_BECAUSE_OF_AN_INSUFFICIENT_CLAN_REPUTATION_SCORE),"no reputation");
            clan.Reputation=offer.getLevelUpSp()+10;foreach(var i in offer.getRequiredItems())Give(chief,i.Id,i.Count);
            RequestAcquireSkill.Learn(p,npc,offer.getSkillId(),offer.getSkillLevel(),AcquireSkillType.PLEDGE);Same(offer.getSkillLevel(),clan.PledgeSkills.GetValueOrDefault(offer.getSkillId()),"learned");Same(10,clan.Reputation,"paid");
            foreach(var i in offer.getRequiredItems())Same(0L,Pack(chief).GetValueOrDefault(i.Id),"egg");
            Check(!SkillTreeData.getInstance().getAvailablePledgeSkills(clan).Any(s=>s.getSkillId()==offer.getSkillId()&&s.getSkillLevel()==1),"not offered twice");
        });
        Add("Admin","punishments gag, jail and ban, run out, and outlive a restart",()=>
        {
            var save=new WorldSave();var t=new TestWorld(_=>false,save);var gm=Staff(t,"Boss");var p=new Seat(t,"Rogue",40,Giran);var o=new Seat(t,"Other",40,Giran);Pass(t,1000,p,o);
            Check(Told(gm,"ban_char Nobody").Length>0&&Said(gm,M.S1_DOES_NOT_EXIST),"unknown name");Order(gm,"ban_chat Rogue");Same(PenaltyType.CHAT_BAN,save.Penalties.Single().Type,"kept");
            o.Packets.Clear();p.Packets.Clear();p.Send(ClientPackets.SAY2,"hello",0);Check(Said(p,M.CHATTING_IS_CURRENTLY_PROHIBITED)&&!o.Got(ServerPackets.SAY2),"gagged");Check(Told(gm,"ban_chat Rogue").Contains("already"),"once is enough");Order(gm,"unban_chat Rogue");Same(0,save.Penalties.Count,"forgiven");
            Order(gm,"punishment_add Rogue CHARACTER JAIL 5 Too loud");Pass(t,4000,p,o);Check(p.World.isInsideZone(HighFiveWorld.ZoneId.JAIL),"in jail");Check(!Invites(p,o)&&!Invites(o,p),"no parties behind bars");
            var again=System.Text.Json.JsonSerializer.Deserialize<WorldSave>(System.Text.Json.JsonSerializer.Serialize(save))!;Same("Too loud",again.Penalties.Single().Reason,"saved");
            t.Run(5*60000+5000);p.Turn();Check(!p.World.isInsideZone(HighFiveWorld.ZoneId.JAIL)&&save.Penalties.Count==0,"time served");Check(Invites(p,o),"free to ask");
            Order(gm,"punishment_add Rogue CHARACTER PARTY_BAN 0 Bot");Check(!Invites(p,o)&&Said(p,M.YOU_HAVE_BEEN_REPORTED_AS_AN_ILLEGAL_PROGRAM_USER_SO_PARTICIPATING_IN_A_PARTY_IS_NOT_ALLOWED),"no parties");Check(!Invites(o,p)&&Said(o,M.C1_HAS_BEEN_REPORTED_AS_AN_ILLEGAL_PROGRAM_USER_AND_CANNOT_JOIN_A_PARTY),"nor as a guest");
            Check(Told(gm,"punishment_add 127.0.0.1 IP BAN 0 x").Contains("local address"),"addresses");Order(gm,"ban_char Rogue");Check(p.World.Kicked&&Penalties.Barred("",p.World.ObjectId),"banned and out");
        });
        Add("Admin","petitions wait, are answered and rated",()=>
        {
            var save=new WorldSave();var t=new TestWorld(_=>false,save);var p=new Seat(t,"Asker",40,Giran);Pass(t,1000,p);
            p.Send(ClientPackets.REQUEST_PETITION,"Stuck in a wall",1);Check(Said(p,M.THERE_ARE_NO_GMS_CURRENTLY_VISIBLE_IN_THE_PUBLIC_LIST_AS_THEY_MAY_BE_PERFORMING_OTHER_FUNCTIONS_AT_THE_MOMENT),"nobody there");
            var gm=Staff(t,"Boss");Order(gm,"gmliston");p.Packets.Clear();p.Send(ClientPackets.REQUEST_PETITION,"Stuck in a wall",1);Check(Said(p,M.YOUR_PETITION_APPLICATION_HAS_BEEN_ACCEPTED_N_RECEIPT_NO_IS_S1),"filed");
            Check(Sheet(gm,"view_petitions").Contains("Asker"),"list");Check(Sheet(gm,"view_petition 1").Contains("Stuck in a wall"),"text");Order(gm,"accept_petition 1");Check(Petitions.Talking(p.World),"talk");
            gm.Packets.Clear();p.Send(ClientPackets.SAY2,"help",6);Check(Heard(gm).Contains("help"),"heard");p.Packets.Clear();gm.Send(ClientPackets.SAY2,"coming",7);Check(Heard(p).Contains("coming"),"answered");
            p.Packets.Clear();gm.Send(ClientPackets.REQUEST_PETITION_CANCEL);p.Turn();Check(!Petitions.Talking(p.World)&&Said(p,M.THIS_ENDS_THE_GM_PETITION_CONSULTATION_NPLEASE_GIVE_US_FEEDBACK_ON_THE_PETITION_SERVICE),"over");
            Check(p.Send(ClientPackets.REQUEST_PETITION_FEEDBACK,0,4,"thanks"),"rated");Same(("Asker","Boss",4,"thanks"),(save.Feedback[0].Name,save.Feedback[0].Staff,save.Feedback[0].Rate,save.Feedback[0].Text),"kept");
        });
        Add("Admin","the staff client sees status, clan, skills, quests, bag and warehouse of a player",()=>
        {
            var t=new TestWorld(_=>false);var gm=Staff(t,"Boss");var (p,clan)=House(t,"Chief","Lions");Pass(t,1000,p);Give(p,57,123);p.World.P.Warehouse.Add(1864,9);p.World.P.Stages[1]=2;
            byte[] View(int what,ServerPackets op){gm.Packets.Clear();Check(gm.Send(ClientPackets.REQUEST_GM_COMMAND,"Chief",what),op.ToString());return Last(gm,op);}
            var status=View(1,ServerPackets.GM_VIEW_CHARACTER_INFO);Same((p.World.X,p.World.Y,p.World.Z,p.World.ObjectId),(BitConverter.ToInt32(status,1),BitConverter.ToInt32(status,5),BitConverter.ToInt32(status,9),BitConverter.ToInt32(status,17)),"place and id");Check(gm.Got(ServerPackets.GM_HENNA_INFO),"symbols");
            // 25 ints and a name of 5 letters in front of the paperdoll of 26 places, three numbers each.
            Same(p.World.getLevel(),BitConverter.ToInt32(status,21+12+12),"level");
            var pledge=View(2,ServerPackets.GM_VIEW_PLEDGE_INFO);Same(clan.Id,BitConverter.ToInt32(pledge,1+12),"clan");
            var skills=View(3,ServerPackets.GM_VIEW_SKILL_INFO);Same(p.World.getAllSkills().Count,BitConverter.ToInt32(skills,13),"skills");Same(17+p.World.getAllSkills().Count*14,skills.Length,"skill rows");
            var quests=View(4,ServerPackets.GM_VIEW_QUEST_INFO);int open=BitConverter.ToInt16(quests,13);Same(15+8*open,quests.Length,"quest rows");Check(Enumerable.Range(0,open).Any(i=>(BitConverter.ToInt32(quests,15+8*i),BitConverter.ToInt32(quests,19+8*i))==(1,2)),"quest");
            var bag=View(5,ServerPackets.GM_VIEW_ITEM_LIST);Same(Pack(p).Items.Count,(int)BitConverter.ToInt16(bag,19),"items");
            var store=View(6,ServerPackets.GM_VIEW_WAREHOUSE_WITHDRAW_LIST);Same(1,(int)BitConverter.ToInt16(store,21),"stored");
            gm.Packets.Clear();Check(!gm.Send(ClientPackets.REQUEST_GM_COMMAND,"Nobody",1)||gm.Got(ServerPackets.ACTION_FAIL),"nobody");Check(!Obeyed(p,ClientPackets.REQUEST_GM_COMMAND,"Boss",1),"players see nothing");
        });
        Add("Admin","sights and marks are shown to everybody around and wiped off again",()=>
        {
            var t=new TestWorld(_=>false);var gm=Staff(t,"Boss");var p=new Seat(t,"Player",40,Giran);Order(gm,"hide off");Pass(t,1500,p,gm);Aim(gm,p.World);
            int stun=AbnormalVisualEffect.Masks["STUN"];Order(gm,"ave_abnormal STUN");Same(stun,p.World.Effects.VisualMask&stun,"on");Order(gm,"ave_abnormal STUN");Same(0,p.World.Effects.VisualMask&stun,"off");
            Order(gm,"bighead");Check(p.World.Effects.VisualMask!=0,"big head");Order(gm,"shrinkhead");Same(0,p.World.Effects.VisualMask,"small head");
            Order(gm,"para");Check(p.World.isParalyzed()&&p.World.isMovementDisabled(),"stone");Order(gm,"unpara");Check(!p.World.isParalyzed(),"flesh");Order(gm,"setteam blue");Same(Team.BLUE,p.World.getTeam(),"team");
            p.Packets.Clear();Order(gm,"earthquake 10 5");Check(p.Got(ServerPackets.EARTHQUAKE),"shakes");p.Packets.Clear();Order(gm,"atmosphere sky night 1");Check(p.Got(ServerPackets.SUNSET),"night");p.Packets.Clear();Order(gm,"play_sound B01_F");Check(p.Got(ServerPackets.PLAY_SOUND),"song");
            Order(gm,"invis");Pass(t,500,p);Check(!p.World.Visible.ContainsKey(gm.World),"unseen");Order(gm,"vis");Pass(t,500,p);Check(p.World.Visible.ContainsKey(gm.World),"seen");
        });
        Add("Admin","announcements greet everybody who enters and stay after a restart",()=>
        {
            var save=new WorldSave();var t=new TestWorld(_=>false,save);var gm=Staff(t,"Boss");var p=new Seat(t,"Player",40,Giran);Pass(t,1000,p);
            p.Packets.Clear();Order(gm,"announce Hear me");Check(Heard(p).Contains("Hear me"),"said");save.Announcements.Clear();
            Order(gm,"announces add NORMAL 0 0 1 Welcome home");Check(save.Announcements.Count<=1,"kept at most once");
            if(save.Announcements.Count==0)throw new InvalidDataException("not kept: "+Heard(gm)+gm.Page());
            var again=System.Text.Json.JsonSerializer.Deserialize<WorldSave>(System.Text.Json.JsonSerializer.Serialize(save))!;var next=new TestWorld(_=>false,again);var late=new Seat(next,"Late",40,Giran);late.Turn();Check(Heard(late).Contains("Welcome home"),"greeted");
        });
        Add("Admin","the server counts down to its end unless it is stopped",()=>
        {
            var t=new TestWorld(_=>false);var gm=Staff(t,"Boss");var p=new Seat(t,"Player",40,Giran);Pass(t,1000,p);p.Packets.Clear();
            t.W.Activate();Closing.Start(30,false);Pass(t,1500,p);Check(Said(p,M.THE_SERVER_WILL_BE_COMING_DOWN_IN_S1_SECOND_S_PLEASE_FIND_A_SAFE_PLACE_TO_LOG_OUT),"warned");Check(Closing.Abort()&&Closing.Left==null,"stopped");Pass(t,40_000,p);Check(!p.World.Kicked,"nothing happens");
            Closing.Start(5,false);Pass(t,8_000,p);Check(p.World.Kicked,"sent home");
        });
        Add("Admin","clans are founded, raised, handed over and dissolved",()=>
        {
            var t=new TestWorld(_=>false);var gm=Staff(t,"Boss");var a=new Seat(t,"First",40,Giran);var b=new Seat(t,"Second",40,Giran);Pass(t,1000,a,b);Aim(gm,a.World);
            Order(gm,"pledge create Tigers");var clan=a.World.getClan()!;Check(clan!=null&&a.World.isClanLeader(),"founded");Order(gm,"pledge setlevel 7");Same(7,clan!.Level,"level");Order(gm,"pledge rep 500");Same(500,clan.Reputation,"renown");
            Enroll(t,a,b);Check(Sheet(gm,"clan_info First").Contains("Tigers"),"info");Aim(gm,b.World);Order(gm,"clan_changeleader");Check(b.World.isClanLeader()&&!a.World.isClanLeader()&&clan.Founder==b.World.ObjectId,"handed over");
            Order(gm,"pledge dismiss");Check(a.World.getClan()==null&&b.World.getClan()==null&&t.W.Clans.Get(clan.Id)==null,"gone");
        });
        Add("Admin","quests of a player are listed, started, changed and removed",()=>
        {
            var t=new TestWorld(_=>false);var gm=Staff(t,"Boss");var p=new Seat(t,"Player",40,Giran);Pass(t,1000,p);var q=Quest.All.First(x=>x.Id==1);
            Order(gm,"setcharquest Player 1 state CREATE");Same(1,p.World.P.Stages[1],"started");Check(Sheet(gm,"charquestmenu Player 1").Contains(q.Name),"list");Order(gm,$"setcharquest Player {q.Name} cond 3");Same(3,p.World.P.Stages[1],"further");
            Order(gm,$"setcharquest Player {q.Name} state DELETE");Check(p.World.P.Stages.GetValueOrDefault(1)==0,"removed");Check(Sheet(gm,"quest_info "+q.Name).Contains(q.Name),"info");
        });
        Add("Admin","a shift-click shows a creature to the staff, whose buttons kill and delete it",()=>
        {
            foreach(bool field in new[]{true,false})
            {
                var t=TestWorld.With();var (gm,prey)=Hunter(t,80);gm.Hero.Progress.AccessLevel=100;HighFiveWorld.Npc n=field?prey:Put(t,20432,At(gm.World.X+40,gm.World.Y,gm.World.Z));Pass(t,1000,gm);
                Check(gm.World.isGM(),"staff");gm.Packets.Clear();void Click(byte shift)=>gm.Send(ClientPackets.ACTION,n.ObjectId,0,0,0,shift);
                Click(0);Check(!gm.Got(ServerPackets.NPC_HTML_MESSAGE),"a plain click shows nothing");gm.Packets.Clear();
                Click(1);var page=gm.Page();Check(page.Contains("admin_kill")&&page.Contains("admin_delete")&&page.Contains(n.getName())&&page.Contains($"{(int)n.getCurrentHp()}/{n.getMaxHp()}"),"page");
                Check(!System.Text.RegularExpressions.Regex.IsMatch(page,"%[a-z_0-9]+%"),"every place is filled");Check(gm.World.Aim()==n,"picked");
                string Press(string button){gm.Packets.Clear();gm.Send(ClientPackets.REQUEST_BYPASS_TO_SERVER,button);return gm.Page();}
                foreach(var what in new[]{"view","skills","aggrolist"}){var text=Press($"NpcViewMod {what} {n.ObjectId}");Check(text.Contains(n.getName())&&!System.Text.RegularExpressions.Regex.IsMatch(text,"%[a-zA-Z_]+%"),what);}
                if(n.T.Drops.Length>0)Check(Press($"NpcViewMod dropList DROP {n.ObjectId}").Contains("Chance:"),"drops");
                Check(Press("NpcViewMod view 12345")==""&&Press("NpcViewMod dropList DROP")=="","nonsense");
                if(field){Press("admin_delete");Pass(t,500,gm);Check(!gm.Game.OwnField.Any(m=>m.Id==n.ObjectId),"own creature deleted");continue;}
                Press("admin_kill");Pass(t,500,gm);Check(n.isDead(),"killed");
                var second=Put(t,20432,At(gm.World.X+40,gm.World.Y,gm.World.Z));
                Pass(t,1000,gm);n=second;Click(1);Press("admin_delete");Pass(t,500,gm);Check(!second.Present,"deleted");
            }
            var other=TestWorld.With();var guest=new Seat(other,"Guest",40,Giran);var folk=Put(other,20432,At(Giran.getX()+40,Giran.getY(),Giran.getZ()));Pass(other,1000,guest);guest.Packets.Clear();
            guest.Send(ClientPackets.ACTION,folk.ObjectId,0,0,0,(byte)1);guest.Send(ClientPackets.REQUEST_BYPASS_TO_SERVER,"NpcViewMod view "+folk.ObjectId);guest.Send(ClientPackets.REQUEST_BYPASS_TO_SERVER,"admin_kill");
            Check(!guest.Got(ServerPackets.NPC_HTML_MESSAGE)&&!folk.isDead(),"nothing for players");
        });
        Add("Dialogs","quests are offered by name, without their number",()=>
        {
            string Title(int id)=>Quest.All.First(q=>q.Id==id&&q.Name.StartsWith("Q")).Title;
            Same(("Guardian Of The Skies","Good Day To Fly"),(Title(699),Title(10273)),"titles");
            Check(Quest.All.All(q=>q.Title.Length>0&&!System.Text.RegularExpressions.Regex.IsMatch(q.Title,"^Q[0-9]")),"none keeps its number");
        });
        Add("Sight","people are shown from two parts of the world away at once, and again when a new place has loaded",()=>
        {
            // The part of the world that holds x 81920..83967 and its neighbours, as Java divides it.
            var t=TestWorld.With();var a=new Seat(t,"Anna",40,new Location(82000,148000,-3469));
            var far=Put(t,30080,new Location(85900,148000,-3469));var beyond=Put(t,30081,new Location(86100,148000,-3469));Pass(t,1000,a);
            Check(a.World.Visible.ContainsKey(far)&&!a.World.Visible.ContainsKey(beyond),"3900 away, but not 4100");
            a.Packets.Clear();a.Walk(new Location(84000,148000,-3469));t.Run(250);a.Turn();Check(a.Packets.Any(p=>p[0]==12&&BitConverter.ToInt32(p,1)==beyond.ObjectId),"shown on the next beat after the border");
            a.World.teleToLocation(new Location(82000,148000,-3469),0,null);Pass(t,1000,a);a.World.Arriving=true;
            bool Shown(){bool any=a.Packets.Any(p=>p[0]==12&&BitConverter.ToInt32(p,1)==far.ObjectId);a.Packets.Clear();return any;}
            a.Packets.Clear();a.Send(ClientPackets.APPEARING);Check(Shown(),"again when the client has arrived");a.Send(ClientPackets.APPEARING);Check(!Shown(),"but once");
        });
        Add("Admin","the staff trades with players, hidden or not, unless it refuses",()=>
        {
            var t=TestWorld.With();var at=new Location(82000,148000,-3469);var gm=Staff(t,"Boss",at:at);var p=new Seat(t,"Anna",40,at);Pass(t,1000,gm,p);
            Check(gm.World.Hiding&&gm.World.P.BlockAll,"hidden on arrival");
            Give(gm,1835,100);Give(p,57,5000);
            void Swap(Seat a,Seat b,string what)
            {
                long had=Has(p,1835),paid=Has(gm,57);
                a.Send(ClientPackets.TRADE_REQUEST,b.World.ObjectId);b.Send(ClientPackets.ANSWER_TRADE_REQUEST,1);Check(Barter.Of(a.World)==b.World,what+": open");
                gm.Send(ClientPackets.ADD_TRADE_ITEM,1,gm.World.P.Bag.Any(1835)!.Oid,10L);p.Send(ClientPackets.ADD_TRADE_ITEM,1,p.World.P.Bag.Any(57)!.Oid,100L);
                gm.Send(ClientPackets.TRADE_DONE,1);p.Send(ClientPackets.TRADE_DONE,1);
                Same((had+10,paid+100),(Has(p,1835),Has(gm,57)),what+": swapped");
            }
            Swap(gm,p,"hidden");Order(gm,"vis");Swap(p,gm,"asked by a player");Order(gm,"hide off");Swap(gm,p,"in the open");Swap(p,gm,"asked in the open");
            Order(gm,"silence");p.Send(ClientPackets.TRADE_REQUEST,gm.World.ObjectId);Check(!Barter.Busy(gm.World),"message refusal");Order(gm,"silence");
            p.World.P.BlockAll=true;gm.Send(ClientPackets.TRADE_REQUEST,p.World.ObjectId);p.Send(ClientPackets.TRADE_REQUEST,gm.World.ObjectId);Check(!Barter.Busy(gm.World)&&!Barter.Busy(p.World),"players keep their block");
        });
        Add("Sight","nothing is shown at the destination before the client has loaded it",()=>
        {
            var t=TestWorld.With();var from=new Location(82000,148000,-3469);var to=new Location(-186742,244167,2670);var a=new Seat(t,"Anna",40,from);
            var old=Put(t,30080,from);var there=Put(t,30081,to);Pass(t,1000,a);
            bool Got(int op,HighFiveWorld.Npc n)=>a.Packets.Any(p=>p[0]==op&&BitConverter.ToInt32(p,1)==n.ObjectId);
            a.Packets.Clear();a.World.Arriving=true;a.World.teleToLocation(to,0,null);Pass(t,2000,a);
            Check(Got(8,old),"the old place is cleared");Check(!a.Packets.Any(p=>p[0]==12),"no creature while loading");
            var late=Put(t,30082,to);Pass(t,1000,a);Check(!Got(12,late),"nor one that comes meanwhile");
            a.Packets.Clear();a.Send(ClientPackets.APPEARING);Check(Got(12,there)&&Got(12,late),"all once it has loaded");
            Check(a.Game.OwnField.Where(m=>m.Hp>0).All(m=>a.Packets.Any(p=>p[0]==12&&BitConverter.ToInt32(p,1)==m.Id)),"the own field too");
        });
        Add("Admin","a new password replaces the old one and leaves the characters and other accounts alone",()=>
        {
            string folder=Path.Combine(Path.GetTempPath(),"hf-password-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);
            try
            {
                var realm=new Realm(folder);Check(realm.Add("tester","secret123")&&realm.Add("second","another123"),"accounts");
                var m=new MemoryStream();var w=new BinaryWriter(m);w.Write(Encoding.Unicode.GetBytes("Kept\0"));foreach(int v in new[]{0,0,0,0,0,0,0,0,0,0,0,0})w.Write(v);m.Position=0;realm.Create("tester",new BinaryReader(m));
                string file=Path.Combine(folder,"accounts.json");
                realm=new Realm(folder);realm.Keep();byte[] old=File.ReadAllBytes(file);
                foreach(string bad in new[]{"short","seventeen-letters","with space","mật-khẩu-mới"})Check(realm.ChangePassword("tester",bad)==null,"refused "+bad);
                Check(realm.ChangePassword("nobody","changed456")==null&&old.SequenceEqual(File.ReadAllBytes(file)),"nothing written");
                string? backup=realm.ChangePassword("Tester","changed456");Check(backup!=null&&old.SequenceEqual(File.ReadAllBytes(backup)),"copy of the old file");
                realm=new Realm(folder);Check(realm.Verify("tester","changed456")&&!realm.Verify("tester","secret123")&&realm.Verify("second","another123"),"passwords");
                var before=System.Text.Json.Nodes.JsonNode.Parse(old)!;var after=System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllBytes(file))!;
                Check(after["tester"]!["Heroes"]!.AsArray().Count==1,"hero");
                foreach(string field in new[]{"Salt","Hash"}){Check(before["tester"]![field]!.ToJsonString()!=after["tester"]![field]!.ToJsonString(),"new "+field);after["tester"]![field]=before["tester"]![field]!.DeepClone();}
                Same(before.ToJsonString(),after.ToJsonString(),"the rest is untouched");
            }
            finally{Directory.Delete(folder,true);}
        });
        Add("Admin","offline characters are promoted, moved and repaired in the save",()=>
        {
            string folder=Path.Combine(Path.GetTempPath(),"hf-admin-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);
            try
            {
                var realm=new Realm(folder);Check(realm.Add("tester","secret123"),"account");
                var m=new MemoryStream();var w=new BinaryWriter(m);w.Write(Encoding.Unicode.GetBytes("Lost\0"));foreach(int v in new[]{0,0,0,0,0,0,0,0,0,0,0,0})w.Write(v);m.Position=0;Same(-1,Math.Min(-1,realm.Create("tester",new BinaryReader(m))),"made");
                var hero=realm.Heroes("tester").Single();Check(realm.Move("lost",1,2,3),"moved");hero=realm.Heroes("tester").Single();Same((1,2,3),(hero.X,hero.Y,hero.Z),"there");
                hero.Progress.Outfit(hero.Job);Check(realm.Repair("Lost")&&!realm.Heroes("tester").Single().Progress.Bag.Wearing.Any(),"undressed");Same(-84318,new Realm(folder).Heroes("tester").Single().X,"written");Check(!realm.Move("Nobody",1,1,1)&&realm.Promote("Lost",100),"names");
            }
            finally{Directory.Delete(folder,true);}
        });
    }
}
