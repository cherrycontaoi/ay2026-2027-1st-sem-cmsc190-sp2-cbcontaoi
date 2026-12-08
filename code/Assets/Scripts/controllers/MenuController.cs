using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{

    public static MenuController Instance { get; private set; }
    public GameObject menuCanvas;
    public TMP_Text dayText;
    public TMP_Text profitText;
    void Start()
    {
        menuCanvas.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
        // escape to open/close menu
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            
            // if (!menuCanvas.activeSelf && PauseController.IsGamePaused)
            // {
            //     return;
            // }
            SoundFXController.Play("Menu");
            menuCanvas.SetActive(!menuCanvas.activeSelf);
            PauseController.SetPause(menuCanvas.activeSelf);
        }
    }
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);   // make only 1 instance
    }

    public void OnExitClick()
    {
        SoundFXController.Play("ThudSound");
        SceneManager.LoadScene("StartScene");
    }

    public void UpdateMenuProfit()
    {
        profitText.text = PlayerStats.totalProfitEarned.ToString();
    }

    public void UpdateMenuDay(string day)
    {
        dayText.text = day;
    }

    public void InitializeMenu()
    {
        dayText.text = "SUN";
        profitText.text = 0.ToString();
    }
}
