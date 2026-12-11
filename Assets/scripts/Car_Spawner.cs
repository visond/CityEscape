using UnityEngine;
using System.Collections;

public class Car_Spawner : MonoBehaviour
{
    public GameObject[] car;
    private Score_manager scoreManager;

    void Start()
    {
        scoreManager = FindFirstObjectByType<Score_manager>();
        if (scoreManager == null) { Debug.LogError("Car_Spawner: Score_manager not found!"); return; }
        if (car == null || car.Length == 0) { Debug.LogError("Car_Spawner: No car prefabs assigned!"); return; }
        StartCoroutine(SpawnCars());
        StartCoroutine(PatternSpawner());
    }

    int GetCarsToSpawn()
    {
        switch (scoreManager.currentLevel)
        {
            case 1: return 1;
            case 2: return 2;
            case 3: return 3;
            case 4: return 4;
            case 5: return 5;
            default: return 1;
        }
    }

    float GetSpawnRate()
    {
        if (scoreManager == null) return 3f;
        switch (scoreManager.currentLevel)
        {
            case 1: return 2.5f;
            case 2: return 2.0f;
            case 3: return 1.2f;
            case 4: return 0.9f;
            case 5: return 0.6f;
            default: return 2.5f;
        }
    }

    float GetCarSpacing()
    {
        switch (scoreManager.currentLevel)
        {
            case 1: return 0f;
            case 2: return 2.5f;
            case 3: return 2.0f;
            case 4: return 1.6f;
            case 5: return 1.3f;
            default: return 2.5f;
        }
    }

    IEnumerator SpawnCars()
    {
        if (scoreManager.currentLevel == 1)
        {
            yield return new WaitForSeconds(1f);
            for (int w = 0; w < 5; w++)
            {
                StartCoroutine(SpawnWave());
                yield return new WaitForSeconds(2.5f);
            }
        }

        while (true)
        {
            yield return new WaitForSeconds(GetSpawnRate());
            StartCoroutine(SpawnWave());

            if (scoreManager != null && scoreManager.currentLevel >= 3)
            {
                yield return new WaitForSeconds(GetSpawnRate() * 0.5f);
                StartCoroutine(SpawnWave());
            }
        }
    }

    IEnumerator SpawnWave()
    {
        if (scoreManager == null) yield break;

        int carsToSpawn = GetCarsToSpawn();
        float spacing = GetCarSpacing();

        float[] xPositions = { -1.5f, -0.75f, 0f, 0.75f, 1.5f };
        ShuffleArray(xPositions);

        for (int i = 0; i < carsToSpawn; i++)
        {
            if (car == null || car.Length == 0) yield break;
            int rand = Random.Range(0, car.Length);
            if (car[rand] == null) continue;

            float yOffset = i * spacing;
            Instantiate(car[rand],
                new Vector3(xPositions[i], transform.position.y + yOffset, transform.position.z),
                Quaternion.identity);

            yield return new WaitForSeconds(0.1f);
        }
    }

    IEnumerator SpawnSquareFormation()
    {
        if (car == null || car.Length == 0) yield break;

        float[,] squarePos = {
            { -0.75f, 0f },
            {  0.75f, 0f },
            { -0.75f, 2f },
            {  0.75f, 2f }
        };

        for (int i = 0; i < 4; i++)
        {
            int rand = Random.Range(0, car.Length);
            if (car[rand] == null) continue;
            Instantiate(car[rand],
                new Vector3(squarePos[i, 0], transform.position.y + squarePos[i, 1], transform.position.z),
                Quaternion.identity);
            yield return new WaitForSeconds(0.05f);
        }
    }

    IEnumerator SpawnDiagonalFormation()
    {
        if (car == null || car.Length == 0) yield break;

        float[] diagX = { -1.5f, -0.75f, 0f, 0.75f, 1.5f };
        float[] diagY = { 0f, 1.2f, 2.4f, 3.6f, 4.8f };

        int count = scoreManager.currentLevel >= 4 ? 5 : 3;

        for (int i = 0; i < count; i++)
        {
            int rand = Random.Range(0, car.Length);
            if (car[rand] == null) continue;
            Instantiate(car[rand],
                new Vector3(diagX[i], transform.position.y + diagY[i], transform.position.z),
                Quaternion.identity);
            yield return new WaitForSeconds(0.05f);
        }
    }

    IEnumerator PatternSpawner()
    {
        while (true)
        {
            if (scoreManager == null) yield break;
            int level = scoreManager.currentLevel;

            if (level < 2)
            {
                yield return new WaitForSeconds(5f);
                continue;
            }

            yield return new WaitForSeconds(GetSpawnRate() * 3f);

            if (level == 2)
            {
                StartCoroutine(SpawnSquareFormation());
            }
            else if (level == 3)
            {
                bool useSquare = Random.value > 0.5f;
                if (useSquare) StartCoroutine(SpawnSquareFormation());
                else StartCoroutine(SpawnDiagonalFormation());
            }
            else
            {
                StartCoroutine(SpawnSquareFormation());
                yield return new WaitForSeconds(1.5f);
                StartCoroutine(SpawnDiagonalFormation());
            }
        }
    }

    void ShuffleArray(float[] array)
    {
        for (int i = array.Length - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            float temp = array[i];
            array[i] = array[j];
            array[j] = temp;
        }
    }

    void OnDestroy()
    {
        StopAllCoroutines();
    }
}