using UnityEngine;

public class DoorMovement : MonoBehaviour
{
    [SerializeField] private float openedAngle;
    [SerializeField] private float animationSpeed;
    [SerializeField] private bool isOpen;

    private float startingAngle;
    private float offsetAngle;

    void Start()
    {
        startingAngle = transform.rotation.eulerAngles.y;
        offsetAngle = 0f;
    }

    void Update()
    {
        if(isOpen)
        {
            if(offsetAngle < openedAngle) offsetAngle += animationSpeed * Time.deltaTime;
        } else
        {
            if (offsetAngle > 0) offsetAngle -= animationSpeed * Time.deltaTime;
        }

        Vector3 rotation = new Vector3(0f, startingAngle + offsetAngle, 0f);
        transform.rotation = Quaternion.Euler(rotation);
    }

    public void ToggleDoor()
    {
        isOpen = !isOpen;
    }
}
