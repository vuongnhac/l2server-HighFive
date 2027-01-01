"""Steps, fights and loot over a real TCP connection with the character walking as in play (HF_WALK=1).
Requires pycryptodome and a Release build. Works in a temporary folder."""
import math,os,struct,tempfile,threading,time
os.environ['HF_WALK']='1'
from integration import host,game,login,send,recv,ints,text,word

MOVE,STOP,PAWN,ATTACK,STATUS,FAIL,DIE,DROP,GET,DELETE,NPC,TELEPORT=47,71,114,51,24,31,0,22,23,8,12,34

class Client:
    def __init__(self,s):
        self.s=s;self.log=[];self.cv=threading.Condition()
        send(s,b'\x12'+ints(0)+bytes(14));recv(s,115);recv(s,11);send(s,b'\x11'+bytes(104));info=recv(s,50)
        self.me=word(info,17);self.at=struct.unpack_from('<iii',info,1);s.settimeout(None)
        swim=info.index(ints(50,50,0,0,0,0));self.pace=word(info,swim-8)*struct.unpack_from('<d',info,swim+24)[0]
        threading.Thread(target=self.pump,daemon=True).start()
    def pump(self):
        try:
            while True:
                b=recv(self.s)
                with self.cv:self.log.append((time.monotonic(),b));self.cv.notify_all()
                # Like the real client: the new place is loaded (Appearing). Nothing around is shown before that.
                if self.mine(TELEPORT)(b):send(self.s,b'\x3a')
        except Exception:pass
    def wait(self,what,since,seconds=5):
        end=time.monotonic()+seconds;i=since
        with self.cv:
            while True:
                while i<len(self.log):
                    if what(self.log[i][1]):return self.log[i]
                    i+=1
                left=end-time.monotonic()
                assert left>0,('nothing came',[b[0] for _,b in self.log[since:]][-30:])
                self.cv.wait(left)
    def mine(self,op):return lambda b:b[0]==op and word(b,1)==self.me
    def move(self,to,at=None):
        """The place the server has the character at when it sets out."""
        n=len(self.log);send(self.s,b'\x0f'+struct.pack('<7i',*to,*(at or (0,0,0)),1))
        return struct.unpack_from('<iii',self.wait(self.mine(MOVE),n)[1],17)
    def where(self):
        """Where the server has the character: a click elsewhere tells, a second one leads back there. Clicking the spot itself is refused."""
        x,y,z=self.at;self.at=self.move((x+40,y+40,z));time.sleep(.6);self.move(self.at);time.sleep(.6);return self.at
    def click(self,oid,op=0x1f):
        n=len(self.log);send(self.s,bytes([op])+struct.pack('<IiiiB',oid,0,0,0,0));return n
    def report(self,x,y,z):send(self.s,b'\x59'+struct.pack('<5i',x,y,z,0,0))

def steps(c):
    x,y,z=c.at;time.sleep(1.6)
    c.move((x-900,y,z));time.sleep(2);a=c.move((x-900,y,z))
    # Geodata may lead round something on the way: what counts is how far one got.
    went=math.dist(a[:2],(x,y));assert abs(went-2*c.pace)<c.pace*.15,('pace',went,c.pace)
    c.report(a[0]-20,a[1]+15,z+37);time.sleep(.02);b=c.move((x-900,y,z))
    assert math.dist(a,b)<60 and min(abs(b[2]-z-37),abs(b[2]-a[2]))<4,('follows the client',a,b)
    c.report(a[0]+5000,a[1],z);b=c.move((x-900,y,z));assert math.dist(a[:2],b[:2])<80,('not across the map',a,b)
    d=c.move((x-900,y+5000,z));e=c.move((x,y,z),(d[0]+10,d[1]+10,d[2]));assert math.dist(d[:2],e[:2])<25,('the request itself tells the place',d,e)
    time.sleep(math.dist(e[:2],(x,y))/c.pace+1);print('PASS steps: pace, reports of the client, a click far away')

