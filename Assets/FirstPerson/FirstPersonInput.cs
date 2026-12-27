using UnityEngine;
using UnityEngine.InputSystem;

namespace CBD.FirstPerson
{
    [DefaultExecutionOrder(-300)]
    public sealed class FirstPersonInput : MonoBehaviour
    {
        [SerializeField] InputActionAsset actions;
        InputActionMap player;
        InputAction move, look, interact;
        InputAction jump, sprint;
        public bool Captured => Application.isFocused && Cursor.lockState == CursorLockMode.Locked;
        public Vector2 Move => Captured ? Vector2.ClampMagnitude(move.ReadValue<Vector2>(), 1f) : Vector2.zero;
        public Vector2 Look => Captured ? look.ReadValue<Vector2>() : Vector2.zero;
        public bool PointerLook => look.activeControl?.device is Pointer;
        internal bool CompletionLocked { get; set; }
        internal bool Observing { get; set; }
        internal bool ObservationExitPressed => Application.isFocused && Mouse.current?.leftButton.wasPressedThisFrame == true;
        int captureClickFrame = -1;
        public bool Use => Captured && Time.frameCount != captureClickFrame && interact.WasPressedThisFrame();
        public bool JumpPressed => Captured && jump.WasPressedThisFrame();
        public bool SprintHeld => Captured && sprint.IsPressed();

        void Awake()
        {
            player = actions.FindActionMap("Player", true).Clone();
            move = player.FindAction("Move", true);
            look = player.FindAction("Look", true);
            interact = player.FindAction("Interact", true);
            interact.AddBinding("<Mouse>/leftButton");
            jump = player.FindAction("Jump", true);
            sprint = player.FindAction("Sprint", true);
            sprint.AddBinding("<Keyboard>/rightShift");
        }

        void OnEnable() { player.Enable(); Capture(true); }
        void OnDisable() { player.Disable(); Capture(false); }
        void OnDestroy() => player.Dispose();
        void OnApplicationFocus(bool focused) { if (!focused) Capture(false); }

        void Update()
        {
            if (Observing || CompletionLocked)
            {
                if (Application.isFocused && !Captured) Capture(true);
                return;
            }
            if (Keyboard.current?.escapeKey.wasPressedThisFrame == true) Capture(false);
            else if (!Captured && Mouse.current?.leftButton.wasPressedThisFrame == true)
            {
                captureClickFrame = Time.frameCount;
                Capture(true);
            }
        }

        static void Capture(bool value)
        {
            Cursor.lockState = value ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !value;
        }
    }
}

