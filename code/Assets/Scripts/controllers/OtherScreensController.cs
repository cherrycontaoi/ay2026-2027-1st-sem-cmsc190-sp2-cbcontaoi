using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class OtherScreensController : MonoBehaviour
{

    public static OtherScreensController Instance { get; private set; }

    // level complete screen
    public GameObject levelCompleteScreen;
    public GameObject nextLevelButton;

    // end of level transition to level complete screen
    public GameObject transitionPanel;
    public TMP_Text transitionText;
    private string[] transitionLines = {
        "Anak, kain na!",
        "Anak, halika't bumili ako ng meryenda.",
        "Palitan na kita, 'nak.",
        "May customer ka? Halika muna dito.",
        "'Nak, ako na dyan. Bukas ka na ulit magbantay."
    };

    // transition to start of level screen
    // shows narrative with rules and other info
    public GameObject startPanel;

    public GameObject blockageTileset;
    public GameObject storeTakip;
    public bool storeIsOpen;

    public TMP_Text calendarDay;

    
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);   // make only 1 instance
    }

    public void SetCalendarDay(string day)
    {
        calendarDay.text = day;
    }

    // FOR TRANSITION TO END ---------------------------------------------------
    public void ChooseTransitionText()
    {
        int index = Random.Range(0, transitionLines.Length);

        transitionText.text = transitionLines[index];
    }

    public void ShowTransitionDialogue(bool show)
    {
        SoundFXController.Play("TransitionToEnd");
        if (show)
        {
            ChooseTransitionText();
        }
        transitionPanel.SetActive(show);
    }

    // FOR LEVEL COMPLETE! -----------------------------------------------------
    public void OnMenuClick()
    {
        SoundFXController.Play("ThudSound");
        SceneManager.LoadScene("StartScene");
    }

    public void OnNextClick()
    {
        // just continue
        SoundFXController.Play("ThudSound");
        levelCompleteScreen.SetActive(false);
        LevelController.Instance.StartNextLevel();
    }

    public void ShowScreen()
    {
        CounterDisplayController.Instance.RemoveMoneyFromCounter();
        TutorialBook.Instance.CloseBook();
        BudgetedOrderList.Instance.CloseNotes();
        SoundFXController.Play("LevelComplete");
        levelCompleteScreen.SetActive(true);

        int lastLevelIndex = LevelController.Instance.levels.Length-1;
        if (LevelController.Instance.currentLevel == LevelController.Instance.levels[lastLevelIndex] 
            && LevelController.Instance.currentLevel.name == "TutorialLevel")
        {
            nextLevelButton.SetActive(false);
        }
    }

    public void HideScreen()
    {
        levelCompleteScreen.SetActive(false);
    }


    // public void SetStars(int levelScore)
    // {

    //     starImages.Clear(); 
        
    //     foreach (GameObject star in starsContainer)
    //     {
    //         starImages.Add(star.GetComponent<Image>());
    //     }

    //     for (int i=0; i<starImages.Count; i++)
    //     {

    //         float alpha = (levelScore - (i*100))/100f;

    //         Color color = starImages[i].color;
    //         color.a = alpha;
    //         starImages[i].color = color;
    //     }

    // }

    // FOR TRANSITION TO START OF LEVEL --------------------------------------

    public void ShowStartAnimation()
    {
        
        storeIsOpen = false;
        blockageTileset.SetActive(true);
        startPanel.SetActive(true);
    }

    public void CloseStore()
    {
        storeIsOpen = false;

        blockageTileset.SetActive(true);
        storeTakip.SetActive(true);
        PauseController.SetPause(true);
    }

    public void OpenStore()
    {
        SoundFXController.Play("OpenStore");
        storeIsOpen = true;
        blockageTileset.SetActive(false);
        storeTakip.SetActive(false);
        PauseController.SetPause(false);
    }
}
