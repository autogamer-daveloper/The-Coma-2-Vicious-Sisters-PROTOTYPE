using UnityEngine;

public class MiniYouController : MonoBehaviour
{
    [SerializeField] private Transform playerHead;
    [SerializeField] private Transform miniYou;

    [SerializeField] private bool _isOnMainCorridor = true;

    private void Update()
    {
        if (_isOnMainCorridor) { miniYou.position = playerHead.position; }
    }

    internal void SetCorridorStatus(bool status) { _isOnMainCorridor = status; }
}
