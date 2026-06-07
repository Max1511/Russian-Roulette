using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    [SerializeField] private QuestionManager questionManager;

    public int CurrentQuestionCost;
    public static int Bank { get; private set; } = 0;
    public static int FireproofSum { get; private set; } = 0;
    public static string FinalPlayerName { get; private set; }

    private void Awake()
    {
        Game.Instance.NextRound += SetQuestionCost;
        Game.Instance.NextFinalQuestion += SetFinalQuestionCost;
    }
    private void Start()
    {
        CurrentQuestionCost = Game.Instance.QuestionCost[0];
    }
    public void AddMoneytoBank()
    {
        Bank += CurrentQuestionCost;
    }
    public void SetQuestionCost()
    {
        CurrentQuestionCost = Game.Instance.QuestionCost[Game.Instance.Round - 1];
    }
    public void SetFinalQuestionCost()
    {
        CurrentQuestionCost = Game.Instance.FinalQuestionCost[Game.Instance.FinalQuestionCount];
    }
    public static void SaveMoney()
    {
        FireproofSum = Bank;
        FinalPlayerName = Game.Instance.Players[0].Name;
    }
}