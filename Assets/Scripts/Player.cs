using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum AnswerCorrectness
{
    None,
    Correct,
    Wrong
}

public class Player : MonoBehaviour
{
    [SerializeField] public int Index;
    [SerializeField] private Image image;
    [SerializeField] private Button button;
    [SerializeField] private TextMeshProUGUI displayText;

    [SerializeField] private Rigidbody _rigitbody;

    public string Name;
    public AnswerCorrectness[] AnswersCorrectness;
    public bool IsFallen => isFallen;
    public int CurrentAnswersCount { get; private set; } = 0;
    public int CurrentCorrectAnswersCount { get; private set; } = 0;
    
    private bool isFallen = false;

    private void Awake()
    {
        for (int i = 0; i < AnswersCorrectness.Length; i++)
        {
            AnswersCorrectness[i] = AnswerCorrectness.None;
        }
    }
    private void Start()
    {
        Game.Instance.NextRound += ResetAnswers;
        Game.Instance.FinalRound += ResetAnswers;
    }
    private IEnumerator WaitDestroy()
    {
        yield return new WaitForSeconds(2f);

        _rigitbody.useGravity = false;
        gameObject.SetActive(false);
    }
    public void SetName(string name)
    {
        Name = name;
        displayText.text = name;
        Debug.Log(name);
    }
    public void SetImage(Sprite sprite)
    {
        image.sprite = sprite;
    }
    public void SetCorrectAnswer()
    {
        AnswersCorrectness[CurrentAnswersCount] = AnswerCorrectness.Correct;
        CurrentAnswersCount++;
        CurrentCorrectAnswersCount++;
    }
    public void SetWrongAnswer()
    {
        AnswersCorrectness[CurrentAnswersCount] = AnswerCorrectness.Wrong;
        CurrentAnswersCount++;
    }
    public void SetCancelAnswer()
    {
        if (AnswersCorrectness[CurrentAnswersCount] == AnswerCorrectness.Correct) {
            CurrentCorrectAnswersCount--;
        }

        AnswersCorrectness[CurrentAnswersCount] = AnswerCorrectness.None;
        CurrentAnswersCount--;
    }
    public void ResetAnswers()
    {
        CurrentAnswersCount = 0;
        CurrentCorrectAnswersCount = 0;
        for (int i = 0; i < AnswersCorrectness.Length; i++)
        {
            AnswersCorrectness[i] = AnswerCorrectness.None;
        }
    }
    public void Fall()
    {
        _rigitbody.useGravity = true;
        button.gameObject.SetActive(false);
        isFallen = true;

        StartCoroutine(WaitDestroy());
    }
}