using UnityEngine;

public class CloseRulesButton : MonoBehaviour
{
    [SerializeField] private AudioClip soundManholeOpen;

    [SerializeField] private RulesCanvasManager rulesCanvasManager;
    [SerializeField] private OpeningCanvasManager openingCanvasManager;
    [SerializeField] private RouletteManholes rouletteManholes;

    public void OnClick()
    {
        openingCanvasManager.Show();
        rulesCanvasManager.Hide();
        rouletteManholes.OpenManhole(5);

        SoundManager.Instance.Stop(AudioType.Soundtrack);
        SoundManager.Instance.Play(soundManholeOpen, AudioType.SFX);
    }
}
