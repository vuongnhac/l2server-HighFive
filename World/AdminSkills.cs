namespace HighFiveWorld;
using System.Runtime.CompilerServices;
using HighFiveQuests;
using static Wire;
using M=SystemMessageId;
internal static partial class Admin
{
    /// <summary>The skills a staff member had before borrowing those of a player.</summary>
    static readonly ConditionalWeakTable<Player,Dictionary<int,int>> lent=[];
    static readonly string[] tiers=["777777","999999","F2B705","F26005","FF0022"];

    /// <summary>Teaching, forgetting and looking into effects.</summary>
    static void Skilled(Register On)
    {
        On("show_skills",null,Book);
        On("remove_skills",null,c=>RemovePage(c,c.Int(1)??0));
        On("skill_list",null,Races);
        On("skill_race",null,c=>Enum.TryParse(c.Arg(1),out Race race)?Classes(c,race):Races(c));
        On("skill_class",null,c=>Enum.TryParse(c.Arg(1),out PlayerClass job)&&Enum.IsDefined(job)?Taught(c,job):Races(c));
        On("skill_add_list",null,c=>Enum.TryParse(c.Arg(1),out PlayerClass job)&&Enum.IsDefined(job)?Levels(c,job,c.Int(2)??1):Races(c));
        On("skill_index",null,c=>c.Arg(1) is not {} page||c.Show("skills/"+page+".htm"));
        On("add_skill","Usage: //add_skill <skill_id> <level>",c=>
        {
            if(c.Count is not (1 or 2)||c.Int(1) is not {} id||c.Count==2&&c.Int(2)==null)return false;
            if(c.Target is not {} p)return c.Tell(M.INVALID_TARGET);
            if(SkillData.getInstance().getSkill(id,c.Int(2)??1) is not {} s)c.Say("Error: there is no such skill.");
            else{p.sendMessage($"Admin gave you the skill {s.getName()}.");p.addSkill(s,true);c.Say($"You gave the skill {s.getName()} to {p.getName()}.");}
            return Book(c);
        });
        On("remove_skill","Usage: //remove_skill <skill_id>",c=>
        {
            if(c.Int(1) is not {} id)return false;
            if(c.Target is not {} p)return c.Tell(M.INVALID_TARGET);
            if(SkillData.getInstance().getSkill(id,p.getSkillLevel(id)) is not {} s)c.Say("Error: there is no such skill.");
            else{p.sendMessage($"Admin removed the skill {s.getName()} from your skills list.");p.removeSkill(id);c.Say($"You removed the skill {s.getName()} from {p.getName()}.");}
            return RemovePage(c,0);
        });
        On("setskill","Usage: //setskill <skill_id> <level>",c=>
        {
            if(c.Int(1) is not {} id||c.Int(2) is not {} level||SkillData.getInstance().getSkill(id,level) is not {} s)return false;
            c.GM.addSkill(s);return c.Say($"You added yourself skill {s.getName()}({id}) level {level}");
        });
        On("get_skills",null,c=>
        {
            if(c.Target is not {} p)return c.Tell(M.INVALID_TARGET);
            if(p==c.GM)c.Tell(M.YOU_CANNOT_USE_THIS_ON_YOURSELF);
            else
            {
                // Borrowing from a second player must not lose the skills the staff member started with.
                if(!lent.TryGetValue(c.GM,out _))lent.Add(c.GM,new(c.GM.P.Learned));
                Teach(c.GM,p.P.Learned);c.Say($"You now have all the skills of {p.getName()}.");
            }
            return Book(c);
        });
        On("reset_skills",null,c=>
        {
            if(c.Target is not {} p)return c.Tell(M.INVALID_TARGET);
            if(!lent.TryGetValue(c.GM,out var own))c.Say("You must get the skills of someone in order to do this.");
            else
            {
                if(p!=c.GM){Teach(p,c.GM.P.Learned);p.sendMessage($"[GM]{c.GM.getName()} updated your skills.");}
                Teach(c.GM,own);lent.Remove(c.GM);c.Say("You now have all your skills back.");
            }
            return Book(c);
        });
        On("give_all_skills",null,c=>GiveAll(c,false));
        On("give_all_skills_fs",null,c=>GiveAll(c,true));
        On("remove_all_skills",null,c=>
        {
            if(c.Target is not {} p)return c.Tell(M.INVALID_TARGET);
            Teach(p,[]);foreach(int id in p.Skills.Keys.ToArray())p.removeSkill(id);
            c.Say($"You have removed all skills from {p.getName()}.");p.sendMessage("Admin removed all skills from you.");p.broadcastUserInfo();return Book(c);
        });
        On("give_clan_skills",null,c=>GiveClan(c,false));
        On("give_all_clan_skills",null,c=>GiveClan(c,true));
        On("add_clan_skill",$"Usage: //add_clan_skill <skill_id> <level>",c=>
        {
            if(c.Target is not {} p)return c.Tell(M.INVALID_TARGET);
            if(!p.isClanLeader()){c.GM.sendPacket(new SystemMessage(M.S1_IS_NOT_A_CLAN_LEADER).addString(p.getName()));return Book(c);}
            if(c.Int(1) is not (>=PledgeSkills.FIRST and <=PledgeSkills.LAST and var id)||c.Int(2) is not (>=1 and <=PledgeSkills.HIGHEST and var level))return false;
            if(SkillData.getInstance().getSkill(id,level) is not {} s)return c.Say("Error: there is no such skill.");
            PledgeSkills.Add(p.getClan()!,new SkillHolder(id,level));c.Say($"You gave the Clan Skill: {s.getName()} to the clan {p.getClan()!.Name}.");return Book(c);
        });

        On("buff","Usage: //buff <skillId> <skillLevel>",c=>
        {
            if(c.Aim is not Creature on)return c.Tell(M.THAT_IS_AN_INCORRECT_TARGET);
            if(c.Int(1) is not {} id||c.Count>1&&c.Int(2)==null){if(c.Count==0)c.Say("Skill Id and level are not specified.");return false;}
            int level=c.Int(2)??SkillData.getInstance().getMaxLevel(id);
            if(SkillData.getInstance().getSkill(id,level) is not {} s)return c.Say($"Skill with id: {id}, level: {level} not found.");
            c.Say($"Admin buffing {s.getName()} ({id},{level})");s.applyEffects(c.GM,on);return true;
        });
        On("getbuffs getbuffs_ps getbuffs_items",null,c=>
        {
            if(c.Arg(1) is {} name&&(World.getPlayer(name)??(c.Int(1) is {} id?World.findObject(id) as Creature:null)) is not {} found)return c.Say($"No online player or creature matches {name}.");
            if((c.Count>0?World.getPlayer(c.Arg(1)!)??World.findObject(c.Int(1)??0) as Creature:c.GM.getTarget() as Creature) is not {} who)return c.Tell(M.THAT_IS_AN_INCORRECT_TARGET);
            return Effects(c.GM,who,c.Named("page")!=null?c.Page:c.Int(2)??0,c.Name[8..]);
        });
        On("stopbuff","Usage: //stopbuff <objectId> <skillId>",c=>
        {
            if(c.Int(1) is not {} oid||c.Int(2) is not (>0 and var id))return false;
            if(World.findObject(oid) is not Creature who)return true;
            if(who.isAffectedBySkill(id)){who.stopSkillEffects(SkillFinishType.REMOVED,id);c.Say($"Removed skill ID: {id} effects from {who.getName()} ({oid}).");}
            return Effects(c.GM,who,0,"");
        });
        On("stopallbuffs","Usage: //stopallbuffs <objectId>",c=>
        {
            if(c.Int(1) is not {} oid)return false;
            if(World.findObject(oid) is not Creature who)return true;
            who.stopAllEffects();c.Say($"Removed all effects from {who.getName()} ({oid})");return Effects(c.GM,who,0,"");
        });
        On("viewskilleffects viewskilleffects_ps","Usage: //viewskilleffects <objectId> <skillId> <skillLevel>",Inside);
        On("areacancel","Usage: //areacancel <radius>",c=>
        {
            if(c.Count==0)return false;
            if(c.Int(1) is not (>0 and var radius))return c.Say("Invalid radius value.");
            int n=0;World.forEachVisibleObjectInRange<Player>(c.GM,radius,p=>{p.stopAllEffects();n++;});
            return c.Say($"Effects canceled for {n} player(s) within radius {radius}");
        });
        On("removereuse",null,c=>
        {
            var p=c.Arg(1) is {} name?World.getPlayer(name):c.Target;
            if(p==null)return c.Count>0?c.Say($"The player {c.Arg(1)} is not online."):c.Tell(M.THAT_IS_AN_INCORRECT_TARGET);
            p.Rested();p.Desk.Rested();p.Post(Packet((int)ServerPackets.SKILL_COOL_TIME,0));
            return c.Say($"Skill reuse and item reuse was removed from {p.getName()}.");
        });
    }
    /// <summary>Replaces what a character has learned.</summary>
    static void Teach(Player p,Dictionary<int,int> skills)
    {
        var next=skills.ToArray();
        foreach(int id in p.P.Learned.Keys.ToArray())p.removeSkill(id);
        foreach(var (id,level) in next)if(SkillData.getInstance().getSkill(id,level) is {} s)p.addSkill(s,true);
        p.Changed();
    }
    static bool Book(Call c)=>c.Target is not {} p?c.Tell(M.INVALID_TARGET):c.Show("charskills.htm",("name",p.getName()),("level",p.getLevel()),("class",p.getClassName()));
    static bool GiveAll(Call c,bool everything)
    {
        if(c.Target is not {} p)return c.Tell(M.INVALID_TARGET);
        c.Say($"You gave {p.giveAvailableSkills(everything,true,everything)} skills to {p.getName()}");return Book(c);
    }
    static bool GiveClan(Call c,bool squads)
    {
        if(c.Target is not {} p)return c.Tell(M.INVALID_TARGET);
        if(p.getClan() is not {} clan)return c.Tell(M.THE_TARGET_MUST_BE_A_CLAN_MEMBER);
        if(!p.isClanLeader())c.GM.sendPacket(new SystemMessage(M.S1_IS_NOT_A_CLAN_LEADER).addString(p.getName()));
        var skills=SkillTreeData.getInstance().getMaxPledgeSkills(clan,squads);PledgeSkills.Add(clan,skills);
        c.Say($"You gave {skills.Length} skills to {p.getName()}'s clan {clan.Name}.");p.sendMessage($"Your clan received {skills.Length} skills.");return true;
    }
    static bool RemovePage(Call c,int page)
    {
        const int PER=10;
        if(c.Target is not {} p)return c.Tell(M.THAT_IS_AN_INCORRECT_TARGET);
        var all=p.getAllSkills().OrderBy(s=>s.getId()).ToArray();int pages=Math.Max(1,(all.Length+PER-1)/PER);page=Math.Clamp(page,0,pages-1);
        return Html(c.GM,$"<html><body><table width=260><tr><td width=40>{Button("Main","admin",40,15)}</td><td width=180><center>Character Selection Menu</center></td><td width=40>{Button("Back","show_skills",40,15)}</td></tr></table><br><br>"
            +$"<center>Editing <font color=\"LEVEL\">{p.getName()}</font></center><br><table width=270><tr><td>Lv: {p.getLevel()} {p.getClassName()}</td></tr></table><br>"
            +"<table width=270><tr><td>Note: Do not forget that modifying players skills can</td></tr><tr><td>ruin the game...</td></tr></table><br><center>Click on the skill you wish to remove:</center><br><center><table width=270><tr>"
            +string.Concat(Enumerable.Range(0,pages).Select(n=>$"<td>{LINK}remove_skills {n}\">Page {n+1}</a></td>"))+"</tr></table></center><br><table width=270><tr><td width=80>Name:</td><td width=60>Level:</td><td width=40>Id:</td></tr>"
            +string.Concat(all.Skip(page*PER).Take(PER).Select(s=>$"<tr><td width=80>{LINK}remove_skill {s.getId()}\">{s.getName()}</a></td><td width=60>{s.getLevel()}</td><td width=40>{s.getId()}</td></tr>"))
            +"</table><br><center><table>Remove skill by ID:<tr><td>Id: </td><td><edit var=\"id_to_remove\" width=110></td></tr></table></center><center>"+Button("Remove skill","remove_skill $id_to_remove",110,15)
            +"</center><br><center>"+Button("Back","current_player",40,15)+"</center></body></html>");
    }
    static string Neat(Enum name)=>string.Join(' ',name.ToString().Split('_').Select(w=>w[..1]+w[1..].ToLowerInvariant()));
    static IEnumerable<PlayerClass> Learned=>PlayerClasses.values().Where(j=>SkillTreeData.getInstance().getCompleteClassSkillTree(j).Count>0);
    static bool Races(Call c)=>c.Show("charskills_add.htm",("racelist",string.Concat(Learned.Select(j=>j.getRace()).Distinct().Select(r=>$"<tr><td><a action=\"bypass admin_skill_race {r}\">{Neat(r)}</a></td></tr>"))));
    static bool Classes(Call c,Race race)=>c.Show("charskills_race.htm",("racename",Neat(race)),
        ("classlist",string.Concat(Learned.Where(j=>j.getRace()==race).Select(j=>$"<tr><td><a action=\"bypass admin_skill_class {j}\"><font color=\"{tiers[Math.Clamp(j.level()+1,1,4)]}\">{PlayerClasses.NameOf((int)j)}</font></a></td></tr>"))));
    static string Line(int n,string text)=>$"<table width=\"295\"{(n%2==0?" bgcolor=\"000000\"":"")}><tr><td height=30 width=290><font color=\"B09878\">{text}</font></td></tr></table><img src=\"L2UI.SquareGray\" width=295 height=1>";
    static bool Taught(Call c,PlayerClass job)
    {
        var ids=SkillTreeData.getInstance().getCompleteClassSkillTree(job).Values.Select(s=>s.getSkillId()).Distinct().Order().ToArray();
        var (rows,pager)=Page(ids,7,c.Page,"bypass admin_skill_class "+job);
        return c.Show("charskills_class.htm",("classname",PlayerClasses.NameOf((int)job)),("pages",pager),
            ("skilllist",string.Concat(rows.Select((id,n)=>Line(n,$"<a action=\"bypass admin_skill_add_list {job} {id}\">{SkillData.getInstance().getSkill(id,1)?.getName()??id.ToString()} ({id})</a>")))));
    }
    static bool Levels(Call c,PlayerClass job,int skill)
    {
        var all=SkillTreeData.getInstance().getCompleteClassSkillTree(job).Values.Where(s=>s.getSkillId()==skill).Select(s=>s.getSkillLevel()).Distinct().Order().ToArray();
        var (rows,pager)=Page(all,7,c.Page,$"bypass admin_skill_add_list {job} {skill}");
        return c.Show("charskills_add_list.htm",("skillid",skill),("classId",job),("pages",pager),
            ("skilllist",string.Concat(rows.Select((level,n)=>Line(n,$"<a action=\"bypass admin_add_skill {skill} {level}\">{SkillData.getInstance().getSkill(skill,level)?.getName()??skill.ToString()} ({level})</a>")))));
    }

    /// <summary>The worn item a passive skill comes from.</summary>
    static string? Giver(Creature who,int skill)
    {
        if(who is not Player p)return null;
        foreach(var i in p.P.Bag.Wearing)
        {
            if(i.T?.Skills.Any(s=>s.Id==skill)==true)return i.T.getName();
            if(i.Augment!=0&&new[]{i.Augment&0xFFFF,i.Augment>>16}.Any(o=>GearData.OptionOf(o)?.Skills.Any(s=>s.Id==skill)==true))return i.T?.getName()+" (augment)";
        }
        return null;
    }
    static IEnumerable<(Skill Skill,BuffInfo? Info)> Working(Creature who,bool passive)=>passive?who.getAllSkills().Concat(who is Player p?GearSheet.Skills(p.P).Select(s=>s.getSkill()).OfType<Skill>():[])
        .Where(s=>s.isPassive()).GroupBy(s=>s.getId()).Select(g=>(g.MaxBy(s=>s.getLevel())!,(BuffInfo?)null)):who.Effects.Active.Select(b=>(b.getSkill(),(BuffInfo?)b));
    static bool Effects(Player gm,Creature who,int page,string kind)
    {
        bool items=kind=="_items",passive=kind.Length>0;
        var all=Working(who,passive).Where(s=>!items||Giver(who,s.Skill.getId())!=null).OrderBy(s=>s.Skill.getId()).ToArray();
        var (rows,pager)=Page(all,7,page,$"bypass admin_getbuffs{kind} {who.ObjectId}");
        return Show(gm,"getbuff_skills.htm",("pages",pager),("buffsText",passive?"Hide Passives":"Show Passives"),("passives",passive?"":"_ps"),("itemsText",items?"Hide Item Passives":"Item Passives"),("items",items?"":"_items"),
            ("targetName",who.getName()),("targetObjId",who.ObjectId),("skillSize",all.Length),("buffs",string.Concat(rows.Select((s,n)=>
                $"<table width=\"295\"{(n%2==0?" bgcolor=\"000000\"":"")}><tr><td height=30 width=205><font color=\"B09878\"><a action=\"bypass admin_viewskilleffects{(passive?"_ps":"")} {who.ObjectId} {s.Skill.getId()} {s.Skill.getLevel()}\">{s.Skill.getName()} Lv. {s.Skill.getLevel()} ({s.Skill.getId()})</a></font>"
                +(Giver(who,s.Skill.getId()) is {} giver?$"<br1><font color=\"808080\">{giver}</font>":"")+$"</td><td width=50 align=center>{(passive?"":s.Skill.isToggle()?"T":s.Info!.getTime()+"s")}</td><td width=40>{Button("X",$"stopbuff {who.ObjectId} {s.Skill.getId()}",30)}</td></tr></table><img src=\"L2UI.SquareGray\" width=295 height=1>"))));
    }
    static bool Inside(Call c)
    {
        if(c.Int(1) is not {} oid||c.Int(2) is not {} id||c.Int(3) is not {} level)return false;
        if(World.findObject(oid) is not Creature who)return c.Say($"Target with object id {oid} not found.");
        bool passive=c.Name.EndsWith("_ps",StringComparison.Ordinal);
        var found=Working(who,passive).FirstOrDefault(s=>s.Skill.getId()==id&&s.Skill.getLevel()==level);
        EffectDef[] all=found.Skill?.Effects??[];
        var (rows,pager)=Page(all,5,c.Page,$"bypass admin_{c.Name} {oid} {id} {level}");
        string time=passive?"P":found.Skill?.isToggle()==true?"T":found.Info?.getTime()+"s";
        return c.Show("getbuff_effects.htm",("pages",pager),("buffsText",passive?"Hide Passives":"Show Passives"),("passives",passive?"":"_ps"),("targetName",who.getName()),("targetObjId",oid),("effectSize",all.Length),
            ("buffs",string.Concat(rows.Select(e=>$"<table width=\"295\" bgcolor=\"000000\"><tr><td width=225><font color=\"LEVEL\">{e.Name}</font></td><td width=40 align=center>{time}</td><td width=30>{Button("X",$"stopbuff {oid} {id}",30)}</td></tr>"
                +$"<tr><td width=295 colspan=3><font color=\"B09878\">{(Giver(who,id) is {} giver?$"item={giver}<br1>":"")}{(e.All.Any()?string.Join("<br1>",e.All.Select(v=>$"{v.Key}={v.Value.Replace("<","&lt;")}")):"no values")}</font></td></tr></table><img src=\"L2UI.SquareGray\" width=295 height=1>"))));
    }

    /// <summary>Everything that is only there to be seen or heard.</summary>
    static void Sights(Register On)
    {
        On("invis invisible",null,c=>{Vanish(c.GM,true);return c.Say("Now, you cannot be seen.");});
        On("vis visible",null,c=>{Vanish(c.GM,false);return c.Say("Now, you can be seen.");});
        On("invis_menu",null,c=>{bool on=!c.GM.isInvisible();Vanish(c.GM,on);c.Say(on?"Now, you cannot be seen.":"Now, you can be seen.");return c.Show("gm_menu.htm");});
        On("setinvis",null,c=>
        {
            if(c.GM.getTarget() is not Creature who)return c.Tell(M.INVALID_TARGET);
            Vanish(who,!who.isInvisible());return c.Say($"You've made {who.getName()} {(who.isInvisible()?"invisible":"visible")}.");
        });
        On("earthquake earthquake_menu","Usage: //earthquake <intensity> <duration>",c=>
        {
            bool fine=c.Int(1) is >0&&c.Int(2) is >0;
            if(fine)c.GM.broadcastPacket(new Earthquake(c.GM.X,c.GM.Y,c.GM.Z,c.Int(1)!.Value,c.Int(2)!.Value));
            return Menu(c)&&fine;
        });
        On("bighead shrinkhead",null,c=>{if(c.GM.getTarget() is not Creature who)return c.Tell(M.INVALID_TARGET);Mark(who,"BIG_HEAD",c.Name=="bighead");return true;});
        On("para para_menu",null,c=>Freeze(c,true));
        On("unpara unpara_menu",null,c=>Freeze(c,false));
        On("para_all para_all_menu",null,c=>{World.forEachVisibleObject<Player>(c.GM,p=>{if(!p.isGM())Freeze(p,true,"PARALYZE");});return Menu(c);});
        On("unpara_all unpara_all_menu",null,c=>{World.forEachVisibleObject<Player>(c.GM,p=>Freeze(p,false,"PARALYZE"));return Menu(c);});
        On("clearteams",null,c=>{World.forEachVisibleObject<Player>(c.GM,p=>{p.setTeam(Team.NONE);p.broadcastUserInfo();});return true;});
        On("setteam_close","Usage: //setteam_close <none|blue|red> [radius]",c=>
        {
            if(!Enum.TryParse(c.Arg(1),true,out Team team)||!Enum.IsDefined(team)||c.Count>1&&!(c.Int(2)>0))return false;
            World.forEachVisibleObjectInRange<Player>(c.GM,c.Int(2)??400,p=>{p.setTeam(team);p.broadcastUserInfo();});return true;
        });
        On("setteam","Usage: //setteam <none|blue|red>",c=>
        {
            if(!Enum.TryParse(c.Arg(1),true,out Team team)||!Enum.IsDefined(team))return false;
            if(c.Target is not {} p)return c.Tell(M.INVALID_TARGET);
            p.setTeam(team);p.broadcastUserInfo();return true;
        });
        On("social social_menu","Usage: //social <social_id> [player_name|radius]",c=>
        {
            if(c.Count==0)return c.Name=="social_menu"&&c.Show("social.htm");
            if(c.Int(1) is not {} act)return false;
            if(c.Arg(2) is {} name)
            {
                if(World.getPlayer(name) is {} p){if(Perform(c,p,act))c.GM.sendMessage(p.getName()+" was affected by your request.");}
                else if(c.Int(2) is >0 and var radius){World.forEachVisibleObjectInRange<Creature>(c.GM,radius,o=>Perform(c,o,act));c.GM.sendMessage(radius+" units radius affected by your request.");}
                else c.Say("Incorrect parameter");
            }
            else
            {
                var on=c.GM.getTarget()??c.GM;
                if(on is Creature who&&Perform(c,who,act))c.GM.sendMessage(who.getName()+" was affected by your request.");
            }
            return c.Name=="social"||c.Show("social.htm");
        });
        On("effect effect_menu","Usage: //effect skill [level | level hittime]",c=>
        {
            if(c.Count>0&&c.Int(1)!=null)
            {
                if((c.GM.getTarget()??c.GM) is not Creature who)return c.Tell(M.INVALID_TARGET);
                int skill=c.Int(1)!.Value,level=c.Int(2)??1;
                who.broadcastPacket(new MagicSkillUse(who,c.GM,skill,level,c.Int(3)??1,0));
                c.GM.sendMessage($"{who.getName()} performs MSU {skill}/{level} by your request.");
            }
            else if(c.Name=="effect")return false;
            return Menu(c);
        });
        On("ave_abnormal ave_special ave_event","Usage: //ave_abnormal <effect> [radius]",c=>
        {
            if(c.Arg(1) is {} name)
            {
                if(Mask(name)==null)return false;
                if(c.Int(2) is >0 and var radius)
                {
                    World.forEachVisibleObjectInRange<Creature>(c.GM,radius,who=>Mark(who,name));
                    c.Say($"Affected all characters in radius {radius} by {name} abnormal visual effect.");
                }
                else if((c.GM.getTarget()??c.GM) is Creature on){Mark(on,name);c.GM.sendMessage($"{on.getName()} affected by {name} abnormal visual effect.");}
                else c.Tell(M.NOTHING_HAPPENED);
            }
            return c.Show(c.Name+".htm");
        });
        On("play_sounds","Usage: //play_sounds <pagenumber>",c=>c.Count==0?c.Show("songs/songs.htm"):c.Int(1) is {} page&&c.Show($"songs/songs{page}.htm"));
        On("play_sound","Usage: //play_sound <soundname>",c=>
        {
            if(c.Rest.Length==0)return false;
            c.GM.broadcastPacket(new PlaySound(1,c.Rest,0,0,0,0,0));return c.Say($"Playing {c.Rest}.");
        });
        On("atmosphere atmosphere_menu","Usage: //atmosphere <signsky dawn|dusk>|<sky day|night|red> <duration>",c=>
        {
            byte[]? packet=(c.Arg(1),c.Arg(2)) switch
            {
                ("signsky","dawn")=>Packet((int)ServerPackets.SSQ_INFO,(short)(256+2)),("signsky","dusk")=>Packet((int)ServerPackets.SSQ_INFO,(short)(256+1)),
                ("sky","night")=>Packets.SunSet(),("sky","day")=>Packets.SunRise(),("sky","red")=>Packets.ExRedSky(c.Int(3) is >0 and var time?time:10),_=>null
            };
            if(packet!=null)foreach(var p in World.getPlayers())p.Post(packet);
            return Menu(c)&&packet!=null;
        });
        On("set_displayeffect set_displayeffect_menu","Usage: //set_displayeffect <id>",c=>
        {
            if(c.GM.getTarget() is not Npc npc)return c.Tell(M.INVALID_TARGET);
            bool fine=c.Int(1)!=null;if(fine)npc.setDisplayEffect(c.Int(1)!.Value);
            return Menu(c)&&fine;
        });
        On("event_trigger","Usage: //event_trigger id [true | false]",c=>
        {
            if(c.Int(1) is not {} id||c.Count<2)return false;
            c.GM.broadcastPacket(new OnEventTrigger(id,c.Arg(2)!.equalsIgnoreCase("true")));return true;
        });
    }
    static bool Menu(Call c)=>!c.Name.EndsWith("_menu",StringComparison.Ordinal)||c.Show("effects_menu.htm");
    static void Vanish(Creature who,bool on)
    {
        who.setInvisible(on);
        if(on)World.forEachVisibleObject<Creature>(who,o=>
        {
            if(o.getTarget()!=who)return;
            o.setTarget(null);o.abortAttack();o.abortCast();
            if(o is not Player)o.getAI().setIntentionIdle();
        });
        if(who is Player p){p.Changed();p.broadcastUserInfo();}
        GameWorld.Current.Refresh(who);
    }
    static bool Freeze(Call c,bool on)
    {
        if(c.GM.getTarget() is not Creature who)return c.Tell(M.INVALID_TARGET);
        Freeze(who,on,c.Arg(1) is null or "1"?"PARALYZE":"FLESH_STONE");return Menu(c);
    }
    static void Freeze(Creature who,bool on,string look)
    {
        Mark(who,look,on);who.setParalyzed(on);
        if(!on)return;
        who.abortAttack();who.abortCast();who.Halt();
    }
    /// <summary>The group a visual mark belongs to and its bit.</summary>
    static (int Group,int Bit)? Mask(string name)=>AbnormalVisualEffect.Masks.TryGetValue(name,out int m)?(0,m):AbnormalVisualEffect.Special.TryGetValue(name,out m)?(1,m):AbnormalVisualEffect.Event.TryGetValue(name,out m)?(2,m):null;
    /// <summary>Paints a visual mark on a character or wipes it off. Without a wish it changes to the other state.</summary>
    static void Mark(Creature who,string name,bool? wish=null)
    {
        if(Mask(name) is not {} m)return;
        var e=who.Effects;int now=m.Group switch{0=>e.Painted,1=>e.PaintedSpecial,_=>e.PaintedEvent};
        bool on=wish??(now&m.Bit)==0;now=on?now|m.Bit:now&~m.Bit;
        if(m.Group==0)e.Painted=now;else if(m.Group==1)e.PaintedSpecial=now;else e.PaintedEvent=now;
        if(who is Player p){p.Changed();p.broadcastUserInfo();}else who.updateAbnormalEffect();
    }
    static bool Perform(Call c,Creature who,int act)
    {
        const int LEVEL_UP=2122;
        if(who is Player?act<2||act>18&&act!=LEVEL_UP:act is <1 or >3){c.Tell(M.NOTHING_HAPPENED);return false;}
        who.broadcastSocialAction(act);return true;
    }
}
