using UnityEngine;
using System.Collections.Generic;

public class PillarManager : MonoBehaviour
{
    public CameraMgr cameraMgr;

    [Header("±âµÕ Àû ¿¬°á")]
    public List<PillarSet> pillarSets; 

    void Start()
    {
        foreach (var set in pillarSets)
        {
            foreach (var enemy in set.enemies)
            {
                EnemyHealth e = enemy;
                e.onDeath += () => OnEnemyDeath(set, e);
            }
        }
    }

    void OnEnemyDeath(PillarSet set, EnemyHealth deadEnemy)
    {
        set.enemies.Remove(deadEnemy);

        if (set.enemies.Count <= 0)
        {            
            set.pillar.StartRaising();
            cameraMgr.ShakeCamera(0.1f, 3f);
        }
    }
}