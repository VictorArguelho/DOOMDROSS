using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(SimpleAnimator))]
[RequireComponent(typeof(SpriteRenderer))]
public class ExplosionTester : MonoBehaviour
{
    [SerializeField] private Animation _blue;
    [SerializeField] private Animation _green;
    [SerializeField] private Animation _purple;

    private SimpleAnimator _animator;
    private SpriteRenderer _renderer;

    private void Awake()
    {
        _animator = GetComponent<SimpleAnimator>();
        _renderer = GetComponent<SpriteRenderer>();
        _animator.OnAnimationEnd += () => _renderer.sprite = null;
    }
        

    [ContextMenu("Blue")]
    public void Blue() =>
        _animator.ForcePlay(_blue);

    [ContextMenu("Green")]
    public void Green() =>
        _animator.ForcePlay(_green);

    [ContextMenu("Purple")]
    public void Purple() =>
        _animator.ForcePlay(_purple);
}