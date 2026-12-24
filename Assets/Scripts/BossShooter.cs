using System.Collections;
using UnityEngine;

public class BossShooter : MonoBehaviour
{
    public Samurai samurai;
    public Boss boss;
    public BossProjectile projectilePrefab;
    public Transform firePoint;
    public GameObject attackEffect;
    public float firstDelay = 1f;
    public float castTime = 0.4f;
    public float mimicAttackDelay = 2.5f;
    public float skeletonAttackDelay = 1.2f;
    public float skeletonSpeedMultiplier = 1.4f;

    void Start()
    {
        StartCoroutine(AttackLoop());
    }

    void Update()
    {
        if (!FightEnded() && !boss.IsTransitioning)
        {
            boss.Face(DirectionToSamurai());
        }
    }

    bool FightEnded()
    {
        return samurai.samuraiHealth <= 0 || boss.IsDead;
    }

    float DirectionToSamurai()
    {
        return samurai.transform.position.x < transform.position.x ? -1f : 1f;
    }

    IEnumerator AttackLoop()
    {
        yield return null;

        while (!samurai.uimanager.inGamePanel.activeSelf)
        {
            yield return null;
        }

        yield return new WaitForSeconds(firstDelay);

        while (!FightEnded())
        {
            if (boss.IsTransitioning)
            {
                yield return null;
                continue;
            }

            boss.PlayAttack();

            yield return new WaitForSeconds(castTime);

            if (FightEnded())
            {
                yield break;
            }

            if (!boss.IsTransitioning)
            {
                Shoot();
            }

            yield return new WaitForSeconds(boss.Phase == 1 ? mimicAttackDelay : skeletonAttackDelay);
        }
    }

    void Shoot()
    {
        PlayAttackEffect();

        BossProjectile projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        projectile.Launch(DirectionToSamurai(), boss.Phase == 1 ? 1f : skeletonSpeedMultiplier);
    }

    void PlayAttackEffect()
    {
        if (attackEffect == null)
        {
            return;
        }

        attackEffect.transform.rotation = Quaternion.Euler(0f, DirectionToSamurai() > 0f ? 0f : 180f, 0f);
        attackEffect.SetActive(false);
        attackEffect.SetActive(true);
    }
}