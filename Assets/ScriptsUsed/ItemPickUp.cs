using UnityEngine;

public class ItemPickUp : MonoBehaviour
{
    public int amount = 1;
    public AudioClip pickupSound;
    public int ItemXP;

    private void OnTriggerEnter2D (Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerXPScript playerXP = other.GetComponent<PlayerXPScript>();
            
            playerXP.AddXP(ItemXP);
            

            AudioSource.PlayClipAtPoint(pickupSound, transform.position, 1f);
            Destroy(gameObject);

        }


    }
}
