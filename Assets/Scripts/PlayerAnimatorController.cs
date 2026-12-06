using System;
using UnityEngine;

public class PlayerAnimatorController : MonoBehaviour
{
    public Animator controller;

    void Start()
    {
        InputManagerController.OnMove += PlayMoveAnimation;
        PlayerController.OnHit += PlayHitAnimation;
        InputManagerController.OnJump += PlayJumpAnimation;
        PlayerController.OnGround += SetGroundAnimation;
        PlayerController.OnAttackPerformed += PlayAttackAnim;
        InputManagerController.OnDash += PlayDashAnimation;
    }

    private void OnDestroy()
    {
        InputManagerController.OnMove -= PlayMoveAnimation;
        PlayerController.OnHit -= PlayHitAnimation;
        InputManagerController.OnJump -= PlayJumpAnimation;
        PlayerController.OnGround -= SetGroundAnimation;
        PlayerController.OnAttackPerformed -= PlayAttackAnim;
        InputManagerController.OnDash -= PlayDashAnimation;
    }

    private void PlayDashAnimation()
    {
        if (PauseManager.IsPaused) return;
        controller.SetTrigger("OnDash");
    }

    private void PlayAttackAnim(int attackType)
    {
        if (PauseManager.IsPaused) return;

        if (attackType == 1)
            controller.SetTrigger("OnAttack");
        else
            controller.SetTrigger("OnAttack2");
    }

    private void SetGroundAnimation(bool value)
    {
        controller.SetBool("IsGrounded", value);
    }

    private void PlayJumpAnimation()
    {
        if (PauseManager.IsPaused) return;
        controller.SetTrigger("OnJump");
    }

    private void PlayMoveAnimation(Vector2 moveInput)
    {
        if (PauseManager.IsPaused) return;

        controller.SetBool("IsMoving", moveInput.x != 0);

        if (moveInput.x < 0)
        {
            GetComponent<SpriteRenderer>().flipX = true;
        }
        else if (moveInput.x > 0)
        {
            GetComponent<SpriteRenderer>().flipX = false;
        }
    }

    private void PlayHitAnimation()
    {
        controller.SetTrigger("OnHit");
    }
}
