using UnityEngine.SceneManagement;
using UnityEngine;

public class MenuSettingsButton : MonoBehaviour
{
    public void OnClick()
    {
        SceneManager.LoadScene("Settings");
    }
}
