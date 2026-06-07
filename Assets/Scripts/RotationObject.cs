using UnityEngine;

public class RotationObject : MonoBehaviour
{
    [SerializeField] public float Speed;
    [SerializeField] public bool isRotated = true;

    private void Update()
    {
        if (isRotated)
        {
            transform.Rotate(Speed, Speed, Speed);
        }
    }
    public void StopRotate()
    {
        isRotated = false;
    }
}
