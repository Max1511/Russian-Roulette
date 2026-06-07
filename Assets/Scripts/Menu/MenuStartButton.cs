using UnityEngine.SceneManagement;
using UnityEngine;

public class MenuStartButton : MonoBehaviour
{
    public void OnClick()
    {
        SceneManager.LoadScene("Game");
    }
}
