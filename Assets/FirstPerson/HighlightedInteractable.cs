using UnityEngine;

namespace CBD.FirstPerson
{
    public abstract class HighlightedInteractable : MonoBehaviour, IInteractable
    {
        [Header("Discovery")]
        public bool countsForDiscovery = true;
        [Tooltip("Count this target through solid colliders, for example a cage. Interaction range still applies.")]
        public bool discoverThroughColliders;
        [Header("Interaction range")]
        [Tooltip("Metres to the hit surface. Zero uses the player's default."), Min(0)]
        public float interactionDistance;
        // Keep the serialized field names so existing scene and prefab overrides survive.
        [Header("Interaction audio")]
        [InspectorName("Interaction Sound")]
        [Tooltip("Optional. Plays once when the player interacts with this object.")]
        public AudioClip lookSound;
        [InspectorName("Interaction Volume"), Range(0,1)] public float lookVolume = 1f;

        [Header("Outline")]
        public bool overrideOutline;
        public Color outlineColour = new Color(0.42f,0.87f,1f);
        [Range(0,8)] public float outlineThickness = 2;
        [Range(0,2)] public float outlineIntensity = 0.85f;

        public abstract bool CanInteract(GameObject player);
        public abstract void Interact(GameObject player);
    }
}
