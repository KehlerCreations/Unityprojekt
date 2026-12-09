using UnityEngine;
using UnityEngine.InputSystem;

public class ActivateObject : MonoBehaviour
{
    [SerializeField] private InputActionReference controls;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float interactionDistance;

    void Update()
    {
        bool input = controls.action.WasPressedThisFrame();
        if (input)
        {
            Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
            {
                ObjectInteraction interaction = hit.transform.GetComponent<ObjectInteraction>();
                if (interaction == null) return;

                interaction.action.Invoke();

                Debug.Log("Button pressed");
            }
        }
    }
}
