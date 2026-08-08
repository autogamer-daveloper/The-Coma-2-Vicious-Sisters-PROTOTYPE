using UnityEngine;

public class CollectableSpawnerSystem : MonoBehaviour
{
    [SerializeField] private GlobalTimer globalTimer;
    [SerializeField] private int globalTimerId = 0;
    [SerializeField] private GameObject originalObject;
    [SerializeField] private Transform spawnPos;

    private bool _isSpawned = false;
    private int _savedNumber = -1;

    private void OnEnable()
    {
        bool isNewNumber = GetNumberGlobalTimer();
        if (_isSpawned == false && isNewNumber)
        {
            Vector3 spawnPosition = new Vector3(spawnPos.position.x, spawnPos.position.y, spawnPos.position.z);
            Instantiate(originalObject, spawnPosition, Quaternion.identity);
            SpawnedStatus(true);
        }
    }

    private bool GetNumberGlobalTimer()
    {
        int tempNum = globalTimer.GetNumberFromGlobalTimer(globalTimerId);
        if (tempNum > _savedNumber) { _savedNumber = tempNum; return true; }
        else { return false; }
    }

    internal void SpawnedStatus(bool status)
    {
        _isSpawned = status;
    }
}
