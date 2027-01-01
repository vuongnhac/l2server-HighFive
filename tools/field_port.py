import re
def port(name,a):
    if name in ('PlainsOfDion','GiantsCave'):
        a=re.sub(r'World.forEachVisibleObjectInRange\(npc, (?:Monster|Attackable).class, (\d+), (\w+) ->',r'Scene.HostilesAround(npc,\1).ForEach(\2 =>',a)
        a=a.replace('WorldObject opponent','object opponent').replace('!true || ','').replace('!monster.isRaid()', 'monster.Body?.T.Kind is not ("RaidBoss" or "GrandBoss")')
    if name=='Sandstorms':
        a=a.replace('npc.isMoving()', 'npc.getIntention()==Intention.MOVE_TO').replace('!npc.getIntention()==','npc.getIntention()!=').replace('creature.isAutoAttackable(npc)','!creature.isInsideZone(ZoneId.PEACE)').replace('NpcConfig.MAX_DRIFT_RANGE','300')
        a=re.sub(r'if \(spawn.hasSpawnTerritory.*?getInstanceWorld\(\)\)\);','if(double.Hypot(x-spawn.getX(),y-spawn.getY())<=300)npc.setIntentionMoveTo(new Location(x,y,npcZ));',a,flags=re.S)
    if name=='HotSprings':
        a=a.replace('Creature creature','Player creature')
        a=re.sub('BuffInfo info = .*?int skillLevel = .*?;', 'int skillLevel=Math.Min(10,creature.Auras.Level(diseaseId,Scene.Now)+1);',a,flags=re.S)
        a=a.replace('SkillCaster.checkUseConditions(npc, skill)','!npc.isSkillDisabled(skill)')
    if name=='ReedHerbSower':
        a=a[:a.index('Item herb =')]+'npc.Context?.DropHerb(npc,itemId);\n    }\n}\n'
    if name=='Anais':
        a=a.replace('WorldObject target', 'object target').replace('(target != null) && target.isPlayer() ? target.asPlayer() : null','target as Player').replace('Npc b = _divineBurners.get(_pot);','if(_nextTarget==null||_pot>=_divineBurners.Count||_pot>=4)return;Npc b=_divineBurners[_pot];').replace('Npc npc = _divineBurners.get(pot);','_divineBurners.RemoveAll(b=>b.Removed);if(pot>=_divineBurners.Count)return;Npc npc=_divineBurners[pot];')
        a=a.replace('CreatureAI ai = ward.getAI();','').replace('ai.setIntentionAttack(_nextTarget);','ward.attack(_nextTarget);').replace('npc.calculateDistance2D(_nextTarget)','_nextTarget.calculateDistance2D(npc)').replace('getMaxRecoverableHp()', 'getMaxHp()')
        a=a.replace('cancelScriptTimer("CHECK", npc);','cancelScriptTimer("CHECK", npc);return;',1)
    if name=='QueenShyeed':
        a=re.sub(r'private static readonly EffectZone (\w+) = .*?"(.*?)", EffectZone.class\);',r'private readonly NestEffect \1 = new("\2");',a)
        a=a.replace('addKillId(SHYEED);','addKillId(SHYEED);}\n    public override void Initialize(){startScriptTimer("nest",1000,true);')
        a=a.replace('switch (evt)','if(evt=="nest"){foreach(var z in new[]{MOB_BUFF_ZONE,MOB_BUFF_DISPLAY_ZONE,PC_BUFF_ZONE})z.Tick(Scene);return;}\n        switch (evt)')
    if name=='SteelCitadelTeleport':
        a=re.sub('private static readonly BossZone .*?;', '',a)
        a=a.replace('GrandBossManager.getInstance().getStatus(BELETH)','(int)Scene.Globals.getLong("boss/"+BELETH)').replace('GrandBossManager.getInstance().setStatus(BELETH, 1)','Scene.Globals.set("boss/"+BELETH,1)').replace('channel.getLeader()', 'channel.Teams[0].getLeader()').replace('GrandBossConfig.BELETH_MIN_PLAYERS','HighFiveWorld.GrandBossConfig.BELETH_MIN_PLAYERS').replace('if (BELETH_ZONE != null)','if (channel.Teams.Count>0)').replace('channel.getParties()', 'channel.Teams').replace('pl.isInsideRadius3D(npc.getX(), npc.getY(), npc.getZ(), 3000)','pl.getInstanceId()==player.getInstanceId()&&pl.isInsideRadius3D(npc,3000)').replace('BELETH_ZONE.allowPlayerEntry(pl, 30);','pl.P.Vars["zone/12018"]=(UtcMillis()+30000).ToString();').replace('pl.teleToLocation(TELEPORT_CITADEL, true);','pl.teleToLocation(TELEPORT_CITADEL);pl.Dirty=true;')
    if name=='Keltas':
        a=re.sub('HashSet<Spawn> _spawnedMonsters = .*?;', 'HashSet<Npc> _spawnedMonsters = new();',a)
        a=a.replace('evt.equalsIgnoreCase', 'evt.Equals').replace('keltas.getSpawn().decreaseCount(keltas);','')
        a=re.sub(r'SpawnPoint spawn = minion.getSpawn\(\);.*?_spawnedMonsters.Add\(spawn\);','if(!minion.Removed)_spawnedMonsters.Add(minion);',a,flags=re.S)
        a=a.replace('addKillId(KELTAS);','addKillId(KELTAS,ENFORCER,EXECUTIONER);')
        a=a.replace('if (evt.Equals("despawn"))','''if(evt.StartsWith("return/")){
            if(_spawnedKeltas==null||_spawnedKeltas.isDead())return;
            int[] data=evt[7..].Split('/').Select(int.Parse).ToArray();
            var unit=addSpawn(data[0],new Location(data[1],data[2],data[3],data[4]));
            if(!unit.Removed)_spawnedMonsters.Add(unit);
            return;
        }
        if (evt.Equals("despawn"))''')
        a=a.replace('cancelScriptTimers("despawn");','''if(npc.Id!=KELTAS){
            if(_spawnedMonsters.Remove(npc)){
                var home=npc.getSpawn().getLocation();
                startScriptTimer($"return/{npc.Id}/{home.X}/{home.Y}/{home.Z}/{home.Heading}",npc.Id==ENFORCER?60000:80000,_spawnedKeltas);
            }
            return;
        }
        cancelScriptTimers("despawn");''')
        a=re.sub(r'if \(_spawnedMonsters.isEmpty.*?_spawnedMonsters.clear\(\);','foreach(var n in _spawnedMonsters)n.deleteMe();_spawnedMonsters.Clear();_spawnedKeltas=null;',a,flags=re.S)
    if name=='Quarry':
        a=a.replace('protected static readonly','private static readonly').replace('npc.getAI().setIntentionFollow(player);','if(Scene.Hellbound.Level!=5||npc.Escorted)return null;npc.setIntentionFollow(player);')
        a=re.sub(r'foreach \(ZoneType zone in ZoneManager.*?npc.teleToLocation.*?;\s*return;\s*\}\s*\}', '''if(ZoneType.ById(40108).Contains(npc.getLocation())){
            npc.stopFollow();npc.clearAggroList();npc.setAutoAttackable(false);npc.setRHandId(0);
            npc.teleToLocation(npc.getSpawn().getLocation());return;
        }''',a,flags=re.S)
        a=a.replace('npc.getTarget().isPlayer()', 'npc.getTarget() is Player saved').replace('npc.getTarget().asPlayer()', 'saved').replace('npc.getSpawn().decreaseCount(npc);','')
        a=a[:a.index('public override void onEnterZone')]+'''internal void OnEscort(Npc npc){
        if(Scene.Hellbound.Level!=5||!npc.Escorted||npc.isDead()||!ZoneType.ById(ZONE).Contains(npc.getLocation()))return;
        npc.stopFollow();cancelScriptTimer("TIME_LIMIT",npc);
        startScriptTimer("DECAY",1000,npc);
        npc.broadcastSay(ChatType.NPC_GENERAL,NpcStringId.THANK_YOU_FOR_THE_RESCUE_IT_S_A_SMALL_GIFT);
    }
}
'''
    return a
