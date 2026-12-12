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
        ObjectInspection inspection;
        FixedObservation observation;
        RaycastHit[] overlappingHits = new RaycastHit[8];

        bool HitWorld(Ray ray,out RaycastHit hit)
        {
            if (!Physics.Raycast(ray,out hit,eyes.farClipPlane,~0,QueryTriggerInteraction.Ignore)) return false;
            if (!hit.transform.IsChildOf(transform)) return true;

            // At steep downward angles the capsule can sit between the eyes and the ground.
            int count;
            while ((count = Physics.RaycastNonAlloc(ray,overlappingHits,eyes.farClipPlane,~0,QueryTriggerInteraction.Ignore)) == overlappingHits.Length)
                System.Array.Resize(ref overlappingHits,overlappingHits.Length*2);
            float closest = float.PositiveInfinity;
            for (int i=0;i<count;i++)
            {
                var candidate = overlappingHits[i];
                if (candidate.distance >= closest || candidate.collider.transform.IsChildOf(transform)) continue;
                hit = candidate;
                closest = hit.distance;
            }
            return closest < float.PositiveInfinity;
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
            if (!HitWorld(ray, out var hit)
                || (interactionLayers.value & (1 << hit.collider.gameObject.layer)) == 0)
            {
                inspection?.Highlight(null,default);
                return;
            }
            var target = hit.collider.GetComponentInParent<IInteractable>();
            var item = target as HighlightedInteractable;
            float range = item && item.interactionDistance > 0 ? item.interactionDistance : interactionDistance;
            targeted = hit.distance <= range && target != null && !(target is Behaviour b && !b.isActiveAndEnabled)
                && target.CanInteract(gameObject);
            inspection?.Highlight(targeted ? item : null,hit.point,hit.collider);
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


