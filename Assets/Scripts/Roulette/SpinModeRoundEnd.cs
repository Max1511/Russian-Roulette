using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpinModeRoundEnd : SpinMode
{
    public SpinModeRoundEnd(RouletteLight spotLightControl) : base(spotLightControl)
    {
    }

    public override void Start()
    {
        state = SpinState.Rotating;
        rotationTime = DefaultRotationTime;

        RouletteLight.SetGeneralLight(Color.red);
        for (int i = 0; i < RouletteLight.LightCount; i++)
        {
            SetSaveCellLight(i);
        }
    }
    public override void Stop()
    {
        state = SpinState.Stopping;
        Game.Instance.SetLosingPlayer(Random.ChooseWorstPlayer());
        RouletteLight.SetGeneralLight(Color.white);
    }

    public override IEnumerator Rotate()
    {
        List<int> worstPlayersIndex = Game.Instance.WorstPlayersIndex();
        while (state == SpinState.Rotating)
        {
            foreach (int index in worstPlayersIndex)
            {
                SetSaveCellLight(index);
            }
            yield return new WaitForSeconds(rotationTime);
            foreach (int index in worstPlayersIndex)
            {
                SetFatalCellLight(index);
            }
            yield return new WaitForSeconds(rotationTime);
        }
        float random = UnityEngine.Random.Range(4.0f, 10.0f);
        yield return new WaitForSeconds(random);
        state = SpinState.Stopped;
        Finish();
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