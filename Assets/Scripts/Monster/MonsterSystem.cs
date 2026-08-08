using UnityEngine;
using System.Collections;

public class MonsterSystem : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private GameObject monster;
    [SerializeField] private Transform startPos;
    [SerializeField] private GameObject tip;

    private bool isActiveTrigger = false;
    private GameObject _monster;
    private Transform teleportPosition;
    private float delay = 2.5f;

    private bool _canSpawn = false;
    private bool _isChasingYou = false;

    private void OnTriggerEnter2D(Collider2D other) { if (other.CompareTag("Player") && isActiveTrigger == true && _isChasingYou == false) { tip.SetActive(true); _canSpawn = true; } }
    private void OnTriggerExit2D(Collider2D other) { if (other.CompareTag("Player") && isActiveTrigger == true && _isChasingYou == false) { tip.SetActive(false); _canSpawn = false; } }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Z) && _canSpawn && _isChasingYou == false && isActiveTrigger == true)
        {
            _isChasingYou = true;
            _canSpawn = false;
            tip.SetActive(false);
            Vector3 startPosition = new Vector3(startPos.position.x, startPos.position.y, startPos.position.z);
            _monster = Instantiate(monster, startPosition, Quaternion.identity);
            MonsterLogic logic = _monster.GetComponent<MonsterLogic>();
            logic.GetPlayerTransform(player);
            logic.ConnectMonsterSystem(this);
        }
    }

    internal void Teleported(bool inSafeRoom, Transform teleportTo)
    {
        if (inSafeRoom)
        {
            StartCoroutine(DeleteMonster());
        }
        else
        {
            StartCoroutine(Teleportation(teleportTo));
        }
    }

    IEnumerator DeleteMonster()
    {
        yield return new WaitForSeconds(0.5f);
        DestroyMonster();
    }

    IEnumerator Teleportation(Transform tp)
    {
        yield return new WaitForSeconds(0.5f);
        if(_monster != null) { _monster.SetActive(false); }
        yield return new WaitForSeconds(delay);
        if(_monster != null) { _monster.transform.position = tp.position; }
        if(_monster != null) { _monster.SetActive(true); }
    }

    internal void TriggerState(bool status) { isActiveTrigger = status; }

    internal void DestroyMonster()
    {
        if(_monster != null) { _monster.SetActive(false); }
        Destroy(_monster);
        _isChasingYou = false;
    }
}
