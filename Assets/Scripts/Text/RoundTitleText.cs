using TMPro;
using UnityEngine;

public class RoundTitleText : MonoBehaviour
{
    [SerializeField] private Animation panelAnimation;

    private void Start()
    {
        Game.Instance.NextRound += Show;
        Game.Instance.FinalRound += Show;
    }

    public void Show()
    {
        int round = Game.Instance.Round;
        GetComponent<TMP_Text>().text = round == 5 ? "Финал" : "Раунд " + round;
        GetComponent<Animation>().Play();
        panelAnimation.Play();
    }
}
