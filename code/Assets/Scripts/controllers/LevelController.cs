using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelController : MonoBehaviour
{
    public static LevelController Instance { get; private set; }
    public Level[] levels;
    public Level currentLevel;
    public GameObject guidesUI;
    public int currentLevelIndex;
    public int levelsLeft;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        levelsLeft = levels.Length;
        if (currentLevelIndex == 0)
        {
            InventoryController.Instance.InitializeDisplays();
            PlayerStats.ResetProfit();
            MenuController.Instance.InitializeMenu();
            TutorialBook.Instance.ShowBook();
        }
        if (currentLevelIndex < levels.Length)
        {
            StartCurrentLevel();
        }
    }

    private void StartCurrentLevel()
    {
        if (currentLevelIndex == 0)
        {
            GameStats.Instance.TurnOnGuides();
        }
        else
        {
            GameStats.Instance.TurnOffGuides();
        }
    
        OtherScreensController.Instance.HideScreen();
        currentLevel = levels[currentLevelIndex];

        // AllowAnnotation(currentLevel.levelType);

        levels[currentLevelIndex].StartLevel();
    }

    public void StartNextLevel()
    {
        currentLevelIndex++;

        if (currentLevelIndex == levels.Length-1 && GameStats.Instance.hasLoan)
        {
            GameStats.Instance.LastDayOfPayment();
        }

        if (currentLevelIndex == 0)
        {
            GameStats.Instance.TurnOnGuides();
        }
        else
        {
            GameStats.Instance.TurnOffGuides();
        }

        if (currentLevelIndex < levels.Length)
        {
            OtherScreensController.Instance.HideScreen();
            currentLevel = levels[currentLevelIndex];
            // AllowAnnotation(currentLevel.levelType);
            levels[currentLevelIndex].StartLevel();
        }
        else
        {
            if (currentLevel.isLastLevel)
            {
                GameStats.Instance.CheckPlayerStat();
                if (GameStats.Instance.goalsAchieved)   // success
                {
                    SceneManager.LoadScene("EndCutscene");
                }
                else
                {
                    SceneManager.LoadScene("FailCutscene");
                }
            }
            Debug.Log("No more levels left!");
        }
    }

}
