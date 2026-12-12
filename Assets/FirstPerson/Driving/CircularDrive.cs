using UnityEngine;

namespace CBD.FirstPerson
{
    [DisallowMultipleComponent, DefaultExecutionOrder(-60)]
    public sealed class CircularDrive : MonoBehaviour
    {
        [Header("Route")]
        [Min(0.1f)] public float radius = 3;
        [Tooltip("Optional world-space centre. When empty the route passes through the vehicle's placed position.")]
        public Transform centre;
        [Range(0,360)] public float startingAngle;
        public bool clockwise = true;
        [Header("Drive")]
        [Min(0)] public float maximumSpeed = 2;
        [Tooltip("Seconds from rest to maximum speed."), Min(0.01f)] public float accelerationDuration = 1;
        [Tooltip("Braking rate when the target speed decreases, in metres per second squared."), Min(0.01f)] public float deceleration = 4;
        [Tooltip("Maximum yaw change in degrees per second."), Min(1)] public float turningSpeed = 200;
        [Header("Steering imperfections")]
        [Tooltip("Maximum radial deviation in metres."), Min(0)] public float swayIntensity = 0.095f;
        [Tooltip("Sway cycles per metre travelled."), Min(0)] public float swayFrequency = 0.32f;
        [Range(0,1)] public float swayRandomness = 0.45f;
        [Header("Ground contact")]
        public LayerMask groundLayers = Physics.DefaultRaycastLayers;
        [Min(0.05f)] public float groundDetectionDistance = 1;
        [Tooltip("Height of the root pivot above the ground.")] public float groundOffset;
        [Range(0,1)] public float groundAlignment = 1;

        public float Speed { get; private set; }
        public float DistanceThisFrame { get; private set; }
        public float TurnRate { get; private set; }
        public event System.Action Stopped;
        InspectableObject item;
        Vector3 initialCentre;
        float angle, distance, seed;
        bool initialized;
        readonly RaycastHit[] hits = new RaycastHit[16];

        static Vector3 Radial(float a) => new Vector3(Mathf.Sin(a),0,Mathf.Cos(a));
        Vector3 Centre => centre ? centre.position : initialCentre;
        void Awake() => item = GetComponent<InspectableObject>();
        void OnEnable() { if (item) item.InspectionChanged += OnInspection; }
        void OnDisable()
        {
            if (item) item.InspectionChanged -= OnInspection;
            StopDrive();
        }
        void Start()
        {
            angle = startingAngle * Mathf.Deg2Rad;
            initialCentre = transform.position - Radial(angle)*radius;
            seed = Mathf.Repeat(GetInstanceID()*0.0137f,97f);
            var start = Centre + Radial(angle)*radius;
            if (Ground(start,start.y,out var hit)) start.y = hit.point.y + groundOffset;
            transform.SetPositionAndRotation(start,Quaternion.LookRotation(Tangent(angle)));
            initialized = true;
        }
        Vector3 Tangent(float a) => Radial(a+Mathf.PI*0.5f)*(clockwise ? 1 : -1);
        void OnInspection(bool active) { if (active) StopDrive(); }
        void StopDrive()
        {
            Speed = DistanceThisFrame = TurnRate = 0;
            Stopped?.Invoke();
        }
        bool Ground(Vector3 at,float height,out RaycastHit closest)
        {
            Vector3 origin = new Vector3(at.x,height+groundDetectionDistance,at.z);
            int count = Physics.RaycastNonAlloc(origin,Vector3.down,hits,2*groundDetectionDistance,groundLayers,QueryTriggerInteraction.Ignore);
            closest = default;
            float best = float.PositiveInfinity;
            for (int i=0;i<count;i++)
            {
                var hit=hits[i];
                if (hit.distance >= best || hit.collider.transform.IsChildOf(transform)) continue;
                best=hit.distance;
                closest=hit;
            }
            return best < float.PositiveInfinity;
        }
        float Sway(float travel)
        {
            float phase = travel*swayFrequency*2*Mathf.PI;
            float variation = Mathf.PerlinNoise(seed,travel*swayFrequency)-Mathf.PerlinNoise(seed,0);
            return Mathf.Min(radius*.45f,swayIntensity)*Mathf.Lerp(Mathf.Sin(phase),variation,swayRandomness);
        }
        void Update()
        {
            DistanceThisFrame=TurnRate=0;
            float dt=Time.deltaTime;
            if (!initialized || dt<=0 || (item && item.IsInspected)) return;
            float nextSpeed=Mathf.MoveTowards(Speed,maximumSpeed,dt*(Speed>maximumSpeed ? deceleration : maximumSpeed/Mathf.Max(.01f,accelerationDuration)));
            float step=(Speed+nextSpeed)*0.5f*dt;
            Speed=nextSpeed;
            if (step<=0) return;
            float currentRadius=Mathf.Max(.05f,radius+Sway(distance));
            float slope=(Sway(distance+.01f)-Sway(distance))/.01f;
            float advance=step/Mathf.Sqrt(1+slope*slope);
            float nextAngle=angle+(clockwise ? 1 : -1)*advance/currentRadius;
            Vector3 next=Centre+Radial(nextAngle)*(radius+Sway(distance+advance));
            Vector3 start=transform.position;
            next.y=start.y;
            next=Vector3.MoveTowards(start,next,step);
            if (!Ground(next,start.y-groundOffset,out var floor)) { StopDrive(); return; }
            next.y=floor.point.y+groundOffset;
            Vector3 up=Vector3.Slerp(Vector3.up,floor.normal,groundAlignment);
            Vector3 direction=Vector3.ProjectOnPlane(next-start,up);
            Quaternion rotation=transform.rotation;
            if (direction.sqrMagnitude>1e-12f)
            {
                rotation=Quaternion.RotateTowards(rotation,Quaternion.LookRotation(direction,up),turningSpeed*dt);
                TurnRate=Vector3.SignedAngle(transform.forward,rotation*Vector3.forward,up)/dt;
            }
            transform.SetPositionAndRotation(next,rotation);
            DistanceThisFrame=Vector3.Distance(start,next);
            angle=Mathf.Repeat(nextAngle,2*Mathf.PI);
            distance+=advance;
        }
        void OnDrawGizmosSelected()
        {
            float a=startingAngle*Mathf.Deg2Rad;
            Vector3 c=centre ? centre.position : initialized ? initialCentre : transform.position-Radial(a)*radius;
            Gizmos.color=Color.cyan;
            Gizmos.DrawWireSphere(c,.1f);
            float sway=Mathf.Min(radius*.45f,swayIntensity);
            for(int ring=-1;ring<=1;ring++)
            {
                Gizmos.color=ring==0 ? Color.cyan : new Color(.4f,.8f,.8f,.4f);
                float r=radius+ring*sway;
                for(int i=0;i<64;i++)
                    Gizmos.DrawLine(c+Radial(i*Mathf.PI/32)*r,c+Radial((i+1)*Mathf.PI/32)*r);
            }
            Vector3 origin=c+Radial(a)*radius, tip=origin+Tangent(a)*.6f;
            Gizmos.color=Color.yellow;
            Gizmos.DrawLine(origin,tip);
            Gizmos.DrawLine(tip,tip-Tangent(a)*.18f+Radial(a)*.1f);
            Gizmos.DrawLine(tip,tip-Tangent(a)*.18f-Radial(a)*.1f);
        }
    }
}
