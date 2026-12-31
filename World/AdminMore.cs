namespace HighFiveWorld;
using System.Globalization;
using HighFiveQuests;
using static Wire;
using M=SystemMessageId;
internal sealed partial class Player
{
    /// <summary>A change of name or sex on its way to the character that is played.</summary>
    internal Func<Hero,Hero>? Recast;
    /// <summary>Where the connection comes from and the five hops the client reported on the way in.</summary>
    internal string Address="";
    internal byte[] Trace=[];
    /// <summary>The staff member flies about unseen, looking through a free camera.</summary>
    internal bool FreeLook;
    /// <summary>Sets vitality to a number of points (setVitalityPoints).</summary>
    internal void setVitalityPoints(int points)
    {
        updateVitalityPoints(Math.Clamp(points,LEAST_VITALITY,MOST_VITALITY)-P.Vitality,false,true);
        Post(WorldPackets.Extended(ServerPackets.EX_VITALITY_POINT_INFO,P.Vitality));Changed();
    }
    internal static int VitalityOf(int level)=>level<=0?LEAST_VITALITY:vigourSteps[level-1];
    /// <summary>Turns the purple name on or off.</summary>
    internal void updatePvPFlag(int flag){if(flag==0)stopPvPFlag();else FlagFor(PvpConfig.PVP_NORMAL_TIME);}
    /// <summary>The hero with a change of name or sex, if one is due. The caller holds the hero.</summary>
    internal Hero? Recasting(Hero h)
    {
        if(Recast is not {} change)return null;
        Recast=null;h=change(h);
        Q.Name=h.Name;P.Female=h.Sex==1;GameWorld.Current.Clans.Known(h);
        return h;
    }
}
internal static partial class Admin
{
    /// <summary>Privileges, points, vitality and cameras (AdminPremium, AdminPcCafePoints, AdminGamePoints, AdminVitality, AdminCamera, AdminFreeCam).</summary>
    static void Means(Register On)
    {
        const string who="Please enter a valid account name.";
        bool Page(Call c)=>c.Show("premium_menu.htm");
        bool Status(Call c,Action<string,string> run)
        {
            if(c.Arg(1) is not {} name)c.Say(who);
            else if(!PremiumSystemConfig.PREMIUM_SYSTEM_ENABLED)c.GM.sendMessage("Premium system is disabled.");
            else run(name,Premium.Kind+" "+name);
            return Page(c);
        }
        On("premium_menu",null,Page);
        On("premium_add1 premium_add2 premium_add3",null,c=>Status(c,(name,shown)=>
        {
            Premium.Add(name,30*(c.Name[^1]-'0'));c.GM.sendMessage($"{shown} will now have premium status until {Premium.Date(Premium.Until(name))}.");
        }));
        On("premium_info",null,c=>Status(c,(name,shown)=>c.GM.sendMessage(Premium.Until(name) is >0 and var end?$"{shown} has premium status until {Premium.Date(end)}.":shown+" has no premium status.")));
        On("premium_remove",null,c=>Status(c,(name,shown)=>c.GM.sendMessage(shown+(Premium.Remove(name)?" has no longer premium status.":" has no premium status."))));

        On("pccafepoints",null,c=>
        {
            var p=TargetOrSelf(c);int most=PremiumSystemConfig.PC_CAFE_MAX_POINTS;
            bool Menu()=>c.Show("pccafe.htm",("points",FormatUtil.formatAdena(p.P.CafePoints)),("targetName",p.getName()));
            if(c.Count==0)return Menu();
            if(c.Count==1)return true;
            if(c.Int(2) is not {} value){Menu();return c.Say("Invalid Value!");}
            void More(Player one){CafePoints.Change(one,value);one.sendMessage($"Admin increased your PC Cafe point(s) by {value}!");}
            switch(c.Arg(1))
            {
                case "set":
                    if(value>most){Menu();return c.Say($"You cannot set more than {most} PC points!");}
                    value=Math.Max(0,value);CafePoints.Set(p,value);CafePoints.Show(p,value,0);
                    p.sendMessage($"Admin set your PC Cafe point(s) to {value}!");c.Say($"You set {value} PC Cafe point(s) to player {p.getName()}");break;
                case "increase":
                    if(p.P.CafePoints>=most){Menu();c.GM.sendMessage(p.getName()+" already have max count of PC points!");return true;}
                    More(p);c.Say($"You increased PC Cafe point(s) of {p.getName()} by {value}");break;
                case "decrease":
                    if(p.P.CafePoints==0){Menu();c.GM.sendMessage(p.getName()+" already have min count of PC points!");return true;}
                    CafePoints.Change(p,-value);p.sendMessage($"Admin decreased your PC Cafe point(s) by {value}!");c.Say($"You decreased PC Cafe point(s) of {p.getName()} by {value}");break;
                case "rewardOnline":
                    int range=c.Int(3)??0;
                    var all=(range<=0?World.getPlayers():World.getVisibleObjectsInRange<Player>(c.GM,range)).Where(o=>o.isOnline()&&!o.Detached).ToArray();foreach(var o in all)More(o);
                    c.Say($"You increased PC Cafe point(s) of all {(range<=0?"online ":"")}players ({all.Length}){(range<=0?"":" in range "+range)} by {value}.");break;
            }
            return Menu();
        });

        On("gamepoints",null,c=>c.Show("game_points.htm"));
        On("count_game_points",null,c=>
        {
            if(c.Target is not {} p)return c.Say("You must select a player first.");
            c.GM.sendMessage($"{p.getName()} has a total of {PrimeShop.Points(p)} game points.");return true;
        });
        void Points(string name,int least,Action<Call,Player,long> run)=>On(name,$"Usage: //{name} count",c=>
        {
            if(c.Long(1) is not {} by)return false;
            if(c.Target is not {} p){c.Tell(M.THAT_IS_AN_INCORRECT_TARGET);return false;}
            if(by<least){c.GM.sendMessage("Invalid game point count.");return false;}
            run(c,p,by);c.GM.sendMessage($"{p.getName()} has now a total of {PrimeShop.Points(p)} game points.");return true;
        });
        Points("add_game_points",1,(c,p,by)=>{long now=PrimeShop.Points(p);PrimeShop.Set(p,by>long.MaxValue-now?long.MaxValue:now+by);c.GM.sendMessage($"Added {by} game points to {p.getName()}.");});
        Points("set_game_points",0,(_,p,to)=>PrimeShop.Set(p,to));
        Points("subtract_game_points",1,(_,p,by)=>PrimeShop.Set(p,PrimeShop.Points(p)-by));

        void Vigour(string name,Func<Call,Player,bool> run)=>On(name,null,c=>
            !PlayerConfig.ENABLE_VITALITY?c.Say("Vitality is not enabled on the server!"):c.Target is {} p?run(c,p):c.Say("Target not found or not a player"));
        Vigour("set_vitality",(c,p)=>{if(c.Int(1) is not {} v)return c.Say("Incorrect vitality");p.setVitalityPoints(v);p.sendMessage("Admin set your Vitality points to "+v);return true;});
        Vigour("set_vitality_level",(c,p)=>
        {
            if(c.Int(1) is not (>=0 and <=4 and var level))return c.Say("Incorrect vitality level (0-4)");
            p.setVitalityPoints(Player.VitalityOf(level));p.sendMessage("Admin set your Vitality level to "+level);return true;
        });
        Vigour("full_vitality",(_,p)=>{p.setVitalityPoints(int.MaxValue);p.sendMessage("Admin completly recharged your Vitality");return true;});
        Vigour("empty_vitality",(_,p)=>{p.setVitalityPoints(0);p.sendMessage("Admin completly emptied your Vitality");return true;});
        Vigour("get_vitality",(c,p)=>{c.Say("Player vitality level: "+Player.VigourLevel(p.P.Vitality));return c.Say("Player vitality points: "+p.P.Vitality);});

        void Camera(string name,int count,string words,Func<Creature,int[],ServerPacket> make)=>On(name,$"Usage: //{name} {words}",c=>
        {
            if(c.GM.getTarget() is not Creature at)return c.Tell(M.YOUR_TARGET_CANNOT_BE_FOUND);
            var n=Enumerable.Range(1,c.Count).Select(c.Int).OfType<int>().ToArray();if(c.Count!=count||n.Length!=count)return false;
            c.GM.sendPacket(make(at,n));return true;
        });
        Camera("cam",10,"force angle1 angle2 time range duration relYaw relPitch isWide relAngle",(at,n)=>new SpecialCamera(at,n[0],n[1],n[2],n[3],n[4],n[5],n[6],n[7],n[8],n[9]));
        Camera("cam3",11,"force angle1 angle2 time range duration relYaw relPitch isWide relAngle unk",(at,n)=>new SpecialCamera(at,n[0],n[1],n[2],n[3],n[4],n[5],n[6],n[7],n[8],n[9],n[10]));
        On("camex","Usage: //camex force angle1 angle2 time duration relYaw relPitch isWide relAngle",c=>
        {
            if(c.GM.getTarget() is not Creature at)return c.Tell(M.YOUR_TARGET_CANNOT_BE_FOUND);
            var n=Enumerable.Range(1,c.Count).Select(c.Int).OfType<int>().ToArray();if(c.Count!=9||n.Length!=9)return false;
            c.GM.sendPacket(new SpecialCamera(at,c.GM,n[0],n[1],n[2],n[3],n[4],n[5],n[6],n[7],n[8]));return true;
        });
        On("freecam freelook",null,c=>
        {
            var p=c.GM;bool on=c.Arg(1)?.ToLowerInvariant() switch{"off"=>false,null=>!p.FreeLook,_=>true};
            if(on==p.FreeLook)return c.Say($"Freelook camera is already {(on?"enabled":"disabled")}.");
            p.FreeLook=on;
            if(on){p.setInvul(true);Vanish(p,true);}
            // The camera comes before the mode on the way in and after it on the way out.
            byte[] camera=Packet((int)ServerPackets.CAMERA_MODE,on?1:0),mode=WorldPackets.Extended(ServerPackets.EX_OLYMPIAD_MODE,(byte)(on?3:0));
            p.Post(on?camera:mode);p.Post(on?mode:camera);p.Changed();p.broadcastUserInfo();
            return c.Say($"Freelook camera {(on?"enabled":"disabled")}.");
        });
    }

