using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace CBD.FirstPerson
{
    internal sealed class InspectionModel : System.IDisposable
    {
        const int PreviewLayer = 31;
        readonly GameObject stage = new GameObject("Inspection preview");
        readonly List<Mesh> baked = new();
        readonly Transform turntable;
        readonly Camera camera;
        public RenderTexture Image { get; }
        public InspectionModel(InspectableObject item, ObjectInspection settings, int pixels)
        {
            stage.transform.position = new Vector3(0, -10000, 0);
            turntable = Child("Turntable", stage.transform);
            Transform source = (item.customModel ? item.customModel : item.gameObject).transform;
            var alignment = Child("Alignment", turntable);
            var copy = Copy(source, alignment, true);
            copy.localScale = source.lossyScale;
            alignment.localRotation = Quaternion.Euler(item.initialRotation);
            var renderers = alignment.GetComponentsInChildren<MeshRenderer>();
            Bounds bounds = new Bounds(stage.transform.position, Vector3.zero);
            if (renderers.Length > 0)
            {
                bounds = renderers[0].bounds;
                foreach (var r in renderers) bounds.Encapsulate(r.bounds);
            }
            float factor = item.modelScale / Mathf.Max(0.001f, bounds.extents.magnitude);
            alignment.localPosition = -(bounds.center - stage.transform.position) * factor;
            alignment.localScale = Vector3.one * factor;
            turntable.localPosition = item.positionOffset;
            // The camera is on -Z. Turn the model toward it, then 20 degrees to screen-right.
            turntable.localRotation = Quaternion.Euler(0f, 160f, 0f);
            camera = Child("Preview camera",stage.transform).gameObject.AddComponent<Camera>();
            camera.transform.localPosition = Vector3.back * 8;
            camera.gameObject.AddComponent<CBD.Video.VideoOutput>().previewOnly = true;
            camera.orthographic = true;
            camera.orthographicSize = 1.08f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.clear;
            camera.cullingMask = 1 << PreviewLayer;
            camera.nearClipPlane = 0.01f;
            camera.farClipPlane = 24;
            camera.allowHDR = false;
            camera.GetUniversalAdditionalCameraData().renderPostProcessing = false;
            Image = new RenderTexture(Mathf.Clamp(pixels,128,1536), Mathf.Clamp(pixels,128,1536),24,RenderTextureFormat.ARGB32);
            camera.targetTexture = Image;
            LightAt(new Vector3(-2,2,-3),settings.keyColour,settings.keyIntensity);
            LightAt(new Vector3(2,0,1),settings.fillColour,settings.fillIntensity);
        }

        static Transform Child(string name, Transform parent)
        {
            var child = new GameObject(name).transform;
            child.SetParent(parent,false);
            return child;
        }

        Transform Copy(Transform from, Transform parent, bool root)
        {
            var node = Child(from.name,parent);
            if (!root)
            {
                node.localPosition = from.localPosition;
                node.localRotation = from.localRotation;
                node.localScale = from.localScale;
            }
            node.gameObject.layer = PreviewLayer;
            if (from.TryGetComponent<Renderer>(out var r) && r.enabled)
            {
                Mesh mesh = null;
                if (r is SkinnedMeshRenderer skin && skin.sharedMesh)
                {
                    mesh = new Mesh();
                    skin.BakeMesh(mesh);
                    baked.Add(mesh);
                }
                else if (from.TryGetComponent<MeshFilter>(out var f)) mesh = f.sharedMesh;
                if (mesh)
                {
                    node.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
                    var renderer = node.gameObject.AddComponent<MeshRenderer>();
                    var materials = r.sharedMaterials;
                    renderer.sharedMaterials = materials;
                    var block = new MaterialPropertyBlock();
                    r.GetPropertyBlock(block);
                    renderer.SetPropertyBlock(block);
                    for (int i=0;i<materials.Length;i++)
                    {
                        r.GetPropertyBlock(block,i);
                        if (!block.isEmpty) renderer.SetPropertyBlock(block,i);
                    }
                    renderer.shadowCastingMode = ShadowCastingMode.Off;
                }
            }
            foreach (Transform child in from)
                if (child.gameObject.activeSelf) Copy(child,node,false);
            return node;
        }

        void LightAt(Vector3 position, Color colour, float intensity)
        {
            var light = Child("Preview light",stage.transform).gameObject.AddComponent<Light>();
            light.transform.localPosition = position;
            light.type = LightType.Point;
            light.range = 8;
            light.color = colour;
            light.intensity = intensity;
            light.cullingMask = 1 << PreviewLayer;
        }
        public void Rotate(float degrees) => turntable.Rotate(Vector3.up,degrees,Space.Self);
        public void Dispose()
        {
            if (stage) stage.SetActive(false);
            if (camera) camera.targetTexture = null;
            Object.Destroy(stage);
            Object.Destroy(Image);
            foreach (var mesh in baked) Object.Destroy(mesh);
        }
    }
}



