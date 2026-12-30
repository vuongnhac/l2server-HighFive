"""Generate each mounted troop's encounter parameters directly from its Java definition."""
import re
def translate(src):
    text=src.read_text()
    fields=dict(re.findall(r'private static final int (\w+) = (\w+);',text))
    def number(key):
        while not key.isnumeric():key=fields[key]
        return int(key)
    def hall(i):
        data=re.search(r'HALL_ZONE_%d_COORDINATES\s*=\s*\{(.*?)\};'%i,text,re.S)[1]
        corners=re.findall(r'\{(-?\d+),\s*(-?\d+),\s*(-?\d+),\s*(-?\d+)\}',data)
        groups=re.findall(r'HALL_%d_SPAWNS.put\((\w+), (\d+)\)'%i,text)
        assert len(corners)>=3 and groups
        return 'new Hall(['+','.join(f'({x},{y})' for x,y,z,h in corners)+'],['+','.join(f'({number(k)},{n})' for k,n in groups)+'])'
    difficulty=re.search(r'qs.set\("difficulty", (\d+)\)',text)[1]
    return f"""namespace HighFiveQuests;
internal sealed class {src.stem} : MountedTroop
{{
    public {src.stem}():base({number('TEMPLATE_ID')},{difficulty},{number('DOORMAN')},
        {hall(1)},
        {hall(2)}){{}}
}}
"""
