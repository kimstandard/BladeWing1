using System.Collections;
using UnityEngine;

public class CameraMgr : MonoBehaviour
{
    [SerializeField] private MoveCamera moveCamera; 

    [SerializeField][Range(0.01f, 0.1f)] private float mOriginShakeRange = .05f;
    [SerializeField][Range(0.1f, 1.0f)] private float mOriginShakeDuration = .5f;
    [SerializeField] private int mOriginShakeInitSpacing = 5;

    Coroutine mShakeCoroutine;

    public void ShakeCamera(float shakeRange = 0, float duration = 0)
    {
        shakeRange = shakeRange == 0 ? mOriginShakeRange : shakeRange;
        duration = duration == 0 ? mOriginShakeDuration : duration;

        if (mShakeCoroutine != null)
            StopCoroutine(mShakeCoroutine);

        mShakeCoroutine = StartCoroutine(ShakeRoutine(shakeRange, duration));
    }

    private IEnumerator ShakeRoutine(float range, float duration)
    {
        float timer = 0f;
        int frame = 0;

        while (timer < duration)
        {
            float x = Random.Range(-range, range);
            float y = Random.Range(-range, range);

            Vector3 offset = new Vector3(x, y, 0);
            moveCamera.SetShakeOffset(offset);

            frame++;
            if (frame % mOriginShakeInitSpacing == 0)
            {
                moveCamera.SetShakeOffset(Vector3.zero);
            }

            timer += Time.deltaTime;
            yield return null;
        }

        moveCamera.SetShakeOffset(Vector3.zero);
    }
}
