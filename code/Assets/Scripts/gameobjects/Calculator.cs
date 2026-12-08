using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

public class Calculator : MonoBehaviour
{
    public static Calculator Instance { get; private set; }
    public TMP_Text screenText;

    private int operand1;
    private string operationToPerform;

    private bool isNewOperand = true;
    private bool operationIsActive = false;
    private bool error = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);   // make only 1 instance
    }

    public void OnNumberButtonClick(string number)
    {
        if (isNewOperand || screenText.text == "0")
        {
            screenText.text = number;
            isNewOperand = false;
        }
        else
        {
            screenText.text += number;
        }
    }

    public void OnClearClick()  // reset
    {
        screenText.text = "0";

        operand1 = 0;
        operationToPerform = "";
        
        isNewOperand = true;
        operationIsActive = false;
    }

    public void OnOperationClick(string operation)
    {
        int currentOperand = int.Parse(screenText.text);
        
        if (operationIsActive)
        {
            Compute();
            screenText.text = operand1.ToString();
        }
        else
        {
            operand1 = currentOperand;
        }

        operationToPerform = operation;
        operationIsActive = true;
        isNewOperand = true;    // can input new number
    }

    public void OnEqualsClick()
    {
        if (!operationIsActive) return;

        Compute();

        if (error)
        {   // division by zero happened
            error = false;
        }
        else
        {
            screenText.text = operand1.ToString();
            operationToPerform = "";
            operationIsActive = false;
            isNewOperand = true;
        }
    }

    private void Compute()
    {
        int operand2 = int.Parse(screenText.text);

        switch (operationToPerform)
        {
            case "add":
                operand1 += operand2;
                break;
            
            case "subtract":
                operand1 -= operand2;
                break;

            case "multiply":
                operand1 *= operand2;
                break;

            case "divide":
                if (operand2 == 0)
                {   // division by 0
                    screenText.text = "ERROR";
                    
                    operand1 = 0;
                    operationIsActive = false;
                    operationToPerform = "";
                    isNewOperand = true;
                    error = true;
                    return;
                }
                else
                {
                    operand1 /= operand2;
                    break;
                }
        }
    }

    public void ResetCalculator()
    {
        screenText.text = "";

        operand1 = 0;
        operationToPerform = "";
        
        isNewOperand = true;
        operationIsActive = false;
    }
}
