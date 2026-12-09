using UnityEngine;

public class Button : MonoBehaviour
{
    [SerializeField] private ObjectInteraction targetInteraction;

    public void ActivateButton()
    {
        targetInteraction.action.Invoke();
    }
}