    /// <summary>The rest of what can be done to single characters (AdminEditChar, AdminBuffs, AdminAugment, AdminTest).</summary>
    static void Faces(Register On)
    {
        On("setpvp","Usage: //setpvp <pvp_count>",c=>Alter(c,(p,v)=>
        {
            p.setPvpKills(v);PvpColours.Update(p);p.broadcastUserInfo();p.sendMessage("A GM changed your PVP count to "+v);c.GM.sendMessage(p.getName()+"'s PVP count changed to "+v);
        }));
        On("set_pvp_flag",null,c=>
        {
            if((c.GM.getTarget() as Creature)?.asPlayer() is not {} p)return c.Tell(M.INVALID_TARGET);
            p.updatePvPFlag(Math.Abs(p.getPvpFlag()-1));return true;
        });
        On("set_cp","Usage: //set_cp 1000",c=>
        {
            if(!double.TryParse(c.Arg(1),NumberStyles.Float,CultureInfo.InvariantCulture,out double v)||!double.IsFinite(v))return false;
            if(c.GM.getTarget() is not Creature who)return c.Tell(M.INVALID_TARGET);
            if(who is Player p){p.setCurrentCp(v);p.updateUserInfo();}
            return true;
        });
        On("changename","Usage: //changename new_name_for_target",c=>
        {
            if(c.Rest.Length==0)return false;
            if(c.Target is not {} p)return c.Tell(M.INVALID_TARGET);
            // The rule for new characters, or the realm could not tell the name from another any more.
            if(!Realm.Nameable(c.Rest))return c.Say("A name has 2 to 16 letters and digits and begins with a letter.");
            if(HighFiveWorld.People.Find(c.Rest)!=null)return c.Say($"Warning, player {c.Rest} already exists");
            string name=c.Rest;p.Recast+=h=>h with{Name=name};
            c.Say("Changed name to "+name);p.sendMessage("Your name has been changed by a GM.");return true;
        });
        On("setsex",null,c=>
        {
            if(c.Target is not {} p)return c.Tell(M.INVALID_TARGET);
            if(p.getRace()==Race.KAMAEL)return c.Say("The class of a Kamael belongs to its sex.");
            p.Recast+=h=>h with{Sex=1-h.Sex};p.sendMessage("Your gender has been changed by a GM");
            // A moment in another shape makes the client load the new looks.
            ThreadPool.schedule(()=>{if(p.Present&&!p.isTransformed()){p.transform(HORSE);ThreadPool.schedule(()=>{if(p.getTransformationId()==HORSE)p.untransform();},300);}},300);
            return true;
        });

        static Player[] Linked()=>[..World.getPlayers().Where(p=>!p.Detached&&p.Address.Length>0)];
        On("find_ip","Usage: //find_ip <www.xxx.yyy.zzz>",c=>
        {
            const int MOST=20;
            bool gone=c.Arg(1)=="disconnected";
            if(!gone&&!(c.Arg(1) is {} text&&text.Split('.').Length==4&&System.Net.IPAddress.TryParse(text,out _))){Also(c.GM,"show_characters 0");return false;}
            var all=gone?[..World.getPlayers().Where(p=>p.Detached)]:Linked().Where(p=>p.Address==c.Arg(1)).ToArray();
            return c.Show("ipfind.htm",("results",string.Concat(all.Take(MOST).Select(Row))),("number",all.Length>MOST?" more than "+MOST:all.Length),("ip",c.Arg(1)!),
                ("end",all.Length==0?"s. Maybe they got d/c? :)":all.Length>MOST?"s.<br>In order to avoid you a client crash I won't <br1>display results beyond the 20th character.":all.Length==1?".":"s."));
        });
        On("find_dualbox strict_find_dualbox","Usage: //find_dualbox [number > 0]",c=>
        {
            int least=c.Int(1)??2;if(least<1)return false;
            bool strict=c.Name.StartsWith("strict",StringComparison.OrdinalIgnoreCase);
            var all=Linked().GroupBy(p=>p.Address+(strict?" "+Convert.ToHexString(p.Trace):"")).Where(g=>g.Count()>=least).OrderByDescending(g=>g.Count()).Select(g=>(Ip:g.First().Address,Count:g.Count()));
            return c.Show("dualbox.htm",("multibox",least),("results",string.Concat(all.Select(g=>$"{LINK}find_ip {g.Ip}\">{g.Ip} ({g.Count})</a><br1>"))),("strict",strict?"strict_":""));
        });
        On("tracert",null,c=>
        {
            if((c.Arg(1) is {} name?World.getPlayer(name):c.Target) is not {} p)return c.Tell(M.INVALID_TARGET);
            if(p.Detached)return c.Say("Client is detached.");
            if(p.Address.Length==0)return c.Say("Client is null.");
            for(int i=0;i*4+4<=p.Trace.Length;i++)c.Say($"Hop{i}: {string.Join('.',p.Trace.Skip(i*4).Take(4))}");
            return true;
        });

        On("viewblockedeffects","Usage: //viewblockedeffects <objectId>",c=>
        {
            if(c.Int(1) is not {} id)return false;
            if(World.findObject(id) is not Creature who)return c.Say($"Target with object id {id} not found.");
            var slots=who.Effects.Working("BlockAbnormalSlot").SelectMany(e=>e.List("slot")).Distinct().ToArray();
            return Html(c.GM,$"<html><table width=\"100%\"><tr><td width=45>{Button("Main","admin",45)}</td><td width=180><center><font color=\"LEVEL\">Blocked effects of {who.getName()}</font></center></td><td width=45>{Button("Back","getbuffs "+id,45)}</td></tr></table><br>"
                +(slots.Length>0?"<br>Blocked buff slots: "+string.Concat(slots.Select(s=>"<br>"+s)):"")+"</html>");
        });
        // Only one of the two sets is ever given, and only where the settings ask for it.
        On("switch_gm_buffs",null,c=>
        {
            if(GeneralConfig.GM_GIVE_SPECIAL_SKILLS==GeneralConfig.GM_GIVE_SPECIAL_AURA_SKILLS)return c.Say("There is nothing to switch.");
            const int SINGLE=7041;
            bool aura=c.GM.getKnownSkill(SINGLE)!=null;StaffSkills.Give(c.GM,aura);
            return c.Say($"You have succefully changed to target {(aura?"aura":"one")} special skills.");
        });
        On("augment","Usage: //augment <item id> <option id>",c=>
        {
            if(c.Count<2)return false;
            if((c.GM.getTarget()??c.GM) is not Player p)return c.Tell(M.INVALID_TARGET);
            if(c.Int(1) is not {} item)return c.Say("No item with id "+c.Arg(1));
            if(p.P.Bag.Wearing.FirstOrDefault(i=>i.Id==item) is not {} on)return c.Say("No equipped item with id "+item);
            if(c.Int(2) is not {} option)return c.Say("No option with id "+c.Arg(2));
            on.Augment=option;p.WearSkills();p.Changed();return true;
        });
        On("skill_test","Command format is //skill_test <ID>",c=>
        {
            if(c.Int(1) is not {} id)return false;
            if(SkillData.getInstance().getSkill(id,1) is not {} skill)return true;
            var caster=c.GM.getTarget() as Creature??c.GM;if(caster!=c.GM)caster.setTarget(c.GM);
            caster.broadcastPacket(new MagicSkillUse(caster,c.GM,id,1,skill.getHitTime(),skill.getReuseDelay()));return true;
        });

        On("checkolympiad",null,c=>
        {
            static string Left(long ms){var t=TimeSpan.FromMilliseconds(Math.Max(0,ms));string One(int n,string unit)=>n==0?"":$"{n} {unit}{(n==1?"":"s")} ";return (One(t.Days,"day")+One(t.Hours,"hour")+One(t.Minutes,"minute")).TrimEnd();}
            static string Table(string what,string value)=>$"<tr><td width=120>{what}</td><td width=140><font color=\"LEVEL\">{value}</font></td></tr>";
            var book=GameWorld.Current.Save.Olympiad;long now=GameWorld.Millis;
            string Until(string what,long at)=>"<center><table width=280 bgcolor=\"000000\">"+Table(what,When(at))+Table("Time Left:",Left(at-now))+"</table></center><br>";
            return Html(c.GM,$"<html><title>Olympiad Period</title><body><center><table width=280><tr><td width=60>{Button("Main","admin",60,15)}</td><td width=150><center>Olympiad Info</center></td><td width=60>{Button("Back","admin2",60,15)}</td></tr></table></center><br>"
                +"<center><table width=280 bgcolor=\"000000\">"+Table("Current Time:",When(now))+"</table></center><br><br>"+Until("Olympiad End:",book.End)+Until("Weekly Change:",book.NextWeek)+"</body></html>");
        });
        On("setconfig","Usage: //setconfig <parameter> <value>",c=>
        {
            bool fine=false;
            if(float.TryParse(c.Arg(2),NumberStyles.Float,CultureInfo.InvariantCulture,out float v)&&float.IsFinite(v)&&v>=0)
            {
                fine=true;
                switch(c.Arg(1))
                {
                    case "RateXp":RatesConfig.RATE_XP=v;break;
                    case "RateSp":RatesConfig.RATE_SP=v;break;
                    case "RateDropSpoil":RatesConfig.RATE_SPOIL_DROP_CHANCE_MULTIPLIER=v;break;
                    case "EnchantChanceElementStone":PlayerConfig.ENCHANT_CHANCE_ELEMENT_STONE=v;break;
                    case "EnchantChanceElementCrystal":PlayerConfig.ENCHANT_CHANCE_ELEMENT_CRYSTAL=v;break;
                    case "EnchantChanceElementJewel":PlayerConfig.ENCHANT_CHANCE_ELEMENT_JEWEL=v;break;
                    case "EnchantChanceElementEnergy":PlayerConfig.ENCHANT_CHANCE_ELEMENT_ENERGY=v;break;
                    default:fine=false;break;
                }
            }
            if(fine)c.Say($"Config parameter {c.Arg(1)} set to {c.Arg(2)}");
            int n=0;
            string Row(string text,double value,string key)=>$"<tr><td><font color=\"LEVEL\">{text}</font> = {value.ToString("0.####",CultureInfo.InvariantCulture)}</td><td><edit var=\"param{++n}\" width=40 height=15></td><td>{Button("Set",$"setconfig {key} $param{n}",40,25)}</td></tr>";
            string Head(string text)=>$"<tr><td><font color=\"00AA00\">{text}:</font></td><td></td><td></td></tr>";
            Html(c.GM,$"<html><title>L2J :: Config</title><body><center><table width=270><tr><td width=60>{Button("Main","admin",60,25)}</td><td width=150>Config Server Panel</td><td width=60>{Button("Back","admin4",60,25)}</td></tr></table></center><br>"
                +"<center><table width=260><tr><td width=140></td><td width=40></td><td width=40></td></tr>"+Head("Drop")+Row("Rate EXP",RatesConfig.RATE_XP,"RateXp")+Row("Rate SP",RatesConfig.RATE_SP,"RateSp")+Row("Rate Drop Spoil",RatesConfig.RATE_SPOIL_DROP_CHANCE_MULTIPLIER,"RateDropSpoil")
                +"<tr><td width=140></td><td width=40></td><td width=40></td></tr>"+Head("Enchant")+Row("Enchant Element Stone",PlayerConfig.ENCHANT_CHANCE_ELEMENT_STONE,"EnchantChanceElementStone")+Row("Enchant Element Crystal",PlayerConfig.ENCHANT_CHANCE_ELEMENT_CRYSTAL,"EnchantChanceElementCrystal")
                +Row("Enchant Element Jewel",PlayerConfig.ENCHANT_CHANCE_ELEMENT_JEWEL,"EnchantChanceElementJewel")+Row("Enchant Element Energy",PlayerConfig.ENCHANT_CHANCE_ELEMENT_ENERGY,"EnchantChanceElementEnergy")+"</table></center></body></html>");
            return fine||c.Count==0;
        });
        // Java knows these two and does nothing with them.
        On("gmon set_mod",null,_=>true);
        On("move_defenders",null,c=>c.Say("Not implemented yet."));
    }
}
/// <summary>The special skills of the staff (GMGiveSpecialSkills, GMGiveSpecialAuraSkills). Neither set is ever saved.</summary>
internal static class StaffSkills
{
    static readonly Lazy<SkillHolder[]> single=new(()=>Tree("gameMasterSkillTree")),aura=new(()=>Tree("gameMasterAuraSkillTree"));
    static SkillHolder[] Tree(string file)=>[..System.Xml.Linq.XElement.Load(DataFile.At("skillTrees",file+".xml")).Descendants("skill").Select(s=>new SkillHolder((int)s.Attribute("skillId")!,(int)s.Attribute("skillLevel")!))];
    internal static void Give(Player p,bool wide)
    {
        foreach(var s in (wide?single:aura).Value)p.removeSkill(s.Id);
        foreach(var s in (wide?aura:single).Value)if(s.getSkill() is {} skill)p.addSkill(skill,false);
        p.sendSkillList();p.Changed();
    }
    internal static void Entered(Player p)
    {
        if(!p.isGM())return;
        if(GeneralConfig.GM_GIVE_SPECIAL_SKILLS)Give(p,false);
        if(GeneralConfig.GM_GIVE_SPECIAL_AURA_SKILLS)Give(p,true);
    }
}
/// <summary>Title and title colour of those who have won many fights (PvpTitleColor.ini).</summary>
internal static class PvpColours
{
    internal static void Update(Player p)
    {
        if(!PvpTitleColorConfig.PVP_COLOR_SYSTEM_ENABLED)return;
        int n=p.getPvpKills();
        (string Title,int Colour)? look=n>=PvpTitleColorConfig.PVP_AMOUNT5?(PvpTitleColorConfig.TITLE_FOR_PVP_AMOUNT5,PvpTitleColorConfig.NAME_COLOR_FOR_PVP_AMOUNT5)
            :n>=PvpTitleColorConfig.PVP_AMOUNT4?(PvpTitleColorConfig.TITLE_FOR_PVP_AMOUNT4,PvpTitleColorConfig.NAME_COLOR_FOR_PVP_AMOUNT4)
            :n>=PvpTitleColorConfig.PVP_AMOUNT3?(PvpTitleColorConfig.TITLE_FOR_PVP_AMOUNT3,PvpTitleColorConfig.NAME_COLOR_FOR_PVP_AMOUNT3)
            :n>=PvpTitleColorConfig.PVP_AMOUNT2?(PvpTitleColorConfig.TITLE_FOR_PVP_AMOUNT2,PvpTitleColorConfig.NAME_COLOR_FOR_PVP_AMOUNT2)
            :n>=PvpTitleColorConfig.PVP_AMOUNT1?(PvpTitleColorConfig.TITLE_FOR_PVP_AMOUNT1,PvpTitleColorConfig.NAME_COLOR_FOR_PVP_AMOUNT1):null;
        if(look is not {} to)return;
        p.P.Title=$"\u00AE {to.Title} \u00AE";p.P.TitleColor=to.Colour;p.Changed();
    }
}
