using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Order : MonoBehaviour
{
    [SerializeField] private GameObject[] itemsToBuy;
    private GameObject[] paninda;   // all the paninda
    private List<GameObject> listToBuy = new List<GameObject>();
    private Dictionary<GameObject, int> orderDictionary = new Dictionary<GameObject, int>();
    private int totalItemsToBuy;

    public OrderType orderType;
    public BudgetedOrderType budgetedOrderType;
    public GameObject optionalItem;
    public float totalPrice;
  
    public void GenerateOrder()
    {
        // reset
        listToBuy.Clear();
        orderDictionary.Clear();
        totalItemsToBuy = 0;
        totalPrice = 0f;
        optionalItem = null;

        paninda = Resources.LoadAll<GameObject>("Prefabs/ItemPrefabs");     // get all paninda GameObjects 

        if (paninda.Length == 0)
        {
            Debug.Log("No assets found at the Prefabs folder!");
            return;
        }

        CreateOrder();
        
        
        itemsToBuy = new GameObject[totalItemsToBuy];

        // populate gameobject[]
        for(int i=0; i<itemsToBuy.Length; i++)
        {
            itemsToBuy[i] = listToBuy[i];
        }

        GetTotalPrice();

        foreach(GameObject item in itemsToBuy)
        {
            Debug.Log(item.name);
        }
    }

    private void CreateOrder()
    {
        // GenerateRandomOrder(totalItemsToBuy);
        // randomize order type
        int index = Random.Range(0,3);
        orderType = (OrderType) index;

        if(orderType == OrderType.Random)
        {
            GenerateRandomOrder();
        }
        else if (orderType == OrderType.Budgeted)
        {
            GenerateBudgetedOrder();
        }
        else
        {
            GenerateRandomOptionalOrder();
        }
    }

    private void GenerateRandomOrder()
    {
        int index;
        totalItemsToBuy = Random.Range(7,10);

        int itemsNum = totalItemsToBuy;

        if (InventoryController.Instance.beerIsUnlocked && InventoryController.Instance.DoesItHaveStock(3))
        {
            if (IncludeUnlockedItem(3))
            {
                itemsNum--;
            }
        }

        if (InventoryController.Instance.ginIsUnlocked && InventoryController.Instance.DoesItHaveStock(14))
        {
            if (IncludeUnlockedItem(14))
            {
                itemsNum--;
            }
        }

        for (int i=0; i<itemsNum; i++)
        {
            index = Random.Range(0, paninda.Length);

            Item panindaItem = paninda[index].GetComponent<Item>();

            if (panindaItem.itemID == 3 || panindaItem.itemID == 14)
            {
                i--;    // already checked at the start whether to include or not
            }
            else
            {
                if (InventoryController.Instance.DoesItHaveStock(panindaItem.itemID))
                {
                    listToBuy.Add(paninda[index]);    
                }
                else
                {
                    i--;    // no stock
                }
            }
        }
    }

    private void GenerateBudgetedOrder()
    {
        bool foundValidBudgeted = false;
        int maxFindAttempts = 15;

        for (int i=0; i<maxFindAttempts; i++)
        {
            orderDictionary.Clear();
            GetBudgetedOrder();

            if (OrderInStock(orderDictionary))
            {
                foundValidBudgeted = true;
                CreateBudgetedOrderList();
                break;
            }
        }

        if (!foundValidBudgeted)
        {
            Debug.Log("No available budgeted orders. ");
            GenerateRandomOrder(); // generate random instead
            orderType = OrderType.Random;
        }


        // GetBudgetedOrder(); // get first
        // while (!OrderInStock(orderDictionary))  // verify if in stock
        // {
        //     orderDictionary.Clear();
        //     GetBudgetedOrder();
            
        //     if (OrderInStock(orderDictionary))
        //     {
        //         foundValidBudgeted = true;
        //         break;
        //     }
        // }

        // if (!found)

        // // if valid 
        // CreateBudgetedOrderList();
    }

    private void GetBudgetedOrder()
    {
        int index = Random.Range(0,6);  // 6 options
        budgetedOrderType = (BudgetedOrderType) index;    // random

        switch (budgetedOrderType)
        {
            case BudgetedOrderType.SardinesUlam:

                orderDictionary.Add(GetSpecificPaninda(1), 1);         // <itemID, qty>
                orderDictionary.Add(GetSpecificPaninda(43), 1);    
                orderDictionary.Add(GetSpecificPaninda(45), 1);
                orderDictionary.Add(GetSpecificPaninda(17), 2);
                totalItemsToBuy = 5;
                break;  

            case BudgetedOrderType.NoodlesUlam:

                orderDictionary.Add(GetSpecificPaninda(25), 2);
                orderDictionary.Add(GetSpecificPaninda(15), 2);
                totalItemsToBuy = 4;
                break;
            
            case BudgetedOrderType.AdoboStuff:

                orderDictionary.Add(GetSpecificPaninda(48), 1);
                orderDictionary.Add(GetSpecificPaninda(52), 1);
                orderDictionary.Add(GetSpecificPaninda(1), 1);
                orderDictionary.Add(GetSpecificPaninda(45), 1);
                orderDictionary.Add(GetSpecificPaninda(34), 1);
                orderDictionary.Add(GetSpecificPaninda(15), 3);
                totalItemsToBuy = 8;
                break;

            case BudgetedOrderType.CornedBeefUlam:
                
                orderDictionary.Add(GetSpecificPaninda(10), 1);
                orderDictionary.Add(GetSpecificPaninda(45), 1);
                orderDictionary.Add(GetSpecificPaninda(1), 1);
                orderDictionary.Add(GetSpecificPaninda(34), 1);
                totalItemsToBuy = 4;
                break;
            
            case BudgetedOrderType.GinPuluts:

                orderDictionary.Add(GetSpecificPaninda(14), 1);
                orderDictionary.Add(GetSpecificPaninda(49), 1);
                orderDictionary.Add(GetSpecificPaninda(7), 2);
                totalItemsToBuy = 4;
                break;

            case BudgetedOrderType.BeerPuluts:

                orderDictionary.Add(GetSpecificPaninda(3), 1);
                orderDictionary.Add(GetSpecificPaninda(36), 1);
                orderDictionary.Add(GetSpecificPaninda(53), 1);
                totalItemsToBuy = 3;
                break;
        }
    }

    private void CreateBudgetedOrderList()      // turns the dict into a list
    {
        foreach(GameObject specificPaninda in orderDictionary.Keys)
        {
            for(int i=0; i<orderDictionary[specificPaninda]; i++)
            {
                listToBuy.Add(specificPaninda);
            }
        }
    }

    private void GenerateRandomOptionalOrder()
    {
        GenerateRandomOrder();

        // remove the last element to make room for optional item
        if (listToBuy.Count == 9)
        {
            listToBuy.Remove(listToBuy[listToBuy.Count-1]); 
        }

        totalItemsToBuy = listToBuy.Count + 1;

        List<string> requiredItemsNames = new List<string>();

        foreach(GameObject item in listToBuy)
        {
            requiredItemsNames.Add(item.name);
        }

        GameObject possibleOptional = GetRandomOptionalObject();

        // should be unique
        while (requiredItemsNames.Contains(possibleOptional.name))
        {
            possibleOptional = GetRandomOptionalObject();
        }
        optionalItem = possibleOptional;
        listToBuy.Add(possibleOptional);
        
    }

    private GameObject GetRandomOptionalObject()
    {
        
        int index = Random.Range(0, paninda.Length);
        Item itemComponent = paninda[index].GetComponent<Item>();

        while (!InventoryController.Instance.DoesItHaveStock(itemComponent.itemID))
        {
            index = Random.Range(0, paninda.Length);
            itemComponent = paninda[index].GetComponent<Item>();
        }

        return paninda[index];
    
    }



    private bool OrderInStock(Dictionary<GameObject,int> orderItems)    // <item, qty>
    {
        int itemID = 0;
        foreach(GameObject item in orderItems.Keys)
        {
            itemID = item.GetComponent<Item>().itemID;
            if (InventoryController.Instance.HowManyInStock(itemID) < orderItems[item])
            {
                return false;
            }
        }
        return true;
    }

    private bool IncludeUnlockedItem(int ID)
    {
        // 0 - add, 1 - don't add
        int index = Random.Range(0,2);
        if (index == 0)
        {
            listToBuy.Add(GetSpecificPaninda(ID));
            return true;
        }
        return false;
    }

    private GameObject GetSpecificPaninda(int ID)
    {
        foreach(GameObject specificPaninda in paninda)
        {
            Item item = specificPaninda.GetComponent<Item>();
            if (item.itemID == ID)
            {
                return specificPaninda;
            }
        }
        return null;
    }

    // shuffle list
    public GameObject[] GetItems()
    {
        // GameObject[] shuffledList = itemsToBuy.ToArray();

        // for (int i=0; i<shuffledList.Length; i++)
        // {
        //     GameObject temp = shuffledList[i];
        //     int index = Random.Range(i, shuffledList.Length);
        //     shuffledList[i] = shuffledList[index]; 
        //     shuffledList[index] = temp;
        // }

        // return shuffledList;
        return itemsToBuy;
    }   


    public void GetTotalPrice()
    {
        foreach(GameObject item in itemsToBuy)
        {
            Item itemComponent = item.GetComponent<Item>();
            totalPrice += itemComponent.sellingPrice;
        }

        Debug.Log("total price: " + totalPrice);
    }

    public float GetTotalPriceRO()
    {
        float priceWithoutRO = 0;
        for(int i=0; i<itemsToBuy.Length-1; i++)
        {
            Item itemComponent = itemsToBuy[i].GetComponent<Item>();
            priceWithoutRO += itemComponent.sellingPrice;
        }

        return priceWithoutRO;
    }

    public float GetOptionalItemPrice()
    {
        Item itemComponent = optionalItem.GetComponent<Item>();
        return itemComponent.sellingPrice;
    }


}

public enum OrderType
{
    Random,
    Budgeted,
    RandomOptional
}

public enum BudgetedOrderType
{
    SardinesUlam,
    NoodlesUlam,
    AdoboStuff,
    CornedBeefUlam,
    GinPuluts,
    BeerPuluts
}


        // SARDINES ULAM            -> PHP 64   // PRICE
        //  - Bawang                1           // ITEM ID
        //  - Sardines Green        43
        //  - Sibuyas               45
        //  - Kamatis x2            17

        // Noodles Ulam             -> PHP 42
        //  - Chicken Noodle x2     25
        //  - Itlog x2              15

        // Adobo Stuff              -> PHP 136
        //  - Suka                  48
        //  - Toyo                  52
        //  - Bawang                1
        //  - Sibuyas               45
        //  - Patatas               34
        //  - Itlog x3              15

        // Corned Beef              -> PHP 95
        //  - Corned beef           10
        //  - Sibuyas               45
        //  - Bawang                1
        //  - Patatas               34

        // Gin + Pulutan            -> PHP 178
        //  - Gin                   14
        //  - Tang                  49
        //  - Chippy x2             7

        // Beer + Pulutan           -> PHP 218
        //  - Beer                  3
        //  - Piatata               36
        //  - UCut                  53