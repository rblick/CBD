Shader "CBD/Inspection/Outline"
{
    Properties
    {
        _Tint ("Colour", Color) = (0.42,0.87,1,1)
        _Width ("Width", Float) = 2
        _Strength ("Intensity", Float) = 0.85
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+10" }
        Pass
        {
            Cull Front ZWrite Off ZTest LEqual Blend SrcAlpha One
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float4 _Tint;
            float _Width, _Strength;
            struct In {float4 position : POSITION; float3 normal : NORMAL;};
            struct Out {float4 position : SV_POSITION;};
            Out vert(In v)
            {
                Out o;
                o.position = TransformObjectToHClip(v.position.xyz);
                float2 n = TransformWorldToViewDir(TransformObjectToWorldNormal(v.normal)).xy;
                o.position.xy += n / max(length(n),0.001) * _Width * 2 / _ScaledScreenParams.xy * o.position.w;
                return o;
            }
            half4 frag(Out i) : SV_Target { return half4(_Tint.rgb * _Strength, _Tint.a * 0.65); }
            ENDHLSL
        }
    }
}
