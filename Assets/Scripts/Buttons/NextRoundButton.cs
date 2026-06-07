using UnityEngine;

public class NextRoundButton : MonoBehaviour
{
    [SerializeField] private AudioClip soundtrackRoundEnd;
    [SerializeField] private AudioClip soundtrackRound;
    [SerializeField] private AudioClip soundtrackFinalRound;
    [SerializeField] private AudioClip soundtrackClosing;

    [SerializeField] private NextRoundCanvasManager canvasNextRound;
    [SerializeField] private CanvasRouletteManager canvasRouletteManager;
    [SerializeField] private Canvas canvasClosing;
    [SerializeField] private RouletteManholes rouletteManholes;
    [SerializeField] private RouletteLight rouletteLight;

    public void OnClick()
    {
        canvasNextRound.Hide();
        rouletteManholes.CloseAllManholes();

        SoundManager.Instance.Play(soundtrackRoundEnd, AudioType.Soundtrack);

        Invoke("NextAction", 5f);
    }

    public void NextAction()
    {
        if (Game.Instance.CurrentRoundIsFinal())
        {
            canvasClosing.enabled = true;
            SoundManager.Instance.Play(soundtrackClosing, AudioType.Soundtrack);
            return;
        }

        Game.Instance.StartNextRound();
        canvasRouletteManager.Show();
        rouletteLight.SetGeneralLight(Color.white);

        if (Game.Instance.CurrentRoundIsFinal())
        {
            MoneyManager.SaveMoney();
            SoundManager.Instance.Play(soundtrackFinalRound, AudioType.Soundtrack);
        }
        else
        {
            SoundManager.Instance.Play(soundtrackRound, AudioType.Soundtrack);
        }
    }
}