using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_InputField nameInputField;
    [SerializeField] private Button saveButton;

    private void Start()
    {
        // Hook up button
        saveButton.onClick.AddListener(OnSaveScoreClicked);
    }

    public void Show(int finalScore)
    {
        //Time.timeScale = 0f; // pause the game
        gameObject.SetActive(true);
        scoreText.text = "Your CurrentScore: " + finalScore;
    }

    private void OnSaveScoreClicked()
    {
        string playerName = string.IsNullOrEmpty(nameInputField.text) ? "Player" : nameInputField.text;
        int finalScore = GameManager.Instance.CurrentScore; // or GetScore() if you added that

        HighScoreManager.Instance.SaveNewScore(playerName, finalScore);
        Debug.Log($"Saved {finalScore} for {playerName}");

        // After saving, go straight to Main Menu
        Time.timeScale = 1f; // resume before switching scenes
        SceneManager.LoadScene("MainMenu");

    }
}