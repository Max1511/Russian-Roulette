using UnityEngine;

public class StartGameButton : MonoBehaviour
{
    [SerializeField] private AudioClip soundtrackRound;

    [SerializeField] private OpeningCanvasManager openingCanvasManager;
    [SerializeField] private CanvasRouletteManager canvasRouletteManager;
    [SerializeField] private RouletteManholes rouletteManholes;
    [SerializeField] private RoundTitleText roundTitleText;

    public void OnClick()
    {
        canvasRouletteManager.Show();
        openingCanvasManager.Hide();
        rouletteManholes.CloseAllManholes();

        roundTitleText.Show();

        SoundManager.Instance.Play(soundtrackRound, AudioType.Soundtrack);
    }
}
