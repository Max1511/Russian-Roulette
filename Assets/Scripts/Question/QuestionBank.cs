using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class QuestionBank : MonoBehaviour
{
    private List<Question>[] Questions = new List<Question>[Game.MaxRounds];

    public int UsedQuestionsCount { get; private set; } = 0;

    private string savePath;
    private string folder = "StreamingAssets";
    private string fileName = "Questions.json";

    //public void SaveToFile()
    //{
    //    QuestionBankStruct questionBank;
    //    foreach (Question question in Questions[0])
    //    {
    //        questionBank.QuestionsRound1[question];
    //    }
    //    QuestionsRound1 = this.Questions[0],
    //        QuestionsRound2 = this.Questions[1],
    //        QuestionsRound3 = this.Questions[2],
    //        QuestionsRound4 = this.Questions[3],
    //        QuestionsFinalRound = this.Questions[4]

    //    string json = JsonUtility.ToJson(questionBank, true);

    //    try
    //    {
    //        File.WriteAllText(savePath, json);
    //    }
    //    catch(Exception ex)
    //    {
    //        Debug.Log($"[GameLog] => [QuestionBank] - (<color=red>Error</color>) - SaveToFile -> Data not saved! Reason: {ex}");
    //    }
    //}

    public void LoadFromFile()
    {
        if (!File.Exists(savePath))
        {
            Debug.Log("[GameLog] => [QuestionBank] - LoadFromFile -> File not found");
            return;
        }
        try
        {
            string json = File.ReadAllText(savePath);
            QuestionBankStruct questionBank = JsonUtility.FromJson<QuestionBankStruct>(json);
            questionBank.AddToList(questionBank.QuestionsRound1, Questions[0]);
            questionBank.AddToList(questionBank.QuestionsRound2, Questions[1]);
            questionBank.AddToList(questionBank.QuestionsRound3, Questions[2]);
            questionBank.AddToList(questionBank.QuestionsRound4, Questions[3]);
            questionBank.AddToList(questionBank.QuestionsFinalRound, Questions[4]);
        }
        catch(Exception ex)
        {
            Debug.Log($"[GameLog] => [QuestionBank] - (<color=red>Error</color>) - LoadFromFile -> Data not loaded! Reason: {ex}");
        }
    }
    public int GetQuestionListCount()
    {
        return Questions[Game.Instance.Round - 1].Count;
    }
    public Question GetQuestion(int index)
    {
        UsedQuestionsCount++;
        Question currentQuestion = Questions[Game.Instance.Round - 1][index];
        Questions[Game.Instance.Round - 1].RemoveAt(index);
        return currentQuestion;
    }
    public bool AllQuestionsAreUsed()
    {
        if (Questions[Game.Instance.Round - 1].Count == 0)
        {
            Debug.Log($"[GameLog] => [QuestionBank] - (<color=yellow>Warning</color>) - AllQuestionsAreUsed -> Questions are over!");
            return true;
        }
        return false;
    }

    private void Awake()
    {
        for (int i = 0; i < Questions.Length; i++)
        {
            Questions[i] = new List<Question>();
        }

        savePath = Path.Combine(Application.dataPath, folder, fileName);
        LoadFromFile();
    }
}

[Serializable]
public struct QuestionBankStruct
{
    public Question[] QuestionsRound1;
    public Question[] QuestionsRound2;
    public Question[] QuestionsRound3;
    public Question[] QuestionsRound4;
    public Question[] QuestionsFinalRound;
    
    public void AddToList(Question[] questionsRound, List<Question> questions)
    {
        foreach (Question question in questionsRound)
        {
            questions.Add(question);
        }
    }
}

[Serializable]
public struct Question
{
    public string Text;
    public string[] AnswerOptions;
    public int CorrectAnswer;
}