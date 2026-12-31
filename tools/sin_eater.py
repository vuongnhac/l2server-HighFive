import re
from pathlib import Path
def generate(data):
    path='scripts/ai/others/Servitors/SinEater.java'
    src=(data/path).read_text()
    lines=re.findall(r'NpcStringId\.([A-Z0-9_]+)',src)
    assert len(lines)==17,len(lines)
    values=',\n        '.join('NpcStringId.'+n for n in lines)
    Path('Ports/SinEater.cs').write_text('''namespace HighFiveQuests;
internal sealed class SinEater:NpcScript
{
    static readonly NpcStringId[] Speech=[
        '''+values+'''];
    public SinEater(){addSpawnId(12564);addAttackId(12564);addKillId(12564);addFirstTalkId(12564);addStartNpc(12564);}
    static void Say(Npc n,int i)=>n.broadcastSay(ChatType.NPC_GENERAL,Speech[i]);
    public override void onSpawn(Npc n)
    {
        if(n.Owner is not {} p||p.Summon!=n||n.getBoolean("talking",false))return;
        n.set("talking",true);Say(n,11+getRandom(2));startScriptTimer("TALK",60000,n,p);
    }
    public override void onTimerEvent(string evt,Npc n,Player p)
    {
        if(evt!="TALK"||p.Summon!=n||n.isDead())return;
        if(getRandom(100)<30)Say(n,getRandom(5));
        startScriptTimer(evt,60000,n,p);
    }
    public override void onKill(Npc n,Player p,bool summoned)
    {
        int r=getRandom(100);Say(n,r<30?5:r<70?6:7);
    }
    public override void onAttack(Npc n,Player p,int damage,bool summoned)
    {
        if(getRandom(100)>=30)return;
        int r=getRandom(100);Say(n,r<35?8:r<70?9:10);
    }
    public override string? onFirstTalk(Npc n,Player p)
    {
        if(n.Owner==p&&getRandom(100)<10)Say(n,13+getRandom(4));
        return null;
    }
}
''')
    return path
