using TMPro;
using UnityEngine;

public class PlayerNameText : MonoBehaviour
{
    [SerializeField] private TMP_Text text;

    public void SetText()
    {
        text.text = Game.Instance.AnsweringPlayer.Name;
    }
}