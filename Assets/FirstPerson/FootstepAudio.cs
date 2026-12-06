using UnityEngine;

namespace CBD.FirstPerson
{
    [RequireComponent(typeof(WalkingCycle), typeof(AudioSource))]
    public class FootstepAudio : MonoBehaviour
    {
        [Header("Footstep audio")]
        [SerializeField] AudioClip[] clips;
        [Range(0, 1)] public float volume = 0.35f;
        [Range(0, 0.2f)] public float pitchVariation = 0.04f;
        WalkingCycle cycle;
        AudioSource source;
        void Awake() { cycle = GetComponent<WalkingCycle>(); source = GetComponent<AudioSource>(); }
        void OnEnable() => cycle.Footfall += Play;
        void OnDisable() => cycle.Footfall -= Play;

        // Override to choose a bank using the ground collider's material.
        protected virtual AudioClip[] ClipsFor(Collider surface) => clips;

        void Play(Collider surface)
        {
            var bank = ClipsFor(surface);
            if (bank == null || bank.Length == 0) return;
            int first = Random.Range(0, bank.Length);
            for (int i = 0; i < bank.Length; i++)
            {
                var clip = bank[(first + i) % bank.Length];
                if (!clip) continue;
                source.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
                source.PlayOneShot(clip, volume);
                return;
            }
        }
    }
}
