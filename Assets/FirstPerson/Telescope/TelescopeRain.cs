using UnityEngine;
using UnityEngine.Rendering;

namespace CBD.FirstPerson
{
    // One camera-specific draw, with world-space motion computed on the GPU.
    internal sealed class TelescopeRain
    {
        readonly Mesh mesh;
        readonly Material material;
        readonly MaterialPropertyBlock settings = new MaterialPropertyBlock();
        static readonly int Weather = Shader.PropertyToID("_RainWeather");

        public TelescopeRain()
        {
            var shader = Resources.Load<Shader>("CBDTelescopeRain");
            if (!shader || !shader.isSupported)
            {
                Debug.LogWarning("Telescope rain shader unavailable.");
                return;
            }
            material = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
            const int count = 5400;
            var positions = new Vector3[count * 4];
            var uv = new Vector2[count * 4];
            var seeds = new Vector2[count * 4];
            var indices = new int[count * 6];
            var random = new System.Random(7091);
            float Sample() => (float)random.NextDouble();
            for (int i = 0; i < count; ++i)
            {
                var center = new Vector3(Sample(), Sample(), Sample());
                var seed = new Vector2(Sample(), Sample());
                int v = i * 4, t = i * 6;
                for (int j = 0; j < 4; ++j)
                {
                    positions[v+j] = center;
                    seeds[v+j] = seed;
                    uv[v+j] = new Vector2((j & 1) * 2 - 1, j >> 1);
                }
                indices[t] = v; indices[t+1] = v+1; indices[t+2] = v+2;
                indices[t+3] = v+2; indices[t+4] = v+1; indices[t+5] = v+3;
            }
            mesh = new Mesh { name = "Telescope rain", hideFlags = HideFlags.HideAndDontSave,
                vertices = positions, uv = uv, uv2 = seeds, triangles = indices,
                bounds = new Bounds(Vector3.zero, Vector3.one * 50f) };
            mesh.UploadMeshData(true);
        }

        public void Draw(Camera camera, Vector3 origin, float strength, float speed, float wind)
        {
            if (!material || !camera || strength <= 0 || camera.cullingMask == 0) return;
            settings.SetVector(Weather, new Vector4(strength, speed, wind, Time.time));
            int layer = 0;
            while ((camera.cullingMask & (1 << layer)) == 0) ++layer;
            var rp = new RenderParams(material) {
                camera = camera, layer = layer,
                matProps = settings, shadowCastingMode = ShadowCastingMode.Off, receiveShadows = false,
                worldBounds = new Bounds(origin, Vector3.one * 50f)
            };
            Graphics.RenderMesh(rp, mesh, 0, Matrix4x4.Translate(origin));
        }

        public void Release()
        {
            if (mesh) Object.Destroy(mesh);
            if (material) Object.Destroy(material);
        }
    }
}

