Shader "Breakout/Coast"
{
 Properties {
    _BaseMap("Albedo",2D)="white"{}
    _BaseColor("Tint",Color)=(1,1,1,1)
    _Tile("Meters",Vector)=(2,2,0,0)
    _Gain("Brightness",Float)=1
    _Foliage("Wind",Float)=0
    _Cutoff("Cut",Float)=0.1
    _Veil("Obstruction",Float)=0
 }
 SubShader {
    Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
    Pass {
      Tags {"LightMode"="UniversalForward"}
      Cull Off
      HLSLPROGRAM
      #pragma vertex vert
      #pragma fragment frag
      #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
      #pragma multi_compile_fragment _ _SHADOWS_SOFT
      #pragma multi_compile_fog
      #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
      #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
      CBUFFER_START(UnityPerMaterial)
        float4 _BaseColor, _Tile,_BaseMap_ST;
        float _Gain,_Foliage,_Cutoff,_Veil;
      CBUFFER_END
      TEXTURE2D(_BaseMap);SAMPLER(sampler_BaseMap);
      struct A {float3 p:POSITION; float3 n:NORMAL; half4 c:COLOR; float2 uv:TEXCOORD0;};
      struct B {float4 p:SV_POSITION; float3 w:TEXCOORD0; half3 n:TEXCOORD1; half4 c:COLOR; float2 uv:TEXCOORD2; half fog:TEXCOORD3;};
      B vert(A v){
        B o; o.w=TransformObjectToWorld(v.p);
        o.w.xz+=_Foliage*v.uv.y*v.uv.y*float2(.105,.06)*sin(1.6*_Time.y+o.w.x*.53+o.w.z*.38);
        o.p=TransformWorldToHClip(o.w);o.n=TransformObjectToWorldNormal(v.n);
        o.uv=v.uv;o.c=v.c;o.fog=ComputeFogFactor(o.p.z);return o;
      }
      float4 _IslandSight;
      half4 frag(B i):SV_Target{
        if(_Veil>0)clip(frac(52.982*frac(dot(floor(i.p.xy),float2(.06711056,.00583715))))-_Veil);
        // Cut a small view through foreground architecture without moving the lens or changing collision.
        if(_IslandSight.w>0 && i.w.y>_IslandSight.y-.87){
            float3 ray=_WorldSpaceCameraPos-_IslandSight.xyz;
            float along=dot(i.w-_IslandSight.xyz,ray)/max(.1,dot(ray,ray));
            if(along>.048 && along<1.01){
                float gap=distance(i.w,_IslandSight.xyz+ray*along);
                clip(gap-lerp(1.42,.63,saturate(along)));
            }
        }
        float3 a=abs(i.n);
        float2 uv=a.y>.57?i.w.xz:(a.x>a.z?i.w.zy:i.w.xy);
        half3 map=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,uv/_Tile.xy).rgb;
        half3 n=normalize(i.n);
        Light sun=GetMainLight(TransformWorldToShadowCoord(i.w));
        half k=dot(n,sun.direction);
        half diffuse=lerp(saturate(.2+.8*k),abs(k)*.56+.4,_Foliage);
        half3 tint=i.c.rgb;
        #if !defined(UNITY_COLORSPACE_GAMMA)
          tint=tint*(tint*(tint*.305306+.682171)+.012523);
        #endif
        half3 sky=half3(.36,.43,.53)+.13*n.y;
        half3 albedo=map*_BaseColor.rgb*tint*_Gain;
        half3 light=sky+sun.color*diffuse*sun.shadowAttenuation*1.09;
        half edge=pow(1-saturate(abs(dot(n,GetWorldSpaceNormalizeViewDir(i.w)))),3);
        half3 color=MixFog(albedo*light+half3(.045,.063,.072)*edge*(.4+_Foliage),i.fog);
        float depth=distance(i.w,_WorldSpaceCameraPos);
        return half4(lerp(color,unity_FogColor.rgb,.75*smoothstep(18,80,depth)),1);
      }
      ENDHLSL
    }
    UsePass "Universal Render Pipeline/Lit/ShadowCaster"
 }
}
