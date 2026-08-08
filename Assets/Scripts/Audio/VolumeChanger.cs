using UnityEngine;

public class VolumeChanger : MonoBehaviour
{
    [SerializeField] private AudioSource[] allSrc;

    private void Start() { ChangedVolume(); }
    
    public void ChangedVolume() { foreach (AudioSource src in allSrc) { src.volume = KeyManager.GetFloatKey("VolumeKey"); } }
}
