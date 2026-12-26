Shader "Observatory/Ambient Glimmer"
{
    Properties
    {
        [HideInInspector] _StarSettings ("Brightness, halo, fade in and out", Vector) = (1.55,.15,.68,.82)
        [HideInInspector] _Twinkle ("Twinkle", Float) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Blend One One
            ColorMask RGB
            Cull Off
            ZWrite Off
            ZTest LEqual
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _StarSettings;
                float _Twinkle;
            CBUFFER_END
            struct Input
            {
                float4 position : POSITION;
                half4 tint : COLOR;
                float4 uvAge : TEXCOORD0; // UV, age fraction, inverse lifetime
            };
            struct Varyings
            {
                float4 clip : SV_POSITION;
                float2 spriteUV : TEXCOORD0;
                half3 light : TEXCOORD1;
            };
            Varyings vert(Input i)
            {
                Varyings o;
                o.clip = TransformObjectToHClip(i.position.xyz);
                o.spriteUV = i.uvAge.xy * 2 - 1;
                float life = rcp(max(i.uvAge.w, .0001));
                float age = i.uvAge.z * life;
                float fade = smoothstep(0, max(.001,_StarSettings.z), age)
                           * smoothstep(0, max(.001,_StarSettings.w), life - age);
                float pulse = 1 + .105 * _Twinkle * sin(age * 5 + i.tint.a * 31);
                float nearFade = smoothstep(.65, 1.6, o.clip.w);
                o.light = i.tint.rgb * i.tint.a * (_StarSettings.x * fade * pulse * nearFade);
                return o;
            }
            half4 frag(Varyings i) : SV_Target
            {
                float2 q = abs(i.spriteUV);
                float r2 = dot(q,q);
                float core = exp2(-48 * r2);
                float rays = .24 * exp2(-62 * min(q.x,q.y) - 6 * max(q.x,q.y));
                float halo = _StarSettings.y * exp2(-6 * r2);
                return half4(i.light * (core + rays + halo) * saturate(1-r2), 0);
            }
            ENDHLSL
        }
    }
}

