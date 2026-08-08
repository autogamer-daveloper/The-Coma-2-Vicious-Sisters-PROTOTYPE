using UnityEngine;
using UnityEngine.UI;

public class Menu : MonoBehaviour
{
    [SerializeField] private GameObject levelsPanel;
    [SerializeField] private GameObject settingsPanel;

    [SerializeField] private Slider volumeSlider;

    [SerializeField] private LoadLevelButtons[] levelButtons;

    private void Start()
    {
        for (int i = 0; i < levelButtons.Length; i++)
        {
            int index = i;
            levelButtons[index].loadButton.onClick.AddListener(() => { LoadLevel(levelButtons[index].sceneId); });
        }
        SliderStartValue();
    }

    private void OnDestroy() { foreach (LoadLevelButtons lb in levelButtons) { lb.loadButton.onClick.RemoveAllListeners(); } }

    private void LoadLevel(int id) { SceneLoader.LoadScene(id); }

    public void _OpenLevelsPanel() { levelsPanel.SetActive(true); }
    public void _OpenSettingsPanel() { settingsPanel.SetActive(true); }

    public void _CloseLevelsPanel() { levelsPanel.SetActive(false); }
    public void _CloseSettingsPanel() { settingsPanel.SetActive(false); }

    public void Exit() { Debug.Log("Вы вышли из игры, но из-за особенностей редактора проолжаете тестирование."); Application.Quit(); }

    public void ChangedSliderValue() { KeyManager.SetFloatKey("VolumeKey", volumeSlider.value); }
    private void SliderStartValue()
    {
        float savedVolume = KeyManager.GetFloatKey("VolumeKey");
        volumeSlider.value = savedVolume;
    }
}

[System.Serializable]
public class LoadLevelButtons
{
    public int sceneId = 1;
    public Button loadButton;
}