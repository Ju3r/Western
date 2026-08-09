using System;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    private const string HorizontalAxis = "Horizontal";
    private const string VerticalAxis = "Vertical";
    private const string MouseAxisX = "Mouse X";
    private const float MoveDirectionY = 0f;
    private const int AttackMouseButton = 0;
    private const KeyCode SwapWeaponCode = KeyCode.Q;

    public event Action AttackButtonClicked;
    public event Action SwapWeaponButtonClicked;

    public Vector3 MoveDirection { get; private set; }
    public float MouseDirectionX { get; private set; }

    private void Update()
    {
        float horizontal = Input.GetAxisRaw(HorizontalAxis);
        float vertical = Input.GetAxisRaw(VerticalAxis);
        float mouseX = Input.GetAxisRaw(MouseAxisX);

        MoveDirection = new Vector3(horizontal, MoveDirectionY, vertical).normalized;
        MouseDirectionX = mouseX;

        if (Input.GetMouseButtonDown(AttackMouseButton))
            AttackButtonClicked?.Invoke();

        if (Input.GetKeyDown(SwapWeaponCode))
            SwapWeaponButtonClicked?.Invoke();
    }

    public void Disable()
    {
        enabled = false;
        MoveDirection = Vector3.zero;
        MouseDirectionX = 0f;
    }
}