using UnityEngine;

public class MiniMapUIController : MonoBehaviour
{
    [SerializeField] private GameObject minimap;

    private bool _isUsingMinimap = false;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            MinimapAction(_isUsingMinimap);
        }
    }

    private void MinimapAction(bool isUsingMinimap)
    {
        if (isUsingMinimap)
        {
            minimap.SetActive(false);
            _isUsingMinimap = false;
        }
        else
        {
            minimap.SetActive(true);
            _isUsingMinimap = true;
        }
    }
}
