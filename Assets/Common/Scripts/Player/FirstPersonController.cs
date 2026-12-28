using UnityEngine;
using UnityEngine.Rendering;

namespace GameHub.Common
{
    public class FirstPersonController : MonoBehaviour
    {
        private const float MaxPitch = 89f;
        private const float TurnRate = 4f;
        private const float PadLookDegreesPerSecond = 70f;

        [Header("Movement")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float gravity = -9.81f;
        [SerializeField, Min(0f)] private float jumpHeight;

        [Header("Look")]
        [SerializeField] private Transform cameraRoot;
        [SerializeField] private float mouseSensitivity = 2f;

        private CharacterController controller;
        private Footsteps footsteps;
        private Camera? playerCamera;
        private Light? flashlight;
        private float flashlightIntensity;
        private float pitch;
        private float verticalVelocity;
        private bool isMouseLookEnabled = true;

        private void Awake()
        {
            if (!TryGetComponent(out controller))
                controller = gameObject.AddComponent<CharacterController>();
            footsteps = new Footsteps(gameObject);
            if (TryGetComponent(out MeshRenderer body))
                body.shadowCastingMode = ShadowCastingMode.ShadowsOnly;

            playerCamera = cameraRoot != null ? cameraRoot.GetComponentInChildren<Camera>(true) : null;
            flashlight = cameraRoot != null ? cameraRoot.GetComponentInChildren<Light>(true) : null;
            if (flashlight != null)
                flashlightIntensity = flashlight.intensity;
        }

        private void Update()
        {
            if (playerCamera != null)
                playerCamera.fieldOfView = GameSettings.FieldOfView;

            if (UiFocus.IsCaptured)
                return;

            UpdateFlashlight();
            bool mouseCaptured = CursorState.Lock == CursorLockMode.Locked;
            if (isMouseLookEnabled && (Application.isFocused || AutomatedRun.IsOn) && !mouseCaptured)
                SetCursorLocked(true);

            if (isMouseLookEnabled || Heading != null)
            {
                Move();
                if (Heading is { } heading)
                    Face(heading);
                else
                    Look(mouseCaptured);
            }

            if (KeyBinds.Down(KeyAction.FreeMouse))
            {
                isMouseLookEnabled = !isMouseLookEnabled;
                SetCursorLocked(isMouseLookEnabled);
            }
        }

        public Vector3? Heading { get; set; }

        public float FootHeight => controller.bounds.min.y;

        public Light? Flashlight => flashlight;

        public Camera? ViewCamera => playerCamera;

        public void Teleport(Vector3 position)
        {
            controller.enabled = false;
            transform.position = position;
            controller.enabled = true;
        }

        public void LookAhead()
        {
            pitch = 0f;
            cameraRoot.localRotation = Quaternion.identity;
            transform.rotation = Quaternion.identity;
        }

        private static void SetCursorLocked(bool locked)
        {
            CursorState.Set(locked ? CursorLockMode.Locked : CursorLockMode.None, !locked);
        }

        private void UpdateFlashlight()
        {
            if (flashlight == null)
                return;

            if (KeyBinds.Down(KeyAction.Flashlight))
                flashlight.enabled = !flashlight.enabled;

            flashlight.intensity = flashlightIntensity * GameSettings.FlashlightMultiplier;
        }

        private void Move()
        {
            Vector3 move = Heading ?? ((transform.right * LayoutInput.GetHorizontalAxis()) + (transform.forward * LayoutInput.GetVerticalAxis()));
            verticalVelocity += gravity * Time.deltaTime;
            if (jumpHeight > 0f && controller.isGrounded && KeyBinds.Down(KeyAction.Jump))
                verticalVelocity = Mathf.Sqrt(2f * -gravity * jumpHeight / moveSpeed);
            move.y = verticalVelocity;

            controller.Move(moveSpeed * Time.deltaTime * move);
            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = gravity * Time.deltaTime;
            footsteps.Tick(transform.position, controller.isGrounded);
        }

        private void Face(Vector3 heading)
        {
            float blend = 1f - Mathf.Exp(-TurnRate * Time.deltaTime);
            pitch = Mathf.Lerp(pitch, 0f, blend);
            cameraRoot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            if (heading != Vector3.zero)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(heading), blend);
        }

        private void Look(bool mouseCaptured)
        {
            Vector2 mouseDelta = mouseCaptured ? LayoutInput.GetMouseDelta() : Vector2.zero;
            Vector2 look = mouseDelta + (PadInput.Look * (PadLookDegreesPerSecond * Time.deltaTime));
            Vector2 delta = look * (mouseSensitivity * GameSettings.LookMultiplier);

            pitch = Mathf.Clamp(pitch - (GameSettings.InvertLook ? -delta.y : delta.y), -MaxPitch, MaxPitch);
            cameraRoot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            transform.Rotate(Vector3.up * delta.x);
        }
    }
}
