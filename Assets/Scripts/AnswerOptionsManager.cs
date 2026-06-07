using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AnswerOptionsManager : MonoBehaviour
{
    [SerializeField] private QuestionManager questionManager;
    [SerializeField] private Button[] buttons;

    private int criticalLength = 10;
    private bool visible => gameObject.GetComponent<Canvas>().enabled;

    private void Awake()
    {
        gameObject.GetComponent<Canvas>().enabled = false;

        questionManager.CorrectAnswer += HighlightCorrectButton;
        questionManager.WrongAnswer += HighlightCorrectButton;
    }
    private void OnDestroy()
    {
        questionManager.CorrectAnswer -= HighlightCorrectButton;
        questionManager.WrongAnswer -= HighlightCorrectButton;
    }
    public void Show()
    {
        gameObject.GetComponent<Canvas>().enabled = true;

        for (int i = 0; i < buttons.Length; i++)
        {
            string answerText = questionManager.Question.AnswerOptions[i];
            buttons[i].GetComponentInChildren<TMP_Text>().text = answerText;

            buttons[i].GetComponentInChildren<TMP_Text>().fontSize = 24;
            if (answerText.Length > criticalLength)
            {
                buttons[i].GetComponentInChildren<TMP_Text>().fontSize = Math.Max(18, 24 - answerText.Length + criticalLength);
            }

            buttons[i].GetComponent<AnswerOptionButton>().SetDefaultColor();
        }
    }
    public void HighlightCorrectButton()
    {
        if (visible)
        {
            buttons[questionManager.correctAnswer].GetComponent<AnswerOptionButton>().Highlight();
        }
    }
    public void Hide()
    {
        gameObject.GetComponent<Canvas>().enabled = false;
    }
    public void EnableButtons()
    {
        foreach (var button in buttons)
        {
            button.GetComponent<AnswerOptionButton>().isActive = true;
        }
    }
    public void DisableButtons()
    {
        foreach (var button in buttons)
        {
            button.GetComponent<AnswerOptionButton>().isActive = false;
        }
    }
}