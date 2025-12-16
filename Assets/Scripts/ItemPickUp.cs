using UnityEngine;

public class ItemPickUp : MonoBehaviour
{
    public string itemName;
    public int amount = 1;
    public AudioClip pickupSound;

    private void OnTriggerEnter2D (Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            AudioSource.PlayClipAtPoint(pickupSound, transform.position, 1f);
            Destroy(gameObject);
        }
    }
}
