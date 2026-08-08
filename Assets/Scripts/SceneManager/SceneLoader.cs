using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    internal static void LoadScene(int id) { SceneManager.LoadScene(id); }
}
