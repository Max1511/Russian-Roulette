using TMPro;
using UnityEngine;

public class PlayerButton : MonoBehaviour
{
    [SerializeField] private int index;
    [SerializeField] protected TMP_Text text;

    private void Start()
    {
        text.text = Game.Instance.Players[index].Name;
    }
}