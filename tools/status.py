"""Track source-file coverage separately from tested gameplay."""
from pathlib import Path
implemented={'ClanMaster','HellboundEngine','CorpseOfDeadman','DaggerBackAttack','FleeMonsters','BerserkerMonsters','CoupleMonsters',
'PolymorphingOnAttack','PolymorphingAngel','RandomSpawn','GraveRobbers',
'RagnaOrcHero','RagnaOrcCommander','RagnaOrcSeer','SummonPrivatesOnDeath',
'SpecialSkillMonsters','DragonTrackerOfTheValley','SandDrakeTracker','DustDragonTracker','MesmerDrake'}
lines=[]
for line in Path('docs/coverage.txt').read_text().splitlines():
    status,src=line.split(maxsplit=1)
    if '/ai/' in src and Path(src).stem in implemented and status!='compiled':status='partial'
    if Path(src).stem in {'TerritoryWarSuperClass','AbstractSagaQuest'} and status!='compiled':status='partial'
    lines.append(f'{status:9}{src}')
Path('docs/coverage.txt').write_text('\n'.join(lines)+'\n')
