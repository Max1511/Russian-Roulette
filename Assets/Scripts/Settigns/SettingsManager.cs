using System;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private TMP_InputField[] roundCosts = {};
    [SerializeField] private TMP_InputField[] finalQuestionCosts = {};
    [SerializeField] private TMP_Text maxSum;

    private string savePath;
    private string folder = "StreamingAssets";
    private string fileName = "Settings.json";

    private void Awake()
    {
        savePath = Path.Combine(Application.dataPath, folder, fileName);

        LoadFromFile();
    }

    private void Update()
    {
        maxSum.text = $"Макс. выигрыш {GetMaxSum()}";
    }

    public void SaveToFile()
    {
        Settings settings = new Settings();

        settings.Volume = volumeSlider.value;
        for (var i = 0; i < roundCosts.Length; i++) {
            int.TryParse(roundCosts[i].text, out settings.QuestionCost[i]);
        }
        for (var i = 0; i < finalQuestionCosts.Length; i++) {
            int.TryParse(finalQuestionCosts[i].text, out settings.FinalQuestionCost[i]);
        }

        string json = JsonUtility.ToJson(settings, true);

        try
        {
            File.WriteAllText(savePath, json);
        }
        catch (Exception ex)
        {
            Debug.Log($"[GameLog] => [SettingsManager] - (<color=red>Error</color>) - SaveToFile -> Data not saved! Reason: {ex}");
        }
    }

    public void LoadFromFile()
    {
        if (!File.Exists(savePath))
        {
            Debug.Log("[GameLog] => [SettingsManager] - LoadFromFile -> File not found");
            return;
        }
        try
        {
            string json = File.ReadAllText(savePath);
            Settings settings = JsonUtility.FromJson<Settings>(json);
            volumeSlider.value = settings.Volume;
            ConvertArrayCostToText(ref settings.QuestionCost, ref roundCosts);
            ConvertArrayCostToText(ref settings.FinalQuestionCost, ref finalQuestionCosts);
        }
        catch (Exception ex)
        {
            Debug.Log($"[GameLog] => [SettingsManager] - (<color=red>Error</color>) - LoadFromFile -> Data not loaded! Reason: {ex}");
        }
    }

    private void ConvertTextToArrayCost(ref TMP_InputField[] tmpTexts, ref int[] settingsCosts)
    {
        for (var i = 0; i < tmpTexts.Length; i++) {
            int.TryParse(tmpTexts[i].text, out settingsCosts[i]);
        }
    }

    private void ConvertArrayCostToText(ref int[] settingsCosts, ref TMP_InputField[] tmpTexts)
    {
        for (var i = 0; i < settingsCosts.Length; i++) {
            tmpTexts[i].text = settingsCosts[i].ToString();
        }
    }

    private int GetMaxSum() {
        int sum = 0;
        int number;
        for (var i = 0; i < roundCosts.Length; i++) {
            int.TryParse(roundCosts[i].text, out number);
            sum += number * (5 - i) * 3;
        }
        for (var i = 0; i < finalQuestionCosts.Length; i++) {
            int.TryParse(finalQuestionCosts[i].text, out number);
            sum += number;
        }
        return sum;
    }
}

[Serializable]
public class Settings
{
    public float Volume;
    public int[] QuestionCost = new int[4];
    public int[] FinalQuestionCost = new int[3];
}
