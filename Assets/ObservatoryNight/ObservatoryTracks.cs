using UnityEngine;

namespace CBD
{
    [DisallowMultipleComponent]
    public sealed class ObservatoryTracks : MonoBehaviour
    {
        [Header("Track 1 - distance and muffling")]
        [Tooltip("Move this GameObject to position the sound.")]
        public AudioClip distanceTrack;
        [Min(0)] public float clearDistance = 2f;
        [Min(0.1f)] public float muffledDistance = 12f;
        [Range(0,1)] public float nearVolume = .24f;
        [Range(0,1)] public float farVolume = .85f;
        [Range(200,10000)] public float muffledCutoffHz = 1050f;
        [Header("Track 2 - constant volume")]
        public AudioClip constantTrack;
        [Range(0,1)] public float constantVolume = .32f;

        AudioSource variable, steady;
        AudioLowPassFilter lowPass;
        AudioListener listener;
        float blend;
        bool initialized;

        AudioSource CreateSource(string label)
        {
            var child = new GameObject(label);
            child.transform.SetParent(transform, false);
            var source = child.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = true;
            // Manual gain replaces the usual falloff. Keep the stereo image intact.
            source.spatialBlend = 0;
            source.dopplerLevel = 0;
            source.bypassReverbZones = true;
            return source;
        }

        void Awake()
        {
            variable = CreateSource("01 - Distance");
            lowPass = variable.gameObject.AddComponent<AudioLowPassFilter>();
            lowPass.lowpassResonanceQ = 1f;
            steady = CreateSource("02 - Constant");
        }

        static void SetClip(AudioSource source, AudioClip clip)
        {
            if (source.clip == clip) return;
            source.Stop();
            source.clip = clip;
            if (clip) source.Play();
        }

        void LateUpdate()
        {
            if (distanceTrack && (!listener || !listener.isActiveAndEnabled))
                listener = FindFirstObjectByType<AudioListener>();
            if (listener && distanceTrack)
            {
                float distance = Vector3.Distance(transform.position, listener.transform.position);
                float t = Mathf.InverseLerp(clearDistance, Mathf.Max(clearDistance + .01f, muffledDistance), distance);
                float target = Mathf.SmoothStep(0, 1, t);
                blend = initialized ? Mathf.Lerp(blend, target, 1 - Mathf.Exp(-12 * Time.unscaledDeltaTime)) : target;
                initialized = true;
                variable.volume = Mathf.Lerp(nearVolume, farVolume, blend);
                lowPass.enabled = blend > .001f;
                if (lowPass.enabled)
                    lowPass.cutoffFrequency = 22000 * Mathf.Pow(muffledCutoffHz / 22000, blend);
            }
            else initialized = false;
            steady.volume = constantVolume;
            SetClip(variable, listener ? distanceTrack : null);
            SetClip(steady, constantTrack);
        }

        void OnDisable()
        {
            if (variable) SetClip(variable, null);
            if (steady) SetClip(steady, null);
            initialized = false;
        }

        void OnDestroy()
        {
            if (variable) Destroy(variable.gameObject);
            if (steady) Destroy(steady.gameObject);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, clearDistance);
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, muffledDistance);
        }
    }
}
