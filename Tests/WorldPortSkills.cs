using HighFiveWorld;

internal static partial class WorldPortChecks
{
    const int SLASH=5,TOP=31;
    static Seat Duelist(TestWorld t,int level=85)
    {
        var a=new Seat(t,"Anna",level,Giran);a.World.setPlayerClass(88);a.World.addSkill(SkillData.getInstance().getSkill(SLASH,TOP)!,true);a.World.addSkill(SkillData.getInstance().getSkill(SLASH,TOP)!,true);
        a.World.P.Sp=500_000_000;a.World.P.Grant(57,500_000_000);foreach(int book in new[]{6622,9625,9626,9627})a.World.P.Grant(book,50);a.Turn();return a;
    }
    static int[] Ints(byte[] packet,int skip)=>Enumerable.Range(0,(packet.Length-skip)/4).Select(i=>BitConverter.ToInt32(packet,skip+i*4)).ToArray();
    static int Rank(Seat s)=>s.World.P.Learned[SLASH];
    static void SkillWork()
    {
        Add("SkillLevels","plain levels keep their own values and enchanted ones follow their route",()=>
        {
            Skill At(int id,int level)=>SkillData.getInstance().getSkill(id,level)??throw new InvalidDataException($"{id}-{level}");
            Same(74,At(SLASH,31).getMagicLevel(),"plain");Same("NONE",At(SLASH,31).AttributeType,"no element without a route");
            Same(76,At(SLASH,101).getMagicLevel(),"first step");Same(85,At(SLASH,130).getMagicLevel(),"last step");Same(31,At(SLASH,101).getLevel(),"still level 31");Same(101,At(SLASH,101).getSubLevel(),"route step");
            Same("FIRE",At(SLASH,301).AttributeType,"fire route");Same(1,At(SLASH,301).AttributeValue,"-1+1*2");Same(5,At(SLASH,303).AttributeValue,"-1+3*2");Same(6,At(SLASH,304).AttributeValue,"4+1*2");Same("WATER",At(SLASH,401).AttributeType,"water route");
            Check(At(SLASH,130).Effects.Max(e=>e.Number("power"))==4061&&At(SLASH,31).Effects.Single().Number("power")==3196,"route one adds power");
            Check(SkillData.getInstance().getSkill(SLASH,100)==null&&SkillData.getInstance().getSkill(SLASH,131)==null&&SkillData.getInstance().getSkill(SLASH,801)==null&&SkillData.getInstance().getSkill(3,101)==null,"nothing beyond the routes");
        });
        Add("SkillLevels","every step of every route can be read and leads on from the one before",()=>
        {
            int count=0,routes=0;
            for(int id=1;id<1600;id++)
                if(EnchantRoutes.Of(id) is {} way)
                    foreach(int route in way.Ways)
                    {
                        routes++;int step=1;for(;;step++){int level=route*100+step;if(SkillData.getInstance().getSkill(id,level) is not {} s)break;count++;Same(level,s.getSubLevel(),"sub");Same(way.Top,s.getLevel(),"level");if(way.Last(level)){step++;break;}}
                        Check(step>1,$"skill {id} route {route} has no steps");
                    }
            Check(routes>1000&&count>routes*15,$"{routes} routes, {count} steps");
        });
        Add("SkillEnchant","the windows show routes and prices, only for those who qualify",()=>
        {
            var t=TestWorld.With();var a=Duelist(t);a.SendEx(ExClientPackets.REQUEST_EX_ENCHANT_SKILL_INFO,SLASH,31);var v=Ints(LastEx(a,ServerPackets.EX_ENCHANT_SKILL_INFO),0);
            Check(v.SequenceEqual([SLASH,31,1,0,7,101,201,301,401,501,601,701]),string.Join(',',v));
            a.SendEx(ExClientPackets.REQUEST_EX_ENCHANT_SKILL_INFO_DETAIL,0,SLASH,101);v=Ints(LastEx(a,ServerPackets.EX_ENCHANT_SKILL_INFO_DETAIL),0);var step=EnchantRoutes.Of(SLASH)!.At(101)!;
            Check(v.SequenceEqual([0,SLASH,101,step.Sp,step.Chance(a.World),2,57,step.Adena,6622,1]),string.Join(',',v));
            a.SendEx(ExClientPackets.REQUEST_EX_ENCHANT_SKILL_INFO_DETAIL,1,SLASH,101);v=Ints(LastEx(a,ServerPackets.EX_ENCHANT_SKILL_INFO_DETAIL),0);Same(step.Sp*5,v[3],"safe costs five times");Same(9627,v[8],"another book");
            var young=new Seat(t,"Bert",75,Giran);young.World.setPlayerClass(88);young.World.addSkill(SkillData.getInstance().getSkill(SLASH,TOP)!,true);young.World.P.Sp=100_000_000;young.SendEx(ExClientPackets.REQUEST_EX_ENCHANT_SKILL,SLASH,101);
            Check(Said(young,SystemMessageId.YOU_CANNOT_USE_THE_SKILL_ENHANCING_FUNCTION_ON_THIS_LEVEL_YOU_CAN_USE_THE_CORRESPONDING_FUNCTION_ON_LEVELS_HIGHER_THAN_76LV)&&Rank(young)==31,"too young");
            var second=new Seat(t,"Cora",80,Giran);second.World.setPlayerClass(2);second.SendEx(ExClientPackets.REQUEST_EX_ENCHANT_SKILL,SLASH,101);
            Check(Said(second,SystemMessageId.YOU_CANNOT_USE_THE_SKILL_ENHANCING_FUNCTION_IN_THIS_CLASS_YOU_CAN_USE_CORRESPONDING_FUNCTION_WHEN_COMPLETING_THE_THIRD_CLASS_CHANGE),"no third class");
        });
        Add("SkillEnchant","success climbs, failure falls to the start, the safe way holds, and both are paid for",()=>
        {
            var t=TestWorld.With();var a=Duelist(t);a.World.P.Keys(a.World.Q.InitialJob).Add(new(5,HighFiveQuests.ShortcutKind.SKILL,SLASH,31));int won=0,lost=0;
            for(int i=0;i<40;i++)
            {
                int before=Rank(a),level=before<=100?101:before+1;long adena=a.World.P.Bag.GetValueOrDefault(57);int sp=a.World.P.Sp,books=(int)a.World.P.Bag.GetValueOrDefault(6622);var step=EnchantRoutes.Of(SLASH)!.At(level)!;
                a.SendEx(ExClientPackets.REQUEST_EX_ENCHANT_SKILL,SLASH,level);
                Same(adena-step.Adena,a.World.P.Bag.GetValueOrDefault(57),"adena");Same(sp-step.Sp,a.World.P.Sp,"sp");Same(books-(level==101?1:0),(int)a.World.P.Bag.GetValueOrDefault(6622),"a book for the first step only");
                if(Rank(a)==level)won++;else {Same(31,Rank(a),"back to the start");lost++;}
                Same(Rank(a),a.World.P.Keys(a.World.Q.InitialJob).Find(k=>k.Kind==HighFiveQuests.ShortcutKind.SKILL&&k.Id==SLASH)!.Level,"key follows");Same(Rank(a),a.World.getKnownSkill(SLASH)!.Rank,"in use");
                if(level==130)break;
            }
            Check(won>5,"some succeed");
            a.World.addSkill(SkillData.getInstance().getSkill(SLASH,129)!,true);a.World.P.Grant(9627,200);bool held=false,made=false;
            for(int i=0;i<200&&!(held&&made);i++){if(Rank(a)==130)a.World.addSkill(SkillData.getInstance().getSkill(SLASH,129)!,true);a.World.P.Sp=500_000_000;a.World.P.Grant(57,50_000_000);a.SendEx(ExClientPackets.REQUEST_EX_ENCHANT_SKILL_SAFE,SLASH,130);held|=Rank(a)==129;made|=Rank(a)==130;Check(Rank(a) is 129 or 130,"never back to the start");}
            Check(held&&made,"both outcomes seen");a.World.addSkill(SkillData.getInstance().getSkill(SLASH,130)!,true);
            a.SendEx(ExClientPackets.REQUEST_EX_ENCHANT_SKILL_SAFE,SLASH,131);Same(130,Rank(a),"nothing above");a.SendEx(ExClientPackets.REQUEST_EX_ENCHANT_SKILL_INFO,SLASH,130);Same(0,Ints(LastEx(a,ServerPackets.EX_ENCHANT_SKILL_INFO),0)[2],"marked as the last");
        });
        Add("SkillEnchant","untraining gives four fifths of the SP back, another route may cost steps",()=>
        {
            var t=TestWorld.With();var a=Duelist(t);a.World.addSkill(SkillData.getInstance().getSkill(SLASH,102)!,true);int sp=a.World.P.Sp;var step=EnchantRoutes.Of(SLASH)!.At(102)!;
            a.SendEx(ExClientPackets.REQUEST_EX_ENCHANT_SKILL_UNTRAIN,SLASH,101);Same(101,Rank(a),"one down");Same(sp+(int)(step.Sp*.8),a.World.P.Sp,"sp back");
            a.SendEx(ExClientPackets.REQUEST_EX_ENCHANT_SKILL_UNTRAIN,SLASH,100);Same(31,Rank(a),"plain again");a.SendEx(ExClientPackets.REQUEST_EX_ENCHANT_SKILL_UNTRAIN,SLASH,31);Same(31,Rank(a),"no further");
            var seen=new HashSet<int>();
            for(int i=0;i<60;i++){a.World.P.Sp=500_000_000;a.World.P.Grant(57,5_000_000);a.World.P.Grant(9626,1);a.World.addSkill(SkillData.getInstance().getSkill(SLASH,110)!,true);a.SendEx(ExClientPackets.REQUEST_EX_ENCHANT_SKILL_ROUTE_CHANGE,SLASH,310);seen.Add(Rank(a));}
            Check(seen.SetEquals([310,309,308,307]),string.Join(',',seen));Same("FIRE",a.World.getKnownSkill(SLASH)!.AttributeType,"burns now");
            a.SendEx(ExClientPackets.REQUEST_EX_ENCHANT_SKILL_ROUTE_CHANGE,SLASH,301);Check(seen.Contains(Rank(a))&&Rank(a)>300,"only to the same step");
            var again=new Seat(t,"Anna",85,Giran,0,a.Hero);Same(Rank(a),again.World.getKnownSkill(SLASH)!.Rank,"kept after coming back");
        });
        Add("SkillEnchant","nothing is taken when a book, adena or SP is missing or in a fight",()=>
        {
            var t=TestWorld.With();var a=Duelist(t);
            void Refused(SystemMessageId why){int sp=a.World.P.Sp;long adena=a.World.P.Bag.GetValueOrDefault(57),book=a.World.P.Bag.GetValueOrDefault(6622);a.SendEx(ExClientPackets.REQUEST_EX_ENCHANT_SKILL,SLASH,101);Check(Said(a,why),why.ToString());Check(Rank(a)==31&&sp==a.World.P.Sp&&adena==a.World.P.Bag.GetValueOrDefault(57)&&book==a.World.P.Bag.GetValueOrDefault(6622),"untouched");}
            a.World.FightUntil=GameWorld.Now+15000;Refused(SystemMessageId.YOU_CANNOT_USE_THE_SKILL_ENHANCING_FUNCTION_IN_THIS_CLASS_YOU_CAN_USE_THE_SKILL_ENHANCING_FUNCTION_UNDER_OFF_BATTLE_STATUS_AND_CANNOT_USE_THE_FUNCTION_WHILE_TRANSFORMING_BATTLING_AND_ON_BOARD);a.World.FightUntil=0;
            a.World.P.Sp=10;Refused(SystemMessageId.YOU_DO_NOT_HAVE_ENOUGH_SP_TO_ENCHANT_THAT_SKILL);a.World.P.Sp=100_000_000;a.World.P.Grant(6622,-50);Refused(SystemMessageId.YOU_DO_NOT_HAVE_ALL_OF_THE_ITEMS_NEEDED_TO_ENCHANT_THAT_SKILL);
            a.World.P.Grant(6622,1);a.World.P.Grant(57,-a.World.P.Bag.GetValueOrDefault(57));Refused(SystemMessageId.YOU_DO_NOT_HAVE_ALL_OF_THE_ITEMS_NEEDED_TO_ENCHANT_THAT_SKILL);
        });
    }
}
