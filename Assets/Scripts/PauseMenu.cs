
using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    private bool isPaused = false;

    private Rect pauseButton;
    private Rect resumeButton;
    private Rect restartButton;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    void OnGUI()
    {
        float w = Screen.width;
        float h = Screen.height;

        GUI.skin.button.fontSize = Mathf.Max(18, (int)(h * 0.025f));

        pauseButton = new Rect(w - 130, 20, 110, 50);

        if (!isPaused)
        {
            if (GUI.Button(pauseButton, "PAUSE"))
            {
                PauseGame();
            }
        }
        else
        {
            GUI.Box(
                new Rect(w / 2 - 180, h / 2 - 170, 360, 340),
                "GAME PAUSED"
            );

            resumeButton = new Rect(
                w / 2 - 120, h / 2 - 90, 240, 60
            );

            if (GUI.Button(resumeButton, "RESUME"))
            {
                ResumeGame();
            }

            restartButton = new Rect(
                w / 2 - 120, h / 2 + 10, 240, 60
            );

            if (GUI.Button(restartButton, "RESTART"))
            {
                ResumeGame();

                if (GameManager.Instance != null)
                {
                    GameManager.Instance.SendMessage(
                        "RestartGame",
                        SendMessageOptions.DontRequireReceiver
                    );
                }
            }

            if (GUI.Button(
                new Rect(w / 2 - 120, h / 2 + 90, 240, 50),
                "RESUME GAME"
            ))
            {
                ResumeGame();
            }
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
    }

    public void TogglePause()
    {
        if (isPaused)
            ResumeGame();
        else
            PauseGame();
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
