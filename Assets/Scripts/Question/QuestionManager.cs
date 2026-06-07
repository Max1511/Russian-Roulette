using System;
using System.Reflection;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(QuestionBank))]
public class QuestionManager : MonoBehaviour
{
    [SerializeField] private AudioClip soundCorrectAnswer;
    [SerializeField] private AudioClip soundWrongAnswer;
    [SerializeField] private AudioClip soundtrackWrongAnswer;

    [SerializeField] private TMP_Text text;
    [SerializeField] private QuestionTimer timer;
    [SerializeField] private RouletteManholes rouletteManholes;

    [SerializeField] private GameObject object2AnswerOptions;
    [SerializeField] private GameObject object3AnswerOptions;
    [SerializeField] private GameObject object4AnswerOptions;
    [SerializeField] private GameObject object5AnswerOptions;

    public Question Question { get; private set; }
    public int AnswerOptionsCount { get; private set; } = 0;
    public int correctAnswer { get; private set; } = 0;
    public Player AnsweringPlayer => Game.Instance.AnsweringPlayer;

    public event Action CorrectAnswer;
    public event Action WrongAnswer;
    public event Action CancelAnswer;

    private QuestionBank bank;
    private GameObject objectAnswerOptions;
    private float waitingTime = 1.9f;

    private void Awake()
    {
        bank = GetComponent<QuestionBank>();
        timer.TimeOut += NotAnswer;
    }

    public void CallQuestion()
    {
        timer.Hide();

        if (bank.AllQuestionsAreUsed())
        {
            return;
        }
        
        if (Game.Instance.CurrentRoundIsFinal())
        {
            Question = bank.GetQuestion(0);
        }
        else
        {
            int random = UnityEngine.Random.Range(0, bank.GetQuestionListCount());
            Question = bank.GetQuestion(random);
        }
        AnswerOptionsCount = Question.AnswerOptions.Length;
        text.text = Question.Text;

        InstantiateObjectAnswerOptions();

        correctAnswer = Question.CorrectAnswer - 1;
    }

    public void Answer(int index)
    {
        timer.PauseCountdown();
        if (correctAnswer == index)
        {
            SoundManager.Instance.Stop(AudioType.Soundtrack);
            SoundManager.Instance.Play(soundCorrectAnswer, AudioType.SFX);
            Invoke("CallCorrectAnswer", waitingTime);
            return;
        }
        NotAnswer();
    }
    public void NotAnswer()
    {
        SoundManager.Instance.Stop(AudioType.Soundtrack);
        SoundManager.Instance.Play(soundWrongAnswer, AudioType.SFX);
        Invoke("CallWrongAnswer", waitingTime);

        if (!Game.Instance.CurrentRoundIsFinal() )
        {
            Invoke("SoundWrongAnswer", 7f);
        }
    }
    public void ShowAnswerOptions()
    {
        objectAnswerOptions.GetComponent<AnswerOptionsManager>().Show();
    }
    public void EnableAnswerOptions()
    {
        objectAnswerOptions.GetComponent<AnswerOptionsManager>().EnableButtons();
    }
    public void DestroyAnswerOptions()
    {
        objectAnswerOptions.GetComponent<AnswerOptionsManager>().Hide();
    }
    public void CallCancel()
    {
        AnsweringPlayer.SetCancelAnswer();
        CancelAnswer?.Invoke();
        EnableAnswerOptions();
    }

    private void CallCorrectAnswer()
    {
        AnsweringPlayer.SetCorrectAnswer();
        CorrectAnswer?.Invoke();
    }
    private void CallWrongAnswer()
    {
        AnsweringPlayer.SetWrongAnswer();
        WrongAnswer?.Invoke();
    }
    private void SoundWrongAnswer()
    {
        SoundManager.Instance.Play(soundtrackWrongAnswer, AudioType.Soundtrack);
    }
    private void InstantiateObjectAnswerOptions()
    {
        switch (AnswerOptionsCount)
        {
            case 2:
                objectAnswerOptions = object2AnswerOptions;
                break;
            case 3:
                objectAnswerOptions = object3AnswerOptions;
                break;
            case 4:
                objectAnswerOptions = object4AnswerOptions;
                break;
            case 5:
                objectAnswerOptions = object5AnswerOptions;
                break;
        }
    }
}