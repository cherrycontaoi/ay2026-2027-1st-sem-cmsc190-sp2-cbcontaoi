using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OrderForm : MonoBehaviour
{
    public static OrderForm Instance { get; private set; }
    public GameObject orderForm;
    
    public OrderFormItem fieldPrefab;
    public OrderFormLockedItem lockedFieldPrefab;
    public Button buyButton;
    public Button cancelButton;
    public Transform itemsContainer;
    public TMP_Text totalAmount;

    public GameObject formGuide;
    public GameObject notEnoughMoneyPanel;
    public GameObject confirmationPanel;

    public float totalAmountToPay;
    public bool isActive;

    // to be passed to the inventory controller
    public Dictionary<int, int> itemsToDeliver = new Dictionary<int, int>(); // <ID, qty>

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);   // make only 1 instance
    }

    private void Update()
    {
        if (!isActive) return;

        if (GameStats.Instance.guidesAreOn)
        {
            formGuide.SetActive(true);    
        }
        else
        {
            formGuide.SetActive(false);    
        }

        GetTotalAmountToPay();
        totalAmount.text = totalAmountToPay.ToString();
    }

    public void OnBuyClick()
    {
        // add validation -> does the player have enough money to buy
        if (totalAmountToPay > GameStats.Instance.playerMoney)
        {
            StartCoroutine(ShowNotEnoughMoneyPanel());
            return;
        }

        confirmationPanel.SetActive(true);
        
    }

    public void OnCancelClick()
    {
        orderForm.SetActive(false);
        formGuide.SetActive(false);
        isActive = false;
    }

    public void OnConfirmPurchaseClick()
    {
        OrderFormItem[] formFields = orderForm.GetComponentsInChildren<OrderFormItem>();
        OrderFormLockedItem[] lockedFormFields = orderForm.GetComponentsInChildren<OrderFormLockedItem>();

        foreach(OrderFormItem formField in formFields)
        {
            int qty = int.Parse(formField.quantity.text);
            if (qty > 0)
            {
                if (itemsToDeliver.ContainsKey(formField.itemID))
                {
                    itemsToDeliver[formField.itemID] = qty;
                }
                else
                {
                    itemsToDeliver.Add(formField.itemID, qty);      
                }
            }  
        }

        foreach(OrderFormLockedItem lockedFormField in lockedFormFields)
        {
            if (lockedFormField.unlockItem.isOn)
            {
                if (itemsToDeliver.ContainsKey(lockedFormField.itemID))
                {
                    itemsToDeliver[lockedFormField.itemID] = 3;
                }
                else
                {
                    itemsToDeliver.Add(lockedFormField.itemID, 3);   // add 3 initially   
                }
            }
        }

        // foreach(KeyValuePair<int, int> order in itemsToDeliver)
        // {
        //     Debug.Log($"ID: {order.Key}, Qty: {order.Value}");
        // }
        
        GameStats.Instance.PlayerHasDelivery();
        GameStats.Instance.Withdraw(totalAmountToPay);
        InventoryController.Instance.ConfirmDelivery(itemsToDeliver);
        confirmationPanel.SetActive(false);
        CloseOrderForm();
    }

    public void OnBackClick()
    {
        confirmationPanel.SetActive(false);
    }

    public void OpenOrderForm()
    {
        orderForm.SetActive(true);
        FillOrderForm();
        isActive = true;
    }

    public void CloseOrderForm()
    {
        orderForm.SetActive(false);
        formGuide.SetActive(false);
        isActive = false;
    }

    public void ResetOrderForm()
    {
        foreach(Transform child in itemsContainer)
        {
            Destroy(child.gameObject);
        }
        itemsToDeliver.Clear();
    }
    
    private void FillOrderForm()
    {
        ResetOrderForm();
        Display[] displays = InventoryController.Instance.displays;

        foreach(Display display in displays)
        {
            if (display.displayType == DisplayType.Unlocked)
            {
                var orderFormItem = Instantiate(fieldPrefab, itemsContainer);
                orderFormItem.SetFormItem(display.itemPrefab);  
            }
            else
            {
                var orderFormLockedItem = Instantiate(lockedFieldPrefab, itemsContainer);
                orderFormLockedItem.SetFormItem(display.itemPrefab);
            }

        }
        
    }
    
    private void GetTotalAmountToPay()
    {
        totalAmountToPay = 0;

        OrderFormItem[] formFields = orderForm.GetComponentsInChildren<OrderFormItem>();
        OrderFormLockedItem[] lockedFormFields = orderForm.GetComponentsInChildren<OrderFormLockedItem>();

        foreach(OrderFormItem formField in formFields)
        {
            if (int.TryParse(formField.quantity.text, out int qty) && qty > 0)
            {
                float price = InventoryController.Instance.GetItemWholesalePrice(formField.itemID);
                totalAmountToPay += price * qty;  
            }    
        }

        foreach(OrderFormLockedItem lockedFormField in lockedFormFields)
        {
            if (lockedFormField.unlockItem.isOn)
            {
                float price = InventoryController.Instance.GetItemUnlockPrice(lockedFormField.itemID);
                totalAmountToPay += price;
            }
        }
    }

    private IEnumerator ShowNotEnoughMoneyPanel()
    {
        notEnoughMoneyPanel.SetActive(true);

        yield return new WaitForSeconds(3f);

        notEnoughMoneyPanel.SetActive(false);
    }
    
}
