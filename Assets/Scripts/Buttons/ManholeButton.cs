using UnityEngine;

public class ManholeButton : MonoBehaviour
{
    [SerializeField] private CanvasManholeButtonsManager canvasManholeButtonsManager;
    [SerializeField] private QuestionReadinessCanvasManager questionReadinessCanvasManager;
    [SerializeField] private int index;

    public void OnClick()
    {
        questionReadinessCanvasManager.Show();
        canvasManholeButtonsManager.Hide();
        Game.Instance.MoveFinalPlayerOnManhole(index);
        Game.Instance.SelectedManhole = index;
    }
}