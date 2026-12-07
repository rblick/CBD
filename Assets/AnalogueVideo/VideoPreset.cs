using System;
using UnityEngine;

namespace CBD.Video
{
    [CreateAssetMenu(menuName = "CBD/Analogue Video Preset")]
    public sealed class VideoPreset : ScriptableObject
    {
        [Serializable] public sealed class GrainSettings
        {
            [Tooltip("Enable this stage of the video effect.")] public bool enabled = true;
            [Tooltip("Grain amplitude."), Range(0f, 0.35f)] public float amount = 0.045f;
            [Tooltip("Grain cell size at 1080p."), Range(0.5f, 8f)] public float size = 1.4f;
            [Tooltip("New grain patterns per second."), Range(0f, 60f)] public float speed = 22f;
            [Tooltip("Blend monochrome noise into independent RGB noise."), Range(0f, 1f)] public float colour = 0.18f;
        }
        public GrainSettings grain = new();

        [Serializable] public sealed class InterferenceSettings
        {
            [Tooltip("Enable this stage of the video effect.")] public bool enabled = true;
            [Tooltip("Static strength within sweeping signal bands."), Range(0f, 1f)] public float amount = 0.12f;
            [Tooltip("Potential bursts per second."), Range(0f, 8f)] public float frequency = 0.5f;
            [Tooltip("Burst duration in seconds."), Range(0.01f, 3f)] public float duration = 0.22f;
            [Tooltip("Band travel speed."), Range(0f, 5f)] public float speed = 0.5f;
            [Tooltip("Always show static.")] public bool continuous = false;
        }
        public InterferenceSettings interference = new();

        [Serializable] public sealed class TrackingSettings
        {
            [Tooltip("Enable this stage of the video effect.")] public bool enabled = true;
            [Tooltip("Potential tracking faults per second."), Range(0f, 8f)] public float frequency = 0.35f;
            [Tooltip("Maximum horizontal slip in reference pixels."), Range(0f, 90f)] public float displacement = 7f;
            [Tooltip("Fraction of screen height in a torn band."), Range(0.002f, 0.5f)] public float thickness = 0.055f;
            [Tooltip("Fault duration in seconds."), Range(0.01f, 3f)] public float duration = 0.2f;
            [Tooltip("Extra distortion near the bottom edge."), Range(0f, 2f)] public float bottom = 0.45f;
        }
        public TrackingSettings tracking = new();

        [Serializable] public sealed class SoftnessSettings
        {
            [Tooltip("Enable this stage of the video effect.")] public bool enabled = true;
            [Tooltip("Horizontal blur radius in reference pixels."), Range(0f, 12f)] public float horizontal = 1.2f;
            [Tooltip("Vertical blur radius."), Range(0f, 12f)] public float vertical = 0.28f;
            [Tooltip("Mix neighbouring chroma into the softened image."), Range(0f, 1f)] public float bleed = 0.24f;
        }
        public SoftnessSettings softness = new();

        [Serializable] public sealed class ColourSettings
        {
            [Tooltip("Enable this stage of the video effect.")] public bool enabled = true;
            [Tooltip("Colourfulness. One preserves saturation."), Range(0f, 3f)] public float saturation = 1.14f;
            [Tooltip("Contrast around mid-grey."), Range(0f, 2f)] public float contrast = 1.07f;
            [Tooltip("Brightness multiplier."), Range(0f, 2f)] public float brightness = 1f;
            [Tooltip("Display gamma adjustment."), Range(0.2f, 3f)] public float gamma = 1f;
            [Tooltip("Cool to warm balance."), Range(-1f, 1f)] public float temperature = 0.04f;
            [Tooltip("Raise the black level."), Range(0f, 0.4f)] public float blackLift = 0.025f;
            [Tooltip("Lower the shadow cutoff."), Range(0f, 0.4f)] public float crush = 0.01f;
            [Tooltip("White preserves the channel balance.")] public Color tint = Color.white;
        }
        public ColourSettings colour = new();

