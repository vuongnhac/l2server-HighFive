from pathlib import Path
import xml.etree.ElementTree as ET
def extract(data):
    root=ET.parse(data/'scripts/ai/others/NpcBuffers/NpcBuffersData.xml').getroot()
    npcs={n.get('id') for n in root.findall('npc')}
    ids={s.get('id') for s in root.iter('skill')}|{'4361','4362','4364','4365','6169','6170','6171','2900','2901','2902','2903','4551','4552','4553','4554'}
    summon={}
    for path in sorted((data/'stats/skills').glob('*.xml')):
        for s in ET.parse(path).getroot().findall('skill'):
            if s.get('id') in ids:root.append(s)
            for e in s.findall('effects/effect[@name="SummonNpc"]'):
                if e.findtext('npcId') in npcs and e.findtext('despawnDelay'):
                    summon[s.get('id')]=(e.findtext('npcId'),e.findtext('despawnDelay'),s.findtext('reuseDelay','0'))
    for path in sorted((data/'stats/items').glob('*.xml')):
        for item in ET.parse(path).getroot().findall('item'):
            for s in item.findall('skills/skill'):
                if s.get('id') in summon and item.find('conditions') is None:
                    npc,duration,reuse=summon[s.get('id')]
                    ET.SubElement(root,'item',id=item.get('id'),npc=npc,duration=duration,reuse=reuse)
    ET.ElementTree(root).write('Data/buffers.xml',encoding='utf-8')
    zones=ET.Element('zones')
    for z in ET.parse(data/'zones/effect.xml').getroot().iter('zone'):
        if z.get('name','').startswith('22_16_stakato_'):zones.append(z)
    ET.ElementTree(zones).write('Data/nest-effects.xml')

if __name__=='__main__':
    import sys
    extract(Path(sys.argv[1]))
