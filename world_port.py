"""Data and registration for the 71 scripts that share one world (Ports/ + World/)."""
from pathlib import Path
import shutil
import xml.etree.ElementTree as ET
ROOTS=('areas','bosses','others')
SCRIPTS='''
areas/AntharasLair/Knoriks
areas/BeastFarm/BeastFarm
areas/DenOfEvil/DenOfEvil
areas/DragonValley/DragonValleyParades
areas/FantasyIsle/HandysBlockCheckerEvent
areas/FantasyIsle/Parade
areas/FantasyIsle/TalentShow
areas/FieldOfSilenceAndWhispers/MucrokianWar
areas/Giran/Alexandria/Alexandria
areas/Gracia/AI/EnergySeeds
areas/Gracia/AI/SeedOfAnnihilation/SeedOfAnnihilation
areas/Gracia/instances/HallOfErosionAttack/HallOfErosionAttack
areas/Gracia/instances/HallOfErosionDefence/HallOfErosionDefence
areas/Gracia/instances/HallOfSufferingAttack/HallOfSufferingAttack
areas/Gracia/instances/HallOfSufferingDefence/HallOfSufferingDefence
areas/Gracia/instances/HeartInfinityAttack/HeartInfinityAttack
areas/Gracia/instances/HeartInfinityDefence/HeartInfinityDefence
areas/Gracia/instances/SeedOfDestruction/SeedOfDestruction
areas/Hellbound/AI/Zones/AnomicFoundry/AnomicFoundry
areas/Hellbound/AI/Zones/TowerOfNaia/TowerOfNaia
areas/Hellbound/AI/Zones/TullyWorkshop/TullyWorkshop
areas/Hellbound/Instances/UrbanArea/UrbanArea
areas/ImperialTomb/FourSepulchers/FourSepulchers
areas/ImperialTomb/ImperialTombRooms
areas/IsleOfPrayer/DarkWaterDragon
areas/MonasteryOfSilence/MonasteryOfSilence
areas/PaganTemple/AndreasVanHalter
areas/PaganTemple/PaganChapels
areas/PlainsOfLizardman/PlainsOfLizardman
areas/PrimevalIsle/PrimevalIsle
areas/Rune/RuneCastle/Venom/Venom
areas/SelMahumTrainingGrounds/SelMahumDrill
areas/SelMahumTrainingGrounds/SelMahumSquad
areas/SilentValley/SilentValley
areas/StakatoNest/StakatoNest
bosses/Antharas/Antharas
bosses/Baium/Baium
bosses/Beleth/Beleth
bosses/DrChaos/DrChaos
bosses/Frintezza/LastImperialTomb
bosses/Frintezza/ScarletVanHalisha
bosses/Sailren/Sailren
bosses/SeerUgoros/SeerUgoros
bosses/Valakas/Valakas
others/AerialCleft/AerialCleft
others/AltarsOfSacrifice
others/AvantGarde/AvantGarde
others/CastleAmbassador/CastleAmbassador
others/CastleChamberlain/CastleChamberlain
others/CastleCourtMagician/CastleCourtMagician
others/ClassMaster/ClassMaster
others/EquipmentSetPack/EquipmentSetPack
others/FortressSiegeManager/FortressSiegeManager
others/HealerTrainer/HealerTrainer
others/ManorManager/ManorManager
others/MercenaryCaptain/MercenaryCaptain
others/Minigame/Minigame
others/NevitsHerald/NevitsHerald
others/NewbieGuide/NewbieGuide
others/PriestOfBlessing/PriestOfBlessing
others/PrisonGuards
others/Selina/Selina
others/SiegeGuards
others/SubclassCertification/SubclassCertification
others/TerritoryManagers/TerritoryManagers
others/TurekOrcs
others/ValakasTeleporters/ValakasTeleporters
others/VarkaKetra
others/VillageMaster/FirstClassTransferTalk/FirstClassTransferTalk
others/VillageMaster/GuildMaster/GuildMaster
others/WyvernManager/WyvernManager
'''.split()
MASK={}
BODY=dict(underwear=1,rear=2,lear=4,neck=8,rfinger=16,lfinger=32,head=64,rhand=128,lhand=256,gloves=512,chest=1024,legs=2048,feet=4096,back=8192,lrhand=16384,onepiece=32768,
          hair=65536,alldress=131072,hair2=262144,hairall=524288,rbracelet=1048576,lbracelet=2097152,deco1=4194304,waist=268435456)
