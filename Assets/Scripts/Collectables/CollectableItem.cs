using UnityEngine;

public class CollectableItem : MonoBehaviour
{
    [SerializeField] private CollectableSystem collectableSystem;
    [SerializeField] private int countOfItem = 5;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            collectableSystem.GotItem(countOfItem);
            Destroy(this.gameObject);
        }
    }
}
