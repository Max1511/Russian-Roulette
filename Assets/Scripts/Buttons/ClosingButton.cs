using UnityEngine;
using UnityEngine.SceneManagement;

public class ClosingButton : MonoBehaviour
{
    public void OnClick()
    {
        SceneManager.LoadScene("Menu");
    }
}
