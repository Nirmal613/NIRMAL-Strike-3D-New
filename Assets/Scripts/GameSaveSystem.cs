using UnityEngine;

public class GameSaveSystem : MonoBehaviour
{
    public static GameSaveSystem Instance;

    public int playerLevel = 1;
    public int totalScore = 0;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadGame();
    }

    public void SaveGame()
    {
        PlayerPrefs.SetInt("NS3D_LEVEL", playerLevel);
        PlayerPrefs.SetInt("NS3D_SCORE", totalScore);

        PlayerPrefs.Save();

        Debug.Log("GAME SAVED!");
    }

    public void LoadGame()
    {
        playerLevel = PlayerPrefs.GetInt("NS3D_LEVEL", 1);
        totalScore = PlayerPrefs.GetInt("NS3D_SCORE", 0);
    }

    public void ResetGame()
    {
        PlayerPrefs.DeleteKey("NS3D_LEVEL");
        PlayerPrefs.DeleteKey("NS3D_SCORE");

        playerLevel = 1;
        totalScore = 0;

        SaveGame();
    }
}
