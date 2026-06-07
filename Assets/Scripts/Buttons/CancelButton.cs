using UnityEngine;

public class CancelButton : MonoBehaviour {
    [SerializeField] QuestionManager questionManager;

    public void OnClick() {
        questionManager.CallCancel();
    }
}