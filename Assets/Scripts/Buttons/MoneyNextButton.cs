using UnityEngine;

public class MoneyNextButton : MonoBehaviour
{
    [SerializeField] private Roulette roulette;
    [SerializeField] private QuestionBank questionBank;
    [SerializeField] private CanvasRouletteManager canvasRouletteManager;
    [SerializeField] private Canvas moneyCanvas;
    [SerializeField] private Canvas canvasNext;
    [SerializeField] private QuestionReadinessCanvasManager questionReadinessCanvasManager;

    public void OnClick()
    {
        moneyCanvas.enabled = false;

        if (Game.Instance.CurrentRoundIsFinal())
        {
            Game.Instance.MoveFinalPlayerOnCenter();
            canvasRouletteManager.Show();
            return;
        }

        if (Game.Instance.PlayersAnsweredMaximumQuestions() || questionBank.AllQuestionsAreUsed())
        {
            roulette.SetRoundEndSpinMode();
            canvasRouletteManager.Show();
            return;
        }

        questionReadinessCanvasManager.Show();
        Game.Instance.SetNextAnsweredPlayer();
    }
}
