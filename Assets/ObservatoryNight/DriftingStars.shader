Shader "Observatory/Drifting Stars"
{
    Properties
    {
        [MainTexture][NoScaleOffset] _BaseMap ("Star pattern", 2D) = "black" {}
        [HDR] _EmissionColor ("Star emission", Color) = (3.8,4.2,5.4,1)
        _RiseSpeed ("Shared upward speed (metres per second)", Range(0,0.5)) = 0.125
        [Header(Near stars)]
        _OpacityA ("Opacity", Range(0,1)) = 0.67
        [IntRange] _TilesA ("Repeats around dome", Range(1,10)) = 4
        _RotationA ("Rotation (degrees per second)", Range(-3,3)) = 0.56
        [Header(Far stars)]
        _OpacityB ("Opacity", Range(0,1)) = 0.43
        [IntRange] _TilesB ("Repeats around dome", Range(1,10)) = 5
        _RotationB ("Rotation (degrees per second)", Range(-3,3)) = -0.36
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Name "Starfield"
            Tags { "LightMode"="UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            CBUFFER_START(UnityPerMaterial)
                float4 _EmissionColor;
                float _OpacityA, _TilesA, _RotationA;
                float _OpacityB, _TilesB, _RotationB;
                float _RiseSpeed;
            CBUFFER_END

            struct Varyings
            {
                float4 clip : SV_POSITION;
                float3 dome : TEXCOORD0;
                float fog : TEXCOORD1;
            };

            static const float VerticalPeriod = 22.5;

            Varyings vert(float3 position : POSITION)
            {
                Varyings o;
                o.clip = TransformObjectToHClip(position);
                // The AO mesh is Z-up, with the dome centred on its local Z axis.
                o.dome = position * 100.0;
                o.fog = ComputeFogFactor(o.clip.z);
                return o;
            }

            float3 layer(float2 uv, float2 dx, float2 dy, float2 roof, float cap,
                         float count, float speed, float2 phase)
            {
                float turns = _Time.y * (speed / 360.0);
                // Convert shared travel to UVs after tiling so both layers rise together.
                float travel = _Time.y * _RiseSpeed * count / VerticalPeriod;
                float2 offset = phase - float2(turns * count, travel);
                float3 wall = SAMPLE_TEXTURE2D_GRAD(_BaseMap, sampler_BaseMap,
                    uv * count + offset, dx * count, dy * count).rgb;

                // Blend to a rotating flat projection before the polar coordinates pinch.
                float s, c;
                sincos(turns * TWO_PI, s, c);
                float2 top = mul(float2x2(c,s,-s,c), roof) * float2(1,2) * (count / (2.0 * VerticalPeriod));
                top += phase - float2(0, travel);
                return lerp(wall, SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, top).rgb, cap);
            }

            half4 frag(Varyings i) : SV_Target
            {
                float2 p = i.dome.xy;
                float r = length(p);
                float cap = 1 - smoothstep(3.0, 6.3, r);
                float height = i.dome.z - 6.0 + max(0.0, 7.0 - r);
                float2 uv = float2(atan2(p.y, p.x + 0.00001) / TWO_PI, height / VerticalPeriod);
                // Differentiate the angle before wrapping to avoid a blurred vertical seam.
                float2 grad = float2(-p.y,p.x) / (TWO_PI * max(dot(p,p), 0.01));
                float2 dx = float2(dot(grad,ddx(p)),ddx(uv.y));
                float2 dy = float2(dot(grad,ddy(p)),ddy(uv.y));
                float3 a = layer(uv,dx,dy,p,cap,round(_TilesA),_RotationA,float2(.17,.09));
                float3 b = layer(uv,dx,dy,p,cap,round(_TilesB),_RotationB,float2(.54,.61));
                // Composite both translucent light layers over night, keeping the shell depth opaque.
                float3 stars = a * _OpacityA + b * _OpacityB;
                float3 color = float3(.0008,.0012,.004) + stars * _EmissionColor.rgb;
                return half4(MixFog(color,i.fog),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
