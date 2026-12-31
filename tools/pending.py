"""Report compiler diagnostics and unsupported callbacks for pending source files."""
from pathlib import Path
import collections, csv, sys, re
def report(data, logs):
    errors=collections.defaultdict(set)
    for log in logs:
        for name,code,message in re.findall(r'Scripts/(\w+)\.cs\([^)]*\): error (CS\d+): (.*?) \[',log):
            errors[name].add(code+' '+message.split(' and no accessible')[0])
    supported=set('getNpcStringId getRandomPartyMemberState onItemTalk onOlympiadMatchFinish onRouteFinished onEnterZone onTalk onFirstTalk onEvent onKill onAttack onSpawn onTimerEvent actionForEachPlayer checkPartyMember onAggroRangeEnter onCreatureSee onSkillSee onSpellFinished getTerritoryIdForThisNPCId'.split())
    with open('docs/pending.tsv','w',encoding='utf8',newline='') as stream:
        out=csv.writer(stream,delimiter='\t')
        out.writerow(['Java','Callbacks outside converter','Dependencies','Compiler diagnostics (first 3 unique)'])
        for row in Path('docs/coverage.txt').read_text().splitlines():
            status,relative=row.split(maxsplit=1)
            if status!='pending':continue
            src=data/relative
            code=src.read_text()
            callbacks=sorted(set(re.findall(r'@Override\s+public \w+ (\w+)\(',code))-supported)
            imports=sorted(set(re.findall(r'import [\w.]+\.(\w+);',code))-{'Player','Npc','Quest','QuestState','Script','State'})
            out.writerow([relative,', '.join(callbacks),', '.join(imports),' | '.join(sorted(errors[src.stem])[:3])])
if __name__=='__main__':
    report(Path(sys.argv[1]),[p.read_text() for p in sorted(Path('../scratch').glob('fail[0-9]*'))])
