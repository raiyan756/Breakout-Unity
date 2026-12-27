Shader "Breakout/AlpineRock"
{
    Properties { _Snow ("Snow",Float)=0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Snow;
            CBUFFER_END
            struct InData { float4 positionOS:POSITION; float2 uv:TEXCOORD0; };
            struct OutData { float4 positionCS:SV_POSITION; float2 uv:TEXCOORD0; float2 world:TEXCOORD1; float height:TEXCOORD2; };
            OutData vert(InData v){
                OutData o;
                float3 w=TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS=TransformWorldToHClip(w); o.uv=v.uv; o.world=w.xz; o.height=w.y; return o;
            }
            float hash(float2 p) {
                float3 a=frac(p.xyx*float3(.1081,.1303,.1147));
                a+=dot(a,a.yzx+33.33);
                return frac((a.x+a.y)*a.z);
            }
            float noise(float2 p) {
                float2 f=frac(p),k=floor(p);
                f=f*f*(3-2*f);
                return lerp(lerp(hash(k),hash(k+float2(1,0)),f.x),
                            lerp(hash(k+float2(0,1)),hash(k+1),f.x),f.y);
            }
            half4 frag(OutData input):SV_Target {
                float2 p=input.world-float2(240,0);
                if(input.height<-.015){
                    float depth=saturate(-input.height*.28);
                    float strata=noise(float2(p.x*.76,input.height*1.9));
                    half3 cliff=lerp(half3(.115,.235,.32),half3(.015,.045,.095),depth);
                    return half4(cliff*(.65+.47*strata),1);
                }
                float grain=noise(p*5.4);
                float layers=noise(p*float2(.85,1.4));
                float wind=noise(p*float2(.42,.22));
                float track=abs(p.x+.72*sin(p.y*.65)+.35*layers);
                float rim=smoothstep(3.5,5.4,track);
                float frost=smoothstep(.66,.77,wind*.33+layers*.16+grain*.08+rim*.25+_Snow*.53);
                half3 stone=lerp(half3(.16,.202,.254),half3(.54,.436,.342),.27*grain+.73*layers);
                stone=lerp(stone,half3(.47,.342,.25),.44*(1-rim));
                half3 snow=lerp(half3(.41,.63,.79),half3(.92,.98,1),.21*layers+.79*wind);
                half3 col=lerp(stone,snow,frost)*(1-.24*smoothstep(4.92,5.6,abs(p.x)));
                return half4(col,1);
            }
            ENDHLSL
        }
    }
}
