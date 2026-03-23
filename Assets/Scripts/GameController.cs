using UnityEngine;
using TMPro;
using System.IO;

public class GameController : MonoBehaviour
{
    public TMP_Text playerText;
    public TMP_Text scoreText;
    public TMP_Text highScoreText;

    // ===== LAB 5 =====
    public GameConfig gameConfig;

    int score = 0;

    // ===== LAB 6 =====
    string savePath;

    void Start()
    {
        // ===== LAB 6 =====
        savePath = Path.Combine(Application.persistentDataPath, "save.json");
        Debug.Log("Save path: " + savePath);

        // ===== LAB 1 =====
        // playerText.text = "Player: " + GameData.playerName;

        // ===== LAB 2 =====
        playerText.text = "Player: " + GameManager.instance.playerName;

        // ===== LAB 3 =====
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        highScoreText.text = "HighScore: " + highScore;

        // ===== LAB 4 =====
        string jsonPrefs = PlayerPrefs.GetString("PlayerData", "");
        if (!string.IsNullOrEmpty(jsonPrefs))
        {
            PlayerData data = JsonUtility.FromJson<PlayerData>(jsonPrefs);

            playerText.text = "Player: " + data.playerName;
            score = data.score;
            scoreText.text = "Score: " + score;
            highScoreText.text = "HighScore: " + data.highScore;
        }

        // ===== LAB 6 (LOAD FILE) =====
        if (File.Exists(savePath))
        {
            string jsonFile = File.ReadAllText(savePath);
            PlayerData data = JsonUtility.FromJson<PlayerData>(jsonFile);

            playerText.text = "Player: " + data.playerName;
            score = data.score;
            scoreText.text = "Score: " + score;
            highScoreText.text = "HighScore: " + data.highScore;
        }

        // ===== LAB 5 =====
        if (gameConfig != null)
        {
            Debug.Log("Max Score từ Config: " + gameConfig.maxScore);
        }
        else
        {
            Debug.LogWarning("GameConfig chưa được gán!");
        }
    }

    public void AddScore()
    {
        score += 10;

        // ===== LAB 5 (giới hạn score) =====
        if (gameConfig != null && score > gameConfig.maxScore)
        {
            score = gameConfig.maxScore;
        }

        scoreText.text = "Score: " + score;

        // ===== LAB 3 =====
        int highScore = PlayerPrefs.GetInt("HighScore", 0);

        if (score > highScore)
        {
            PlayerPrefs.SetInt("HighScore", score);
            PlayerPrefs.Save();

            highScoreText.text = "HighScore: " + score;
        }
    }

    // ===== LAB 4 =====
    public void SaveData()
    {
        PlayerData data = new PlayerData();

        data.playerName = GameManager.instance.playerName;
        data.score = score;
        data.highScore = PlayerPrefs.GetInt("HighScore", 0);

        string json = JsonUtility.ToJson(data);
        Debug.Log("JSON: " + json);

        PlayerPrefs.SetString("PlayerData", json);
        PlayerPrefs.Save();
    }

    // ===== LAB 6 (SAVE FILE) =====
    public void SaveToFile()
    {
        PlayerData data = new PlayerData();

        data.playerName = GameManager.instance.playerName;
        data.score = score;
        data.highScore = PlayerPrefs.GetInt("HighScore", 0);

        string json = JsonUtility.ToJson(data, true);

        File.WriteAllText(savePath, json);

        Debug.Log("Saved to file!");
    }
}