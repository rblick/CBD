Shader "CBD/Analogue Video"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            ZWrite Off ZTest Always Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Fragment
            #pragma target 3.5
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            TEXTURE2D_X(_History);
            float4 _Tint, _DotColour;
            float _DotSize, _Mix, _Clock, _HistoryWeight;
            float _GrainOn;
            float4 _Grain0;
            float _InterferenceOn;
            float4 _Interference0, _Interference1;
            float _TrackingOn;
            float4 _Tracking0, _Tracking1;
            float _SoftnessOn;
            float4 _Softness0;
            float _ColourOn;
            float4 _Colour0, _Colour1;
            float _MisalignmentOn;
            float4 _Misalignment0;
            float _ScanlinesOn;
            float4 _Scanlines0;
            float _CurvatureOn;
            float4 _Curvature0;
            float _PhosphorOn;
            float4 _Phosphor0;
            float _HalationOn;
            float4 _Halation0;
            float _InstabilityOn;
            float4 _Instability0, _Instability1;
            float _VignetteOn;
            float4 _Vignette0;
            float _GhostingOn;
            float4 _Ghosting0;
            float _ResolutionOn;
            float4 _Resolution0;
            float hash(float2 p)
            {
                float3 v=frac(float3(p.xyx)*float3(.1031,.11369,.13787));
                v+=dot(v,v.yzx+19.19);
                return frac((v.x+v.y)*v.z);
            }
            float burst(float rate,float duration,float seed)
            {
                float epoch=floor(_Clock*rate);
                float phase=frac(_Clock*rate);
                float width=clamp(duration*rate,.001,1);
                return rate>0 ? step(.32,hash(float2(epoch,seed))) *
                    (1-smoothstep(width*.72,width,phase))*smoothstep(0,width*.12,phase) : 0;
            }
            float luminance(float3 c) {return dot(c,float3(.2126,.7152,.0722));}
            float3 source(float2 uv)
            {
                float3 c=SAMPLE_TEXTURE2D_X(_BlitTexture,sampler_LinearClamp,saturate(uv)).rgb;
                if (_DotSize>0 && all(abs(uv-.5)*_ScaledScreenParams.xy<_DotSize*.5))
                    c=lerp(c,_DotColour.rgb,_DotColour.a);
                return c;
            }
            float3 signal(float2 uv)
            {
                float3 result = source(uv);
                if (_ResolutionOn > 0.5)
                {
                    float2 n=max(1,min(_Resolution0.xy,_ScaledScreenParams.xy));
                    float2 cell=uv*n-.5, base=(floor(cell)+.5)/n, f=frac(cell);
                    f=lerp(step(.5,f),smoothstep(0,1,f),_Resolution0.z);
                    float3 a=lerp(source(base),source(base+float2(1/n.x,0)),f.x);
                    float3 b=lerp(source(base+float2(0,1/n.y)),source(base+1/n),f.x);
                    result = lerp(lerp(a,b,f.y),source(uv-float2(.8/n.x,0)),_Resolution0.w*.5);
                }
                return result;
            }
            half4 Fragment(Varyings i):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float2 uv=i.texcoord, screen=uv, size=_ScaledScreenParams.xy;
                float2 px=float2(size.y/size.x,1)/1080;
                float2 pos=uv*2-1;
                float mask=1;
                if (_CurvatureOn)
                {
                    uv=.5+.5*pos*(1+_Curvature0.xy*pos.yx*pos.yx);
                    float2 asp=float2(size.x/size.y,1);
                    float r=_Curvature0.z;
                    float2 q=abs(uv-.5)*asp-(.5*asp-r);
                    float edge=length(max(q,0))+min(max(q.x,q.y),0)-r;
                    mask=1-smoothstep(-1/size.y,0,edge);
                }
                float noiseBand=0, interference=0;
                if (_InterferenceOn)
                {
                    interference=_Interference1.x>0 ? 1 : burst(_Interference0.y,_Interference0.z,7);
                    noiseBand=pow(saturate(.5+.5*cos(6.283*(uv.y*2.6+_Clock*_Interference0.w))),8);
                }
                if (_TrackingOn)
                {
                    float epoch=floor(_Clock*_Tracking0.x);
                    float centre=hash(float2(epoch,32));
                    float band=1-smoothstep(0,_Tracking0.z,abs(uv.y-centre));
                    float bottom=uv.y;
                    #if UNITY_UV_STARTS_AT_TOP
                    bottom=1-uv.y;
                    #endif
                    float tracking=pow(saturate(1-bottom*7),2)*sin(uv.y*320+_Clock*15)*_Tracking1.x;
                    uv.x+=burst(_Tracking0.x,_Tracking0.w,39)*_Tracking0.y*px.x*
                        (band*(2*hash(float2(epoch,60))-1)+tracking);
                }
                if (_InstabilityOn)
                {
                    uv.x+=px.x*_Instability0.x*sin(uv.y*18+_Clock*_Instability0.y*6.283);
                    uv.y+=px.y*_Instability0.z*burst(_Instability0.w,.28,42);
                }
                float3 c=signal(uv);
                if (_SoftnessOn)
                {
                    float2 x=float2(_Softness0.x*px.x,0), y=float2(0,_Softness0.y*px.y);
                    float3 left=signal(uv-x);
                    c=(c*4+left+signal(uv+x)+signal(uv+y)+signal(uv-y))/8;
                    c+=_Softness0.z*((left-luminance(left))-(c-luminance(c)));
                }
                if (_MisalignmentOn)
                {
                    float a=radians(_Misalignment0.y);
                    float2 off=float2(cos(a),sin(a))*px*_Misalignment0.x*(1+interference*_Misalignment0.z);
                    c.r+=signal(uv+off).r-signal(uv).r;
                    c.b+=signal(uv-off).b-signal(uv).b;
                    float3 trail=signal(uv-float2(4*px.x,0));
                    c+=_Misalignment0.w*((trail-luminance(trail))-(c-luminance(c)));
                }
                if (_HalationOn)
                {
                    float3 glow=0;
                    [unroll] for(int j=0;j<8;j++)
                    {
                        float a=j*.785398;
                        float3 h=source(uv+float2(cos(a),sin(a))*px*_Halation0.y);
                        glow+=h*saturate((luminance(h)-_Halation0.z)*3);
                    }
                    c+=glow*(_Halation0.x/8)*(1-saturate(c));
                }
                if (_ColourOn)
                {
                    c=lerp(luminance(c),c,_Colour0.x);
                    c=(c-.18)*_Colour0.y+.18;
                    c=pow(max(0,c*_Colour0.z-_Colour1.z),1/max(.2,_Colour0.w));
                    c=(c*(1-_Colour1.y)+_Colour1.y)*_Tint.rgb*float3(1+.18*_Colour1.x,1,1-.18*_Colour1.x);
                }
                if (_GrainOn)
                {
                    float2 cell=floor(screen/px/_Grain0.y)+floor(_Clock*_Grain0.z)*float2(11,53);
                    float3 n=float3(hash(cell),hash(cell+17),hash(cell+37));
                    c+=(lerp(n.xxx,n,_Grain0.w)-.5)*_Grain0.x;
                }
                if (_InterferenceOn)
                    c+=(hash(floor(screen*size)+floor(_Clock*36))-.5)*_Interference0.x*interference*(.2+noiseBand);
                if (_InstabilityOn) c*=1+_Instability1.x*sin(_Clock*_Instability1.y*6.283);
                if (_ScanlinesOn)
                {
                    float period=max(2,_Scanlines0.y*size.y/1080);
                    float phase=frac(screen.y*size.y/period+_Clock*_Scanlines0.w);
                    c*=1-_Scanlines0.x*(1-smoothstep(_Scanlines0.z-.12,_Scanlines0.z+.12,abs(phase-.5)*2));
                }
                if (_PhosphorOn)
                {
                    float stripe=frac(screen.x*size.x/(3*max(1,_Phosphor0.x*size.y/1080)));
                    float3 grille=.5+.5*cos(6.283*(stripe-float3(0,.3333,.6667)));
                    c*=lerp(1,.62+.38*grille,_Phosphor0.y);
                }
                if (_VignetteOn) c*=1-_Vignette0.x*smoothstep(_Vignette0.y,_Vignette0.y+_Vignette0.z,length(pos));
                if (_GhostingOn && _HistoryWeight>0)
                    c=lerp(c,SAMPLE_TEXTURE2D_X(_History,sampler_LinearClamp,screen).rgb,_Ghosting0.x*_HistoryWeight);
                return half4(lerp(source(screen),max(0,c)*mask,_Mix),1);
            }
            ENDHLSL
        }
        Pass
        {
            ZWrite Off ZTest Always Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Persist
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            TEXTURE2D_X(_History);
            float _HistoryWeight;
            half4 Persist(Varyings i):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                half4 now=SAMPLE_TEXTURE2D_X(_BlitTexture,sampler_LinearClamp,i.texcoord);
                if (_HistoryWeight<=0) return now;
                return lerp(now,SAMPLE_TEXTURE2D_X(_History,sampler_LinearClamp,i.texcoord),_HistoryWeight);
            }
            ENDHLSL
        }    }
}


