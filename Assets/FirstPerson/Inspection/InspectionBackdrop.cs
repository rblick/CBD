using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering;

namespace CBD.FirstPerson
{
    internal sealed class InspectionBackdrop : System.IDisposable
    {
        readonly Camera eyes, display;
        readonly Material material;
        readonly RenderTexture original;
        public Camera Display => display;
        public Texture World => world;
        public Texture Blurred => blurred;
        public float Strength { get; set; }
        RenderTexture world, horizontal, blurred;
        public InspectionBackdrop(Camera eyes, Shader shader)
        {
            this.eyes = eyes;
            original = eyes.targetTexture;
            material = new Material(shader);
            display = new GameObject("Inspection background output").AddComponent<Camera>();
            display.clearFlags = CameraClearFlags.SolidColor;
            display.backgroundColor = Color.black;
            display.gameObject.AddComponent<CBD.Video.VideoOutput>().source = eyes;
            CBD.Video.VideoOutput.Cut(eyes);
            display.cullingMask = 1 << 31;
            display.transform.position = Vector3.down * 12000;
            display.farClipPlane = 4;
            display.allowHDR = false;
            RenderPipelineManager.endCameraRendering += AfterCamera;
            display.depth = eyes.depth + 2;
            display.GetUniversalAdditionalCameraData().renderShadows = false;
            Resize();
        }
        static RenderTexture Texture(int w,int h,int depth)
        {
            return new RenderTexture(Mathf.Max(1,w),Mathf.Max(1,h),depth)
                { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
        }
        public void Resize()
        {
            int w = Mathf.Max(1,Screen.width), h = Mathf.Max(1,Screen.height);
            if (world && world.width == w && world.height == h) return;
            Release();
            world = Texture(w,h,24);
            horizontal = Texture(w/2,h/2,0);
            blurred = Texture(w/2,h/2,0);
            eyes.targetTexture = world;
        }
        void AfterCamera(ScriptableRenderContext context, Camera finished)
        {
            if (finished != eyes || Strength <= 0) return;
            var previous = RenderTexture.active;
            material.SetVector("_Direction",new Vector4(Strength*2,0,0,0));
            Graphics.Blit(world,horizontal,material);
            material.SetVector("_Direction",new Vector4(0,Strength,0,0));
            Graphics.Blit(horizontal,blurred,material);
            RenderTexture.active = previous;
        }
        void Release()
        {
            if (eyes) eyes.targetTexture = original;
            Object.Destroy(world);
            Object.Destroy(horizontal);
            Object.Destroy(blurred);
        }
        public void Dispose()
        {
            RenderPipelineManager.endCameraRendering -= AfterCamera;
            if (display)
            {
                display.enabled = false;
                Object.Destroy(display.gameObject);
            }
            Release();
            Object.Destroy(material);
        }
    }
}


