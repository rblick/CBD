using UnityEngine;

namespace CBD.FirstPerson
{
    [RequireComponent(typeof(CharacterController), typeof(FirstPersonInput))]
    [DefaultExecutionOrder(-100)]
    public sealed class FirstPersonMotor : MonoBehaviour
    {
        [Header("Movement")]
        [Min(0)] public float walkingSpeed = 3.2f;
        [Tooltip("Speed while holding Sprint, in metres per second."), Min(0)]
        public float sprintSpeed = 5.5f;
        [Tooltip("Jump height in metres. Set to zero to disable jumping."), Min(0)]
        public float jumpHeight = 1.1f;
        [Tooltip("Downward acceleration in metres per second squared."), Min(0.1f)]
        public float gravity = 22f;

        [Header("Ground detection")]
        [Tooltip("Include walkable solid surfaces. The prefab is on Ignore Raycast.")]
        public LayerMask groundLayers = Physics.DefaultRaycastLayers;
        [Tooltip("Extra reach below one step for descending stairs."), Min(0.01f)]
        public float probeMargin = 0.08f;

        public bool Grounded { get; private set; }
        public float WalkedDistance { get; private set; }
        public Collider Surface { get; private set; }

        CharacterController body;
        FirstPersonInput input;
        float verticalSpeed;

        void Awake()
        {
            body = GetComponent<CharacterController>();
            input = GetComponent<FirstPersonInput>();
        }

        bool Probe(float reach, out RaycastHit hit)
        {
            float radius = body.radius * 0.85f;
            Vector3 foot = transform.TransformPoint(body.center) - Vector3.up * (body.height * 0.5f);
            float lift = body.stepOffset + body.skinWidth + 0.02f;
            // Prefer the tread under the capsule axis. A sphere alone can return
            // a steep edge normal where a horizontal tread meets its riser.
            if (Physics.Raycast(foot + Vector3.up * lift, Vector3.down, out hit,
                    lift + reach, groundLayers, QueryTriggerInteraction.Ignore)
                && Vector3.Angle(hit.normal, Vector3.up) <= body.slopeLimit + 0.1f)
                return true;
            Vector3 origin = foot + Vector3.up * (lift + radius);
            return Physics.SphereCast(origin, radius, Vector3.down, out hit, lift + reach,
                       groundLayers, QueryTriggerInteraction.Ignore)
                && Vector3.Angle(hit.normal, Vector3.up) <= body.slopeLimit + 0.1f;
        }

        void Update() => Move(input.Move, Time.deltaTime, input.JumpPressed, input.SprintHeld);

        void Move(Vector2 axis, float dt, bool jumpPressed, bool sprintHeld)
        {
            WalkedDistance = 0;
            if (dt <= 0) return;
            Vector3 wish = transform.right * axis.x + transform.forward * axis.y;
            Vector3 start = transform.position;
            bool jumping = Grounded && jumpPressed && jumpHeight > 0f;
            bool followGround = Grounded && !jumping;
            if (followGround && Probe(body.stepOffset + probeMargin, out var ground))
                wish = Vector3.ProjectOnPlane(wish, ground.normal).normalized * axis.magnitude;

            if (jumping)
                verticalSpeed = Mathf.Sqrt(2f * gravity * jumpHeight);

            float verticalTravel;
            if (followGround)
            {
                verticalSpeed = -2f;
                verticalTravel = verticalSpeed * dt;
            }
            else
            {
                verticalTravel = (verticalSpeed - 0.5f * gravity * dt) * dt;
                verticalSpeed -= gravity * dt;
            }

            float speed = sprintHeld ? Mathf.Max(walkingSpeed, sprintSpeed) : walkingSpeed;
            CollisionFlags flags = body.Move(wish * (speed * dt) + Vector3.up * verticalTravel);
            if ((flags & CollisionFlags.Above) != 0 && verticalSpeed > 0f)
                verticalSpeed = 0f;

            bool supported = !jumping && verticalTravel <= 0f && (flags & CollisionFlags.Below) != 0;
            float reach = followGround ? body.stepOffset + probeMargin : body.skinWidth + probeMargin;
            bool walkable = Probe(reach, out var floor);
            if (followGround && !supported && walkable)
                supported = (body.Move(Vector3.down * reach) & CollisionFlags.Below) != 0;

            Grounded = supported && walkable;
            Surface = Grounded ? floor.collider : null;
            if (supported) verticalSpeed = 0;
            Vector3 travel = transform.position - start;
            if (Grounded && axis.sqrMagnitude > 0)
                WalkedDistance = Vector3.ProjectOnPlane(travel, Vector3.up).magnitude;
        }
    }
}