        [Serializable] public sealed class MisalignmentSettings
        {
            [Tooltip("Enable this stage of the video effect.")] public bool enabled = true;
            [Tooltip("Channel offset in reference pixels."), Range(0f, 15f)] public float distance = 1.35f;
            [Tooltip("Offset direction in degrees."), Range(-180f, 180f)] public float angle = 0f;
            [Tooltip("Increase separation during interference.")] public bool animated = true;
            [Tooltip("Smear chroma horizontally while preserving luminance."), Range(0f, 1f)] public float chromaTrail = 0.28f;
        }
        public MisalignmentSettings misalignment = new();

        [Serializable] public sealed class ScanlinesSettings
        {
            [Tooltip("Enable this stage of the video effect.")] public bool enabled = true;
            [Tooltip("Darkening of each line."), Range(0f, 0.9f)] public float opacity = 0.115f;
            [Tooltip("Line period at 1080p."), Range(2f, 24f)] public float spacing = 4f;
            [Tooltip("Dark fraction of each line period."), Range(0.03f, 0.95f)] public float thickness = 0.42f;
            [Tooltip("Rolling speed in cycles per second. Zero is stationary."), Range(-5f, 5f)] public float roll = 0f;
        }
        public ScanlinesSettings scanlines = new();

        [Serializable] public sealed class CurvatureSettings
        {
            [Tooltip("Enable this stage of the video effect.")] public bool enabled = false;
            [Tooltip("Horizontal barrel distortion."), Range(0f, 0.4f)] public float horizontal = 0.023f;
            [Tooltip("Vertical barrel distortion."), Range(0f, 0.4f)] public float vertical = 0.02f;
            [Tooltip("Rounded corner radius relative to image height."), Range(0f, 0.4f)] public float corners = 0.025f;
        }
        public CurvatureSettings curvature = new();

        [Serializable] public sealed class PhosphorSettings
        {
            [Tooltip("Enable this stage of the video effect.")] public bool enabled = false;
            [Tooltip("Width of one RGB stripe at 1080p."), Range(1f, 8f)] public float size = 1.5f;
            [Tooltip("Aperture grille intensity."), Range(0f, 0.8f)] public float amount = 0.09f;
        }
        public PhosphorSettings phosphor = new();

        [Serializable] public sealed class HalationSettings
        {
            [Tooltip("Enable this stage of the video effect.")] public bool enabled = true;
            [Tooltip("Strength of highlight bloom."), Range(0f, 1f)] public float amount = 0.09f;
            [Tooltip("Radius in reference pixels."), Range(0.5f, 24f)] public float radius = 3f;
            [Tooltip("Minimum highlight luminance."), Range(0f, 1f)] public float threshold = 0.68f;
        }
        public HalationSettings halation = new();

        [Serializable] public sealed class InstabilitySettings
        {
            [Tooltip("Enable this stage of the video effect.")] public bool enabled = true;
            [Tooltip("Horizontal wobble in reference pixels."), Range(0f, 15f)] public float wobble = 0.8f;
            [Tooltip("Horizontal oscillations per second."), Range(0f, 8f)] public float wobbleRate = 0.65f;
            [Tooltip("Occasional vertical slip in reference pixels."), Range(0f, 32f)] public float vertical = 0.8f;
            [Tooltip("Vertical slip opportunities per second."), Range(0f, 4f)] public float verticalRate = 0.2f;
            [Tooltip("Maximum smooth brightness fluctuation."), Range(0f, 0.25f)] public float flicker = 0.018f;
            [Tooltip("Brightness fluctuation rate."), Range(0f, 6f)] public float flickerRate = 0.7f;
        }
        public InstabilitySettings instability = new();

        [Serializable] public sealed class VignetteSettings
        {
            [Tooltip("Enable this stage of the video effect.")] public bool enabled = true;
            [Tooltip("Edge darkening."), Range(0f, 1f)] public float amount = 0.17f;
            [Tooltip("Distance from centre before darkening."), Range(0.1f, 1.5f)] public float radius = 0.78f;
            [Tooltip("Width of the vignette transition."), Range(0.02f, 1.5f)] public float softness = 0.5f;
        }
        public VignetteSettings vignette = new();

        [Serializable] public sealed class GhostingSettings
        {
            [Tooltip("Enable this stage of the video effect.")] public bool enabled = false;
            [Tooltip("Fraction of the persisted signal mixed into the picture."), Range(0f, 1f)] public float amount = 0.25f;
            [Tooltip("History decay time in seconds."), Range(0.01f, 2f)] public float seconds = 0.16f;
        }
        public GhostingSettings ghosting = new();

