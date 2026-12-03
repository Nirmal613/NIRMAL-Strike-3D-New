using UnityEngine;
using UnityEngine.SceneManagement;

public class NirmalPrototypeGameManager : MonoBehaviour
{
    public static NirmalPrototypeGameManager Instance;
    public int targetKills = 3;
    public int kills;
    bool ended;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    public void RegisterKill()
    {
        if (ended) return;
        kills++;
        if (kills >= targetKills) EndMission();
    }

    void EndMission()
    {
        ended = true;
        Debug.Log("MISSION COMPLETE!");
    }

    void OnGUI()
    {
        GUI.Label(new Rect(15, 15, 250, 35), "NIRMAL STRIKE 3D");
        GUI.Label(new Rect(15, 45, 250, 35), "KILLS: " + kills + "/" + targetKills);
        if (ended)
        {
            GUI.Label(new Rect(Screen.width / 2 - 90, 70, 220, 45), "MISSION COMPLETE!");
            if (GUI.Button(new Rect(Screen.width / 2 - 60, 120, 120, 45), "RESTART"))
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        if (GUI.Button(new Rect(Screen.width - 115, Screen.height - 75, 100, 55), "FIRE"))
        {
            NirmalPrototypePlayer player = FindObjectOfType<NirmalPrototypePlayer>();
            if (player != null) player.Shoot();
        }
    }
}
