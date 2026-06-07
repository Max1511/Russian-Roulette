using UnityEngine;

[RequireComponent(typeof(RouletteLight))]
[RequireComponent(typeof(RouletteManholes))]
public class Roulette : MonoBehaviour
{
    [SerializeField] private AudioClip soundtrackRouletteStart;
    [SerializeField] private AudioClip soundtrackRouletteStop;
    [SerializeField] private AudioClip soundtrackPlayerSelected;
    [SerializeField] private AudioClip soundPlayerOut;
    [SerializeField] private AudioClip soundPlayerSave;

    [SerializeField] private QuestionReadinessCanvasManager questionReadinessCanvasManager;
    [SerializeField] private CanvasManholeButtonsManager canvasManholeButtonsManager;
    [SerializeField] private QuestionManager questionManager;
    [SerializeField] private Canvas moneyCanvas;
    [SerializeField] private NextRoundCanvasManager nextRoundCanvas;
    [SerializeField] private NextRoundText nextRoundText;

    public SpinMode SpinMode { get; private set; }

    private RouletteManholes rouletteManholes;
    private RouletteLight rouletteLight;

    private void Awake()
    {
        rouletteManholes = GetComponent<RouletteManholes>();
        rouletteLight = GetComponent<RouletteLight>();
        SetPlayerSelectionSpinMode();
        questionManager.WrongAnswer += SetPlayerAnsweredIncorrctlySpinMode;
    }

    private void Start()
    {
        Game.Instance.NextRound += SetPlayerSelectionSpinMode;
        Game.Instance.FinalRound += SetFinalSpinMode;
    }

    private void OnDestroy()
    {
        SpinMode.RouletteFinished -= FinishRotate;
        questionManager.WrongAnswer -= SetPlayerAnsweredIncorrctlySpinMode;
        Game.Instance.NextRound -= SetPlayerSelectionSpinMode;
    }

    public void StartRotation()
    {
        SpinMode.Start();
        StartCoroutine(SpinMode.Rotate());
        SoundManager.Instance.Play(soundtrackRouletteStart, AudioType.Soundtrack);
    }
    public void StopRotation()
    {
        SpinMode.Stop();
        SoundManager.Instance.Play(soundtrackRouletteStop, AudioType.Soundtrack);
    }
    public void SetPlayerSelectionSpinMode()
    {
        SpinMode = new SpinModePlayerSelection(rouletteLight);
        SpinMode.RouletteFinished -= FinishRotateForPlayerOut;
        SpinMode.RouletteFinished -= FinishRotateForRoundEnd;
        SpinMode.RouletteFinished += FinishRotate;
    }
    public void SetPlayerAnsweredIncorrctlySpinMode()
    {
        SpinMode = new SpinModePlayerAnsweredIncorrectly(rouletteLight);
        SpinMode.RouletteFinished -= FinishRotate;
        SpinMode.RouletteFinished -= FinishRotateForRoundEnd;
        SpinMode.RouletteFinished += FinishRotateForPlayerOut;
    }
    public void SetRoundEndSpinMode()
    {
        SpinMode = new SpinModeRoundEnd(rouletteLight);
        SpinMode.RouletteFinished -= FinishRotate;
        SpinMode.RouletteFinished -= FinishRotateForPlayerOut;
        SpinMode.RouletteFinished += FinishRotateForRoundEnd;
    }
    public void SetFinalSpinMode()
    {
        SpinMode = new SpinModeFinal(rouletteLight);
        questionManager.WrongAnswer -= SetPlayerAnsweredIncorrctlySpinMode;
        SpinMode.RouletteFinished -= FinishRotateForPlayerOut;
        SpinMode.RouletteFinished -= FinishRotateForRoundEnd;
        SpinMode.RouletteFinished += FinishRotateFinal;
    }

    private void FinishRotate()
    {
        SoundManager.Instance.Play(soundtrackPlayerSelected, AudioType.Soundtrack);
        questionReadinessCanvasManager.Show();
    }
    private void FinishRotateForPlayerOut()
    {
        if (SpinMode.isFatal)
        {
            Game.Instance.AnsweringPlayerOut();
            rouletteManholes.OpenManhole(Game.Instance.AnsweringPlayer.Index);
            rouletteLight.SetLightActive(Game.Instance.AnsweringPlayer.Index, false);
            nextRoundCanvas.Show();

            SoundManager.Instance.Stop(AudioType.Soundtrack);
            SoundManager.Instance.Play(soundPlayerOut, AudioType.SFX);
            return;
        }
        rouletteLight.SetLightColor(Game.Instance.AnsweringPlayer.Index, Color.white);
        moneyCanvas.enabled = true;

        SoundManager.Instance.Stop(AudioType.Soundtrack);
        SoundManager.Instance.Play(soundPlayerSave, AudioType.SFX);
    }
    private void FinishRotateForRoundEnd()
    {
        Game.Instance.LosingPlayerOut();
        rouletteManholes.OpenManhole(Game.Instance.LosingPlayer.Index);
        rouletteLight.SetLightActive(Game.Instance.LosingPlayer.Index, false);

        nextRoundCanvas.Show();

        SoundManager.Instance.Stop(AudioType.Soundtrack);
        SoundManager.Instance.Play(soundPlayerOut, AudioType.SFX);
    }
    private void FinishRotateFinal()
    {
        canvasManholeButtonsManager.Show();
    }
}