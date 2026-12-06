using UnityEngine;
using UnityEngine.Rendering;

namespace CBD.FirstPerson
{
    // Submit temporary draws only for the current target and the player's camera.
    internal sealed class TargetOutline : System.IDisposable
    {
        readonly Material shell;
        readonly MaterialPropertyBlock properties = new MaterialPropertyBlock();
        HighlightedInteractable current;
        Renderer[] parts;

        public TargetOutline(Shader shader) { shell = new Material(shader); }

        public void Draw(HighlightedInteractable item, Camera camera, ObjectInspection settings)
        {
            if (item != current)
            {
                Clear();
                current = item;
                parts = item ? item.GetComponentsInChildren<Renderer>() : null;
            }
            if (!item) return;
            Color colour = item.overrideOutline ? item.outlineColour : settings.outlineColour;
            float width = item.overrideOutline ? item.outlineThickness : settings.outlineThickness;
            float strength = item.overrideOutline ? item.outlineIntensity : settings.outlineIntensity;
            if (width <= 0 || strength <= 0) return;
            properties.SetColor("_Tint", colour);
            properties.SetFloat("_Width", width);
            properties.SetFloat("_Strength", strength);
            foreach (var part in parts)
            {
                if (!part || !part.enabled || !part.gameObject.activeInHierarchy) continue;
                Mesh mesh;
                if (part is SkinnedMeshRenderer skin && skin.sharedMesh)
                {
                    // Each submitted mesh needs its own geometry until the camera renders.
                    if (!snapshots.TryGetValue(skin, out mesh)) snapshots[skin] = mesh = new Mesh();
                    skin.BakeMesh(mesh);
                }
                else if (part.TryGetComponent<MeshFilter>(out var filter)) mesh = filter.sharedMesh;
                else continue;
                if (!mesh) continue;
                for (int sub = 0; sub < mesh.subMeshCount; sub++)
                    Graphics.DrawMesh(mesh, part.localToWorldMatrix, shell, part.gameObject.layer, camera,
                        sub, properties, ShadowCastingMode.Off, false, null, LightProbeUsage.Off);
            }
        }

        readonly System.Collections.Generic.Dictionary<SkinnedMeshRenderer, Mesh> snapshots = new();
        public void Clear()
        {
            current = null;
            parts = null;
            foreach (var mesh in snapshots.Values) Object.Destroy(mesh);
            snapshots.Clear();
        }
        public void Dispose() { Clear(); Object.Destroy(shell); }
    }
}

