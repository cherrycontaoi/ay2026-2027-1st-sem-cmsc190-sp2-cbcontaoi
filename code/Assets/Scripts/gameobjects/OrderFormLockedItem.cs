using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OrderFormLockedItem : MonoBehaviour
{
    public Image itemImage;
    public TMP_Text itemName;
    public TMP_Text itemProfit;
    public Toggle unlockItem;
    public TMP_Text toggleLabel;

    public int itemID;

    public void SetFormItem(GameObject item)
    {
        itemImage.sprite = item.GetComponent<Image>().sprite;
        itemName.text = item.GetComponent<Item>().displayName;
        itemProfit.text = item.GetComponent<Item>().profit.ToString("F1"); // 1 decimal place only
        toggleLabel.text += item.GetComponent<Item>().priceToUnlock.ToString();

        itemID = item.GetComponent<Item>().itemID;
    }

}
