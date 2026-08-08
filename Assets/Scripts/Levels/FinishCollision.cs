using UnityEngine;
using UnityEngine.Events;

public class FinishCollision : MonoBehaviour
{
    [SerializeField] private string compareTag = "Player";
    [Space(10)]
    [SerializeField] private UnityEvent onCollisionDetected;

    private void OnTriggerEnter2D(Collider2D other) { if(other.CompareTag(compareTag)) { onCollisionDetected.Invoke(); }}
}
