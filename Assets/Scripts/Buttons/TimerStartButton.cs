using UnityEngine;

public class TimerStartButton : MonoBehaviour
{
    [SerializeField] private QuestionManager questionManager;
    [SerializeField] private Canvas canvasButtonTimer;
    [SerializeField] private QuestionTimer timer;

    public void OnClick()
    {
        canvasButtonTimer.enabled = false;
        questionManager.EnableAnswerOptions();
        timer.StartCountdown();
    }
}
