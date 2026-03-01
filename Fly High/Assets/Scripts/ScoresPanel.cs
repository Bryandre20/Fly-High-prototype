using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class HighScoresDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI[] scoreTexts;

    void OnEnable()
    {
        DisplayScores();
    }

    public void DisplayScores()
    {
        List<HighScoreManager.HighScoreEntry> scores = HighScoreManager.Instance.LoadScores();

        for (int i = 0; i < scoreTexts.Length; i++)
        {
            if (i < scores.Count)
            {
                var entry = scores[i];
                scoreTexts[i].text = $"{i + 1}. {entry.playerName} - {entry.CurrentScore}";
            }
            else
            {
                scoreTexts[i].text = $"{i + 1}. ---";
            }
        }
        foreach (var entry in scores)
        {
            Debug.Log($"Loaded: {entry.playerName} - {entry.CurrentScore}");
        }


    }
}