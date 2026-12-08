using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Level : MonoBehaviour
{
    public bool isDone;                         // player is done with the level
    public Customer[] customers;                // customers to appear in the level (3)
    public Dialogue[] smallTalkDialogues;       // smallTalk[i] -> customer[i]
    public bool[] buyingCustomers;              // if array[i] = true, customer[i] will buy

    public Customer rogerPrefab;
    public Dialogue rogerDialogue;

    public Customer lucyPrefab;
    public Dialogue lucyDialogue;

    public bool isLastLevel;
    public string day;


    public void StartLevel()
    {   
        // FadeTransition();
        CounterDisplayController.Instance.RemoveMoneyFromCounter();
        Calculator.Instance.ResetCalculator();
        GameStats.Instance.ItIsANewDay();
        StartCoroutine(StartLevelTransition());
        
        SoundFXController.Play("StartOfLevel");

        isDone = false;

        MenuController.Instance.UpdateMenuDay(day);
        OtherScreensController.Instance.SetCalendarDay(day);
        
        OtherScreensController.Instance.ShowStartAnimation();
        OtherScreensController.Instance.CloseStore();

        if (GameStats.Instance.hasDelivery)
        {
            AddRogerToCustomers();
        }

        if (GameStats.Instance.hasLoan)
        {
            AddLucyToCustomers();
        }

        StartCoroutine(RunCustomers());
        
    }

    private void AddRogerToCustomers()
    {
        Customer[] newCustomers = new Customer[customers.Length+1];
        newCustomers[0] = rogerPrefab;
        Array.Copy(customers, 0, newCustomers, 1, customers.Length);
        customers = newCustomers;

        Dialogue[] newSmallTalkDialogues = new Dialogue[smallTalkDialogues.Length+1];
        newSmallTalkDialogues[0] = rogerDialogue;
        Array.Copy(smallTalkDialogues, 0, newSmallTalkDialogues, 1, smallTalkDialogues.Length);
        smallTalkDialogues = newSmallTalkDialogues;

        bool[] newBuyingCustomers = new bool[buyingCustomers.Length+1];
        newBuyingCustomers[0] = false;
        Array.Copy(buyingCustomers, 0, newBuyingCustomers, 1, buyingCustomers.Length);
        buyingCustomers = newBuyingCustomers;
    }

    private void AddLucyToCustomers()
    {   // she will appear at the end of the level
        Customer[] newCustomers = new Customer[customers.Length+1];
        Array.Copy(customers, 0, newCustomers, 0, customers.Length);
        newCustomers[customers.Length] = lucyPrefab;
        customers = newCustomers;

        Dialogue[] newSmallTalkDialogues = new Dialogue[smallTalkDialogues.Length+1];
        Array.Copy(smallTalkDialogues, 0, newSmallTalkDialogues, 0, smallTalkDialogues.Length);
        newSmallTalkDialogues[smallTalkDialogues.Length] = lucyDialogue;
        smallTalkDialogues = newSmallTalkDialogues;

        bool[] newBuyingCustomers = new bool[buyingCustomers.Length+1];
        Array.Copy(buyingCustomers, 0, newBuyingCustomers, 0, buyingCustomers.Length);
        newBuyingCustomers[buyingCustomers.Length] = false;
        buyingCustomers = newBuyingCustomers;
    }

    private IEnumerator RunCustomers()
    {
        while (!OtherScreensController.Instance.storeIsOpen)
        {
            yield return null;
        }

        // wait muna
        yield return new WaitForSeconds(3f);
        
        // setup customers
        for(int i=0; i<customers.Length; i++)
        {
            InventoryController.Instance.CheckIfStoreIsEmpty();
            
            Customer customer = Instantiate(customers[i]);
            customer.smallTalkDialogue = null;
            customer.orderDialogue = null;
            customer.endingDialogue = null;

            // if has small talk ----------------------------------------------
            if (smallTalkDialogues[i] != null)
            {
                customer.hasSmallTalk = true;
                customer.smallTalkDialogue = smallTalkDialogues[i];
            }
            else
            {
                customer.hasSmallTalk = false;
            }

            // if customer will buy -------------------------------------------
            if (buyingCustomers[i])
            {
                customer.willBuy = true;
            }
            else
            {
                customer.willBuy = false;
            }

            WaypointMover customerMover = customer.GetComponent<WaypointMover>();
            customer.isDone = false;
            customer.gameObject.SetActive(true);

            TransactionController.Instance.SetCustomer(customer);
            CounterDisplayController.Instance.customerIsChecking = false;

            while (!customerMover.hasExited)
            {
                yield return null;
            }

            while (CounterDisplayController.Instance.MoneyIsStillOnCounter())
            {
                yield return null;
            }

            TransactionController.Instance.HideBudget();
            Destroy(customer.gameObject);
            
            // wait for 5 seconds before next customer appears
            yield return new WaitForSeconds(0f);

        }

        yield return StartCoroutine(LevelCompleted());

    }

    public void ResetCustomers()
    {
        foreach(Customer customer in customers) 
        {
            customer.smallTalkDialogue = customer.orderDialogue = customer.endingDialogue = null;
            customer.hasSmallTalk = customer.willBuy = false;
        }
    }

    private async void FadeTransition()
    {
        await ScreenFader.Instance.FadeOut();
        await ScreenFader.Instance.FadeIn();
    }

    private IEnumerator StartLevelTransition()
    {
        ScreenFader.Instance.StartFaded();
        var fadeTask = ScreenFader.Instance.FadeIn();

        while (!fadeTask.IsCompleted)
        {
            yield return null;
        }
    }

    public IEnumerator LevelCompleted()
    {
        isDone = true;
        LevelController.Instance.levelsLeft -= 1; 

        OtherScreensController.Instance.ShowTransitionDialogue(true);

        yield return new WaitForSeconds(3f);

        OtherScreensController.Instance.ShowTransitionDialogue(false);
        OtherScreensController.Instance.ShowScreen();
        
    }
}

public enum LevelType
{
    PreTest,
    Training,
    PostTest
}
