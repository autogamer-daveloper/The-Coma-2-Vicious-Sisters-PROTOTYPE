using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CollectableSystem : MonoBehaviour
{
    [SerializeField] private TMP_Text itemCount;
    private int _itemCount = 0;
    [SerializeField] private AudioSource src;
    [SerializeField] private AudioClip clip;

    private void Start()
    {
        _itemCount = KeyManager.GetIntKey("Coins");
        itemCount.text = _itemCount.ToString();
    }

    internal void GotItem(int count)
    {
        _itemCount += count;
        itemCount.text = _itemCount.ToString();
        KeyManager.SetIntKey("Coins", _itemCount);
        src.PlayOneShot(clip);
    }
}
