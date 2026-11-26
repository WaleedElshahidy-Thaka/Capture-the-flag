using UnityEngine;
using UnityEngine.Audio;

// Music and sound-effects volume, 0..1, saved between sessions (PlayerPrefs) and applied on start.
//
// Best with an AudioMixer: route music sources to a "Music" group and everything else to an "SFX"
// group, expose each group's Volume as "MusicVolume" / "SFXVolume", and assign the mixer on PauseUI.
// Without a mixer, the SFX value drives AudioListener.volume, and the music (MusicPlayer, which ignores the
// listener volume) follows Music through the Changed event.
public static class GameAudioSettings
{
    public enum Channel { Music, SoundEffects }

    // Raised whenever a channel's volume is applied (start, slider). MusicPlayer listens.
    public static event System.Action<Channel> Changed;

    const string MusicKey = "Glowtag.MusicVolume";
    const string SfxKey = "Glowtag.SfxVolume";

    public static AudioMixer Mixer { get; private set; }
    public static string MusicParameter = "MusicVolume";
    public static string SfxParameter = "SFXVolume";

    public static float Music { get; private set; } = 0.8f;
    public static float SoundEffects { get; private set; } = 0.8f;

    static bool loaded;

    // Called once by PauseUI on start. Safe to call again.
    public static void Init(AudioMixer mixer)
    {
        Mixer = mixer;
        Load();
        Apply(Channel.Music);
        Apply(Channel.SoundEffects);
    }

    // Loads and applies the saved volumes once, at game start, whether or not the pause menu has set up yet
    // (MusicPlayer calls it). Safe to call again.
    public static void EnsureLoaded()
    {
        if (loaded) return;
        Load();
        Apply(Channel.Music);
        Apply(Channel.SoundEffects);
    }

    static void Load()
    {
        if (loaded) return;
        Music = PlayerPrefs.GetFloat(MusicKey, Music);
        SoundEffects = PlayerPrefs.GetFloat(SfxKey, SoundEffects);
        // 01 Skills' volume wins at each start; the in-game slider can still change it during play.
        if (GameLaunch.HasVolume) SoundEffects = GameLaunch.Volume;
        loaded = true;
    }

    public static float Get(Channel channel) => channel == Channel.Music ? Music : SoundEffects;

    public static void Set(Channel channel, float value)
    {
        value = Mathf.Clamp01(value);
        if (channel == Channel.Music) { Music = value; PlayerPrefs.SetFloat(MusicKey, value); }
        else { SoundEffects = value; PlayerPrefs.SetFloat(SfxKey, value); }
        Apply(channel);
    }

    public static void Save() => PlayerPrefs.Save();

    static void Apply(Channel channel)
    {
        float value = Get(channel);

        if (Mixer != null)
        {
            // Mixer volume is in decibels: 1 -> 0 dB, 0.5 -> -6 dB, 0 -> silent (-80 dB).
            float db = value <= 0.0001f ? -80f : Mathf.Log10(value) * 20f;
            Mixer.SetFloat(channel == Channel.Music ? MusicParameter : SfxParameter, db);
        }
        else if (channel == Channel.SoundEffects) AudioListener.volume = value;

        Changed?.Invoke(channel);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { Mixer = null; loaded = false; }
}
