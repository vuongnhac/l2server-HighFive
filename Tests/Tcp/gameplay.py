import time
"""Play through a quest using only client TCP packets and fresh account storage."""
from integration import *
import math,os
def journal_entries(packet):
    count=struct.unpack_from('<H',packet,1)[0]
    assert len(packet)==131+count*8
    entries=dict(struct.iter_unpack('<ii',packet[3:3+count*8]))
    assert len(entries)==count
    return entries
bag=None
def entries(b,at,n,step,skip):
    for i in range(n):
        o=at+i*step
        yield (struct.unpack_from('<H',b,o)[0] if skip else 0),word(b,o+skip),(word(b,o+skip+4),struct.unpack_from('<q',b,o+skip+12)[0])
def carry(b):
    """Keeps the bag the way the client does: one full list, then changes only."""
    global bag
    if b[0]==17:
        assert bag is None,'a second full list rearranges the window'
        bag={oid:i for _,oid,i in entries(b,5,struct.unpack_from('<H',b,3)[0],68,0)}
    if b[0]==33:
        for change,oid,item in entries(b,3,struct.unpack_from('<H',b,1)[0],70,2):
            assert (oid in bag)==(change!=1),(change,oid,item)
            if change==3:del bag[oid]
            else:bag[oid]=item
def until(op,check=lambda b:True):
    for _ in range(3000):
        b=recv(s);carry(b)
        if b[0]==12:npcs[word(b,1)]=(word(b,5)-1000000,*struct.unpack_from('<iii',b,13))
        if b[0]==8:npcs.pop(word(b,1),None)
        if b[0]==op and check(b):return b
    raise RuntimeError(op)
def move(dest):
    global pos
    while pos!=dest:
        step=tuple(a+max(-limit,min(limit,b-a)) for a,b,limit in zip(pos,dest,(1800,1800,350)))
        send(s,b'\x0f'+struct.pack('<7i',*step,*pos,1))
        until(47,lambda b:struct.unpack_from('<iii',b,5)==step)
        pos=step
    send(s,b'\x62');until(134)
def click(oid,op=31):send(s,bytes([op])+struct.pack('<IiiiB',oid,*pos,0))
def quest(npc,dest,first=False):
    move(dest)
    # Town NPCs of the shared world come into view a moment after arriving.
    if all(m[0]!=npc for m in npcs.values()):until(12,lambda b:word(b,5)-1000000==npc)
    oid=next(k for k,m in npcs.items() if m[0]==npc)
    click(oid);click(oid)
    page=until(25)[5:].decode('utf-16le')
    key='Script Q00001_LettersOfLove'
    # Those with a page of their own keep quests behind its Quest link.
    if key not in page:
        assert 'action="bypass Script"' in page or 'action="bypass -h Script"' in page,page[:300]
        send(s,b'\x23'+text('Script'));page=until(25)[5:].decode('utf-16le')
    assert key in page,page[:180]
    for event in (['',' 30048-03.html',' 30048-05.html',' 30048-06.htm'] if first else ['']):
        assert key+event in page
        send(s,b'\x23'+text(key+event))
        info=until(50);journal=until(134)
        page=until(25)[5:].decode('utf-16le')
    print('Quest 1  NPC',npc,'stage',journal_entries(journal).get(1,'complete'),flush=True)
    return info,journal
with tempfile.TemporaryDirectory() as folder,host(folder) as ports,game(ports[1],273) as s:
    npcs={}
    send(s,login(ports));recv(s,9)
    send(s,b'\x0c'+text('Hero0')+ints(0,0,0)+bytes(36))
    recv(s,15);recv(s,9)
    pos=world(s,0);send(s,b'\x14');until(17);move(pos)
    print('Spawned',len(npcs),'NPCs in view',flush=True)
    targets=[(k,m) for k,m in npcs.items() if m[0]==18342]
    assert len(targets)>=3
    for oid,(_,x,y,z) in targets[:3]:
        move((x+30,y,z));click(oid,1)
        until(51,lambda b:word(b,5)==oid)
        until(0,lambda b:word(b,1)==oid)
        info=until(50)
        print('Gremlin defeated. XP',word(info,49),'level',word(info,45),flush=True)
    assert word(info,45)==2
    darin=(-84436,242793,-3728)
    quest(30048,darin,True)
    quest(30006,(-84108,244604,-3728))
    quest(30048,darin)
    quest(30033,(-84729,245001,-3720))
    info,journal=quest(30048,darin)
    known=dict(bag);bag=None;send(s,b'\x14');items=until(17)
    assert bag==known,(bag,known)
    inventory={word(items,9+i*68):word(items,17+i*68) for i in range(struct.unpack_from('<H',items,3)[0])}
    assert word(info,49)==3*87+5672 and inventory[906]==1 and inventory[57]>=2466 and journal_entries(journal)==({} if os.getenv('HF_DISABLE_TUTORIAL')=='1' else {255:1})
    # Nobody leaves the game within fifteen seconds of a fight.
    def leave():
        send(s,b'\x00')
        while True:
            b=recv(s);carry(b)
            if b[0]==132:return True
            if b[0]==98 and word(b,1)==101:return False
    for _ in range(20):
        if leave():break
        time.sleep(1)
    else:raise RuntimeError('still in combat')
    assert s.recv(1)==b''
    with game(ports[1],273) as other:
        send(other,login(ports));recv(other,9)
        send(other,b'\x12'+bytes(18));recv(other,115);recv(other,11)
        send(other,b'\x11'+bytes(104));saved=recv(other,50)
        assert word(saved,49)==3*87+5672 and struct.unpack_from('<iii',saved,1)==darin
    print('PASS TCP combat, level up, Letters of Love, rewards and reconnect')
