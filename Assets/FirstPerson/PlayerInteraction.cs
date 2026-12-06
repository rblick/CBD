using UnityEngine;

namespace CBD.FirstPerson
{
    [RequireComponent(typeof(FirstPersonInput))]
    public sealed class PlayerInteraction : MonoBehaviour
    {
        [SerializeField] Camera eyes;
        [Header("Interaction")]
        [Min(0)] public float interactionDistance = 2.5f;
        [Tooltip("Layers of eligible hit colliders. Other solid colliders still block the ray.")]
        public LayerMask interactionLayers = ~0;
        [Header("Crosshair")]
        [Range(1, 12)] public int size = 4;
        public Color idle = Color.white;
        public Color available = new Color(0.35f, 1f, 0.7f);
        FirstPersonInput input;
        bool targeted;
        void Awake() => input = GetComponent<FirstPersonInput>();

        void LateUpdate()
        {
            targeted = false;
            if (!input.Captured) return;
            Ray centre = eyes.ViewportPointToRay(new Vector3(0.5f, 0.5f));
            Ray ray = new Ray(eyes.transform.position, centre.direction);
            if (!Physics.Raycast(ray, out var hit, interactionDistance, ~0, QueryTriggerInteraction.Ignore)) return;
            if ((interactionLayers.value & (1 << hit.collider.gameObject.layer)) == 0) return;
            var target = hit.collider.GetComponentInParent<IInteractable>();
            if (target == null || (target is Behaviour b && !b.isActiveAndEnabled)) return;
            targeted = target.CanInteract(gameObject);
            if (targeted && input.Use) target.Interact(gameObject);
        }

        void OnGUI()
        {
            if (Event.current.type != EventType.Repaint || !input.Captured) return;
            Rect viewport = eyes.pixelRect;
            float side = targeted ? size + 2 : size;
            Color previous = GUI.color;
            GUI.color = targeted ? available : idle;
            GUI.DrawTexture(new Rect(viewport.center.x - side / 2f,
                Screen.height - viewport.center.y - side / 2f, side, side), Texture2D.whiteTexture);
            GUI.color = previous;
        }
    }
}
