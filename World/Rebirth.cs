using HighFiveQuests;
namespace HighFiveQuests
{
    internal sealed partial class Progress
    {
        /// <summary>How often this character began anew, and the skills it chose for that.</summary>
        public int Rebirths {get;set;}
        public List<int> RebirthSkills {get;set;}=[];
    }
}
namespace HighFiveWorld
{
    /// <summary>Strong characters may begin again at level 1 and get tokens for lasting skills (RebirthManager). Off unless Rebirth.ini allows it.</summary>
    internal static class Rebirth
    {
        internal sealed record Lesson(int Id,int Level,int Cost)
        {
            internal Skill? Skill=>SkillData.getInstance().getSkill(Id,Level);
            internal static Lesson[] Read(string text)=>[..text.Split(';',StringSplitOptions.RemoveEmptyEntries).Select(l=>l.Split(',',StringSplitOptions.TrimEntries)).Where(f=>f.Length>1&&int.TryParse(f[0],out int id)&&id>0&&int.TryParse(f[1],out int level)&&level>0)
                .Select(f=>new Lesson(int.Parse(f[0]),int.Parse(f[1]),f.Length>2&&int.TryParse(f[2],out int cost)?Math.Max(1,cost):1)).DistinctBy(l=>l.Id)];
        }
        const string VERB="rebirth_",BACK="back=\"L2UI_CT1.Button_DF_Down\" fore=\"L2UI_CT1.Button_DF\">",OWNED="You have reached the maximum number of skills allowed. (";
        static int Token=>RebirthConfig.REBIRTH_REWARD_ITEM_ID;
        static bool On=>RebirthConfig.REBIRTH_ALLOW_REBIRTH;
        static Lesson[] Pool(Player p)=>p.isMageClass()?RebirthConfig.REBIRTH_MAGE_SKILLS:RebirthConfig.REBIRTH_FIGHTER_SKILLS;
        static Lesson[] Chosen(Player p)=>[..p.P.RebirthSkills.Select(id=>Pool(p).FirstOrDefault(l=>l.Id==id)).OfType<Lesson>()];
        static int Allowed(Player p)=>Math.Min(p.P.Rebirths,RebirthConfig.REBIRTH_MAX_SELECTED_SKILLS);
        static long Tokens(Player p)=>p.P.Bag.GetValueOrDefault(Token);
        /// <summary>Skills that come on top of what was learned.</summary>
        internal static IEnumerable<Skill> Gifts(Player p)=>!On||p.P.RebirthSkills.Count==0||p.P.ClassIndex>0&&!RebirthConfig.REBIRTH_INHERIT_SKILLS_TO_SUBCLASSES?[]:Chosen(p).Select(l=>l.Skill).OfType<Skill>();
        internal static bool Knows(string command)=>command.StartsWith(VERB,StringComparison.Ordinal);
        internal static bool Run(Player p,string command)
        {
            if(!On){p.sendMessage("Rebirth is disabled by configuration.");return true;}
            var words=command[VERB.Length..].Split(' ',StringSplitOptions.RemoveEmptyEntries);int id=words.Length>1&&int.TryParse(words[1],out int n)?n:0;
            switch(words.FirstOrDefault())
            {
                case "openmenu":Home(p);return true;
                case "confirmrequest":Ask(p);return true;
                case "selectskills":Choice(p);return true;
                case "previewSkill" or "confirmSkill" or "resetSkill" when id==0:p.sendMessage("Invalid skill.");return true;
                case "previewSkill":Preview(p,id);return true;
                case "confirmSkill":Acquire(p,id);return true;
                case "resetSkill":Reset(p,id);return true;
            }
            return false;
        }
        static bool Pay(Player p,int item,long count,string reason)
        {
            if(count>0&&p.P.Bag.GetValueOrDefault(item)>=count&&p.destroyItemByItemId(ItemProcessType.DESTROY,item,count,null,true))return true;
            p.sendMessage($"You need at least {count} [ {ItemData.getInstance().getTemplate(item)?.getName()??"Item "+item} ] for {reason}.");return false;
        }
        static void Ask(Player p)
        {
            if(p.getLevel()<RebirthConfig.REBIRTH_MIN_LEVEL){p.sendMessage($"You do not meet the minimum level for Rebirth ({RebirthConfig.REBIRTH_MIN_LEVEL}).");return;}
            if(p.isAlikeDead()||p.isCastingNow()||p.isAttackingNow()||p.InOlympiad||p.DuelId!=0){p.sendMessage("You cannot request Rebirth right now.");return;}
            // Java would turn the subclass into the main class here.
            if(p.isSubClassActive()){p.sendMessage("You must be on your main class to request Rebirth.");return;}
            if(p.P.Rebirths>=RebirthConfig.REBIRTH_MAX_COUNT){p.sendMessage("You are currently at your maximum rebirth count.");return;}
            if(Pay(p,RebirthConfig.REBIRTH_ITEM_ID,RebirthConfig.REBIRTH_ITEM_AMOUNT,"rebirth request"))Begin(p);
        }
        static void Begin(Player p)
        {
            p.P.Rebirths++;p.P.Xp=Math.Min(p.P.Xp,Realm.Data.ExpForLevel(1));p.setPlayerClass(p.getBaseClass());
            if(RebirthConfig.REBIRTH_DELETE_ALL_SKILLS)foreach(var (id,level) in p.P.Learned.ToArray())
                if(!RebirthConfig.REBIRTH_SKILL_DELETE_WHITELIST.Contains(id)&&!RebirthConfig.REBIRTH_DELETE_PROTECTED_SKILL_GROUPS.Any(g=>SkillTreeData.getInstance().Holds(g,p,id,level)))p.removeSkill(id);
            foreach(var s in SkillTreeData.getInstance().getAllAvailableSkills(p,true,true,true))p.addSkill(s,true);
            p.LoadSkills();p.setCurrentHp(p.getMaxHp());p.setCurrentMp(p.getMaxMp());p.setCurrentCp(p.getMaxCp());p.Changed();
            if(Token>0&&RebirthConfig.REBIRTH_REWARD_ITEM_AMOUNT>0)
            {
                p.addItem(ItemProcessType.REWARD,Token,RebirthConfig.REBIRTH_REWARD_ITEM_AMOUNT,p,true);p.sendMessage($"You received {RebirthConfig.REBIRTH_REWARD_ITEM_AMOUNT} rebirth token(s).");
            }
            Show(p,RebirthConfig.REBIRTH_FINISH_SOCIAL_ID,RebirthConfig.REBIRTH_FINISH_EFFECT_SKILL_ID,RebirthConfig.REBIRTH_FINISH_EFFECT_SKILL_LVL);
            string Filled(string text)=>text.Replace("%player%",p.getName()).Replace("%rebirth_count%",p.P.Rebirths.ToString()).Replace("%max_rebirth%",RebirthConfig.REBIRTH_MAX_COUNT.ToString());
            if(RebirthConfig.REBIRTH_SCREEN_MESSAGE_ENABLED)p.sendPacket(new ExShowScreenMessage(Filled(RebirthConfig.REBIRTH_SCREEN_MESSAGE),Place(RebirthConfig.REBIRTH_SCREEN_MESSAGE_POSITION),RebirthConfig.REBIRTH_SCREEN_MESSAGE_TIME));
            if(RebirthConfig.REBIRTH_GLOBAL_ANNOUNCEMENT_ENABLED)foreach(var o in GameWorld.Current.Everyone)o.Post(Bulletins.Line(Filled(RebirthConfig.REBIRTH_GLOBAL_ANNOUNCEMENT),RebirthConfig.REBIRTH_GLOBAL_ANNOUNCEMENT_CRITICAL));
            p.sendMessage($"Congratulations {p.getName()}! You have been Reborn!");p.sendMessage("Rebirth applied successfully. You have been reborn!");Home(p);p.sendMessage("Use your rebirth tokens to purchase skills.");
        }
        static int Place(string where)=>where switch{"TOP_LEFT"=>1,"TOP_RIGHT"=>3,"MIDDLE_LEFT"=>4,"MIDDLE_CENTER"=>5,"MIDDLE_RIGHT"=>6,"BOTTOM_CENTER"=>7,"BOTTOM_RIGHT"=>8,_=>2};
        static void Show(Player p,int social,int skill,int level)
        {
            if(social>0)p.broadcastPacket(new SocialAction(p.ObjectId,social));
            if(skill>0)p.broadcastPacket(new MagicSkillUse(p,p,skill,level,1,0));
        }
        static void Acquire(Player p,int id)
        {
            if(p.P.Rebirths<=0)p.sendMessage("You must perform at least one Rebirth before selecting skills.");
            else if(p.P.RebirthSkills.Contains(id))p.sendMessage("You already own this rebirth skill.");
            else if(Chosen(p).Length>=Allowed(p))p.sendMessage(OWNED+Allowed(p)+").");
            else if(Pool(p).FirstOrDefault(l=>l.Id==id) is not {} lesson||lesson.Skill==null)p.sendMessage("This skill is not configured for your class.");
            else if(!Pay(p,Token,lesson.Cost,"rebirth token")){Preview(p,id);return;}
            else
            {
                p.P.RebirthSkills.Add(id);p.LoadSkills();p.Changed();Show(p,RebirthConfig.REBIRTH_SELECT_SOCIAL_ID,RebirthConfig.REBIRTH_SELECT_EFFECT_SKILL_ID,RebirthConfig.REBIRTH_SELECT_EFFECT_SKILL_LVL);
                p.sendMessage("Rebirth skill purchased successfully.");
            }
            Home(p);
        }
        static void Reset(Player p,int id)
        {
            if(!p.P.RebirthSkills.Remove(id)){p.sendMessage("You do not own this rebirth skill.");Home(p);return;}
            p.Effects.stopSkillEffects(id);p.LoadSkills();p.Changed();
            int cost=Pool(p).FirstOrDefault(l=>l.Id==id)?.Cost??0;int back=RebirthConfig.REBIRTH_SKILL_REFUND_MODE switch{"FULL"=>cost,"MID"=>cost/2,_=>0};
            if(back>0){p.addItem(ItemProcessType.REFUND,Token,back,p,true);p.sendMessage($"Refunded {back} rebirth token(s).");}
            else p.sendMessage($"Skill removed. Refund mode {RebirthConfig.REBIRTH_SKILL_REFUND_MODE} returned no tokens.");
            Home(p);
        }

