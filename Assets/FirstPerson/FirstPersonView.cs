using UnityEngine;

namespace CBD.FirstPerson
{
    [RequireComponent(typeof(FirstPersonInput), typeof(WalkingCycle))]
    [DefaultExecutionOrder(-200)]
    public sealed class FirstPersonView : MonoBehaviour
    {
        [SerializeField] Transform eyes;
        [Header("Look")]
        [Tooltip("Degrees per pointer pixel."), Min(0)] public float mouseSensitivity = 0.09f;
        [Range(-89, 0)] public float minimumPitch = -85f;
        [Range(0, 89)] public float maximumPitch = 85f;
        [Header("Camera height")]
        [Tooltip("Distance from the capsule top to the eyes."), Min(0)] public float eyeInset = 0.15f;
        [Tooltip("Seconds to ease over stair height changes."), Min(0.001f)] public float stairSmoothing = 0.075f;
        [Header("Head bob")]
        [Tooltip("Vertical amplitude in metres. Set to zero to disable."), Range(0, 0.05f)]
        public float bobAmplitude = 0.014f;
        FirstPersonInput input;
        WalkingCycle cycle;
        FirstPersonMotor motor;
        CharacterController body;
        float pitch, bob, eyeY, smoothingVelocity;

        void Awake()
        {
            input = GetComponent<FirstPersonInput>();
            cycle = GetComponent<WalkingCycle>();
            motor = GetComponent<FirstPersonMotor>();
            body = GetComponent<CharacterController>();
        }

        float RestHeight => body.center.y + body.height * 0.5f - eyeInset;
        void OnEnable() => eyeY = transform.position.y + RestHeight;

        void Update()
        {
            Vector2 delta = input.Look * (input.PointerLook ? mouseSensitivity : 150f * Time.deltaTime);
            transform.Rotate(0, delta.x, 0);
            pitch = Mathf.Clamp(pitch - delta.y, minimumPitch, maximumPitch);
            eyes.localRotation = Quaternion.Euler(pitch, 0, 0);
        }

        void LateUpdate()
        {
            float target = transform.position.y + RestHeight;
            if (motor.Grounded)
            {
                eyeY = Mathf.Clamp(eyeY, target - body.stepOffset, target + body.stepOffset);
                eyeY = Mathf.SmoothDamp(eyeY, target, ref smoothingVelocity, stairSmoothing);
            }
            else { eyeY = target; smoothingVelocity = 0; }

            float offset = cycle.Walking ? -Mathf.Cos(cycle.Phase * 2f * Mathf.PI) * bobAmplitude : 0;
            bob = Mathf.Lerp(bob, offset, 1f - Mathf.Exp(-16f * Time.deltaTime));
            eyes.localPosition = Vector3.up * (eyeY - transform.position.y + bob);
        }
    }
}
