import re,sys
from pathlib import Path
def extract(data):
    src=(Path(data)/'scripts/ai/areas/BeastFarm/FeedableBeasts.java').read_text()
    constants=dict(re.findall(r'final int (\w+) = (\d+);',src))
    tables={}
    for k,v in re.findall(r'final int\[\]\[\] (\w+)\s*=\s*(.*?);',src):
        tables[k]=re.sub(r'\bTRAINED_\w+',lambda m:constants[m[0]],v).replace('{','[').replace('}',']')
    rows=[]
    for line in src.splitlines():
        if m:=re.search(r'new GrowthCapableMob\((\d+), (\d+)\)',line):
            stage,chance=m.groups()
            options={}
        if m:=re.search(r'temp.addMobs\((\w+), (\w+)\)',line):
            options[constants[m[1]]]=tables[m[2]]
        if m:=re.search(r'GROWTH_CAPABLE_MONSTERS.put\((\d+), temp\)',line):
            for food,choices in options.items():
                rows.append(f'        [({m[1]},{food})]=new({stage},{chance},{choices}),')
    assert len(rows)>=54
    mad=','.join(f'[{k}]={v}' for k,v in re.findall(r'MAD_COW_POLYMORPH.put\((\d+), (\d+)\)',src))
    messages=[]
    for line in src.splitlines():
        if 'NpcStringId.' in line and 'NpcStringId.get' not in line:
            names=re.findall(r'NpcStringId\.[A-Z_0-9]+',line)
            if names:messages.append('['+','.join(names)+']')
    Path('Ports/BeastGrowth.g.cs').write_text('namespace HighFiveQuests;\ninternal sealed partial class FeedableBeasts\n{\n    static readonly Dictionary<(int,int),Growth> Choices=new(){\n'+'\n'.join(rows)+'\n    };\n    static readonly Dictionary<int,int> Mad=new(){'+mad+'};\n    static readonly NpcStringId[][] Lines=['+','.join(messages)+'];\n}\n')
if __name__=='__main__':extract(sys.argv[1])
