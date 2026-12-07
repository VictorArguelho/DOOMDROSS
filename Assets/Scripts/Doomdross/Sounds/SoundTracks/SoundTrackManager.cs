using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SoundTrackManager : Singleton<SoundTrackManager>
{
    private const float TRANSITION_TIME = 1f;

    [SerializeField] private SoundTrack[] _soundTracks;

    private AudioSource _source;
    private Cooldown _transition;

    private readonly Queue<SoundTrackCode> _soundTracksQueue = new();

    private SoundTrack _currentSoundTrack;
    private SoundTrack _nextSoundTrack;

    private bool _inFadeOut = false;
    private bool _inFadeIn = false;

    private static float _volume = 1f;

    public static float Volume
    {
        get => _volume;

        set => _volume = Mathf.Clamp01(value);
    }

    private float MusicVolume =>
        Volume * (_currentSoundTrack?.Volume ?? 0f);

    protected override void Awake()
    {
        base.Awake();

        _source = GetComponent<AudioSource>();
        _transition = CreateCooldown(TRANSITION_TIME / 2, TimeType.Both);

        _source.loop = true;
    }

    protected override void Update()
    {
        base.Update();

        if (_inFadeOut)
            _source.volume = MusicVolume * (1f - _transition.Progress);
        else if (_inFadeIn)
            _source.volume = MusicVolume * _transition.Progress;
        else
            _source.volume = MusicVolume;
    }

    public static void PlaySoundTrack(SoundTrackCode code) =>
        Instance.LocalPlaySoundTrack(code);

    private void LocalPlaySoundTrack(SoundTrackCode code)
    {
        var soundtrack = _soundTracks.First(soundtrack => soundtrack.Code == code);

        if (!_transition.IsOnCooldown && _source.clip == soundtrack.Sound && _source.isPlaying)
            return;

        if (_transition.IsOnCooldown)
        {
            if (_soundTracksQueue.Count > 0)
                if (_soundTracksQueue.Peek() == soundtrack.Code)
                    return;

            _soundTracksQueue.Enqueue(soundtrack.Code);
            return;
        }

        if (_currentSoundTrack == null)
        {
            _currentSoundTrack = soundtrack;
            _source.clip = soundtrack.Sound;
            _source.Play();

            return;
        }

        _nextSoundTrack = soundtrack;

        _inFadeOut = true;

        _transition.StartCooldown();
        _transition.OnCooldownEnd += StopFadeOut;
    }

    private void StopFadeOut()
    {
        _currentSoundTrack = _nextSoundTrack;

        _source.clip = _nextSoundTrack.Sound;
        _source.Play();

        _nextSoundTrack = null;
        _inFadeOut = false;
        _inFadeIn = true;

        _transition.OnCooldownEnd -= StopFadeOut;
        _transition.OnCooldownEnd += StopFadeIn;
    }

    private void StopFadeIn()
    {
        _inFadeIn = false;
        _transition.OnCooldownEnd -= StopFadeIn;

        if (_soundTracksQueue.Count > 0)
            PlaySoundTrack(_soundTracksQueue.Dequeue());
    }
}