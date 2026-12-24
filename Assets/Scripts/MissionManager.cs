
using UnityEngine;

public class MissionManager : MonoBehaviour
{
    public static MissionManager Instance;

    [System.Serializable]
    public class Mission
    {
        public string missionName;
        public int targetKills;
        public float timeLimit;
        public int reward;
    }

    [Header("30 Missions")]
    public Mission[] missions = new Mission[]
    {
        new Mission { missionName="First Strike", targetKills=3, timeLimit=120, reward=100 },
        new Mission { missionName="Enemy Camp", targetKills=5, timeLimit=150, reward=200 },
        new Mission { missionName="Desert Attack", targetKills=8, timeLimit=180, reward=300 },
        new Mission { missionName="Rescue Operation", targetKills=10, timeLimit=200, reward=400 },
        new Mission { missionName="Night Hunter", targetKills=12, timeLimit=220, reward=500 },
        new Mission { missionName="Army Base", targetKills=15, timeLimit=240, reward=600 },
        new Mission { missionName="Sniper Challenge", targetKills=18, timeLimit=260, reward=700 },
        new Mission { missionName="Jungle Warfare", targetKills=20, timeLimit=280, reward=800 },
        new Mission { missionName="Counter Attack", targetKills=22, timeLimit=300, reward=900 },
        new Mission { missionName="Deadly Zone", targetKills=25, timeLimit=320, reward=1000 },
        new Mission { missionName="City Assault", targetKills=28, timeLimit=340, reward=1100 },
        new Mission { missionName="Secret Mission", targetKills=30, timeLimit=360, reward=1200 },
        new Mission { missionName="War Zone", targetKills=35, timeLimit=380, reward=1300 },
        new Mission { missionName="Enemy Commander", targetKills=40, timeLimit=400, reward=1400 },
        new Mission { missionName="Operation Thunder", targetKills=45, timeLimit=420, reward=1500 },
        new Mission { missionName="Survival Battle", targetKills=50, timeLimit=450, reward=1600 },
        new Mission { missionName="Special Forces", targetKills=55, timeLimit=480, reward=1700 },
        new Mission { missionName="Final Assault", targetKills=60, timeLimit=500, reward=1800 },
        new Mission { missionName="Last Stand", targetKills=70, timeLimit=540, reward=1900 },
        new Mission { missionName="Ultimate War", targetKills=100, timeLimit=600, reward=5000 },

        new Mission { missionName="Blood Revenge", targetKills=110, timeLimit=620, reward=5500 },
        new Mission { missionName="War Machine", targetKills=120, timeLimit=640, reward=6000 },
        new Mission { missionName="Black Operations", targetKills=130, timeLimit=660, reward=6500 },
        new Mission { missionName="Desert Storm", targetKills=140, timeLimit=680, reward=7000 },
        new Mission { missionName="Ghost Hunter", targetKills=150, timeLimit=700, reward=7500 },
        new Mission { missionName="Commando Strike", targetKills=160, timeLimit=720, reward=8000 },
        new Mission { missionName="Nuclear Zone", targetKills=175, timeLimit=740, reward=8500 },
        new Mission { missionName="Death Valley", targetKills=185, timeLimit=760, reward=9000 },
        new Mission { missionName="Final Commander", targetKills=200, timeLimit=780, reward=10000 },
        new Mission { missionName="World War Finale", targetKills=250, timeLimit=900, reward=20000 }
    };

    [Header("Progress")]
    public int currentMission = 0;
    public int missionKills = 0;
    public int totalRewards = 0;
    public int unlockedMission = 1;

    [Header("Timer")]
    public float remainingTime;

    [Header("Status")]
    public bool missionCompleted;
    public bool missionFailed;

    private bool rewardGiven;

