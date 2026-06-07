using UnityEngine;

public class NextRoundCanvasManager : CanvasManager
{
    [SerializeField] private NextRoundText nextRoundText;
    public override void Show()
    {
        canvas.enabled = true;
        nextRoundText.UpdateText();
    }
    public override void Hide()
    {
        canvas.enabled = false;
    }
}
