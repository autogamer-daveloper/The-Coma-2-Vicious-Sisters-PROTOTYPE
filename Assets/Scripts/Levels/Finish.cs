using UnityEngine;
using UnityEngine.UI;

public class Finish : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private GameObject finishPanel;
    [Space(10)]
    [Header("Buttons")]
    [SerializeField] private Button nextLevel;
    [SerializeField] private Button backToMenu;
    [Space(10)]
    [Header("Next scene index")]
    [SerializeField] private int nextSceneIndex = 1;

    private void Start()
    {
        nextLevel.onClick.AddListener(NextLevel);
        backToMenu.onClick.AddListener(BackToMenu);
    }

    private void OnDestroy()
    {
        nextLevel.onClick.RemoveListener(NextLevel);
        backToMenu.onClick.RemoveListener(BackToMenu);
    }

    private void NextLevel() { GoTime(); SceneLoader.LoadScene(nextSceneIndex); }
    private void BackToMenu() { GoTime(); SceneLoader.LoadScene(0); }

    public void ShowFinishPanel()
    {
        finishPanel.SetActive(true);
        Time.timeScale = 0;
    }

    private void GoTime() { Time.timeScale = 1; }
}