    public Mission CurrentMission
    {
        get
        {
            if (missions == null || missions.Length == 0)
                return null;

            currentMission = Mathf.Clamp(
                currentMission, 0, missions.Length - 1
            );

            return missions[currentMission];
        }
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        unlockedMission = PlayerPrefs.GetInt("UnlockedMission", 1);
        totalRewards = PlayerPrefs.GetInt("TotalRewards", 0);

        unlockedMission = Mathf.Clamp(
            unlockedMission, 1, missions.Length
        );

        // Preserve the selected mission after scene reload.\n        currentMission = PlayerPrefs.GetInt("CurrentMission", 0);\n        currentMission = Mathf.Clamp(currentMission, 0, missions.Length - 1);\n        LoadMission(currentMission);
    }

    void Update()
    {
        if (missionCompleted || missionFailed)
            return;

        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded)
            return;

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            FailMission();
        }
    }

    public void LoadMission(int index)
    {
        if (missions == null || missions.Length == 0)
            return;

        if (index < 0 || index >= missions.Length)
            return;

        if (index + 1 > unlockedMission)
        {
            Debug.Log("MISSION LOCKED!");
            return;
        }

        currentMission = index;
        missionKills = 0;

        remainingTime = Mathf.Max(
            1f,
            missions[index].timeLimit
        );

        missionCompleted = false;
        missionFailed = false;
        rewardGiven = false;

        Time.timeScale = 1f;

        // GameManager synchronization
        if (GameManager.Instance != null)
        {
            GameManager.Instance.targetKills =
                missions[index].targetKills;

            GameManager.Instance.totalKills = 0;
            GameManager.Instance.gameEnded = false;
            GameManager.Instance.missionWon = false;
        }

        Debug.Log(
            "MISSION " + (index + 1) +
            ": " + missions[index].missionName
        );

        Debug.Log(
            "TARGET KILLS: " +
            missions[index].targetKills
        );
    }

    public void RegisterKill()
    {
        if (missionCompleted || missionFailed)
            return;

        missionKills++;

        Debug.Log(
            "MISSION KILLS: " +
            missionKills + "/" +
            missions[currentMission].targetKills
        );

        if (missionKills >= missions[currentMission].targetKills)
        {
            CompleteMission();
        }
    }

    void CompleteMission()
    {
        if (missionCompleted || missionFailed)
            return;

        missionCompleted = true;

        if (!rewardGiven)
        {
            int reward = missions[currentMission].reward;

            totalRewards += reward;
            rewardGiven = true;

            Debug.Log("REWARD EARNED: " + reward);
        }

        if (currentMission < missions.Length - 1)
        {
            unlockedMission = Mathf.Max(
                unlockedMission,
                currentMission + 2
            );
        }

        SaveProgress();

        if (GameManager.Instance != null)
            GameManager.Instance.EndGame(true);
        else
            Time.timeScale = 0f;

        Debug.Log("MISSION COMPLETE!");
        Debug.Log("TOTAL REWARDS: " + totalRewards);
    }

    void FailMission()
    {
        if (missionCompleted || missionFailed)
            return;

        missionFailed = true;

        Debug.Log("MISSION FAILED! TIME OVER!");

        if (GameManager.Instance != null)
            GameManager.Instance.EndGame(false);
        else
            Time.timeScale = 0f;
    }

    void SaveProgress()
    {
        PlayerPrefs.SetInt("UnlockedMission", unlockedMission);
        PlayerPrefs.SetInt("TotalRewards", totalRewards);
        PlayerPrefs.Save();
    }

    public void NextMission()
    {
        if (!missionCompleted)
            return;

        if (currentMission < missions.Length - 1)
        {
            LoadMission(currentMission + 1);
        }
        else
        {
            Debug.Log("ALL 30 MISSIONS COMPLETED!");
        }
    }

    public void RetryMission()
    {
        LoadMission(currentMission);
    }

    public void ResetAllProgress()
    {
        PlayerPrefs.DeleteKey("UnlockedMission");
        PlayerPrefs.DeleteKey("TotalRewards");
        PlayerPrefs.Save();

        unlockedMission = 1;
        totalRewards = 0;

        LoadMission(0);

        Debug.Log("ALL MISSION PROGRESS RESET!");
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
