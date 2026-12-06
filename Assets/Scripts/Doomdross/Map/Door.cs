using System;
using System.Linq;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
public class Door : MonoBehaviour
{
    private BoxCollider2D _collider;
    private SimpleAnimator _animator;

    private DirectionCode _direction;
    private Animation _openAnimation;
    private Animation _closeAnimation;

    private bool _isOpen = false;

    public event Action<DirectionCode> OnPlayerEnter;

    private void Awake()
    {
        _collider = GetComponent<BoxCollider2D>();
        _animator = gameObject.AddComponent<SimpleAnimator>();
    }

    public void Initialize(DirectionCode direction, Animation animation)
    {
        if (animation.Frames == null || animation.Frames.Length == 0)
            throw new ArgumentException("A animação da porta não possui frames.");

        if (animation.Duration <= 0f)
            throw new ArgumentException("A duração da animação deve ser positiva.");

        _direction = direction;

        _openAnimation = animation;
        _closeAnimation = new(
            animation.Frames.Reverse().ToArray(),
            animation.Duration
        );

        GetComponent<SpriteRenderer>().sprite = _openAnimation.Frames[0];
        _collider.isTrigger = false;
    }

    public void Open()
    {
        if (_isOpen)
            return;

        _isOpen = true;
        
        _animator.OnAnimationEnd += SetTrigger;
        _animator.OnAnimationEnd -= SetSolid;

        _animator.ForcePlay(_openAnimation);
    }

    public void Close()
    {
        if (!_isOpen)
            return;

        _isOpen = false;

        _animator.OnAnimationEnd -= SetTrigger;
        _animator.OnAnimationEnd += SetSolid;

        _animator.ForcePlay(_closeAnimation);
    }

    private void SetTrigger() =>
        _collider.isTrigger = true;

    private void SetSolid() =>
    _collider.isTrigger = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            OnPlayerEnter?.Invoke(_direction);
    }
}