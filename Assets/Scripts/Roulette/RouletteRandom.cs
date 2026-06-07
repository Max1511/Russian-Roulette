using System.Collections.Generic;
using UnityEngine;

public class RouletteRandom
{
    public int SelectPlayer()
    {
        return Random.Range(0, Game.Instance.PlayerCount);
    }

    public bool PlayerOut()
    {
        if (Random.Range(0, Game.MaxCells) < Game.Instance.FatalCells)
        {
            return true;
        }
        return false;
    }

    public int ChooseWorstPlayer()
    {
        List<int> worstPlayersIndex = Game.Instance.WorstPlayersIndex();
        int random = Random.Range(0, worstPlayersIndex.Count);
        return worstPlayersIndex[random];
    }
}
