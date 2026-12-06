using System;
using UnityEngine;
using UnityEngine.InputSystem;

public static class InputManagerController
{
    private static InputSystem_Actions inputs;

    public static Action<Vector2> OnMove;
    public static Action OnJump;
    public static Action OnAttack;
    public static Action OnAttack2;
    public static Action OnDash;
    public static Action OnPause;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void Initialize()
    {
        inputs = new InputSystem_Actions();
        inputs.Enable();

        inputs.Player.Movement.performed += OnMovementPerformed;
        inputs.Player.Movement.canceled += OnMovementCanceled;
        inputs.Player.Jump.performed += OnJumpPerformed;
        inputs.Player.Attack.performed += OnAttackPerformed;
        inputs.Player.Attack2.performed += OnAttack2Performed;
        inputs.Player.Dash.performed += OnDashPerformed;
        inputs.Player.Pause.performed += OnPausePerformed;
    }
    private static void OnPausePerformed(InputAction.CallbackContext context) 
    {
        OnPause?.Invoke();
    }

    private static void OnAttack2Performed(InputAction.CallbackContext context)
    {
        OnAttack2?.Invoke();
    }

    private static void OnDashPerformed(InputAction.CallbackContext context)
    {
        OnDash?.Invoke();
    }

    private static void OnAttackPerformed(InputAction.CallbackContext context)
    {
        OnAttack?.Invoke();
    }

    private static void OnMovementPerformed(InputAction.CallbackContext context)
    {
        Vector2 moveInput = context.ReadValue<Vector2>();
        OnMove?.Invoke(moveInput);
    }

    private static void OnMovementCanceled(InputAction.CallbackContext context)
    {
        OnMove?.Invoke(Vector2.zero);
    }

    private static void OnJumpPerformed(InputAction.CallbackContext context)
    {
        OnJump?.Invoke();
    }
}
