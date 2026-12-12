using UnityEngine;

namespace CBD.FirstPerson
{
    [DisallowMultipleComponent]
    public sealed class InspectableObject : HighlightedInteractable
    {
        int viewers;
        public bool IsInspected => viewers > 0;
        public event System.Action<bool> InspectionChanged;
        internal void BeginInspection()
        {
            if (++viewers == 1) InspectionChanged?.Invoke(true);
        }
        internal void EndInspection()
        {
            if (viewers > 0 && --viewers == 0) InspectionChanged?.Invoke(false);
        }
        [Header("Identity and range")]
        public string displayName;
        [Tooltip("Metres from the camera to the original interaction point. Zero uses the player default."), Min(0)]
        public float maximumInspectionDistance;
        [Header("Inspection model")]
        public GameObject customModel;
        [Min(0.01f)] public float modelScale = 1;
        [Tooltip("Offset in the preview camera's local coordinates. Its view is two units tall.")]
        public Vector3 positionOffset;
        public Vector3 initialRotation;
        [Tooltip("Degrees per second. Negative uses the player default, zero stops rotation.")]
        public float rotationSpeed = -1;
        public bool reverseRotation;
        public override bool CanInteract(GameObject player) => isActiveAndEnabled &&
            player.TryGetComponent<ObjectInspection>(out var inspection) && inspection.isActiveAndEnabled;
        public override void Interact(GameObject player) => player.GetComponent<ObjectInspection>().Open(this);
    }
}

