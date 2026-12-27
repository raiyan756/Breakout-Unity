Shader "Breakout/DistrictSurface" {
Properties { _Color("Base",Color)=(.5,.5,.5,1) _District("District",Float)=0 }
SubShader{
 Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Geometry" "RenderType"="Opaque"}
 Pass{
  Tags {"LightMode"="UniversalForward"}
  HLSLPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
  #pragma multi_compile_fragment _ _SHADOWS_SOFT
  #pragma multi_compile_fog
  #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
  #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
  CBUFFER_START(UnityPerMaterial)
   half4 _Color;
   float _District;
  CBUFFER_END
  struct V {float4 pos:SV_POSITION;float3 p:TEXCOORD0;half haze:TEXCOORD1;};
  V vert(float4 pos:POSITION){
    V o; o.p=TransformObjectToWorld(pos.xyz);
    o.pos=TransformWorldToHClip(o.p);o.haze=ComputeFogFactor(o.pos.z);return o;
  }
  float hash(float2 p){
    float3 v=frac(float3(p.xyx)*.1031);
    v+=dot(v,v.yzx+33.33);
    return frac((v.x+v.y)*v.z);
  }
  float pattern(float2 p){
    float2 a=floor(p),f=frac(p);f=f*f*(3-2*f);
    return lerp(lerp(hash(a),hash(a+float2(1,0)),f.x),lerp(hash(a+float2(0,1)),hash(a+1),f.x),f.y);
  }
  half4 frag(V i):SV_TARGET {
    float2 p=i.p.xz;
    float2 q=p*float2(.27,.205);
    float dust=pattern(p*.68);
    float fleck=pattern(p*8);
    float wear=pattern(p*.18);
    half3 c=_Color.rgb*(.80+.22*wear+.17*dust+.135*(fleck-.5));
    if(_District==8||_District==2||_District==10){
        if(_District==8)q=p*.5;
        if(_District==2)q=p*.2;
        float2 d=abs(frac(q+.5)-.5);
        float edge=min(d.x,d.y);
        c*=.73+.23*smoothstep(0,.013,edge)+.10*hash(floor(q));
        c+=.052*smoothstep(.018,.01,abs(edge-.017));
        if(_District==8){
            c+=half3(.012,.14,.17)*(1-smoothstep(.008,.019,abs(d.x-.081)))*step(.36,d.y);
            c+=.08*smoothstep(.48,.96,sin(p.y*1.57)*.5+.5);
        }
    }
    if(_District==7||_District==9||_District==10||_District==2){
        float x=abs(abs(p.x-(_District==7||_District==9?240:0))-4.65);
        float tire=1-smoothstep(.10,.26,abs(x-.88));
        c*=1-tire*(.09+.26*dust)*smoothstep(.23,.63,wear);
        if(_District==9){
            float wet=smoothstep(.43,.52,dust*.33+wear*.67);
            c=lerp(c,c*.45+half3(.02,.09,.15)*(.4+.6*sin(p.y*1.5+fleck*.63)),wet);
            c+=half3(.18,.075,.08)*wet*smoothstep(.68,1,sin(p.x*2+fleck*.44));
        }
        if(_District==7){
            float sand=smoothstep(7,12,abs(p.x-240)+2.8*dust-1);
            c=lerp(c,half3(.82,.47,.158)*(.8+.2*fleck),sand);
        }
    }
    Light sun=GetMainLight(TransformWorldToShadowCoord(i.p));
    c*=lerp(half3(.47,.56,.66),half3(1.04,1.01,.97),sun.shadowAttenuation);
    return half4(MixFog(c,i.haze),1);
  }
  ENDHLSL
 }
}
}
