using System;
using System.IO;
using UnityEngine;


public class SettingsLoader : MonoBehaviour
{

    public static SettingsLoader Instance { get; private set; }
    public Settings settings;

    private string savePath;
    private string folder = "StreamingAssets";
    private string fileName = "Settings.json";

    private void Awake()
    {
        if (Instance == null || Instance == this)
        {
            Instance = this;
            return;
        }
        Destroy(this);
    }

    private void Start() {
        savePath = Path.Combine(Application.dataPath, folder, fileName);

        LoadFromFile();
    }

    private void LoadFromFile()
    {
        if (!File.Exists(savePath))
        {
            Debug.Log("[GameLog] => [SettingsManager] - LoadFromFile -> File not found");
            return;
        }
        try
        {
            string json = File.ReadAllText(savePath);
            settings = JsonUtility.FromJson<Settings>(json);
        }
        catch (Exception ex)
        {
            Debug.Log($"[GameLog] => [SettingsManager] - (<color=red>Error</color>) - LoadFromFile -> Data not loaded! Reason: {ex}");
        }
    }
}