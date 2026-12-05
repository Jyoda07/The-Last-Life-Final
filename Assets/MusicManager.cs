using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    private static MusicManager instance;

    [Header("Audio Source")]
    public AudioSource audioSource;

    [Header("Music Tracks per Scene")]
    public AudioClip GameMusic;           // For MainMenu and StartPhase
    public AudioClip Phase1Obstacle;
    public AudioClip Phase1Puzzle;
    public AudioClip Phase2Obstacle;
    public AudioClip Phase2Puzzle;
    public AudioClip Phase3Puzzle;
    public AudioClip LoadingScreen;


    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        AudioClip newClip = null;

        switch (scene.name)
        {
            case "MainMenu":
            case "StartPhase":
                newClip = GameMusic;
                break;
            case "Phase1Obstacle":
                newClip = Phase1Obstacle;
                break;
            case "Phase1Puzzle":
                newClip = Phase1Puzzle;
                break;
            case "Phase2Obstacle":
                newClip = Phase2Obstacle;
                break;
            case "Phase2Puzzle":
                newClip = Phase2Puzzle;
                break;
            case "Phase3Puzzle":
                newClip = Phase3Puzzle;
                break;
            case "LoadingScreen":
                newClip = LoadingScreen;
                break;
            default:
                Debug.LogWarning("No music assigned for this scene: " + scene.name);
                break;
        }

        // Only switch tracks if a different clip is requested
        if (newClip != null)
        {
            if (audioSource.clip != newClip)
            {
                audioSource.clip = newClip;
                audioSource.Play();
            }
        }
        else
        {
            audioSource.Stop();
        }
    }
}