def abyss(c):
    """Falling through the client's map ends where the character last stood; an ordinary drop does not."""
    x,y,z=c.where();time.sleep(1.4)
    c.report(x,y,z);time.sleep(.1);c.report(x,y,z);n=len(c.log)
    for low in(700,1400):c.report(x,y,z-low);time.sleep(.1)
    assert not any(c.mine(TELEPORT)(b) for _,b in c.log[n:]),'an ordinary drop'
    for low in(2100,2800,3600):c.report(x,y,z-low);time.sleep(.1)
    back=struct.unpack_from('<iii',c.wait(c.mine(TELEPORT),n)[1],5);assert math.dist(back,(x,y,z))<60,('back on the ground',back,(x,y,z))
    c.at=(x,y,z);time.sleep(1.7);print('PASS abyss: a fall through the map ends where one last stood')

def fight(c):
    here=c.where();monsters={}
    for _,b in list(c.log):
        if b[0]==NPC and word(b,9)==1:monsters[word(b,1)]=struct.unpack_from('<iii',b,13)
    assert monsters,'no monster in view'
    oid,place=min(((o,p) for o,p in monsters.items() if math.dist(p[:2],here[:2])>250),key=lambda q:math.dist(q[1][:2],here[:2]))
    c.click(oid);time.sleep(.2);n=c.click(oid,1);begun,_=c.wait(lambda b:c.mine(PAWN)(b) or c.mine(MOVE)(b),n)# straight to it, or round something
    _,stop=c.wait(c.mine(STOP),n,20);at,blow=c.wait(c.mine(ATTACK),n,20);x,y,z=struct.unpack_from('<iii',stop,5)
    assert math.dist((x,y),place[:2])<100,('close to it',math.dist((x,y),place[:2]))
    assert at-begun>=(math.dist(here[:2],(x,y))/c.pace)*.9,'not before it got there'
    # A blow that goes astray hurts nobody: wait for one that does not.
    while blow[13]&0x80:_,blow=c.wait(c.mine(ATTACK),len(c.log),10)
    # A step in the middle of the swing waits until the blow has hurt.
    n=len(c.log);send(c.s,b'\x0f'+struct.pack('<7i',x+200,y,z,0,0,0,1));c.wait(lambda b:b[0]==FAIL,n)
    hurt,_=c.wait(lambda b:b[0]==STATUS and word(b,1)==oid,n);went,_=c.wait(c.mine(MOVE),n);assert 0<=went-hurt<.2,('step after the blow',went-hurt)
    print('PASS fight: runs there, strikes on arrival, a step waits for the blow');return oid

def loot(c,oid):
    time.sleep(.5);n=c.click(oid,1);c.wait(lambda b:b[0]==DIE and word(b,1)==oid,n,40);time.sleep(.3)
    drops=[(word(b,5),struct.unpack_from('<iii',b,13)) for _,b in c.log[n:] if b[0]==DROP]
    if not drops:print('this monster left nothing');return False
    at=[struct.unpack_from('<iii',b,5) for _,b in c.log[n:] if c.mine(STOP)(b)] or [c.move(c.at)]
    x,y,z=at[-1];c.move((x+300,y,z));time.sleep(300/c.pace+.5)
    thing,place=drops[0];n=c.click(thing);c.wait(c.mine(MOVE),n);_,stop=c.wait(c.mine(STOP),n,10);c.wait(c.mine(GET),n)
    assert math.dist(struct.unpack_from('<ii',stop,5),place[:2])<=36,'stands next to it'
    c.wait(lambda b:b[0]==DELETE and word(b,1)==thing,n);print('PASS loot: walks to it, then picks it up');return True

if __name__=='__main__':
    with tempfile.TemporaryDirectory() as folder, host(folder) as ports, game(ports[1],273) as s:
        send(s,login(ports));recv(s,9);send(s,b'\x13');choices=recv(s,13);race,job=struct.unpack_from('<II',choices,5)
        send(s,b'\x0c'+text('Hero0')+ints(race,0,job)+bytes(36));recv(s,15);recv(s,9)
        c=Client(s);steps(c);abyss(c)
        # The village has no monsters in view of the start; the field to the west has.
        for go in range(3):
            if any(b[0]==NPC and word(b,9)==1 for _,b in c.log):break
            x,y,z=c.where();c.move((x-1400,y,z));time.sleep(1400/c.pace+.5);c.where()
        for attempt in range(3):
            if loot(c,fight(c)):break
        else:raise AssertionError('three monsters without loot')
