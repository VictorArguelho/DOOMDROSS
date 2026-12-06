using UnityEngine;

[CreateAssetMenu(fileName = "SoundTrack", menuName = "ScriptableObjects/SoundTrack")]
public class SoundTrack : ScriptableObject
{
    [SerializeField] private SoundTrackCode _code;
    [SerializeField] private AudioClip _sound;
    [Range(0f, 1f)]
    [SerializeField] private float _volume;

    public SoundTrackCode Code => _code;
    public AudioClip Sound => _sound;
    public float Volume => _volume;
}