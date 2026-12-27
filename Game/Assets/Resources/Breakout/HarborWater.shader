Shader "Breakout/HarborWater"
{
    Properties { _Coastal("Coastal",Float)=0 _Grain("Grain",2D)="white"{} _Loam("Forest",2D)="white"{}  _Live ("Live current",Float)=1 _Clock ("Clock",Float)=0 _Walker ("Foot ripple",Vector)=(0,0,0,0) }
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
            float _Coastal;TEXTURE2D(_Grain);SAMPLER(sampler_Grain);
            TEXTURE2D(_Loam);SAMPLER(sampler_Loam);
            CBUFFER_START(UnityPerMaterial)
                float _Live, _Clock;
                float4 _Walker;
            CBUFFER_END
            struct InData { float4 positionOS:POSITION; float2 uv:TEXCOORD0; };
            struct OutData { float4 positionCS:SV_POSITION; float2 uv:TEXCOORD0; float2 world:TEXCOORD1; };
            OutData vert(InData v){
                OutData o;
                float3 w=TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS=TransformWorldToHClip(w); o.uv=v.uv; o.world=w.xz; return o;
            }
            half4 frag(OutData i):SV_Target{
                float2 p=i.world;float t=_Clock;
                float shore=min(min(i.uv.y,1-i.uv.y)*9,min(i.uv.x,1-i.uv.x)*27);
                float a=sin(p.x*1.8+p.y*3.6+t*1.7)+sin(p.y*5.2-p.x*.75-t*2.2);
                float b=sin(p.x*3.7+p.y*1.9+a*.7+t);
                half3 c=lerp(half3(.018,.19,.27),half3(.047,.54,.49),saturate(.48+.13*a+.09*b+.23*exp(-shore)));
                c+=half3(.21,.32,.3)*smoothstep(1.45,1.95,a+.35*b);
                c=lerp(c,half3(.56,.94,.86),1-smoothstep(.04,.21,shore+.065*a));
                float2 mirrored=p+float2(a,b)*.095;
                float sky=sin(mirrored.y*2.6+sin(mirrored.x*3.3+t*.73)*1.16-t*.6);
                c+=half3(.22,.33,.39)*smoothstep(.92,1.,sky)*smoothstep(.2,1.,b);
                c*=.84+.16*saturate(shore*1.8);
                if(_Coastal>.5){float2 q=p*float2(.065,.109);
                half tex=SAMPLE_TEXTURE2D(_Grain,sampler_Grain,q+float2(t*.045,t*.035)).r;
                half fine=SAMPLE_TEXTURE2D(_Grain,sampler_Grain,q.yx*1.64+float2(-t*.041,t*.013)).g;
                half rip=saturate(2.14*(tex+fine));
                half offset=abs(p.x-240);
                half bankShade=smoothstep(5,10,offset+sin(p.y*1.2+rip*2)*1.4+rip);
                half3 surface=lerp(half3(.015,.17,.23),half3(.035,.54,.48),saturate(.21+bankShade*.51+.33*rip));
                surface*=.72+.43*rip+.06*sin(p.x*.76+p.y*1.12+rip*6);
                surface+=half3(.32,.52,.61)*smoothstep(.69,1.33,rip)*(.53+.47*cos(p.y*3.6+5*tex-t*1.6));
                surface+=half3(.29,.46,.33)*smoothstep(.63,1.22,rip)*bankShade;
                surface+=half3(.39,.58,.63)*smoothstep(1.49,1.95,b+sin(p.y*8.5+tex*21+a*.7+t)); c=lerp(c,surface,.73);
                half sunFactor=GetMainLight(TransformWorldToShadowCoord(float3(i.world.x,0.03,i.world.y))).shadowAttenuation; c*=lerp(half3(.44,.56,.68),half3(1.07,1.04,.98),sunFactor);
                }float d=distance(p,_Walker.xy);
                c+=.35*_Walker.z*smoothstep(.72,1,sin(d*14-t*8))*saturate(1-d*.56);
                float wave=abs(frac((p.x+t*.8)*.38)-.5);
                float spark=1-smoothstep(.025,.075,abs(p.y-262.5-1.3*sin(p.x*.85+t*2)-wave*1.6-.08*b));
                c+=half3(1,.58,.12)*_Live*spark*smoothstep(-.1,.65,sin(4*t+p.x*.8));
                return half4(c,1);
            }
            ENDHLSL
        }
    }
}
