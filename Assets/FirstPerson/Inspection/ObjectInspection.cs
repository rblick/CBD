using UnityEngine;

namespace CBD.FirstPerson
{
    [DisallowMultipleComponent]
    public sealed class ObjectInspection : MonoBehaviour
    {
        [Header("Presentation")]
        [SerializeField] Camera eyes;
        [SerializeField] Shader outlineShader, blurShader;
        [Tooltip("Blur radius in half-resolution pixels."), Range(0,12)] public float blurIntensity = 3;
        [Min(0)] public float transitionDuration = 0.22f;
        [Tooltip("Default opening range is Interaction Distance on Player Interaction."), Min(0.1f)]
        public float defaultInspectionDistance = 4;
        [Tooltip("Fraction of the shorter screen dimension."), Range(0.15f,0.85f)]
        public float displaySize = 0.5f;
        [Min(0)] public float rotationSpeed = 22;
        [Header("Default outline")]
        public Color outlineColour = new Color(0.42f,0.87f,1f);
        [Range(0,8)] public float outlineThickness = 2;
        [Range(0,2)] public float outlineIntensity = 0.85f;
        [Header("Item name")]
        public Font font;
        [Min(8)] public int fontSize = 24;
        public Color fontColour = Color.white;
        [Tooltip("Offset from below the model, in screen pixels. Positive Y moves down.")]
        public Vector2 nameOffset = new Vector2(0,8);
        [Header("Preview lighting")]
        public Color keyColour = new Color(1,0.93f,0.83f);
        [Min(0)] public float keyIntensity = 10;
        public Color fillColour = new Color(0.72f,0.85f,1);
        [Min(0)] public float fillIntensity = 6;

        InspectableObject item;
        HighlightedInteractable hovered;
        Collider hitSurface;
        bool requireSurface;
        TargetOutline outline;
        InspectionModel model;
        InspectionBackdrop backdrop;
        Vector3 anchor;
        string label;
        float fade, spin;
        bool closing;
        InspectionUI ui;
        internal bool Active => model != null;

        internal void Highlight(HighlightedInteractable target,Vector3 point,Collider surface = null)
        {
            hovered = target;
            hitSurface = target ? surface : null;
            if (!target) { outline?.Clear(); return; }
            anchor = target.transform.InverseTransformPoint(point);
            outline ??= new TargetOutline(outlineShader);
            outline.Draw(target,eyes,this);
        }

        internal InspectionBackdrop CreateBackdrop() => new InspectionBackdrop(eyes,blurShader);
        internal Vector3 ListenerPosition => eyes.transform.position;

        public void Open(InspectableObject target)
        {
            if (TryGetComponent<DiscoveryManager>(out var hunt) && hunt.Presenting) return;
            if (TryGetComponent<FixedObservation>(out var observation) && observation.Active) return;
            if (Active || !target || !target.isActiveAndEnabled) return;
            outline?.Clear();
            item = target;
            requireSurface = hovered == target && hitSurface;
            if (hovered != target) anchor = Vector3.zero;
            label = string.IsNullOrWhiteSpace(item.displayName) ? item.name : item.displayName;
            spin = (item.rotationSpeed < 0 ? rotationSpeed : item.rotationSpeed) * (item.reverseRotation ? -1 : 1);
            model = new InspectionModel(item,this,Mathf.CeilToInt(Mathf.Min(Screen.width,Screen.height)*displaySize));
            backdrop = CreateBackdrop();
            backdrop.Strength = blurIntensity;
            ui = new InspectionUI(backdrop.Display,model.Image,label,this);
            ui.Update(this,backdrop,0);
            fade = 0;
            closing = false;
            item.BeginInspection();
        }
        internal void Tick(bool use)
        {
            if (!item || !item.isActiveAndEnabled || use) closing = true;
            if (requireSurface && (!hitSurface || !hitSurface.enabled || !hitSurface.gameObject.activeInHierarchy))
                closing = true;
            if (!closing)
            {
                float limit = item.maximumInspectionDistance > 0 ? item.maximumInspectionDistance : defaultInspectionDistance;
                closing = Vector3.Distance(eyes.transform.position,item.transform.TransformPoint(anchor)) > limit;
            }
            fade = Mathf.MoveTowards(fade,closing ? 0 : 1,Time.unscaledDeltaTime / Mathf.Max(0.001f,transitionDuration));
            if (closing && fade <= 0) { Finish(); return; }
            model.Rotate(spin*Time.deltaTime);
            backdrop.Resize();
            backdrop.Strength = blurIntensity;
            ui.Update(this,backdrop,fade);
        }
        void Finish()
        {
            model?.Dispose();
            backdrop?.Dispose();
            ui = null;
            model = null;
            backdrop = null;
            var finished = item;
            item = null;
            if (finished) finished.EndInspection();
        }
        void OnDisable() { Finish(); outline?.Dispose(); outline = null; }

    }
}

