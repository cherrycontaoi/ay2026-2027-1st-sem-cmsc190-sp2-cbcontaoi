using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TransactionController : MonoBehaviour
{
    public static TransactionController Instance { get; private set; } // Singleton
    public Customer customer;
    private BagController bagController;
    // private ScoreChecker scoreChecker;
    private List<GameObject> itemsInBasket = new List<GameObject>();
    private GameObject[] customerOrder;
    private CustomerState finalExpression;

    public float actualTotalPrice;

    // items not in order but included in the bag -> return (sobra)
    [SerializeField]private List<GameObject> itemsNotInOrder = new List<GameObject>();
    // items in order not included in the bag -> deduct from price to pay (kulang)
    private List<GameObject> itemsNotInBag = new List<GameObject>();
    private List<GameObject> correctItems = new List<GameObject>();

    public bool maySobra, mayKulang;

    public GameObject customerBudgetPanel;
    public TMP_Text customerBudgetText;
    
    // TO DO IN TRANSACTION CONTROLLER
    // - remove every rule checking
    // - focus on money stuff

    void Start()
    {
        bagController = gameObject.GetComponent<BagController>();
        // scoreChecker = gameObject.GetComponent<ScoreChecker>();

        if (bagController == null)
        {
            Debug.Log("No basket found");
        }

    }

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);   // make only 1 instance
    }

    public void SetCustomer(Customer newCustomer)
    {
        customer = newCustomer;
    }

    public void ShowBudget()
    {
        customerBudgetText.text = customer.budget.ToString();
        customerBudgetPanel.SetActive(true);
    }

    public void HideBudget()
    {
        customerBudgetPanel.SetActive(false);
    }


    public void Checkout()
    {
        mayKulang = maySobra = false;
        itemsInBasket = bagController.GetActualItemsInBag();
        customerOrder = customer.order.GetItems();

        CheckItems(itemsInBasket, customerOrder);
        GetActualPriceToPay();

        // InventoryController.Instance.DeductCustomerOrderFromStock(correctItems);
        CounterDisplayController.Instance.DisplayPlasticBag();
        CompleteTransaction();
    }

    // instead of deducting score, just put back in the inventory, don't deduct..
    // checking dialogue should handle it
    // "ay bat may ganto, di ako bumili nito. balik ko nalang at sayang."

    private void CheckItems(List<GameObject> bagItems,GameObject[] orderItems)
    {
        itemsNotInBag.Clear();
        itemsNotInOrder.Clear();
        correctItems.Clear();

        List<string> bagItemNames = new List<string>();

        foreach(GameObject bagItem in bagItems)
        {
            bagItemNames.Add(bagItem.name);
        }

        // check
        foreach(GameObject orderItem in orderItems)
        {
            if (bagItemNames.Contains(orderItem.name))
            {
                bagItemNames.Remove(orderItem.name);
                correctItems.Add(orderItem);
            }
            else
            {   // kulang
                itemsNotInBag.Add(orderItem);
            }
        }
        
        // sobra
        if (bagItemNames.Count > 0)
        {
            foreach(string itemName in bagItemNames)
            {
                foreach(GameObject item in bagItems)
                {
                    if (itemName == item.name)
                    {
                        itemsNotInOrder.Add(item); 
                    }
                }
            }
        }

        if (itemsNotInBag.Count > 0) 
        {
            mayKulang = true;
        }
        
        if (itemsNotInOrder.Count > 0)
        {
            maySobra = true;
        }

    }

    private void GetActualPriceToPay()
    {
        float orderTotalPrice = customer.order.totalPrice;
        float pricesToDeduct = 0;   // price ng kulang (wala sa bag)
        if(itemsNotInBag.Count > 0)
        {
            foreach(GameObject item in itemsNotInBag)
            {
                pricesToDeduct += item.GetComponent<Item>().sellingPrice;
            }
        }

        actualTotalPrice = orderTotalPrice - pricesToDeduct;
    }

    private void CompleteTransaction()
    {
        // just make customer happy when walking away
        // finalExpression = CustomerState.HappyExpression;

        // scoreChecker.ResetScore();

        StartCoroutine(ByeCustomer());
        
    }

    public void AddProfit()
    {
        float totalProfit = 0;

        foreach(GameObject item in correctItems)
        {
            Item itemComponent = item.GetComponent<Item>();
            totalProfit += itemComponent.profit;
        }

        GameStats.Instance.Deposit(totalProfit);
        PlayerStats.AddProfit(totalProfit);
        MenuController.Instance.UpdateMenuProfit();
        SoundFXController.Play("GetMoney");
    }

    private IEnumerator ByeCustomer()
    {
        yield return StartCoroutine(CounterDisplayController.Instance.WaitAndClearCoroutine());

        customer.StartEndingDialogue();
        // GiveBackItems();
        // bagController.ResetBag();
        // Destroy(customer.gameObject);i
    }

    public void GiveBackItems()
    {
        foreach(GameObject item in itemsNotInOrder)
        {
            Item itemComponent = item.GetComponent<Item>();
            itemComponent.PutBack(1);
            Debug.Log("Customer returned an item");
        }

    }

    public CustomerState GetFinalExpression()
    {
        return finalExpression;
    }

    public void SetFinalExpression(CustomerState customerState)
    {
        finalExpression = customerState;
    }

}
