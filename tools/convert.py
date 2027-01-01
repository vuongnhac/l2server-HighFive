"""Translate the quest subset supported by the local C# event runtime."""
import portable
import saga
import re,sys,shutil,subprocess,json
from pathlib import Path
data=Path(sys.argv[1])
dest=Path('Scripts')
def fix_maps(a):
    a=re.sub(r'\b(?:int|Double|int\[\]|ItemHolder|ItemChanceHolder|DropInfo) (\w+) = (\w+)\[([^\]]+)\];\s*if \(\(\1 != null\) &&',r'if (\2.TryGetValue(\3,out var \1) &&',a)
    return re.sub(r'(?:int|Double|int\[\]|ItemHolder|ItemChanceHolder|DropInfo) (\w+) = (\w+)\[([^\]]+)\];\s*if \(\1 ([!=])= null\)',lambda m:'if ('+('!' if m[4]=='=' else '')+m[2]+'.TryGetValue('+m[3]+',out var '+m[1]+'))',a)
def output_name(src):
    if src.stem=="package-info":return src.parent.name.title()+"PackageInfo"
    if src.stem in ('BleedingFly','ShadowSummoner') and src.parent.name=='others':return 'Legacy'+src.stem
    return src.stem
def convert(src):
    name=src.stem
    if name=='package-info':
        source=src.read_text()
        package=re.search(r'^package ([\w.]+);',source,re.M)
        author=re.search(r'@author ([^\n]+)',source)
        if not package or not author:return
        return source[:package.start()]+'[assembly: System.Reflection.AssemblyMetadata('+json.dumps(package[1]+'.author')+', '+json.dumps(author[1].strip())+')]\n'
    # Java final classes are emitted as sealed C# classes.
    if src.parent.name=="MountedTroops" and name.endswith("MountedTroop"):
        import mounted
        return mounted.translate(src)
    a=src.read_text().replace('public final class ','public class ')
    a=re.sub(r'/\*.*?\*/|//[^\n]*','',a,flags=re.S)
    ai='/ai/' in src.as_posix()
    territory='extends TerritoryWarSuperClass' in a
    if territory:a=a.replace('extends TerritoryWarSuperClass','extends Quest')
    parent=name=='AbstractSagaQuest'
    child='extends AbstractSagaQuest' in a
    a=a.replace('HellboundEngine.getInstance()', 'Scene.Hellbound')
    a=a.replace('Rnd.get(', 'getRandom(').replace('new HashSet<>()','new()')
    a=re.sub(r'\bSet<', 'HashSet<',a)
    a=a.replace('candidates.isEmpty()', '(candidates.Count==0)')
    if name=='StakatoNestTeleporter':a=a.replace('LOCS.length > index','index >= 0 && LOCS.length > index')
    if name=="Q00255_Tutorial":a=re.sub(r"@Override\s+public void onEnterWorld","public void onEnterWorld",a)
    if parent:a=saga.prepare(a)
    if child:a=a.replace('extends AbstractSagaQuest','extends Quest')
    if ai:
        a=a.replace(' extends Script',' extends Quest')
        if 'public String onTalk(' not in a:
            a=a.replace('onFirstTalk(', 'onTalk(').replace('addFirstTalkId(', 'addGreetingId(')
        if not re.search(r'add(GreetingId|FirstTalkId|TalkId|EnterZoneId|StartNpc|KillId|AttackId|SpawnId|AggroRangeEnterId|CreatureSeeId|SkillSeeId|SpellFinishedId)\(',a):return
    if not re.search('public class '+name+r' extends Quest\s*\{',a):return
    if name.startswith("Q00454_"):
        i=a.index('@RegisterEvent')
        j=a.index('private void broadcastNpcSay',i)
        a=a[:i]+"""public void onAttack(Npc npc, Player attacker, int damage, boolean isSummon)
        {
            npc.setScriptValue(1);
            npc.setIntentionActive();
            startScriptTimer("SAY_TIMER1", 2000, npc);
        }
        """+a[j:]
        a=re.sub(r'@Override\s+public String onEventReceived', 'private String onEventReceived',a)
        i=a.rindex('@Override',0,a.index('public void onMoveFinished'))
        j=a.index('public void onCreatureSee',i)
        a=a[:i]+"""public void onMoveFinished(Npc npc)
        {
            if (!npc.isScriptValue(2)) return;
            Npc ermian = npc.Nearby(300,false).FirstOrDefault(n=>n.Id==ERMIAN);
            if(ermian==null)return;
            npc.setScriptValue(3);
            npc.stopFollow();
            npc.setIntentionMoveTo(MOVE_TO);
            onEventReceived("SCE_A_SEED_ESCORT_QUEST_SUCCESS",npc,npc,null);
            npc.FaceUnit(ermian);
            startScriptTimer("SAY_TIMER2",2000,npc);
        }
        """+a[j:]
        a=a.replace('addMoveFinishedId(INJURED_SOLDIER);','addAttackId(INJURED_SOLDIER);').replace('addEventReceivedId(INJURED_SOLDIER);','')
        a=a.replace('npc.sendScriptEvent(', 'onEventReceived(').replace('", npc, null);','", npc, npc, null);')
        a=a.replace('WorldObject reference','object reference').replace('return super.onEventReceived(eventName, sender, receiver, reference);','return null;')
        a=a.replace('.getVariables().getObject("leader", Player.class)', '.Vars.GetValueOrDefault("leader") as Player')
        a=a.replace('receiver.getAI().setIntentionFollow(leader);','receiver.Arrival=onMoveFinished;receiver.setIntentionFollow(leader);')
        a=a.replace('npc.teleToLocation(leader);','npc.teleToLocation(leader.Position);').replace('LocationUtil.calculateDistance(npc, leader, false, false)','leader.calculateDistance2D(npc)')
    if re.search(r'@Override\s+public \w+ (?!getNpcStringId|getRandomPartyMemberState|onItemTalk|onOlympiadMatchFinish|onRouteFinished|onEnterZone|actionForEachPlayer|checkPartyMember|onAggroRangeEnter|onCreatureSee|onSkillSee|onSpellFinished|getTerritoryIdForThisNPCId\(|onTalk\(|onEvent\(|onKill\(|onAttack\(|onTimerEvent\(|onSpawn\(|onFirstTalk\()',a):return
    a=a[a.index('public class '):]
    a=re.sub(r'public static void main\([^)]*\)\s*\{[^{}]*\}','',a)
    a=a.replace("ScriptManager.getInstance().getScript(NewbieGuide.class.getSimpleName())","Guide")
    a=a.replace("getPlayerClass().getRace()","getRace()").replace("getPlayerClass().level()","classTier()")
    a=re.sub(r'\b(\w+)\.class.getSimpleName\(\)',r'"\1"',a)
    a=re.sub(r'Integer.parseInt\(',r'int.Parse(',a)
    a=a.replace('public class '+name+' extends Quest','internal sealed class '+name+' : Quest').replace('@Override','')
    a=re.sub(r'\bboolean\b','bool',a)
    a=re.sub(r'\bevent\b','evt',a)
    a=re.sub(r'\bString\b','string',a)
    a=re.sub(r'static final (int|long|double|string) ',r'const \1 ',a)
    a=a.replace('static final ','static readonly ').replace('final ','')
    a=re.sub(r'super\((\d+)\);',r'Id=\1;',a)
    a=re.sub(r'public (string|void|bool) (getRandomPartyMemberState|onItemTalk|onOlympiadMatchFinish|onRouteFinished|onEnterZone|actionForEachPlayer|checkPartyMember|onAggroRangeEnter|onCreatureSee|onSkillSee|onSpellFinished|onTalk|onEvent|onKill|onAttack|onTimerEvent|onSpawn|onFirstTalk)\(',r'public override \1 \2(',a)
    a=re.sub(r'for \(int (\w+) : (\w+)\)',r'foreach (int \1 in \2)',a)
    a=a.replace('.equals(','.Equals(').replace('.length','.Length')
    a=re.sub(r'\bState\.', 'Phase.',a)
    a=re.sub(r'playSound\((\w+), QuestSound\.(\w+)\);',r'\1.Sounds.Add("\2");',a)
    a=re.sub(r'\b(Map|HashMap)<Integer, Integer>',r'Dictionary<int,int>',a).replace('new HashMap<>()','new()').replace('.put(','.Add(').replace('.containsKey(','.ContainsKey(')
    a=a.replace('.keySet()', '.Keys.ToArray()')
    a=re.sub(r'\bCategoryType\.(\w+)',r'"\1"',a)
    a=re.sub(r'\b([A-Z_0-9]+)\.get\((\w+\.getId\(\)|\w+)\)',r'\1[\2]',a)
    a=re.sub(r'playSound\((\w+\.getPlayer\(\)), QuestSound\.(\w+)\);',r'\1.Sounds.Add("\2");',a)
    a=re.sub(r'playSound\((\w+), "([^"]+)"\);',r'\1.Sounds.Add("\2");',a)
    a=re.sub(r'\bstatic\s*\n\s*\{','static '+name+'()\n {',a)
    a=re.sub(r'for \(([\w\[\]]+) (\w+) : ([^\n]+)\)',r'foreach (\1 \2 in \3)',a)
    a=re.sub(r'\bInteger\b','int',a).replace('.intValue()','')
    a=re.sub(r'\b(?:HashMap|Map)<','Dictionary<',a).replace('new Dictionary<>()','new()')
    a=a.replace('static class ','class ').replace('super.on','base.on')
    a=a.replace('.substring(','.Substring(').replace('.startsWith(','.StartsWith(').replace('.endsWith(','.EndsWith(')
    a=a.replace('PlayerConfig.ALT_PARTY_RANGE','1500')
    a=re.sub(r'\bArrayUtil.contains\((\w+), ',r'\1.Contains(',a)
    a=re.sub(r'\b(\w+)\.get\((\w+\.getId\(\))\)',r'\1[\2]',a)
    a=a.replace('.replace(','.Replace(').replace('string.valueOf(','Convert.ToString(').replace('int.toString(','Convert.ToString(')
    a=re.sub(r'(?m)^(\s*)(ChanceReward|DropInfo|Entry)\(',r'\1public \2(',a)
    a=re.sub(r'\bprivate (ChanceReward|DropInfo|Entry)\(',r'public \1(',a)
    a=a.replace('private class ','internal class ')
    # UserInfo is always sent by Adventure.Update after the callback.
    a=a.replace('player.broadcastUserInfo();','')
    if 'switch (playerClass)' in a and 'PlayerClass playerClass' in a:
        a=re.sub(r'case ([A-Z_]+):',r'case PlayerClass.\1:',a)
    a=a.replace('CategoryData.getInstance().isInCategory(', 'Player.InCategory(')
    a=a.replace('.contains(','.Contains(').replace('.indexOf(','.IndexOf(').replace('.add(','.Add(')
    a=re.sub(r'new ArrayList<>\(', 'new(',a)
    a=re.sub(r'\.split\("([ ,_:-])"\)',r".Split('\1')",a)
    if name.startswith('DarkElfChange'):
        a=re.sub(r'(?m)^(\s*)\{ (\d+, [^\n]+\},)',r'\1new int[] { \2',a)
        a=a.replace('cid.level()', 'player.classTier()').replace('cid.getRace()', 'player.getRace()')
        a=re.sub(r'case ([A-Z_]+):',r'case PlayerClass.\1:',a)
        a=a.replace('int i = int.Parse(evt);','if(!int.TryParse(evt,out int i)||i>=CLASSES.Length)return null;')
        if name.endswith('1'):a=a.replace('"-31.html";','"-31.html";').replace('else if (player.classTier() >= 2)','else')
    if name.startswith('Q00132_'):a=a.replace('htmltext = "matras_q0132_06.htm";','htmltext = "matras_q0132_06.htm"; break;')
    if ai:a=a.replace(' : Quest',' : NpcScript')
    a=a.replace('System.currentTimeMillis()', 'UtcMillis()').replace('GlobalVariablesManager.getInstance()', 'Scene.Globals').replace('Long.toString(', 'Convert.ToString(')
    a=re.sub(r'NpcConfig.RAID_(MIN|MAX)_RESPAWN_MULTIPLIER','1.0',a)
    if name.startswith(('Q00604_','Q00625_','Q00307_')):a=a.replace('private static bool is','private bool is')
    if name.startswith(('Q00662_', 'Q00335_','Q00419_', 'Q00287_')):
        a=a.replace('while (roll >= MOIRAI[index].getRollCeiling())','for (;index < MOIRAI.Length-1 && roll >= MOIRAI[index].getRollCeiling();)') 
        a=a.replace('while (!findResponse)','for(int attempts=0;!findResponse&&attempts<1024;attempts++)').replace('int linkCount = 1;', 'if(!findResponse)return null; int linkCount = 1;')
        a=a.replace('while (linkCount < 5)','for(int attempts=0;linkCount<5&&attempts<1024;attempts++)')
        a=re.sub(r'while (\(\(i[01] == i[^\n]+\))',r'for(int attempts=0;attempts<1024 && \1;attempts++)',a)
        a=re.sub(r'LINKS.get\((linkId \+ replyOffset\d)\)',r'LINKS[\1]',a)
    if re.search(r'\b(while|Thread|Process|System|File|Runtime|Console|unsafe|extern|dynamic)\b|#',a):return
    if territory:a=a.replace(' : Quest',' : TerritoryWarSuperClass').replace('public int getTerritoryIdForThisNPCId','public override int getTerritoryIdForThisNPCId')
    if parent:a=a.replace('sealed class AbstractSagaQuest','abstract class AbstractSagaQuest')
    if child:
        a=a.replace(' : Quest',' : AbstractSagaQuest')
        a=re.sub(r'(public \w+\(\))\s*\{\s*Id=(\d+);',r'\1 : base(\2) {',a)
    for fields in re.findall(r'\brecord \w+\(([^()]+)\)',a):
        for field in fields.split(','):
            prop=field.split()[-1]
            a=a.replace('.'+prop+'()', '.'+prop)
    a=a.replace('Math.min(', 'Math.Min(').replace('Math.max(', 'Math.Max(')
    a=a.replace('onCreatureSee(Npc npc, Creature creature)', 'onCreatureSee(Npc npc, Player creature)').replace('List<WorldObject> targets','List<object> targets')
    a=a.replace('creature.asPlayer()', 'creature').replace('creature.isPlayer()', 'true')
    a=a.replace('playSound(creature, QuestSound.HORROR_01);','creature.Sounds.Add("HORROR_01");')
    a=re.sub(r'for \(List<int> (\w+) : (\w+).values\(\)\)',r'foreach (List<int> \1 in \2.Values)',a)
    a=re.sub(r'rewardPoints.get\((\d+)\)',r'rewardPoints[\1]',a)
    a=a.replace('REWARD_POINTS.get(qs.getInt("raid"))','REWARD_POINTS.GetValueOrDefault(qs.getInt("raid"))')
    a=re.sub(r'\b(Monster|Attackable) (\w+) = ',r'Npc \2 = ',a)
    a=a.replace('.asMonster()', '').replace('.asAttackable()', '').replace('.getAI().setIntentionAttack(','.attack(')
    a=a.replace("Spawn spawn =","SpawnPoint spawn =").replace("Spawn npcSpawn =","SpawnPoint npcSpawn =").replace("Spawn site =","SpawnPoint site =").replace("IPositionable spawnLoc","Location spawnLoc")
    a=re.sub(r"(Castle|Fort|TerritoryWar)Manager.getInstance\(\)", "Scene.Estates", a).replace("static bool hasIndependentFort(", "bool hasIndependentFort(").replace("static Player getCastleOwner()", "Player getCastleOwner()")
    a=a.replace('SevenSigns.getInstance()', 'Scene.Signs').replace('.doubleValue()', '').replace('Arrays.binarySearch(', 'Array.BinarySearch(')
    a=a.replace('new Dictionary<>(', 'new(')
    a=re.sub(r'MathUtil.min\(([^()]+)\)',r'new[]{\1}.Min()',a)
    if 'int[][]' in a:
        def rows(match):
            return re.sub(r'(?<!new int\[\] )\{\s*([\w-]+(?:,\s*[\w-]+)*,?)\s*\}',r'new int[] { \1 }',match[0])
        a=re.sub(r'int\[\]\[\] \w+\s*=\s*\{[^;]*\};',rows,a)
    blocks=list(re.finditer(r'static '+name+r'\(\)\s*\{([^{}]*)\}',a))
    if len(blocks)>1:
        merged='static '+name+'(){'+''.join(b.group(1) for b in blocks)+'}'
        for b in blocks[::-1]:
            a=a[:b.start()]+(merged if b==blocks[0] else '')+a[b.end():]
    a=a.replace("StatSet variables = npc.getVariables()", "Npc variables = npc.getVariables()")
    if name=='Rooney':a=a.replace('addSpawn(ROONEY, SPAWN_LOCATION, false, 0);','}\n    public override void Initialize(){ addSpawn(ROONEY, SPAWN_LOCATION, false, 0);')
    a=fix_maps(a)
    if name.startswith("Q00501_"):a=a.replace("public QuestState getRandomPartyMemberState(","protected override QuestState getRandomPartyMemberState(")
    if name.startswith(("Q00551_","Q00552_","Q00553_")):a=re.sub(r"case (CLASSED|NON_CLASSED|TEAMS):",r"case CompetitionType.\1:",a)
    a=a.replace("npc.getTemplate().getDisplayId()", "(npc.Body?.T.Display??npc.Id)")
    if name.startswith("Q00021_"):
        a=a.replace("WalkingTaskManager.getInstance().startMoving(page, PAGE_ROUTE_NAME);","page.BeginRoute(PAGE_ROUTE_NAME,this);").replace("World.getPlayer(", "Scene.Estates.Find(").replace("static int PAGE_COUNT","int PAGE_COUNT")
    if name.startswith(('Q00610_', 'Q00616_')):
        a=a.replace('long test = Scene.Globals', '}\n public override void Initialize(){ long test = Scene.Globals')
    if name.startswith(('Q00604_','Q00625_')):
        a=a.replace('foreach (WorldObject object in World.getVisibleObjects())','foreach (Npc unit in Scene.Units.Values.Where(n=>!n.isDead()))').replace('object.getId()', 'unit.getId()')
    a=a.replace('LINKS.get(linkId + 5)','LINKS[linkId + 5]')
    if name.startswith('Q00335_'):
        a=a.replace('new CreatureSay(', 'new NpcSay(').replace('Weapon weapon = player.getActiveWeaponItem()', 'Item weapon = player.getActiveWeaponInstance()')
    a=re.sub(r'\bSet.of\(([^()]*)\)',r'new HashSet<int>{\1}',a)
    if name=='DemonPrince':
        a=a.replace('static readonly Dictionary<int, Boolean> ATTACK_STATE','readonly Dictionary<int, Boolean> ATTACK_STATE').replace('new ConcurrentHashMap<>()','new()').replace('ATTACK_STATE.remove(', 'ATTACK_STATE.Remove(')
        a=re.sub(r'ATTACK_STATE.Add\(objectId, (true|false)\)',r'ATTACK_STATE[objectId]=\1',a)
    if name.startswith(('Q00118_', 'Q00123_')):a=a.replace('World.getPlayer(', 'Scene.Estates.Find(')
    a=a.replace('World.broadcastToVisiblePlayers(npc, new NpcSay(', 'npc.broadcastPacket(new NpcSay(').replace('NpcStringId.getNpcStringId(stringId)', '(NpcStringId)stringId')
    a=re.sub(r'World.getVisibleObjectsInRange\((\w+), (Monster|Npc|Attackable)\.class, (\w+)\)',lambda m:m[1]+'.Nearby('+m[3]+', '+('false' if m[2]=='Npc' else 'true')+')',a)
    a=re.sub(r'World.getVisibleObjects(InRange)?\((\w+), Player.class(?:, (\w+))?\)',lambda m:m[2]+'.NearbyPlayers('+(m[3] or '1800')+')',a)
    a=re.sub(r'\b(Monster|Attackable) (\w+)',r'Npc \2',a).replace('List<Monster>', 'List<Npc>')
    a=a.replace("static readonly Dictionary<int, Location> TRIOL_PAWN_LOC","readonly Dictionary<int, Location> TRIOL_PAWN_LOC").replace("DoorData.getInstance()", "Scene").replace("GeneralConfig.HELLBOUND_WITHOUT_QUEST","HighFiveWorld.GeneralConfig.HELLBOUND_WITHOUT_QUEST")
    a=a.replace('onEnterZone(Creature creature, ZoneType zone)','onEnterZone(Player creature, ZoneType zone)')
    a=a.replace('IPositionable COFFIN_LOC', 'Location COFFIN_LOC')
    if name.startswith(('Q00420_', 'Q00640_')):
        starts=list(re.finditer(r'static '+name+r'\(\)\s*\{',a))
        body=[]
        for block in reversed(starts):
            depth=1
            j=block.end()
            while depth:
                depth+=(a[j]=='{')-(a[j]=='}')
                j+=1
            body.insert(0,a[block.end():j-1])
            a=a[:block.start()]+a[j:]
        a=a[:a.index('{')+1]+'static '+name+'(){'+''.join(body)+'}'+a[a.index('{')+1:]

    a=a.replace('Weapon weapon = attacker.getActiveWeaponItem()', 'Item weapon = attacker.getActiveWeaponInstance()')
    if name.startswith(('Q10290_','Q10291_')):
        a=a.replace('forEachMember(member ->','forEachMember(member =>').replace('rewardMember(member, npc);','if(member.getInstanceId()==npc.getInstanceId())rewardMember(member, npc);')
    if name.startswith('Q00257_'):
        i=a.index('public class MobDrop')
        j=a.index('private const int GILBERT',i)
        a=a[:i]+'public record MobDrop(int random,int chance,int id,long count):ItemHolder(id,count){public bool getDrop()=>getRandom(random)<chance;}\n'+a[j:]
    if name.startswith('Q00254_'):
        i=a.index('private enum Bosses')
        j=a.index('private static readonly int[] MONSTERS',i)
        fields=re.findall(r'(\w+)\((257\d\d)\)',a[i:j])
        assert len(fields)==7
        a=a[:i]+'''private record Bosses(int Id,int Mask)
        {
            public int getId()=>Id;
            public int getMask()=>Mask;
            public static Bosses valueOf(int id)=>id>=25718&&id<=25724?new(id,1<<(id-25718)):null;
        '''+''.join(f'public static readonly Bosses {n}=valueOf({v});' for n,v in fields)+'}\n'+a[j:]
    if name=='ClanTrader':
        a=a.replace('string htmltext = null;', 'if(!player.hasAccess(ClanAccess.MEMBER_FAME))return null; string htmltext = null;')
    if name=='ForgeOfTheGods':a=a.replace('static int _npcCount','int _npcCount')
    a=a.replace("case PlayerClass.BLACK_MARKETEER_OF_MAMMON:", "case BLACK_MARKETEER_OF_MAMMON:")
    for k in('BLOODALLIANCE','BLOODOATH','KNIGHTSEPAULETTE'):a=a.replace('FeatureConfig.'+k+'_POINTS','HighFiveWorld.FeatureConfig.'+k+'_POINTS')
    a=a.replace('!targets.isEmpty()', 'targets.Count>0').replace('targets.get(0)','targets[0]')
    if name=='ForgeOfTheGods':a=a.replace('startScriptTimer("refresh", REFRESH * 1000, true);','}\n public override void Initialize(){ startScriptTimer("refresh", REFRESH * 1000, true);')
    a=a.replace('NpcVariables ', 'Npc ').replace('.getAppearance().getVisibleName()', '.getName()')
    a=a.replace('SpawnTable.getInstance().getSpawns(npc.getId()).size()', '(Zone.SpawnCount(npc.Id)+Scene.Units.Values.Count(n=>n.Body?.Temporary==true&&n.Id==npc.Id&&!n.isDead()))')
    if name=='Katenar':a=a.replace('int memoState = qs.getMemoState();','if(qs==null)return htmltext; int memoState = qs.getMemoState();')
    if name.startswith('Q00060_'):
        for label in ['BLUEPRINT_SELLER_DAEGER','GROCER_HELVERIA','MARK']:a=a.replace('case PlayerClass.'+label+':','case '+label+':')
    if name.startswith('Q00336_'):
        a=a.replace('candidates.isEmpty()', 'candidates.Count==0').replace('candidates.get(getRandom(candidates.size()))','getRandomEntry(candidates)')
        i=a.index('QuestState qs = getRandomPlayerFromPartyCoin')
        j=a.index('QuestState qs = getRandomPlayerFromParty(',i)
        a=a[:i]+re.sub(r'\bqs\b','coinState',a[i:j])+a[j:]
    a=a.replace('PlayerVariables vars', 'Player vars').replace('Weapon weapon = killer.getActiveWeaponItem()', 'Item weapon = killer.getActiveWeaponInstance()')
    a=re.sub(r'\.getObject\(([^,]+), (Npc|Player)\.class\)',r'.ObjectValue<\2>(\1)',a)
    a=re.sub(r'\b(int|SkillHolder|Npc)\.\.\. (\w+)',r'params \1[] \2',a)
    a=a.replace('private synchronized ', 'private ').replace('NpcVariables variables','Npc variables')
    if name.startswith(('Q00384_', 'Q00386_')):a=a.replace('.Length()', '.Length')
    if name.startswith('Q00336_'):a=re.sub(r'\bbase\b(?![.(])','baseAmount',a)
    if name=='AllianceMaster':a=a.replace('clan.dissolveAlly(player);','clan?.dissolveAlly(player);')
    if name=='TimakOrcTroop':a=re.sub(r'\bis\b','escort',a)
    a=a.replace('npc.getTemplate().getParameters().getMinionList(', 'npc.Minions(').replace('npc.getMinionList().onMasterDie(true);','npc.RemoveMinions();')
    if name.startswith('BlackMarketeer'):
        a=re.sub(r'Calendar currentTime = .*?return \(currentTime.*?;', 'return GameClock.Exchange(DateTime.Now);',a,flags=re.S)
    if name=='Shadai':
        a=a.replace('GameTimeTaskManager.getInstance().isNight()', 'GameClock.Night(DateTime.Now)').replace('_COORDS.getX()', '_COORDS.X')
    if name.startswith('Q00426_'):
        a=re.sub(r'(?m)^(\s*)int (chance|reward|rewardMiss);',r'\1public readonly int \2;',a)
    if name.startswith(('Q00384_', 'Q00386_')):
        a=a.replace('Collections.shuffle(Arrays.asList(arr));','Random.Shared.Shuffle(arr);')
        a=re.sub(r'Arrays.asList\(arr\).toString\(\).replaceAll\([^;]+?\)', 'string.Join(" ",arr)',a)
        a=re.sub(r'(current|qs.get\("selected"\))\.replaceAll\([^)]*\)',r'new string(\1.Where(char.IsDigit).ToArray())',a)
    a=a.replace("GeneralConfig.INSTANCE_FINISH_TIME / 60000","5").replace("ScriptManager.getInstance().getScript(\"PailakaInjuredDragon\")","new PailakaInjuredDragon { Scene=this.Scene }")
    a=a.replace("InstanceManager.getInstance().getPlayerInstance(player, true)","player.getInstanceWorld()").replace("inst.setDuration(EXIT_TIME);","if (inst == null) return null; inst.setDuration(EXIT_TIME);")
    a=a.replace('getItemEquipped(killer, Inventory.PAPERDOLL_RHAND)','killer.P.QuestWeapon')
    a=re.sub(r'QuestSound\.(\w+)',r'"\1"',a)
    a=re.sub(r'playSound\((\w+), ([^;]+)\);',r'\1.Sounds.Add(\2);',a)
    a=a.replace('quest.notifyEvent(', 'quest.onEvent(')
    if name.startswith(('Q00455_', 'Q00663_')):
        a=re.sub(r'(players|ARMOR_PARTS).get\(getRandom\(\1.size\(\)\)\)',r'getRandomEntry(\1)',a).replace('players.isEmpty()', 'players.Count==0')
    a=a.replace('Math.abs(', 'Math.Abs(').replace('PlayerConfig.AUTO_LOOT','true')
    a=a.replace('ScriptManager.getInstance().getScript(', 'Quest.All.FirstOrDefault(script=>script.Name==')
    a=a.replace('branch.notifyEvent(', 'branch.onEvent(')
    if name.startswith("TeleportToU"):
        a=re.sub(r'\{\s*(new Location\([^{};]+)\}',r'new Location[] { \1 }',a)
    if name in ('EkimusMouth','AbyssGaze'):
        a=re.sub(r'QuestState qs = player.getQuestState\(getName\(\)\);\s*if \(qs == null\)\s*\{[^{}]*\}', '',a)
    if name.startswith('Q00373_'):
        a=a.replace('MEMO_STATE_TO_ITEM.get(memoState % 100)','MEMO_STATE_TO_ITEM[memoState % 100]').replace('MEMO_STATE_TO_ITEM.get((memoState / 100) * 100)','MEMO_STATE_TO_ITEM[(memoState / 100) * 100]').replace('MEMO_STATE_TO_REWARD[memoState]', 'MEMO_STATE_TO_REWARD.GetValueOrDefault(memoState)')
    a=a.replace('SeedOfInfinityManager.', 'Scene.Seed.').replace('newQuestState(player)', 'getQuestState(player,true)')
    if output_name(src)!=name:a=re.sub(r'\b'+name+r'\b',output_name(src),a)
    if name=='NewbieTravelToken':a=a.replace('static readonly Dictionary','readonly Dictionary').replace('GUIDES[npc.getId()]','GUIDES.GetValueOrDefault(npc.getId())')
    if name=='NewbieTravelToken':a=re.sub(r'List.of\(([^)]*)\)',r'new List<string>{\1}',a)
    a=a.replace('SkillData.getInstance().getSkill(', 'new Skill(').replace('SkillCaster.triggerCast(', 'castSkill(')
    a=a.replace('killer.getAppearance().getVisibleName()', 'killer.getName()').replace('player.getTransformation().getId()', 'player.getTransformationId()')
    a=a.replace('MEMO_STATE_TO_ITEM.get(qs.getMemoState())','MEMO_STATE_TO_ITEM[qs.getMemoState()]')
    if name.startswith('Q00039_'):
        a=re.sub(r'Player looter = necklaceState[^\n]+\n[^\n]+',lambda m:m[0].replace('looter','necklaceLooter'),a)
    if name.startswith('Q00416_'):
        i=a.find('QuestState qs = getRandomPartyMemberState')
        j=a.find('QuestState qs = getQuestState',i)
        if 0<i<j:a=a[:i]+re.sub(r'\bqs\b','partyState',a[i:j])+a[j:]
    a=re.sub(r'(qs.setState\(Phase.CREATED\);)(\s*\}\s*case Phase.CREATED:)',r'\1 goto case Phase.CREATED;\2',a)
    if name.startswith(('Q00027_', 'Q00112_', 'Q00334_', 'Q00348_', 'Q00638_', 'Q00065_', 'Q00336_', 'Q00234_')):
        for line in sorted({'Q00027':[112],'Q00112':[41],'Q00334':[530,639,950],'Q00348':[295,1274],'Q00638':[176],'Q00065':[287],'Q00336':[200,1066],'Q00234':[210,260]}[name[:6]],reverse=True):
            lines=a.splitlines(True)
            pos=line-4
            if pos<len(lines) and lines[pos].strip().startswith('case '):
                indent=lines[pos][:len(lines[pos])-len(lines[pos].lstrip())]
                for end in range(pos+1,len(lines)):
                    if lines[end].rstrip()==indent+'}':
                        lines[end]=indent+'    break;\n'+lines[end]
                        break
                a=''.join(lines)
    if name.startswith('Q00501_'):
        a=a.replace('Creature summoner = npc.getSummoner();','Npc summoner = npc.Summoner;').replace(' && summoner.isNpc()', '').replace('summoner.asNpc()', 'summoner').replace('player.getEffectList().getFirstBuffInfoByAbnormalType(AbnormalType.FATAL_POISON) != null','player.isAffectedBySkill(4082)')
    if name=='PolymorphingOnAttack':
        a=a.replace('protected static readonly NpcStringId','private static readonly NpcStringId')
        a=re.sub(r'tmp\.get\((\d)\)',r'tmp[\1]',a).replace('new CreatureSay(', 'new NpcSay(')
        a=a.replace('Creature originalAttacker = isSummon ? attacker.getSummon() : attacker;', 'Npc pet=isSummon && attacker.hasSummon()?attacker.Summon:null;').replace('newNpc.addDamageHate(originalAttacker, 0, 500);','if(pet!=null){newNpc.addDamageHate(pet,0,500);return;} newNpc.addDamageHate(attacker,0,500);').replace('newNpc.attack(originalAttacker);','newNpc.attack(attacker);')
    if name in ('KetraOrcSupport','VarkaSilenosSupport'):
        a=a.replace('BUFF.get(int.Parse(evt))','BUFF[int.Parse(evt)]').replace('StringUtil.isNumeric(evt) && BUFF.ContainsKey(int.Parse(evt))','int.TryParse(evt,out var choice) && BUFF.ContainsKey(choice)')
        i=a.index('else if (evt.Equals("TELEPORT"))')
        j=a.index('return htmltext;',i)
        a=a[:i]+"""else if(evt=="TELEPORT"||evt.StartsWith("travel_"))
            return AllianceTravel.Visit(this,npc,player,getAllianceLevel(player),evt);
        """+a[j:]
    if name=='Natives':
        a=a.replace('npc.getSpawn().decreaseCount(npc);','// FlushScene releases the spawn slot on deletion.')
    if name in ('Nottingale','Lekon'):
        a=a.replace('AirShipManager.getInstance().hasAirShipLicense(clan.getId())','clan.AirshipLicensed').replace('AirShipManager.getInstance().hasAirShipLicense(clanId)','player.getClan().AirshipLicensed').replace('AirShipManager.getInstance().hasAirShip(clanId)','player.getClan().AirshipActive').replace('RADARS.get(int.Parse(evt.Substring(6, 8)))','RADARS[int.Parse(evt.Substring(6, 2))]')
    if name=='BatwingDrake':
        a=a.replace('MinionList.spawnMinion(drake, PARASITIC_LEECH)','addMinion(drake, PARASITIC_LEECH)').replace('new(drake.getMinionList().getSpawnedMinions())','drake.getSpawnedMinions()')
    if name=='Ranku':
        a=a.replace('static readonly HashSet<int> MY_TRACKING_SET = ConcurrentHashMap.newKeySet();','readonly HashSet<int> MY_TRACKING_SET = new();').replace('MY_TRACKING_SET.remove','MY_TRACKING_SET.Remove').replace('MinionList.spawnMinion(master, MINION_2)','addMinion(master, MINION_2)').replace('minion.reduceCurrentHp(minion.getMaxHp() / 100, killer, null);','if(killer!=null && minion.Drain(minion.getMaxHp()/100,killer))onKill(minion,killer,false);')
    if name=='MonumentOfHeroes':
        a=a.replace('if (OlympiadConfig.OLYMPIAD_ENABLED)','if (OlympiadMatch.Enabled)').replace('int weaponId = int.Parse(evt);','if(!int.TryParse(evt,out int weaponId))return null;')
    if name=='Typhoon':
        i=a.index('Npc boss = DatabaseSpawnManager')
        j=a.index('public override void onTimerEvent',i)
        a=a[:i]+"""}
    public override void Initialize()
    {
        foreach(var m in Scene.Visible().Where(m=>m.T.Id==TYPHOON&&m.Hp>0))onSpawn(Scene.Wrap(m));
    }
    """+a[j:]
    if name=='WarriorFishingBlock':
        a=a.replace('WorldObject obj = npc.getTarget();','var obj=npc.getTarget() as Player;').replace('Player target = obj.asPlayer();','Player target = obj;').replace('npc.getAI().notifyActionAttacked(target);','npc.attack(target);').replace('npc.addAttackerToAttackByList(target);','npc.setTarget(target);')
    if name=='SupportUnitCaptain':a=a.replace('RequestAcquireSkill.showSubUnitSkillList(player);','SubUnitSkills.Show(player);')
    if name.startswith('Q00457_'):
        a=a.replace('private static HashSet<Spawn> _escortCheckers;', '').replace('addSpawnId(ESCORT_CHECKER);','')
        a=a.replace('foreach (Spawn escortSpawn in _escortCheckers)','foreach (Npc escort in npc.Nearby(1000,false).Where(n=>n.Id==ESCORT_CHECKER&&!n.isDead()))').replace('Npc escort = escortSpawn.getLastSpawn();','').replace('npc.isInsideRadius2D(escort, 1000)','npc.isInsideRadius2D(escort.getLocation(), 1000)')
        a=a.replace('qs.exitQuest(QuestFinishType.REPEATABLE);','cancelScriptTimer("CHECK",npc,player); qs.exitQuest(true);return;').replace('new CreatureSay(', 'new NpcSay(').replace('npc.setTarget(null);','npc.RestoreTarget(null);').replace('npc.getAI().setIntentionIdle();','npc.setIntentionActive();')
        a=a.replace('!qs.isStarted() && qs.isNowAvailable()', '(!qs.isStarted() && (qs.isCreated() || qs.isNowAvailable()))').replace('npc.setScriptValue(0);','if(!qs.isCreated()||player.getLevel()<MIN_LV||npc.getTarget()!=null)return null; npc.setScriptValue(0);')
        i=a.index('public override void onSpawn')
        j=a.index('private void broadcastNpcSay',i)
        a=a[:i]+a[j:]
        a=a.replace('((whisper) ? player : npc).sendPacket(', 'player.sendPacket(')
    if name.startswith(('Q00693_','Q00694_','Q00695_')):
        a=a.replace('InstanceManager.getInstance().getPlayerInstance(player, false)','player.World').replace('world.getParameters().getInt(', 'world.Tags.GetValueOrDefault(')
    if name.startswith('Q00693_'):
        a=a.replace('SeedOfDestructionManager.getInstance().getSoDState()', 'Scene.Globals.DestructionStage(UtcMillis())').replace('InstanceManager.getInstance().getInstanceTime(talker, templateId)','talker.P.InstanceLocks.GetValueOrDefault(templateId)').replace('teleportPlayer(player, ENTER_TELEPORT_LOC, world.getId(), true);','player.teleToLocation(ENTER_TELEPORT_LOC,true);')
        a=a.replace('if (getRandom(1000) >=', 'if(memberCount<1||difficulty<1||difficulty>4)return false; if (getRandom(1000) >=')
        a=a.replace('if (evt.Equals("32527-05.htm"))','if(evt is "32527-07.html" or "32527-08.html" or "32527-09.html" or "32527-10.html")return qs.isMemoState(1)?evt:null; if (evt.Equals("32527-05.htm"))')
    if name.startswith(('Q00694_','Q00695_')):
        i=a.index('Calendar reenter')
        j=a.index('SystemMessage sm',i)
        a=a[:i]+"""var reset=Instance.NextHallReset(DateTime.Now,REENTER_HOUR);
        """+a[j:]
        a=a.replace('InstanceManager.getInstance().setReenterPenalty(allowed.getObjectId(), TEMPLATE_ID, reenter.getTimeInMillis());','allowed.P.InstanceLocks[TEMPLATE_ID]=reset;allowed.Dirty=true;').replace('if (allowed.isOnline())','if (allowed.World==world)').replace('REWARD_PAGES[rewardId]','REWARD_PAGES.GetValueOrDefault(rewardId)').replace('if (memberState == null)','if (memberState == null||!memberState.isStarted()||!world.containsPlayer(member))')
        a=a.replace('finishInstance(world);','world.Tags.Remove("tag");finishInstance(world);')
    if name.startswith('Q00456_'):
        import xml.etree.ElementTree as ET
        ids=set(map(int,re.findall(r'\b\d{3,5}\b',a[a.index('private static readonly int[] WEAPONS'):a.index('public Q00456_')])))
        labels={}
        for file in (data/'stats/items').glob('*.xml'):
            for item in ET.parse(file).getroot().findall('item'):
                key=int(item.get('id'))
                if key in ids:labels[key]=item.get('name')
        entries=''.join(f'            {key} => {json.dumps(label)},\n' for key,label in sorted(labels.items()))
        i=a.index('foreach (AggroInfo')
        j=a.index('if (attacker.isInParty()',i)
        a=a[:i]+'foreach(Player attacker in npc.Contributors)\n        {\n            '+a[j:]
        a=a.replace('allowedPlayerMap.get(', 'allowedPlayerMap.GetValueOrDefault(').replace('allowedPlayerMap.remove(', 'allowedPlayerMap.Remove(').replace('!allowedPlayers.isEmpty()', 'allowedPlayers.Count>0')
        a=a.replace('ItemTemplate item = ItemData.getInstance().getTemplate(reward);','string label=reward switch\n        {\n'+entries+'            _=>reward.ToString()\n        };').replace('item.getName()', 'label')
    if name.startswith('Q00422_'):
        a=a.replace('Item petItem = player.getInventory().getItemByItemId(PENITENTS_MANACLES);','var petItem = player.getItemByItemId(PENITENTS_MANACLES);')
        a=a.replace('petItem.getEnchantLevel()', 'player.P.PenitentLevel')
        a=a.replace('Summon summon = player.getSummon();','Npc summon = player.hasSummon()?player.Summon:null;')
    if name.startswith('Q00504_'):
        a=re.sub('private static readonly SiegableHall BANDIT_STRONGHOLD = .*?;', 'private Siege BANDIT_STRONGHOLD=>Scene.Estates.Hall(35).getSiege();',a)
        a=a.replace('BANDIT_STRONGHOLD.getSiegeDate().getTime().toString()', 'BANDIT_STRONGHOLD.NextDate').replace('private static int getChallengerCount()', 'private int getChallengerCount()')
        a=re.sub(r'Dictionary<int, SiegeClan> attackers = .*?return attackers.size\(\).*?;', 'return BANDIT_STRONGHOLD.Attackers.Count(id=>id!=Scene.Estates.HallOwner(35)?.Id);',a,flags=re.S)
    if name.startswith('Q10275_'):
        a=a.replace('getItemEquipped(player, Inventory.PAPERDOLL_RHAND)','player.P.QuestWeapon').replace('evt.Length()', 'evt.Length').replace('evt.charAt(0)','evt[0]').replace('Character.isDigit','char.IsAsciiDigit')
        a=re.sub(r'giveItems\(player, (YI[N]SWORD|YANGSWORD), 1, Elementals.\w+, 10\);',r'giveItems(player, \1, 1);',a)
        a=a.replace('giveItems(player, PENITENTS_MANACLES, 1);','giveItems(player, PENITENTS_MANACLES, 1); player.P.PenitentLevel=player.getLevel(); player.P.PenitentXp=0;')
    if name.startswith('Q00421_'):
        a=re.sub(r'int level = flute.getEnchantLevel\(\);.*?(?=takeItems\(talker, flute.getId\(\), -1\);)', 'if(!DragonPet.Evolve(talker,flute.getId()))return "30747-18.html";\n',a,flags=re.S)
        a=a.replace('flute.getObjectId()', 'flute.getId()').replace('getFlute(talker).getEnchantLevel()', 'DragonPet.Level(talker,getFlute(talker).getId())').replace('flute.getEnchantLevel()', 'DragonPet.Level(player,flute.getId())').replace('Summon summon = player.getSummon();','Npc summon=player.Summon;').replace('Summon summon = talker.getSummon();','Npc summon=talker.Summon;').replace('summon.getControlObjectId()', 'summon.getInt("control")').replace('attacker.getSummon().getControlObjectId()', 'attacker.Summon?.getInt("control")').replace('return player.getInventory().getItemByItemId(fluteItemId);','return new Item(fluteItemId);')
    if name.startswith('Q00230_'):
        a=a.replace('protected MonsterData(', 'public MonsterData(').replace('protected int getCrystal','public int getCrystal').replace('protected NpcStringId getNpcStringId','public NpcStringId getNpcStringId')
    if name.startswith('Q00311_'):
        a=a.replace('ZoneManager.getInstance().getZoneById','ZoneType.ById').replace('protected static readonly ZoneType','private static readonly ZoneType').replace('protected static Npc','private Npc').replace('private static Npc','private Npc').replace('private static long respawnTime','private long respawnTime')
        a=a.replace('respawnTime = Scene.Globals.getLong','}\n public override void Initialize(){\n respawnTime = Scene.Globals.getLong')
        a=a.replace('ALTARZONE.getCharactersInside()', 'Scene.Inside(ALTARZONE)').replace('ALTARZONE.getPlayersInside()', 'Scene.PlayersInside(ALTARZONE)')
        a=a.replace('_altarGuardian.setCurrentHp(_altarGuardian.getMaxHp());','if(_altarGuardian==null)return; _altarGuardian.setCurrentHpMp(_altarGuardian.getMaxHp(),_altarGuardian.Body.Mp);').replace('_altarGuardian.isInvul()', '_altarGuardian.Body.Invulnerable').replace('_altarGuardian.setInvul(false);','_altarGuardian.Body.Invulnerable=false;').replace('_altarGuardian.setInvul(true);','_altarGuardian.Body.Invulnerable=true;')
        a=a.replace('getRandom(1d)','Random.Shared.NextDouble()').replace('targetTrigger.getTarget().asPlayer()', 'targetTrigger.getTarget() as Player')
        a=a.replace('targetTrigger.getTarget() != null','targetTrigger.getTarget() is Player').replace('if (!qs.isCreated() ||','if (qs==null || !qs.isCreated() ||')
        a=re.sub(r'foreach \(BuffInfo info.*?(?=_altarGuardian.broadcastPacket\(new MagicSkillUse)', 'player.Effects[DEBUFF_SKILL_ID]=Environment.TickCount64+120000;\n ',a,flags=re.S)
    if name.startswith('Q00230_'):
        a=a.replace('Summon summon =','Npc summon =').replace('npc.getVariables().getObject("ATTACKER", Summon.class)','npc.ObjectValue<Npc>("ATTACKER")')
        a=a.replace('addAttackDesire(npc, attacker.getSummon(), 100000);','npc.attack(attacker.Summon);').replace('attacker.getSummon()', 'attacker.Summon').replace('if (isSummon)','if (isSummon && attacker.hasSummon())')
    if name.startswith('Q00311_'):
        a=a.replace('creature instanceof Attackable','creature.isAttackable()').replace('foreach (Creature creature','foreach (Npc creature')
        a=a.replace('_varangkaShaman.isInvul()', '_varangkaShaman.Body.Invulnerable').replace('_varangkaShaman.setInvul(false);','_varangkaShaman.Body.Invulnerable=false;').replace('_varangkaShaman.setInvul(true);','_varangkaShaman.Body.Invulnerable=true;')
        a=a.replace('(!players.isEmpty()) ? players.get(getRandom(0, (players.size() - 1))) : null','getRandomEntry(players)')
    if name=='CastleMercenaryManager':
        a=a.replace('StringTokenizer st = new StringTokenizer(evt, " ");','var args=evt.Split(\' \',StringSplitOptions.RemoveEmptyEntries);if(args.Length==0)return null;').replace('switch (st.nextToken())','switch (args[0])')
        a=a.replace('NpcHtmlMessage html = new NpcHtmlMessage(npc.getObjectId());','').replace('html.setHtml(getHtm(', 'htmltext=getHtm(').replace('-limit.html"));','-limit.html");').replace('html.Replace(', 'htmltext=htmltext.Replace(').replace('player.sendPacket(html);','')
        a=re.sub(r'int listId = int.Parse.*?showBuyWindow\(player, listId, false\);','return MercenaryShop.Open(npc,player,args);',a,flags=re.S)
    if name=='SplendorNinjas':
        a=a.replace('HashSet<int> mainForms','int[] mainForms').replace('OTHER_SELF.values()', 'OTHER_SELF.Values.ToArray()')
        a=re.sub(r'NpcSpawnTemplate spawnTemplate = .*?getSpawnLocation\(\);','Location location=spawn?.getLocation();',a,flags=re.S)
    if name=='CastleTeleporter':
        a=a.replace('MapRegionData.getInstance().getMapRegionLocId(npc.getX(), npc.getY())','ZoneMap.Region(npc.getLocation())').replace('MapRegionData.getInstance().getMapRegionLocId(pl)','ZoneMap.Region(pl.Position)').replace('World.getPlayers()', 'Scene.Estates.OnlinePlayers')
        a=a.replace('pl.sendPacket(msg);','pl.Post(msg.Encode());')
    if name=='CastleSiegeManager':
        a=a.replace('addGreetingId(SIEGE_MANAGER);','addGreetingId(SIEGE_MANAGER);addTalkId(SIEGE_MANAGER);').replace('npc.getCastle().getSiege().listRegisterClan(player);','npc.getCastle().showSiegeInfo(player);')
        a=a.replace('npc.getConquerableHall().','npc.getConquerableHall()!.')
    if name=='AltarGatekeeper':
        a=a.replace('static volatile long','static long').replace('if ((now - _lastShoutAt) < SHOUT_COOLDOWN)','long last=Interlocked.Read(ref _lastShoutAt); if (now-last<SHOUT_COOLDOWN || Interlocked.CompareExchange(ref _lastShoutAt,now,last)!=last)').replace('_lastShoutAt = now;', '')
    if name=='HellboundCore':
        a=a.replace('World.forEachVisibleObjectInRange(npc, Creature.class, 900, naia ->','foreach(var naia in Scene.Visible().Where(m=>m.T.Id==NAIA).Select(Scene.Wrap).Where(n=>n.InstanceId==npc.InstanceId && npc.calculateDistance3D(n)<=900).ToArray())').replace('naia.isChanneling()', 'naia.isCastingNow()').replace('});','}')
    if name=='TimakOrcTroopLeader':
        a=a.replace('monster.isTeleporting()', 'monster.Removed').replace('npc.getTemplate().getParameters()', 'npc.Body.T.Parameters')
        a=a.replace('MinionHolder is in','MinionHolder unit in').replace('for (int i = 0; i < is.getCount(); i++)','').replace('is.getId()', 'unit.getId()')
    if name=='CabaleBuffer':
        a=a.replace('protected static readonly','private static readonly').replace('nearbyPlayer.isInvul()', 'nearbyPlayer.isDead()').replace('!player.isSpawned() || ','')
        a=re.sub(r'startScriptTimer\(("[A-Z_]+"), (\d+), \2, npc\);',r'startScriptTimer(\1,\2,npc,true);',a)
        a=re.sub(r'BuffInfo info = player.getEffectList.*?return .*?;', 'return player.Auras.Level(skillId,Scene.Now);', a, flags=re.S)
    if name.startswith('Q00655_'):
        a=re.sub(r'private static readonly SiegableHall BEAST_STRONGHOLD = .*?;', '', a)
        a=a.replace('BEAST_STRONGHOLD.isRegistering()', 'Scene.Estates.BeastRegistrationOpen(UtcMillis())')
        a=a.replace('BEAST_STRONGHOLD.getNextSiegeTime()', 'Scene.Estates.BeastSiegeAt')
        a=a.replace('static bool isRegistrationOpen', 'bool isRegistrationOpen').replace('static string whyNotEligible','string whyNotEligible')
    if name=='Epidos':
        a=a.replace('new ConcurrentHashMap<>()','new()').replace('_lastHp.get(objectId)','_lastHp[objectId]').replace('_lastHp.remove','_lastHp.Remove')
        a=a.replace('npc.getMinionList().getSpawnedMinionCount()', 'npc.getSpawnedMinions().Count').replace('MinionList.spawnMinion(', 'addMinion(')
        a=a.replace('npc.isInsideRadius3D(-45474, 247450, -13994, 2000)','LocationUtil.Distance(npc.getLocation(),new(-45474,247450,-13994),true)<=2000')
        a=a.replace('_lastHp.Add(objectId, npc.getCurrentHp());','_lastHp[objectId]=npc.getCurrentHp();').replace('_lastHp.Add(npc.getObjectId(), (double) npc.getMaxHp());','_lastHp[npc.getObjectId()]=npc.getMaxHp();')
        a=a.replace('npc.deleteMe();','_lastHp.Remove(npc.getObjectId()); npc.deleteMe();')
    if name=='GeneralDilios':
        a=re.sub(r'HashSet<Spawn> _guards = .*?;', 'HashSet<Npc> _guards = new();',a)
        a=a.replace('foreach (Spawn guard in _guards)','_guards.RemoveWhere(g=>g.isDead()); foreach (Npc guard in _guards)').replace('guard.getLastSpawn().broadcastSocialAction(4);','Scene.Out.Add(Packets.SocialAction(guard.getObjectId(),4));').replace('_guards.Add(npc.getSpawn());','_guards.Add(npc);')
        a=a.replace('startScriptTimer("command_0", 60000);','if(_general==null)startScriptTimer("command_0",60000);')
    if name=='BaseTower':
        a=a.replace('static readonly Dictionary<int, Player>', 'readonly Dictionary<int, Player>').replace('new ConcurrentHashMap<>()','new()')
        a=re.sub(r'playerClass.equalsOrChildOf\((PlayerClass.\w+)\)',r'playerClass==\1',a)
        a=a.replace('pl.isOnline() && ', '').replace('pl.stopSkillEffects(SkillFinishType.REMOVED, DEATH_WORD.getSkillId());','pl.Effects.Remove(DEATH_WORD.Id);').replace('BODY_DESTROYER_TARGET_LIST.remove','BODY_DESTROYER_TARGET_LIST.Remove')
        a=a.replace('startScriptTimer("CLOSE", 60000, npc, false);','startScriptTimer("CLOSE",60000);')
    if name=='Amaskari':
        a=a.replace('master.setCurrentHp(currentHp + (currentHp / 5));','master.setCurrentHpMp((int)(currentHp*1.2),master.Body.Mp);')
        a=a.replace('minion.setCurrentHp(currentHp - (currentHp / 5));','minion.setCurrentHpMp((int)(currentHp*0.8),minion.Body.Mp);')
        a=a.replace('BuffInfo info = master.getEffectList().getBuffInfoBySkillId(BUFF_ID);','int info=master.Body.PainLevel;').replace('info.getSkill().getAbnormalLevel()', 'info').replace('info != null','info != 0').replace('info == null','info == 0')
        a=a.replace('master.isInvul()', 'master.Body.Invulnerable').replace('master.setInvul(true);','master.Body.Invulnerable=true;').replace('npc.setInvul(false);','npc.Body.Invulnerable=false;')
    if output_name(src)=='LegacyShadowSummoner':
        a=a.replace('onCreatureSee(Npc npc, Player creature)','onCreatureSee(Npc npc, Npc creature)').replace('!true && (creature.getId()', '!creature.isDead() && (creature.getId()').replace('addAttackDesire(npc, creature, 99999);','npc.attack(creature);')
    if name in ('Maguen','Nemo'):
        a=a.replace('maguen.setTitle(player.getName());','if(maguen.Removed)return null; maguen.Body.Title=player.getName();')
        a=a.replace('maguen.broadcastStatusUpdate();','Scene.Out.Add(maguen.Body.Info());')
        a=a.replace('!player.isInventoryUnder90(false)','player.P.Bag.Count>=72')
        a=a.replace('notifyEvent(', 'onEvent(').replace('getRandomPartyMember(killer)', 'getRandomPartyMember(killer,npc)')
        a=a.replace('npc.broadcastSocialAction(getRandom(1, 3));','Scene.Out.Add(Packets.SocialAction(npc.getObjectId(),getRandom(1,3)));')
        a=re.sub(r'Quest.All.FirstOrDefault\(script=>script.Name=="(Maguen|Nemo)"\)',r'new \1{Scene=Scene}',a)
        a=a.replace('maguenAi().startScriptTimer("DIST_CHECK_TIMER", 1000, maguen, player);','var ai=maguenAi(); Scene.Schedule(ai,"DIST_CHECK_TIMER",1000,maguen,player,false); Scene.Schedule(ai,"END_TIMER",59999,maguen,player,false);')
        a=re.sub(r'EffectList effectList = player.getEffectList\(\);','var effectList = player.Plasma;',a)
        a=a.replace('.getEffectList()', '.Plasma').replace('.getSkill().getAbnormalType()', '.Id')
        a=a.replace('BuffInfo ', 'var ').replace('.getFirstBuffInfoByAbnormalType(', '.Read(').replace('.stopEffects(', '.Remove(')
        a=re.sub(r'info(\w) == null \? 0 : info\1.getSkill\(\).getAbnormalLevel\(\)',r'info\1',a)
        a=a.replace('player.getVariables().getInt("TEST_MAGUEN", 0) == 0','!player.TestingMaguen').replace('player.getVariables().set("TEST_MAGUEN", 1);','player.TestingMaguen=true;').replace('player.getVariables().remove("TEST_MAGUEN");','player.TestingMaguen=false;')
        a=a.replace('if(maguen.Removed)return null; maguen.Body.Title','maguen.Body.Title').replace('Npc maguen = addSpawn(MAGUEN, npc.getLocation(), true, 60000, true);','Npc maguen = addSpawn(MAGUEN, npc.getLocation(), true, 60000, true); if(maguen.Removed)return null;')
        a=a.replace('return new Maguen{Scene=Scene}', 'return Scene.Handlers.OfType<Maguen>().FirstOrDefault()??new Maguen{Scene=Scene}')
    if name=='DrakeLeader':
        a=a.replace('WalkingTaskManager.getInstance().isOnWalk(npc)','npc.OnPatrol')
        a=a.replace('MinionList.spawnMinion(leader,','addMinion(leader,')
        a=a.replace('new(leader.getMinionList().getSpawnedMinions())','leader.getSpawnedMinions()')
        a=a.replace('leader.getMinionList().onMinionDie(minion, 0);','minion.DetachLeader();')
    if name=='DestroyedTumors':
        a=a.replace('InstanceManager.getInstance().getPlayerInstance(player, false)','player.World')
        a=a.replace('world.getParameters().getInt(', 'world.Tags.GetValueOrDefault(')
        a=a.replace('Item item = player.getInventory().getItemByItemId(13797);','ItemHolder item = player.getItemByItemId(13797);')
    if name=='Ballista':
        a=a.replace('caster.getTarget() == npc','targets.Contains(npc)').replace('FeatureConfig.BALLISTA_POINTS','30')
    if name=='BlackJudge':
        a=a.replace('DeathPenalty deathPenalty = player.getDeathPenalty();','').replace('deathPenalty.getLevel()', 'player.P.DeathPenaltyLevel')
        a=a.replace('deathPenalty.setLevel(deathPenaltyBuffLevel - 1);','player.ReduceDeathPenalty();').replace('player.sendPacket(new EtcStatusUpdate(player));','')
    if name=='TownPets':
        a=a.replace('npc.getWorldRegion().isActive()', 'npc.NearbyPlayers(1800).Count>0')
        a=a.replace('GeoEngine.getInstance().getValidLocation(npc.getX(), npc.getY(), npcZ, locX, locY, npcZ, npc.getInstanceWorld())','new Location(locX,locY,npcZ)')
    if name=='DelusionTeleport':
        i=a.index('TownZone town =')
        j=a.index('player.getVariables().set',i)
        a=a[:i]+'int townId = ZoneMap.TownAt(npc.getLocation());\n            '+a[j:]
        a=a.replace('RETURN_LOCATIONS[townId]', 'RETURN_LOCATIONS.GetValueOrDefault(townId,RETURN_LOCATIONS[0])')
    if name=='Hude':
        i=a.index('case "multisell1":')
        j=a.index('return null;',i)
        a=a[:i]+"""default:return Trade.Hude(player,npc,evt);
        }
        """+a[j:]
    if name=='SymbolMaker':
        i=a.index('case "Draw":')
        j=a.index('return htmltext;',i)
        a=a[:i]+"""default:return Trade.Symbols(player,evt);
        }
        """+a[j:]
    if name=='DragonKnight':
        a=a.replace('MinionList warriors','Npc warriors').replace('new(warriors.getSpawnedMinions())','warriors.getSpawnedMinions()').replace('warriors.onMinionDie(warrior, 0);','warrior.deleteMe();').replace('MinionList.spawnMinion(knight, DRAGON_WARRIOR);','addMinion(knight, DRAGON_WARRIOR);')
    if name=='SinWardens':
        a=a.replace('new ConcurrentHashMap<>()','new()').replace('killedMinionsCount.get(objectId)','killedMinionsCount[objectId]').replace('killedMinionsCount.remove','killedMinionsCount.Remove').replace('killedMinionsCount.Add(objectId, killedCount);','killedMinionsCount[objectId]=killedCount;')
    if name=='FairyTrees':
        a=a.replace('Playable attacker = isSummon ? killer.getSummon() : killer;', 'if(isSummon && killer.hasSummon()){var pet=killer.Summon; guardian.attack(pet); if(getRandomBoolean()){guardian.setTarget(pet);guardian.doCast(VENOMOUS_POISON.getSkill());}continue;} Player attacker=killer;')
    if name in ('BlackdaggerWing','EmeraldHorn'):a=a.replace('Creature mostHated','Player mostHated')
    if name=='CoupleMonsters':

        a=a.replace('WorldObject target', 'object target').replace('npc.setTarget(target);','npc.RestoreTarget(target);')
        i=a.index('if ((target != null) && target.isCreature())')
        j=a.index('private Skill castOnSelf',i)
        a=a[:i]+"""partner.RestoreTarget(target);
        if(target is Player actor){partner.clearAggroList();partner.addDamageHate(actor,0,1000);}
        if(target is Npc enemy){partner.clearAggroList();partner.addDamageHate(enemy,0,1000);}
    }
    """+a[j:]
    if name=='FleeMonsters':
        i=a.index('Summon summon =')
        j=a.index('int npcX',i)
        a=a[:i]+"""var origin=isSummon && attacker.hasSummon()?attacker.Summon.getLocation():attacker.Position;
        double radians=Math.Atan2(npc.getY()-origin.Y,npc.getX()-origin.X);
        """+a[j:]
        a=a.replace('Math.cos','Math.Cos').replace('Math.sin','Math.Sin').replace('GeoEngine.getInstance().getValidLocation(npcX, npcY, posZ, posX, posY, posZ, npc.getInstanceWorld())','new Location(posX,posY,posZ)').replace('npc.getAI().setIntentionMoveTo','npc.setIntentionMoveTo')
    if name=='SummonPrivatesOnDeath':
        a=a.replace('Creature attacker = isSummon && (killer.getSummon() != null) ? killer.getSummon() : killer;', 'Npc pet=isSummon && killer.hasSummon()?killer.Summon:null;').replace('parameters.getMinionList("Privates")','npc.Minions("Privates")').replace('privates.getCount()', '1').replace('newNpc.addDamageHate(attacker, 0, 500);','if(pet!=null){newNpc.addDamageHate(pet,0,500);continue;} newNpc.addDamageHate(killer, 0, 500);').replace('newNpc.attack(attacker);','newNpc.attack(killer);')
    if name=='Rignos':a=a.replace('Summon summon = player.getSummon()', 'Npc summon = player.Summon')
    if name=='BerserkerMonsters':
        i=a.index('HashSet<int> clans')
        j=a.index('public override void onKill',i)
        a=a[:i]+"""var clans=Zone.Types.Values.Where(t=>BERSERKERS.ContainsKey(t.Id)).SelectMany(t=>t.Clans).ToHashSet();
        foreach(var t in Zone.Types.Values)
            if(t.Clans.Any(clans.Contains))addKillId(t.Id);
    }
    """+a[j:]
        a=a.replace('int maxRoarCount = BERSERKERS[berserker.getId()];','if(!BERSERKERS.TryGetValue(berserker.getId(),out var maxRoarCount))continue;').replace('(maxRoarCount == null) || ','')
    if name=='OracleTeleport':a=a.replace('byte qsState','int qsState').replace('player.getAllActiveQuests().size()', 'player.P.Stages.Count(pair=>pair.Key>0&&pair.Value>0)').replace('addStartNpc(RIFT_POSTERS);','Id=-7001; addStartNpc(RIFT_POSTERS);')
    if name=='TeleportToRaceTrack':a=a.replace('HashSet<int> teleporterLocations','int[] teleporterLocations')
    if output_name(src)=='ShadowSummoner':
        a=a.replace('Playable playable = npc.getVariables().getObject("playable", Playable.class);','Player playable = npc.SummonTarget; if(playable==null)return;').replace('npc.getVariables().set("playable", attacker);','npc.SummonTarget=attacker;')
    if parent:a=saga.complete(a)
    import field_port
    a=field_port.port(name,a)
    if name=="Q00255_Tutorial":
        import tutorial_port
        a=tutorial_port.complete(a)
    if name.startswith(("Q00511_","Q00726_","Q00727_")):
        import dungeon_port
        a=dungeon_port.port(a)
    if name=='Chimeras':
        a=re.sub('RatesConfig.RATE_DEATH_DROP_AMOUNT_MULTIPLIER.*?;', '1;',a)
        a=a.replace('StatSet params, ','').replace('params.getObject("loc", Location.class)','(Location)npc.Vars["newHome"]').replace('!npc.isInsideRadius2D(loc, 200)','LocationUtil.Distance(npc.getLocation(),loc,false)>200')
        a=re.sub(r'npc.getSpawn\(\).setLocation.*?startScriptTimer\("TELEPORT", params,', 'npc.MoveHome(loc);startScriptTimer("TELEPORT",',a,flags=re.S)
        a=a.replace('npc.setDead(true);','npc.doDie(caster);').replace('npc.onDecay();','npc.decayMe();')
    if name in ('SpikeSlasher','NecromancerOfTheValley'):
        a=a.replace('Playable playable = npc.getVariables().getObject("playable", Playable.class);','Player playable = npc.SummonTarget; if(playable==null)return;').replace('npc.getVariables().set("playable", attacker);','npc.SummonTarget=attacker;').replace('explodingGhost.getVariables().set("playable", playable);','explodingGhost.SummonTarget=playable;')
    if name=='ZealotOfShilen':
        a=re.sub('World.getNearestVisibleObject.*?;', 'Scene.Visible().Where(m=>m.Hp>0&&m.T.Hostile&&m.Id!=npc.getObjectId()).Select(m=>Scene.Wrap(m)).Where(n=>n.InstanceId==npc.InstanceId).OrderBy(n=>LocationUtil.Distance(n.getLocation(),npc.getLocation(),true)).FirstOrDefault();',a)
    if name=='HerbTotem':
        a=a.replace('Skill buff = npc.getParameters().getObject("Skill0" + variables.getInt("BUFF_SLOT") + "_ID", SkillHolder.class).getSkill();','var buff = npc.getParameters().getSkillHolder("Skill0" + variables.getInt("BUFF_SLOT") + "_ID")?.getSkill();if(buff==null)return;')
    if name=='ValleyMoraleBoost':
        a=re.sub('EnumMap<PlayerClass, Double> CLASS_POINTS = .*?;', 'Dictionary<PlayerClass,double> CLASS_POINTS = new();',a).replace('Double classPoints = CLASS_POINTS.get(member.getPlayerClass());','double classPoints = CLASS_POINTS.GetValueOrDefault(member.getPlayerClass());').replace('if (classPoints != null)','if (classPoints != 0)')
    if name=='Slaves':
        a=a.replace('Collection<Monster>','List<Npc>').replace('!slaves.isEmpty()', 'slaves.Count>0').replace('DecayTaskManager.getInstance().Add(slave);','startScriptTimer("escape",30000,slave);').replace('public Slaves()', 'public override void onTimerEvent(string evt,Npc npc,Player p){if(evt=="escape")npc.deleteMe();} public Slaves()')
    return '#nullable disable\n#pragma warning disable 0162,0414,0219,0108,0649\nnamespace HighFiveQuests;\n'+a
