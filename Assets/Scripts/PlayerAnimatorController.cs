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
        InputManagerController.OnAttack += PlayAttackAnim;
        InputManagerController.OnAttack2 += PlayAttack2Anim;
        InputManagerController.OnDash += PlayDashAnimation;
    }

    private void OnDestroy()
    {
        InputManagerController.OnMove -= PlayMoveAnimation;
        PlayerController.OnHit -= PlayHitAnimation;
        InputManagerController.OnJump -= PlayJumpAnimation;
        PlayerController.OnGround -= SetGroundAnimation;
        InputManagerController.OnAttack -= PlayAttackAnim;
        InputManagerController.OnAttack2 -= PlayAttack2Anim;
        InputManagerController.OnDash -= PlayDashAnimation;
    }

    private void PlayDashAnimation()
    {
        controller.SetTrigger("OnDash");
    }

    private void PlayAttackAnim()
    {
        controller.SetTrigger("OnAttack");
    }

    private void PlayAttack2Anim()
    {
        controller.SetTrigger("OnAttack2");
    }

    private void SetGroundAnimation(bool value)
    {
        controller.SetBool("IsGrounded", value);
    }

    private void PlayJumpAnimation()
    {
        controller.SetTrigger("OnJump");
    }

    private void PlayMoveAnimation(Vector2 moveInput)
    {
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

