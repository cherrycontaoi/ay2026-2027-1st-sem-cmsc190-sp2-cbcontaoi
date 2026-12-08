using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Item : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private GameObject gameController;
    [SerializeField] private string soundName;
    private BagController bagController;
    private Display display;

    private bool isInBasket;
    private bool isBeingDragged;
    private float holdDownStartTime;
    private float holdDownTime;

    [SerializeField] public string displayName;    // name in dialogue
    [SerializeField] public string supplementaryNameInfo;
    [SerializeField] public int itemID;
    [SerializeField] private int slotID;
    
    // vars for removing the item from the bag
    public GameObject holdObject;
    public Image holdIndicator;
    public bool isHolding = false;
    private float holdDuration = 1f;

    public float wholesalePrice;
    public float profit;    // profit is ~20% of the wholesalePrice, though it's fixed for other items
    public float sellingPrice;
    public float priceToUnlock;
    

    private void Start()
    {
        gameController = GameObject.Find("GameController");
        bagController = gameController.GetComponent<BagController>();
        
        holdObject = bagController.holdObject;
        holdIndicator = holdObject.GetComponent<Image>();
        holdObject.SetActive(false);
        display = InventoryController.Instance.GetDisplay(itemID);
        
    }

    private void Update()
    {
        if (isHolding)
        {
            holdIndicator.transform.position = gameObject.transform.position;
            holdIndicator.fillAmount = (Time.time - holdDownStartTime) / holdDuration;  // 2 secs
        }
    }

    // for removing item from the bag
    public void OnPointerDown(PointerEventData eventData)
    {
        if (PauseController.IsGamePaused) return;
        if (isInBasket && isBeingDragged==false)
        {
            SoundFXController.Play(soundName);
            Debug.Log("clicked!");
            holdDownStartTime = Time.time;
            isHolding = true;

            holdIndicator.fillAmount = 0;
            holdIndicator.gameObject.SetActive(true);
            holdIndicator.transform.position = gameObject.transform.position;
        }
    } 
    public void OnPointerUp(PointerEventData eventData)
    {
        if (PauseController.IsGamePaused) return;

        if (isInBasket && isBeingDragged==false && isHolding)
        {
            Debug.Log("unclicked!");
            holdDownTime = Time.time - holdDownStartTime;
            Debug.Log(holdDownTime);

            isHolding = false;
            holdIndicator.fillAmount = 0;
            holdIndicator.gameObject.SetActive(false);

            if (holdDownTime >= holdDuration)
            {
                SoundFXController.Play("ThudSound");
                Destroy(gameObject);        // remove from basket
                bagController.RemoveFromBag(slotID);
                display.PutBack(1);
            }
        }
    }

    public void PlacedInBasket()
    {
        GetComponent<Image>().SetNativeSize();
        // SoundFXController.Play("ThudSound");
        isInBasket = true;
        slotID = gameObject.GetComponentInParent<Slot>().slotID;
        Debug.Log(gameObject.name + " is dropped in the basket");
    }

    public void PutBack(int qty)
    {
        display.PutBack(qty);
    }

    public void BeingDragged()
    {
        isBeingDragged = true;
    }
    public void NotBeingDragged()
    {
        isBeingDragged = false;
    }

    public int GetSlotID()
    {
        return slotID;
    }

    public void SetSlotID(int ID)
    {
        slotID = ID;
    }

}