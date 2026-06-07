using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public sealed class Game : MonoBehaviour
{
    public static Game Instance { get; private set; }

    public const int MaxRounds = 5;
    public const int MaxPlayers = 5;
    public const int MaxCells = 6;

    [SerializeField] public List<Player> Players;
    public int PlayerCount => Players.Count;
    public RouletteRandom Random { get; private set; }
    public int Round { get; private set; } = 1;
    public int FatalCells { get; private set; } = 1;
    public int MaxAnswersCount { get; private set; } = 3;
    public Player AnsweringPlayer { get; private set; }
    public int AnsweringPlayerArrayPosition { get; private set; }
    public int SelectedManhole { set; get; }
    public Player LosingPlayer { get; private set; }
    public int FinalQuestionCount { get; private set; } = 0;
    public int[] QuestionCost { get; private set; }
    public int[] FinalQuestionCost { get; private set; }

    public event Action NextAnsweredPlayer;
    public event Action NextRound;
    public event Action FinalRound;
    public event Action NextFinalQuestion;

    private Player finalPlayer;

    private void Awake()
    {
        Random = new RouletteRandom();
        SetPlayerNames();
        SetPlayerIcons();
        LoadSettingsFromFile();

        if (Instance == null || Instance == this)
        {
            Instance = this;
            return;
        }
        Destroy(this);
    }

    private void Start()
    {
        Instance.FinalRound += SetFinalPlayer;
    }

    public void SetAnsweredPlayer(int index)
    {
        AnsweringPlayer = Players[index];
        AnsweringPlayerArrayPosition = index;
    }
    public void SetNextAnsweredPlayer()
    {
        if (AnsweringPlayerArrayPosition == PlayerCount - 1)
        {
            AnsweringPlayer = Players[AnsweringPlayerArrayPosition = 0];
        }
        else
        {
            AnsweringPlayer = Players[++AnsweringPlayerArrayPosition];
        }
        NextAnsweredPlayer.Invoke();
    }
    public bool PlayersAnsweredMaximumQuestions()
    {
        int answersSum = 0;
        foreach (Player player in Players)
        {
            answersSum += player.CurrentAnswersCount;
        }
        return answersSum >= MaxAnswersCount * PlayerCount;
    }
    public List<Player> WorstPlayers()
    {
        List<Player> worstPlayers = new List<Player>();
        for (int i = 0; i <= MaxAnswersCount; i++)
        {
            foreach (Player player in Players)
            {
                if (player.CurrentCorrectAnswersCount == i)
                {
                    worstPlayers.Add(player);
                }
            }
            if (worstPlayers.Count > 0)
            {
                break;
            }
        }
        return worstPlayers;
    }
    public List<int> WorstPlayersIndex()
    {
        List<Player> worstPlayers = WorstPlayers();
        List<int> worstPlayersIndex = new List<int>();
        foreach (Player player in worstPlayers)
        {
            worstPlayersIndex.Add(player.Index);
        }
        return worstPlayersIndex;
    }
    public void SetLosingPlayer(int index)
    {
        foreach (Player player in Players)
        {
            if (player.Index == index)
            {
                LosingPlayer = player;
            }
        }
    }
    public void PlayerOut(int index)
    {
        Players[index].Fall();
        Players.RemoveAt(index);
    }
    public void AnsweringPlayerOut()
    {
        AnsweringPlayer.Fall();
        Players.Remove(AnsweringPlayer);
    }
    public void LosingPlayerOut()
    {
        LosingPlayer.Fall();
        Players.Remove(LosingPlayer);
    }
    public void StartNextRound()
    {
        Round++;

        if (CurrentRoundIsFinal())
        {
            FatalCells = 3;
            FinalRound.Invoke();
            NextFinalQuestion.Invoke();
            Debug.Log("Final");
        }
        else
        {
            FatalCells++;
            NextRound.Invoke();
            Debug.Log("Next round");
        }
    }

    public bool CurrentRoundIsFinal()
    {
        return Round == MaxRounds;
    }

    public void SetFinalPlayer()
    {
        foreach (Player player in Players)
        {
            if (!player.IsFallen)
            {
                finalPlayer = player;
            }
        }

        MoveFinalPlayerOnCenter();
    }

    public void MoveFinalPlayerOnCenter()
    {
        finalPlayer.gameObject.transform.localPosition = new Vector3(0, -1, -3.8f);
    }

    public void MoveFinalPlayerOnManhole(int index)
    {
        if (index == 0) finalPlayer.gameObject.transform.localPosition = new Vector3(-2.5f, -2.5f, -3.8f);
        if (index == 1) finalPlayer.gameObject.transform.localPosition = new Vector3(-2.5f, 0.5f, -3.8f);
        if (index == 2) finalPlayer.gameObject.transform.localPosition = new Vector3(0, 1.75f, -3.8f);
        if (index == 3) finalPlayer.gameObject.transform.localPosition = new Vector3(2.5f, 0.5f, -3.8f);
        if (index == 4) finalPlayer.gameObject.transform.localPosition = new Vector3(2.5f, -2.5f, -3.8f);
        if (index == 5) finalPlayer.gameObject.transform.localPosition = new Vector3(0, -3.5f, -3.8f);
    }

    public void SetNextFinalQuestion()
    {
        FatalCells++;
        FinalQuestionCount++;
        NextFinalQuestion.Invoke();
    }

    private void SetPlayerNames()
    {
        string folder = "StreamingAssets";
        string fileName = "Players.json";
        string savePath = Path.Combine(Application.dataPath, folder, fileName);

        if (!File.Exists(savePath))
        {
            Debug.Log("[GameLog] => [Game] - SetPlayerNames -> File not found");
            return;
        }
        try
        {
            string json = File.ReadAllText(savePath);
            PlayersStruct playerStruct = JsonUtility.FromJson<PlayersStruct>(json);
            for (int i = 0; i < playerStruct.Names.Length; i++)
            {
                Players[i].SetName(playerStruct.Names[i]);
            }
        }
        catch (Exception ex)
        {
            Debug.Log($"[GameLog] => [Game] - (<color=red>Error</color>) - SetPlayerNames -> Data not loaded! Reason: {ex}");
        }
    }

    private void SetPlayerIcons()
    {
        string folder = "StreamingAssets";

        for (int i = 0; i < MaxPlayers; i++)
        {
            string fileName = $"Player{i + 1}.png";
            string savePath = Path.Combine(Application.dataPath, folder, fileName);

            if (!File.Exists(savePath))
            {
                Debug.Log("[GameLog] => [Game] - SetPlayerIcons -> Image not found");
                return;
            }
            try
            {
                byte[] imageData = File.ReadAllBytes(savePath);

                // Создание текстуры из байтов
                Texture2D texture = new Texture2D(2, 2);
                texture.LoadImage(imageData); // Поддерживает PNG, JPG
            
                // Создание спрайта из текстуры
                Sprite sprite = Sprite.Create(
                    texture,
                    new Rect(0, 0, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f)
                );

                Players[i].SetImage(sprite);
            }
            catch (Exception ex)
            {
                Debug.Log($"[GameLog] => [Game] - (<color=red>Error</color>) - SetPlayerIcons -> Image not loaded! Reason: {ex}");
            }
        }
    }

    private void LoadSettingsFromFile()
    {
        string folder = "StreamingAssets";
        string fileName = "Settings.json";
        string savePath = Path.Combine(Application.dataPath, folder, fileName);

        if (!File.Exists(savePath))
        {
            Debug.Log("[GameLog] => [Game] - LoadSettingsFromFile -> File not found");
            return;
        }
        try
        {
            string json = File.ReadAllText(savePath);
            SettingsStruct settings = JsonUtility.FromJson<SettingsStruct>(json);
            QuestionCost = settings.QuestionCost;
            FinalQuestionCost = settings.FinalQuestionCost;
        }
        catch (Exception ex)
        {
            Debug.Log($"[GameLog] => [Game] - (<color=red>Error</color>) - LoadSettingsFromFile -> Data not loaded! Reason: {ex}");
        }
    }
}

[Serializable]
public struct PlayersStruct
{
    public string[] Names;
}

[Serializable]
public struct SettingsStruct
{
    public int[] QuestionCost;
    public int[] FinalQuestionCost;
}