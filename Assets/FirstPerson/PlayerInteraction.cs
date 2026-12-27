using UnityEngine;

namespace CBD.FirstPerson
{
    [RequireComponent(typeof(FirstPersonInput))]
    public sealed class PlayerInteraction : MonoBehaviour
    {
        [SerializeField] Camera eyes;
        [Header("Interaction")]
        [Min(0)] public float interactionDistance = 2.5f;
        [Tooltip("Only eligible interactables on these layers can be targeted. Other colliders do not block selection.")]
        public LayerMask interactionLayers = ~0;
        [Header("Crosshair")]
        [Range(1, 12)] public int size = 4;
        public Color idle = Color.white;
        public Color available = new Color(0.35f, 1f, 0.7f);
        FirstPersonInput input;
        bool targeted;
        ObjectInspection inspection;
        FixedObservation observation;
        RaycastHit[] overlappingHits = new RaycastHit[8];

        bool TryTarget(Ray ray, out RaycastHit hit, out IInteractable target)
        {
            hit = default;
            target = null;
            // A full buffer can omit closer hits. Retry before choosing a target.
            int count;
            while ((count = Physics.RaycastNonAlloc(ray, overlappingHits, eyes.farClipPlane,
                interactionLayers, QueryTriggerInteraction.Ignore)) == overlappingHits.Length)
                System.Array.Resize(ref overlappingHits, overlappingHits.Length * 2);

            float closest = float.PositiveInfinity;
            for (int i = 0; i < count; i++)
            {
                var candidate = overlappingHits[i];
                if (candidate.distance >= closest || candidate.collider.transform.IsChildOf(transform)) continue;
                var item = candidate.collider.GetComponentInParent<IInteractable>();
                if (item == null || (item is Behaviour behaviour && !behaviour.isActiveAndEnabled)) continue;
                float range = item is HighlightedInteractable highlighted && highlighted.interactionDistance > 0
                    ? highlighted.interactionDistance : interactionDistance;
                if (candidate.distance > range || !item.CanInteract(gameObject)) continue;
                target = item;
                hit = candidate;
                closest = candidate.distance;
            }
            return target != null;
        }

        void Awake()
        {
            input = GetComponent<FirstPersonInput>();
            inspection = GetComponent<ObjectInspection>();
            observation = GetComponent<FixedObservation>();
        }

        void LateUpdate()
        {
            targeted = false;
            if (observation && observation.Active) { observation.Tick(); return; }
            if (inspection && inspection.Active)
            {
                inspection.Tick(input.Use);
                return;
            }
            if (!input.Captured) { inspection?.Highlight(null,default); return; }
            Ray centre = eyes.ViewportPointToRay(new Vector3(0.5f, 0.5f));
            Ray ray = new Ray(eyes.transform.position, centre.direction);
            targeted = TryTarget(ray, out var hit, out var target);
            inspection?.Highlight(target as HighlightedInteractable, hit.point, hit.collider);
            if (targeted && input.Use)
            {
                target.Interact(gameObject);
                if (observation && observation.Active) inspection?.Highlight(null,default);
            }
        }

        internal int FilteredFrame { get; set; } = -1;
        internal bool ShowDot => isActiveAndEnabled && input && input.Captured && !(inspection && inspection.Active) && !(observation && observation.Active);
        internal float DotSize => targeted ? size + 2 : size;
        internal Color DotColour => targeted ? available : idle;

        void OnGUI()
        {
            if (observation && observation.Active) return;
            if (Event.current.type != EventType.Repaint || !ShowDot || FilteredFrame == Time.frameCount) return;
            Rect viewport = eyes.pixelRect;
            float side = DotSize;
            Color previous = GUI.color;
            GUI.color = DotColour;
            GUI.DrawTexture(new Rect(viewport.center.x - side / 2f,
                Screen.height - viewport.center.y - side / 2f, side, side), Texture2D.whiteTexture);
            GUI.color = previous;
        }
    }
}


