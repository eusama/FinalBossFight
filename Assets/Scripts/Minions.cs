using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Minion : MonoBehaviour
{
    public static readonly List<Minion> All = new List<Minion>();

    public Animator animator;
    public int health = 40;
    public int damage = 10;
    public float speed = 2f;
    public float attackRange = 1.5f;
    public float attackDelay = 1.5f;
    public float hitDelay = 0.4f;
    public bool facesRight = true;
    public float fallSpeed = 3f;
    public float groundOffset = 0.3f;
    public float deathTime = 1.2f;

    private Samurai samurai;
    private Boss boss;
    private SpriteRenderer spriteRenderer;
    private bool isDead;
    private bool isAttacking;
    private float nextAttackTime;

    public void Setup(Samurai targetSamurai, Boss ownerBoss)
    {
        samurai = targetSamurai;
        boss = ownerBoss;
    }

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void OnEnable()
    {
        All.Add(this);
    }

    void OnDisable()
    {
        All.Remove(this);
    }

    void Update()
    {
        if (samurai == null)
        {
            return;
        }

        if (isDead)
        {
            Fall();
            return;
        }

        if (boss.IsDead)
        {
            Die();
            return;
        }

        if (isAttacking || samurai.samuraiHealth <= 0)
        {
            return;
        }

        float direction = samurai.transform.position.x < transform.position.x ? -1f : 1f;
        spriteRenderer.flipX = facesRight ? direction < 0f : direction > 0f;

        float distance = Mathf.Abs(samurai.transform.position.x - transform.position.x);
        if (distance > attackRange * 0.8f)
        {
            Vector3 position = transform.position;
            position.x += direction * speed * Time.deltaTime;
            transform.position = position;
        }
        else if (Time.time >= nextAttackTime)
        {
            StartCoroutine(Attack());
        }
    }

    IEnumerator Attack()
    {
        isAttacking = true;
        animator.SetTrigger("Attack");

        yield return new WaitForSeconds(hitDelay);

        if (Vector2.Distance(samurai.transform.position, transform.position) <= attackRange)
        {
            samurai.TakeDamage(damage);
        }

        nextAttackTime = Time.time + attackDelay;
        isAttacking = false;
    }

    public void TakeDamage(int amount)
    {
        if (isDead)
        {
            return;
        }

        StopAllCoroutines();
        isAttacking = false;
        nextAttackTime = Time.time + attackDelay * 0.5f;
        health -= amount;

        if (health <= 0)
        {
            Die();
        }
        else
        {
            animator.SetTrigger("Hurt");
        }
    }

    void Die()
    {
        isDead = true;
        StopAllCoroutines();
        animator.SetBool("Death", true);
        Destroy(gameObject, deathTime);
    }

    void Fall()
    {
        Vector3 position = transform.position;
        float groundY = samurai.groundCheck.position.y + groundOffset;
        position.y = Mathf.MoveTowards(position.y, Mathf.Min(position.y, groundY), fallSpeed * Time.deltaTime);
        transform.position = position;
    }
}