using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class HeistBackgroundMusic : MonoBehaviour
{
    [Header("Music volumes")]
    [SerializeField, Range(0f, 1f)] private float gameplayVolume = 0.30f;
    [SerializeField, Range(0f, 1f)] private float quietVolume = 0.10f;
    [SerializeField, Min(0.05f)] private float fadeDuration = 0.70f;

    private AudioSource music;
    private SecurityLevelManager security;

    private void Awake()
    {
        music = GetComponent<AudioSource>();
        music.volume = gameplayVolume;
        music.loop = true;
        music.spatialBlend = 0f;
    }

    private void Start()
    {
        security = FindAnyObjectByType<SecurityLevelManager>();
    }

    private void Update()
    {
        HeistSessionManager session = HeistSessionManager.Instance;
        bool finished = session != null &&
                        session.Outcome != HeistSessionManager.HeistOutcome.Playing;
        bool paused = Time.timeScale <= 0.001f;
        bool highAlert = security != null && security.IsHighAlert;

        float targetVolume = finished ? 0f :
            (paused || highAlert ? quietVolume : gameplayVolume);

        float changePerSecond = gameplayVolume / fadeDuration;
        music.volume = Mathf.MoveTowards(
            music.volume, targetVolume, changePerSecond * Time.unscaledDeltaTime);

        if (finished && music.isPlaying && music.volume <= 0.001f)
        {
            music.volume = 0f;
            music.Stop();
        }
    }
}
