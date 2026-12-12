using UnityEngine;

namespace CBD.FirstPerson
{
    [RequireComponent(typeof(CircularDrive))]
    public sealed class VehicleVisuals : MonoBehaviour
    {
        [Tooltip("Wheel pivots with local X as axle and local Z forward.")]
        public Transform[] frontWheels, rearWheels;
        public Transform body;
        [Min(.001f)] public float wheelRadius=.11f;
        [Range(0,45)] public float steeringLimit=24;
        [Range(0,15)] public float bodyTilt=4;
        CircularDrive drive;
        Quaternion[] frontRest,rearRest;
        Quaternion bodyRest;
        float spin;
        void Awake()
        {
            drive=GetComponent<CircularDrive>();
            frontRest=Rest(frontWheels);
            rearRest=Rest(rearWheels);
            if(body) bodyRest=body.localRotation;
        }
        static Quaternion[] Rest(Transform[] wheels)
        {
            var poses=new Quaternion[wheels?.Length??0];
            for(int i=0;i<poses.Length;i++) if(wheels[i]) poses[i]=wheels[i].localRotation;
            return poses;
        }
        void Update()
        {
            if(drive.DistanceThisFrame<=0) return;
            spin=Mathf.Repeat(spin+drive.DistanceThisFrame/Mathf.Max(.001f,wheelRadius)*Mathf.Rad2Deg,360);
            float turn=Mathf.Clamp(drive.TurnRate/90,-1,1);
            Rotate(frontWheels,frontRest,turn*steeringLimit);
            Rotate(rearWheels,rearRest,0);
            if(body) body.localRotation=bodyRest*Quaternion.Euler(0,0,turn*bodyTilt);
        }
        void Rotate(Transform[] wheels,Quaternion[] poses,float steer)
        {
            for(int i=0;i<poses.Length;i++) if(wheels[i])
                wheels[i].localRotation=poses[i]*Quaternion.Euler(0,steer,0)*Quaternion.Euler(spin,0,0);
        }
    }
}
