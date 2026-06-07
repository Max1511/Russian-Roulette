using UnityEngine;

public class QuestionCanvasManager : CanvasManager
{
    [SerializeField] private AudioClip soundtrackQuestion;

    public override void Show()
    {
        canvas.enabled = true;
        SoundManager.Instance.Play(soundtrackQuestion, AudioType.Soundtrack);
    }
    public override void Hide()
    {
        canvas.enabled = false;
    }
}
