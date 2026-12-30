import tempfile
from integration import host,game,send,recv,login,text,world,ints,word
def wait_for(sock,code):
    for _ in range(800):
        packet=recv(sock)
        if packet[0]==code:return packet
    raise AssertionError(code)
def wait_extended(sock,code):
    for _ in range(800):
        packet=recv(sock)
        if packet[:3]==bytes([254,code,0]):return packet[3:]
    raise AssertionError(code)
def enter(sock,user,name):
    send(sock,login(ports,user=user));recv(sock,9)
    send(sock,b'\x0c'+text(name)+ints(0,0,0)+bytes(36))
    recv(sock,15);recv(sock,9)
    return world(sock,0,name)
def invite():
    send(a,b'\x42'+text('Hero1')+ints(0))
    assert wait_for(b,57)[1:]==text('Hero0')+ints(0)
def accept():
    invite()
    send(b,b'\x43'+ints(1))
    assert word(wait_for(a,58),1)==1
    for sock,name in [(a,'Hero1'),(b,'Hero0')]:
        members=wait_for(sock,78)
        assert word(members,9)==1 and members[17:].startswith(text(name))
with tempfile.TemporaryDirectory() as folder,host(folder) as ports,game(ports[1],273) as a:
    enter(a,'tester','Hero0')
    with game(ports[1],273) as b:
        enter(b,'second','Hero1')
        invite()
        send(b,b'\x43'+ints(0))
        assert word(wait_for(a,58),1)==0
        accept()
        send(b,b'\x44')
        for sock in (a,b):wait_for(sock,80)
        accept()
        send(a,b'\x45'+text('Hero1'))
        for sock in (a,b):wait_for(sock,80)
        accept()
        with game(ports[1],273) as c,game(ports[1],273) as d:
            enter(c,'thirdx','Hero2')
            enter(d,'fourth','Hero3')
            send(c,b'\x42'+text('Hero3')+ints(0))
            wait_for(d,57)
            send(d,b'\x43'+ints(1))
            for sock in (c,d):wait_for(sock,78)
            send(a,b'\xd0\x06\x00'+text('Hero2'))
            assert wait_extended(c,26)==text('Hero0')
            send(c,b'\xd0\x07\x00'+ints(1))
            for sock in (a,b,c,d):wait_extended(sock,18)
            send(a,b'\xd0\x08\x00'+text('Hero2'))
            for sock in (a,b,c,d):wait_extended(sock,19)
            print('PASS four TCP sessions, two parties, command channel invite, accept and removal')
    wait_for(a,80)
print('PASS two TCP sessions, party decline, accept, membership, withdrawal, expulsion and disconnect')
