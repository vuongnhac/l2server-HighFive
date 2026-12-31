using HighFiveWorld;
using M=SystemMessageId;
using S=HighFiveQuests.SevenSigns;

/// <summary>The Seven Signs as the shared world plays them: periods, priests, servants of Mammon and the Festival of Darkness.</summary>
internal static partial class WorldPortChecks
{
    static readonly DateTime Contest=new(2024,1,1,18,0,0);
    const int MONDAY=10096*60,ANCIENT=5575,BLOOD=5901;
    /// <summary>A world in which a given second of the first contest is now.</summary>
    static TestWorld Signs(int seconds=3*86400)
    {
        var t=TestWorld.With();t.W.Activate();t.W.Signs.OverrideTime=Contest.AddSeconds(seconds);t.W.Signs.getCurrentPeriod();t.W.Signs.Ended.Clear();SignsKeeper.Own.Open();return t;
    }
    static void Until(TestWorld t,int seconds,params Seat[] all){t.W.Signs.OverrideTime=Contest.AddSeconds(seconds);Pass(t,1100,all);}
    static string Priest(TestWorld t,Seat s,Npc n,string words){s.Packets.Clear();t.W.Activate();NpcLinks.Run(s.World,n,words);s.Turn();return s.Page();}
    static bool Around(TestWorld t,int id)=>t.W.Objects.Values.OfType<Npc>().Any(n=>n.getId()==id&&n.Present);
    static (Seat[] Party,Npc Guide) Offerers(TestWorld t,int level,int side,int guide)
    {
        var all=Crowd(t,level,Steppe,"Anna","Bert","Cleo","Dora","Egon");var n=Put(t,guide,Steppe,60);
        foreach(var s in all)Check(t.W.Signs.Enroll(s.World.ObjectId,side,1),"on a side");Band(0,all);Pass(t,300,all);return (all,n);
    }
    static void Slay(TestWorld t,Npc n,Seat s){t.W.Activate();n.reduceCurrentHp(n.getMaxHp()*2,s.World,null);Check(n.isDead(),"dead");}
    static Seat Fighter(TestWorld t,string name){var s=new Seat(t,name,60,Steppe);s.World.P.Profession=2;return s;}
    static void Omens()
    {
        Add("Signs","the priest of Dawn takes a fee, the one of Dusk does not; each fights for one side only",()=>
        {
            var t=Signs();var a=Fighter(t,"Anna");var b=Fighter(t,"Bert");var c=new Seat(t,"Cleo",10,Steppe);Pass(t,500,a,b,c);var signs=t.W.Signs;
            var dawn=Put(t,31078,Steppe,40);var dusk=Put(t,31085,Steppe,60);a.World.P.Bag.Take(57,a.World.P.Bag.GetValueOrDefault(57));
            Check(Priest(t,c,dawn,"SevenSigns 33 2").Length>50&&signs.getPlayerCabal(c.World.ObjectId)==0,"beginners are turned away");Priest(t,c,dawn,"SevenSigns 4 2 1");Same(0,signs.getPlayerCabal(c.World.ObjectId),"also when they insist");
            Check(Priest(t,a,dawn,"SevenSigns 33 2").Contains("50,000"),"fee");Priest(t,a,dawn,"SevenSigns 4 2 1");Same(0,signs.getPlayerCabal(a.World.ObjectId),"not without it");
            Give(a,57,60000);Check(Priest(t,a,dawn,"SevenSigns 4 2 1").Contains("accepted"),"joined");Same(10000L,Has(a,57),"paid");Same((2,1),(signs.getPlayerCabal(a.World.ObjectId),signs.getPlayerSeal(a.World.ObjectId)),"side and seal");
            Check(Told(a,M.YOU_WILL_PARTICIPATE_IN_THE_SEVEN_SIGNS_AS_A_MEMBER_OF_THE_LORDS_OF_DAWN),"told");Priest(t,a,dawn,"SevenSigns 4 2 3");Same((1,10000L),(signs.getPlayerSeal(a.World.ObjectId),Has(a,57)),"once");
            Check(Visit(t,a,dusk).Contains("arrogant"),"the other side is rude");Priest(t,b,dawn,"SevenSigns 4 1 2");Same(0,signs.getPlayerCabal(b.World.ObjectId),"Dawn enrols nobody for Dusk");
            long had=Has(b,57);Priest(t,b,dusk,"SevenSigns 4 1 2");Same((1,had),(signs.getPlayerCabal(b.World.ObjectId),Has(b,57)),"Dusk asks nothing");
        });
        Add("Signs","stones count for the side; the winners fetch ancient adena and exchange stones, others nothing",()=>
        {
            var t=Signs();var a=Fighter(t,"Anna");var b=Fighter(t,"Bert");Pass(t,500,a,b);var signs=t.W.Signs;var dawn=Put(t,31078,Steppe,40);var dusk=Put(t,31085,Steppe,60);
            Check(signs.Enroll(a.World.ObjectId,2,1)&&signs.Enroll(b.World.ObjectId,1,2),"both");Give(a,6360,10);Give(a,6361,10);Give(a,6362,10);Give(b,6360,5);
            Check(Priest(t,a,dawn,"SevenSigns 6 1").Contains("6360"),"asks how many");Priest(t,a,dawn,"SevenSigns 21 6360 4");Same((6L,12),(Has(a,6360),signs.Contributed(a.World.ObjectId)),"four blue");Check(Told(a,M.YOUR_CONTRIBUTION_SCORE_HAS_INCREASED_BY_S1),"told");
            Priest(t,a,dawn,"SevenSigns 21 6360 -3");Priest(t,a,dawn,"SevenSigns 21 57 5");Same((6L,12),(Has(a,6360),signs.Contributed(a.World.ObjectId)),"nonsense changes nothing");
            Priest(t,a,dawn,"SevenSigns 6 4");Same((0L,0L,0L,180),(Has(a,6360),Has(a,6361),Has(a,6362),signs.Contributed(a.World.ObjectId)),"all of them");Priest(t,b,dusk,"SevenSigns 6 4");Same(15,signs.Contributed(b.World.ObjectId),"Dusk too");
            Priest(t,a,dawn,"SevenSigns 9");Same(0L,Has(a,ANCIENT),"not before it is won");a.Packets.Clear();Until(t,10081*60,a,b);Check(Told(a,M.SEVEN_SIGNS_THE_LORDS_OF_DAWN_HAVE_WON)&&Told(a,M.SEVEN_SIGNS_THE_LORDS_OF_DAWN_HAVE_OBTAINED_THE_SEAL_OF_AVARICE),"announced");
            Until(t,MONDAY,a,b);Check(Told(a,M.SEVEN_SIGNS_THE_SEAL_VALIDATION_PERIOD_HAS_BEGUN),"validation");Check(Priest(t,a,dawn,"SevenSigns 9").Contains("glorious"),"bonus");Same(180L,Has(a,ANCIENT),"ancient adena");Priest(t,a,dawn,"SevenSigns 9");Same(180L,Has(a,ANCIENT),"once");
            Priest(t,b,dusk,"SevenSigns 9");Same(0L,Has(b,ANCIENT),"losers wait");Give(a,6362,3);Priest(t,a,dawn,"SevenSigns 18 6362 2");Same((1L,200L),(Has(a,6362),Has(a,ANCIENT)),"exchanged");Priest(t,a,dawn,"SevenSigns 17 4");Same((0L,210L),(Has(a,6362),Has(a,ANCIENT)),"the rest");
            Give(b,6362,3);Priest(t,b,dusk,"SevenSigns 18 6362 2");Same(3L,Has(b,6362),"not for losers");
        });
        Add("Signs","the servants of Mammon come for the winners who hold their seal and serve nobody else",()=>
        {
            var t=Signs();var a=Fighter(t,"Anna");var b=Fighter(t,"Bert");Pass(t,500,a,b);var signs=t.W.Signs;signs.Enroll(a.World.ObjectId,2,1);signs.Enroll(b.World.ObjectId,1,2);Give(a,6362,5);signs.Deposit(a.World.ObjectId,6362,5);
            Pass(t,5000,a,b);Check(!Around(t,31113)&&!Around(t,31126),"nobody during the contest");Until(t,MONDAY,a,b);t.Run(30*60000,1000);
            Check(Around(t,31113)&&!Around(t,31126),"the merchant only: Avarice is held, Gnosis is not");
            var m=t.W.Objects.Values.OfType<Npc>().First(n=>n.getId()==31113&&n.Present);Check(Visit(t,a,m).Contains("Mammon"),"serves the winner");Check(Visit(t,b,m).Contains("Mammon"),"and everyone, as the settings are shipped");
            FeatureConfig.ALT_STRICT_SEVENSIGNS=true;try{Check(Visit(t,a,m).Contains("Mammon"),"strict: the winner");Same("",Visit(t,b,m),"not the loser");Check(Told(b,M.ONLY_A_LORD_OF_DAWN_MAY_USE_THIS),"told");}finally{FeatureConfig.ALT_STRICT_SEVENSIGNS=false;}
            Until(t,20161*60,a,b);Check(!Around(t,31113),"gone with the new contest");Same(0,signs.getPlayerCabal(a.World.ObjectId),"all begin anew");
        });
        Add("Signs","a seal is kept with ten percent, taken with thirty-five, and lost otherwise",()=>
        {
            Same(2,S.Heir(2,1,s=>s==2?10:34),"kept");Same(1,S.Heir(2,1,_=>35),"taken");Same(0,S.Heir(2,1,s=>s==2?9:34),"lost");Same(0,S.Heir(0,1,_=>34),"not won");Same(2,S.Heir(2,0,_=>10),"a draw changes nothing");
            var t=Signs();var a=Fighter(t,"Anna");Pass(t,300,a);t.W.Signs.Enroll(a.World.ObjectId,2,3);Give(a,6362,1);t.W.Signs.Deposit(a.World.ObjectId,6362,1);var b=Fighter(t,"Bert");t.W.Signs.Enroll(b.World.ObjectId,1,3);Until(t,MONDAY,a);Check(SignsKeeper.Forbids(b.World)&&!SignsKeeper.Forbids(a.World),"no siege golem for Dusk");
            Same(2,t.W.Signs.getSealOwner(3),"Strife is held by Dawn");Same(1,a.World.getSkillLevel(5074),"its blessing");Same(1.1,SignsKeeper.Gates(false),"stronger gates");
            var save=Saved(t);Same((2,2),(save.Signs.Winner,save.Signs.Owners[3]),"written down");
            Until(t,20161*60,a);Same(0,a.World.getSkillLevel(5074),"only while the seals are valid");Check(!SignsKeeper.Forbids(b.World),"golems again");
        });
        Add("Signs","the gate of a necropolis opens to those who take part",()=>
        {
            var t=Signs();var a=Fighter(t,"Anna");Pass(t,300,a);var gate=Put(t,31095,Steppe,40);
            Check(Priest(t,a,gate,"necro 0").Length>30&&!a.World.P.InSevenSignsDungeon,"closed to strangers");t.W.Signs.Enroll(a.World.ObjectId,1,1);Priest(t,a,gate,"necro 0");Pass(t,300,a);
            Same((-41570,209785),(a.World.X,a.World.Y),"inside");Check(a.World.P.InSevenSignsDungeon,"remembered");t.W.Signs.OverrideTime=Contest.AddSeconds(MONDAY);Pass(t,1100,a);Check(!a.World.P.InSevenSignsDungeon&&a.World.X!=-41570,"out when the other side has won or nobody has");
        });
        Add("Festival","a party signs up, pays, fights, and its score counts for the side",()=>
        {
            var t=Signs();var (all,guide)=Offerers(t,31,2,31127);var a=all[0];var b=all[1];Give(a,6360,900);
            Priest(t,b,guide,"Festival 2 6360");Same(null,Festival.Own.Of(b.World),"only the leader");Check(Priest(t,a,guide,"Festival 1").Contains("900"),"price "+a.Page()+string.Join(" ",all.Select(x=>x.World.getLevel())));Priest(t,a,guide,"Festival 2 6360");
            Same((2,0),Festival.Own.Of(a.World),"signed up");Same(0L,Has(a,6360),"paid");Same(2700,t.W.Signs.Book.Bonuses[0],"kept for the winners");
            for(int i=0;i<60&&!Festival.Own.Gathered;i++)Pass(t,60000,all);Check(Festival.Own.Gathered,"called");var middle=Festival.Middle(2,0);Pass(t,1000,all);foreach(var s in all)Check(s.World.calculateDistance2D(middle)<400,"in the arena");
            Check(Farewell.Refuses(a.World,false),"nobody logs out now");var arena=Festival.Own.Arena((2,0))!;Same(0,arena.Foes.Count(),"quiet yet");foreach(var s in all)s.World.setInvul(true);
            for(int i=0;i<130&&!Festival.Own.Fighting;i++)Pass(t,1000,all);var foes=arena.Foes.ToArray();Same(16,foes.Length,"the first wave");Check(foes[0].isAggressive(),"hostile");
            Slay(t,foes[0],b);Slay(t,foes[1],b);Pass(t,500,all);Same(2L,Has(a,BLOOD),"offerings go to the leader");t.W.Activate();
            var witch=arena.Witch!;Priest(t,b,witch,"Festival 8");Same(14,arena.Foes.Count(n=>!n.isDead()),"others may not ask");Priest(t,a,witch,"Festival 8");Check(arena.Foes.Count(n=>!n.isDead())>14,"more of them");
            Slay(t,arena.Foes.First(n=>n.Offering==2&&!n.isDead()),a);Pass(t,300,all);Same(4L,Has(a,BLOOD),"worth twice");
            for(int i=0;i<25&&Festival.Own.Gathered;i++)Pass(t,60000,all);Check(!Festival.Own.Gathered,"over");Pass(t,500,all);foreach(var s in all)Check(s.World.calculateDistance2D(Steppe)<400,"back where they were");
            Same(4L,Has(a,BLOOD),"kept to register");Priest(t,b,guide,"Festival 3");Same(0,t.W.Signs.Festival(2),"not by others");Priest(t,a,guide,"Festival 3");Same((0L,60,20),(Has(a,BLOOD),t.W.Signs.Festival(2),t.W.Signs.Scores[5].Score),"score");
            Same("Anna,Bert,Cleo,Dora,Egon",string.Join(",",t.W.Signs.Scores[5].Members),"names");Check(Priest(t,a,guide,"Festival 4").Contains("Score 20"),"in the table");
            Until(t,MONDAY,all);Same(2,t.W.Signs.getCabalHighestScore(),"Dawn has won");Priest(t,b,guide,"Festival 0");Same(540L,Has(b,ANCIENT),"a fifth of what was paid");
        });
        Add("Festival","too old, too few, of the wrong side: no entry; whoever leaves the party leaves the arena",()=>
        {
            var t=Signs();var (all,guide)=Offerers(t,40,1,31137);var a=all[0];Give(a,6362,900);Priest(t,a,guide,"Festival 2 6362");Same(null,Festival.Own.Of(a.World),"too old for the first");
            var dawn=Put(t,31128,Steppe,80);Priest(t,a,dawn,"Festival 2 6362");Same(null,Festival.Own.Of(a.World),"not at the oracle of Dawn");var second=Put(t,31138,Steppe,90);Priest(t,a,second,"Festival 2 6362");Same((1,1),Festival.Own.Of(a.World),"the second");Same(450L,Has(a,6362),"red stones are worth more");
            for(int i=0;i<60&&!Festival.Own.Gathered;i++)Pass(t,60000,all);Pass(t,1000,all);var e=all[4];t.W.Activate();e.World.getParty()!.Inner.Leave(e.World.Q);Pass(t,500,all);Same(null,Festival.Own.Of(e.World),"no longer");Check(e.World.calculateDistance2D(Steppe)<400,"sent back");Same((1,1),Festival.Own.Of(a.World),"the others stay");
            a.World.setInvul(false);a.World.Fall(a.World);Pass(t,6000,all);
        });
    }
}
