using TMPro;
using UnityEngine;

public class NextButton : MonoBehaviour
{
    [SerializeField] private Canvas canvasNext;
    [SerializeField] private CanvasRouletteManager canvasRouletteManager;
    [SerializeField] private QuestionCanvasManager questionCanvasManager;
    [SerializeField] private QuestionManager questionManager;
    [SerializeField] private RouletteManholes rouletteManholes;
    [SerializeField] private RouletteLight rouletteLight;
    [SerializeField] private MoneyManager moneyManager;
    [SerializeField] private MoneyText moneyText;
    [SerializeField] private Canvas moneyCanvas;
    [SerializeField] private Canvas closingCanvas;
    [SerializeField] private TMP_Text closingText;
    [SerializeField] private AudioClip soundOpenManholes;
    [SerializeField] private AudioClip soundSave;
    [SerializeField] private AudioClip finalSound;

    private bool answerIsCorrect = false;

    private void Awake()
    {
        questionManager.CorrectAnswer += ShowIfCorrectAnswer;
        questionManager.WrongAnswer += ShowIfWrongAnswer;
        questionManager.CancelAnswer += Hide;
    }
    private void OnDestroy() {
        questionManager.CorrectAnswer -= ShowIfCorrectAnswer;
        questionManager.WrongAnswer -= ShowIfWrongAnswer;
        questionManager.CancelAnswer -= Hide;
    }

    public void ShowIfCorrectAnswer()
    {
        canvasNext.enabled = true;
        answerIsCorrect = true;
    }
    public void ShowIfWrongAnswer()
    {
        canvasNext.enabled = true;
        answerIsCorrect = false;
    }
    public void Hide()
    {
        canvasNext.enabled = false;
    }
    public void OnClick()
    {
        questionManager.DestroyAnswerOptions();

        canvasNext.enabled = false;
        questionCanvasManager.Hide();

        if (answerIsCorrect)
        {
            moneyManager.AddMoneytoBank();

            if (Game.Instance.FinalQuestionCount == 2)
            {
                ShowFinalText();
                return;
            }
            if (Game.Instance.CurrentRoundIsFinal())
            {
                Game.Instance.SetNextFinalQuestion();
            }
            
            moneyCanvas.enabled = true;
            moneyText.StartCounter();
            return;
        }

        if (Game.Instance.CurrentRoundIsFinal())
        {
            SoundManager.Instance.Play(soundOpenManholes);

            for (var i = 0; i < Game.Instance.FatalCells; i++)
            {
                int manholeIndex = Random.Range(0, Game.MaxCells - 1);
                if (rouletteManholes.IsOpening(manholeIndex))
                {
                    i--;
                    continue;
                }
                if (Game.Instance.SelectedManhole == manholeIndex)
                {
                    Game.Instance.PlayerOut(0);
                }
                rouletteManholes.OpenManhole(manholeIndex);
            }

            if (Game.Instance.PlayerCount == 0)
            {
                ShowFinalText();
                return;
            }

            Game.Instance.SetNextFinalQuestion();
            canvasRouletteManager.Show();
            Invoke("PlaySaveSound", 2f);
            return;
        }

        canvasRouletteManager.Show();
    }

    private void PlaySaveSound()
    {
        rouletteLight.SetGeneralLight(Color.white);
        Game.Instance.MoveFinalPlayerOnCenter();
        SoundManager.Instance.Play(soundSave, AudioType.SFX);
    }

    private void PlayFinalSound()
    {
        SoundManager.Instance.Play(finalSound, AudioType.Soundtrack);
    }

    private void ShowFinalText()
    {
        closingCanvas.enabled = true;
        closingText.text = $"Победитель: {MoneyManager.FinalPlayerName}\nВыигрыш: {(Game.Instance.PlayerCount == 0 ? MoneyManager.FireproofSum : MoneyManager.Bank)}";
        Invoke("PlayFinalSound", 5f);
    }
}
