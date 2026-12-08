using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class ItemDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private Transform originalParent; // slot
    private CanvasGroup canvasGroup;
    private BagController bagController;
    private bool freshItem;     // dragged from display
    private Item itemComponent;
    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        bagController = FindAnyObjectByType<BagController>();
        itemComponent = gameObject.GetComponent<Item>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (PauseController.IsGamePaused) return;

        itemComponent.isHolding = false;
        itemComponent.holdIndicator.fillAmount = 0;
        itemComponent.holdIndicator.gameObject.SetActive(false);

        itemComponent.BeingDragged();
        originalParent = transform.parent;  // save the original parent
        freshItem = false;

        transform.SetParent(transform.root);    // ensure above any other canvas

        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.6f;   // semi-transparent during drag
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (PauseController.IsGamePaused) return;
        transform.position = eventData.position;    // follow the mouse
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (PauseController.IsGamePaused) return;
        canvasGroup.blocksRaycasts = true;  //enable raycasts
        canvasGroup.alpha = 1f;

        Slot dropSlot = eventData.pointerEnter?.GetComponent<Slot>();   // slot to drop item to
        if (dropSlot == null)
        {
            GameObject item = eventData.pointerEnter;
            if (item != null)
            {
                dropSlot = item.GetComponentInParent<Slot>();
            }
        }

        // item is fresh from display (no parent slot)
        if (freshItem)
        {
            // int itemSlotID = gameObject.GetComponent<Item>().GetSlotID();
            
            // dropSlot = basketController.GetFreshItemSlot(itemSlotID);


            if (dropSlot != null)
            {
                if (dropSlot.currentItem != null)
                {
                    int itemSlotID = bagController.GetFirstEmptySlotID();   
                    dropSlot = bagController.GetSlotWithID(itemSlotID);  
                }
                transform.SetParent(dropSlot.transform);
                dropSlot.currentItem = gameObject;
                bagController.AddToBag(gameObject, dropSlot.slotID);
                itemComponent.PlacedInBasket();
                
                Display display = InventoryController.Instance.GetDisplay(itemComponent.itemID);
                display.DecreaseStock();

                GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                GetComponent<RectTransform>().anchorMin = new Vector2(0.5f,0.5f);
                GetComponent<RectTransform>().anchorMax = new Vector2(0.5f,0.5f);
            }
            // if (dropSlot != null)
            // {
            //     if (dropSlot.currentItem != null)
            //     {
            //         Destroy(dropSlot.currentItem);      // replace item
            //         basketController.DecrementNoOfItems();
            //     }

            //     transform.SetParent(dropSlot.transform);
                
            //     dropSlot.currentItem = gameObject;
                

            //     basketController.AddToBasket(gameObject, dropSlot.slotID);
                
            //     itemComponent.PlacedInBasket();
                
            //     GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            //     GetComponent<RectTransform>().anchorMin = new Vector2(0.5f,0.5f);
            //     GetComponent<RectTransform>().anchorMax = new Vector2(0.5f,0.5f);
            // }
            else
            {
                Destroy(gameObject);        // not dropped in the basket
            }
        }


        // item is just being moved 
        else
        {
            Slot originalSlot = originalParent.GetComponent<Slot>();

            if(dropSlot != null)    // if slot is not empty
            {
                if(dropSlot.currentItem != null)
                {
                    dropSlot.currentItem.transform.SetParent(originalSlot.transform);
                    dropSlot.currentItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

                    originalSlot.currentItem = dropSlot.currentItem;
                    dropSlot.currentItem = gameObject;

                    bagController.SwapInBag(originalSlot.slotID, dropSlot.slotID);
                    // basketController.MoveInBasket(gameObject, dropSlot.slotID);
                }
                else
                {
                    originalSlot.currentItem = null;
                    dropSlot.currentItem = gameObject;

                    bagController.EmptySlot(originalSlot.slotID);    // remove from items
                    bagController.MoveInBag(gameObject, dropSlot.slotID);
                }

                // move item to drop slot
                transform.SetParent(dropSlot.transform);
            }
            else
            {
                // no slot under drop point
                transform.SetParent(originalParent);    // snap back to orig parent
            }
            GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            itemComponent.PlacedInBasket();
        }
        
        itemComponent.NotBeingDragged();

    }


    public void ItemIsFresh()
    {
        freshItem = true;
        originalParent = null;
    }

}
