using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothTime = 0.2f;
    public float minX = -5f;
    public float maxX = 5f;

    private float velocityX;

    void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        Vector3 position = transform.position;
        float targetX = Mathf.Clamp(target.position.x, minX, maxX);
        position.x = Mathf.SmoothDamp(position.x, targetX, ref velocityX, smoothTime);
        transform.position = position;
    }
}