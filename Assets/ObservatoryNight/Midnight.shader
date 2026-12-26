Shader "Observatory/Midnight Sky"
{
    Properties
    {
        _Zenith ("Zenith", Color) = (.042,.068,.175,1)
        _Horizon ("Horizon", Color) = (.255,.21,.42,1)
        _Haze ("Stardust", Color) = (.135,.19,.31,1)
        _Stars ("Star brightness", Range(0,3)) = 1
        _Moon ("Moon tint", Color) = (.88,.92,1,1)
        _Radius ("Moon radius (degrees)", Range(.25,6)) = 2.1
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            float4 _Zenith, _Horizon, _Haze, _Moon;
            float _Stars, _Radius;
            struct Varyings { float4 clip : SV_POSITION; float3 ray : TEXCOORD0; };
            Varyings vert(float3 vertex : POSITION)
            {
                Varyings o;
                o.clip = TransformObjectToHClip(vertex);
                o.ray = vertex;
                return o;
            }

            // A 3D grid avoids seams and pinching at the poles.
            float3 hash(float3 p)
            {
                p = frac(p * float3(.1031,.1030,.0973));
                p += dot(p, p.yxz + 33.33);
                return frac((p.xxy + p.yxx) * p.zyx);
            }
            float3 stars(float3 ray, float scale, float pixel)
            {
                float3 p = ray * scale;
                float3 h = hash(floor(p));
                float3 delta = frac(p) - (.2 + .6*h);
                float size = .053 + .049*h.z;
                float blur = max(size, pixel*scale*.58);
                float core = saturate(1-dot(delta,delta)/(blur*blur));
                return lerp(float3(.52,.76,1),float3(1,.8,.64),h.x)
                    * core*core * size*size/(blur*blur) * (.25+1.8*h.y*h.y);
            }
            half4 frag(Varyings i) : SV_Target
            {
                float3 d = normalize(i.ray);
                float pixel = max(length(ddx(d)),length(ddy(d)));
                float altitude = saturate(d.y);
                float3 sky = lerp(_Zenith.rgb,_Horizon.rgb,exp(-4.2*abs(d.y)));
                float band = dot(d,normalize(float3(.55,.75,-.48))) + .045*sin(d.x*17+d.z*6);
                sky += _Haze.rgb * exp(-55*band*band) * (.65+.25*sin(16*d.z+7*d.y));
                sky += _Stars * smoothstep(-.04,.28,d.y) * (stars(d,32,pixel)+.42*stars(d,78,pixel));
                // Align the moon with the scene's directional light.
                float dist = length(d-normalize(_MainLightPosition.xyz+float3(0,.00001,0)));
                float r = radians(_Radius);
                float edge = max(.0001,pixel*.7);
                float disc = 1-smoothstep(r-edge,r+edge,dist);
                sky += _Moon.rgb*(.13*exp(-dist*dist/(7*r*r))+.025*exp(-dist*dist/(55*r*r)));
                return half4(lerp(sky,1.55*_Moon.rgb,disc),1);
            }
            ENDHLSL
        }
    }
}
