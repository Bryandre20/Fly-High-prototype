using UnityEngine;
using System.Collections.Generic;

public class HighScoreManager : MonoBehaviour
{
    public static HighScoreManager Instance { get; private set; }

    private const int maxScores = 5;
    private const string scoreKeyPrefix = "HighScore_";

    [System.Serializable]
    public class HighScoreEntry
    {
        public string playerName;
        public int CurrentScore;

        public HighScoreEntry(string name, int CurrentScore)
        {
            this.playerName = name;
            this.CurrentScore = CurrentScore;
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject); // Survives scene changes
    }

    public void SaveNewScore(string playerName, int newScore)
    {
        List<HighScoreEntry> scores = LoadScores();
        scores.Add(new HighScoreEntry(playerName, newScore));
        scores.Sort((a, b) => b.CurrentScore.CompareTo(a.CurrentScore)); // highest first

        if (scores.Count > maxScores)
            scores.RemoveAt(scores.Count - 1);

		HighScoreList wrapper = new HighScoreList(scores);
		// Save the whole list as JSON
		string json = JsonUtility.ToJson(new HighScoreList(scores));
        PlayerPrefs.SetString("HighScores", json);
        PlayerPrefs.Save();

    }

    public List<HighScoreEntry> LoadScores()
    {
        if (!PlayerPrefs.HasKey("HighScores"))
            return new List<HighScoreEntry>();

        string json = PlayerPrefs.GetString("HighScores");
        HighScoreList wrapper = JsonUtility.FromJson<HighScoreList>(json);
		return wrapper != null && wrapper.scores != null ? wrapper.scores : new List<HighScoreEntry>();
	}


	[System.Serializable]
    private class HighScoreList
    {
        public List<HighScoreEntry> scores;
        public HighScoreList(List<HighScoreEntry> scores) { this.scores = scores; }
    }


}