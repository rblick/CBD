using UnityEngine;

namespace CBD.Video
{
    [ExecuteAlways, DisallowMultipleComponent]
    public sealed class AnalogueVideo : MonoBehaviour
    {
        [Tooltip("Bypass all video processing.")] public bool masterEnabled = true;
        [Range(0,1), Tooltip("Blend the processed picture with the original.")] public float intensity = 0.65f;
        [Tooltip("Select an asset to edit its effect groups.")] public VideoPreset preset;
        [Tooltip("Leave empty to process game cameras in this scene.")] public Camera onlyCamera;
        [Tooltip("Process the gameplay crosshair and final inspection composition.")] public bool affectGameplayUI = true;
        [Tooltip("Preview the effect in the Scene view.")] public bool previewSceneView;
        internal static AnalogueVideo Current { get; private set; }
        void OnEnable() => Current = this;
        void OnDisable() { if (Current == this) Current = null; }

        internal bool Matches(Camera camera)
        {
            if (!masterEnabled || intensity <= 0 || !preset) return false;
            if (camera.cameraType == CameraType.SceneView) return previewSceneView;
            if (camera.cameraType != CameraType.Game || camera.gameObject.scene != gameObject.scene) return false;
            camera.TryGetComponent<VideoOutput>(out var tag);
            if (tag && tag.previewOnly) return false;
            Camera owner = tag && tag.source ? tag.source : camera;
            if (onlyCamera && onlyCamera != owner) return false;
            if (tag && tag.source) return affectGameplayUI;
            return !(affectGameplayUI && camera.GetComponentInParent<CBD.FirstPerson.ObjectInspection>() is { } inspection && inspection.Active);
        }
    }
}


