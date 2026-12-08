using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class Display : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public int stock;
    public int ID;
    private SpriteRenderer spriteRenderer;
    public GameObject itemPrefab;
    public DisplayType displayType;

    [SerializeField] GameObject putBackIndicatorPrefab;
    [SerializeField] GameObject infoPanel;
    [SerializeField] TMP_Text itemName;
    [SerializeField] TMP_Text itemPrice;
    [SerializeField] TMP_Text profit;
    [SerializeField] TMP_Text displayStock;
    [SerializeField] Sprite emptyDisplay;
    private Sprite hasStockDisplay;

    private GameObject putbackIndicator;
    private GameObject indicator;
    private TMP_Text indicatorText;
    [SerializeField] private GameObject indicatorCanvas;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        hasStockDisplay = spriteRenderer.sprite;    // save original
        itemPrefab = gameObject.GetComponent<DisplayDragHandler>().itemPrefab;
        ID = itemPrefab.GetComponent<Item>().itemID;

        // instantiate indicator for when customer returns an item
        putbackIndicator = Instantiate(putBackIndicatorPrefab, indicatorCanvas.transform);
        RectTransform indicatorRect =  putbackIndicator.GetComponentInChildren<RectTransform>();
        
        indicatorRect.position = gameObject.transform.position + new Vector3(0.5f, 0.5f, 0f);

        indicator = putbackIndicator.transform.GetChild(0).gameObject;  // the actual sprite/element
        indicatorText = indicator.GetComponentInChildren<TMP_Text>();
        indicator.SetActive(false);
    
    }

    private void Update()
    {
        if (stock == 0 || displayType == DisplayType.Locked)
        {
            // Color newCol;
            // if(ColorUtility.TryParseHtmlString("#393939", out newCol)){
            //     spriteRenderer.color = newCol;
            // }
            
            if (emptyDisplay != null)
            {
                spriteRenderer.sprite = emptyDisplay;
            }
            else
            {
                Color color = spriteRenderer.color;
                color.a = 0f;
                spriteRenderer.color = color;
            }    
        }
        else
        {
            if (emptyDisplay != null)
            {
                spriteRenderer.sprite = hasStockDisplay;
            }
                Color color = spriteRenderer.color;
                color.a = 1f;
                spriteRenderer.color = color;
        }
    }

    public void DecreaseStock()
    {
        stock--;
    }

    public void IncreaseStock(int qty)
    {
        stock += qty;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // right click on the display to show info
        if (displayType == DisplayType.Locked || eventData.button == PointerEventData.InputButton.Left) return;
        
        // adjust position (to prevent info panel from being cropped)
        if (eventData.position.x >= Screen.width * 0.7f)
        {
            infoPanel.transform.position = eventData.position + new Vector2(-150f, -50f);
        }
        else
        {
            infoPanel.transform.position = eventData.position + new Vector2(150f, -50f);
        }
        
        itemName.text = itemPrefab.GetComponent<Item>().displayName;
        itemPrice.text = itemPrefab.GetComponent<Item>().sellingPrice.ToString("F2");
        profit.text = itemPrefab.GetComponent<Item>().profit.ToString("F2");
        displayStock.text = stock.ToString();
        
        infoPanel.SetActive(true);   
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (displayType == DisplayType.Locked || eventData.button == PointerEventData.InputButton.Left) return;
        infoPanel.SetActive(false);
    }

    public void PutBack(int qty)
    {
        IncreaseStock(qty);
        StartCoroutine(ShowIndicator(qty));
    }

    private IEnumerator ShowIndicator(int qty)
    {
        // Debug.Log("indicator is active!");
        indicatorText.text = qty.ToString();
        indicator.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        indicator.SetActive(false);
    }
}

public enum DisplayType
{
    Unlocked,
    Locked
}