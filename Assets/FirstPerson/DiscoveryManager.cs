using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CBD.FirstPerson
{
    [DisallowMultipleComponent]
    public sealed class DiscoveryManager : MonoBehaviour
    {
        [Header("Discovery")]
        public bool tracking = true;
        [Min(1)] public int total = 4;
        [Header("Counter")]
        public bool showCounter = true;
        [Tooltip("{0} is the number found, {1} is your manual total.")]
        public string counterFormat = "Objects Found: {0} / {1}";
        [Tooltip("Pixels from the top left, positive Y down.")]
        public Vector2 counterPosition = new Vector2(24,22);
        public Font counterFont;
        [Min(8)] public int counterSize = 19;
        public Color counterColour = new Color(.92f,.96f,1);
        [Range(0,1)] public float counterOpacity = .92f;
        public bool discoveryGlow = true;

        [Header("Opening")]
        [Tooltip("Leave blank to skip the opening message.")]
        [TextArea(3,12)] public string openingMessage = "Welcome to the Astral Observatory.\n\nLook around and see how many hidden treasures you can find.";

        [Header("Completion")]
        [TextArea(5,18)] public string message = "You found every little treasure in the observatory.\n\nStay a while. The stars will still be here.";
        public AudioClip completionAudio;
        [Range(0,1)] public float audioVolume = .6f;

        [Header("Shared message settings")]
        public Font messageFont;
        [Min(8)] public int messageSize = 28;
        public Color messageColour = new Color(1,.97f,.9f);
        public TextAnchor alignment = TextAnchor.MiddleCenter;
        [Min(120)] public float maximumWidth = 800;
        [Range(.8f,2)] public float lineSpacing = 1.25f;
        [Range(0,12)] public float blurIntensity = 4;
        [Min(0)] public float fadeIn = 1.2f, fadeOut = .65f;
        [Min(0)] public float minimumDisplayDuration = 5;
        public string instruction = "Left-click to continue.";

        // Survive disabling or replacing the player, even with domain reload disabled.
        static readonly HashSet<HighlightedInteractable> found = new();
        static HighlightedInteractable final;
        static bool complete, shown, welcomed;
        public int Count => found.Count;
        public bool Complete => complete;
        internal bool Presenting => backdrop != null;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetSession()
        {
            found.Clear();
            final = null;
            complete = shown = welcomed = false;
        }

        ObjectInspection inspection;
        FixedObservation telescope;
        FirstPersonInput input;
        DiscoveryUI ui;
        InspectionBackdrop backdrop;
        Behaviour[] controls;
        bool[] restore;
        float opened, closed, glow, fade, closingAlpha;
        bool armed, closing, opening;

        System.Collections.IEnumerator Start()
        {
            if (welcomed || !tracking || string.IsNullOrWhiteSpace(openingMessage)) yield break;
            welcomed = true;
            BeginMessage(true);
            // Exclude the time Unity spends loading and rendering the first frame.
            yield return null;
            if (Presenting && opening) opened = Time.unscaledTime;
        }

        void Awake()
        {
            inspection = GetComponent<ObjectInspection>();
            telescope = GetComponent<FixedObservation>();
            input = GetComponent<FirstPersonInput>();
            controls = new Behaviour[] { GetComponent<FirstPersonMotor>(), GetComponent<FirstPersonView>(),
                GetComponent<WalkingCycle>(), GetComponent<FootstepAudio>() };
            restore = new bool[controls.Length];
        }

        void OnEnable() => ui = new DiscoveryUI(this);
        void OnDisable()
        {
            Finish();
            ui?.Dispose();
            ui = null;
        }

        // Called only on a fresh exploration ray, never on the stale hover left by a mode change.
        internal bool Observe(HighlightedInteractable item, bool visible)
        {
            if (!isActiveAndEnabled || !tracking || inspection.Active || (telescope && telescope.Active)) return false;
            if (Presenting) return true;
            if (!complete && item && item.countsForDiscovery &&
                (visible || item.discoverThroughColliders) && found.Add(item))
            {
                glow = 1;
                if (Count >= Mathf.Max(1,total))
                {
                    complete = true;
                    final = item;
                }
            }
            if (!complete || shown || (final && item == final)) return false;
            shown = true;
            BeginMessage(false);
            return true;
        }

        void BeginMessage(bool isOpening)
        {
            opening = isOpening;
            inspection.Highlight(null, default);
            backdrop = inspection.CreateBackdrop();
            input.CompletionLocked = true;
            for (int i=0;i<controls.Length;i++)
            {
                restore[i] = controls[i] && controls[i].enabled;
                if (restore[i]) controls[i].enabled = false;
            }
            armed = closing = false;
            opened = Time.unscaledTime;
            if (!opening && completionAudio) AudioSource.PlayClipAtPoint(completionAudio, inspection.ListenerPosition, audioVolume);
            Present();
        }

        void LateUpdate()
        {
            if (!tracking) Finish();
            if (Presenting) Present();
            glow = Mathf.MoveTowards(glow,0,Time.unscaledDeltaTime * 2);
            ui.Counter(tracking && showCounter && !Presenting && !inspection.Active &&
                       !(telescope && telescope.Active), glow);
        }

        void Present()
        {
            float now = Time.unscaledTime;
            float elapsed = now - opened;
            if (!closing)
            {
                fade = fadeIn <= 0 ? 1 : Mathf.Clamp01(elapsed / fadeIn);
                // Arm only after the prompt has appeared. Never reuse a press from the waiting period.
                if (armed && Mouse.current?.leftButton.wasPressedThisFrame == true)
                {
                    closed = now;
                    closingAlpha = fade;
                    closing = true;
                }
                armed = elapsed >= minimumDisplayDuration;
            }
            if (closing)
            {
                fade = fadeOut <= 0 ? 0 : closingAlpha * Mathf.Clamp01(1-(now-closed)/fadeOut);
                if (fade <= 0) { Finish(); return; }
            }
            backdrop.Resize();
            backdrop.Strength = blurIntensity;
            ui.Message(backdrop, opening ? openingMessage : message, Mathf.SmoothStep(0,1,fade), armed);
        }

        void Finish()
        {
            if (!Presenting) return;
            ui.HideMessage();
            backdrop.Dispose();
            backdrop = null;
            if (input) input.CompletionLocked = false;
            for (int i=0;i<controls.Length;i++)
                if (controls[i] && restore[i]) controls[i].enabled = true;
        }

#if UNITY_EDITOR
        [UnityEditor.CustomEditor(typeof(DiscoveryManager))]
        sealed class SettingsEditor : UnityEditor.Editor
        {
            public override void OnInspectorGUI()
            {
                DrawDefaultInspector();
                var m = (DiscoveryManager)target;
                var scene = m.gameObject.scene;
                if (!scene.isLoaded || !m.tracking) return;
                int eligible = 0;
                foreach (var root in scene.GetRootGameObjects())
                    foreach (var obj in root.GetComponentsInChildren<HighlightedInteractable>())
                        if (obj.isActiveAndEnabled && obj.countsForDiscovery) eligible++;
                if (eligible != m.total)
                    UnityEditor.EditorGUILayout.HelpBox($"This scene has {eligible} active discovery objects. Your manual total is {m.total}.", UnityEditor.MessageType.Warning);
            }
        }
#endif
    }
}