files=sorted((data/'scripts/quests').rglob('*.java'))
files+=sorted((data/'scripts/ai').rglob('*.java'))
if '--saga' in sys.argv:
    for src in files:
        if 'Saga' in src.stem or 'TerritoryWarScripts' in src.as_posix():
            translated=convert(src)
            if translated:(dest/(output_name(src)+'.cs')).write_text(translated)
    sys.exit()
for f in dest.glob('*.cs'):f.unlink()
import beast_data
beast_data.extract(data)
clan_source=data/'scripts/ai/others/VillageMaster/ClanMaster'
Path("Data/dialog/ClanMaster").mkdir(parents=True,exist_ok=True)
for page in clan_source.glob('*.htm'):shutil.copy(page,'Data/dialog/ClanMaster')
shutil.copy(data/'stats/players/skillTrees/pledgeSkillTree.xml','Data')
manual={'scripts/ai/areas/BeastFarm/FeedableBeasts.java','scripts/quests/TerritoryWarScripts/TerritoryWarSuperClassLoader.java','scripts/ai/areas/Hellbound/HellboundPointData.java'}
manual.add((clan_source/"ClanMaster.java").relative_to(data).as_posix())
crystal='Q00350_EnhanceYourWeapon'
manual.add(f'scripts/quests/{crystal}/{crystal}.java')
shutil.copyfile(data/'LevelUpCrystalData.xml','Data/LevelUpCrystalData.xml')
import xml.etree.ElementTree as dungeon_xml
for xml_file in (data/'instances/PailakaRuneCastle').glob('*.xml'):
    template=int(dungeon_xml.parse(xml_file).getroot().attrib['id'])
    if 80<=template<=88:shutil.copyfile(xml_file,f'Data/Dungeon{template}.xml')
