
using UnityEngine;
using UnityEngine.InputSystem;

namespace CoinGame
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        public float walkSpeed = 5f;
        public float sprintSpeed = 8f;
        public float rotationSpeed = 12f;
        public float jumpHeight = 3.2f;
        public float gravity = -20f;
        public float airControlFactor = 0.6f;
        public float maxFallSpeed = 20f;

        [Header("Multi-Jump")]
        public int maxJumps = 2;
        public float extraJumpMultiplier = 1.3f;

        private CharacterController controller;
        private Vector3 velocity;
        private bool isGrounded;
        private Transform cam;
        private float turnVelocity;
        private int jumpsUsed = 0;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (Camera.main != null) cam = Camera.main.transform;
        }

        void Update()
        {
            if (!controller.enabled) return;

            var kb = Keyboard.current;
            if (kb == null) return;

            isGrounded = controller.isGrounded;
            if (isGrounded && velocity.y < 0)
            {
                velocity.y = -2f;
                jumpsUsed = 0;
            }

            float h = 0f, v = 0f;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) h -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) h += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) v -= 1f;
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) v += 1f;

            Vector3 inputDir = new Vector3(h, 0, v).normalized;

            if (inputDir.magnitude >= 0.1f)
            {
                float camYaw = cam != null ? cam.eulerAngles.y : 0f;
                float targetAngle = Mathf.Atan2(inputDir.x, inputDir.z) * Mathf.Rad2Deg + camYaw;
                float currentAngle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnVelocity, 1f / rotationSpeed);
                transform.rotation = Quaternion.Euler(0, currentAngle, 0);

                Vector3 moveDir = Quaternion.Euler(0, targetAngle, 0) * Vector3.forward;
                float speed = kb.leftShiftKey.isPressed ? sprintSpeed : walkSpeed;
                float control = isGrounded ? 1f : airControlFactor;
                controller.Move(moveDir.normalized * speed * control * Time.deltaTime);
            }

            // Collision callbacks (e.g. hitting an obstacle) can disable the controller mid-frame
            // via GameManager - re-check before doing anything further this frame.
            if (!controller.enabled) return;

            if (kb.spaceKey.wasPressedThisFrame && jumpsUsed < maxJumps)
            {
                float multiplier = Mathf.Pow(extraJumpMultiplier, jumpsUsed);
                velocity.y = Mathf.Sqrt(jumpHeight * multiplier * -2f * gravity);
                jumpsUsed++;
            }

            velocity.y += gravity * Time.deltaTime;
            velocity.y = Mathf.Clamp(velocity.y, -maxFallSpeed, velocity.y > 0 ? velocity.y : 0f);

            if (controller.enabled)
                controller.Move(velocity * Time.deltaTime);
        }

        void OnControllerColliderHit(ControllerColliderHit hit)
        {
            ObstacleHazard hazard = hit.gameObject.GetComponent<ObstacleHazard>();
            if (hazard != null) hazard.TryDamagePlayer();
        }
    }
}
