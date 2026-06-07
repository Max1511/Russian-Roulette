using UnityEngine;

public class RouletteLight : MonoBehaviour
{
    [SerializeField] private QuestionManager questionManager;
    [SerializeField] private Light general;
    [SerializeField] private Light[] lights;

    public int LightCount => lights.Length;
    public bool RoulleteIsRotating { get; private set; } = false;

    private void Start()
    {
        questionManager.CorrectAnswer += SetCorrectAnswerLight;
        questionManager.WrongAnswer += SetWrongAnswerLight;
        Game.Instance.NextAnsweredPlayer += SetAnsweredPlayerLight;
    }

    public Light GetLight(int index)
    {
        return lights[index];
    }
    public void SetAnsweredPlayerLight()
    {
        SetGeneralLight(Color.white);
        for (int i = 0; i < lights.Length; i++)
        {
            SetLightActive(i, false);
        }
        SetLightActive(Game.Instance.AnsweringPlayer.Index, true);
        SetLightColor(Game.Instance.AnsweringPlayer.Index, Color.white);
    }
    public void SetGeneralLight(Color color)
    {
        general.color = color;
    }
    public void SetLightActive(int index, bool isActive)
    {
        lights[index].enabled = isActive;
    }
    public void SetLightColor(int index, Color color)
    {
        lights[index].color = color;
    }
    public void SetCorrectAnswerLight()
    {
        general.color = Color.green;
        lights[Game.Instance.AnsweringPlayer.Index].color = Color.green;
    }
    public void SetWrongAnswerLight()
    {
        general.color = Color.red;
        lights[Game.Instance.AnsweringPlayer.Index].color = Color.red;
    }
}
