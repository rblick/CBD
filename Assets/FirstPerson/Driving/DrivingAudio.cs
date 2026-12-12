using UnityEngine;

namespace CBD.FirstPerson
{
    [RequireComponent(typeof(CircularDrive),typeof(AudioSource))]
    public sealed class DrivingAudio : MonoBehaviour
    {
        public AudioClip drivingClip, startupClip;
        [Range(0,1)] public float masterVolume=.4f;
        [Range(.1f,3)] public float minimumPitch=.7f, maximumPitch=1.2f;
        [Min(.01f)] public float minimumDistance=1;
        [Min(.02f)] public float maximumDistance=14;
        [Min(0)] public float fadeDuration=.5f;
        public bool varyPitchWithSpeed=true;
        AudioSource motor;
        CircularDrive drive;
        bool running;
        void Awake()
        {
            drive=GetComponent<CircularDrive>();
            motor=GetComponent<AudioSource>();
            motor.playOnAwake=false;
            motor.volume=0;
            motor.loop=true;
            motor.spatialBlend=1;
            motor.rolloffMode=AudioRolloffMode.Linear;
            motor.dopplerLevel=0;
        }
        void OnEnable() => drive.Stopped+=Silence;
        void OnDisable() { drive.Stopped-=Silence; Silence(); }
        void Silence() { motor.Stop(); motor.volume=0; running=false; }
        void Update()
        {
            if (drive.Speed<=0) { if(running) Silence(); return; }
            float fraction=Mathf.Clamp01(drive.Speed/Mathf.Max(.01f,drive.maximumSpeed));
            motor.minDistance=minimumDistance;
            motor.maxDistance=Mathf.Max(minimumDistance+.01f,maximumDistance);
            motor.pitch=varyPitchWithSpeed ? Mathf.Lerp(minimumPitch,maximumPitch,fraction) : maximumPitch;
            motor.volume=Mathf.MoveTowards(motor.volume,masterVolume*fraction,Time.deltaTime/Mathf.Max(.001f,fadeDuration));
            if(!running || motor.clip!=drivingClip)
            {
                motor.clip=drivingClip;
                if(drivingClip) motor.Play();
                if(!running && startupClip) motor.PlayOneShot(startupClip);
                running=true;
            }
        }
    }
}
