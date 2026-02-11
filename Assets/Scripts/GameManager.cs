using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;

public class GameManager : MonoBehaviour
{
    [Header("Ustawienia")]
    [Tooltip("Czas w sekundach przed zmian¹ sceny (¿eby dŸwiêk zd¹¿y³ wybrzmieæ)")]
    public float sceneLoadDelay = 0.5f; // <--- Tuta zmienna, która pojawi siê w Inspectorze

    [Header("Referencje UI")]
    public GameObject pauseMenuPanel;

    [Header("Audio - Mixer")]
    public AudioMixer mainMixer;

    [Header("Audio - SFX")]
    public AudioSource sfxSource;
    public AudioClip clickSound;

    // Nazwy parametrów w Audio Mixerze
    private const string MIXER_MUSIC = "MusicVol";
    private const string MIXER_SFX = "SFXVol";
    private const string MIXER_UI = "UIVol";

    private bool isPaused = false;

    void Start()
    {
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    public void PauseGame()
    {
        pauseMenuPanel.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }

    public void ResumeGame()
    {
        pauseMenuPanel.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }

    public void LoadMainMenu()
    {
        StartCoroutine(LoadMenuRoutine());
    }

    IEnumerator LoadMenuRoutine()
    {
        // 1. Wznawiamy czas
        Time.timeScale = 1f;
        isPaused = false;

        // 2. Gramy dŸwiêk
        if (sfxSource != null && clickSound != null)
        {
            sfxSource.PlayOneShot(clickSound);
        }

        // 3. Czekamy tyle sekund, ile ustawisz w Inspectorze
        yield return new WaitForSecondsRealtime(sceneLoadDelay);

        // 4. £adujemy scenê
        SceneManager.LoadScene("Menu");
    }

    // --- FUNKCJE SUWAKÓW ---

    public void SetMusicVolume(float volume)
    {
        mainMixer.SetFloat(MIXER_MUSIC, volume);
    }

    public void SetSFXVolume(float volume)
    {
        mainMixer.SetFloat(MIXER_SFX, volume);
    }

    public void SetUIVolume(float volume)
    {
        mainMixer.SetFloat(MIXER_UI, volume);
    }
}