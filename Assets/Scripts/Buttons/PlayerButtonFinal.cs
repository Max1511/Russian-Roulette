using UnityEngine;

public class PlayerButtonFinal : PlayerButton
{
    public void SetFinalName()
    {
        text.text = Game.Instance.Players[0].Name;
    }
}