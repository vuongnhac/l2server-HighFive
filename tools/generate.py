from pathlib import Path
import re,sys,json
root=Path(sys.argv[1])/'java/org/l2jmobius/gameserver/network'
def read(name): return (root/(name+'.java')).read_text()
with open('Network/Protocol.g.cs','w') as out:
 def emit(s): print(s,file=out)
 for name in ['SystemMessageId','NpcStringId']:
  source=read(name)
  rows=re.findall(r'@ClientString\(id = (\d+), message = "(.*)"\)\s+public static \w+ (\w+);',source)
  print(name,len(rows),source.count('@ClientString('))
  emit('public enum '+name+' {')
  for i,m,k in rows:emit(f'    {k} = {i},')
  emit('}')
  Path('Data/messages',name+'.json').write_text(json.dumps({i:m.replace(r'\"','"') for i,m,k in rows},ensure_ascii=False,indent=1))
 for name in ['ClientPackets','ExClientPackets','ServerPackets']:
  emit('public enum '+name+' {')
  rules=[]
  for k,i,tail in re.findall(r'^\s*(\w+)\((0x\w+)(.*?)\)[,;]',read(name),re.M):
   ext=re.match(', (0x\\w+)',tail)
   code=int(i,16)+(int(ext[1],16)<<8 if ext else 0)
   emit(f'    {k} = {code},')
   states=re.findall(r'ConnectionState\.(\w+)',tail)
   if states and 'null' not in tail:
    check='true' if 'values' in states else 'state is '+' or '.join('State.'+s for s in states)
    rules.append(f'        {name}.{k} => {check},')
  emit('}')
  print(name,len(rules))
  if rules:
   emit(f'public static class {name}Rules {{\n    public static bool Allows(this {name} packet, State state) => packet switch {{')
   emit('\n'.join(rules))
   emit('        _ => false\n    };\n}')
 emit('public static class Packets {')
 n=0
 for p in sorted((root/'serverpackets').rglob('*.java')):
  src=re.sub(r'/\*.*?\*/|//[^\n]*','',p.read_text(),flags=re.S)
  match=re.search(r'void writeImpl\([^)]*\)\s*\{\s*ServerPackets\.(\w+).writeId\(this, buffer\);([^{}]*)\}',src)
  if not match:continue
  name,body=match.groups()
  args={};lines=[]
  for line in body.split(';'):
   if not line.strip():continue
   m=re.fullmatch(r'buffer.write(Byte|Short|Int|Long|Double|String)\((-?\d+|0x[\da-fA-F]+|_\w+)\)',line.strip())
   if not m:break
   t,v=m.groups()
   if v.startswith('_'):
    if not re.search(r'\b'+t.lower()+r'\s+'+v+r'\s*;',src,re.I):break
    args[v]=t.lower()
   if t=='String':lines.append(f'        w.Write(System.Text.Encoding.Unicode.GetBytes({v} + "\\0"));')
   else:lines.append(f'        w.Write(unchecked(({t.lower()}){v}));')
  else:
   emit('    public static byte[] '+p.stem+'('+', '.join(t+' '+v for v,t in args.items())+') {')
   emit(f'        using var stream = new MemoryStream();\n        using var w = new BinaryWriter(stream);\n        w.WriteId(ServerPackets.{name});')
   emit('\n'.join(lines))
   emit('        return stream.ToArray();\n    }')
   n+=1
 emit('}')
 print('serializers',n)
 emit('public static partial class Incoming {')
 emit('    static object DecodeBody(int code, BinaryReader r) => code switch {')
 records={}
 for table in ['ClientPackets','ExClientPackets']:
  for code,handler in re.findall(r'^\s*\w+\((0x\w+), (\w+)::new',read(table),re.M):
   files=list((root/'clientpackets').rglob(handler+'.java'))
   if len(files)!=1: continue
   src=re.sub(r'/\*.*?\*/|//[^\n]*','',files[0].read_text(),flags=re.S)
   body=re.search(r'void readImpl\(\)\s*\{([^{}]*)\}',src)
   if not body:continue
   fields=[];reads=[]
   for line in body[1].split(';'):
    if not line.strip(): continue
    m=re.fullmatch(r'(?:(\w+)\s*=\s*)?read(Int|Long|Byte|Short|UnsignedByte|String)\(\)',line.strip())
    if not m: break
    field,t=m.groups()
    typ,expr={'Int':('int','r.ReadInt32()'),'Long':('long','r.ReadInt64()'),'Byte':('sbyte','r.ReadSByte()'),'UnsignedByte':('byte','r.ReadByte()'),'Short':('short','r.ReadInt16()'),'String':('string','ReadText(r)')}[t]
    fields.append(typ+' '+(field or '_ignored'+str(len(fields))))
    reads.append(expr)
   else:
    index=int(code,16)+(65536 if table.startswith('Ex') else 0)
    emit(f'        {index} => new {handler}('+', '.join(reads)+'),')
    records[handler]=', '.join(fields)
 emit('        _ => throw new NotSupportedException($"Packet {code:X}")\n    };')
 for name,fields in records.items(): emit(f'    public sealed record {name}({fields});')
 emit('}')
 print('decoders',len(records))
