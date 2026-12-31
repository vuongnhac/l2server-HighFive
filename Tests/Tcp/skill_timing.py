"""Skill use over a real TCP connection: order and timing of MagicSkillUse (72), SetupGauge (107) and MagicSkillLaunched (84).
Requires pycryptodome and a Release build. Works in a temporary folder; the server's skill log goes to the file named on
the command line, if any. With --measure it only prints what it saw."""
import json,math,os,select,struct,sys,tempfile,time
from pathlib import Path
from integration import host,game,login,send,recv,ints,text,word

LEAD=400        # Java launches a skill 400 ms before the cast bar is full
SLACK=150       # what the server's beat and the machine may add
measure='--measure' in sys.argv

def talk(s,seconds,seen,npcs):
    """Collects (time, body) for a while and remembers the monsters shown."""
    end=time.monotonic()+seconds
    while (left:=end-time.monotonic())>0:
        if not select.select([s],[],[],left)[0]:break
        body=recv(s);seen.append((time.monotonic(),body))
        if body[0]==12:
            _,oid,kind,hostile,x,y,z=struct.unpack_from('<B6i',body)
            npcs[oid]=(hostile,x,y,z)
        elif body[0] in (0,8):npcs.pop(word(body,1),None)

def enter(s,slot):
    send(s,b'\x12'+ints(slot)+bytes(14));recv(s,115);recv(s,11);send(s,b'\x11'+bytes(104))
    info=recv(s,50);seen=[];npcs={};talk(s,2,seen,npcs)
    return word(info,17),struct.unpack_from('<iii',info,1),npcs

def walk(s,at,to,npcs):
    while math.dist(at[:2],to[:2])>1:
        far=math.dist(at[:2],to[:2]);k=min(1,2000/far)
        step=tuple(round(a+(b-a)*k) for a,b in zip(at,to))
        send(s,b'\x0f'+struct.pack('<7i',*step,*at,1));talk(s,.4,[],npcs);at=step
    return at

def prey(s,at,npcs,reach):
    """Walks up to the nearest monster and picks it."""
    oid,(_,x,y,z)=min(((k,v) for k,v in npcs.items() if v[0]),key=lambda p:math.dist(p[1][1:3],at[:2]))
    at=walk(s,at,(x+reach,y,z),npcs);send(s,b'\x1f'+struct.pack('<4iB',oid,*at,0));talk(s,.5,[],npcs)
    return oid,at

def cast(s,skill,seconds,npcs):
    seen=[];begin=time.monotonic();send(s,b'\x39'+struct.pack('<iiB',skill,0,0));talk(s,seconds,seen,npcs)
    return [(round((t-begin)*1000),b) for t,b in seen]

NAMES={72:'MagicSkillUse',84:'MagicSkillLaunched',107:'SetupGauge',73:'MagicSkillCanceled',31:'ActionFailed',24:'StatusUpdate',98:'SystemMessage',0:'Die',8:'DeleteObject',51:'Attack',50:'UserInfo',17:'ItemList',133:'AbnormalStatus',71:'StopMove'}
def report(name,skill,me,out):
    line=' '.join(f"{t}:{NAMES.get(b[0],b[0])}"+(f"(hit={word(b,17)})" if b[0]==72 else '') for t,b in out if b[0] not in (12,47,37,38,254))
    print(f"{name:<34} {line}")
    if measure:return
    use=[(t,b) for t,b in out if b[0]==72 and word(b,1)==me and word(b,9)==skill]
    launch=[(t,b) for t,b in out if b[0]==84 and word(b,1)==me and word(b,5)==skill]
    gauge=[b for t,b in out if b[0]==107 and word(b,1)==me]
    assert len(use)==1 and len(launch)==1 and len(gauge)==1,(name,len(use),len(launch),len(gauge))
    hit=word(use[0][1],17);wait=launch[0][0]-use[0][0]
    assert word(gauge[0],9)==word(gauge[0],13)==hit and word(gauge[0],5)==0,name
    assert hit-LEAD-SLACK/3<=wait<=hit-LEAD+SLACK,(name,'launched after',wait,'of',hit)
    assert not any(b[0] in (0,8) and word(b,1)==word(use[0][1],5) for t,b in out if t<launch[0][0]),(name,'target gone before the launch')

RHAND=5
def items(node):
    """Every item stack written anywhere in a saved character."""
    for v in node.values() if isinstance(node,dict) else node if isinstance(node,list) else ():
        if isinstance(v,dict) and 'Oid' in v:yield v
        yield from items(v)

def main(folder):
    accounts=Path(folder)/'accounts.json'
    with host(folder) as ports, game(ports[1],273) as s:
        send(s,login(ports));recv(s,9);send(s,b'\x13');choices=recv(s,13)
        wanted={0:0,10:1};made={}
        for i in range(11):
            race,job=struct.unpack_from('<II',choices,5+80*i)
            if job in wanted:
                send(s,b'\x0c'+text('Hero'+str(wanted[job]))+ints(race,0,job)+bytes(36));recv(s,15);recv(s,9)
        send(s,b'\0');recv(s,132)
    # Skills a trainer would have taught; the account file is this test's own.
    data=json.loads(accounts.read_text('utf-8'))
    for hero in data['tester']['Heroes']:
        hero['Progress'].update({'Learned':{'100':1,'78':1} if hero['Job']==0 else {'1068':1,'1184':1},'PowerStrike':hero['Job']==0,'Xp':1000000})
        # A stunning blow needs a blunt weapon: a club (4) takes the place of what the fighter starts with.
        if hero['Job']==0:
            for i in items(hero['Progress']):
                if i.get('Slot')==RHAND:i['Id']=4
    accounts.write_text(json.dumps(data),'utf-8')
    with host(folder) as ports, game(ports[1],273) as s:
        send(s,login(ports));recv(s,9)
        me,at,npcs=enter(s,0)
        oid,at=prey(s,at,npcs,20)
        report('Power Strike (own flow)',3,me,cast(s,3,3.5,npcs))
        if oid not in npcs:oid,at=prey(s,at,npcs,20)
        else:prey(s,at,{oid:npcs[oid]},20)
        report('Stun Attack (shared flow)',100,me,cast(s,100,3.5,npcs))
        report('War Cry, self (shared flow)',78,me,cast(s,78,3.5,npcs))
        send(s,b'\x57')
        while recv(s)[0]!=9:pass
        me,at,npcs=enter(s,1)
        report('Self Heal (own flow)',1216,me,cast(s,1216,6.5,npcs))
        send(s,b'\x1f'+struct.pack('<4iB',me,*at,0));picked=[];talk(s,.5,picked,npcs)
        print('picking oneself is answered with',[NAMES.get(b[0],b[0]) for _,b in picked if b[0] in (31,35,185)])
        report('Might on oneself (shared flow)',1068,me,cast(s,1068,5.5,npcs))
        oid,at=prey(s,at,npcs,250)
        report('Ice Bolt (shared flow)',1184,me,cast(s,1184,5.5,npcs))
        if oid not in npcs:oid,at=prey(s,at,npcs,250)
        report('Wind Strike (own flow)',1177,me,cast(s,1177,5.5,npcs))
        send(s,b'\0')
    print('MEASURED' if measure else 'PASS order and timing of skill packets over TCP')

if __name__=='__main__':
    logs=[a for a in sys.argv[1:] if not a.startswith('-')]
    if logs:os.environ['HF_SKILL_LOG']=str(Path(logs[0]).resolve())
    with tempfile.TemporaryDirectory() as folder:main(folder)
