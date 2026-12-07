using UnityEngine;

[RequireComponent(typeof(SimpleAnimator))]
public class CursorManager : MonoBehaviour
{
    private SimpleAnimator _animator;

    [SerializeField] private float _spinSpeed = 0.1f;
    [SerializeField] private Animation _animation;

    private void Awake()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Confined;

        _animator = GetComponent<SimpleAnimator>();
    } 

    private void Update()
    {

        if (Input.GetMouseButton(0))
            _animator.Play(_animation);

        transform.SetPositionAndRotation(
            InputManager.GetMousePosition(),
            Quaternion.Euler(0, 0, Time.time * _spinSpeed * 360f)
        );
    }
}