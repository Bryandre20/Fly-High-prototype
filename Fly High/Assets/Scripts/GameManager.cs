using DG.Tweening;
using TMPro;
using UnityEngine;
using System.Collections;
using UnityEngine.UIElements;


public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public TMP_Text scoreText; // Or TMP_Text if using TextMeshPro
    public GameObject floatingScorePrefab;
    public Transform canvasTransform; // Your UI canvas
    public Transform playerTransform; // Reference to the player
    public enum GameState { Playing, Paused, GameOver }
    public GameState CurrentState { get; private set; } = GameState.Playing;
    public AudioSource backgroundMusic;



    public int CurrentScore { get; private set; }

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        UpdateScoreUI();
    }

    void Update()
    {
        //
    }

    public void AddScore(int points)
    {
        CurrentScore += points;
        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + CurrentScore;

        // Punch scale
        scoreText.transform.DOPunchScale(Vector3.one * 0.2f, 0.3f, 5, 1);

        // Flash color
        scoreText.DOColor(Color.yellow, 0.15f).OnComplete(() =>
            scoreText.DOColor(Color.white, 0.15f));

    }

    public void ShowFloatingScore(int points)
    {
        Vector3 screenPos = Camera.main.WorldToScreenPoint(playerTransform.position);
        Vector3 offset = new Vector3(0, 50f, 0); // Optional vertical offset

        GameObject popup = Instantiate(floatingScorePrefab, canvasTransform);
        popup.transform.position = screenPos + offset;

        popup.GetComponent<FloatingScore>().SetText("+" + points);
    }

    [SerializeField] private GameOverUI gameOverUI;
    public void EndGame()
    {
        backgroundMusic.Stop();
       int finalScore = CurrentScore;
       // Show panel first
       gameOverUI.Show(finalScore);
       Debug.Log($"GameManager.Instance: {GameManager.Instance}");
       Debug.Log($"HighScoreManager.Instance: {HighScoreManager.Instance}");
       Debug.Log($"CurrentScore: {CurrentScore}");

       CurrentState = GameState.GameOver;
       Canvas.ForceUpdateCanvases();

       // THEN pause the game
       Time.timeScale = 0f;

       Debug.Log("Game Over triggered");
    }
}