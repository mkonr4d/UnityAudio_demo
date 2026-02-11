using UnityEngine;
using UnityEngine.SceneManagement; // Potrzebne do restartu
using System.Collections; // Potrzebne do odliczania czasu (IEnumerator)

[RequireComponent(typeof(AudioSource))]
public class Killer : MonoBehaviour
{
    [Header("Ustawienia")]
    public GameObject gameOverUI; // Tu przypniesz napis "The End"

    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Sprawdzamy czy wpad³ w nas Gracz
        if (other.CompareTag("Player"))
        {
            // Uruchamiamy sekwencjê œmierci (Korutynê)
            StartCoroutine(DeathSequence(other.gameObject));
        }
    }

    // Specjalna funkcja, która potrafi "czekaæ"
    IEnumerator DeathSequence(GameObject player)
    {
        // 1. Zagraj dŸwiêk
        audioSource.Play();

        // 2. Poka¿ napis "THE END"
        if (gameOverUI != null)
        {
            gameOverUI.SetActive(true);
        }

        // 3. Ukryj gracza (wy³¹czamy mu wygl¹d i ruch, ale nie niszczymy obiektu od razu)
        // Wy³¹czamy Sprite (zniknie)
        player.GetComponent<SpriteRenderer>().enabled = false;
        // Wy³¹czamy Ruch (stanie w miejscu)
        player.GetComponent<PlayerMovement>().enabled = false;
        // Wy³¹czamy Kolizje (¿eby nie móg³ zebraæ nic wiêcej)
        player.GetComponent<Collider2D>().enabled = false;
        // Wy³¹czamy "ogon" (Trail), jeœli go ma
        TrailRenderer trail = player.GetComponent<TrailRenderer>();
        if (trail != null) trail.enabled = false;

        // Wy³¹czamy œwiecenie (Glow), jeœli je ma
        // (Zak³adamy, ¿e particles s¹ dzieckiem gracza)
        ParticleSystem[] particles = player.GetComponentsInChildren<ParticleSystem>();
        foreach (var p in particles) p.Stop();

        // 4. Czekaj 2 sekundy
        yield return new WaitForSeconds(2f);

        // 5. Restartuj Scenê
        // Pobieramy nazwê aktywnej sceny i ³adujemy j¹ od nowa
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}