using UnityEditor;
using UnityEngine;

namespace CBD.Video
{
    [CustomEditor(typeof(AnalogueVideo))]
    public sealed class AnalogueVideoEditor : Editor
    {
        Editor presetEditor;
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var preset = ((AnalogueVideo)target).preset;
            if (!preset) return;
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Shared preset settings",EditorStyles.boldLabel);
            CreateCachedEditor(preset,null,ref presetEditor);
            presetEditor.OnInspectorGUI();
        }
        void OnDisable() { if (presetEditor) DestroyImmediate(presetEditor); }
    }
}
