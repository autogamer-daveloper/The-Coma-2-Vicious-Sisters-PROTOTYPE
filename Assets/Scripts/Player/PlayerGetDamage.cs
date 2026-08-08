using UnityEngine;

public class PlayerGetDamage : MonoBehaviour
{
    [SerializeField] private PlayerMovement playerScript;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            MonsterLogic monster = other.GetComponent<MonsterLogic>();
            monster.DestroyYourself();
            int tempDamage = monster.GetDamage();
            playerScript.GetDamage(tempDamage);
        }
        if (other.CompareTag("Collectable"))
        {
            Collectable item = other.GetComponent<Collectable>();
            item.CanGetItem(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Collectable"))
        {
            Collectable item = other.GetComponent<Collectable>();
            item.CanGetItem(false);
        }
    }
}
