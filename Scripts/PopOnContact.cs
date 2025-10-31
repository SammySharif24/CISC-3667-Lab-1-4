using UnityEngine;

public class PopOnContact : MonoBehaviour
{
    public AudioClip popSound;
    public AudioClip clankSound;
    private AudioSource audioSource;
    private GameManager gameManager;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        // Use the modern API to find the GameManager
        gameManager = Object.FindFirstObjectByType<GameManager>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Balloon"))
        {
            // Play pop sound if available
            if (audioSource != null && popSound != null)
            {
                Debug.Log("Play pop sound");
                audioSource.PlayOneShot(popSound);
            }

            // Let the balloon handle its own pop logic
            BalloonGrowth balloon = other.GetComponent<BalloonGrowth>();
            if (balloon != null)
                Debug.Log("Balloon popped");
            balloon.Pop();

            // Destroy the pin
            Destroy(gameObject, 2f);
        }

        if (other.CompareTag("Metal"))
        {
            // Play pop sound if available
            if (audioSource != null && clankSound != null)
            {
                Debug.Log("Play clank sound");
                audioSource.PlayOneShot(clankSound);
            }

            // Destroy the pin
            Destroy(gameObject, 0.25f);
        }
    }
}
