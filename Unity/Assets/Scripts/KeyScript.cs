using UnityEngine;

public class KeyScript : MonoBehaviour
{
    [SerializeField] private string keyID = "Red Key";

    private void Start()
    {
        // Destroy if already picked up
        if (GameManager.Instance != null && GameManager.Instance.HasKey(keyID))
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.CollectKey(keyID);
        }

        Destroy(gameObject);
    }
}
