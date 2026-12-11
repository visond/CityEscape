using UnityEngine;
using System.Collections;

public class Coin_Spawner : MonoBehaviour
{
    public GameObject coin;
    private Score_manager scoreManager;

    void Start()
    {
        scoreManager = FindObjectOfType<Score_manager>();
        if (scoreManager == null) { Debug.LogError("Coin_Spawner: Score_manager not found!"); return; }
        if (coin == null) { Debug.LogError("Coin_Spawner: coin prefab not assigned!"); return; }
        StartCoroutine(CoinSpawner());
    }

    int GetCoinsToSpawn()
    {
        switch (scoreManager.currentLevel)
        {
            case 2: return 2;
            case 3: return 3;
            case 4: return 4;
            case 5: return 5;
            default: return 0;
        }
    }

    float GetSpawnRate()
    {
        if (scoreManager == null) return 4f;
        switch (scoreManager.currentLevel)
        {
            case 2: return 4f;
            case 3: return 3.5f;
            case 4: return 3f;
            case 5: return 2.5f;
            default: return 4f;
        }
    }

    IEnumerator CoinSpawner()
    {
        while (true)
        {
            yield return new WaitForSeconds(GetSpawnRate());
            StartCoroutine(SpawnCoinRow());
        }
    }

    IEnumerator SpawnCoinRow()
    {
        if (scoreManager == null) yield break;
        if (scoreManager.currentLevel < 2) yield break;
        if (coin == null) yield break;

        int coinsToSpawn = GetCoinsToSpawn();

        // Coins spawn in a LINE (same X, different Y) = collectible trail
        float xPos = Random.Range(-1.5f, 1.5f);
        float coinSpacing = 0.6f; // gap between each coin in the trail

        for (int i = 0; i < coinsToSpawn; i++)
        {
            float yOffset = i * coinSpacing;
            Instantiate(coin,
                new Vector3(xPos, transform.position.y + yOffset, transform.position.z),
                Quaternion.identity);

            yield return new WaitForSeconds(0.1f); // slight delay for trail effect
        }
    }

    void OnDestroy()
    {
        StopAllCoroutines();
    }
}