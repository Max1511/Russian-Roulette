using UnityEngine;
using UnityEngine.UI;

public class ShowAnswerOptionsButton : MonoBehaviour
{
    [SerializeField] private QuestionTimer questionTimer;
    [SerializeField] private LabelCanvasManager labelCanvasManager;
    [SerializeField] private QuestionManager questionManager;
    [SerializeField] private Canvas canvasButtonAnswerOptions;
    [SerializeField] private Canvas canvasButtonStartTimer;

    public void OnClick()
    {
        questionTimer.Show();
        labelCanvasManager.Show();
        canvasButtonAnswerOptions.enabled = false;
        canvasButtonStartTimer.enabled = true;

        questionManager.ShowAnswerOptions();
    }
}
