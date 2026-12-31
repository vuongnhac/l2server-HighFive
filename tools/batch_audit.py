"""Capture converter exclusions and actual compiler blockers without changing coverage."""
import re,sys,csv,collections
from pathlib import Path
def audit(data,files,convert,output_name,diagnostics):
    status={p:s for s,p in (l.split() for l in Path('docs/coverage.txt').read_text().splitlines())}
    failures=collections.defaultdict(dict)
    for log in diagnostics:
        for name,line,code,msg in re.findall(r'/Scripts/(\w+)\.cs\((\d+),\d+\): error (CS\d+): (.*?) \[',log):
            failures[name][code+' '+msg.split(' and no accessible')[0]]=line
    rows=[]
    for f in files:
        key=f.relative_to(data).as_posix()
        if status[key]=='compiled':continue
        src=f.read_text()
        if status[key]=='partial':category='partial'
        elif f.stem=='package-info':category='package metadata'
        elif output_name(f) in failures:category='compiler'
        else:
            lines=[]
            def trace(frame,event,arg):
                if event=='return' and frame.f_code==convert.__code__:lines.append(frame.f_lineno)
                return trace
            sys.settrace(trace)
            try:convert(f)
            finally:sys.settrace(None)
            rule=Path(__file__).with_name('convert.py').read_text().splitlines()[lines[-1]-1]
            category=next((v for k,v in [('add(FirstTalk','event registration'),('public class','base class'),('@Override','callback'),('while','unsupported construct')] if k in rule),'manual review')
        errors=failures[output_name(f)]
        detail=' | '.join(f'{line}: {msg}' for msg,line in errors.items())
        methods=', '.join(re.findall(r'@Override\s+public\s+\w+\s+(\w+)\(',src))
        rows.append([key,category,len(src.splitlines()),methods,detail])
    with open('docs/conversion-blockers.tsv','w') as out:
        writer=csv.writer(out,delimiter='\t')
        writer.writerow(['Java','Stage','Lines','Callbacks','C# line and diagnostics'])
        writer.writerows(rows)
    print(collections.Counter(r[1] for r in rows))