        // Pages
        static string Cells(IEnumerable<(Lesson Lesson,string Below)> all,int width)
            =>$"<table width={width} border=0 cellpadding=2 cellspacing=2>"+string.Concat(all.Chunk(3).Select(row=>"<tr>"+string.Concat(row.Select(c=>"<td width=90 align=center>"+Portrait(c.Lesson)+c.Below+"</td>"))+"</tr>"))+"</table>";
        static string Portrait(Lesson l)=>$"<img src=\"icon.skill{l.Id:0000}\" width=32 height=32><br1><font color=\"FFDD99\">{l.Skill?.getName()}</font><br1><font color=\"FFFF99\">Lv. {l.Level}</font><br1><font color=\"99FF99\">Cost: {l.Cost}</font><br1>";
        static string Owned(Player p,bool reset)=>Chosen(p) is {Length:>0} own
            ?Cells(own.Select(l=>(l,reset?$"<button value=\"Reset\" action=\"bypass -h rebirth_resetSkill {l.Id}\" width=65 height=18 {BACK}<br1>":"")),270):"<center><font color=\"AAAAAA\">You don't have any skills selected yet.</font></center>";
        static string Grey(string text)=>$"<font color=AAAAAA>{text}</font>";
        static void Home(Player p)
        {
            var page=new NpcHtmlMessage(0);page.setFile(p,"data/html/default/70001_dynamic.htm");
            page.replace("%rebirth_count%",$"{p.P.Rebirths}/{RebirthConfig.REBIRTH_MAX_COUNT}");page.replace("%rebirth_icons%",Owned(p,true));
            page.replace("%next_skill_icon%","<img src=\"icon.etc_coins_gold_i00\" width=32 height=32>");page.replace("%next_skill_name%","Rebirth Tokens");page.replace("%next_skill_lvl%",Tokens(p).ToString());
            page.replace("%next_skill_desc%","Refund mode: "+RebirthConfig.REBIRTH_SKILL_REFUND_MODE);
            page.replace("%rebirth_button%",p.P.Rebirths<RebirthConfig.REBIRTH_MAX_COUNT?$"<button value=\"Request Rebirth\" action=\"bypass -h rebirth_confirmrequest\" width=130 height=20 {BACK}":Grey("Max Rebirth reached."));
            p.sendPacket(page);
        }
        static void Choice(Player p)
        {
            if(p.P.Rebirths<=0){p.sendMessage("You must perform at least one Rebirth before selecting skills.");return;}
            var pool=Pool(p).Where(l=>l.Skill!=null).ToArray();int allowed=Allowed(p),has=Chosen(p).Length;
            if(pool.Length==0){p.sendMessage("There are no skills configured for your class. Contact an administrator.");return;}
            p.sendPacket(new NpcHtmlMessage(0,$"<html><body><center><title>Select your Rebirth Skills</title><br><font color=LEVEL>Maximum allowed: {allowed} skill(s)</font><br1><font color=99FF99>Tokens available: {Tokens(p)}</font><br><br>"
                +Cells(pool.Select(l=>(l,p.P.RebirthSkills.Contains(l.Id)?Grey("Owned"):has>=allowed?Grey("Limit reached"):$"<button value=\"Choose\" action=\"bypass -h rebirth_previewSkill {l.Id}\" width=40 height=20 {BACK}")),256)
                +$"<br><button value=\"Return\" action=\"bypass -h rebirth_openmenu\" width=95 height=20 {BACK}</center></body></html>"));
        }
        static void Preview(Player p,int id)
        {
            if(Pool(p).FirstOrDefault(l=>l.Id==id) is not {} lesson||lesson.Skill==null){p.sendMessage("Invalid skill.");return;}
            bool owned=p.P.RebirthSkills.Contains(id),full=Chosen(p).Length>=Allowed(p),poor=Tokens(p)<lesson.Cost;
            p.sendPacket(new NpcHtmlMessage(0,$"<html><body><center><br><font color=\"LEVEL\">Rebirth Manager</font><br><table width=256 border=0 cellpadding=1 cellspacing=2><tr><td width=95 align=center><font color=\"66CC66\">Your Rebirths</font><br1><font color=\"FFFF99\">{p.P.Rebirths}/{RebirthConfig.REBIRTH_MAX_COUNT}</font><br1><font color=\"99FF99\">Tokens: {Tokens(p)}</font></td><td width=95 align=center>{Portrait(lesson)}</td></tr></table><br1>"
                +$"<font color=\"LEVEL\">This purchase consumes {lesson.Cost} token(s).</font><br1><font color=\"LEVEL\">Refund: {RebirthConfig.REBIRTH_SKILL_REFUND_MODE}</font><br1><font color=\"66CC66\">Rebirth Skills Obtained</font><br1>{Owned(p,false)}<br1>"
                +(owned||full||poor?(owned?Grey("Already selected.")+"<br1>":"")+(full?Grey("Skill limit reached.")+"<br1>":"")+(poor?"<font color=FF6666>Not enough tokens.</font><br1>":"")
                    :$"<button value=\"Confirm\" action=\"bypass -h rebirth_confirmSkill {id}\" width=95 height=20 {BACK}<br1>")
                +$"<button value=\"Return\" action=\"bypass -h rebirth_selectskills\" width=95 height=20 {BACK}</center></body></html>"));
        }
    }
}
