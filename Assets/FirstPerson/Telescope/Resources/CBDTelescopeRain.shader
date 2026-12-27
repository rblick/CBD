Shader "CBD/TelescopeRain"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+60" "RenderType"="Transparent" }
        Pass
        {
            Cull Off
            ZTest LEqual
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            ColorMask RGB
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float4 _RainWeather; // strength, fall speed, crosswind, seconds
            struct Drop {
                float3 seed : POSITION;
                float2 corner : TEXCOORD0;
                float2 variation : TEXCOORD1;
            };
            struct Streak {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                float opacity : TEXCOORD1;
            };
            Streak vert(Drop i)
            {
                Streak o;
                float3 velocity = float3(_RainWeather.z, -_RainWeather.y, 0) * lerp(.77,1.23,i.variation.x);
                float3 p = (frac(i.seed + velocity * (_RainWeather.w / 44.0)) - .5) * 44.0;
                float d = length(p);
                float fade = smoothstep(2.2,5.0,d) * (1 - smoothstep(15,21,d));
                float3 side = cross(p,velocity);
                side *= rsqrt(max(dot(side,side),1e-6));
                float width = max(.006, d * .0011);
                float3 dropPos = p + side * i.corner.x * width - velocity * i.corner.y * lerp(.012,.026,i.variation.y);
                o.position = TransformObjectToHClip(dropPos);
                o.uv = i.corner;
                o.opacity = fade * lerp(.12,.39,i.variation.y) * _RainWeather.x;
                return o;
            }
            half4 frag(Streak i) : SV_Target
            {
                float edge = saturate(1 - abs(i.uv.x));
                float tail = (1-i.uv.y) * smoothstep(0,.09,i.uv.y);
                return half4(.53,.69,.85, saturate(i.opacity * edge * tail));
            }
            ENDHLSL
        }
    }
}

