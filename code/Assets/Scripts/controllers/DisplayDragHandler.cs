using System.Numerics;
using UnityEngine;
using UnityEngine.EventSystems;

public class DisplayDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] public GameObject itemPrefab;
    [SerializeField] private string audioName;
    public GameObject basketPanel;
    private Display display;
    private BagController bagController;
    private GameObject newItem;
    private CanvasGroup canvasGroup;
    private ItemDragHandler itemDragHandler;
    private Item itemComponent;
    private bool isDragging;

    private void Start()
    {
        bagController = FindAnyObjectByType<BagController>();
        display = GetComponent<Display>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (PauseController.IsGamePaused || display.stock == 0) return;

        // no plastic bag yet
        if (!CounterDisplayController.Instance.CanUserStartDragging())
        {
            isDragging = false;
            Debug.Log("Choose a bag first!");
            return;
        }

        // basket is full
        if (bagController.GetNumOfOccupiedSlots() == 9)
        {
            isDragging = false;
            Debug.Log("The basket is full, put back an item first before adding again.");
            return;
        }
        
        isDragging = true;
        SoundFXController.Play(audioName);

        newItem = Instantiate(itemPrefab,basketPanel.transform);
        newItem.transform.position = eventData.position;
        newItem.name = itemPrefab.name;
    

        canvasGroup = newItem.GetComponent<CanvasGroup>();
        itemDragHandler = newItem.GetComponent<ItemDragHandler>();
        itemComponent = newItem.GetComponent<Item>();


        itemComponent.BeingDragged();
        itemDragHandler.ItemIsFresh();

        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.6f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (PauseController.IsGamePaused) return;
        if (!isDragging) return;
        newItem.transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (PauseController.IsGamePaused) return;
        if (!isDragging) return;

        // SoundFXController.Play("ThudSound");

        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;
        
        // display.DecreaseStock();

        itemDragHandler.OnEndDrag(eventData);

        // clear
        newItem = null;
        canvasGroup = null;
        itemDragHandler = null;

        isDragging = false;
        
    }
    

}
