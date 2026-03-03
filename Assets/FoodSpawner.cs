using UnityEngine;

public class FoodSpawner : MonoBehaviour
{
    public GameObject[] healthyFoods;
    public GameObject[] unhealthyFoods;
    public float spawnInterval = 1.5f;
    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnFood();
            timer = 0f;
        }
    }

    void SpawnFood()
    {
        float randomX = Random.Range(-4f, 4f);
        Vector3 spawnPos = new Vector3(randomX, 7f, 0f);

        bool spawnHealthy = Random.value > 0.5f;

        if (spawnHealthy && healthyFoods.Length > 0)
        {
            int randomIndex = Random.Range(0, healthyFoods.Length);
            Instantiate(healthyFoods[randomIndex], spawnPos, Quaternion.identity);
        }
        else if (unhealthyFoods.Length > 0)
        {
            int randomIndex = Random.Range(0, unhealthyFoods.Length);
            Instantiate(unhealthyFoods[randomIndex], spawnPos, Quaternion.identity);
        }
    }
}