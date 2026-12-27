using System.Collections.Generic;
using UnityEngine;

public enum EscapeSound { Shot, Punch, Hit, Reload, Pickup, Alarm, Engine, Whoosh, Explosion, Success, Growl }
public sealed class EscapeEffects : MonoBehaviour
{
    public EscapeMission game;
    public bool MusicOn=true,SoundOn=true,HapticsOn;
    private float nextPulse;
    public void Pulse()
    {
        if(!HapticsOn||!Application.isMobilePlatform||Time.unscaledTime<nextPulse)return;
        nextPulse=Time.unscaledTime+.65f;
#if UNITY_ANDROID
        Handheld.Vibrate();
#endif
    }
    public void SetPreferences(bool musicEnabled,bool effectsEnabled,bool hapticEnabled)
    {
        MusicOn=musicEnabled;SoundOn=effectsEnabled;HapticsOn=hapticEnabled;
        if(source!=null)source.mute=!SoundOn;
        if(engine!=null)engine.mute=!SoundOn;
    }
    private AudioSource source,music,engine;
    private Dictionary<EscapeSound,AudioClip> clips=new Dictionary<EscapeSound,AudioClip>();
    private float shake;
    private float voiceAt=-10;
    private Material playerShotMaterial;
    public void Voice(string cue){if(source==null||Time.unscaledTime-voiceAt<5)return;var clip=Resources.Load<AudioClip>("Breakout/Voice/"+cue);if(clip!=null){voiceAt=Time.unscaledTime;source.PlayOneShot(clip,.65f);}}
    public Vector3 ShakeOffset=>game!=null&&game.campaign!=null?Vector3.zero:Random.insideUnitSphere*shake;
    private void Start()
    {
        source=gameObject.AddComponent<AudioSource>();source.spatialBlend=0;source.mute=!SoundOn;
        foreach(EscapeSound sound in System.Enum.GetValues(typeof(EscapeSound)))clips[sound]=Synth(sound);
        music=gameObject.AddComponent<AudioSource>();music.clip=Rhythm();music.loop=true;music.volume=.16f;music.Play();
        engine=gameObject.AddComponent<AudioSource>();engine.clip=clips[EscapeSound.Engine];engine.loop=true;engine.volume=0;engine.mute=!SoundOn;engine.Play();
    }
    private void Update(){AgeTraces();shake=Mathf.MoveTowards(shake,0,Time.unscaledDeltaTime*1.5f);if(music!=null){music.mute=!MusicOn||(game.bridge!=null&&!game.bridge.InAction);music.volume=game.Flying?.2f:.12f;engine.volume=game.Flying&&game.Active?.12f:0;}}
    public void Shake(float amount){shake=Mathf.Max(shake,amount);}
    public void Sound(EscapeSound sound,Vector3 at,float volume){if(source!=null)source.PlayOneShot(clips[sound],volume);}
    readonly Queue<EscapeParticle> particles=new Queue<EscapeParticle>();
    int particleCount;
    internal void Recycle(EscapeParticle particle){
        particle.gameObject.SetActive(false);
        particles.Enqueue(particle);
    }
    public void Burst(Vector3 position,Material material,int count,float radius)
    {
        if(game.Flying)count=Mathf.Min(count,8);
        for(int i=0;i<count;i++)
        {
            EscapeParticle particle;
            if(particles.Count!=0)particle=particles.Dequeue();
            else{
                if(particleCount>=100)break;
                var t=EscapeArt.Part(transform,"Impact spark",Vector3.zero,Vector3.one,material);
                particle=t.gameObject.AddComponent<EscapeParticle>();
                particle.game=game;particle.owner=this;particle.surface=t.GetComponent<Renderer>();
                particleCount++;
            }
            particle.surface.sharedMaterial=material;
            particle.transform.position=position;
            particle.transform.localScale=Vector3.one*Random.Range(.07f,.25f);
            particle.gameObject.SetActive(true);
            particle.velocity=Random.onUnitSphere*Random.Range(radius,radius*3)+Vector3.up*radius;particle.life=Random.Range(.2f,.65f);
        }
    }
    public void Trace(Vector3 a,Vector3 b,Material mat,float duration)
    {
        var go=new GameObject("Muzzle tracer");var line=go.AddComponent<LineRenderer>();line.sharedMaterial=mat;line.startWidth=.06f;line.endWidth=.025f;line.positionCount=2;line.SetPositions(new[]{a,b});Destroy(go,duration);
    }
    // Bounded, reusable visual trails. Gameplay never waits for a visual slot.
    readonly LineRenderer[] traces=new LineRenderer[16];
    readonly float[] expiry=new float[16];
    int cursor;
    Material incoming;
    public void PlayerShot(Vector3 from,Vector3 to)=>ShowTrace(from,to,false);
    public void EnemyShot(Vector3 from,Vector3 to)=>ShowTrace(from,to,true);
    Material TraceMaterial(Color color,Color glow){
        var m=new Material(EscapeArt.Gold){color=color};
        m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",glow);return m;
    }
    void ShowTrace(Vector3 from,Vector3 to,bool enemy){
        if(playerShotMaterial==null)playerShotMaterial=TraceMaterial(new Color(1,.84f,.36f),new Color(1.32f,.78f,.2f));
        if(incoming==null)incoming=TraceMaterial(new Color(1,.31f,.12f),new Color(1.24f,.18f,.03f));
        int i=(enemy?8:0)+((enemy?enemyCursor++:cursor++)&7);
        var line=traces[i];
        if(line==null){
            line=traces[i]=new GameObject(enemy?"Incoming trail":"Player bullet trail").AddComponent<LineRenderer>();
            line.transform.SetParent(transform,false);
            line.sharedMaterial=enemy?incoming:playerShotMaterial;
            line.positionCount=2;line.numCapVertices=2;
            line.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;line.receiveShadows=false;
        }
        line.widthMultiplier=1;line.startWidth=enemy?.068f:.095f;line.endWidth=.034f;
        line.SetPosition(0,from);line.SetPosition(1,to);
        expiry[i]=Time.time+.13f;line.gameObject.SetActive(true);
    }
    int enemyCursor;
    public void ClearTraces(){
        for(int i=0;i<traces.Length;i++)if(traces[i]!=null)traces[i].gameObject.SetActive(false);
    }
    void AgeTraces(){
        for(int i=0;i<traces.Length;i++){
            var line=traces[i];if(line==null||!line.gameObject.activeSelf)continue;
            float left=expiry[i]-Time.time;
            if(left<=0)line.gameObject.SetActive(false);
            else if(left<.03f)line.widthMultiplier=Mathf.Clamp01(left/.03f);
        }
    }
    private void OnDestroy(){
        if(playerShotMaterial!=null)Destroy(playerShotMaterial);
        if(incoming!=null)Destroy(incoming);
    }
    private static AudioClip Synth(EscapeSound sound)
    {
        int rate=22050;float duration=sound==EscapeSound.Growl?.77f:sound==EscapeSound.Engine?1:sound==EscapeSound.Alarm?.65f:sound==EscapeSound.Explosion?.8f:.22f;
        var data=new float[(int)(rate*duration)];var rng=new System.Random(17+(int)sound);
        for(int i=0;i<data.Length;i++)
        {
            float t=i/(float)rate;float env=Mathf.Pow(1-i/(float)data.Length,2);float noise=(float)rng.NextDouble()*2-1;float tone=Mathf.Sin(t*Mathf.PI*2*(sound==EscapeSound.Pickup?880:sound==EscapeSound.Success?660:110));
            float sample=(noise*.6f+tone*.4f)*env;
            if(sound==EscapeSound.Growl){
                float rumble=t*6.283185f*(128-43*t)+1.3f*Mathf.Sin(t*94);
                sample=(.35f*Mathf.Sin(rumble)+.24f*Mathf.Sin(rumble*1.93f)+.15f*noise)*Mathf.Sin(Mathf.PI*t/duration);
            }
            if(sound==EscapeSound.Alarm)sample=Mathf.Sin(t*2*Mathf.PI*(650+Mathf.Sin(t*18)*180))*.35f*Mathf.Sin(Mathf.PI*t/duration);
            if(sound==EscapeSound.Engine)sample=(Mathf.Sin(t*2*Mathf.PI*70)+Mathf.Sin(t*2*Mathf.PI*140))*.16f;
            if(sound==EscapeSound.Pickup||sound==EscapeSound.Success)sample=tone*env*.5f;
            data[i]=sample*.65f;
        }
        var clip=AudioClip.Create("Original "+sound,data.Length,1,rate,false);clip.SetData(data,0);return clip;
    }
    private static AudioClip Rhythm()
    {
        const int rate=22050;const float duration=16;var samples=new float[(int)(rate*duration)];int[] notes={0,3,5,7,10,7,5,3};
        for(int i=0;i<samples.Length;i++)
        {
            float t=i/(float)rate;float beat=t%.5f;float kick=Mathf.Sin(2*Mathf.PI*(55*beat+35*(1-Mathf.Exp(-beat*20))/20))*Mathf.Exp(-beat*16);
            float step=t%1;float freq=220*Mathf.Pow(2,notes[(int)t%8]/12f);float melody=Mathf.Sin(2*Mathf.PI*freq*t)*Mathf.Sin(Mathf.PI*step)*.18f;
            float pluck=Mathf.Sin(2*Mathf.PI*110*t)*Mathf.Exp(-beat*12)*.18f;samples[i]=kick*.22f+melody+pluck;
        }
        var clip=AudioClip.Create("Original escape rhythm",samples.Length,1,rate,false);clip.SetData(samples,0);return clip;
    }
}
public sealed class EscapeParticle : MonoBehaviour
{
    public EscapeMission game;public EscapeEffects owner;public Renderer surface;public Vector3 velocity;public float life;
    private void Update(){if(game==null||!game.Active)return;life-=Time.deltaTime;if(life<=0){owner.Recycle(this);return;}velocity+=Vector3.down*Time.deltaTime*5;transform.position+=velocity*Time.deltaTime;transform.localScale*=1-Time.deltaTime*1.5f;}
}
