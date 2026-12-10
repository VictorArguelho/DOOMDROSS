using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileConfig", menuName = "Configs/ProjectileConfig")]
public class ProjectileConfig : ScriptableObject
{
    [SerializeField] ProjectileConfigData _config;

    public ProjectileConfigData Config => _config;
}