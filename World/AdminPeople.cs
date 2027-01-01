namespace HighFiveWorld;
using System.Globalization;
using HighFiveQuests;
using M=SystemMessageId;
internal static partial class Admin
{
    const string LINK="<a action=\"bypass -h admin_";
    static readonly string[] sharing=["FINDERS KEEPERS","RANDOM","RANDOM INCLUDING SPOIL","BY TURN","BY TURN INCLUDING SPOIL"];
    const int SUPER_HASTE=7029,HORSE=106,BIKE=20001,CLAN_LEVELS=11,RENOWN_LEVEL=5;

    /// <summary>Looking after single characters, their animals and their clans.</summary>
    static void People(Register On)
    {
        On("current_player",null,c=>Describe(c.GM,c.GM,"charinfo.htm"));
        On("character_info",null,c=>
        {
            if((c.Arg(1) is {} name?World.getPlayer(name)??c.Target:c.Target) is not {} p)return c.Tell(M.INVALID_TARGET);
            c.GM.setTarget(p);return Describe(c.GM,p,"charinfo.htm");
        });
        On("edit_character",null,c=>(c.Arg(1) is {} name?World.getPlayer(name):c.Target) is not {} p?c.Tell(M.INVALID_TARGET):Describe(c.GM,p,"charedit.htm"));
        On("character_list show_characters",null,c=>
        {
            var (rows,pager)=Page(World.getPlayers().ToArray(),20,c.Named("page")!=null?c.Page:c.Int(1)??0,"bypass -h admin_show_characters");
            return c.Show("charlist.htm",("players",string.Concat(rows.Select(Row))),("pages",pager));
        });
        On("find_character","Usage: //find_character <character_name>",c=>
        {
            const int MOST=20;
            if(c.Arg(1) is not {} part)return false;
            var found=World.getPlayers().Where(p=>p.getName().Contains(part,StringComparison.OrdinalIgnoreCase)).ToArray();
            return c.Show("charfind.htm",("results",string.Concat(found.Take(MOST).Select(Row))),("number",found.Length>MOST?" more than 20":found.Length),
                ("end",found.Length>MOST?"s.<br>Please refine your search to see all of the results.":found.Length==1?".":found.Length==0?"s. Please try again.":"s."));
        });
        On("find_account","Usage: //find_account <player_name>",c=>
        {
            if(c.Arg(1) is not {} name||World.getPlayer(name) is not {} p)return false;
            var realm=GameWorld.Current.Realm;
            return c.Show("accountinfo.htm",("account",realm?.NameOfAccount(p.ObjectId)??""),("player",p.getName()),("characters",string.Join("<br1>",realm?.AccountOf(p.ObjectId).Select(h=>h.Name)??[])));
        });
        On("setpk","Usage: //setpk <pk_count>",c=>Alter(c,(p,v)=>
        {
            p.P.PkKills=v;p.broadcastUserInfo();p.sendMessage("A GM changed your PK count to "+v);c.GM.sendMessage(p.getName()+"'s PK count changed to "+v);
        }));
        bool Karma(Call c,int v)
        {
            if(c.Target is not {} p)return false;
            if(v<0){c.GM.sendMessage("You must enter a value for karma greater than or equal to 0.");return true;}
            int old=p.getKarma();p.setKarma(v);p.sendPacket(new SystemMessage(M.YOUR_KARMA_HAS_BEEN_CHANGED_TO_S1).addInt(v));
            c.GM.sendMessage($"Successfully Changed karma for {p.getName()} from ({old}) to ({v}).");return true;
        }
        On("nokarma",null,c=>Karma(c,0));
        On("setkarma","Usage: //setkarma <new_karma_value>",c=>c.Int(1) is {} v&&Karma(c,v));
        On("setfame","Usage: //setfame <new_fame_value>",c=>Alter(c,(p,v)=>
        {
            if(!PlayerConfig.FAME_SYSTEM_ENABLED){c.GM.sendMessage("Fame system is not enabled on the server!");return;}
            p.setFame(v);p.broadcastUserInfo();p.sendMessage("A GM changed your Reputation points to "+v);c.GM.sendMessage(p.getName()+"'s Fame changed to "+v);
        }));
        On("setclass","Usage: //setclass <valid_new_classid>",c=>
        {
            if(c.Count==0)return c.Show("setclass/human_fighter.htm");
            if(c.Int(1) is not {} id||!Enum.IsDefined((PlayerClass)id)||!Realm.Jobs.ContainsKey(id)&&PlayerClasses.NameOf(id).StartsWith("Class ",StringComparison.Ordinal))return false;
            if(c.Target is not {} p)return c.Tell(M.INVALID_TARGET);
            if(p.getClassId()==id)return false;
            var race=p.getRace();bool mage=p.isMageClass();
            p.setPlayerClass(id);if(!p.isSubClassActive())p.setBaseClass(id);
            // The class of a Kamael belongs to its sex.
            int sex=p.getRace()!=Race.KAMAEL?-1:id switch{123 or 125 or 127 or 128 or 131 or 132=>0,124 or 126 or 129 or 130 or 133 or 134=>1,_=>-1};
            bool turned=sex>=0&&p.Session.Self.Sex!=sex;if(turned)p.Recast+=h=>h with{Sex=sex};
            if(turned||race!=p.getRace()||race is Race.HUMAN or Race.ORC&&mage!=p.isMageClass())NewLooks(p);
            p.sendMessage($"A GM changed your class to {p.getClassName()}.");p.broadcastUserInfo();
            c.GM.sendMessage($"{p.getName()} is a {p.getClassName()}.");return true;
        });
        On("settitle","You need to specify the new title.",c=>
        {
            const int LONGEST=16;
            if(c.Rest.Length==0)return false;
            if(c.Target is not {} p)return c.Tell(M.INVALID_TARGET);
            p.P.Title=c.Rest.Length>LONGEST?c.Rest[..LONGEST]:c.Rest;p.sendMessage("Your title has been changed by a GM");p.broadcastUserInfo();return true;
        });
        On("setcolor","You need to specify a valid new color.",c=>Paint(c,(p,v)=>{p.P.NameColor=v;p.sendMessage("Your name color has been changed by a GM");}));
        On("settcolor","You need to specify a valid new color.",c=>Paint(c,(p,v)=>{p.P.TitleColor=v;p.sendMessage("Your title color has been changed by a GM");}));
        On("setnoble",null,c=>
        {
            if(c.GM.getTarget()!=null&&c.Target==null)return c.Tell(M.INVALID_TARGET);
            var p=TargetOrSelf(c);p.setNoble(!p.isNoble());
            if(p!=c.GM)c.Say("You've changed nobless status of: "+p.getName());
            p.sendMessage("GM changed your nobless status!");return true;
        });
        On("set_hp","Usage: //set_hp 1000",c=>Fill(c,(who,v)=>who.setCurrentHp(Math.Clamp(v,0,who.getMaxHp()))));
        On("set_mp","Usage: //set_mp 1000",c=>Fill(c,(who,v)=>who.setCurrentMp(Math.Clamp(v,0,who.getMaxMp()))));
        On("remove_clan_penalty","Usage: //remove_clan_penalty join|create charname",c=>
        {
            // One date covers leaving and founding a clan here.
            if(c.Count!=2||!(c.Arg(1)!.equalsIgnoreCase("join")||c.Arg(1)!.equalsIgnoreCase("create")))return false;
            string name=c.Arg(2)!;
            var progress=World.getPlayer(name)?.P??GameWorld.Current.Realm?.Everyone.FirstOrDefault(h=>h.Name.equalsIgnoreCase(name))?.Progress;
            if(progress==null){c.GM.sendPacket(new SystemMessage(M.S1_DOES_NOT_EXIST).addString(name));return true;}
            progress.NoClanUntil=progress.NoNewClanUntil=0;GameWorld.Current.SaveRequested=true;return c.Say("Clan penalty successfully removed to character: "+name);
        });

        // Animals and servitors
        On("fullfood",null,c=>{if(c.GM.getTarget() is not Pet pet)return c.Tell(M.INVALID_TARGET);pet.Feed(pet.MaxFed);pet.broadcastStatusUpdate();return true;});
        On("summon_info",null,c=>c.GM.getTarget() is Summon s?Describe(c.GM,s):c.Say("Invalid target."));
        On("unsummon",null,c=>{if(c.GM.getTarget() is not Summon s)return c.Say("Usable only with Pets/Summons");s.Unsummon();return true;});
        On("summon_setlvl","Usage: //summon_setlvl <level>",c=>
        {
            if(c.GM.getTarget() is not Pet pet)return c.Say("Usable only with Pets");
            if(c.Int(1) is not {} level||level<pet.Kind.MinLevel||level>pet.Kind.MaxLevel)return false;
            pet.Record.Xp=pet.Kind.XpFor(level);pet.Settle(true);pet.Publish();return true;
        });
        On("show_pet_inv",null,c=>
        {
            if((c.Int(1) is {} owner?World.getPlayer(owner)?.Beast:c.GM.getTarget()) is not Pet pet)return c.Say("Usable only with Pets");
            c.GM.Post(StaffView.Bag(pet.getName(),pet.Record.Items.Items,PetBag.SLOTS));return true;
        });
        On("ride_wyvern ride_strider ride_wolf",null,c=>
        {
            var p=TargetOrSelf(c);if(p.isMounted()||p.hasSummon())return c.Say("Target already have a summon.");
            p.mount(c.Name switch{"ride_wyvern"=>12621,"ride_strider"=>12526,_=>16041},0,false);return true;
        });
        On("ride_horse ride_bike",null,c=>
        {
            var p=TargetOrSelf(c);if(p.isMounted()||p.hasSummon())return c.Say("Target already have a summon.");
            if(p.isTransformed())return c.Tell(M.YOU_ALREADY_POLYMORPHED_AND_CANNOT_POLYMORPH_AGAIN);
            Shape(p,c.Name=="ride_horse"?HORSE:BIKE);return true;
        });
        On("unride unride_wyvern unride_strider unride_wolf",null,c=>{var p=TargetOrSelf(c);if(p.getTransformationId() is HORSE or BIKE)p.untransform();else p.dismount();return true;});

        // Life and death
        On("heal","Incorrect target/radius specified.",c=>
        {
            WorldObject? on=c.Aim??c.GM;
            if(c.Arg(1) is {} name)
            {
                if(World.getPlayer(name) is {} p)on=p;
                else if(c.Int(1) is >0 and var radius){Cure(c.GM);World.forEachVisibleObjectInRange<Creature>(c.GM,radius,Cure);return c.Say($"Healed within {radius} unit radius.");}
                else return false;
            }
            if(on is not Creature who)return c.Tell(M.INVALID_TARGET);
            Cure(who);return true;
        });
        On("res","Enter a valid player name or radius.",c=>
        {
            WorldObject on=c.GM.getTarget()??c.GM;
            if(c.Arg(1) is {} name)
            {
                if(World.getPlayer(name) is {} p)on=p;
                else if(c.Int(1) is >0 and var radius){Raise(c.GM);World.forEachVisibleObjectInRange<Player>(c.GM,radius,Raise);return c.Say($"Resurrected all players within a {radius} unit radius.");}
                else return false;
            }
            if(on is Creature who)Raise(who);
            return true;
        });
        On("res_monster","Enter a valid radius.",c=>
        {
            if(c.Count>0)
            {
                if(c.Int(1) is not (>0 and var radius))return false;
                World.forEachVisibleObjectInRange<Creature>(c.GM,radius,who=>{if(who is not Player)Raise(who);});
                return c.Say($"Resurrected all non-players within a {radius} unit radius.");
            }
            if(c.GM.getTarget() is not Creature on||on is Player)return c.Tell(M.INVALID_TARGET);
            Raise(on);return true;
        });
        On("kill kill_monster","Usage: //kill <player_name | radius>",c=>
        {
            if(c.Arg(1) is {} name)
            {
                var around=World.getPlayer(name);
                if(around!=null&&c.Count==1){Slay(c.GM,around);return true;}
                if(c.Int(around==null?1:2) is not (>0 and var radius))return around!=null&&c.Say("Invalid radius.");
                World.forEachVisibleObjectInRange<Creature>(around??c.GM,radius,who=>{if(who!=c.GM)Slay(c.GM,who);});
                if(around==null)foreach(var prey in c.GM.Session.Field(c.GM,radius).ToArray())Slay(c.GM,prey);
                return c.Say($"Killed all characters within a {radius} unit radius.");
            }
            if(c.Aim is not Creature on)return c.Tell(M.INVALID_TARGET);
            Slay(c.GM,on);return true;
        });
        On("kill_menu",null,c=>
        {
            if(c.Aim is not Creature on)return c.Tell(M.INVALID_TARGET);
            Slay(c.GM,on);return c.Show(on is Player?"charmanage.htm":"main_menu.htm");
        });
        On("char_manage",null,c=>c.Show("charmanage.htm"));
        On("kick","Usage: //kick <player_name>",c=>{if(c.Arg(1) is not {} name)return false;Kick(c,name,true);return true;});
        On("kick_menu",null,c=>{if(c.Arg(1) is {} name)Kick(c,name,false);return c.Show("charmanage.htm");});
        On("kick_non_gm",null,c=>
        {
            var gone=World.getPlayers().Where(p=>!p.isGM()).ToArray();foreach(var p in gone)Access.Kick(p);
            return c.Say($"Kicked {gone.Length} players.");
        });
        On("character_disconnect",null,c=>
        {
            if(c.Target is not {} p)return c.Tell(M.INVALID_TARGET);
            if(p==c.GM)return c.Say("You cannot logout your own character.");
            Access.Kick(p);return c.Say($"Character {p.getName()} disconnected from server.");
        });

        // Strength
        On("add_level",null,c=>
        {
            if(c.Int(1) is not {} by)return c.Say("Wrong Number Format");
            if(c.GM.getTarget() is Pet pet){pet.Record.Xp=pet.Kind.XpFor(Math.Clamp(pet.getLevel()+by,pet.Kind.MinLevel,pet.Kind.MaxLevel));pet.Settle(true);pet.Publish();return true;}
            if(c.Target is not {} p)return c.Tell(M.INVALID_TARGET);
            Raise(p,Math.Clamp(p.getLevel()+by,1,Top(p)));return true;
        });
        On("set_level",null,c=>
        {
            if(c.Target is not {} p)return c.Tell(M.THAT_IS_AN_INCORRECT_TARGET);
            if(c.Int(1) is not {} level||level<1||level>Top(p))return c.Say($"You must specify level between 1 and {Top(p)}.");
            long change=Raise(p,level);
            if(change!=0)c.Say(change>0?$"Added {change} exp.":$"Removed {-change} exp.");
            return true;
        });
        On("add_exp_sp add_exp_sp_to_character","Usage: //add_exp_sp exp sp",c=>Experience(c,1));
        On("remove_exp_sp","Usage: //remove_exp_sp exp sp",c=>Experience(c,-1));
        On("invul",null,c=>Guard(c,c.GM));
        On("setinvul",null,c=>c.Target is {} p?Guard(c,p):c.Say("You must target a player."));
        On("gmspeed","//gmspeed [0...10]",c=>
        {
            if(GeneralConfig.USE_SUPER_HASTE_AS_GM_SPEED){Admin.Run(c.GM,"admin_superhaste "+c.Arg(1));return true;}
            if(!double.TryParse(c.Arg(1),NumberStyles.Float,CultureInfo.InvariantCulture,out double v)||!(v is >=0 and <=10))return false;
            var who=c.GM.getTarget() as Creature??c.GM;who.Effects.Haste=v>0?v:1;
            if(who is Player p){p.Changed();p.broadcastUserInfo();}else GameWorld.Current.Reshow(who);
            return c.Say($"[{who.getName()}] speed is [{(v*100).ToString(CultureInfo.InvariantCulture)}]% fast.");
        });
        On("superhaste speed","Usage: //superhaste <Effect level (0-4)> <Time in seconds>",c=>
        {
            if(c.Int(1) is not {} level)return false;
            c.GM.stopSkillEffects(level==0?SkillFinishType.REMOVED:SkillFinishType.NORMAL,SUPER_HASTE);
            if(level is >=1 and <=4)SkillData.getInstance().getSkill(SUPER_HASTE,level)?.applyEffects(c.GM,c.GM,true,Math.Max(0,c.Int(2)??0));
            c.GM.Changed();return true;
        });
        On("superhaste_menu speed_menu",null,c=>c.Show("gm_menu.htm"));
        On("transform_menu",null,c=>c.Show("transform.htm"));
        On("transform","Usage: //transform <id>",c=>
        {
            if(c.Target is not {} p)return c.Tell(M.INVALID_TARGET);
            if(c.GM.Sitting)return c.Tell(M.YOU_CANNOT_TRANSFORM_WHILE_SITTING);
            if(p.isTransformed()){if(c.Count>0)return c.Tell(M.YOU_ALREADY_POLYMORPHED_AND_CANNOT_POLYMORPH_AGAIN);p.untransform();return true;}
            if(p.isInsideZone(ZoneId.WATER))return c.Tell(M.YOU_CANNOT_POLYMORPH_INTO_THE_DESIRED_FORM_IN_WATER);
            if(p.isMounted())return c.Tell(M.YOU_CANNOT_POLYMORPH_WHILE_RIDING_A_PET);
            if(c.Count!=1||c.Int(1) is not (>0 and var id))return false;
            Shape(p,id);return true;
        });
        On("untransform",null,c=>
        {
            if((c.GM.getTarget()??c.GM) is not Player p||!p.isTransformed())return c.Tell(M.INVALID_TARGET);
            p.untransform();return true;
        });

        On("target","Please specify correct name.",c=>
        {
            if(c.Rest.Length==0)return false;
            if(World.getPlayer(c.Rest) is not {} p)return c.Say($"Player {c.Rest} not found");
            c.GM.setTarget(p);return true;
        });
        On("targetsay","Usage: //targetsay <text>",c=>
        {
            if(c.Rest.Length==0)return false;
            if(c.GM.getTarget() is not Creature who||who.isDoor())return c.Tell(M.INVALID_TARGET);
            who.broadcastPacket(new RawPacket(Wired.Plain(ServerPackets.SAY2,who.ObjectId,who is Player?0:22,who.getName(),-1,c.Rest)));return true;
        });
        On("changelvl","Usage: //changelvl <target_new_level> | <player_name> <new_level>",c=>
        {
            if(c.Int(Math.Max(1,c.Count)) is not {} level||c.Count>2)return false;
            if(Access.Known(level)==null)return c.Say($"You are trying to set unexisting access level: {level} please try again with a valid one!");
            // Nobody hands out more than what is their own.
            if(level>c.GM.P.AccessLevel)return c.Say("You don't have the access rights to use this command!");
            var p=c.Count==1?c.Target:World.getPlayer(c.Arg(1)!);
            if(p==null)return c.Count==1?c.Tell(M.INVALID_TARGET):c.Say(GameWorld.Current.Realm?.Promote(c.Arg(1)!,level)==true?"Character's access level is now set to "+level:"Character not found or access level unaltered.");
            p.P.AccessLevel=level;GameWorld.Current.SaveRequested=true;
            if(level<0){p.sendMessage("Your character has been banned. Bye.");Access.Kick(p);return true;}
            var made=Access.Of(p);Access.Colour(p);p.Changed();p.broadcastUserInfo();
            p.sendMessage($"Your access level has been changed to {made.Name} ({made.Id}).");
            c.GM.sendMessage($"{p.getName()}'s access level has been changed to {made.Name} ({made.Id}).");return true;
        });

        // Parties and clans
        On("partyinfo",null,c=>
        {
            if(((c.Arg(1) is {} name?World.getPlayer(name):null)??c.Target) is not {} p)return c.Tell(M.INVALID_TARGET);
            if(p.getParty() is not {} party)return c.Say(p.getName()+" is not in a party.");
            string Cell(int width,string text,string more=" align=center")=>$"<td width={width}{more}>{text}</td>";
            string Head(string text)=>$"<font color=\"LEVEL\">{text}</font>";
            var rows=party.getMembers().Select((m,i)=>$"<tr><td><table width=290 border=0 {(i%2==0?"bgcolor=000000 ":"")}cellpadding=2><tr>"+Cell(30,m.getLevel().ToString())+Cell(20,party.isLeader(m)?"<img src=\"L2UI_CH3.party_leadericon\" width=12 height=12>":"")
                +Cell(110,$"{LINK}character_info {m.getName()}\">{m.getName()}</a>","")+Cell(110,m.getClassName())+"</tr></table></td></tr>");
            return c.Show("partyinfo.htm",("player",p.getName()),
                ("party_loot",$"<tr><td><table width=290 border=0 cellpadding=0 bgcolor=000000><tr><td align=center>{Head("Loot:")} {sharing[Math.Clamp(party.Inner.Distribution,0,sharing.Length-1)]}</td></tr></table></td></tr>"),
                ("party","<tr><td><table width=290 border=0 cellpadding=2 bgcolor=333333><tr>"+Cell(30,Head("Lvl"))+Cell(20,"")+Cell(110,Head("Name"),"")+Cell(110,Head("Class"))+"</tr></table></td></tr>"+string.Concat(rows)),
                ("recall_party",Button("Recall Party","recall_party_menu "+p.getName(),80,27)));
        });
        On("clan_info",null,c=>
        {
            if(Whom(c) is not {} p)return true;
            if(p.getClan() is not {} clan)return c.Tell(M.THE_TARGET_MUST_BE_A_CLAN_MEMBER);
            return c.Show("claninfo.htm",("clan_name",clan.Name),("clan_leader",clan.getLeaderName()),("clan_level",clan.Level),
                ("clan_has_castle",clan.Castle>0?CastleManager.getInstance().getCastleById(clan.Castle)!.getName():"No"),
                ("clan_has_clanhall",clan.Hideout>0?ClanHallTable.getInstance().Everything.FirstOrDefault(h=>h.getId()==clan.Hideout)?.getName()??"No":"No"),
                ("clan_has_fortress",clan.Fort>0?FortManager.getInstance().getFortById(clan.Fort)!.getName():"No"),
                ("clan_points",clan.Reputation),("clan_players_count",Clans.CountMembers(clan.Id)),("clan_ally",clan.AllyId>0?clan.AllianceName??"":"Not in ally"),
                ("current_player_objectId",p.ObjectId),("current_player_name",p.getName()));
        });
        On("clan_changeleader",null,c=>
        {
            if(Whom(c) is not {} p)return true;
            if(p.getClan() is not {} clan)return c.Tell(M.THE_TARGET_MUST_BE_A_CLAN_MEMBER);
            if(p.P.AcademyMember){p.sendPacket(M.THAT_PRIVILEGE_CANNOT_BE_GRANTED_TO_A_CLAN_ACADEMY_MEMBER);return true;}
            if(p.isClanLeader())return true;
            Clans.Succeed(clan,p.ObjectId);GameWorld.Current.SaveRequested=true;return c.Say($"{p.getName()} leads the clan {clan.Name} now.");
        });
        On("clan_show_pending",null,c=>c.Show("clanchanges.htm",("data",string.Concat(Clans.All.Where(x=>x.Successor>0).Select(x=>
            $"<tr><td>{x.Name}</td><td>{HighFiveWorld.People.NameOf(x.Successor)}</td><td>{LINK}clan_force_pending {x.Id}\">Force</a></td></tr>")))));
        On("clan_force_pending",null,c=>
        {
            if(c.Int(1) is not {} id||Clans.Get(id) is not {Successor:>0} clan)return true;
            Clans.Succeed(clan,clan.Successor);GameWorld.Current.SaveRequested=true;return c.Say("Task have been forcely executed.");
        });
        On("pledge",null,c=>{if(!Pledge(c))return true;return c.Show("game_menu.htm");});
    }
    static ClanRegistry Clans=>GameWorld.Current.Clans;
    /// <summary>One line about a character, leading to its page.</summary>
    static string Row(Player p)=>$"<tr><td width=80>{LINK}character_info {p.getName()}\">{p.getName()}</a></td><td width=110>{p.getClassName()}</td><td width=40>{p.getLevel()}</td></tr>";
    static bool Describe(Player gm,Player p,string page)
    {
        var realm=GameWorld.Current.Realm;var level=Access.Of(p);int load=GearLoad(p),most=p.getMaxLoad();
        return Show(gm,page,("name",p.getName()),("level",p.getLevel()),("clan",p.getClan() is {} c?$"{LINK}clan_info {p.ObjectId}\">{c.Name}</a>":"null"),("xp",p.getExp()),("sp",p.getSp()),("class",p.getClassName()),
            ("ordinal",p.getClassId()),("classid",p.getPlayerClass()),("baseclass",PlayerClasses.NameOf(p.getBaseClass())),("x",p.X),("y",p.Y),("z",p.Z),("heading",p.Heading),
            ("currenthp",(int)p.getCurrentHp()),("maxhp",p.getMaxHp()),("karma",p.getKarma()),("currentmp",(int)p.getCurrentMp()),("maxmp",p.getMaxMp()),("pvpflag",p.getPvpFlag()),("currentcp",p.getMaxCp()),("maxcp",p.getMaxCp()),
            ("pvpkills",p.getPvpKills()),("pkkills",p.getPkKills()),("currentload",load),("maxload",most),("percent",(most>0?100d*load/most:0).ToString("0.00",CultureInfo.InvariantCulture)),
            ("patk",p.getPAtk()),("matk",p.getMAtk()),("pdef",p.getPDef()),("mdef",p.getMDef()),("accuracy",(int)p.Stat("accCombat")),("evasion",(int)p.Stat("rEvas")),("critical",(int)p.Stat("critRate")),
            ("runspeed",(int)p.getRunSpeed()),("patkspd",p.getPAtkSpd()),("matkspd",p.getMAtkSpd()),("access",$"{level.Id} ({level.Name})"),("account",realm?.NameOfAccount(p.ObjectId)??""),
            ("ip","N/A"),("protocol","N/A"),("hwid","Unknown"),("ai",p.isAttackingNow()?"ATTACK":p.isCastingNow()?"CAST":p.isMoving()?"MOVE_TO":p.Sitting?"REST":"ACTIVE"),("autoplay",""),
            ("inst",p.getInstanceId()>0?$"<tr><td>InstanceId:</td><td>{LINK}instance_spawns {p.getInstanceId()}\">{p.getInstanceId()}</a></td></tr>":""),("noblesse",p.isNoble()?"Yes":"No"));
    }
    static int GearLoad(Player p)=>(int)Math.Min(int.MaxValue,p.P.Bag.Weight);
    static bool Describe(Player gm,Summon s)
    {
        string owner=s.Owner.getName();var pet=s as Pet;
        return Show(gm,"petinfo.htm",("name",s.getName().Length>0?s.getName():"N/A"),("level",s.getLevel()),("exp",s.Experience.Now),("owner",$"{LINK}character_info {owner}\">{owner}</a>"),("class",s.GetType().Name),
            ("ai",s.getAI().getIntention()),("hp",$"{(int)s.getCurrentHp()}/{s.getMaxHp()}"),("mp",$"{(int)s.getCurrentMp()}/{s.getMaxMp()}"),("karma",0),("race",s.T.Race),
            ("inv",pet!=null?$"{LINK}show_pet_inv {s.Owner.ObjectId}\">view</a>":"none"),("food",pet!=null?$"{pet.Fed}/{pet.MaxFed}":"N/A"),("load",pet!=null?$"{pet.Burden}/{pet.MaxBurden}":"N/A"));
    }
    static bool Alter(Call c,Action<Player,int> change)
    {
        if(c.Int(1) is not (>=0 and var v))return false;
        if(c.Target is not {} p)return c.Tell(M.INVALID_TARGET);
        change(p,v);return true;
    }
    static bool Paint(Call c,Action<Player,int> change)
    {
        if(!int.TryParse(c.Arg(1),NumberStyles.HexNumber,CultureInfo.InvariantCulture,out int v)||v is <0 or >0xFFFFFF)return false;
        if(c.Target is not {} p)return c.Tell(M.INVALID_TARGET);
        change(p,v);p.Changed();p.broadcastUserInfo();return true;
    }
    static bool Fill(Call c,Action<Creature,double> change)
    {
        if(!double.TryParse(c.Arg(1),NumberStyles.Float,CultureInfo.InvariantCulture,out double v)||!double.IsFinite(v))return false;
        if(c.Aim is not Creature who)return c.Tell(M.INVALID_TARGET);
        change(who,v);who.broadcastStatusUpdate();(who as Player)?.Changed();return true;
    }
    static void Cure(Creature who)
    {
        if(who.isDead())return;
        who.setCurrentHpMp(who.getMaxHp(),who.getMaxMp());who.broadcastStatusUpdate();
        if(who is Player p)p.updateUserInfo();
    }
    static void Raise(Creature who)
    {
        if(!who.isDead())return;
        if(who is Player p)p.doRevive(100);else if(who is Pet pet)pet.Revive(100);else who.doRevive();
    }
    static void Slay(Player gm,Creature who)
    {
        if(who.isDead())return;
        if(who is Player p&&!p.isGM())p.stopAllEffects();
        bool safe=who is not Player&&who.isInvul();if(safe)who.setInvul(false);
        who.reduceCurrentHp(who.getMaxHp()*(who is Npc {Champion:true}?Math.Max(1,ChampionMonstersConfig.CHAMPION_HP):1)+((who as Player)?.getMaxCp()??0)+1,gm,null);
        if(safe)who.setInvul(true);
    }
    static void Kick(Call c,string name,bool quiet)
    {
        if(World.getPlayer(name) is {} p){Access.Kick(p);c.Say($"You kicked {p.getName()} from the game.");}
        else if(!quiet)c.GM.sendMessage($"Player {name} was not found in the game.");
    }
    static int Top(Player p)=>p.isSubClassActive()?Math.Min(PlayerConfig.MAX_SUBCLASS_LEVEL,Realm.Data.MaxLevel):Realm.Data.MaxLevel;
    /// <summary>Brings a character to a level. Returns the change of experience.</summary>
    static long Raise(Player p,int level)
    {
        long change=p.getLevel()==level?0:Realm.Data.ExpForLevel(level)-p.getExp();
        if(change!=0)p.addExpAndSp(change,0);
        Cure(p);p.broadcastUserInfo();return change;
    }
    static bool Experience(Call c,int sign)
    {
        if(c.Target is not {} p)return c.Tell(M.INVALID_TARGET);
        bool fine=c.Count==2&&c.Long(1) is >=0&&c.Long(2) is >=0;
        if(fine&&(c.Long(1)>0||c.Long(2)>0))
        {
            long xp=c.Long(1)!.Value,sp=Math.Min(c.Long(2)!.Value,int.MaxValue);bool add=sign>0;
            p.sendMessage($"Admin is {(add?"adding":"removing")} you {xp} xp and {sp} sp.");
            long most=Realm.Data.ExpForLevel(Top(p)+1)-1;
            p.addExpAndSp((add?Math.Clamp(xp,0,Math.Max(0,most-p.getExp())):-Math.Min(xp,p.getExp())),add?Math.Min(sp,int.MaxValue-p.getSp()):-Math.Min(sp,p.getSp()));
            p.broadcastUserInfo();
            c.Say(add?$"Added {xp} xp and {sp} sp to {p.getName()}.":$"Removed {xp} xp and {sp} sp from {p.getName()}.");
        }
        c.Show("expsp.htm",("name",p.getName()),("level",p.getLevel()),("xp",p.getExp()),("sp",p.getSp()),("class",p.getClassName()));
        return fine||c.Count==0;
    }
    static bool Guard(Call c,Player p)
    {
        bool safe=!p.isInvul();p.setInvul(safe);string now=safe?"invulnerable.":"mortal.";
        Access.Note(p,"You are now "+now);
        return p==c.GM||c.Say($"You made {p.getName()} {now}");
    }
    /// <summary>A moment in another shape makes the client load the new looks.</summary>
    static void NewLooks(Player p)=>ThreadPool.schedule(()=>{if(p.Present&&!p.isTransformed()){p.transform(HORSE);ThreadPool.schedule(()=>{if(p.getTransformationId()==HORSE)p.untransform();},300);}},300);
    static void Shape(Player p,int id){if(p.transform(id))p.broadcastUserInfo();}
    /// <summary>//pledge. True when the menu is to follow.</summary>
    static bool Pledge(Call c)
    {
        var p=TargetOrSelf(c);string? what=c.Arg(2);
        if(c.Arg(1) is not {} action)return c.Say("Not allowed Action on Clan");
        if(action!="create"&&!p.isClanLeader()){c.GM.sendPacket(new SystemMessage(M.S1_IS_NOT_A_CLAN_LEADER).addString(p.getName()));return true;}
        switch(action)
        {
            case "create":
                if(what==null)return c.Say("Please, enter clan name.");
                long until=p.P.NoNewClanUntil;p.P.NoNewClanUntil=0;
                if(Clans.Create(p.Q,what)){p.Changed();GameWorld.Current.SaveRequested=true;c.Say($"Clan {what} created. Leader: {p.getName()}");return false;}
                p.P.NoNewClanUntil=until;return c.Say("There was a problem while creating the clan.");
            case "dismiss":
                var gone=p.getClan()!;
                if(gone.Castle!=0||gone.Fort!=0||gone.Hideout!=0||gone.AllyId!=0)return c.Say("There was a problem while destroying the clan.");
                Clans.Dissolve(gone);GameWorld.Current.SaveRequested=true;c.Say("Clan disbanded.");return false;
            case "info":
                if((what!=null?Clans.Named(what):p.getClan()) is {} shown)c.GM.Post(StaffView.Clan(p,shown));
                return false;
            case "setlevel":
                if(c.Int(2) is not (>=0 and <=CLAN_LEVELS and var level)){if(what!=null)c.Say("Level incorrect.");return c.Say($"Usage: //pledge <setlevel> <0-{CLAN_LEVELS}>");}
                p.getClan()!.changeLevel(level);c.Say($"You set level {level} for clan {p.getClan()!.Name}");return false;
            case "rep":
                if(c.Int(2) is not {} points){if(what!=null)c.Say("Points incorrect.");return c.Say("Usage: //pledge <rep> <number>");}
                var clan=p.getClan()!;
                if(clan.Level<RENOWN_LEVEL)return c.Say("Only clans of level 5 or above may receive reputation points.");
                clan.addReputationScore(points);
                return c.Say($"You {(points>0?"add ":"remove ")}{Math.Abs((long)points)} points {(points>0?"to ":"from ")}{clan.Name}'s reputation. Their current score is {clan.Reputation}");
            default:return c.Say("Clan action not allowed.");
        }
    }
}
