using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 7f;

    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private Rigidbody rigidbody;

    private bool isGrounded;

    void Update()
    {
        Vector2 moveInput = moveAction.action.ReadValue<Vector2>();
        Vector3 movement = new Vector3(moveInput.x, 0f, moveInput.y);
        transform.Translate(movement * moveSpeed * Time.deltaTime);

        if (jumpAction.action.WasPressedThisFrame() && isGrounded)
        {
            rigidbody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
}

//using UnityEngine;
//using UnityEngine.InputSystem;

//public class P2_PlayerMovement : MonoBehaviour
//{
//    [Header("References")]
//    [SerializeField] private InputActionReference controls;
//    [SerializeField] private CharacterController characterController;

//    [Header("Settings")]
//    [SerializeField] private float speed;

//    void Update()
//    {
//        Vector2 input = controls.action.ReadValue<Vector2>();
//        input *= speed * Time.deltaTime;

//        Vector3 motion = (transform.forward * input.y) + (transform.right * input.x);

//        characterController.Move(motion);
//    }
//}
