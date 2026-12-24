using System.Collections;
using UnityEngine;

public class MinionSpawner : MonoBehaviour
{
    public Minion minionPrefab;
    public Samurai samurai;
    public Boss boss;
    public Transform spawnPoint;
    public float firstDelay = 5f;
    public float spawnDelay = 8f;
    public int maxMinions = 2;

    void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        yield return null;

        while (!samurai.uimanager.inGamePanel.activeSelf)
        {
            yield return null;
        }

        yield return new WaitForSeconds(firstDelay);

        while (samurai.samuraiHealth > 0 && !boss.IsDead)
        {
            if (Minion.All.Count < maxMinions)
            {
                Minion minion = Instantiate(minionPrefab, spawnPoint.position, Quaternion.identity);
                minion.Setup(samurai, boss);
            }

            yield return new WaitForSeconds(spawnDelay);
        }
    }
}