using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game Settings")]
    [SerializeField] private float roundDuration = 60f;
    [SerializeField] private float hazardTimePenalty = 5f;
    [SerializeField] private int scorePerOrb = 1;

    [Header("Audio")]
    [SerializeField] private AudioClip collectSound;
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private AudioClip gameOverSound;

    private AudioSource audioSource;
    private int currentScore = 0;
    private float timeRemaining;
    private bool isGameActive = false;
    private bool isGameOver = false;
    private int personalBest = 0;

    public int CurrentScore => currentScore;
    public float TimeRemaining => timeRemaining;
    public bool IsGameActive => isGameActive;
    public bool IsGameOver => isGameOver;
    public int PersonalBest => personalBest;

    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // Load personal best
        personalBest = PlayerPrefs.GetInt("PersonalBest", 0);
    }

    private void Start()
    {
        // Game starts paused, waiting for player to press Start
        timeRemaining = roundDuration;
        UpdateUI();
    }

    private void Update()
    {
        if (isGameActive && !isGameOver)
        {
            // Count down timer
            timeRemaining -= Time.deltaTime;

            if (timeRemaining <= 0f)
            {
                timeRemaining = 0f;
                EndGame();
            }

            UpdateUI();
        }
    }

    public void StartGame()
    {
        currentScore = 0;
        timeRemaining = roundDuration;
        isGameActive = true;
        isGameOver = false;

        UpdateUI();
        UIManager.Instance.HideMainMenu();
        UIManager.Instance.HideGameOverPanel();

        // Notify spawner to start
        if (Spawner.Instance != null)
        {
            Spawner.Instance.StartSpawning();
        }
    }

    public void CollectOrb()
    {
        if (!isGameActive || isGameOver) return;

        currentScore += scorePerOrb;
        PlaySound(collectSound);
        UpdateUI();
    }

    public void HitByHazard()
    {
        if (!isGameActive || isGameOver) return;

        timeRemaining -= hazardTimePenalty;
        if (timeRemaining < 0f)
        {
            timeRemaining = 0f;
        }

        PlaySound(hitSound);
        UpdateUI();

        // Optional: Screen shake
        if (Camera.main != null)
        {
            StartCoroutine(CameraShake());
        }
    }

    private void EndGame()
    {
        isGameActive = false;
        isGameOver = true;

        // Stop spawner
        if (Spawner.Instance != null)
        {
            Spawner.Instance.StopSpawning();
        }

        // Check for personal best
        if (currentScore > personalBest)
        {
            personalBest = currentScore;
            PlayerPrefs.SetInt("PersonalBest", personalBest);
            PlayerPrefs.Save();
        }

        PlaySound(gameOverSound);
        UIManager.Instance.ShowGameOverPanel(currentScore, personalBest);
    }

    private void UpdateUI()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateScore(currentScore);
            UIManager.Instance.UpdateTimer(timeRemaining);
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    public void RestartGame()
    {
        // Clear all spawned objects
        if (Spawner.Instance != null)
        {
            Spawner.Instance.ClearAllSpawned();
        }

        StartGame();
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    private System.Collections.IEnumerator CameraShake()
    {
        Vector3 originalPos = Camera.main.transform.position;
        float duration = 0.15f;
        float magnitude = 0.1f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            Camera.main.transform.position = new Vector3(originalPos.x + x, originalPos.y + y, originalPos.z);

            elapsed += Time.deltaTime;
            yield return null;
        }

        Camera.main.transform.position = originalPos;
    }
}

