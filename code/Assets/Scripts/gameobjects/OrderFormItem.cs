using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OrderFormItem : MonoBehaviour
{
    public Image itemImage;
    public TMP_Text itemName;
    public TMP_Text itemPrice;
    public TMP_InputField quantity;

    public int itemID;

    public void SetFormItem(GameObject item)
    {
        itemImage.sprite = item.GetComponent<Image>().sprite;
        itemName.text = item.GetComponent<Item>().displayName;
        itemPrice.text = item.GetComponent<Item>().wholesalePrice.ToString("F1"); // 1 decimal place only
        quantity.text = "0";

        itemID = item.GetComponent<Item>().itemID;
    }
}
