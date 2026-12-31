from pathlib import Path
import re,sys
p=Path(sys.argv[1])/'scripts/ai/others'
def read(name):return (p/(name+'.java')).read_text()
morph=read('PolymorphingOnAttack')
with open('Quests/AiRules.cs','w') as out:
 def emit(x):print(x,file=out)
 emit('internal static class AiRules\n{')
 for name,table,src in [('Angel','ANGELSPAWNS','PolymorphingAngel'),('Rage','BERSERKERS','BerserkerMonsters/BerserkerMonsters')]:
  rows=re.findall(table+r'\.put\((\d+), (\d+)\)',read(src))
  emit('    public static readonly Dictionary<int,int> '+name+'=new()\n    {')
  for k,v in rows:emit('        ['+k+']='+v+',')
  emit('    };')
 emit('    public static readonly Dictionary<int,(int To,int Low,int High,int Chance,int Line)> Morph=new()\n    {')
 for k,v in re.findall(r'MOBSPAWNS.put\((\d+), Arrays.asList\(([^)]+)\)',morph):emit('        ['+k+']=('+v+'),')
 emit('    };\n    public static readonly NpcStringId[] Taunts=\n    [')
 for msg in re.findall(r'NpcStringId\.[A-Z0-9_]+',morph):emit('        '+msg+',')
 emit('    ];\n    public static readonly Dictionary<int,(int X,int Y,int Z)[]> Points=new()\n    {')
 for k,v in re.findall(r'SPAWN_POINTS.put\((\d+), new Location\[\]\s*\{([^}]+)',read('RandomSpawn')):
  emit('        ['+k+']=['+','.join(re.findall(r'new Location(\([^)]+\))',v.replace(', 0)',')')))+'],')
 emit('    };\n}')
