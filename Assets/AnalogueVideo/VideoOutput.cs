using UnityEngine;

namespace CBD.Video
{
    // Inspection uses two intermediate cameras and one final composition camera.
    public sealed class VideoOutput : MonoBehaviour
    {
        public Camera source;
        public bool previewOnly;
        public int cutVersion { get; private set; }
        public static void Cut(Camera camera)
        {
            if (!camera.TryGetComponent<VideoOutput>(out var output))
                output = camera.gameObject.AddComponent<VideoOutput>();
            output.cutVersion++;
        }
    }
}
