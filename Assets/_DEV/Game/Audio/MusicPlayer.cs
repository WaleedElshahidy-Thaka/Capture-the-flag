using UnityEngine;

// The background soundtrack: one track on repeat for the whole session (menu, lobby, match, pause, results),
// 2D, never restarted. Visual-free and local (no networking).
//
// Volume = baseVolume x the Music slider (GameAudioSettings.Music) x 01 Skills' master volume (GameLaunch.Volume,
// 1 when 01 Skills sent none). It ignores AudioListener.volume, which the Sound Effects slider drives, so each
// slider controls only its own sounds.
// Put it on a scene object with the AudioSource.
[RequireComponent(typeof(AudioSource))]
public class MusicPlayer : MonoBehaviour
{
    [SerializeField] AudioClip track;
    [Tooltip("Level at Music slider 100% and 01 Skills volume 100%.")]
    [SerializeField, Range(0f, 1f)] float baseVolume = 1f;

    AudioSource source;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        source.clip = track;
        source.loop = true;                 // on repeat
        source.playOnAwake = false;
        source.spatialBlend = 0f;           // 2D
        source.ignoreListenerVolume = true; // not affected by the Sound Effects slider
        source.ignoreListenerPause = true;  // keeps playing if anything pauses the listener

        GameAudioSettings.EnsureLoaded();
        ApplyVolume();
    }

    void OnEnable() => GameAudioSettings.Changed += OnVolumeChanged;
    void OnDisable() => GameAudioSettings.Changed -= OnVolumeChanged;

    void Start()
    {
        if (track != null && !source.isPlaying) source.Play();
    }

    void OnVolumeChanged(GameAudioSettings.Channel channel)
    {
        if (channel == GameAudioSettings.Channel.Music) ApplyVolume();
    }

    void ApplyVolume() => source.volume = baseVolume * GameAudioSettings.Music * GameLaunch.Volume;
}
