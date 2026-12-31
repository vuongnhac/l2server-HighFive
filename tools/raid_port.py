from pathlib import Path
import shutil
import xml.etree.ElementTree as ET

def generate(data):
    shutil.copy(data/"stats/npcs/custom/core_teleporter.xml","Data/npcs/core_teleporter.xml")
    for stem in ("EtisVanEtina","EtisVanEtinaPhantom"):
        yield f"scripts/ai/areas/MonasteryOfSilence/{stem}.java"
    secret=data/"scripts/ai/areas/Gracia/instances/SecretArea"
    folder=Path("Data/dialog/SecretArea")
    folder.mkdir(parents=True,exist_ok=True)
    for html in secret.glob("*.html"):shutil.copy(html,folder/html.name)
    yield (secret/"SecretArea.java").relative_to(data).as_posix()
    root=ET.parse(data/'zones/custom_boss.xml')
    lines=['namespace HighFiveQuests;','internal static class RaidRooms','{']
    for i in (12012,12013):
        zone=root.find(f'.//zone[@id="{i}"]')
        nodes=','.join('new(%s,%s,0)'%(node.get('X'),node.get('Y')) for node in zone.findall('node'))
        lines.append('    internal static readonly ZoneMap.Polygon Room%d=new(%d,%s,%s,[%s]);'%(i,i,zone.get('minZ'),zone.get('maxZ'),nodes))
    Path('Quests/RaidRooms.g.cs').write_text('\n'.join(lines+['}','']))
    for name in ('Core','Orfen','QueenAnt'):
        src=data/'scripts/ai/bosses'/name/(name+'.java')
        folder=Path('Data/dialog')/name
        folder.mkdir(parents=True,exist_ok=True)
        for html in src.parent.glob('*.htm*'):shutil.copy(html,folder/html.name)
        yield src.relative_to(data).as_posix()
    for name,template in (("DemonPrince",142),("Ranku",143)):
        shutil.copy(data/f"instances/{name}.xml",f"Data/Dungeon{template}.xml")
        stem=name+"Floor"
        folder=Path("Data/dialog")/stem
        folder.mkdir(parents=True,exist_ok=True)
        src=data/"scripts/ai/areas/Hellbound/Instances"/stem
        for html in src.glob("*.htm"):shutil.copy(html,folder/html.name)
        yield (src/(stem+".java")).relative_to(data).as_posix()
