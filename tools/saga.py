import re
def prepare(a):
    a=a.replace('public abstract class','public class')
    a=re.sub(r'private static final Map<Npc, Integer>.*?;', '',a)
    a=re.sub(r'private static final int\[\]\[\] QUEST_CLASSES.*?;', '',a,flags=re.S)
    a=re.sub(r'@Override\s+public void onSkillSee.*?(?=@Override)','',a,flags=re.S)
    a=re.sub(r'final Party party = player.getParty\(\);.*?else\s*\{\s*final QuestState st1 = findQuest',r'{ final QuestState st1 = findQuest',a,flags=re.S)
    a=re.sub(r'private QuestState findQuest.*?(?=private int getPlayerClass)',r'''
    private QuestState findQuest(Player p)=>p.getClassId()==getPrevClass(p)?getQuestState(p,false):null;
    private void autoChat(Npc npc,string text)=>Scene.Out.Add(Wire.Packet(48,npc.getObjectId(),0,npc.Id+1000000,-1,text));
    private void cast(Npc npc,Player p,int skill,int level)=>Scene.Out.Add(Wire.Packet(72,npc.getObjectId(),p.getObjectId(),skill,level,6000,1,npc.getX(),npc.getY(),npc.getZ(),0,p.getX(),p.getY(),p.getZ()));
    private void addSpawn(QuestState st,Npc n)=>n.Owner=st.getPlayer();
    private Npc findSpawn(Player p,Npc n)=>n?.Owner==p?n:null;
    private void deleteSpawn(Npc n){if(n.Owner!=null)n.deleteMe();}
    private QuestState findRightState(Npc n)=>n.Owner==null?null:getQuestState(n.Owner,false);
    ''',a,flags=re.S)
    a=a.replace('super(questId);','Id=questId;').replace('_items.clone()','_items.ToArray()')
    a=a.replace('World.findObject(st.getInt("Mob_2")).asNpc()', 'Scene.Units.GetValueOrDefault(st.getInt("Mob_2"))')
    a=re.sub(r'\w+\.asAttackable\(\).addDamageHate.*?;|addSkillSeeId.*?;|player.setLastQuestNpcObject.*?;|npc.showChatWindow.*?;','',a)
    a=a.replace('archon.getAI().setIntentionAttack(st.getPlayer());','addAttackDesire(archon,st.getPlayer());')
    a=re.sub(r'(\w+).getAI\(\).setIntentionAttack\((\w+)\);',r'\1.Rival=\2;',a)
    a=a.replace('case "0-2":','case "0-2":').replace('if (!st.isStarted())','if (!st.isStarted())')
    a=a.replace('World.getFirstVisibleObject(npc, Npc.class, it -> it == mob2)', 'mob2').replace('htmltext.isEmpty()','string.IsNullOrEmpty(htmltext)')
    a=a.replace('protected int[] _classId;', 'protected int[] _classId; internal int Previous=>_prevClass[0]; internal int NextJob=>_classId[0];')
    return a

def complete(a):
    a=a.replace('addAttackId(_mob[1]);','addAttackId(_mob[1]);addSkillSeeId(_mob[1]);')
    a=a.replace('private QuestState findQuest(Player p)=>p.getClassId()==getPrevClass(p)?getQuestState(p,false):null;', '''internal int Mark=>_items[3];
    private QuestState findQuest(Player p)=>_prevClass.Contains(p.getClassId())?getQuestState(p,false):null;
    public override void onSkillSee(Npc npc,Player player,Skill skill,List<object> targets,bool summon)
    {
        if(npc.Removed||npc.Id!=_mob[1]||npc.Owner is not {} owner||owner==player||(!targets.Contains(owner)&&!targets.Contains(npc)))return;
        var state=findRightState(npc);
        if(state==null||state.getInt("spawned")!=1)return;
        autoChat(npc,_text[5].Replace("PLAYERNAME",player.getName()));
        cancelScriptTimer("Archon Hellisha has despawned",npc,owner);
        state.set("spawned","0");
        deleteSpawn(npc);
    }''')
    a=re.sub(r'\{ QuestState st1 = findQuest\(player\);.*?\}\s*\}\s*return;', '''var candidates=(player.Group?.getMembers()??[player])
                    .Where(m=>m.getInstanceId()==player.getInstanceId()&&LocationUtil.Distance(m.Position,player.Position,false)<=1500)
                    .Select(findQuest).Where(q=>q!=null&&q.isCond(15)).ToArray();
                if(candidates.Length>0)giveHalishaMark(candidates[getRandom(candidates.Length)]);
                return;''',a,count=1,flags=re.S)
    a=re.sub(r'if \(string.IsNullOrEmpty\(htmltext\)\)\s*\{\s*\}', 'if(string.IsNullOrEmpty(htmltext))return npc.Id+".htm";',a)
    return a