for pet in (12311,12312,12313,12526,12527,12528): shutil.copy(next((data/"stats/pets").glob(str(pet)+"_*.xml")),"Data")
folder=Path('Data/dialog')/crystal
folder.mkdir(exist_ok=True)
for page in (data/'scripts/quests'/crystal).glob('*.htm*'):shutil.copy(page,folder/page.name)
manual.update("scripts/ai/areas/ForgeOfTheGods/"+n+".java" for n in ("TarBeetle","TarBeetleSpawn"))
shutil.copyfile(data/"scripts/ai/areas/ForgeOfTheGods/tar_beetle.xml","Data/tar_beetle.xml")
manual.add("scripts/ai/areas/Gracia/AI/Lindvior.java")
import area_loaders
import raid_port
manual.update(raid_port.generate(data))
manual.update(area_loaders.extract(data))
manual.add("scripts/quests/TerritoryWarScripts/TerritoryWarSuperClass.java")
ward_source=data.parent.parent/'db_installer/sql/game/territory_spawnlist.sql'
if ward_source.exists():
    ward_rows=re.findall(r'\((\d+),null,(365\d+),(-?\d+),(-?\d+),(-?\d+),(-?\d+),3\)',ward_source.read_text())
    if len(ward_rows)!=81:raise ValueError("Expected 81 ward positions")
    Path('Data/wards.tsv').write_text(''.join('\t'.join(row)+'\n' for row in ward_rows))