BODY.update({'rear;lear':6,'rfinger;lfinger':48,'wolf':-100,'hatchling':-101,'strider':-102,'babypet':-103,'greatwolf':-104})
# Session scripts that talk about shared instances and therefore live in the shared world too.
COMPANIONS='''
areas/Gracia/AI/NPC/DestroyedTumors/DestroyedTumors
areas/Gracia/vehicles/AirShipGludioGracia/AirShipGludioGracia
areas/Gracia/vehicles/KeucereusNorthController/KeucereusNorthController
areas/Gracia/vehicles/KeucereusSouthController/KeucereusSouthController
areas/Gracia/vehicles/SoDController/SoDController
areas/Gracia/vehicles/SoIController/SoIController
'''.split()
def mirror(source,target,pattern='*'):
    """Copies changed files only and drops ones the source no longer has."""
    keep=set()
    for f in source.rglob(pattern):
        if not f.is_file():continue
        to=target/f.relative_to(source);keep.add(to);to.parent.mkdir(parents=True,exist_ok=True)
        if not to.exists() or to.stat().st_size!=f.stat().st_size or to.read_bytes()!=f.read_bytes():shutil.copyfile(f,to)
    for old in target.rglob('*'):
        if old.is_file() and old not in keep:old.unlink()
def items(data):
    rows=[]
    for f in sorted((data/'stats/items').glob('*.xml')):
        for e in ET.parse(f).getroot().findall('item'):
            v={s.get('name'):s.get('val') for s in e.findall('set')}
            kind=e.get('type');part=BODY.get(v.get('bodypart',''),0);item=int(e.get('id'))
            if v.get('is_questitem')=='true':group=3
            elif item in (57,5575):group=4
            elif kind=='Weapon':group=0
            elif kind=='Armor':group=2 if part&(6|8|48) and part>0 or part in(65536,262144,524288,1048576,2097152,4194304) else 1
            else:group=5
            rows.append('\t'.join(map(str,(item,e.get('name'),kind,v.get('price','0'),v.get('weight','0'),int(v.get('is_stackable')=='true'),part,group,
                v.get('handler',''),';'.join(k.get('id')+'-'+k.get('level') for k in e.iter('skill')),v.get('etcitem_type',''),v.get('weapon_type',v.get('armor_type','')),v.get('crystal_type','NONE'),int(v.get('ex_immediate_effect')=='true'),v.get('default_action','NONE'),int(v.get('immediate_effect')=='true')))))
    return rows
def table(path):
    import re
    text=re.sub(r'--.*','',path.read_text(encoding='utf-8'))
    for row in re.findall(r"\(([^()]*)\)[,;]",text[re.search(r'(INSERT|REPLACE)',text).start():]):
        yield [c.strip().strip("'") for c in row.split(',')]
