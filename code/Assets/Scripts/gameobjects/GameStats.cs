using TMPro;
using UnityEngine;

public class GameStats : MonoBehaviour
{
    public static GameStats Instance { get; private set; }

    public GameObject guidesUI;
    public bool guidesAreOn;
    public bool hasDelivery;
    public bool hasLoan;
    public int remainingDaysToPay;  // 5 days to pay
    public float remainingLoanToPay;
    public float amountToPayPerDay;
    public float playerMoney = 500; // initial value
    public bool newDay;
    public bool goalsAchieved;

    public TMP_Text playerMoneyText;
    public TMP_Text playerLoanText;
    public GameObject playerLoanPanel;

    private void Start()
    {
        playerMoneyText.text = playerMoney.ToString();
    }
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);   // make only 1 instance
    }

    public void PlayerTookLoan()
    {   // initially 5 days to pay, 107 per day
        hasLoan = true;
        remainingDaysToPay = 5;
        remainingLoanToPay = 535;   // initial amount, 500 * 7% interest
        amountToPayPerDay = 107;
        Deposit(500);
        playerLoanPanel.SetActive(true);
        playerLoanText.text = remainingLoanToPay.ToString();
    }

    public void PayLoan()
    {
        Withdraw(amountToPayPerDay);
        remainingDaysToPay -= 1;
        remainingLoanToPay -= amountToPayPerDay;
        playerLoanText.text = remainingLoanToPay.ToString();
        if (remainingLoanToPay == 0)
        {
            hasLoan = false;
            playerLoanPanel.SetActive(false); 
        }
    }

    public void LastDayOfPayment()
    {
        amountToPayPerDay = remainingLoanToPay;
        remainingDaysToPay = 1;
    }

    public void SkipLoanPayment()
    {
        amountToPayPerDay += 3;   // add 3 for all remaining payments
        remainingLoanToPay = amountToPayPerDay * remainingDaysToPay;
        playerLoanText.text = remainingLoanToPay.ToString();
    }

    public void PlayerHasDelivery()
    {
        hasDelivery = true;
    }

    public void NoDelivery()
    {
        hasDelivery = false;
    }

    public void ItIsANewDay()
    {
        newDay = true;
        if (!hasLoan) Phone.Instance.NewDayNoLoan();
        if (!hasDelivery) Phone.Instance.NewDayNoDelivery();
        newDay = false;
    }

    public void Deposit(float amountToAdd)
    {
        playerMoney += amountToAdd;
        playerMoneyText.text = playerMoney.ToString();
    }

    public void Withdraw(float amountToDeduct)
    {
        playerMoney -= amountToDeduct;
        playerMoneyText.text = playerMoney.ToString();
    }

    public void TurnOnGuides()
    {
        guidesAreOn = true;
        guidesUI.SetActive(true);
    }

    public void TurnOffGuides()
    {
        guidesAreOn = false;
        guidesUI.SetActive(false);
    }

    
    public void CheckPlayerStat()
    {
        if (!hasLoan && playerMoney >= 500)
        {
            goalsAchieved = true;
        }
        else
        {
            goalsAchieved = false;
        }
    }

}
