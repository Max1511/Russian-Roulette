using System;
using System.Collections;
using TMPro;
using UnityEngine;

public enum TimerState
{
    Working,
    Paused,
    Wasted,
    Resumed
}

public class QuestionTimer : MonoBehaviour
{
    [SerializeField] private AudioClip soundtrackTimer;

    [SerializeField] private Canvas canvas;
    [SerializeField] private TMP_Text text;

    public const float second = 1f;

    public TimerState state;

    public event Action TimeOut;

    private int maxTime = 10;
    private int incrementalMaxTime = 5;
    private int time;

    private void Awake()
    {
        Game.Instance.NextRound += IncreaseMaxTime;
        Game.Instance.FinalRound += SetFinalTime;
        Game.Instance.NextFinalQuestion += IncreaseMaxTime;
    }

    public void Show()
    {
        canvas.enabled = true;
        state = TimerState.Resumed;
        time = maxTime;
        text.text = time.ToString();
    }
    public void Hide()
    {
        canvas.enabled = false;
    }
    public void StartCountdown()
    {
        state = TimerState.Working;
        StartCoroutine(SubtractTime());
        SoundManager.Instance.Play(soundtrackTimer, AudioType.Soundtrack);
    }
    public void PauseCountdown()
    {
        state = TimerState.Paused;
        StopCoroutine(SubtractTime());
    }
    public void IncreaseMaxTime()
    {
        maxTime += incrementalMaxTime;
    }

    public void SetFinalTime()
    {
        maxTime = incrementalMaxTime;
    }

    private IEnumerator SubtractTime()
    {
        while (true)
        {
            yield return new WaitForSeconds(second);
            if (state != TimerState.Working)
            {
                break;
            }
            time--;
            text.text = time.ToString();
            if (time == 0)
            {
                yield return new WaitForSeconds(second);
                if (state == TimerState.Working)
                {
                    state = TimerState.Wasted;
                    TimeOut?.Invoke();
                }
            }
        }
    }
}