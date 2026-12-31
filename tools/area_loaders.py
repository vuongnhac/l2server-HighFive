import re
from pathlib import Path

def extract(data):
    for area in ('Hellbound','Gracia'):
        src=data/f'scripts/ai/areas/{area}/{area}Loader.java'
        names=re.findall(r'^\s*(\w+)\.class\s*,?\s*$',src.read_text(),re.M)
        if not names or len(names)!=len(set(names)):raise ValueError(str(src))
        Path(f'Data/{area}Loader.txt').write_text('\n'.join(names)+'\n')
        yield src.relative_to(data).as_posix()
