using UnityEngine;

[RequireComponent(typeof(Holdable))]
public class HoldableTester : MonoBehaviour
{
    [SerializeField] HoldableConfig _config;

    private void Awake() =>
        GetComponent<Holdable>().SetConfig(_config);
}