        [Serializable] public sealed class ResolutionSettings
        {
            [Tooltip("Enable this stage of the video effect.")] public bool enabled = false;
            [Tooltip("Horizontal signal samples."), Range(64f, 1920f)] public float width = 520f;
            [Tooltip("Vertical signal samples."), Range(48f, 1080f)] public float height = 360f;
            [Tooltip("Interpolate signal samples. Zero uses nearest sample."), Range(0f, 1f)] public float filter = 0.8f;
            [Tooltip("Extra horizontal low-pass filtering."), Range(0f, 1f)] public float softness = 0.35f;
        }
        public ResolutionSettings resolution = new();

        internal void Apply(Material m)
        {
            m.SetFloat("_GrainOn", grain.enabled ? 1f : 0f);
            m.SetVector("_Grain0", new Vector4(grain.amount, grain.size, grain.speed, grain.colour));
            m.SetFloat("_InterferenceOn", interference.enabled ? 1f : 0f);
            m.SetVector("_Interference0", new Vector4(interference.amount, interference.frequency, interference.duration, interference.speed));
            m.SetVector("_Interference1", new Vector4(interference.continuous ? 1f : 0f, 0, 0, 0));
            m.SetFloat("_TrackingOn", tracking.enabled ? 1f : 0f);
            m.SetVector("_Tracking0", new Vector4(tracking.frequency, tracking.displacement, tracking.thickness, tracking.duration));
            m.SetVector("_Tracking1", new Vector4(tracking.bottom, 0, 0, 0));
            m.SetFloat("_SoftnessOn", softness.enabled ? 1f : 0f);
            m.SetVector("_Softness0", new Vector4(softness.horizontal, softness.vertical, softness.bleed, 0));
            m.SetFloat("_ColourOn", colour.enabled ? 1f : 0f);
            m.SetVector("_Colour0", new Vector4(colour.saturation, colour.contrast, colour.brightness, colour.gamma));
            m.SetVector("_Colour1", new Vector4(colour.temperature, colour.blackLift, colour.crush, 0));
            m.SetFloat("_MisalignmentOn", misalignment.enabled ? 1f : 0f);
            m.SetVector("_Misalignment0", new Vector4(misalignment.distance, misalignment.angle, misalignment.animated ? 1f : 0f, misalignment.chromaTrail));
            m.SetFloat("_ScanlinesOn", scanlines.enabled ? 1f : 0f);
            m.SetVector("_Scanlines0", new Vector4(scanlines.opacity, scanlines.spacing, scanlines.thickness, scanlines.roll));
            m.SetFloat("_CurvatureOn", curvature.enabled ? 1f : 0f);
            m.SetVector("_Curvature0", new Vector4(curvature.horizontal, curvature.vertical, curvature.corners, 0));
            m.SetFloat("_PhosphorOn", phosphor.enabled ? 1f : 0f);
            m.SetVector("_Phosphor0", new Vector4(phosphor.size, phosphor.amount, 0, 0));
            m.SetFloat("_HalationOn", halation.enabled ? 1f : 0f);
            m.SetVector("_Halation0", new Vector4(halation.amount, halation.radius, halation.threshold, 0));
            m.SetFloat("_InstabilityOn", instability.enabled ? 1f : 0f);
            m.SetVector("_Instability0", new Vector4(instability.wobble, instability.wobbleRate, instability.vertical, instability.verticalRate));
            m.SetVector("_Instability1", new Vector4(instability.flicker, instability.flickerRate, 0, 0));
            m.SetFloat("_VignetteOn", vignette.enabled ? 1f : 0f);
            m.SetVector("_Vignette0", new Vector4(vignette.amount, vignette.radius, vignette.softness, 0));
            m.SetFloat("_GhostingOn", ghosting.enabled ? 1f : 0f);
            m.SetVector("_Ghosting0", new Vector4(ghosting.amount, ghosting.seconds, 0, 0));
            m.SetFloat("_ResolutionOn", resolution.enabled ? 1f : 0f);
            m.SetVector("_Resolution0", new Vector4(resolution.width, resolution.height, resolution.filter, resolution.softness));
            m.SetColor("_Tint", colour.tint);
        }
    }
}
