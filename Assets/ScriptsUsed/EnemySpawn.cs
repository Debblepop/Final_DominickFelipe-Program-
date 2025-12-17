using UnityEngine;


[System.Serializable]
public class EnemyType
{
    public GameObject prefab;   // enemy prefab
    public float baseWeight = 1f;     // Starting rarity
    public float weightGrowth = 0f;
}
    public class EnemySpawn : MonoBehaviour
{
    [Header("Enemy Types")]
    public EnemyType[] enemyTypes;

    [Header("Spawn Settings")]
    public Transform player;
    public float spawnInterval = 2f;
    public float minSpawnInterval = 0.4f;
    public float spawnBuffer = 2f;
    public float enemyHP;

    [Header("Difficulty Scaling")]
    public float difficultyTimer = 0f;
    public float spawnAcceleration = 0.01f; // lower interval per minute

    private float timer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        difficultyTimer += Time.deltaTime;
        timer += Time.deltaTime;

        float minutes = difficultyTimer / 180f;
        float newInterval = spawnInterval - (minutes * spawnAcceleration);
        spawnInterval = Mathf.Max(newInterval, minSpawnInterval);
        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0f;
        }
    }

    void SpawnEnemy()
    {
        if (player == null) return;

        Camera cam = Camera.main;

        // Get camera boundaries in world space
        Vector3 bottomLeft = cam.ScreenToWorldPoint(new Vector3(0, 0, 0));
        Vector3 topRight = cam.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, 0));

        float minX = bottomLeft.x - spawnBuffer;
        float maxX = topRight.x + spawnBuffer;
        float minY = bottomLeft.y - spawnBuffer;
        float maxY = topRight.y + spawnBuffer;

        Vector2 spawnPos = Vector2.zero;

        // Pick random side of the screen to spawn from
        int side = Random.Range(0, 4);
        switch (side)
        {
            case 0: // Left
                spawnPos = new Vector2(minX, Random.Range(minY, maxY));
                break;
            case 1: // Right
                spawnPos = new Vector2(maxX, Random.Range(minY, maxY));
                break;
            case 2: // Top
                spawnPos = new Vector2(Random.Range(minX, maxX), maxY);
                break;
            case 3: // Bottom
                spawnPos = new Vector2(Random.Range(minX, maxX), minY);
                break;
        }


        GameObject enemyPrefab = ChooseEnemyByWeight();

        GameObject enemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);

        EnemyBrain followScript = enemy.GetComponent<EnemyBrain>();
        if (followScript != null)
            followScript.player = player;
    }

    GameObject ChooseEnemyByWeight()
    {
        float minutes = difficultyTimer / 60f;

        // Total scaled weight
        float totalWeight = 0f;

        foreach (EnemyType type in enemyTypes)
        {
            totalWeight += type.baseWeight + (type.weightGrowth * minutes);
        }

        float randomValue = Random.Range(0f, totalWeight);
        float cumulative = 0f;

        foreach (EnemyType type in enemyTypes)
        {
            cumulative += type.baseWeight + (type.weightGrowth * minutes);

            if (randomValue <= cumulative)
                return type.prefab;
        }

        return enemyTypes[0].prefab;
    }
}
