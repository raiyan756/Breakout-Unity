Shader "Breakout/JungleFloor"
{
    Properties { _Grain("Grain",2D)="white"{} _Loam("Forest",2D)="white"{}  _Region ("Region",Float)=0 }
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
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_Grain);SAMPLER(sampler_Grain);
            TEXTURE2D(_Loam);SAMPLER(sampler_Loam);
            CBUFFER_START(UnityPerMaterial)
                float _Region;
            CBUFFER_END
            struct InData { float4 positionOS:POSITION; float2 uv:TEXCOORD0; };
            struct OutData { float4 positionCS:SV_POSITION; float2 uv:TEXCOORD0; float2 world:TEXCOORD1; };
            OutData vert(InData v){
                OutData o;
                float3 w=TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS=TransformWorldToHClip(w); o.uv=v.uv; o.world=w.xz; return o;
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
            half4 frag(OutData i):SV_Target {
                float2 p=i.world-float2(240,0);
                float patches=noise(p*.58), stones=noise(p*3.4), spots=noise(p*1.3);
                float bend=_Region<.5?3.65*sin((p.y-6)*.187):_Region<1.5?-3.45*sin((p.y-9)*.132):_Region<2.5?0:2.3*sin(p.y*.19);
                float gap=abs(p.x-bend)+1.8*(patches-.5)+.62*stones;
                half3 grass=lerp(half3(.037,.198,.102),half3(.275,.473,.081),patches);
                half3 soil=lerp(half3(.36,.185,.081),half3(.67,.421,.177),.67*patches+.33*stones);
                float moss=smoothstep(2.4,3.47,gap+step(.65,stones)*.4);
                half3 c=lerp(soil,grass,moss);
                float sun=smoothstep(.37,.79,spots*.38+patches*.62);
                c*=.85+sun*.32+.075*stones;
                c+=step(.84,stones)*half3(.086,.066,.037);
                c*=lerp(1,.52,smoothstep(6,13,abs(p.x)+2*spots));
                if(abs(_Region-2)>.1){
                    // Use the same three ellipses as the slow zones. Disturb
                    // only the fringe so the dry margin remains readable.
                    float band=clamp(floor((p.y-8.5)/15),0,2);
                    float2 center=float2(band==1?2.4:-2.4,16+band*15);
                    float d=length((p-center)/float2(4.4,3.75));
                    float shore=d+.17*(patches-.5)+.08*(stones-.5);
                    float wet=1-smoothstep(.92,1.04,shore);
                    half3 mud=lerp(half3(.132,.059,.034),half3(.37,.186,.084),spots);
                    float glint=step(.56,noise(p*float2(.48,3.35)))*(1-smoothstep(.64,.94,shore));
                    mud+=half3(.101,.103,.088)*glint;
                    c=lerp(c,mud,wet);
                }
                half3 humus=SAMPLE_TEXTURE2D(_Loam,sampler_Loam,p*.208).rgb;
                half3 ground=SAMPLE_TEXTURE2D(_Grain,sampler_Grain,p*.185).rgb;
                half3 tex=lerp(ground*half3(1.58,1.13,.77),humus*half3(.78,1.3,.71),moss);
                c=lerp(c,c*(.25+tex*3.1)+tex*.38,.91);
                half sunFactor=GetMainLight(TransformWorldToShadowCoord(float3(i.world.x,0.03,i.world.y))).shadowAttenuation; c*=lerp(half3(.44,.56,.68),half3(1.07,1.04,.98),sunFactor);
                if(_Region>2.5)c*=half3(1.23,1.01,.78);
                return half4(c,1);
            }
            ENDHLSL
        }
    }
}
