using UnityEngine;

public class BulletScript : MonoBehaviour
{
    public float timeToLiveBullets = 2f;
    public int bulletDamage = 25;
    void Start()
    {
        Destroy(gameObject, timeToLiveBullets);
    }
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        EnemyBrain enemy = collision.collider.GetComponent<EnemyBrain>();
        if (enemy != null)
        {
            enemy.enemyHP -= bulletDamage; // Reduce HP
            Destroy(gameObject);     // Remove bullet
        }
    }
}

