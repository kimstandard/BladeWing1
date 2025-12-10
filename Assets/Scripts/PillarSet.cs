using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class PillarSet
{
    public Pillar pillar;                      // 연결된 기둥
    public List<EnemyHealth> enemies;          // 기둥과 연결된 적 리스트
}