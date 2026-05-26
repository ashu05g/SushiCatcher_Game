using UnityEngine;

public class SushiSpawner : MonoBehaviour
{
    [Header("Sushi Prefabs")]
    public GameObject[] sushiCommon;   // drag 3-4 prefabs here
    public GameObject[] sushiRare;     // drag 1-2 prefabs here
    public GameObject[] sushiDanger;   // drag 2 prefabs here

    [Header("Spawn Settings")]
    public float spawnInterval = 1.5f;
    public float minX = -7f;
    public float maxX = 7f;
    public float spawnY = -9f;

    [Header("Launch Settings")]
    public float minForce = 6f;
    public float maxForce = 12f;

    private float timer;

    void Update()
    {
        // Stop spawning if game is over
        if (GameManager.Instance != null && GameManager.Instance.isGameOver)
            return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnSushi();
            timer = 0f;
        }
    }

    void SpawnSushi()
    {
        float roll = Random.value;
        GameObject[] poolToUse;

        if (roll < 0.70f)
            poolToUse = sushiCommon;
        else if (roll < 0.90f)
            poolToUse = sushiRare;
        else
            poolToUse = sushiDanger;

        // Pick a random prefab from within that pool
        GameObject prefabToSpawn = poolToUse[Random.Range(0, poolToUse.Length)];

        float randomX = Random.Range(minX, maxX);
        Vector3 spawnPos = new Vector3(randomX, spawnY, 0f);

        GameObject sushi = Instantiate(prefabToSpawn, spawnPos, Random.rotation);

        Rigidbody rb = sushi.GetComponent<Rigidbody>();
        if (rb != null)
        {
            float force = Random.Range(minForce, maxForce);
            rb.AddForce(Vector3.up * force, ForceMode.Impulse);
        }
    }
}