using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))] 
[RequireComponent(typeof(Collider2D))]
public class Button : MonoBehaviour
{
    public bool IsMouseColliding { get; private set; } = false;

    public event Action OnCursorEnter;
    public event Action OnCursorStay;
    public event Action OnCursorExit;

    public event Action<MouseButtonCode> OnPressed;

    private void Awake()
    {
        UIManager.RegisterButton(this);
    }

    private void Update()
    {
        if (IsMouseColliding)
        {
            if (Input.GetMouseButtonDown(0))
                OnPressed?.Invoke(MouseButtonCode.LeftButton);
            if (Input.GetMouseButtonDown(1))
                OnPressed?.Invoke(MouseButtonCode.RightButton);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (UIManager.IsMouseCollidingAnyButton)
            return;

        if (collision.CompareTag("Cursor"))
        {
            IsMouseColliding = true;
            OnCursorEnter?.Invoke();
        }
    }


    private void OnTriggerStay2D(Collider2D collision)
    {
        if (UIManager.IsMouseCollidingAnyButton && !IsMouseColliding)
            return;

        if (collision.CompareTag("Cursor"))
        {
            if (!IsMouseColliding)
            {
                IsMouseColliding = true;
                OnCursorEnter?.Invoke();
            }

            OnCursorStay?.Invoke();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (UIManager.IsMouseCollidingAnyButton && !IsMouseColliding)
            return;

        if (collision.CompareTag("Cursor"))
        {
            IsMouseColliding = false;
            OnCursorExit?.Invoke();
        }
    }
}