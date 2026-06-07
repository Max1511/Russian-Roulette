using UnityEngine;

public class RouletteManholes : MonoBehaviour
{
    [SerializeField] private MeshRenderer[] manholes;

    public void OpenManhole(int index)
    {
        manholes[index].enabled = false;
    }

    public void CloseManhole(int index)
    {
        manholes[index].enabled = true;
    }

    public void CloseAllManholes()
    {
        foreach (var manhole in manholes)
        {
            manhole.enabled = true;
        }
    }
    public bool IsOpening(int index)
    {
        return !manholes[index].enabled;
    }
}