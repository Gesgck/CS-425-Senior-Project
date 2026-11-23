using UnityEngine;

public class LockedDoorScript : MonoBehaviour
{
    [SerializeField] private string requiredKeyID = "Red Key";

    private void Start()
    {
        // Stay open across scene reloads if the player already got the key
        if (GameManager.Instance != null && GameManager.Instance.HasKey(requiredKeyID))
        {
            Unlock();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        TryOpen(collision.gameObject);
    }

    private void TryOpen(GameObject other)
    {
        if (!other.CompareTag("Player")) 
            return;

        if (GameManager.Instance != null && GameManager.Instance.HasKey(requiredKeyID))
        {
            Unlock();
        }
    }

    private void Unlock()
    {
            gameObject.SetActive(false);
    }
}
