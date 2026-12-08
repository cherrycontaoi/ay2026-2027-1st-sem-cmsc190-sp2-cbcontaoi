using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DialogueBuilder : MonoBehaviour
{
    public static Dictionary<int, string> quantityInWords = new Dictionary<int, string>()
    {
        { 1, "Isang" },
        { 2, "Dalawang" },
        { 3, "Tatlong" },
        { 4, "Apat na" },
        { 5, "Limang" },
    };

    public static string[] transitionLines = new string[]  // transition between small talk and buying
    {
        "Ay, ito pala, pabili nga ako.",
        "'Sya, pabili ako.",
        "Ano nga ba 'yun... Ah, pabili ako."
    };

    public static string[] perfectScoreResponses = new string[]
    {
        "Uy, salamat!",
        "Ganyan talaga 'pag bata pa, hindi pa madaling makalimot.",
        "Sana ikaw lagi 'yung nakabantay sa tindahan."
    };

    public static string[] notPerfectScoreResponses = new string[]
    {
        "'Sya, salamat ha.",
        "Sige...",
        "Babalik nalang ako kapag may kulang, ha?"
    };

    public static Dialogue BuildRandomOrderDialogue(Order order, bool hasSmallTalk)
    {
        GameObject[] customerOrder = order.GetItems();
        // Debug.Log("Customer order length: " + customerOrder.Length);
        Dictionary<string, int> itemsToBuy = new Dictionary<string, int>();
        Dialogue orderDialogue = ScriptableObject.CreateInstance<Dialogue>();
        
        foreach (GameObject item in customerOrder)
        {
            string keyName = item.GetComponent<Item>().displayName + item.GetComponent<Item>().supplementaryNameInfo;

            if (itemsToBuy.ContainsKey(keyName))  // already in the dictionary, quantity > 1
            {
                itemsToBuy[keyName]++;
            }
            else
            {
                itemsToBuy.Add(keyName, 1);
            }
        }

        if (hasSmallTalk)
        {
            int index = Random.Range(0, transitionLines.Length);
            orderDialogue.lines.Add(transitionLines[index]);
        }
        else
        {
            // starter line, no small talk
            orderDialogue.lines.Add("Pabili po.");
        }

        string lineToAdd;
        string quantity;
        int currentItemIndex = 0;  // for tracking the last item in itemsToBuy

        // FILL lines --------------------------------------------------------------
        // like this: Isang Coke, Isang Sibuyas, tapos isang Bawang.
        foreach(var item in itemsToBuy)
        {
            quantity = quantityInWords[item.Value];
            
            if (currentItemIndex == itemsToBuy.Count - 1) // last item
            {
                lineToAdd = "tapos " + quantity + " " + item.Key + ".";
            }
            else        // not last item
            {
                lineToAdd = quantity + " " + item.Key + ",";
            }

            currentItemIndex++;

            // Debug.Log("Line to Add: "+ lineToAdd);
            orderDialogue.lines.Add(lineToAdd);
        }

        int numOfLines = orderDialogue.lines.Count;

        // FILL linesToAutoProgress -----------------------------------------------
        for(int i=0; i<numOfLines; i++)
        {
            if (i == numOfLines-1)  // automatically
            {
                orderDialogue.linesToAutoProgress.Add(true);
            }
            else
            {
                orderDialogue.linesToAutoProgress.Add(false);    
            }
            
        }

        // FILL endLines ----------------------------------------------------------
        for(int i=0; i<numOfLines; i++)
        {
            if(i == numOfLines - 1) // last element
            {
                orderDialogue.endLines.Add(true);
            }
            else
            {
                orderDialogue.endLines.Add(false);
            }
        }

        // INITIALIZE DialogueType ------------------------------------------------
        orderDialogue.dialogueType = DialogueType.Buying;

        return orderDialogue;
         
    }

    public static Dialogue BuildBudgetedOrderDialogue(Order order, bool hasSmallTalk)
    {
        Dialogue orderDialogue = ScriptableObject.CreateInstance<Dialogue>();

        if (hasSmallTalk)
        {
            int index = Random.Range(0, transitionLines.Length);
            orderDialogue.lines.Add(transitionLines[index]);
        }
        else
        {
            // starter line, no small talk
            orderDialogue.lines.Add("Pabili po.");
        }

        // FILL lines --------------------------------------------------------------
        switch (order.budgetedOrderType)
        {
            case BudgetedOrderType.SardinesUlam:
                orderDialogue.lines.Add("Ano bang masarap na ulam...");
                orderDialogue.lines.Add("Yung sardinas na nga lang.");
                orderDialogue.lines.Add("Isama mo na rin po yung mga pang-gisa.");
                break;

            case BudgetedOrderType.NoodlesUlam:
                orderDialogue.lines.Add("Parang masarap ang noodles ngayon ah...");
                orderDialogue.lines.Add("Pabili nga po ng HappyMe Chicken, dalawa.");
                orderDialogue.lines.Add("Samahan mo na rin po ng pwedeng isahog.");
                break;

            case BudgetedOrderType.AdoboStuff:
                orderDialogue.lines.Add("Naubusan na kami ng toyo at suka.");
                orderDialogue.lines.Add("Magluluto pa naman ng adobo.");
                orderDialogue.lines.Add("Dagdagan mo na rin po ng patatas at itlog.");
                orderDialogue.lines.Add("At tsaka mga pang-gisa");
                break;

            case BudgetedOrderType.CornedBeefUlam:
                orderDialogue.lines.Add("Pabili ng corned beef.");
                orderDialogue.lines.Add("Samahan mo na rin po ng pang-gisa.");
                orderDialogue.lines.Add("Pati patatas.");
                break;

            case BudgetedOrderType.GinPuluts:
                orderDialogue.lines.Add("Isang bote ng gin.");
                orderDialogue.lines.Add("Samahan mo na rin po ng pang-timpla at tsaka pulutan.");
                orderDialogue.lines.Add("Yung 'di lalagpas ng 200 pesos.");
                break;
            
            case BudgetedOrderType.BeerPuluts:
                orderDialogue.lines.Add("Isang beer.");
                orderDialogue.lines.Add("At tsaka pampulutan na rin, syempre.");
                break;
        }

        int numOfLines = orderDialogue.lines.Count;

        // FILL linesToAutoProgress -----------------------------------------------
        for(int i=0; i<numOfLines; i++)
        {
            if (i == numOfLines-1)  // automatically
            {
                orderDialogue.linesToAutoProgress.Add(true);
            }
            else
            {
                orderDialogue.linesToAutoProgress.Add(false);    
            }
        }

        // FILL endLines ----------------------------------------------------------
        for(int i=0; i<numOfLines; i++)
        {
            if(i == numOfLines - 1) // last element
            {
                orderDialogue.endLines.Add(true);
            }
            else
            {
                orderDialogue.endLines.Add(false);
            }
        }

          // INITIALIZE DialogueType ------------------------------------------------
        orderDialogue.dialogueType = DialogueType.Buying;

        return orderDialogue;

    }

    public static Dialogue BuildRandomOptionalDialogue(Order order, bool hasSmallTalk, float customerBudget)
    {
        GameObject[] customerOrder = order.GetItems();
        Dialogue orderDialogue = ScriptableObject.CreateInstance<Dialogue>();
        Dictionary<string, int> itemsToBuy = new Dictionary<string, int>();

        // don't include last since it's optional
        for (int i=0; i<customerOrder.Length-1; i++)
        {
            GameObject item = customerOrder[i];
            string keyName = item.GetComponent<Item>().displayName + item.GetComponent<Item>().supplementaryNameInfo;

            if (itemsToBuy.ContainsKey(keyName))
            {
                itemsToBuy[keyName]++;
            }
            else
            {
                itemsToBuy.Add(keyName, 1);
            }
        }

        if (hasSmallTalk)
        {
            int index = Random.Range(0, transitionLines.Length);
            orderDialogue.lines.Add(transitionLines[index]);
        }
        else
        {
            // starter line, no small talk
            orderDialogue.lines.Add("Pabili po.");
        }

        string lineToAdd;
        string quantity;
        int currentItemIndex = 0;  // for tracking the last item in itemsToBuy

        // FILL lines --------------------------------------------------------------
        // like this: Isang Coke, Isang Sibuyas, tapos isang Bawang.
        foreach(var item in itemsToBuy)
        {
            quantity = quantityInWords[item.Value];
            
            if (currentItemIndex == itemsToBuy.Count - 1) // last item
            {
                lineToAdd = "tapos " + quantity + " " + item.Key + ".";
            }
            else        // not last item
            {
                lineToAdd = quantity + " " + item.Key + ",";
            }

            currentItemIndex++;

            // Debug.Log("Line to Add: "+ lineToAdd);
            orderDialogue.lines.Add(lineToAdd);
        }

        // line for the optional item
        string optionalItemName = order.optionalItem.GetComponent<Item>().displayName + order.optionalItem.GetComponent<Item>().supplementaryNameInfo;
        orderDialogue.lines.Add("Ay, kung kasya pa sa " + customerBudget.ToString() + " pesos,");
        orderDialogue.lines.Add("dagdagan mo na ng " + optionalItemName + ".");

        int numOfLines = orderDialogue.lines.Count;

        // FILL linesToAutoProgress -----------------------------------------------
        for(int i=0; i<numOfLines; i++)
        {
            if (i == numOfLines-1)  // automatically
            {
                orderDialogue.linesToAutoProgress.Add(true);
            }
            else
            {
                orderDialogue.linesToAutoProgress.Add(false);    
            }
        }

        // FILL endLines ----------------------------------------------------------
        for(int i=0; i<numOfLines; i++)
        {
            if(i == numOfLines - 1) // last element
            {
                orderDialogue.endLines.Add(true);
            }
            else
            {
                orderDialogue.endLines.Add(false);
            }
        }

          // INITIALIZE DialogueType ------------------------------------------------
        orderDialogue.dialogueType = DialogueType.Buying;
        return orderDialogue;
    }

    public static Dialogue BuildEndDialogue(Dictionary<string, bool> errors)
    {
        Dialogue endDialogue = ScriptableObject.CreateInstance<Dialogue>();

        // thank u line
        int index = Random.Range(0, 3);     // 3 options perfect/not perfect
        if (TransactionController.Instance.mayKulang || TransactionController.Instance.maySobra)
        {
            if (TransactionController.Instance.mayKulang)
            {
                endDialogue.lines.Add("Ay, nasan yung ano...?");
            }
            if (TransactionController.Instance.maySobra)
            {
                endDialogue.lines.Add("Uy, napasobra. Ibalik ko nalang at hindi ko naman kailangan 'to.");
            }
            endDialogue.lines.Add(notPerfectScoreResponses[index]);
            TransactionController.Instance.SetFinalExpression(CustomerState.NeutralExpression);
        }
        else
        {
            endDialogue.lines.Add(perfectScoreResponses[index]);
            TransactionController.Instance.SetFinalExpression(CustomerState.HappyExpression);
        }


        int numOfLines = endDialogue.lines.Count;

        // FILL linesToAutoProgress -----------------------------------------------
        for(int i=0; i<numOfLines; i++)
        {
            if(i == numOfLines - 1) // last element
            {
                endDialogue.linesToAutoProgress.Add(true);  // automatically end last line
            }
            else
            {
                endDialogue.linesToAutoProgress.Add(false);   
            }
        }

        // FILL endLines ----------------------------------------------------------
        for(int i=0; i<numOfLines; i++)
        {
            if(i == numOfLines - 1) // last element
            {
                endDialogue.endLines.Add(true);
            }
            else
            {
                endDialogue.endLines.Add(false);
            }
        }

        // INITIALIZE DialogueType ------------------------------------------------
        endDialogue.dialogueType = DialogueType.EndDialogue;

        return endDialogue;
    }

    
}
