using UnityEngine;

public class Collectable : MonoBehaviour
{
    [SerializeField] private InventoryCell invCell;
    [SerializeField] private GameObject tip;
    [SerializeField] private int count = 3;
    [SerializeField] private CollectableSpawnerSystem collectableSpawnerSystem;

    private bool _canGetItem = false;

    internal void CanGetItem(bool status)
    {
        _canGetItem = status;
        tip.SetActive(status);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.G) && _canGetItem)
        {
            GetItem();
            CanGetItem(false);
        }
    }

    private void GetItem()
    {
        invCell.GetItem(count);
        collectableSpawnerSystem.SpawnedStatus(false);
        Destroy(this.gameObject);
    }
}
