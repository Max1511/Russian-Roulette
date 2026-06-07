using UnityEngine;
using UnityEngine.UI;

public class AnswerOptionButton : MonoBehaviour
{
    [SerializeField] private QuestionManager questionManager;
    [SerializeField] private AnswerOptionsManager answerOptionsManager;
    [SerializeField] private int index;

    public bool isActive = false;

    private Color defaultColor = new Color(1f, 1f, 1f, 0f);
    private Color highlightColor = new Color(1f, 1f, 1f, 0.2f);

    private void Update()
    {
        if (GetComponentInParent<Canvas>().enabled && Input.GetKeyDown(KeyCode.Alpha1 + index))
        {
            OnClick();
        }
    }

    public void OnClick()
    {
        if (isActive) {
            answerOptionsManager.DisableButtons();
            questionManager.Answer(index);
        }
    }
    public void SetDefaultColor()
    {
        GetComponent<Image>().color = defaultColor;
    }
    public void Highlight()
    {
        GetComponent<Image>().color = highlightColor;
    }
}