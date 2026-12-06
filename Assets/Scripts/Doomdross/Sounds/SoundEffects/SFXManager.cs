using System.Linq;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SFXManager : Singleton<SFXManager>
{
    [SerializeField] private SFX[] _SFXs;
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
    }

    public static void PlaySFX(SFXCode code) =>
        Instance.LocalPlaySFX(code);

    private void LocalPlaySFX(SFXCode code)
    {
        var sfx = _SFXs.First(sfx => sfx.Code == code);
        var soundsCount = sfx.Sounds.Length;

        AudioClip audio;
        switch (soundsCount)
        {
            case 0:
                return;
            case 1:
                audio = sfx.Sounds[0];
                break;
            default:
                audio = sfx.Sounds[Random.Range(0, soundsCount)];
                break;
        }

        _source.PlayOneShot(audio, Volume * sfx.Volume);
    }
}