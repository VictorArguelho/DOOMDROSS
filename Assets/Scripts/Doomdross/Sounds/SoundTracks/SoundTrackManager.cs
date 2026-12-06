using System.Linq;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SoundTrackManager : Singleton<SoundTrackManager>
{
    [SerializeField] private SoundTrack[] _soundTracks;
    private AudioSource _source;

    private static float _volume = 1f;

    public static float Volume
    {
        get => _volume;

        set => _volume = Mathf.Clamp01(value);
    }

    protected override void Awake()
    {
        base.Awake();

        _source = GetComponent<AudioSource>();
        _source.loop = true;
    }

    public static void PlaySoundTrack(SoundTrackCode code) =>
        Instance.LocalPlaySoundTrack(code);

    private void LocalPlaySoundTrack(SoundTrackCode code)
    {
        var soundtrack = _soundTracks.First(soundtrack => soundtrack.Code == code);

        if (_source.clip == soundtrack.Sound && _source.isPlaying)
            return;

        _source.volume = Volume * soundtrack.Volume;
        _source.clip = soundtrack.Sound;
        _source.Play();
    }
}