using UnityEngine;

public class OpeningCanvasManager : CanvasManager
{
    [SerializeField] private AudioClip soundtrackPlayerIntrodution;

    private void Start()
    {
        SoundManager.Instance.Play(soundtrackPlayerIntrodution, AudioType.Soundtrack);
        canvas.enabled = true;
    }
}
