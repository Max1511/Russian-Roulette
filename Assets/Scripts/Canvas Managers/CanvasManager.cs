using UnityEngine;

public abstract class CanvasManager : MonoBehaviour
{
    protected Canvas canvas => gameObject.GetComponent<Canvas>();

    private void Awake()
    {
        canvas.enabled = false;
    }

    public virtual void Show()
    {
        canvas.enabled = true;
    }
    public virtual void Hide()
    {
        canvas.enabled = false;
    }
}
