using UnityEngine;

public class SpinModeFinal : SpinModePlayerAnsweredIncorrectly
{
    protected new float randomTimeMin = 2.0f;
    protected new float randomTimeMax = 3.0f;

    public SpinModeFinal(RouletteLight spotLightControl) : base(spotLightControl)
    {
    }

    public override void Stop()
    {
        state = SpinState.Stopped;

        for (int i = 0; i < RouletteLight.LightCount; i++)
        {
            SetSaveCellLight(i);
        }
    }

    protected override void SetSaveCellLight(int index)
    {
        RouletteLight.SetGeneralLight(Color.white);
        RouletteLight.SetLightActive(index, true);
        RouletteLight.SetLightColor(index, Color.white);
    }
}