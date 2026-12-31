"""Icons of items and skills for the pages that show them. Run: python -X utf8 tools/icons.py <java data folder>"""
import sys,xml.etree.ElementTree as ET
from pathlib import Path
def rows(data):
    for f in sorted((data/'stats'/'items').rglob('*.xml')):
        for e in ET.parse(f).getroot().iter('item'):
            icon=next((s.get('val') for s in e.findall('set') if s.get('name')=='icon'),None)
            if icon:yield 'item',int(e.get('id')),icon
    for f in sorted((data/'stats'/'skills').rglob('*.xml')):
        for e in ET.parse(f).getroot().iter('skill'):
            icon=next((i.text.strip() for i in e.findall('icon') if i.text and i.text.strip()),None)
            if icon is None:
                levels=e.find('icon')
                icon=next((v.text.strip() for v in levels if v.text),None) if levels is not None else None
            if icon and icon!='icon.skill0000':yield 'skill',int(e.get('id')),icon
known={(k,i):n for k,i,n in rows(Path(sys.argv[1]))}
target=Path(__file__).resolve().parents[1]/'Data'/'icons.tsv'
target.write_text(''.join(f'{k}\t{i}\t{n}\n' for (k,i),n in sorted(known.items())),encoding='utf-8',newline='\n')
print(len(known),'icons')
