using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public enum GameMode { Standard, TimeTrial, Elimination }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Mode Settings")]
    public GameMode currentMode = GameMode.Standard;
    public float timeTrialDuration = 60f;
    public int targetKills = 10;

    [Header("UI References (Assign in Level Scene)")]
    public TextMeshProUGUI objectiveText;
    public TextMeshProUGUI timerText;
    public GameObject exitDoor;

    private float currentTime;
    private int currentKills;
    private bool isGameOver = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetupLevel()
    {
        isGameOver = false;
        currentKills = 0;
        currentTime = timeTrialDuration;

        switch (currentMode)
        {
            case GameMode.Standard:
                timerText.gameObject.SetActive(false);
                objectiveText.text = "Objective: Reach the Exit";
                UnlockExit();
                break;

            case GameMode.TimeTrial:
                timerText.gameObject.SetActive(true);
                objectiveText.text = "Objective: Beat the Clock!";
                UnlockExit();
                break;

            case GameMode.Elimination:
                timerText.gameObject.SetActive(false);
                UpdateKillUI();
                LockExit();
                break;
        }
    }

    void Update()
    {
        if (isGameOver) return;

        // Quick-restart UX feature
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        // Countdown logic for Time Trial
        if (currentMode == GameMode.TimeTrial)
        {
            currentTime -= Time.deltaTime;
            timerText.text = Mathf.CeilToInt(currentTime).ToString() + "s";

            // UX Polish: Turn timer red under 10 seconds
            if (currentTime <= 10f) timerText.color = Color.red;

            if (currentTime <= 0f)
            {
                currentTime = 0f;
                FailLevel("Time's Up!");
            }
        }
    }

    public void RegisterEnemyKill()
    {
        if (currentMode != GameMode.Elimination) return;

        currentKills++;
        UpdateKillUI();

        if (currentKills >= targetKills)
        {
            UnlockExit();
            objectiveText.text = "Exit Unlocked! Go!";
            objectiveText.color = Color.green;
        }
    }

    private void UpdateKillUI()
    {
        objectiveText.text = $"Eliminate Enemies: {currentKills} / {targetKills}";
    }

    private void LockExit()
    {
        if (exitDoor != null) exitDoor.SetActive(false);
    }

    private void UnlockExit()
    {
        if (exitDoor != null) exitDoor.SetActive(true);
    }

    public void FailLevel(string reason)
    {
        isGameOver = true;
        objectiveText.text = reason + " Press R to Retry";
        objectiveText.color = Color.red;
    }
}