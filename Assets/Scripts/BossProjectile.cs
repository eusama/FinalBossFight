using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CircleCollider2D))]
public class BossProjectile : MonoBehaviour
{
    public float speed = 6f;
    public float lifeTime = 5f;

    private Rigidbody2D rb;
    private bool hasHit = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        GetComponent<CircleCollider2D>().isTrigger = true;
    }

    public void Launch(float direction, float speedMultiplier)
    {
        rb.linearVelocity = new Vector2(direction * speed * speedMultiplier, 0f);
        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit)
        {
            return;
        }

        Samurai samurai = other.GetComponentInParent<Samurai>();
        if (samurai == null)
        {
            return;
        }

        hasHit = true;
        samurai.GetHurt();
        Destroy(gameObject);
    }
}