manual.add("scripts/ai/areas/Hellbound/HellboundEngine.java")
manual.add("scripts/ai/areas/Hellbound/HellboundSpawns.java")
shutil.copyfile(data/"scripts/ai/areas/Hellbound/hellboundSpawns.xml","Data/hellboundSpawns.xml")
manual.update(["scripts/ai/others/DivineBeast.java","scripts/ai/others/Spawns/NoRandomActivity.java"])
manual.add("scripts/ai/others/Servitors/Servitors.java")
import sin_eater
manual.update([sin_eater.generate(data),"scripts/ai/areas/ForestOfTheDead/EilhalderVonHellmann.java","scripts/ai/others/Spawns/DayNightSpawns.java"])
import air_routes
manual.update(air_routes.generate(data))
import residence_data
residence_data.extract(data)
import buffer_data
buffer_data.extract(data)
manual.update("scripts/ai/others/NpcBuffers/"+n+".java" for n in ("NpcBufferAI","NpcBufferSkillData","NpcBufferData","NpcBuffers","NpcBuffersData"))
import world_port
manual.update(world_port.generate(data))
import item_port
item_port.generate(data)
import signs_port
signs_port.generate(data)
for src in files:
    if src.relative_to(data).as_posix() in manual:continue
    translated=convert(src)
    if translated:(dest/(output_name(src)+'.cs')).write_text(translated)
