using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ResultsSceneHandler : MonoBehaviour
{

    public TMP_Text playerCode;
    public TMP_Text profitEarned;

    private void Start()
    {
        playerCode.text = PlayerStats.playerUniqueCode;
        profitEarned.text = PlayerStats.totalProfitEarned.ToString();
    }
    public void OnMenuClick()
    {
        SceneManager.LoadScene("StartScene");
    }
}
