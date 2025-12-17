using UnityEngine;

public class ChestReward : MonoBehaviour
{
    public AudioClip Jackpot;
    [System.Serializable]
    public class LootItem
    {
        public string itemName;        
        public GameObject lootPrefab;  
        public int minAmount = 1;
        public int maxAmount = 5;
        [Range(1, 100)]
        public int rarityWeight = 50;  // Higher = more common
    }

    [Header("Loot Settings")]
    public LootItem[] lootTable;
    public int minDrops = 1;
    public int maxDrops = 3;
    public float dropForce = 15f;

    private bool opened = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (opened) return;
        if (!other.CompareTag("Player")) return;
        AudioSource.PlayClipAtPoint(Jackpot, transform.position, 1f);

        opened = true;
        SpawnLoot();
        Destroy(gameObject);
    }

    void SpawnLoot()
    {
        int numDrops = Random.Range(minDrops, maxDrops + 1);

        for (int i = 0; i < numDrops; i++)
        {
            LootItem loot = GetWeightedLoot(); 

            int amount = Random.Range(loot.minAmount, loot.maxAmount + 1);

            for (int j = 0; j < amount; j++)
            {
                Vector2 spawnPos = (Vector2)transform.position + Random.insideUnitCircle * 0.5f;
                GameObject item = Instantiate(loot.lootPrefab, spawnPos, Quaternion.identity);

                Rigidbody2D rb = item.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    rb.AddForce(Random.insideUnitCircle * dropForce, ForceMode2D.Impulse);
                }
            }
        }
    }


    LootItem GetWeightedLoot()
    {
        int totalWeight = 0;

        foreach (var item in lootTable)
        {
            totalWeight += item.rarityWeight;
        }

        int randomValue = Random.Range(0, totalWeight);
        int current = 0;

        foreach (var item in lootTable)
        {
            current += item.rarityWeight;
            if (randomValue < current)
                return item;
        }

        return lootTable[0]; // fallback (shouldn't happen)
    }
}