master=(data/'scripts/quests/QuestMasterHandler.java').read_text()
names=re.findall(r'^\s*(Q\d+_\w+)\.class\b',master,re.M)
if not names:raise ValueError("Empty quest registration list")
(dest/'QuestMasterHandler.cs').write_text(
    'namespace HighFiveQuests;\ninternal static partial class QuestMasterHandler\n{\n'
    '    static readonly string[] Registration = [\n'+
    ''.join(f'        "{name}",\n' for name in names)+'    ];\n}\n')
diagnostics=[]
for i in range(12):
    result=subprocess.run(['dotnet','build','-c','Release','--no-restore','--nologo'],stdout=subprocess.PIPE,stderr=subprocess.STDOUT,text=True)
    diagnostics.append(result.stdout)
    errors=set(re.findall(r'Scripts/(\w+\.cs)\(\d+,\d+\): error',result.stdout))
    print('pass',i,len(list(dest.glob('*.cs'))),len(errors),flush=True)
    if not errors:
        if result.returncode:print(result.stdout[:1000])
        break
    Path('../scratch/fail'+str(i)).write_text(result.stdout)
    for f in errors:(dest/f).unlink()
index={}
for src in files:
    ok=(dest/(output_name(src)+'.cs')).exists()
    if src.relative_to(data).as_posix() in manual:
        index[src.relative_to(data).as_posix()]=(Path("Ports")/(src.stem+".cs")).is_file() and result.returncode==0
        continue
    index[src.relative_to(data).as_posix()]=ok
    if ok:
        folder=Path('Data/dialog')/output_name(src)
        folder.mkdir(parents=True,exist_ok=True)
        if '/ai/' in src.as_posix():
            for ident in set(re.findall(r'\b\d{5}\b',src.read_text())):
                default=data/'html/default'/(ident+'.htm')
                if default.exists():shutil.copy(default,folder/default.name)
        for h in src.parent.glob('*.htm*'):shutil.copy(h,folder/h.name)
Path('docs/coverage.txt').write_text('\n'.join(('compiled ' if v else 'partial  ' if 'Q00255_' in k else 'pending  ')+k for k,v in index.items())+'\n')
import status

import pending
pending.report(data,diagnostics)
import batch_audit
batch_audit.audit(data,files,convert,output_name,diagnostics)
