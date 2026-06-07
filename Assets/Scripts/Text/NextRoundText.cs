using TMPro;
using UnityEngine;

public class NextRoundText : MonoBehaviour
{
    public void UpdateText()
    {
        int round = Game.Instance.Round;
        GetComponent<TMP_Text>().text = round == 4 ? "Финал" : "Раунд " + (round + 1);
    }
}
