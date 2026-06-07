using TMPro;
using UnityEngine;

public class RouletteButton : MonoBehaviour
{
    [SerializeField] private CanvasRouletteManager canvasRouletteManager;
    [SerializeField] private Roulette roulette;
    [SerializeField] private RouletteManholes rouletteManholes;
    [SerializeField] private TMP_Text buttonText;

    private string textLaunch = "Запустить механизм";
    private string textStop = "Остановить механизм";

    public void OnClick()
    {
        rouletteManholes.CloseAllManholes();

        if (roulette.SpinMode.state == SpinState.Stopped) {
            roulette.StartRotation();
            buttonText.text = textStop;
            return;
        }
        canvasRouletteManager.Hide();
        buttonText.text = textLaunch;
        roulette.StopRotation();
    }
}
