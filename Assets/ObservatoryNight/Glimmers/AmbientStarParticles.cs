using UnityEngine;

namespace CBD.Observatory
{
    [RequireComponent(typeof(ParticleSystem)), DisallowMultipleComponent]
    public sealed class AmbientStarParticles : MonoBehaviour
    {
        [Header("Spawn volume")]
        [Tooltip("Full dimensions of the local box in metres. Move or rotate the emitter to position it.")]
        public Vector3 area = new Vector3(6, 3, 4);
        [Min(0), Tooltip("Average glimmers per second. Individual intervals vary.")]
        public float frequency = 1.05f;
        [Range(1, 100)] public int maximumParticles = 5;

        [Header("New particles")]
        [Min(0.001f)] public float minimumSize = 0.075f;
        [Min(0.001f)] public float maximumSize = 0.14f;
        [Min(0.05f)] public float minimumLifetime = 1.6f;
        [Min(0.05f)] public float maximumLifetime = 3.2f;
        public Color[] colours = {
            new Color(1, 0.97f, 0.94f),
            new Color(0.71f, 0.87f, 1),
            new Color(0.85f, 0.76f, 1)
        };
        [Min(0), Tooltip("Metres per second. Set to zero for stationary stars.")]
        public float driftSpeed = 0.012f;
        [Tooltip("Direction relative to this emitter.")]
        public Vector3 driftDirection = Vector3.up;

        [Header("Light and fading")]
        [Range(0, 5)] public float brightness = 1.55f;
        [Range(0, 1)] public float glowIntensity = 0.15f;
        [Min(0), Tooltip("Seconds to reach full brightness.")] public float fadeIn = 0.68f;
        [Min(0), Tooltip("Seconds to fade away.")] public float fadeOut = 0.82f;
        public bool twinkle = true;

        ParticleSystem stars;
        ParticleSystemRenderer billboards;
        MaterialPropertyBlock settings;
        readonly System.Random random = new System.Random(System.Guid.NewGuid().GetHashCode());
        float remaining;
        bool dirty;

        void OnEnable()
        {
            stars = GetComponent<ParticleSystem>();
            billboards = GetComponent<ParticleSystemRenderer>();
            settings ??= new MaterialPropertyBlock();
            remaining = Sample(0.05f, 1.3f);
            ApplySettings();
            stars.Play(false);
        }

        void OnDisable()
        {
            if (stars) stars.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        void OnValidate() => dirty = true;

        void ApplySettings()
        {
            var main = stars.main;
            main.maxParticles = maximumParticles;
            settings.SetVector("_StarSettings", new Vector4(brightness, glowIntensity, fadeIn, fadeOut));
            settings.SetFloat("_Twinkle", twinkle ? 1 : 0);
            billboards.SetPropertyBlock(settings);
            dirty = false;
        }

        float Sample(float a, float b) => Mathf.Lerp(a, b, (float)random.NextDouble());

        void Update()
        {
            if (dirty) ApplySettings();
            remaining -= Time.deltaTime * frequency;
            if (remaining > 0 || frequency <= 0) return;
            remaining = Sample(0.18f, 1.82f);
            if (stars.particleCount >= maximumParticles) return;

            var offset = new Vector3(Sample(-0.5f, 0.5f), Sample(-0.5f, 0.5f), Sample(-0.5f, 0.5f));
            var tint = colours != null && colours.Length > 0 ? colours[random.Next(colours.Length)] : Color.white;
            tint.a *= Sample(0.58f, 1);
            stars.Emit(new ParticleSystem.EmitParams {
                position = transform.TransformPoint(Vector3.Scale(area, offset)),
                velocity = transform.TransformDirection(driftDirection.normalized) * driftSpeed,
                startSize = Sample(minimumSize, maximumSize),
                startLifetime = Sample(minimumLifetime, maximumLifetime),
                startColor = tint
            }, 1);
        }

        void OnDrawGizmosSelected()
        {
            var matrix = Gizmos.matrix;
            var colour = Gizmos.color;
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.color = new Color(0.7f, 0.75f, 1);
            Gizmos.DrawWireCube(Vector3.zero, area);
            Gizmos.matrix = matrix;
            Gizmos.color = colour;
        }
    }
}
