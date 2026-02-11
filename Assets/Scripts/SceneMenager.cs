using System.Collections; // <--- Wa¿ne dla opóŸnienia
using UnityEngine;
using UnityEngine.SceneManagement;

public class MySceneLoader : MonoBehaviour
{
    [Header("Konfiguracja Sceny")]
    [Tooltip("Nazwa sceny do wczytania (np. Game)")]
    public string sceneToLoad;

    [Header("Ustawienia Audio")]
    [Tooltip("Czas w sekundach przed zmian¹ sceny")]
    public float delay = 0.5f; // OpóŸnienie, które ustawisz w Inspectorze

    public AudioSource audioSource; // ród³o dŸwiêku
    public AudioClip clickSound;    // Plik dŸwiêkowy

    // Tê funkcjê masz przypisan¹ do przycisku "GRAJ"
    public void PlayGame()
    {
        StartCoroutine(LoadSceneWithDelay());
    }

    // Tê funkcjê masz przypisan¹ do przycisku "WYJŒCIE"
    public void QuitGame()
    {
        StartCoroutine(QuitWithDelay());
    }

    // Logika wczytywania gry z opóŸnieniem
    IEnumerator LoadSceneWithDelay()
    {
        // 1. Zagraj dŸwiêk
        PlaySound();

        // 2. Czekaj (u¿ywamy Realtime na wszelki wypadek)
        yield return new WaitForSecondsRealtime(delay);

        // 3. Wczytaj scenê
        if (!string.IsNullOrEmpty(sceneToLoad))
        {
            SceneManager.LoadScene(sceneToLoad);
        }
        else
        {
            Debug.LogError("Nie wpisa³eœ nazwy sceny w polu Scene To Load!");
        }
    }

    // Logika wychodzenia z opóŸnieniem (¿eby te¿ kliknê³o przed zamkniêciem)
    IEnumerator QuitWithDelay()
    {
        PlaySound();
        yield return new WaitForSecondsRealtime(delay);

        Debug.Log("Zamykanie gry...");
        Application.Quit();
    }

    // Funkcja pomocnicza, ¿eby nie pisaæ tego samego dwa razy
    void PlaySound()
    {
        if (audioSource != null && clickSound != null)
        {
            audioSource.PlayOneShot(clickSound);
        }
    }
}