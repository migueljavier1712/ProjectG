using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Header("Fuentes de Audio")]
    public AudioSource sfxSource;
    public AudioSource musicSource;

    [Header("Música")]
    public AudioClip levelMusic;
    public AudioClip bossMusic;

    [Header("Efectos de Sonido")]
    public AudioClip jumpSound;
    public AudioClip attackSound;
    public AudioClip attack2Sound;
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

    private void Start()
    {
        if (levelMusic != null)
        {
            PlayMusic(levelMusic);
        }
    }

    private void OnEnable()
    {
        InputManagerController.OnJump += PlayJump;
        PlayerController.OnAttackPerformed += PlayAttack;
        InputManagerController.OnDash += PlayDash;
        PlayerController.OnHit += PlayHit;
    }

    private void OnDisable()
    {
        InputManagerController.OnJump -= PlayJump;
        PlayerController.OnAttackPerformed -= PlayAttack;
        InputManagerController.OnDash -= PlayDash;
        PlayerController.OnHit -= PlayHit;
    }

    public void PlayMusic(AudioClip clip)
    {
        if (musicSource == null || clip == null) return;
        if (musicSource.clip == clip && musicSource.isPlaying) return;

        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlayBossMusic() => PlayMusic(bossMusic);

    public void StopMusic()
    {
        if (musicSource != null) musicSource.Stop();
    }

    public void PlayJump()
    {
        if (!PauseManager.IsPaused) PlaySFX(jumpSound);
    }

    public void PlayAttack(int attackType)
    {
        if (PauseManager.IsPaused) return;
        if (attackType == 1) PlaySFX(attackSound);
        else if (attackType == 2) PlaySFX(attack2Sound);
    }

    public void PlayDash()
    {
        if (!PauseManager.IsPaused) PlaySFX(dashSound);
    }

    public void PlayHit() => PlaySFX(hitSound);

    private void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}
