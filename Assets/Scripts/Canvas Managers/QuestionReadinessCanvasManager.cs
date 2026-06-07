using UnityEngine;

public class QuestionReadinessCanvasManager : CanvasManager
{
    [SerializeField] private AudioClip soundNextQuestion;

    public override void Show()
    {
        canvas.enabled = true;
        SoundManager.Instance.Play(soundNextQuestion, AudioType.SFX);
    }
}
