using UnityEngine;

[RequireComponent(typeof(SimpleAnimator))]
public class CursorManager : Singleton<CursorManager>
{
    private SimpleAnimator _animator;

    [SerializeField] private float _spinSpeed = 0.1f;
    [SerializeField] private Animation _animation;

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Confined;

        _animator = GetComponent<SimpleAnimator>();
    } 

    protected override void Update()
    {
        base.Update();

        if (Input.GetMouseButtonDown(0))
            _animator.Play(_animation);

        transform.SetPositionAndRotation(
            InputManager.GetMousePosition(),
            Quaternion.Euler(0, 0, Time.time * _spinSpeed * 360f)
        );
    }
}