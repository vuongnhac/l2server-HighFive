"""A store that stays open without its owner, over TCP: seen, bought from, reopened after a restart, closed when empty."""
import json
from integration import *
GOODS,ADENA,PRICE=1458,57,30
def until(sock,op,check=lambda b:True):
    for _ in range(3000):
        b=recv(sock)
        if b[0]==op and check(b):return b
    raise AssertionError(op)
def leave(sock,op=132):
    send(sock,b'\0');until(sock,op)
    # The server closes the connection.
    try:
        while sock.recv(4096):pass
    except ConnectionError:pass
def enter(sock,user,name):
    send(sock,login(ports,user=user));recv(sock,9);send(sock,b'\x12'+ints(0)+bytes(14))
    until(sock,11);send(sock,b'\x11'+bytes(104));info=until(sock,50);bag=until(sock,17)
    items={word(bag,o+4):(word(bag,o),struct.unpack_from('<q',bag,o+12)[0]) for o in range(5,5+68*struct.unpack_from('<H',bag,3)[0],68)}
    return struct.unpack_from('<I',info,17)[0],items
def buy(sock,shop,oid,count):send(sock,b'\x83'+ints(shop,1,oid)+struct.pack('<qq',count,PRICE))
def ping(sock):
    """Everything the server had to say so far."""
    send(sock,bytes([208,34,0])+ints(4)+b'ping');send(sock,bytes([208,33,0]));seen=[]
    while True:
        b=recv(sock);seen.append(b)
        if b[:3]==bytes([254,112,0]):return seen
with tempfile.TemporaryDirectory() as folder:
    with host(folder) as ports:
        for user,name in (('tester','Hero0'),('second','Hero1')):
            with game(ports[1],273) as s:
                send(s,login(ports,user=user));recv(s,9);send(s,b'\x0c'+text(name)+ints(0,0,0)+bytes(36));recv(s,15);recv(s,9);leave(s)
    file=Path(folder)/'accounts.json';saved=json.loads(file.read_text('utf-8-sig'))
    for user,oid,item,count in (('tester',1879999001,GOODS,10),('second',1879999002,ADENA,1000)):
        hero=saved[user]['Heroes'][0]
        # Stores without an owner are for the villages.
        hero['X'],hero['Y'],hero['Z']=-84318,244579,-3730
        hero['Progress']['Bag'].append({"Oid":oid,"Id":item,"Count":count,"Slot":-1,"Element":-1,"Mana":-1})
    file.write_text(json.dumps(saved),'utf-8')
    with host(folder) as ports,game(ports[1],273) as b:
        with game(ports[1],273) as a:
            shop,items=enter(a,'tester','Hero0');goods=items[GOODS][0]
            enter(b,'second','Hero1');until(b,49,lambda p:word(p,17)==shop or word(p,13)==shop)
            send(a,b'\x56'+ints(10,0)+b'\0');until(a,160)
            send(a,b'\x31'+ints(0,1,goods)+struct.pack('<qq',10,PRICE));until(b,162)
            leave(a,32)
        time_seen=ping(b);assert not any(p[0]==8 and word(p,1)==shop for p in time_seen),'the store vanished with its owner'
        buy(b,shop,goods,4);until(b,33)
    with host(folder) as ports,game(ports[1],273) as b:
        _,items=enter(b,'second','Hero1');assert items[GOODS][1]==4 and items[ADENA][1]==1000-4*PRICE,items
        # The seller is back without a client and still has six.
        until(b,162);buy(b,shop,goods,6);until(b,8,lambda p:word(p,1)==shop)
        with game(ports[1],273) as a:
            _,items=enter(a,'tester','Hero0');assert GOODS not in items and items[ADENA][1]==10*PRICE,items
            leave(a)
        leave(b)
print('PASS a store stays without its owner, sells, survives a restart, closes when empty')
