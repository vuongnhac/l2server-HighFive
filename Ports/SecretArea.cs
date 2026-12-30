namespace HighFiveQuests;
internal sealed class SecretArea:NpcScript
{
    static readonly Location exit=new(-185057,242821,1576);
    public SecretArea(){addStartNpc(32566);addTalkId(32566,32567);}
    public override string onTalk(Npc n,Player p)=>n.getId()==32567?
        "<html><body><a action=\"bypass -h Script SecretArea exit\">Leave the secret area.</a></body></html>":getNoQuestMsg(p);
    public override string onEvent(string evt,Npc n,Player p)
    {
        if(n.getId()==32566&&evt.Equals("enter",StringComparison.OrdinalIgnoreCase)&&p.World==null&&Scene.World==null)
        {
            var world=new Instance(p,Scene,117,exit,15);
            var priest=addSpawn(32567,-23985,-8965,-5388);
            if(priest.Removed){world.finishInstance(0);return getNoQuestMsg(p);}
            p.teleToLocation(new Location(-23758,-8959,-5384));
            return "32566-01.html";
        }
        if(n.getId()==32567&&evt.Equals("exit",StringComparison.OrdinalIgnoreCase)&&p.World is {} w&&w.getTemplateId()==117&&n.getInstanceId()==w.Id)
        {
            w.finishInstance(0);
            return "32567-01.html";
        }
        return getNoQuestMsg(p);
    }
}
