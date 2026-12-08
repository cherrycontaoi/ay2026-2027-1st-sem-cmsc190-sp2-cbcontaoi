using UnityEngine;
using UnityEngine.EventSystems;

public class MoneyDisplayDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private GameObject moneyPrefab;    // 20,50,100...
    public GameObject counterArea;  // where to put money
    private GameObject newMoney;
    private CanvasGroup canvasGroup;
    private MoneyDragHandler moneyDragHandler;
    private Money moneyComponent;

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (PauseController.IsGamePaused) return;

        newMoney = Instantiate(moneyPrefab, counterArea.transform);
        newMoney.transform.position = eventData.position;
        newMoney.name = moneyPrefab.name;
        newMoney.GetComponent<Money>().moneyDisplay = gameObject;

        canvasGroup = newMoney.GetComponent<CanvasGroup>();
        moneyDragHandler = newMoney.GetComponent<MoneyDragHandler>();
        moneyComponent = newMoney.GetComponent<Money>();

        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.6f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (PauseController.IsGamePaused) return;
        newMoney.transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (PauseController.IsGamePaused) return;

        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;

        moneyDragHandler.freshMoney = true;
        moneyDragHandler.OnEndDrag(eventData);

        // reset
        newMoney = null;
        canvasGroup = null;
        moneyDragHandler = null;
    }
}
