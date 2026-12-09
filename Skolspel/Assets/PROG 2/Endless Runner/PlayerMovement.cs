using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace EndlessRunner
{
    public class PlayerMovement : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private InputActionReference sidewaysControls;
        [SerializeField] private InputActionReference jumpControls;
        [SerializeField] private CharacterController charController;
        [SerializeField] private Transform path;

        [Header("Settings")]
        [SerializeField] private float forwardSpeed;
        [SerializeField] private float sidewaysSpeed;
        [SerializeField] private float jumpHeight;
        [SerializeField] private float gravity;

        [SerializeField] private Vector3 totalSpeed = new Vector3(0f, 0f, 0f);
        [SerializeField] private float currentGravity = 0f;

        void Update()
        {
            Debug.Log(jumpHeight);
            MovePlayer();
            MovePath();
        }

        void MovePlayer()
        {
            Vector2 sidewaysInput = sidewaysControls.action.ReadValue<Vector2>();
            bool jumpInput = jumpControls.action.ReadValue<float>() > 0f;

            float calculatedSidewaysSpeed = sidewaysInput.x * sidewaysSpeed;

            // No Y reset here because I want the jump to be smooth.
            totalSpeed.x = 0;
            totalSpeed.z = 0;

            totalSpeed.x += calculatedSidewaysSpeed * Time.deltaTime;
            totalSpeed.y += currentGravity * Time.deltaTime;
            totalSpeed.z += forwardSpeed * Time.deltaTime;

            currentGravity += gravity * Time.deltaTime;

            if (charController.isGrounded)
            {
                currentGravity = 0f;
                totalSpeed.y = 0f;
                if (jumpInput) totalSpeed.y += jumpHeight;
            }

            charController.Move(totalSpeed);
        }

        void MovePath()
        {
            Vector3 position = new Vector3(0f, 0f, transform.position.z);
            path.position = position;
        }

        private void OnTriggerEnter(Collider other)
        {
            SceneManager.LoadScene("PROG 2 Endless Runner");
        }
    }
}
