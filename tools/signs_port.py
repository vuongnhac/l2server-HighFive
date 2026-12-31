"""Places of Mammon's servants, preachers and patrols (AutoSpawns.cs) of the Festival of Darkness (Festival.cs) and of the Dimensional Rift (Rift.cs)."""
from pathlib import Path
import re,shutil
def rows(sql,table):
    text=sql.read_text(encoding='utf-8');body=text[text.index('INSERT INTO `'+table):]
    return [[v.strip().strip("'") for v in m[1].split(',')] for m in re.finditer(r'^\((.*?)\)[,;]',body,re.M)]
def spawns(sql):
    """group, npc, count, first, again, gone, announced, random, places"""
    places={}
    for g,x,y,z,h in rows(sql/'random_spawn_loc.sql','random_spawn_loc'):places.setdefault(g,[]).append(f'{x},{y},{z},{h}')
    for r in sorted(rows(sql/'random_spawn.sql','random_spawn'),key=lambda r:int(r[0])):yield '\t'.join([*r,' '.join(places.get(r[0],[]))])
def festival(java):
    """side, part, level range, places: x,y,z,heading[,npc]"""
    text=re.sub(r'/\*.*?\*/|//[^\n]*','',java.read_text(encoding='utf-8'),flags=re.S)
    for side,part,body in re.findall(r'FESTIVAL_(DAWN|DUSK)_(PLAYER|WITCH|PRIMARY|SECONDARY|CHEST)_SPAWNS =\s*(\{.*?\n\t\});',text,re.S):
        if part in ('PLAYER','WITCH'):groups=re.findall(r'\{([^{}]*)\}',body)
        else:groups=[';'.join(re.findall(r'\{([^{}]*)\}',g)) for g in re.findall(r'\{\s*((?:\{[^{}]*\}\s*,?\s*)+)\}',body)]
        assert len(groups)==5,(side,part,len(groups))
        for level,g in enumerate(groups):yield '\t'.join([side,part,str(level),' '.join(re.sub(r'\s','',p) for p in g.split(';'))])
def generate(data):
    out=Path('Data');home=data.parent.parent.parent
    shutil.copyfile(data/'DimensionalRift.xml',out/'DimensionalRift.xml')
    (out/'rift_rooms.tsv').write_text('\n'.join('\t'.join(r) for r in rows(home/'dist/db_installer/sql/game/dimensional_rift.sql','dimensional_rift'))+'\n',encoding='utf-8',newline='\n')
    (out/'autospawns.tsv').write_text('\n'.join(spawns(home/'dist/db_installer/sql/game'))+'\n',encoding='utf-8',newline='\n')
    (out/'festival.tsv').write_text('\n'.join(festival(home/'java/org/l2jmobius/gameserver/mechanics/sevensigns/SevenSignsFestival.java'))+'\n',encoding='utf-8',newline='\n')
