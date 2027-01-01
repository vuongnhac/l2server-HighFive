"""Local TCP integration suite. Requires pycryptodome and a Release build."""
from Crypto.Cipher import Blowfish
from Crypto.PublicKey import RSA
from Crypto.Util.number import long_to_bytes,bytes_to_long
import socket,struct,subprocess,tempfile,contextlib,functools,operator,secrets
from pathlib import Path
from array import array
base=Path(__file__).resolve().parents[2]

def ints(*xs):return struct.pack('<'+'I'*len(xs),*xs)
def text(s):return (s+'\0').encode('utf-16le')
def word(b,i=0):return struct.unpack_from('<I',b,i)[0]
def exact(s,n):
    data=b''
    while len(data)<n:
        chunk=s.recv(n-len(data))
        if not chunk:raise EOFError('closed during read')
        data+=chunk
    return data
def recv(s,op=None):
    body=exact(s,struct.unpack('<H',exact(s,2))[0]-2)
    # Once a character is in the world, seven things may come between any two answers: the end of the protection
    # against monsters (system message 3108), the shadow of the Mother Tree over
    # newborn elves (system messages 114 and 115), the colour of the compass
    # (ExSetCompassZoneCode), the state of the recommendations
    # (ExVoteSystemInfo), the state of Nevit's blessing (ExNavitAdvent...), the period of the Seven Signs (system messages 1260 to 1263) and, in the evening,
    # the call to the Grand Olympiad (system message 1641).
    # The tutorial begins about a second after entering (UserInfo, QuestList, TutorialShowQuestionMark).
    while op is not None and (body[0] in (0x32,0x86,0xa8) and op!=body[0] or body[:3] in (b"\xfe\xc9\x00",b"\xfe\x33\x00",b"\xfe\xdf\x00",b"\xfe\xe0\x00",b"\xfe\xe1\x00") or body[:1]==b"\x62" and 1260<=word(body,1)<=1263 or body[:5] in (b"\x62\x69\x06\x00\x00",b"\x62\x72\x00\x00\x00",b"\x62\x73\x00\x00\x00",b"\x62\x24\x0c\x00\x00") or body[0]!=op and body[0] in (12,8,24,37,38)):
        body=exact(s,struct.unpack("<H",exact(s,2))[0]-2)
    if op is not None: assert body[0]==op,(op,body.hex()[:40])
    return body
def send(s,b):
    s.sendall(struct.pack('<H',len(b)+2)+b)
def swap(b):
    a=array('I',b)
    a.byteswap()
    return a.tobytes()
