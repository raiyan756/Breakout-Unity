using UnityEngine;
using UnityEngine.Rendering;

// Mission-specific weather and lighting; restores the original city when changing missions.
public sealed class DhakaPowerAtmosphere : MonoBehaviour
{
    private DhakaMissionTwo mission;
    private Light sun,fill;
    private Color daySun,dayAmbient,dayFog,dayBackground;
    private float dayIntensity,dayFogStart,dayFogEnd;
    private bool dayFogEnabled,applied;
    private AmbientMode dayAmbientMode;
    private FogMode dayFogMode;
    private Mesh rain;
    private Transform rainRoot;
    private Vector3[] vertices;
    private AudioSource weather;
    private AudioClip rainSound;
    private Material rainMaterial;
    public Material LiveWaterMaterial {get;private set;}
    public void Initialize(DhakaMissionTwo owner)
    {
        mission=owner;
        foreach(var light in FindObjectsByType<Light>(FindObjectsSortMode.None))if(light.type==LightType.Directional){sun=light;break;}
        if(sun!=null){daySun=sun.color;dayIntensity=sun.intensity;}
        dayAmbient=RenderSettings.ambientLight;dayAmbientMode=RenderSettings.ambientMode;dayFog=RenderSettings.fogColor;dayFogEnabled=RenderSettings.fog;dayFogMode=RenderSettings.fogMode;dayFogStart=RenderSettings.fogStartDistance;dayFogEnd=RenderSettings.fogEndDistance;dayBackground=mission.Game.view.backgroundColor;
        LiveWaterMaterial=new Material(EscapeArt.Glass);LiveWaterMaterial.color=new Color(.06f,.2f,.25f);LiveWaterMaterial.EnableKeyword("_EMISSION");LiveWaterMaterial.SetColor("_EmissionColor",new Color(.025f,.10f,.13f));
        rainMaterial=new Material(EscapeArt.Light);rainMaterial.color=new Color(.28f,.47f,.58f);rainMaterial.SetColor("_EmissionColor",new Color(.12f,.22f,.3f));
        rainRoot=EscapeArt.Pivot(transform,"Rain around player",Vector3.zero);var filter=rainRoot.gameObject.AddComponent<MeshFilter>();var renderer=rainRoot.gameObject.AddComponent<MeshRenderer>();renderer.sharedMaterial=rainMaterial;renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
        const int drops=72;vertices=new Vector3[drops*4];int[] indices=new int[drops*6];
        for(int i=0;i<drops;i++){int v=i*4,t=i*6;indices[t]=v;indices[t+1]=v+1;indices[t+2]=v+2;indices[t+3]=v+2;indices[t+4]=v+1;indices[t+5]=v+3;}
        rain=new Mesh{name="Pooled rainfall mesh"};rain.MarkDynamic();rain.vertices=vertices;rain.triangles=indices;rain.bounds=new Bounds(Vector3.up*6,new Vector3(30,30,30));filter.sharedMesh=rain;
        fill=EscapeArt.Pivot(transform,"Local moonlight fill",Vector3.zero).gameObject.AddComponent<Light>();fill.type=LightType.Point;fill.color=new Color(.45f,.65f,1);fill.intensity=1.1f;fill.range=15;fill.shadows=LightShadows.None;
        var rng=new System.Random(2602);float[] samples=new float[32000];float filtered=0;
        for(int i=0;i<samples.Length;i++){filtered=Mathf.Lerp(filtered,(float)rng.NextDouble()*2-1,.22f);samples[i]=filtered*.15f;}
        rainSound=AudioClip.Create("Original rain ambience",samples.Length,1,16000,false);rainSound.SetData(samples,0);weather=gameObject.AddComponent<AudioSource>();weather.clip=rainSound;weather.loop=true;weather.volume=.24f;weather.Play();
    }
    public void Apply(bool night)
    {
        applied=night;
        if(sun!=null){sun.color=night?new Color(.48f,.66f,1):daySun;sun.intensity=night?.85f:dayIntensity;}
        RenderSettings.ambientMode=night?AmbientMode.Flat:dayAmbientMode;RenderSettings.ambientLight=night?new Color(.27f,.34f,.45f):dayAmbient;
        RenderSettings.fog=night||dayFogEnabled;RenderSettings.fogMode=night?FogMode.Linear:dayFogMode;RenderSettings.fogColor=night?new Color(.055f,.095f,.15f):dayFog;
        RenderSettings.fogStartDistance=night?28:dayFogStart;RenderSettings.fogEndDistance=night?110:dayFogEnd;
        if(mission!=null&&mission.Game!=null&&mission.Game.view!=null)mission.Game.view.backgroundColor=night?new Color(.035f,.065f,.11f):dayBackground;
        if(night&&weather!=null&&!weather.isPlaying)weather.Play();
    }
    private void Update()
    {
        if(!applied)return;weather.mute=!mission.Game.fx.MusicOn||!mission.Game.Active;
        if(!mission.Game.Active)return;
        rainRoot.position=mission.Game.player.transform.position+Vector3.up*1.5f;fill.transform.position=mission.Game.player.transform.position+Vector3.up*5;
        float clock=mission.Game.Elapsed;
        for(int i=0;i<vertices.Length/4;i++)
        {
            var p=new Vector3(Mathf.Repeat(i*7.31f,26)-13,Mathf.Repeat(i*3.71f-clock*17,18)-3,Mathf.Repeat(i*9.17f,26)-13);
            var down=new Vector3(.16f,-.75f,.05f);int v=i*4;vertices[v]=p-Vector3.right*.018f;vertices[v+1]=p+Vector3.right*.018f;vertices[v+2]=p+down-Vector3.right*.018f;vertices[v+3]=p+down+Vector3.right*.018f;
        }
        rain.vertices=vertices;
    }
    private void OnDestroy()
    {
        if(applied&&mission!=null&&mission.Game!=null)Apply(false);
        if(rain!=null)Destroy(rain);if(rainMaterial!=null)Destroy(rainMaterial);if(LiveWaterMaterial!=null)Destroy(LiveWaterMaterial);if(rainSound!=null)Destroy(rainSound);
    }
}
