using UnityEngine;

public sealed class DhakaAtmosphere : MonoBehaviour
{
    public DhakaAdventure game;
    public Material rainMaterial;
    public AudioClip backgroundMusic;
    public bool MusicEnabled { get; private set; } = true;
    private AudioSource musicSource;
    private Light sun;
    private Transform[] drops;
    private AudioSource source;
    private AudioClip horn;
    private float nextHorn = 12;
    public void SetSuspended(bool value)
    {
        enabled=!value;
        if(musicSource!=null)musicSource.mute=value||!MusicEnabled;
        if(source!=null)source.mute=value;
        if(drops!=null)foreach(var drop in drops)drop.gameObject.SetActive(false);
    }

    private void Start()
    {
        sun = FindAnyObjectByType<Light>();
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip = backgroundMusic;
        musicSource.loop = true;
        musicSource.volume = 0.28f;
        musicSource.Play();
        source = gameObject.AddComponent<AudioSource>();
        source.volume = 0.06f;
        horn = AudioClip.Create("Street horn", 11025, 1, 22050, false);
        var samples = new float[11025];
        for (int i = 0; i < samples.Length; i++)
        {
            float time = i / 22050f;
            float envelope = Mathf.Sin(Mathf.PI * i / samples.Length);
            samples[i] = (Mathf.Sin(time * 2 * Mathf.PI * 220) + Mathf.Sin(time * 2 * Mathf.PI * 277)) * 0.25f * envelope;
        }
        horn.SetData(samples, 0);
        drops = new Transform[55];

        for (int i = 0; i < drops.Length; i++)
        {
            var drop = GameObject.CreatePrimitive(PrimitiveType.Cube);
            drop.name = "Rain streak";
            drop.transform.SetParent(transform);
            drop.transform.localScale = new Vector3(0.025f, 0.55f, 0.025f);
            Destroy(drop.GetComponent<Collider>());
            drop.GetComponent<Renderer>().sharedMaterial = rainMaterial;
            drops[i] = drop.transform;
        }
    }

    public void SetMusicEnabled(bool enabled)
    {
        MusicEnabled = enabled;
        musicSource.mute = !enabled;
    }

    private void Update()
    {
        bool raining = game.State.rainEndMinute > game.State.minutes && game.Started && !game.IsFinished;
        sun.intensity = raining ? 0.65f : 1.15f;
        for (int i = 0; i < drops.Length; i++)
        {
            drops[i].gameObject.SetActive(raining);
            if (!raining) continue;
            float y = 10 - Mathf.Repeat(Time.time * 9 + i * 1.7f, 10);
            drops[i].position = game.player.transform.position + new Vector3((i * 7 % 23) - 11, y, (i * 11 % 23) - 11);
        }
        if (game.CanMove && !game.player.IsPaused && Time.time > nextHorn)
        {
            source.PlayOneShot(horn);
            nextHorn = Time.time + 16;
        }
    }
}
