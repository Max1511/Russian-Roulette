using UnityEngine.SceneManagement;
using UnityEngine;

public class MenuBackButton : MonoBehaviour
{
    [SerializeField] private SettingsManager settingsManager;

    public void OnClick()
    {
        settingsManager.SaveToFile();
        SceneManager.LoadScene("Menu");
    }
}
