"""Item, enchant, crafting and augmentation data for the inventory (Items.cs, ItemActions.cs)."""
from pathlib import Path
import shutil
import xml.etree.ElementTree as ET
from world_port import mirror
FLAGS='''crystal_count is_dropable is_tradable is_sellable is_depositable is_destroyable is_freightable enchant_enabled element_enabled
is_questitem is_premium is_oly_restricted duration time enchanted soulshots spiritshots reduced_soulshot mp_consume reduced_mp_consume reuse_delay
shared_reuse_group equip_reuse_delay recipe_id change_weaponId is_magic_weapon isForceEquip for_npc useSkillDisTime'''.split()
def details(data):
    """item, fields, stats, passive skills by occasion, wearing or use conditions, contents of a pack"""
    for f in sorted((data/'stats/items').glob('*.xml')):
        for e in ET.parse(f).getroot().findall('item'):
            v={s.get('name'):s.get('val') for s in e.findall('set')}
            fields=[f'{k}={v[k]}' for k in FLAGS if k in v]
            stats=[f"{s.get('type')}={s.text.strip()}" for s in e.findall('stats/stat')]
            skills=[f"{s.get('type') or 'NORMAL'}:{s.get('id')}-{s.get('level')}:{s.get('type_chance') or 100}" for s in e.findall('skills/skill')]
            conditions=''.join(' '.join(ET.tostring(strip(c),encoding='unicode').split()) for c in e.findall('conditions'))
            pack=[f"{i.get('id')},{i.get('min')},{i.get('max')},{i.get('chance')}" for i in e.findall('capsuled_items/item')]
            row=[';'.join(fields),';'.join(stats),';'.join(skills),conditions,';'.join(pack)]
            if any(row):yield '\t'.join([e.get('id'),*row])
def strip(node):
    for n in node.iter():n.text=n.tail=None
    return node
def generate(data):
    out=Path('Data')
    (out/'item_details.tsv').write_text('\n'.join(details(data))+'\n',encoding='utf-8',newline='\n')
    mirror(data/'stats/armorsets',out/'armorsets','*.xml')
    mirror(data/'stats/transformations',out/'transformations','*.xml')
    mirror(data/'stats/augmentation',out/'augmentation','*.xml')
    mirror(data/'stats/fishing',out/'fishing','*.xml')
    for name in ('EnchantItemData.xml','EnchantItemGroups.xml','EnchantItemOptions.xml','ElementalAttributeData.xml','Recipes.xml','stats/statBonus.xml',
                 'stats/enchantHPBonus.xml','StaticObjects.xml'):
        shutil.copyfile(data/name,out/Path(name).name)
