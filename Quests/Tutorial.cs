namespace HighFiveQuests;
// Opening Gremlin lesson. The local server auto-loots the gemstone and performs
// the mentor's event 31 when the player hands over the recommendation.
internal sealed partial class Q00255_Tutorial : Quest
{
    internal string? Page;
    void showHtmlFile(Player p,string name,Npc? npc=null)=>Page=name;
    static void teleportPlayer(Player p,Location loc,int instance){if(p.World==null&&instance==0)p.teleToLocation(loc);}
    static int getNRMemoStateEx(QuestState q,int id,int index)=>q.getInt($"nr{id}/{index}");
    static void setNRMemoStateEx(QuestState q,int id,int index,int value)=>q.set($"nr{id}/{index}",value);
    static void setNRFlagJournal(QuestState q,int id,int value)=>q.getPlayer().P.Stages[id]=value;
    static void removeNRMemo(QuestState q,int id){
        q.unset("flag"+id);q.unset("state"+id);q.getPlayer().P.Stages.Remove(id);
    }
    const int Gremlin=18342,Gem=6353,Soul=5789,Spirit=5790;
    internal record Lesson(int Helper,int Mentor,int Letter,int[] Jobs);
    internal static readonly Lesson[] Lessons=[
        new(30009,30008,1067,[0]),new(30019,30017,1068,[10]),
        new(30400,30370,1069,[18,25]),new(30131,30129,1070,[31,38]),
        new(30575,30573,1496,[44,49]),new(30530,30528,1498,[53]),
        new(32134,32133,9881,[123,124])
    ];
    public override string onTalk(Npc npc,Player p)
    {
        var lesson=Lessons.FirstOrDefault(l=>l.Jobs.Contains(p.getClassId()));
        if(lesson==null||npc.Id!=lesson.Helper&&npc.Id!=lesson.Mentor)return getNoQuestMsg(p);
        var q=getQuestState(p,true)!;
        if(q.isCompleted())return "30009-005.html";
        bool mage=p.isMageClass();
        int shots=mage?Spirit:Soul;
        if(npc.Id==lesson.Helper)
        {
            int intro=npc.Id==32134?32134:mage?(npc.Id==30575?30575:30019):30009;
            if(q.isCreated()){q.startQuest();q.setMemoStateEx(1,1);return $"{intro}-001.html";}
            if(q.isCond(3))return $"{npc.Id}-004.html";
            if(!hasItem(p,Gem))return $"{intro}-002.html";
            takeItems(p,Gem,-1);
            giveItems(p,lesson.Letter,1);
            if(!hasItem(p,shots))giveItems(p,shots,mage?100:200);
            q.setCond(3);q.setMemoStateEx(1,3);
            string suffix=npc.Id is 30400 or 30131 or 30575?(mage?"m":"f"):"";
            return $"{npc.Id}-003{suffix}.html";
        }
        if(q.isCond(3)&&hasItem(p,lesson.Letter))
        {
            int reward=lesson.Mentor==30573?Soul:shots;
            if(getQuestItemsCount(p,reward)<=200)giveItems(p,reward,200);
            q.exitQuest(false,true);
            return $"{npc.Id}-002.html";
        }
        return getNoQuestMsg(p);
    }
}
