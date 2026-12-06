using UnityEngine;

public static class Sounds
{
    public static float GeneralVolume { get; private set; } = 1f;
    public static float SoundEffectsVolume { get; private set; } = 1f;
    public static float MusicVolume { get; private set; } = 1f;

    public static void SetGeneralVolume(float volume)
    {
        GeneralVolume = Mathf.Clamp01(volume);
        UpdateVolumes();
    }

    public static void SetSoundEffectsVolume(float volume)
    {
        SoundEffectsVolume = Mathf.Clamp01(volume);
        UpdateVolumes();
    }

    public static void SetMusicVolume(float volume)
    {
        MusicVolume = Mathf.Clamp01(volume);
        UpdateVolumes();
    }

    private static void UpdateVolumes()
    {
        SFXManager.Volume = GeneralVolume * SoundEffectsVolume;
        SoundTrackManager.Volume = GeneralVolume * MusicVolume;
    }
}