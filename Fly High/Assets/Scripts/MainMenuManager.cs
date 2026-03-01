using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private GameObject mainMenuUI;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject highScoresPanel;

    public void Start()
    {
        /*PlayerPrefs.DeleteKey("HighScores");
        PlayerPrefs.Save();

        string json = PlayerPrefs.GetString("HighScores", "{}");
        Debug.Log("HighScores JSON: " + json);
        */
    }
    public void StartGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void OpenSettings()
    {
        mainMenuUI.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        mainMenuUI.SetActive(true);
    }

    public void ShowHighScores()
    {
        mainMenuUI.SetActive(false);
        highScoresPanel.SetActive(true);
    }

    public void CloseHighScores()
    {
        highScoresPanel.SetActive(false);
        mainMenuUI.SetActive(true);
    }
}