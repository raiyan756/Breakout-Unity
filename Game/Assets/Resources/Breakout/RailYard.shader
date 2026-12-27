Shader "Breakout/RailYard"
{
    Properties { _Break ("End",Float)=1000 _Zone ("Zone",Float)=0 _Travel ("Track distance",Float)=0 }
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
                float _Zone,_Travel,_Break;
            CBUFFER_END
            struct InData { float4 positionOS:POSITION; float2 uv:TEXCOORD0; };
            struct OutData { float4 positionCS:SV_POSITION; float2 uv:TEXCOORD0; float2 world:TEXCOORD1; };
            OutData vert(InData v){
                OutData o;
                float3 w=TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS=TransformWorldToHClip(w); o.uv=v.uv; o.world=w.xz; return o;
            }
            half4 frag(OutData i):SV_Target {
                float x=i.world.x-240,z=i.world.y+_Travel;
                float bed=min(abs(x),abs(x-10));
                float stripe=abs(frac(z*.61)-.5);
                float row=abs(frac(z*.052)-.5);
                float river=sin(2.9*x+.77*z)+sin(.7*x-1.88*z)+sin(z*4.5+x*.67);
                half3 c=lerp(half3(.012,.041,.112),half3(.034,.138,.233),.45+.17*river);
                if(_Zone>0&&_Zone<3)c=half3(.029,.052,.102)+.012*step(.5,frac(.8*z+.32*x));
                if(_Zone>2.5 && i.world.y>_Break && abs(x)<6)return half4(c,1);
                if(bed<3.17){
                    c=half3(.035,.052,.097);
                    if(bed<2.35&&stripe<.126)c=half3(.116,.121,.168);
                    if(abs(bed-1.61)<.094)c=half3(.49,.65,.72);
                }
                float foot=abs(x)-5.15;
                float glow=saturate(1-.18*foot*foot-42*row*row);
                c+=half3(.45,.234,.081)*glow*glow;
                if(abs(abs(x)-5.27)<.081)c=half3(.45,.69,.75);
                if(abs(abs(x)-5.7)<.11&&frac(z*.32)>.46)c=half3(.99,.52,.11);
                return half4(c,1);
            }
            ENDHLSL
        }
    }
}
