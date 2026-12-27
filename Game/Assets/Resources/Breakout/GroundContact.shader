Shader "Breakout/GroundContact" {
SubShader {
    Tags { "Queue"="Transparent-10" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
    Pass {
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off Cull Off
        HLSLPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #pragma multi_compile_instancing
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        struct A { float3 p:POSITION; float2 uv:TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
        struct V { float4 p:SV_POSITION; half2 uv:TEXCOORD0; };
        V vert(A i){ UNITY_SETUP_INSTANCE_ID(i); V o;o.p=TransformObjectToHClip(i.p);o.uv=i.uv*2-1;return o;}
        half4 frag(V i):SV_TARGET {half d=saturate(1-dot(i.uv,i.uv));return half4(.022,.032,.062,d*d*.48);}
        ENDHLSL
    }
}
}
