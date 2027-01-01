using HighFiveWorld;
using M=SystemMessageId;

/// <summary>Numbers that grow too large, the most effects one may carry, level gaps, novices' gifts and commands typed with a slash.</summary>
internal static partial class WorldPortChecks
{
    static string Page(Seat s)=>System.Text.Encoding.Unicode.GetString(s.Packets.Last(b=>b[0]==(byte)ServerPackets.NPC_HTML_MESSAGE)[5..^4]);
    static void Limits()
    {
        Add("Limits","a weapon enchanted beyond all measure stays strong instead of turning negative",()=>
        {
            Same((int.MaxValue,int.MinValue,0,-3),(Java.Int(1e20),Java.Int(-1e20),Java.Int(double.NaN),Java.Int(-3.9)),"as Java turns numbers");
            var t=TestWorld.With();var a=new Seat(t,"Anna",85,Steppe,123);Pass(t,500,a);
            var bow=Give(a,15912);bow.Enchant=50000;Give(a,9637,1000);UseIt(a,bow);Pass(t,1000,a);Check(bow.Worn,"worn");
            Same(999999,a.World.getPAtk(),"no more than MaxPAtk");int most=PlayerConfig.MAX_PATK;PlayerConfig.MAX_PATK=int.MaxValue;
            try
            {
            Check(a.World.getPAtk()>1_000_000,"strength "+a.World.getPAtk());
            // What the staff's speed adds multiplies it once more: that is how it went over the edge.
            t.W.Activate();SkillData.getInstance().getSkill(7029,4)!.applyEffects(a.World,a.World);Same(int.MaxValue,a.World.getPAtk(),"as much as there is");a.Packets.Clear();a.Game.Refresh(a.Hero).Wait();a.Turn();
            int strength=a.World.getPAtk();Check(a.Game.Actor!=null&&WorldPackets.Info(a.Hero).AsSpan().IndexOf(BitConverter.GetBytes(int.MinValue))<0,"no negative number in the status window");
            var prey=Put(t,20120,a.World,60);t.Run(500);a.Turn();double hp=prey.getCurrentHp();Fit(a);
            for(int i=0;i<60&&!prey.isDead();i++){if(i%10==0)a.Send(ClientPackets.ATTACK_REQUEST,prey.ObjectId,a.Hero.X,a.Hero.Y,a.Hero.Z,(byte)0);Pass(t,250,a);}
            Check(prey.isDead()||prey.getCurrentHp()<hp,$"blows of {strength} hurt");
            }
            finally{PlayerConfig.MAX_PATK=most;}
        });
        Add("Limits","twenty blessings and twelve songs, more with Divine Inspiration, the oldest go first",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",80,Steppe);Pass(t,500,a);t.W.Activate();var p=a.World;foreach(var b in p.Effects.Active.ToArray())p.stopSkillEffects(SkillFinishType.REMOVED,b.getSkill().getId());
            var kinds=new HashSet<AbnormalType>();var some=Enumerable.Range(1000,500).Concat(Enumerable.Range(264,110)).Select(i=>SkillData.getInstance().getSkill(i,1)).OfType<Skill>()
                .Where(s=>s.isContinuous()&&s.HasAbnormalType&&s.getAbnormalType()!=AbnormalType.NONE&&EffectList.Shelf(s) is "BUFF" or "DANCE").Where(s=>kinds.Add(s.getAbnormalType())).ToArray();
            int Count(string kind)=>p.Effects.Active.Count(b=>EffectList.Shelf(b.getSkill())==kind);
            var given=new List<Skill>();
            foreach(var s in some.Where(s=>EffectList.Shelf(s)=="BUFF")){s.applyEffects(p,p);if(p.Effects.Active.Any(b=>b.getSkill()==s))given.Add(s);if(given.Count==27)break;}
            Check(given.Count>=25,"enough different ones: "+given.Count);Same(20,Count("BUFF"),"blessings");Check(p.Effects.Active.All(b=>b.getSkill()!=given[0])&&p.Effects.Active.Any(b=>b.getSkill()==given[^1]),"the oldest are gone");
            foreach(var s in some.Where(s=>EffectList.Shelf(s)=="DANCE"))s.applyEffects(p,p);Check(Count("DANCE") is >0 and <=12,"songs "+Count("DANCE"));Same(20,Count("BUFF"),"songs take no place of blessings");
            p.addSkill(SkillData.getInstance().getSkill(1405,4)!);Same(24,p.Effects.BuffLimit,"four more");foreach(var s in given){s.applyEffects(p,p);}Same(24,Count("BUFF"),"room for four more");
        });
        Add("Limits","monsters of 78 and above shrug off those far below them",()=>
        {
            var t=TestWorld.With();t.W.Activate();var a=new Seat(t,"Anna",70,Steppe);Pass(t,500,a);
            var high=WorldScript.addSpawn(NpcOf(80),a.World.getLocation())!;var low=WorldScript.addSpawn(NpcOf(75),a.World.getLocation())!;
            Same(.55,Combat.BlowGap(a.World,high,false),"ten levels");Same(1d,Combat.BlowGap(a.World,low,false),"below 78 nothing changes");
            var b=new Seat(t,"Bert",80,Steppe);Same(1d,Combat.BlowGap(b.World,high,false),"equal levels");
        });
        Add("Limits","the fighting stance outlasts a kill, so the light of the shot is seen on the monster",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",85,Steppe,123);Pass(t,500,a);var bow=Give(a,15912);bow.Enchant=50000;Give(a,9637,1000);Give(a,1467,1000);UseIt(a,bow);Pass(t,1000,a);
            a.SendEx(ExClientPackets.REQUEST_AUTO_SOULSHOT,1467,1);
            for(int k=0;k<2;k++)
            {
                var prey=Put(t,20120,a.World,400);Pass(t,300,a);a.Send(ClientPackets.ACTION,prey.ObjectId,0,0,0,(byte)0);a.Packets.Clear();a.Send(ClientPackets.ATTACK_REQUEST,prey.ObjectId,a.Hero.X,a.Hero.Y,a.Hero.Z,(byte)0);
                var film=Film(t,a,4000);var shot=Of(film,ServerPackets.ATTACK);Check(prey.isDead()&&shot.Count(s=>(s.Body[13]&0x80)==0)==1,"one shot, one kill");Same(0x15,shot[^1].Body[13]&0x1F,"the light of an S soulshot, though the weapon is S84");
                Same(k==0?1:0,Of(film,ServerPackets.AUTO_ATTACK_START).Count,"raised once");Same(0,Of(film,ServerPackets.AUTO_ATTACK_STOP).Count,"not lowered by the kill");
            }
            var after=Film(t,a,16000);Same(1,Of(after,ServerPackets.AUTO_ATTACK_STOP).Count,"lowered later");
        });
        Add("Limits","nobody shoots again at a monster that the bolt on its way will kill",()=>
        {
            foreach(int haste in new[]{0,4})
            {
                var t=TestWorld.With();var a=new Seat(t,"Anna",85,Steppe,123);Pass(t,500,a);var bow=Give(a,15912);bow.Enchant=50000;Give(a,9637,1000);UseIt(a,bow);Pass(t,1000,a);
                if(haste>0){t.W.Activate();SkillData.getInstance().getSkill(7029,haste)!.applyEffects(a.World,a.World);}
                for(int k=0;k<3;k++)
                {
                    var prey=Put(t,20120,a.World,800);Pass(t,300,a);a.Send(ClientPackets.ACTION,prey.ObjectId,0,0,0,(byte)0);a.Packets.Clear();a.Send(ClientPackets.ATTACK_REQUEST,prey.ObjectId,a.Hero.X,a.Hero.Y,a.Hero.Z,(byte)0);
                    var film=Film(t,a,5000);while(!prey.isDead()&&film.Count<5000)film.AddRange(Film(t,a,3000));var shots=Of(film,ServerPackets.ATTACK);Check(prey.isDead(),"fell at haste "+haste);
                    // A bolt that misses is followed by another one.
                    Same(1,shots.Count(s=>(s.Body[13]&0x80)==0),$"one shot is enough at haste {haste}");Same(0L,prey.Coming,"nothing left in the air");
                }
            }
        });
        Add("Limits","a form brings its own skills, the one that ends it among them, and takes them away again",()=>
        {
            Same(111,TransformData.All.Count,"forms");
            var t=TestWorld.With();var a=new Seat(t,"Anna",80,Steppe,123);var b=new Seat(t,"Bert",80,Steppe);Pass(t,1000,a,b);t.W.Activate();var p=a.World;
            p.addSkill(SkillData.getInstance().getSkill(1204,2)!,true);p.addSkill(SkillData.getInstance().getSkill(239,5)!,true);Pass(t,1000,a);
            Dictionary<int,int> Window(){var body=WorldPackets.Skills(a.Hero);Dictionary<int,int> all=[];for(int i=0,n=BitConverter.ToInt32(body,1);i<n;i++)all[BitConverter.ToInt32(body,5+i*14+8)]=BitConverter.ToInt32(body,5+i*14);return all;}
            var usual=Window();Check(usual[1204]==0&&usual[239]==1&&!usual.ContainsKey(619),"as learned");double speed=p.getRunSpeed(),tall=p.getCollisionHeight();
            a.Packets.Clear();SkillData.getInstance().getSkill(541,1)!.applyEffects(p,p);Pass(t,500,a,b);
            Check(p.isTransformed(),"transformed");int id=p.getTransformationId();var form=TransformData.All[id];
            var now=Window();Check(now.ContainsKey(619)&&!now.ContainsKey(1204)&&now.ContainsKey(239),"skills of the form, passives stay");Check(form.SkillsAt(false,80).Keys.All(now.ContainsKey),"all of them");
            Check(a.Got(ServerPackets.SKILL_LIST)&&a.GotEx(ServerPackets.EX_BASIC_ACTION_LIST)&&a.Got(ServerPackets.USER_INFO),"the client is told");
            Same(form.Of(false)!.Height,p.getCollisionHeight(),"height");Same(form.Of(false)!.Number("run"),new HighFiveQuests.GearSheet(p.P,Realm.Jobs[a.Hero.Job]).BarePace("runSpd"),"pace");
            Check(p.getKnownSkill(619)!=null&&p.FormAllows(619),"can be cast");Check(!Gestures.Do(p,10)&&p.Stall==null,"no store as a beast");
            a.Packets.Clear();a.Send(ClientPackets.REQUEST_MAGIC_SKILL_USE,619,0,(byte)0);Pass(t,5000,a,b);
            Check(!p.isTransformed()&&!p.isAffectedBySkill(541),"human again");Check(Window().OrderBy(x=>x.Key).SequenceEqual(usual.OrderBy(x=>x.Key)),"own skills back");
            Check(a.Got(ServerPackets.SKILL_LIST)&&a.GotEx(ServerPackets.EX_BASIC_ACTION_LIST),"told again");Same((speed,tall),(p.getRunSpeed(),p.getCollisionHeight()),"as before");Check(p.getKnownSkill(619)==null,"forgotten");
            // Forms whose skills come one by one, forms that cannot fight, stances and time running out.
            var grown=TransformData.All.Values.First(f=>f.Of(false)!.Later.Length>0&&f.Of(false)!.Later.Max(s=>s.MinLevel)>80);Check(grown.SkillsAt(false,85).Count>=grown.SkillsAt(false,40).Count&&!grown.SkillsAt(false,40).SequenceEqual(grown.SkillsAt(false,85)),"more with every level");
            Check(p.transform(105),"a rabbit");Check(!p.FormAllows(1204)&&p.FormAllows(619),"nothing of its own");p.untransform();
            Check(p.transform(312)&&!p.isTransformed()&&p.isInStance()&&p.getTransformationId()==0,"a stance is no form");p.untransform();
            Check(!p.transform(8),"no flight outside Gracia");
            p.transform(301);Same(("Zariche",""),(p.ShownName,p.ShownTitle),"the sword has a name");p.untransform();
            foreach(var f in TransformData.All.Values)foreach(var s in f.SkillsAt(false,85))Check(SkillData.getInstance().getSkill(s.Key,s.Value)!=null,$"skill {s} of form {f.Id}");
        });
        Add("Limits","guides bless the young and turn the grown away",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",20,Steppe);Pass(t,500,a);t.W.Activate();var guide=Put(t,30598,a.World,40);Pass(t,300,a);
            foreach(var x in a.World.Effects.Active.ToArray())a.World.stopSkillEffects(SkillFinishType.REMOVED,x.getSkill().getId());
            Check(Novices.Bless(a.World,guide,false),"answers");foreach(int id in new[]{4322,4323,5637,4324,4325,4326,4327})Check(a.World.Effects.Active.Any(b=>b.getSkill().getId()==id),"has "+id);
            a.Packets.Clear();Novices.Bless(a.World,guide,true);a.Turn();Check(Page(a).Length>0,"no servitor");
            var old=new Seat(t,"Bert",80,Steppe);Pass(t,300,old);old.Packets.Clear();t.W.Activate();int before=old.World.Effects.Active.Count;Novices.Bless(old.World,guide,false);old.Turn();Same(before,old.World.Effects.Active.Count,"nothing for the grown");Check(Page(old).Length>0,"told why");
        });
        Add("Limits","slash commands: wars, penalties, instance times, birthday and sieges",()=>
        {
            var t=TestWorld.With();var (a,own)=House(t,"Anna","Oaks");var (b,two)=House(t,"Bert","Elms");var (d,three)=House(t,"Dora","Firs");Pass(t,300,a,b,d);
            void Ask(Seat s,int id){s.Packets.Clear();s.Send(ClientPackets.BYPASS_USER_CMD,id);s.Turn();}
            own.Wars.Add(two.Id);Ask(a,88);Check(Said(a,M.CLANS_YOU_VE_DECLARED_WAR_ON)&&Said(a,M.S1_NO_ALLIANCE_EXISTS),"declared");Ask(b,88);Check(!Said(b,M.S1_NO_ALLIANCE_EXISTS),"not by them");Ask(b,89);Check(Said(b,M.S1_NO_ALLIANCE_EXISTS),"on them");
            two.Wars.Add(own.Id);Ask(a,88);Check(!Said(a,M.S1_NO_ALLIANCE_EXISTS),"no longer one-sided");Ask(a,90);Check(Said(a,M.WAR_LIST)&&Said(a,M.S1_NO_ALLIANCE_EXISTS),"mutual");
            Ask(a,100);Check(Page(a).Contains("No penalty is imposed."),"clean");own.NoMembersUntil=GameWorld.Millis/1000+86400;Ask(a,100);Check(Page(a).Contains("Unable to invite a clan member.")&&!Page(a).Contains("No penalty"),"one penalty");
            Ask(a,114);Check(Said(a,M.THERE_IS_NO_INSTANCE_ZONE_UNDER_A_TIME_LIMIT),"free");a.World.P.InstanceLocks[123]=GameWorld.Millis+7_260_000;Ask(a,114);Check(Said(a,M.INSTANCE_ZONE_TIME_LIMIT)&&Said(a,M.S1_WILL_BE_AVAILABLE_FOR_RE_USE_AFTER_S2_HOUR_S_S3_MINUTE_S),"locked");
            a.World.P.BornAt=GameWorld.Millis;Ask(a,126);Check(Said(a,M.C1_S_BIRTHDAY_IS_S3_S4_S2),"birthday");
            Ask(a,99);Check(Said(a,M.ONLY_A_CLAN_LEADER_THAT_IS_A_NOBLESSE_CAN_VIEW_THE_SIEGE_WAR_STATUS_WINDOW_DURING_A_SIEGE_WAR),"no siege");
        });
        Add("Limits","the siege report counts who fell",()=>
        {
            var (t,a,own,b,two,_,_)=Battle();t.W.Activate();var ring=War(t).getCastle().getResidenceZone().getSpawnLoc()!;a.World.setNoble(true);a.Walk(ring);b.Walk(ring);Pass(t,300,a,b);
            a.World.onKillUpdatePvPKarma(b.World);Same((1,0,0,1),(own.SiegeKills,own.SiegeDeaths,two.SiegeKills,two.SiegeDeaths),"counted");Same(0,a.World.getKarma(),"no murder");
            a.Packets.Clear();a.Send(ClientPackets.BYPASS_USER_CMD,99);a.Turn();Check(Page(a).Contains("Kills: 1")&&Page(a).Contains("Anna")&&Page(a).Contains("Castle Siege in Progress"),"report");
        });
        Add("Limits","who carries too much stays where he is, and a far NPC is walked to before it talks",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",40,Steppe);Pass(t,500,a);var guide=Put(t,30598,a.World,900);Pass(t,1000,a);a.Packets.Clear();
            a.Send(ClientPackets.ACTION,guide.ObjectId,0,0,0,(byte)0);a.Send(ClientPackets.ACTION,guide.ObjectId,0,0,0,(byte)0);bool Talks()=>a.Packets.Any(x=>x[0]==(byte)ServerPackets.NPC_HTML_MESSAGE);
            Check(!Talks(),"too far to talk");for(int i=0;i<60&&!Talks();i++)Pass(t,250,a);Check(Talks(),"arrived and talked");Check(a.World.calculateDistance2D(guide)<=250,"near");
            int x=a.Hero.X;Give(a,1865,5_000_000);Pass(t,500,a);a.Packets.Clear();t.W.Activate();a.Game.Click(a.Hero,x+300,a.Hero.Y,a.Hero.Z,GameWorld.Now);Pass(t,2000,a);
            Check(Said(a,M.YOU_CANNOT_MOVE_YOU_ARE_TOO_ENCUMBERED),"told");Same(x,a.Hero.X,"did not move");
        });
    }
    /// <summary>Any ordinary monster of a level.</summary>
    static int NpcOf(int level)=>NpcData.getInstance().getTemplates(n=>n.Level==level&&n.Kind=="Monster").OrderBy(n=>n.Id).First().Id;
}
