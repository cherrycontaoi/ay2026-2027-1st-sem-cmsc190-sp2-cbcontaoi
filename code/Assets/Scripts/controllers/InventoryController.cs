using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InventoryController : MonoBehaviour
{
    public static InventoryController Instance { get; private set; } // Singleton

    public GameObject deliveryBox;

    public Display[] displays;
    public int displaysCount;
    public Dictionary<int, int> itemsToDeliver = new Dictionary<int, int>(); // <ID, qty>

    public bool beerIsUnlocked, ginIsUnlocked;
    void Start()
    {
        displays = GetComponentsInChildren<Display>();
        displaysCount = displays.Length;
    }

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);   // make only 1 instance
    }
    public void InitializeDisplays()
    {
        foreach(Display display in displays)
        {
            if (display.displayType == DisplayType.Unlocked)
            {
                display.stock = 5;    
            }
        }
    }

    public float GetItemWholesalePrice(int itemID)
    {
        foreach(Display display in displays)
        {
            if (display.ID == itemID)
            {
                float itemPrice = display.itemPrefab.GetComponent<Item>().wholesalePrice;
                return itemPrice;
            }
        }
        return 0;
    }

    public float GetItemUnlockPrice(int itemID)
    {
        foreach(Display display in displays)
        {
            if (display.ID == itemID)
            {
                float priceToUnlock = display.itemPrefab.GetComponent<Item>().priceToUnlock;
                return priceToUnlock;
            }
        }
        return 0;
    }

    public bool DoesItHaveStock(int displayID)
    {
        foreach(Display display in displays)
        {
            if (display.ID == displayID)
            {
                if (display.stock > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
        return false;
    }

    public int HowManyInStock(int displayID)
    {
        foreach(Display display in displays)
        {
            if (display.ID == displayID)
            {
                return display.stock;
            }
        }
        return 0;
    }

    public void UnlockDisplay(int displayID)
    {
        if (displayID == 3)
        {
            beerIsUnlocked = true;
        }
        else
        {
            ginIsUnlocked = true;
        }
    }

    public Display GetDisplay(int displayID)
    {
        foreach(Display display in displays)
        {
            if(displayID == display.ID)
            {
                return display;
            }
        }
        return null;
    }

    public void ConfirmDelivery(Dictionary<int, int> delivery)
    {
        // itemsToDeliver.Clear();

        foreach (KeyValuePair<int, int> item in delivery)
        {
            itemsToDeliver.Add(item.Key, item.Value);
        }
    }

    // to happen at the start of each level (if player bought stuff)
    public void AddDeliveredItems()
    {
        foreach(KeyValuePair<int, int> item in itemsToDeliver)  // <id, qty>
        {
            Display display = GetDisplay(item.Key);

            if (display.ID == 3 || display.ID == 14)
            {
                display.displayType = DisplayType.Unlocked;
                UnlockDisplay(display.ID);
            }

            display.PutBack(item.Value);
        }
        GameStats.Instance.NoDelivery();
        itemsToDeliver.Clear();
    }

    public void ActivateDeliveryBox()
    {
        deliveryBox.SetActive(true);
    }

    public void CheckIfStoreIsEmpty()
    {
        bool isEmpty = true;
        foreach(Display display in displays)
        {
            if (DoesItHaveStock(display.ID))
            {
                isEmpty = false;
                break;      // bankrupt na
            }        
        }

        if (isEmpty)
        {
            Debug.Log("The store has no stock!");
            SceneManager.LoadScene("FailCutscene");
        }
    }

    public void DeductCustomerOrderFromStock(List<GameObject> itemsBought)
    {
        foreach(GameObject item in itemsBought)
        {
            int ID = item.GetComponent<Item>().itemID;
            Display display = GetDisplay(ID);
            display.DecreaseStock();
        }
    }

    

}
