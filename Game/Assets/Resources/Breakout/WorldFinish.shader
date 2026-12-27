Shader "Breakout/WorldFinish"
{
    Properties { _Tint ("Palette",Color)=(1,1,1,1) }
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Tint;
            CBUFFER_END
            struct InData {float3 pos:POSITION; float3 normal:NORMAL; half4 color:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID};
            struct OutData {float4 pos:SV_POSITION; half3 color:COLOR; half haze:TEXCOORD0;};
            OutData vert(InData v){
                UNITY_SETUP_INSTANCE_ID(v);
                OutData o;
                float3 w=TransformObjectToWorld(v.pos);
                o.pos=TransformWorldToHClip(w);
                half3 n=TransformObjectToWorldNormal(v.normal);
                half light=saturate(dot(n,half3(.41,.78,-.47)));
                half rim=1-saturate(dot(n,GetWorldSpaceNormalizeViewDir(w)));
                half3 c=v.color.rgb;
                #if !defined(UNITY_COLORSPACE_GAMMA)
                    c=c*(c*(c*.305306+.682171)+.012523);
                #endif
                half3 sky=half3(.39,.48,.61)+half3(.88,.80,.67)*light;
                o.color=c*_Tint.rgb*sky*v.color.a+half3(.022,.036,.052)*rim*rim;
                o.haze=ComputeFogFactor(o.pos.z);
                return o;
            }
            half4 frag(OutData v):SV_TARGET{return half4(MixFog(v.color,v.haze),1);}
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
    }
}
