using UnityEngine;

public class Beam : EchoBase
{
    protected override string attackDesc => "Shoots a straight beam that can hit multiple enemies in a line";
    public override string echoName => "Beam";
    protected override int echoId => 9;
    [SerializeField] private float beamWidth = 0.5f;
    [SerializeField] private float beamHeightOffset = 1f;
    [SerializeField] private LineRenderer beamLinePrefab;
    [SerializeField] private float beamEffectDuration = 0.15f;

    //Aims at the nearest enemy and then hits every enemy that is in line with the laser beam
    protected override bool TryAttack()
    {
        RobotBase aimTarget = FindTarget();
        if (aimTarget == null) return false;

        //Starts the laser from Beams head
        Vector3 origin = transform.position + transform.up * beamHeightOffset;
        Vector3 direction = (aimTarget.transform.position - origin).normalized;

        PlayAttackAnimation(aimTarget);

        bool hitAny = false;
        foreach (RobotBase enemy in RobotBase.ActiveEnemies.ToArray())
        {
            if (enemy == null || !enemy.isAlive) continue;

            Vector3 toEnemy = enemy.transform.position - origin;

            //Measures how far forward the enemy is from the lasers direction
            float distanceAlongBeam = Vector3.Dot(toEnemy, direction);
            if (distanceAlongBeam < 0 || distanceAlongBeam > range) continue; //Behind echo, or past the beams range

            //Measures how far off to the side of the laser the enemy is positioned
            float perpDistance = (toEnemy - direction * distanceAlongBeam).magnitude;
            //If the enemy is in the laser then hit it
            if (perpDistance <= beamWidth)
            {
                HandleImpact(enemy);
                hitAny = true;
            }
        }

        if (hitAny)
        {
            SpawnBeamEffect(origin, direction);
        }

        return hitAny;
    }

    //Spawns in the actual beam matching the beams path and then destroys it 
    private void SpawnBeamEffect(Vector3 origin, Vector3 direction)
    {
        if (beamLinePrefab == null) return;

        LineRenderer lr = Instantiate(beamLinePrefab);
        lr.positionCount = 2;
        lr.SetPosition(0, origin);
        lr.SetPosition(1, origin + direction * range);
        lr.startWidth = beamWidth * 0.5f;
        lr.endWidth = beamWidth * 0.5f;

        Destroy(lr.gameObject, beamEffectDuration);
    }
}