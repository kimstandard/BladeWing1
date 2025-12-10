using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossArea : MonoBehaviour
{
    public Vector2 areaSize = new Vector2(5f, 3f); // 보스 기준으로 가로 세로 크기

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;

        // 현재 보스 위치를 중심으로 사각형 기즈모 그리기
        Gizmos.DrawWireCube(transform.position, areaSize);
    }
}
