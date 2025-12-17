using UnityEngine;

public class EnemyBrain : MonoBehaviour
{
    public Transform player;      
    public float moveSpeed = 2f;
    public int enemyHP;
    public int scoreValue;
    public int enemyDmg;
    public float despawnDistance = 15f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null) return;


        Vector2 direction = (player.position - transform.position).normalized;
        transform.position += (Vector3)direction * moveSpeed * Time.deltaTime;

        
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer > despawnDistance)
        {
            Destroy(gameObject);
        }

        if (enemyHP == 0)
        {
            GameManager.Instance.AddRunScore(scoreValue);

            PlayerXPScript playerXP = player.GetComponent<PlayerXPScript>();
            if (playerXP != null)
                playerXP.AddXP(scoreValue);

            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerXPScript playerHP = player.GetComponent<PlayerXPScript>();
            if (playerHP != null)
            {
                playerHP.currentHP -= enemyDmg;
            }
        }
    }
}