def residences(data):
    sql=data.parent.parent/'db_installer/sql/game'
    def save(name,rows):Path('Data',name).write_text('\n'.join('\t'.join(map(str,r)) for r in rows)+'\n',encoding='utf-8',newline='\n')
    # residence, npc, x, y, z, heading, respawn seconds
    save('siege_guards.tsv',[[r[0],*r[2:8]] for f in ('castle','fort') for r in table(sql/f'{f}_siege_guards.sql') if r[0].isdigit() and r[8]=='0'])
    save('fort_spawns.tsv',[[r[0],*r[2:9]] for r in table(sql/'fort_spawnlist.sql') if r[0].isdigit()])
    forts=[r for r in table(sql/'fort.sql') if r[0].isdigit()]
    ini=(data.parent/'config/FortSiege.ini').read_text(encoding='utf-8').splitlines()
    save('forts.tsv',[[r[0],r[1],r[5]] for r in forts])
    rows=[]
    for r in forts:
        for line in ini:
            key,_,value=line.partition('=');key=key.strip()
            for kind in ('Commander','Flag'):
                if key.replace(' ','').startswith(r[1].replace(' ','')+kind):rows.append([r[0],kind,*value.strip().split(',')])
    save('fort_siege.tsv',rows)
    castles={n.lower():i+1 for i,n in enumerate('Gludio Dion Giran Oren Aden Innadril Goddard Rune Schuttgart'.split())};rows=[]
    for line in (data.parent/'config/Siege.ini').read_text(encoding='utf-8').splitlines():
        key,_,value=line.partition('=')
        for name,i in castles.items():
            if key.strip().lower().startswith(name) and 'Tower' in key:rows.append([i,'Flame' if 'Flame' in key else 'Control',*value.strip().split(',')])
    save('siege_towers.tsv',rows)
    shutil.copyfile(data.parent/'config/SiegeSchedule.xml',Path('Data/SiegeSchedule.xml'))
    save('territory.tsv',[[r[0],*r[2:7]] for r in table(sql/'territory_spawnlist.sql') if r[0].isdigit() and r[7]=='0'])
    save('halls.tsv',[[*r[:2],*((r[7],r[5]) if f=='clanhall' else ('',''))] for f in('clanhall','siegable_clanhall') for r in table(sql/f'{f}.sql') if r[0].isdigit()])
    save('grandbosses.tsv',[r[:8] if len(r)<9 else r[:5]+r[6:8] for r in table(sql/'grandboss_data.sql') if r[0].isdigit()])
def generate(data):
    residences(data)
    out=Path('Data')
    for name,where in (('skills','stats/skills'),('instances','instances'),('routes','routes'),('zones','zones'),('multisell','multisell'),('buylists','buylists'),
                       ('teleporters','teleporters'),('skillTrees','stats/players/skillTrees'),('mapregion','mapregion'),('pets','stats/pets'),('cubics','stats/cubics')):
        mirror(data/where,out/name,'*.xml')
    mirror(data/'html',out/'world/html')
    for name in ('Seeds.xml','InstanceNames.xml','SkillLearn.xml','PetSkillData.xml','BoatData.xml','EnchantSkillGroups.xml','ItemAuctions.xml','PrimeShop.xml','CursedWeapons.xml','stats/players/classList.xml'):shutil.copyfile(data/name,out/Path(name).name)
    (out/'world/config').mkdir(parents=True,exist_ok=True)
    shutil.copyfile(data/'stats/pets/16067_Deinonychus.xml',out/'16067_Deinonychus.xml')
    for name in ('ClassMaster.xml','AccessLevels.xml','AdminCommands.xml'):shutil.copyfile(data.parent/'config'/name,out/'world/config'/name)
    (out/'items.tsv').write_text('\n'.join(items(data))+'\n',encoding='utf-8',newline='\n')
    scripts=out/'world/scripts';kept=set();names=[]
    for stem in SCRIPTS+COMPANIONS:
        source=data/'scripts/ai'/(stem+'.java')
        if not source.exists():raise SystemExit('Missing Java source '+str(source))
        names.append(f"{Path(stem).name}\tai/{Path(stem).parent.as_posix()}")
        for f in source.parent.iterdir():
            if f.suffix in('.htm','.html','.xml'):
                to=scripts/'ai'/Path(stem).parent/f.name;kept.add(to);to.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(f,to)
        yield source.relative_to(data).as_posix()
    if scripts.exists():
        for old in scripts.rglob('*'):
            if old.is_file() and old not in kept:old.unlink()
    (out/'world/scripts.tsv').write_text('\n'.join(names)+'\n',encoding='utf-8',newline='\n')
