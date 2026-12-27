using UnityEngine;

namespace CBD.FirstPerson
{
    [DisallowMultipleComponent]
    public sealed class FixedObservation : MonoBehaviour
    {
        [SerializeField] Camera eyes;
        [Header("Telescope rain")]
        [SerializeField, Range(0, 2)] float rainStrength = 1f;
        [SerializeField, Min(0)] float rainSpeed = 14f;
        [SerializeField, Range(-10, 10)] float rainWind = 2.1f;
        TelescopeRain rain;
        FirstPersonInput input;
        ObjectInspection inspection;
        Behaviour[] walking;
        bool[] wasEnabled;
        Vector3 localPosition, viewpoint, pitchAxis;
        Quaternion localRotation, initial;
        float previousFov, sensitivity, yaw, pitch;
        Vector2 yawLimits, pitchLimits;
        bool clampYaw, clampPitch;
        int enteredFrame;
        public bool Active { get; private set; }
        public bool Available => isActiveAndEnabled && !Active && (!input || !input.CompletionLocked) && (!inspection || !inspection.Active);

        void Awake()
        {
            input = GetComponent<FirstPersonInput>();
            inspection = GetComponent<ObjectInspection>();
            walking = new Behaviour[] { GetComponent<FirstPersonMotor>(),GetComponent<FirstPersonView>(),
                GetComponent<WalkingCycle>(),GetComponent<FootstepAudio>() };
            wasEnabled = new bool[walking.Length];
        }
        public void Enter(Telescope scope)
        {
            if (!Available || !scope || !scope.observationPoint) return;
            localPosition = eyes.transform.localPosition;
            localRotation = eyes.transform.localRotation;
            previousFov = eyes.fieldOfView;
            viewpoint = scope.observationPoint.position;
            initial = scope.InitialRotation;
            pitchAxis = Vector3.Cross(Vector3.up, initial * Vector3.forward);
            if (pitchAxis.sqrMagnitude < 0.000001f)
                pitchAxis = Vector3.ProjectOnPlane(initial * Vector3.right, Vector3.up);
            pitchAxis.Normalize();
            sensitivity = scope.sensitivity;
            yawLimits = scope.horizontalLimits;
            pitchLimits = scope.verticalLimits;
            clampYaw = scope.limitHorizontal;
            clampPitch = scope.limitVertical;
            yaw = pitch = 0;
            enteredFrame = Time.frameCount;
            for (int i=0;i<walking.Length;i++)
            {
                wasEnabled[i] = walking[i].enabled;
                walking[i].enabled = false;
            }
            GetComponent<AudioSource>().Stop();
            Active = true;
            input.Observing = true;
            CBD.Video.VideoOutput.Cut(eyes);
            eyes.fieldOfView = scope.fieldOfView;
            eyes.transform.SetPositionAndRotation(viewpoint,initial);
        }
        internal void Tick()
        {
            if (Time.frameCount == enteredFrame) return;
            if (input.ObservationExitPressed) { Leave(); return; }
            ApplyLook(input.PointerLook ? input.Look * sensitivity : Vector2.zero);
        }

        void ApplyLook(Vector2 delta)
        {
            yaw = Angle(yaw + delta.x,clampYaw,yawLimits);
            pitch = Angle(pitch + delta.y,clampPitch,pitchLimits);
            // Keep yaw upright and pitch on a horizontal axis even at a tilted viewpoint.
            Quaternion rotation = Quaternion.AngleAxis(yaw, Vector3.up) *
                Quaternion.AngleAxis(-pitch, pitchAxis) * initial;
            eyes.transform.SetPositionAndRotation(viewpoint, rotation);
        }
        static float Angle(float value,bool limited,Vector2 limits) => limited
            ? Mathf.Clamp(value,Mathf.Min(limits.x,limits.y),Mathf.Max(limits.x,limits.y))
            : Mathf.DeltaAngle(0,value);
        void LateUpdate()
        {
            if (!Active || rainStrength <= 0 || !eyes) return;
            rain ??= new TelescopeRain();
            rain.Draw(eyes, viewpoint, rainStrength, rainSpeed, rainWind);
        }
        void OnDestroy() => rain?.Release();
        void OnDisable() => Leave();
        void Leave()
        {
            if (!Active) return;
            Active = false;
            input.Observing = false;
            if (eyes)
            {
                eyes.transform.SetLocalPositionAndRotation(localPosition,localRotation);
                CBD.Video.VideoOutput.Cut(eyes);
                eyes.fieldOfView = previousFov;
            }
            for (int i=0;i<walking.Length;i++) if (walking[i]) walking[i].enabled = wasEnabled[i];
        }
    }
}

