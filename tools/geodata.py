"""Makes Data/geodata/XX_YY.l2j from the maps of the client (read only).

    python -X utf8 tools/geodata.py <client> <L2J_Mobius_CT_2.6_HighFive/java> <bin folder of a JDK 25> [region ...]

Runs the MapExtractor of the Java project. That tool finds rooms only where one can walk in from outside or where the map has a
player start, a sound or a zone; some shops have none of these and would get no floor but their roof. A copy of its WorldBuilder,
made in a temporary folder, starts from every known place of an NPC or monster as well (Data/spawns and Data/ground.tsv).
The server itself needs no Java. All regions together take 15 to 20 minutes.
"""
import concurrent.futures as pool, os, pathlib, re, subprocess, sys, tempfile

def seeds(data):
    found=set()
    for f in (data/'spawns').rglob('*.xml'):
        for m in re.finditer(r'<npc ([^>]*)',f.read_text(encoding='utf-8')):
            a=dict(re.findall(r'(\w+)="([^"]*)"',m[1]))
            if 'x' in a and 'z' in a:found.add((int(a['x']),int(a['y']),int(a['z'])+30))
    for line in open(data/'ground.tsv',encoding='utf-8'):
        kind,where,what=line.rstrip('\n').split('\t')
        if kind=='area':
            for p in what.split(' '):x,y,z=map(int,p.split(','));found.add((x,y,z+34))
        else:x,y,_=map(int,where.split(','));found.add((x,y,int(what)+34))
    return sorted(found)

def main():
    client,java,jdk=map(pathlib.Path,sys.argv[1:4]);data=pathlib.Path(__file__).resolve().parent.parent/'Data'
    out=data/'geodata';out.mkdir(exist_ok=True)
    maps=sys.argv[4:] or sorted(f.stem for f in (client/'maps').glob('[12][0-9]_[12][0-9].unr'))
    with tempfile.TemporaryDirectory() as tmp:
        tmp=pathlib.Path(tmp);(tmp/'seeds.txt').write_text('\n'.join('%d %d %d'%p for p in seeds(data)))
        source=(java/'org/l2jmobius/tools/map/WorldBuilder.java').read_text(encoding='utf-8')
        at=source.index('\n',source.index('\t\t_seedActors = readSeedActors('))
        more='''
		for (String line : java.nio.file.Files.readAllLines(Path.of(System.getenv("HF_SEEDS"))))
		{
			final String[] n = line.split(" ");
			_seedActors.add(new float[]{ Float.parseFloat(n[0]), Float.parseFloat(n[1]), Float.parseFloat(n[2]) });
		}'''
        (tmp/'WorldBuilder.java').write_text(source[:at]+more+source[at:],encoding='utf-8')
        (tmp/'bin').mkdir();libs=java.parent/'dist'/'libs'/'*'
        subprocess.run([jdk/'javac','-nowarn','-encoding','UTF-8','-cp',libs,'-sourcepath',java,'-d',tmp/'bin',tmp/'WorldBuilder.java',java/'org/l2jmobius/tools/MapExtractor.java'],check=True)
        def build(name):
            r=subprocess.run([jdk/'java','-Xmx6g','-Djava.awt.headless=true','-XX:ActiveProcessorCount=5','-cp',tmp/'bin','org.l2jmobius.tools.MapExtractor',client,name,'--build',out/(name+'.l2j')],
                env={**os.environ,'HF_SEEDS':str(tmp/'seeds.txt')},stdin=subprocess.DEVNULL,capture_output=True,text=True)
            print(name,'done' if r.returncode==0 else 'FAILED '+r.stderr[-300:],flush=True)
        with pool.ThreadPoolExecutor(3) as work:list(work.map(build,maps))

main()
