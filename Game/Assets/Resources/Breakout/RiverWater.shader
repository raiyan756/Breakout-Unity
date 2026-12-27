Shader "Breakout/RiverWater"
{
    Properties { _Grain("Grain",2D)="white"{} _Loam("Forest",2D)="white"{}  _Live ("Live current",Float)=1 _Clock ("Clock",Float)=0 _Walker ("Foot ripple",Vector)=(0,0,0,0) }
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
                float _Live, _Clock;
                float4 _Walker,_WakeA,_WakeB,_AlertA,_AlertB;
            CBUFFER_END
            struct InData { float4 positionOS:POSITION; float2 uv:TEXCOORD0; };
            struct OutData { float4 positionCS:SV_POSITION; float2 uv:TEXCOORD0; float2 world:TEXCOORD1; };
            OutData vert(InData v){
                OutData o;
                float3 w=TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS=TransformWorldToHClip(w); o.uv=v.uv; o.world=w.xz; return o;
            }
            float wash(float2 p,float4 boat,float ripple){
                float2 v=(p-boat.xy)/max(1,boat.z);
                float tail=-v.y;
                float distanceFromWake=abs(abs(v.x+tail*boat.w)-.69-tail*.32+ripple*.07);
                return (1-smoothstep(.09,.34,distanceFromWake))*saturate(tail-.47)*saturate(1-tail*.16)*saturate(boat.z);
            }
            float danger(float2 p,float4 lane){
                float y=p.y-_Walker.y;
                float d=abs(p.x-lane.x);
                float border=1-smoothstep(.04,.15,abs(d-lane.y));
                float extent=1-smoothstep(3.1,4.2,abs(y-.56));
                float stripe=smoothstep(.53,.57,frac(y*.75+d*.56+_Clock));
                float inside=step(d,lane.y)*(.18+.19*stripe+.25*lane.z);
                return extent*max(border,inside)*lane.w;
            }
            half4 frag(OutData i):SV_Target{
                float2 p=i.world;float t=_Clock;

                float x=p.x-240;
                float flow=sin(p.x*.6+t*.41)+sin(p.y*.85+p.x*.43-t*.57);
                float waves=sin(p.y*2.6+p.x*.63-t*1.9+flow)+sin(p.y*4.7-x*1.18+t*1.3-flow);
                float chop=sin(p.y*9+x*1.16+1.2*waves-t*2.8);
                float edge=abs(x)+.24*waves;
                float bank=smoothstep(8.8,15.1,edge);
                half3 c=lerp(half3(.012,.165,.238),half3(.035,.58,.48),.19+.053*flow+.035*waves+.021*chop+.68*bank);
                float crest=smoothstep(1.48,2.43,waves+.55*chop);
                c+=half3(.22,.33,.29)*crest;
                c=lerp(c,half3(.66,.98,.85),smoothstep(14.05,14.46,edge));
                // Moving bands of reflected sky interrupted by the current.
                float sky=sin(p.x*.87+p.y*1.6+.51*chop+waves*.48+t*.58);
                c+=half3(.30,.38,.43)*smoothstep(.92,1,sky)*smoothstep(.42,1,chop);
                c*=1-.12*saturate((bank-.36)*2)*(.5+.5*sin(p.y*1.25+waves*.25));
                float2 q=p*float2(.065,.109);
                half tex=SAMPLE_TEXTURE2D(_Grain,sampler_Grain,q+float2(t*.045,t*.035)).r;
                half fine=SAMPLE_TEXTURE2D(_Grain,sampler_Grain,q.yx*1.64+float2(-t*.041,t*.013)).g;
                half rip=saturate((tex+fine)*2.01);
                half offset=abs(x);
                half bankShade=smoothstep(7,15,offset+sin(p.y*1.2+rip*2)*1.4+rip);
                half3 surface=lerp(half3(.015,.17,.23),half3(.035,.54,.48),saturate(.21+bankShade*.51+.33*rip));
                surface*=.72+.43*rip+.06*sin(p.x*.76+p.y*1.12+rip*6);
                surface+=half3(.32,.52,.61)*smoothstep(.69,1.33,rip)*(.53+.47*cos(p.y*3.6+5*tex-t*1.6));
                surface+=half3(.29,.46,.33)*smoothstep(.63,1.22,rip)*bankShade;
                float flicker=sin(p.y*7.3+waves*1.3+tex*16+t*1.3)+chop;
                surface+=half3(.48,.67,.73)*smoothstep(1.51,1.98,flicker)*saturate(.58+fine);
                surface*=lerp(1,.68,bankShade*step(.22,cos(p.x*7+waves*1.12+t*.5)));
                c=lerp(c,surface,.73);
                c=lerp(c,half3(.35,.73,.89),smoothstep(32,106,p.y-_WorldSpaceCameraPos.z)*.87);
                half sunFactor=GetMainLight(TransformWorldToShadowCoord(float3(i.world.x,0.03,i.world.y))).shadowAttenuation; c*=lerp(half3(.44,.56,.68),half3(1.07,1.04,.98),sunFactor);
                float2 local=p-_Walker.xy;
                float aft=-local.y;
                float across=abs(local.x+_Walker.w*min(aft,5.0)+waves*.07);
                float trail=saturate((aft-.35)*1.5)*saturate(1-aft*.105);
                float ridge=1-smoothstep(.04,.36+.06*max(0,aft),abs(across-.85-aft*.32)+.08*chop);
                float froth=(1-smoothstep(.38,1.25,across))*(.68+.22*chop+.08*waves);
                float wake=saturate((ridge+froth)*(.86+.26*chop+.22*waves)*trail*saturate(_Walker.z*1.65));
                float rivals=max(wash(p,_WakeA,chop),wash(p,_WakeB,chop));
                c=lerp(c,half3(.86,1,.93),max(wake,.76*rivals));
                float lane=max(danger(p,_AlertA),danger(p,_AlertB));
                return half4(lerp(c,half3(1,.38,.015),lane),1);
            }
            ENDHLSL
        }
    }
}
