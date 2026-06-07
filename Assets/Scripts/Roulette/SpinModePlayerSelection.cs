using System.Collections;
using UnityEngine;

public class SpinModePlayerSelection : SpinMode
{
    private int leadCell = 0;
    private int selectedCell = 0;

    public SpinModePlayerSelection(RouletteLight spotLightControl) : base(spotLightControl)
    {
    }

    public override void Start()
    {
        state = SpinState.Rotating;
        rotationTime = DefaultRotationTime;

        RouletteLight.SetGeneralLight(Color.black);
        for (int i = 0; i < RouletteLight.LightCount; i++)
        {
            SetSaveCellLight(i);
        }
    }
    public override void Stop()
    {
        state = SpinState.Stopping;
        int playerIndex = Random.SelectPlayer();
        selectedCell = Game.Instance.Players[playerIndex].Index;
        Game.Instance.SetAnsweredPlayer(playerIndex);

        RouletteLight.SetGeneralLight(Color.white);
    }

    public override IEnumerator Rotate()
    {
        while (state != SpinState.Stopped)
        {
            if (rotationTime >= DelayRotationTime && leadCell == selectedCell)
            {
                state = SpinState.Stopped;
                Finish();
            }

            int currentCell = (leadCell + MaxCells) % MaxCells;
            SetFatalCellLight(currentCell);
            SetSaveCellLight(currentCell == 0 ? MaxCells - 1 : currentCell - 1);
            leadCell = (leadCell + 1) % MaxCells;

            if (state == SpinState.Stopping)
            {
                rotationTime += 0.1f;
            }
            yield return new WaitForSeconds(rotationTime);
        }
    }

    protected override void SetFatalCellLight(int index)
    {
        RouletteLight.SetLightActive(index, true);
        RouletteLight.SetLightColor(index, Color.white);
    }

    protected override void SetSaveCellLight(int index)
    {
        RouletteLight.SetLightActive(index, false);
    }
}