using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class CounterDisplayController : MonoBehaviour
{

    public static CounterDisplayController Instance { get; private set; }

    public GameObject transactionInfoPanel;
    public TMP_Text amountGiven;
    public TMP_Text changeGiven;
    public TMP_Text total;
    
    public GameObject getMoneyGuide;
    public GameObject changeGuide;
    public GameObject counterArea;
    private RectTransform counterRectTransform;

    [SerializeField] private GameObject plasticBag;
    [SerializeField] private Sprite[] plasticBagSprites = new Sprite[3];
    [SerializeField] private GameObject givePanel;
    [SerializeField] private GameObject plasticBagGreen;
    [SerializeField] private GameObject plasticBagYellow;
    [SerializeField] private GameObject plasticBagOrange;
    [SerializeField] private BagController bagController;

    private int[] moneyDenominations = {500, 100, 50, 20, 10, 5, 1};
    private int[] countPerDenomination = new int[7];    // generate these sa counter
    [SerializeField] GameObject[] moneyPrefabs;
    [SerializeField] GameObject[] moneyDisplays;
    
    private bool moneyOnCounter = false;
    private bool alreadyInBag;
    private bool userCanStartDragging = false;
    private string colorChosen;
    // private int noOfOrders;
    private SpriteRenderer bagImage;

    private float customerBudget;
    [SerializeField]private float givenChange;
    [SerializeField]private float customerChange;

    public bool customerIsChecking; // customer has the bag already
    public bool customerIsWaitingForChange;

    private void Start()
    {
        bagController = GetComponent<BagController>();
        bagImage = plasticBag.GetComponent<SpriteRenderer>();
        counterRectTransform = counterArea.GetComponent<RectTransform>();
        userCanStartDragging = false;
    }

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);   // make only 1 instance
    }

    void Update()
    {
        changeGiven.text = givenChange.ToString();
    }

    public void DisplayMoney()
    {
        if (GameStats.Instance.guidesAreOn)
        {
            getMoneyGuide.SetActive(true);    
        }
        else
        {
            getMoneyGuide.SetActive(false);    
        }

        Customer customer = FindAnyObjectByType<Customer>();

        customerBudget = customer.budget;
        givenChange = 0;

        GetMoneyDenominations();

        TransactionController.Instance.HideBudget();
        transactionInfoPanel.SetActive(true);
        amountGiven.text = customerBudget.ToString();
        total.text = TransactionController.Instance.actualTotalPrice.ToString();

        DisplayCustomerPayment();
        
        customerChange = customerBudget - TransactionController.Instance.actualTotalPrice;

        StartCoroutine(WaitForChange(customer));
    }

    private IEnumerator WaitForChange(Customer customer)
    {
        
        customer.waypointMover.isWaitingForChange = true;
        customerIsWaitingForChange = true;
        
        if (GameStats.Instance.guidesAreOn)
        {
            changeGuide.SetActive(true);    
        }
        else
        {
            changeGuide.SetActive(false);    
        }

        while (givenChange != customerChange)
        {
            yield return null;
        }

        yield return new WaitForSeconds(0.5f);

        TransactionController.Instance.AddProfit();
        customer.waypointMover.isWaitingForChange = false;
        customerIsWaitingForChange = false;
        transactionInfoPanel.SetActive(false);
        changeGuide.SetActive(false);
        getMoneyGuide.SetActive(false);
    }
    
    // checks if given money will be too much
    public bool IsItTooMuch(float amount)
    {
        if ((givenChange + amount) > customerChange)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void AddGivenChange(float amount)
    {
        givenChange += amount;
    }

    private void GetMoneyDenominations()
    {
        int budget = (int) customerBudget;
        
        for(int i=0; i<moneyDenominations.Length; i++)
        {
            countPerDenomination[i] = budget / moneyDenominations[i];
            budget %= moneyDenominations[i];

            // Debug.Log(budget);
            Debug.Log($"{moneyDenominations[i]}: {countPerDenomination[i]}");
        }
    }

    private void DisplayCustomerPayment()
    {
        for(int i=0; i<countPerDenomination.Length; i++)    // denom
        {
            for (int j=0; j<countPerDenomination[i]; j++)   // count per denom
            {
                GameObject newMoney = Instantiate(moneyPrefabs[i], counterArea.transform);
                newMoney.name = moneyPrefabs[i].name;
                newMoney.GetComponent<Money>().moneyDisplay = moneyDisplays[i];
                newMoney.GetComponent<MoneyDragHandler>().freshMoney = true;

                RectTransform newMoneyRectTransform = newMoney.GetComponent<RectTransform>();   

                newMoneyRectTransform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));     // rotate
                newMoneyRectTransform.localScale = new Vector3(0.2f, 0.2f, 1f);

                // randomize position
                newMoneyRectTransform.anchoredPosition = new Vector2(
                    Random.Range(counterRectTransform.rect.xMin, counterRectTransform.rect.xMax),
                    Random.Range(counterRectTransform.rect.yMin, counterRectTransform.rect.yMax)
                );
                
            }
        }
    }
    
    
    public void DisplayPlasticBag()
    {        
        SoundFXController.Play("Plastic");
        alreadyInBag = true;
        customerIsChecking = true;
        RemovePBFromPlayerSpace();

        plasticBag.SetActive(true);

        Debug.Log("Bag already on the counter!");
        DialogueController.Instance.ShowDialogueUI(false);      // clear unnecessary lines

        
        // gameObject.GetComponentInParent<BasketController>().ResetBasket();
        // StartCoroutine(WaitAndClearCoroutine());
    }

    public void ChoosePlasticBag(string PBColor)
    {
        alreadyInBag = false;
        Customer customer = FindAnyObjectByType<Customer>();
        // can't choose pb if game is paused or if there are no customers
        // if(PauseController.IsGamePaused || customerIsChecking || customer == null || !customer.willBuy || !customer.currentlyBuying || !customer.GetComponent<WaypointMover>().hasStoppedAtStore || Pencil.Instance.isActive) return;
        if(PauseController.IsGamePaused || customerIsChecking || customer == null || !customer.willBuy || !customer.currentlyBuying || !customer.GetComponent<WaypointMover>().hasStoppedAtStore) return;

        SoundFXController.Play("Plastic");
        Debug.Log("The plastic bag to be used is: " + PBColor);
        if(PBColor == "PBGreen")
        {
            plasticBagYellow.SetActive(false);
            plasticBagOrange.SetActive(false);

            plasticBagGreen.SetActive(true);
            bagImage.sprite = plasticBagSprites[0];
        }

        else if (PBColor == "PBYellow")
        {
            plasticBagGreen.SetActive(false);
            plasticBagOrange.SetActive(false);

            plasticBagYellow.SetActive(true);
            bagImage.sprite = plasticBagSprites[1];
        }
        else if (PBColor == "PBOrange")
        {
            plasticBagGreen.SetActive(false);
            plasticBagYellow.SetActive(false);

            plasticBagOrange.SetActive(true);
            bagImage.sprite = plasticBagSprites[2];
        }

        bagController.PlayerHasChosenBag();
        colorChosen = PBColor;
        userCanStartDragging = true;
        
    }
    
    public bool IsBagged()
    {
        return alreadyInBag;
    }

    public IEnumerator WaitAndClearCoroutine()
    {
        yield return new WaitForSeconds(1f);

        ClearCounter();
        // Debug.Log("Coroutine done!");
    }

    private void ClearCounter()
    {
        plasticBag.SetActive(false);
        userCanStartDragging = false;

        // DisplayMoney(); // display money after customer gets the bag
        // Debug.Log("Counter is cleared!");
    }

    public void RemovePBFromPlayerSpace()
    {
        bagController.HideBag();
        givePanel.SetActive(false);
        plasticBagGreen.SetActive(false);
        plasticBagYellow.SetActive(false);
        plasticBagOrange.SetActive(false);
    }

    public bool CanUserStartDragging()
    {
        return userCanStartDragging;
    }

    public bool MoneyIsStillOnCounter()
    {
        return moneyOnCounter;
    }

    public string GetUserChosenPB()
    {
        return colorChosen;
    }

    public void RemoveMoneyFromCounter()
    {
        int count = counterArea.transform.childCount;

        for (int i=0; i<count; i++)
        {
            Destroy(counterArea.transform.GetChild(i).gameObject);
        }
    }
    
}
