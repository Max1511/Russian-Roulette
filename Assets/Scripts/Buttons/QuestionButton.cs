using UnityEngine;

public class QuestionButton : MonoBehaviour
{
    [SerializeField] private QuestionReadinessCanvasManager questionReadinessCanvasManager;
    [SerializeField] private QuestionCanvasManager questionCanvasManager;

    [SerializeField] private QuestionManager questionManager;
    [SerializeField] private QuestionTimer timer;
    [SerializeField] private Canvas showAnswerOptionsCanvas;
    [SerializeField] private LabelCanvasManager labelCanvasManager;
    [SerializeField] private PlayerNameText playerNameText;

    public void OnClick()
    {
        questionReadinessCanvasManager.Hide();
        questionCanvasManager.Show();
        timer.Hide();
        showAnswerOptionsCanvas.enabled = true;
        labelCanvasManager.Hide();
        questionManager.CallQuestion();
        playerNameText.SetText();
    }
}
