using UnityEngine;

public class RulesButton : MonoBehaviour
{
    [SerializeField] private AudioClip soundtrackRules;

    [SerializeField] private RulesCanvasManager rulesCanvasManager;
    [SerializeField] private OpeningCanvasManager openingCanvasManager;
    public void OnClick()
    {
        rulesCanvasManager.Show();
        openingCanvasManager.Hide();

        SoundManager.Instance.Play(soundtrackRules, AudioType.Soundtrack);
    }
}
