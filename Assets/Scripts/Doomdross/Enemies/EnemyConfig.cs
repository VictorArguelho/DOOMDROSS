using UnityEngine;

[CreateAssetMenu(fileName = "EnemyConfig", menuName = "ScriptableObjects/EnemyConfig")]
public class EnemyConfig : ScriptableObject
{
    [SerializeField] private EnemyCode _code;
    [SerializeField] private float _speed;
    [SerializeField] private int _life;
    [SerializeField] private int _damage;
    [SerializeField] private float _knockback;
    [SerializeField] private DefenseEffectData _effect;

    public EnemyCode Code => _code;
    public float Speed => _speed;
    public int Life => _life;
    public int Damage => _damage;
    public float Knockback => _knockback;
    public DefenseEffectData Effect => _effect;
}