using UnityEngine;
using UnityEngine.UI;

public class LabelCanvasManager : CanvasManager
{
    [SerializeField] private Image[] labels;
    [SerializeField] private Image[] images;
    [SerializeField] private Sprite correctIcon;
    [SerializeField] private Sprite wrongIcon;
    [SerializeField] private QuestionManager questionManager;

    private Player answeringPlayer => Game.Instance.AnsweringPlayer;

    private Image label;
    private Image image;

    private void Start()
    {
        questionManager.CorrectAnswer += UpdateCurrentIcon;
        questionManager.WrongAnswer += UpdateCurrentIcon;
    }

    public override void Show()
    {
        canvas.enabled = true;
        for (int i = 0; i < Game.Instance.MaxAnswersCount; i++)
        {
            UpdateIcon(i);
        }
    }
    public override void Hide()
    {
        canvas.enabled = false;
    }
    public void UpdateCurrentIcon()
    {
        UpdateIcon(answeringPlayer.CurrentAnswersCount - 1);
    }
    private void UpdateIcon(int index)
    {
        switch (answeringPlayer.AnswersCorrectness[index])
        {
            case AnswerCorrectness.None:
                SetEmptyIcon(index);
                break;
            case AnswerCorrectness.Correct:
                SetCorrectIcon(index);
                break;
            case AnswerCorrectness.Wrong:
                SetWrongIcon(index);
                break;
        }
    }
    private void SetEmptyIcon(int index)
    {
        SetLabelAndImage(index);
        label.color = Color.white;
        image.enabled = false;
    }
    private void SetCorrectIcon(int index)
    {
        SetLabelAndImage(index);
        label.color = Color.green;
        image.enabled = true;
        image.sprite = correctIcon;
    }
    private void SetWrongIcon(int index)
    {
        SetLabelAndImage(index);
        label.color = Color.red;
        image.enabled = true;
        image.sprite = wrongIcon;
    }

    private void SetLabelAndImage(int index)
    {
        label = labels[index];
        image = images[index];
    }
}
