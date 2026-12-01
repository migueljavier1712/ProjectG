using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Header("Fuente de Audio")]
    public AudioSource sfxSource;

    [Header("4 Efectos de Sonido")]
    public AudioClip jumpSound;
    public AudioClip attackSound;
    public AudioClip dashSound;
    public AudioClip hitSound;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        InputManagerController.OnJump += PlayJump;
        InputManagerController.OnAttack += PlayAttack;
        InputManagerController.OnAttack2 += PlayAttack;
        InputManagerController.OnDash += PlayDash;
        PlayerController.OnHit += PlayHit;
    }

    private void OnDisable()
    {
        InputManagerController.OnJump -= PlayJump;
        InputManagerController.OnAttack -= PlayAttack;
        InputManagerController.OnAttack2 -= PlayAttack;
        InputManagerController.OnDash -= PlayDash;
        PlayerController.OnHit -= PlayHit;
    }

    public void PlayJump() => PlaySFX(jumpSound);
    public void PlayAttack() => PlaySFX(attackSound);
    public void PlayDash() => PlaySFX(dashSound);
    public void PlayHit() => PlaySFX(hitSound);

    private void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}
