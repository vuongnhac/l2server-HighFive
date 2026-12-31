from pathlib import Path
import xml.etree.ElementTree as ET
import shutil
def extract(data):
    shutil.copyfile(data/'zones/castle_teleport.xml','Data/castle_teleport.xml')
    shutil.copyfile(data/'KrateisCube.xml','Data/KrateisCube.xml')
    shutil.copyfile(data/'UndergroundColiseum.xml','Data/UndergroundColiseum.xml')
    table=ET.Element('regions')
    for f in sorted((data/'mapregion').glob('*.xml')):
        for region in ET.parse(f).iter('region'):
            for tile in region.findall('map'):
                tile.set('id',region.get('locId','0'))
                table.append(tile)
    ET.ElementTree(table).write('Data/regions.xml')
    offers=ET.Element('offers')
    for npc in [35102,35144,35186,35228,35276,35318,35365,35511,35557]:
        for page in range(1,7):
            path=data/'buylists'/f'0{npc}{page}.xml'
            if not path.exists():continue
            parser=ET.XMLParser(target=ET.TreeBuilder(insert_comments=True))
            root=ET.parse(path,parser).getroot()
            if str(npc) not in [n.text for n in root.findall('npcs/npc')]:continue
            nodes=list(root)
            for i,item in enumerate(nodes):
                if item.tag!='item':continue
                label=nodes[i+1].text.strip() if i+1<len(nodes) and nodes[i+1].tag==ET.Comment else item.get('id')
                price=item.get("price")
                if price is None:
                    key=item.get("id")
                    base=int(key)//100*100
                    price=ET.parse(data/"stats/items"/f"{base:05}-{base+99:05}.xml").find(f".//item[@id='{key}']/set[@name='price']").get("val")
                ET.SubElement(offers,'offer',npc=str(npc),page=str(page),id=item.get('id'),price=price,name=label)
    ET.ElementTree(offers).write('Data/mercenaries.xml',encoding='utf-8')
