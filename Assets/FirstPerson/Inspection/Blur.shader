Shader "CBD/Inspection/Blur"
{
    Properties
    {
        _MainTex ("Source", 2D) = "white" {}
        _Direction ("Sampling direction", Vector) = (1,0,0,0)
    }
    SubShader
    {
        Pass
        {
            ZTest Always ZWrite Off Cull Off
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float4 _Direction;
            half4 frag(v2f_img i) : SV_Target
            {
                float2 d = abs(_MainTex_TexelSize.xy) * _Direction.xy;
                half4 c = tex2D(_MainTex,i.uv)*0.227027;
                c += (tex2D(_MainTex,i.uv+d*1.384615)+tex2D(_MainTex,i.uv-d*1.384615))*0.316216;
                return c+(tex2D(_MainTex,i.uv+d*3.230769)+tex2D(_MainTex,i.uv-d*3.230769))*0.070270;
            }
            ENDCG
        }
    }
}
