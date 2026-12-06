using UnityEngine;

namespace CBD.FirstPerson
{
    [DisallowMultipleComponent]
    public sealed class InspectableObject : MonoBehaviour, IInteractable
    {
        [Header("Identity and range")]
        public string displayName;
        [Tooltip("Metres from the camera to the hit surface. Zero uses the player default."), Min(0)]
        public float interactionDistance;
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
        [Header("Outline")]
        public bool overrideOutline;
        public Color outlineColour = new Color(0.42f, 0.87f, 1f);
        [Range(0,8)] public float outlineThickness = 2;
        [Range(0,2)] public float outlineIntensity = 0.85f;
        public bool CanInteract(GameObject player) => isActiveAndEnabled &&
            player.TryGetComponent<ObjectInspection>(out var inspection) && inspection.isActiveAndEnabled;
        public void Interact(GameObject player) => player.GetComponent<ObjectInspection>().Open(this);
    }
}
