using UnityEngine;

public enum AudioType
{
    None,
    Soundtrack,
    SFX
}

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [SerializeField] private AudioSource soundtrackSource;
    [SerializeField] private AudioSource soundSource;

    private void Awake()
    {
        if (Instance == null || Instance == this)
        {
            Instance = this;
            return;
        }
        Destroy(this);
    }

    private void Start() {
        soundtrackSource.volume = SettingsLoader.Instance.settings.Volume;
        soundSource.volume = SettingsLoader.Instance.settings.Volume;
    }

    public void Play(AudioClip sound, AudioType type = AudioType.None)
    {
        if (type == AudioType.Soundtrack)
        {
            soundtrackSource.clip = sound;
            soundtrackSource.Play();
        }
        soundSource.clip = sound;
        soundSource.Play();
    }

    public void Stop(AudioType type = AudioType.None)
    {
        if (type == AudioType.Soundtrack)
        {
            soundtrackSource.Stop();
        }
        soundSource.Stop();
    }
}