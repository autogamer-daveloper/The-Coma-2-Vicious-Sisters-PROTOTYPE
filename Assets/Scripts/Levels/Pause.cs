using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class Pause : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private GameObject pausePanel;
    [Space(10)]
    [Header("Buttons")]
    [SerializeField] private Button pause;
    [SerializeField] private Button resume;
    [SerializeField] private Button menu;

    private UnityAction _PauseGame;
    private UnityAction _Resume;
    private UnityAction _LoadMenu;

    private void Start()
    {
        _PauseGame = () => PauseGame(0);
        _Resume = () => Resume(1);
        _LoadMenu = () => LoadMenu(1);

        pause.onClick.AddListener(_PauseGame);
        resume.onClick.AddListener(_Resume);
        menu.onClick.AddListener(_LoadMenu);
    }

    private void OnDestroy()
    {
        pause.onClick.RemoveListener(_PauseGame);
        resume.onClick.RemoveListener(_Resume);
        menu.onClick.RemoveListener(_LoadMenu);
    }

    private void PauseGame(int time) { pausePanel.SetActive(true); Time.timeScale = time; }

    private void Resume(int time) { pausePanel.SetActive(false); Time.timeScale = time; }

    private void LoadMenu(int time) { Time.timeScale = time; SceneLoader.LoadScene(0); }
}
