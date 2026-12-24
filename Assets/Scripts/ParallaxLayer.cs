using UnityEngine;

[DefaultExecutionOrder(100)]
public class ParallaxLayer : MonoBehaviour
{
    [Range(0f, 1f)]
    public float followAmount = 0.5f;

    private Transform cam;
    private float startX;
    private float cameraStartX;

    void Start()
    {
        cam = Camera.main.transform;
        startX = transform.position.x;
        cameraStartX = cam.position.x;
    }

    void LateUpdate()
    {
        Vector3 position = transform.position;
        position.x = startX + (cam.position.x - cameraStartX) * followAmount;
        transform.position = position;
    }
}