using UnityEngine;
using UnityEngine.EventSystems;

public class MoneyDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public GameObject counterAreaPanel;
    private Customer customer; 
    private Transform originalParent;
    private Vector3 originalPosition;
    private RectTransform counterArea;
    private RectTransform moneyDisplayArea;
    private Camera mainCamera;
    private CanvasGroup canvasGroup;
    private Money moneyComponent;
    public bool freshMoney;

    void Start()
    {
        mainCamera = Camera.main;
        canvasGroup = GetComponent<CanvasGroup>();
        moneyComponent = GetComponent<Money>();
        
        counterArea = GameObject.FindGameObjectWithTag("Counter Area").GetComponent<RectTransform>();
        moneyDisplayArea = moneyComponent.moneyDisplay.GetComponent<RectTransform>();
    }

    // to add: player can't drag if dialogue is active
    // player can drag anytime except when dialogue is active, 
    // if player is not giving change, money won't stay on the counter
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (PauseController.IsGamePaused) return;

        originalParent = transform.parent;  // save original parent 
        originalPosition = GetComponent<RectTransform>().anchoredPosition;   
        
        freshMoney = false;       

        GetComponent<RectTransform>().localScale = new Vector3(0.5f, 0.5f, 1f);
        transform.SetParent(transform.root);

        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.6f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (PauseController.IsGamePaused) return;
        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (PauseController.IsGamePaused) return;

        customer = FindAnyObjectByType<Customer>();
        
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;

        bool droppedInCounterArea = RectTransformUtility.RectangleContainsScreenPoint(
            counterArea, eventData.position, null
        );

        bool droppedInMoneyDisplay = RectTransformUtility.RectangleContainsScreenPoint(
            moneyDisplayArea, eventData.position, mainCamera
        );

        bool givenToCustomer = false;

        // for giving change 
        Vector2 worldPosition = mainCamera.ScreenToWorldPoint(eventData.position);
        RaycastHit2D hit = Physics2D.Raycast(worldPosition, Vector2.zero);

        if (hit.collider != null)
        {
            Debug.Log("Raycast hit: " + hit.collider.name);
            if (customer != null)
            {
                if (hit.transform == customer.transform)
                {
                    if (!CounterDisplayController.Instance.IsItTooMuch(moneyComponent.value))
                    {
                        givenToCustomer = true;
                    }
                    else
                    {
                        Debug.Log("Too much");
                    }
                }
            }

        }

        if (givenToCustomer && CounterDisplayController.Instance.customerIsWaitingForChange)
        {
            Debug.Log("Money given to customer: " + moneyComponent.value);
            CounterDisplayController.Instance.AddGivenChange(moneyComponent.value);
            Destroy(gameObject);
        }
        else
        {
            if (freshMoney)
            {
                if (droppedInCounterArea)
                {
                    transform.SetParent(counterArea);
                    GetComponent<RectTransform>().localScale = new Vector3(0.2f, 0.2f, 1.0f);
                }
                else
                {
                    Destroy(gameObject);
                }
            }
            else
            {
                if (droppedInCounterArea)
                {
                    transform.SetParent(counterArea);
                    GetComponent<RectTransform>().localScale = new Vector3(0.2f, 0.2f, 1.0f);
                }
                else if (droppedInMoneyDisplay) // dropped back into the money display tray
                {
                    Destroy(gameObject);
                }
                else
                {
                    transform.SetParent(originalParent); // snap back to original parent
                    GetComponent<RectTransform>().anchoredPosition = originalPosition;
                    GetComponent<RectTransform>().localScale = new Vector3(0.2f, 0.2f, 1.0f);
                }
            }
        }

    }
}
