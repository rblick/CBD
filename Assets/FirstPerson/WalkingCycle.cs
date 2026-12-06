using System;
using UnityEngine;

namespace CBD.FirstPerson
{
    [RequireComponent(typeof(FirstPersonMotor))]
    [DefaultExecutionOrder(-50)]
    public sealed class WalkingCycle : MonoBehaviour
    {
        [Header("Footstep and head bob frequency")]
        [Tooltip("Metres travelled per footfall. Both effects follow this cadence."), Min(0.1f)]
        public float stepDistance = 1.45f;
        public event Action<Collider> Footfall;
        public float Phase { get; private set; }
        public bool Walking { get; private set; }
        FirstPersonMotor motor;
        void Awake() => motor = GetComponent<FirstPersonMotor>();

        void Update()
        {
            Walking = motor.WalkedDistance > 0.05f * Time.deltaTime;
            if (!Walking) { Phase = 0.5f; return; }
            Phase += motor.WalkedDistance / Mathf.Max(0.1f, stepDistance);
            if (Phase < 1f) return;
            Phase %= 1f;
            Footfall?.Invoke(motor.Surface);
        }
    }
}