def checksum(b):
    return functools.reduce(operator.xor,struct.unpack('<'+'I'*(len(b)//4),b))
def connect(port):return socket.create_connection(('127.0.0.1',port),timeout=10)
def login(ports,wrong=False,extended=False,user="tester"):
    with connect(ports[0]) as s:
        static=Blowfish.new(bytes.fromhex('6b60cb5b82ce90b1cc2b6c556c6c6c6c'),Blowfish.MODE_ECB)
        init=bytearray(swap(static.decrypt(swap(recv(s)))))
        k=word(init,len(init)-8)
        for i in range(len(init)-12,0,-4):
            x=word(init,i)^k
            init[i:i+4]=ints(x)
            k=(k-x)&0xffffffff
        assert init[0]==0 and word(init,5)==0xc621
        bf=Blowfish.new(bytes(init[153:169]),Blowfish.MODE_ECB)
        def exchange(body):
            padded=body+bytes(-(len(body)+4)%8)
            send(s,swap(bf.encrypt(swap(padded+ints(checksum(padded))))))
            result=swap(bf.decrypt(swap(recv(s))))
            assert checksum(result)==0
            return result
        assert exchange(b'\x07'+init[1:5]+bytes(16))[:5]==b'\x0b'+init[1:5]
        m=init[9:137]
        for i in range(64):m[64+i]^=m[i]
        for i in range(4):m[13+i]^=m[52+i]
        for i in range(64):m[i]^=m[64+i]
        m[:4],m[77:81]=m[77:81],m[:4]
        key=RSA.construct((bytes_to_long(m),65537))
        # Protocol uses unpadded public-key encryption on 128-byte blocks.
        def encrypt(block):return long_to_bytes(pow(bytes_to_long(block),key.e,key.n),128)
        pw=b'wrongpass' if wrong else b'OnlyLocal42'
        block=bytearray(128)
        if not extended:block[94:100]=user.encode()
        offset=92 if extended else 108
        block[offset:offset+len(pw)]=pw
        auth=(encrypt(bytes(78)+user.encode()+bytes(44)) if extended else b'')+encrypt(block)
        result=exchange(b'\0'+auth+init[1:5]+bytes(16))
        if wrong:
            assert result[:2]==b'\1\2'
            return
        assert result[0]==3,result[:3]
        pair=result[1:9]
        servers=exchange(b'\x05'+pair+b'\4')
        assert servers[:8]==bytes([4,1,1,1,127,0,0,1]) and word(servers,8)==ports[1]
        play=exchange(b'\2'+pair+b'\1')
        assert play[0]==7
        return b'\x2b'+text(user)+play[5:9]+play[1:5]+pair

@contextlib.contextmanager
def host(folder):
    exe=base/'HighFive.exe'
    program=[str(exe)] if exe.exists() else ['dotnet',str(base/'bin/Release/net8.0/HighFive.dll')]
    with subprocess.Popen([*program,'integration-host',folder],
        stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True) as p:
        try:
            p.stdin.write("OnlyLocal42\n")
            p.stdin.flush()
            line=p.stdout.readline().split()
            # Those who stayed without a client are announced before the ports.
            while line and not line[-1].isdigit():line=p.stdout.readline().split()
            yield int(line[-3]),int(line[-1])
        finally:
            log,_=p.communicate('\n',timeout=10)
            assert p.returncode==0,log

def game(port,version):
    s=connect(port)
    send(s,b'\x0e'+ints(version)+bytes(256))
    response=recv(s,46)
    assert len(response)==23 and response[1]==(version!=999) and word(response,10)==0
    return s

def world(s,slot,character=None):
    send(s,b'\x12'+ints(slot)+bytes(14))
    recv(s,115)
    chosen=recv(s,11)
    assert len(chosen)==219,len(chosen)
    assert chosen.startswith(b'\x0b'+text(character or 'Hero'+str(slot)))
    send(s,b'\x11'+bytes(104))
    info=recv(s,50)
    assert len(info)==722,len(info)
    assert info[21:].startswith(text(character or 'Hero'+str(slot)))
    items=recv(s,17)
    count=struct.unpack_from('<H',items,3)[0]
    assert count>0 and len(items)==7+68*count,(count,len(items))
    for op in (0x84fe,95,69,0x5ffe,229,134,0xc1fe,249,0x2ffe,117,98,199,0xd3fe,121,31):
        b=recv(s,op&255)
        if op>255:assert b[1:3]==struct.pack('<H',op>>8)
        if op==95:assert word(b,1)>0
        if op==121:assert b[5:17]==info[1:13]
    return struct.unpack_from('<iii',info,1)

def suite(folder):
    with host(folder) as ports:
        login(ports,wrong=True)
        with game(ports[1],999) as s:assert s.recv(1)==b''
        token=login(ports,extended=True)
        with game(ports[1],273) as s:
            send(s,token)
            assert word(recv(s,9),1)==0
            send(s,b'\x11'+bytes(104));recv(s,31)
            send(s,bytes([208,147,0]))
            assert recv(s,254)==bytes([254,229,0])+ints(2,0)
            send(s,b'\x13')
            choices=recv(s,13)
            assert len(choices)==885 and word(choices,1)==11
            for slot in range(7):
                race,job=struct.unpack_from('<II',choices,5+80*slot)
                body=b'\x0c'+text('Hero'+str(slot))+ints(race,slot%2,job)+bytes(36)
                send(s,body);recv(s,15)
                listing=recv(s,9)
                assert word(listing,1)==slot+1 and len(listing)==10+339*(slot+1),len(listing)
                if slot==0:
                    send(s,body);assert word(recv(s,16),1)==2
            send(s,body);assert word(recv(s,16),1)==1
            for slot in range(7):
                x,y,z=world(s,slot)
                if slot<6:
                    send(s,b'\x57');recv(s,113);recv(s,9)
            send(s,b'\x0f'+struct.pack('<7i',x+30,y,z,x,y,z,1))
            recv(s,47)
            send(s,b'\x00');recv(s,132)
            assert s.recv(1)==b''
        with game(ports[1],267) as s:
            send(s,token);recv(s,10)
    with host(folder) as ports:
        with game(ports[1],268) as s:
            send(s,login(ports));assert word(recv(s,9),1)==7
            assert world(s,6)==(x+30,y,z)
            send(s,b'\0');recv(s,132)
    print('PASS login, denial, ticket replay, character creation, selection, EnterWorld, movement, persistence')
if __name__=='__main__':
    with tempfile.TemporaryDirectory() as folder:suite(folder)
    with tempfile.TemporaryDirectory() as folder, host(folder) as ports, game(ports[1],271) as s:
        send(s,login(ports));recv(s,9)
        send(s,b'\x13')
        choices=recv(s,13)
        for slot in range(4):
            race,job=struct.unpack_from('<II',choices,5+80*(slot+7))
            send(s,b'\x0c'+text('Hero'+str(slot))+ints(race,slot%2,job)+bytes(36))
            recv(s,15);recv(s,9)
        for slot in range(4):
            world(s,slot)
            send(s,bytes([208,34,0])+ints(4)+b'abcd')
            send(s,bytes([208,33,0]))
            assert recv(s,254)==bytes([254,112,0])+ints(4)+b'abcd'
            send(s,b'\x57');recv(s,113);recv(s,9)
        send(s,b'\0');recv(s,132)
    print('PASS 11 starting classes, 4 revisions, key mapping')
    with tempfile.TemporaryDirectory() as folder, host(folder) as ports, game(ports[1],273) as s:
        send(s,login(ports));recv(s,9)
        for slot in range(2):
            send(s,b'\x0c'+text('Hero'+str(slot))+ints(0,0,0)+bytes(36));recv(s,15);before=recv(s,9)
        send(s,b'\x0d'+ints(1));recv(s,29);doomed=recv(s,9)
        changed=[i for i in range(len(before)) if before[i]!=doomed[i]]
        assert changed and changed[0]>=10+339 and changed[-1]-changed[0]<4
        left=[word(doomed,i) for i in range(changed[0]-3,changed[0]+1)]
        assert any(604700<=v<=604800 for v in left),left
        send(s,b'\x12'+ints(1)+bytes(14));recv(s,31)
        send(s,b'\x7b'+ints(1));assert recv(s,9)==before
        send(s,bytes([208,54,0]));assert recv(s,9)==before
        send(s,b'\x0d'+ints(9));recv(s,30);recv(s,9)
        world(s,1)
        send(s,b'\x49'+text('hello there')+ints(0))
        said=recv(s,74);assert text('hello there') in said and text('Hero1') in said
        send(s,b'\xcd'+ints(0)+text('Sit')+text('')+text('S')+bytes([1,1,1,3])+ints(0)+b'\0'+text('/sit'))
        while True:
            macro=recv(s)
            if macro[0]==232:break
        assert text('/sit') in macro
        send(s,b'\0')
        while recv(s)[0]!=132:pass
    print('PASS character deletion and recovery, lobby, chat and macro over TCP')
