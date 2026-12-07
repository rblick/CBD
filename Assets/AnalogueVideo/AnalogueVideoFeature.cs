using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.Universal;
using CBD.FirstPerson;

namespace CBD.Video
{
    public sealed class AnalogueVideoFeature : ScriptableRendererFeature
    {
        [SerializeField] Shader shader;
        VideoPass pass;
        public override void Create() { pass?.Release(); pass = new VideoPass(shader); }
        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData data)
        {
            var settings = AnalogueVideo.Current;
            var camera = data.cameraData.camera;
            pass.Prune();
            if (!shader || !settings || !settings.Matches(camera)) { pass.Forget(camera); return; }
            renderer.EnqueuePass(pass);
        }
        protected override void Dispose(bool disposing) => pass?.Release();

        sealed class VideoPass : ScriptableRenderPass
        {
            sealed class State
            {
                public Material material;
                public RTHandle history, nextHistory;
                public Vector3 position;
                public Quaternion rotation;
                public int frame, scene, cut, target, preset;
                public float fov;
                public void Release() { history?.Release(); nextHistory?.Release(); CoreUtils.Destroy(material); }
            }
            readonly Shader shader;
            readonly Dictionary<Camera,State> states = new();
            readonly List<Camera> stale = new();
            public VideoPass(Shader shader)
            {
                this.shader = shader;
                renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing;
                requiresIntermediateTexture = true;
            }
            public void Forget(Camera camera)
            {
                if (states.Remove(camera,out var state)) state.Release();
            }
            public void Prune()
            {
                foreach (var pair in states)
                    if (!pair.Key || Time.frameCount - pair.Value.frame > 2) stale.Add(pair.Key);
                foreach (var camera in stale) Forget(camera);
                stale.Clear();
            }
            public void Release() { foreach (var s in states.Values) s.Release(); states.Clear(); }

            public override void RecordRenderGraph(RenderGraph graph, ContextContainer frame)
            {
                var resources = frame.Get<UniversalResourceData>();
                if (resources.isActiveTargetBackBuffer) return;
                var data = frame.Get<UniversalCameraData>();
                var cam = data.camera;
                var settings = AnalogueVideo.Current;
                if (!settings || !settings.Matches(cam)) return;
                if (!states.TryGetValue(cam,out var s))
                    states[cam] = s = new State { material = CoreUtils.CreateEngineMaterial(shader) };
                var p = settings.preset;
                var m = s.material;
                p.Apply(m);
                m.SetFloat("_Mix",settings.intensity);
                m.SetFloat("_Clock",Time.realtimeSinceStartup);
                var input = resources.activeColorTexture;
                var desc = graph.GetTextureDesc(input);
                desc.name = "Analogue video output";
                desc.clearBuffer = false;
                desc.msaaSamples = MSAASamples.None;
                desc.depthBufferBits = DepthBits.None;
                var output = graph.CreateTexture(desc);
                m.SetFloat("_DotSize",0);
                if (settings.affectGameplayUI && cam.GetComponentInParent<PlayerInteraction>() is { } interaction && interaction.ShowDot)
                {
                    m.SetFloat("_DotSize",interaction.DotSize);
                    m.SetColor("_DotColour",interaction.DotColour);
                    interaction.FilteredFrame = Time.frameCount;
                }
                int cut = cam.TryGetComponent<VideoOutput>(out var tag) ? tag.cutVersion : 0;
                int target = cam.targetTexture ? cam.targetTexture.GetInstanceID() : 0;
                int scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().handle;
                bool reset = Time.frameCount - s.frame > 1 || s.scene != scene || s.cut != cut ||
                    s.target != target || s.preset != p.GetInstanceID() || Vector3.Distance(s.position,cam.transform.position)>1.5f ||
                    Quaternion.Angle(s.rotation,cam.transform.rotation)>55 || Mathf.Abs(s.fov-cam.fieldOfView)>8;
                s.frame=Time.frameCount; s.scene=scene; s.cut=cut; s.target=target; s.preset=p.GetInstanceID();
                s.position=cam.transform.position; s.rotation=cam.transform.rotation; s.fov=cam.fieldOfView;
                TextureHandle history = TextureHandle.nullHandle;
                if (p.ghosting.enabled && p.ghosting.amount>0)
                {
                    var rt = data.cameraTargetDescriptor;
                    rt.depthBufferBits=0; rt.msaaSamples=1; rt.bindMS=false;
                    reset |= RenderingUtils.ReAllocateHandleIfNeeded(ref s.history,rt,FilterMode.Bilinear,TextureWrapMode.Clamp,name:"Analogue signal history");
                    reset |= RenderingUtils.ReAllocateHandleIfNeeded(ref s.nextHistory,rt,FilterMode.Bilinear,TextureWrapMode.Clamp,name:"Analogue signal history");
                    history = graph.ImportTexture(s.history);
                    m.SetTexture("_History",s.history.rt);
                }
                else if (s.history != null) { s.history.Release(); s.nextHistory.Release(); s.history=null; s.nextHistory=null; }
                m.SetFloat("_HistoryWeight",history.IsValid() && !reset ? Mathf.Exp(-Time.unscaledDeltaTime / Mathf.Max(.01f,p.ghosting.seconds)) : 0);
                using (var builder = graph.AddBlitPass(new RenderGraphUtils.BlitMaterialParameters(input,output,m,0),"VHS and CRT",true))
                    if (history.IsValid()) builder.UseTexture(history);
                if (history.IsValid())
                {
                    var next = graph.ImportTexture(s.nextHistory);
                    using (var builder = graph.AddBlitPass(new RenderGraphUtils.BlitMaterialParameters(input,next,m,1),"Integrate signal history",true))
                        builder.UseTexture(history);
                    (s.history,s.nextHistory) = (s.nextHistory,s.history);
                }
                resources.cameraColor = output;
            }
        }
    }
}



