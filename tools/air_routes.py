from pathlib import Path
import re,shutil
def generate(data):
    base=data/'scripts/ai/areas/Gracia/vehicles'
    shutil.copyfile(data/'AirShipData.xml','Data/AirShipData.xml')
    ids={'LAND_KSERTH_A':1000,'LAND_KSERTH_B':1001,'LAND_UNDEAD_A':1002,'LAND_DISTRUCTION_A':1003}
    for src in sorted(base.glob('*Controller/*.java')):
        text=re.sub(r'//[^\n]*','',src.read_text())
        def val(k):return re.search(r'\b'+k+r'\s*=\s*(.*?);',text,re.S)[1]
        def points(s):
            pts=re.findall(r'new VehiclePathPoint\((.*?)\)',s)
            assert pts
            return '['+','.join('new('+p+')' for p in pts)+']'
        paths=re.findall(r'\{([^{}]+)\}',val('TELEPORTS'))
        costs=re.findall(r'\d+',val('FUEL'))
        assert len(paths)==len(costs)
        routes=','.join('new('+cost+','+points(path)+')' for path,cost in zip(paths,costs))
        spawn=','.join(val('_shipSpawn'+a) for a in 'XYZ')
        out=f'''namespace HighFiveQuests;
internal sealed class {src.stem} : AirShipController
{{
    public {src.stem}():base(new Dock({val("CONTROLLER_ID")},{val("DOCK_ZONE")},{val("LOCATION")},
        new({spawn}),{val("_oustLoc")},{ids[val("_movie").split(".")[1]]},
        {points(val("ARRIVAL"))},
        {points(val("DEPART"))},
        [{routes}])){{}}
}}
'''
        Path('Ports',src.stem+'.cs').write_text(out)
    files=list(base.rglob('*.java'))
    for f in files:
        for page in f.parent.glob('*.htm*'):
            folder=Path('Data/dialog',f.stem)
            folder.mkdir(exist_ok=True)
            shutil.copy(page,folder/page.name)
    return {f.relative_to(data).as_posix() for f in files}
