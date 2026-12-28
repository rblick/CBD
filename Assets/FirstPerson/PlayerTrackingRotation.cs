using UnityEngine;

namespace CBD.FirstPerson
{
    [DisallowMultipleComponent]
    [AddComponentMenu("CBD/Player Tracking Rotation")]
    public sealed class PlayerTrackingRotation : MonoBehaviour
    {
        public bool trackingEnabled = true;
        [Tooltip("Leave empty to rotate this object, or assign one of its children.")]
        public Transform rotatingPart;
        [Tooltip("Optional physical player root. Defaults to the scene's FirstPersonMotor.")]
        public Transform playerRoot;
        [Tooltip("World-space offset in metres from the player's feet.")]
        public Vector3 targetPositionOffset = new Vector3(0, 1.65f, 0);
        [Tooltip("Local Euler angles that point +Z along the model's actual gaze. Use Y = 180 for a model facing -Z.")]
        public Vector3 modelOrientationOffset;
        [Tooltip("Distance in metres to the offset target. Zero means unlimited.")]
        [Min(0)] public float maximumTrackingDistance = 8;

        [Header("Horizontal (positive turns right)")]
        public bool horizontalTracking = true;
        public bool unrestrictedHorizontal;
        [Min(0)] public float horizontalSpeed = 90;
        [Range(-180,0)] public float minimumYaw = -70;
        [Range(0,180)] public float maximumYaw = 70;

        [Header("Vertical (positive looks up)")]
        public bool verticalTracking = true;
        [Min(0)] public float verticalSpeed = 60;
        [Range(-90,0)] public float minimumPitch = -30;
        [Range(0,90)] public float maximumPitch = 35;

        [Header("Out of range")]
        public bool returnToOriginal = true;
        [Tooltip("Maximum degrees per second when returning to the starting pose.")]
        [Min(0)] public float returnSpeed = 55;

        Transform pivot, automaticPlayer;
        InspectableObject inspection;
        Quaternion rest;
        float yaw, pitch, nextSearch;

        Transform Part => rotatingPart && rotatingPart.IsChildOf(transform) ? rotatingPart : transform;

        void Awake() => BindPart();

        void BindPart()
        {
            if (pivot) pivot.localRotation = rest;
            pivot = Part;
            rest = pivot.localRotation;
            inspection = pivot.GetComponentInParent<InspectableObject>();
            yaw = pitch = 0;
        }

        Transform ResolvePlayer()
        {
            if (playerRoot) return playerRoot;
            if (!automaticPlayer && Time.unscaledTime >= nextSearch)
            {
                nextSearch = Time.unscaledTime + 1;
                var motor = FindFirstObjectByType<FirstPersonMotor>();
                if (motor) automaticPlayer = motor.transform;
            }
            return automaticPlayer;
        }

        // Ease into the last few degrees without exceeding the configured angular speed.
        static float Step(float angle, float goal, float speed, float dt)
        {
            float difference = Mathf.Abs(goal - angle);
            float step = Mathf.Min(speed * dt, difference * (1 - Mathf.Exp(-12 * dt)));
            return Mathf.MoveTowards(angle, goal, difference < .002f && speed > 0 ? difference : step);
        }

        void LateUpdate()
        {
            if (pivot != Part) BindPart();
            if (!trackingEnabled || (inspection && inspection.IsInspected)) return;
            var player = ResolvePlayer();
            Vector3 delta = player ? player.position + targetPositionOffset - pivot.position : Vector3.zero;
            bool inRange = player && player.gameObject.activeInHierarchy &&
                (maximumTrackingDistance <= 0 || delta.sqrMagnitude <= maximumTrackingDistance * maximumTrackingDistance);
            if (!inRange && !returnToOriginal) return;
            if (inRange && delta.sqrMagnitude < .000001f) return;

            var basis = Quaternion.Euler(modelOrientationOffset);
            var parent = pivot.parent ? pivot.parent.rotation : Quaternion.identity;
            float desiredYaw = 0, desiredPitch = 0;
            if (inRange)
            {
                Vector3 local = Quaternion.Inverse(parent * rest * basis) * delta;
                float horizontal = Mathf.Sqrt(local.x * local.x + local.z * local.z);
                if (horizontalTracking)
                {
                    desiredYaw = horizontal < .001f ? yaw : Mathf.Atan2(local.x,local.z) * Mathf.Rad2Deg;
                    if (!unrestrictedHorizontal)
                    {
                        // Hold the previous side in a narrow cone directly behind the pivot.
                        if (Mathf.Abs(desiredYaw) > 177 && Mathf.Abs(yaw) > 1)
                            desiredYaw = Mathf.Sign(yaw) * Mathf.Abs(desiredYaw);
                        desiredYaw = Mathf.Clamp(desiredYaw,minimumYaw,maximumYaw);
                    }
                }
                if (verticalTracking)
                    desiredPitch = Mathf.Clamp(Mathf.Atan2(local.y,horizontal) * Mathf.Rad2Deg,minimumPitch,maximumPitch);
            }

            float dt = Time.deltaTime;
            // Limited tracking must go back through neutral, never through the forbidden rear arc.
            if (unrestrictedHorizontal)
                desiredYaw = yaw + Mathf.DeltaAngle(yaw,desiredYaw);
            yaw = Step(yaw,desiredYaw,inRange && horizontalTracking ? horizontalSpeed : returnSpeed,dt);
            if (unrestrictedHorizontal) yaw = Mathf.DeltaAngle(0,yaw);
            pitch = Step(pitch,desiredPitch,inRange && verticalTracking ? verticalSpeed : returnSpeed,dt);
            pivot.localRotation = rest * basis * Quaternion.Euler(-pitch,yaw,0) * Quaternion.Inverse(basis);
        }

#if UNITY_EDITOR
        void OnDrawGizmosSelected()
        {
            Transform part = Part;
            Vector3 origin = part.position;
            Quaternion reference = Application.isPlaying && pivot == part
                ? (part.parent ? part.parent.rotation : Quaternion.identity) * rest : part.rotation;
            var axes = reference * Quaternion.Euler(modelOrientationOffset);
            float radius = maximumTrackingDistance > 0 ? Mathf.Min(maximumTrackingDistance,1.2f) : 1.2f;
            Gizmos.color = new Color(.45f,.8f,1,.3f);
            if (maximumTrackingDistance > 0) Gizmos.DrawWireSphere(origin,maximumTrackingDistance);
            void Arc(Vector3 axis,float min,float max,Color colour)
            {
                UnityEditor.Handles.color = colour;
                var first = axes * (Quaternion.AngleAxis(min,axis) * Vector3.forward);
                var last = axes * (Quaternion.AngleAxis(max,axis) * Vector3.forward);
                UnityEditor.Handles.DrawWireArc(origin,axes*axis,first,max-min,radius);
                if (max-min >= 360) return;
                Gizmos.color = colour;
                Gizmos.DrawRay(origin,first*radius);
                Gizmos.DrawRay(origin,last*radius);
            }
            using (new UnityEditor.Handles.DrawingScope(Color.white))
            {
                if (horizontalTracking) Arc(Vector3.up,unrestrictedHorizontal ? -180 : minimumYaw,
                    unrestrictedHorizontal ? 180 : maximumYaw,Color.cyan);
                if (verticalTracking) Arc(Vector3.left,minimumPitch,maximumPitch,Color.yellow);
            }
            Gizmos.color = Color.green;
            Gizmos.DrawRay(origin,part.rotation * Quaternion.Euler(modelOrientationOffset) * Vector3.forward * radius);
        }
#endif
    }
}
