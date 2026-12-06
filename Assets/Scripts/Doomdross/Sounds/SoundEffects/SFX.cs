using UnityEngine;

[CreateAssetMenu(fileName = "SFX", menuName = "ScriptableObjects/SFX")]
public class SFX : ScriptableObject
{
    [SerializeField] private SFXCode _code;
    [SerializeField] private AudioClip[] _sounds;
    [Range(0f, 1f)]
    [SerializeField] private float _volume;

    public SFXCode Code => _code;
    public AudioClip[] Sounds => _sounds;
    public float Volume => _volume;
}