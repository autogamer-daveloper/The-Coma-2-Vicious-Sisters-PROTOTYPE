using UnityEngine;

public class PlayerHealSystem : MonoBehaviour
{
    [SerializeField] private int heal = 25;
    [SerializeField] private InventoryCell healItem;
    [SerializeField] private PlayerMovement playerScript;

    public void Heal()
    {
        UseHealItem();
    }

    private void UseHealItem()
    {
        bool isUsed = playerScript.Heal(heal);
        if (!isUsed) {
            int usedItem = healItem.GetUsedCount();
            healItem.GetItem(usedItem);
        }
    }
}
