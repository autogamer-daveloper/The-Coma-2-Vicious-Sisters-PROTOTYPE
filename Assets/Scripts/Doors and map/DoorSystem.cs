using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class DoorSystem : MonoBehaviour
{
    [Header("__ Minimap __")]
    [SerializeField] private MiniYouController minimapController;
    [Header("__ Location Settings __")]
    [SerializeField] private GameObject locationFrom; // текущая локация
    [SerializeField] private GameObject locationTo; // следующая локация
    [SerializeField] private Transform player; // Игрок
    [SerializeField] private Transform coordTo; // Куда телепортировать
    [SerializeField] private float delay = 0.5f; // Задержка
    [SerializeField] private bool _isEnterToRoom = false;
    [SerializeField] private bool _isSafeRoom = false;
    [Header("__ UI __")]
    [SerializeField] private Animation teleportPanel; // панель телепорта
    [Header("__ Settings __")]
    [SerializeField] private GameObject tip;
    [Header("__ Monster systems __")]
    [SerializeField] private bool isMonsterRoom = false;
    [SerializeField] private bool isMonsterRoomExit = false;
    [SerializeField] private int roomMonsterId = 0;
    [SerializeField] private MonsterSystem[] monsterSystems;

    private bool _canUseDoor = false;

    private void OnTriggerEnter2D(Collider2D other) { if (other.CompareTag("Player")) { tip.SetActive(true); _canUseDoor = true; } }
    private void OnTriggerExit2D(Collider2D other) { if (other.CompareTag("Player")) { tip.SetActive(false); _canUseDoor = false; } }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && _canUseDoor) { StartCoroutine(Teleportation()); }
    }

    IEnumerator Teleportation()
    {
        if(isMonsterRoomExit) { monsterSystems[roomMonsterId].TriggerState(false); }
        teleportPanel.Play();
        foreach (MonsterSystem sys in monsterSystems) { sys.Teleported(_isSafeRoom, coordTo); }
        yield return new WaitForSeconds(delay);
        player.position = coordTo.position;
        locationFrom.SetActive(false);
        locationTo.SetActive(true);
        if (_isEnterToRoom)
        {
            minimapController.SetCorridorStatus(false);
        }
        else
        {
            minimapController.SetCorridorStatus(true);
        }
        if(isMonsterRoom) { monsterSystems[roomMonsterId].TriggerState(true); }
    }
}
