using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class HeistAudio : MonoBehaviour
{
    [Header("Sound effects")]
    [SerializeField] private AudioClip treasurePickup;
    [SerializeField] private AudioClip highAlert;
    [SerializeField] private AudioClip caught;
    [SerializeField] private AudioClip victory;
    [SerializeField, Range(0f, 1f)] private float effectsVolume = 0.65f;
    [SerializeField, Range(0f, 1f)] private float alertVolume = 0.28f;

    private AudioSource sfxSource;
    private AudioSource alertSource;
    private PlayerTreasureInventory inventory;
    private int previousTreasureCount;
    private bool resultSoundPlayed;
    private bool alertPaused;
    private bool fadingAlert;
    private float alertFadeProgress;
    private const float AlertFadeDuration = 0.22f;

    private void Awake()
    {
        sfxSource = GetComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.spatialBlend = 0f;
        sfxSource.loop = false;

        alertSource = gameObject.AddComponent<AudioSource>();
        alertSource.playOnAwake = false;
        alertSource.spatialBlend = 0f;
        alertSource.loop = true;
        alertSource.clip = highAlert;
        alertSource.volume = alertVolume;
    }

    private void Start()
    {
        inventory = FindAnyObjectByType<PlayerTreasureInventory>();
        if (inventory != null)
            previousTreasureCount = inventory.TreasureCount;
    }

    private void Update()
    {
        HeistSessionManager session = HeistSessionManager.Instance;
        if (session != null && session.Outcome != HeistSessionManager.HeistOutcome.Playing)
        {
            if (!resultSoundPlayed)
            {
                FadeOutAlert();
                if (session.Outcome == HeistSessionManager.HeistOutcome.Caught)
                    PlayEffect(caught);
                else if (session.Outcome == HeistSessionManager.HeistOutcome.Escaped)
                    PlayEffect(victory);
                resultSoundPlayed = true;
            }
            UpdateAlertFade();
            return;
        }

        if (inventory == null)
            inventory = FindAnyObjectByType<PlayerTreasureInventory>();

        if (inventory != null)
        {
            int currentCount = inventory.TreasureCount;
            if (currentCount > previousTreasureCount)
            {
                PlayEffect(treasurePickup);
                if (previousTreasureCount < 3 && currentCount >= 3)
                    StartAlert();
            }
            previousTreasureCount = currentCount;
        }

        // The alarm is paused with the game and resumes from the same point
        if (alertSource != null && alertSource.clip != null && !fadingAlert)
        {
            if (Time.timeScale == 0f && alertSource.isPlaying)
            {
                alertSource.Pause();
                alertPaused = true;
            }
            else if (Time.timeScale > 0f && alertPaused)
            {
                alertSource.UnPause();
                alertPaused = false;
            }
        }
    }

    private void StartAlert()
    {
        if (alertSource == null || alertSource.clip == null || alertSource.isPlaying)
            return;
        fadingAlert = false;
        alertPaused = false;
        alertSource.volume = alertVolume;
        alertSource.Play();
    }

    private void FadeOutAlert()
    {
        if (alertSource == null || !alertSource.isPlaying && !alertPaused)
            return;
        if (alertPaused)
        {
            alertSource.UnPause();
            alertPaused = false;
        }
        fadingAlert = true;
        alertFadeProgress = 0f;
    }

    private void UpdateAlertFade()
    {
        if (!fadingAlert || alertSource == null)
            return;
        alertFadeProgress += Time.unscaledDeltaTime / AlertFadeDuration;
        alertSource.volume = Mathf.Lerp(alertVolume, 0f, Mathf.Clamp01(alertFadeProgress));
        if (alertFadeProgress >= 1f)
        {
            alertSource.Stop();
            fadingAlert = false;
        }
    }

    private void PlayEffect(AudioClip clip)
    {
        if (clip != null)
            sfxSource.PlayOneShot(clip, effectsVolume);
    }

    private void OnDestroy()
    {
        if (alertSource != null)
            alertSource.Stop();
    }
}
