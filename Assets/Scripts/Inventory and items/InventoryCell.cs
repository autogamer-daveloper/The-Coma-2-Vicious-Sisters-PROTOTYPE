using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;

public class InventoryCell : MonoBehaviour
{
    [Header("__ Item settings __")]
    [SerializeField] private string keyName = "Item_00";
    [SerializeField] private UnityEvent useThisItem;
    [Header("__ UI settings __")]
    [SerializeField] private bool isUsableItem = true;
    [SerializeField] private int usingItem = 1;
    [SerializeField] private Button useButton;
    [SerializeField] private TMP_Text countText;
    [SerializeField] private Image image;
    [SerializeField] private Color haveItem;
    [SerializeField] private Color emptyItem;

    private int itemCount;

    private void Start()
    {
        itemCount = KeyManager.GetIntKey(keyName);
        UpdateUI();
        if (isUsableItem)
        {
            useButton.onClick.AddListener(UseItem);
        }
    }

    private void OnDestroy() { if (isUsableItem) { useButton.onClick.RemoveListener(UseItem); } }

    internal void GetItem(int count)
    {
        itemCount += count;
        UpdateUI();
        KeyManager.SetIntKey(keyName, itemCount);
    }

    private void UseItem()
    {
        if (usingItem > itemCount) { return; }
        else
        {
            itemCount -= usingItem;
            KeyManager.SetIntKey(keyName, itemCount);
            UpdateUI();
            useThisItem.Invoke();
        }
    }

    private void UpdateUI()
    {
        if (itemCount <= 0)
        {
            itemCount = 0;
            image.color = emptyItem;
        }
        else
        {
            image.color = haveItem;
        }

        countText.text = itemCount.ToString();
    }

    internal int GetUsedCount()
    {
        return usingItem;
    }
}
