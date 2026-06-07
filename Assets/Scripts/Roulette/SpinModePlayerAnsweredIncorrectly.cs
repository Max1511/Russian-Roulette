using System.Collections;
using UnityEngine;

public class SpinModePlayerAnsweredIncorrectly : SpinMode
{
    protected float randomTimeMin = 4.0f;
    protected float randomTimeMax = 10.0f;
    private int leadCell = 0;

    public SpinModePlayerAnsweredIncorrectly(RouletteLight rouletteLight) : base(rouletteLight)
    {
    }

    public override void Start()
    {
        state = SpinState.Rotating;
        rotationTime = DefaultRotationTime;

        RouletteLight.SetGeneralLight(Color.black);
        for (int i = 0; i < Game.MaxCells; i++)
        {
            if (Game.MaxCells / 2 >= Game.Instance.FatalCells)
            {
                SetSaveCellLight(i);
                continue;
            }
            SetFatalCellLight(i);
        }
    }
    public override void Stop()
    {
        state = SpinState.Stopping;

        for (int i = 0; i < RouletteLight.LightCount; i++)
        {
            SetSaveCellLight(i);
        }
        isFatal = Random.PlayerOut();
    }

    public override IEnumerator Rotate()
    {
        while (state == SpinState.Rotating)
        {
            for (var i = 0; i < FatalCells; i++)
            {
                if (MaxCells / 2 >= FatalCells)
                {
                    int currentCell = (leadCell + i * MaxCells / FatalCells) % MaxCells;
                    SetFatalCellLight(currentCell);
                    SetSaveCellLight(currentCell == 0 ? MaxCells - 1 : currentCell - 1);
                }
                else
                {
                    int saveCellAmmount = MaxCells - FatalCells;
                    int currentCell = (leadCell + i * MaxCells / saveCellAmmount) % MaxCells;
                    SetSaveCellLight(currentCell);
                    SetFatalCellLight(currentCell == 0 ? MaxCells - 1 : currentCell - 1);
                }
            }
            leadCell = (leadCell + 1) % MaxCells;
            yield return new WaitForSeconds(rotationTime);
        }
        float random = UnityEngine.Random.Range(randomTimeMin, randomTimeMax);
        yield return new WaitForSeconds(random);
        state = SpinState.Stopped;
        Finish();
    }
    protected override void SetFatalCellLight(int index)
    {
        RouletteLight.SetLightActive(index, true);
        RouletteLight.SetLightColor(index, Color.red);
    }

    protected override void SetSaveCellLight(int index)
    {
        RouletteLight.SetLightActive(index, true);
        RouletteLight.SetLightColor(index, Color.blue);
    }
}