using UnityEngine;

public class KeyManager : MonoBehaviour
{
    internal static void SetIntKey(string keyName, int count) { PlayerPrefs.SetInt(keyName, count); }

    internal static int GetIntKey(string keyName)
    {
        int i = 0;
        i = PlayerPrefs.GetInt(keyName, 0);
        return i;
    }

    internal static void SetFloatKey(string keyName, float count) { PlayerPrefs.SetFloat(keyName, count); }

    internal static float GetFloatKey(string keyName)
    {
        float i = 0f;
        i = PlayerPrefs.GetFloat(keyName, 0f);
        return i;
    }
}
