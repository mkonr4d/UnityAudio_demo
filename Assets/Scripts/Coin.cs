using UnityEngine;

// Wymagamy, ¿eby obiekt mia³ AudioSource (zabezpieczenie przed zapomnieniem)
[RequireComponent(typeof(AudioSource))]
public class Coin : MonoBehaviour
{
    [Header("Animacja")]
    public float rotationSpeed = 180f;

    private AudioSource audioSource;
    private SpriteRenderer visual; // Wygl¹d monety
    private Collider2D col;        // Fizyka monety
    private bool isCollected = false; // Zabezpieczenie przed podwójnym zebraniem

    void Awake()
    {
        // Pobieramy komponenty automatycznie
        audioSource = GetComponent<AudioSource>();
        visual = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    void Update()
    {
        // Krêcimy monet¹ tylko dopóki nie jest zebrana
        if (!isCollected)
        {
            transform.Rotate(rotationSpeed * Time.deltaTime, 0, 0);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isCollected)
        {
            CollectCoin();
        }
    }

    void CollectCoin()
    {
        isCollected = true;

        // 1. Odtwórz dŸwiêk
        if (audioSource != null)
        {
            audioSource.Play();
        }

        // 2. Wy³¹cz wygl¹d i kolizje (moneta znika dla gracza)
        if (visual != null) visual.enabled = false;
        if (col != null) col.enabled = false;

        // 3. Oblicz, ile trwa dŸwiêk, ¿eby wiedzieæ kiedy zniszczyæ obiekt
        float destroyDelay = 0.1f;
        if (audioSource.clip != null)
        {
            destroyDelay = audioSource.clip.length;
        }

        // 4. Zniszcz obiekt dopiero po zakoñczeniu dŸwiêku
        Destroy(gameObject, destroyDelay);
    }
}