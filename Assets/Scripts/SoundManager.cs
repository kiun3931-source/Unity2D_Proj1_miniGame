using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("È¿°úÀ½")]
    [SerializeField] private AudioClip attackHit;
    [SerializeField] private AudioClip playerHurt;
    [SerializeField] private AudioClip parrySuccess;
    [SerializeField] private AudioClip ultimateUse;

    [Range(0f, 1f)]
    [SerializeField] private float volume = 1f;

    private AudioSource source;

    private void Awake()
    {
        Instance = this;
        source = GetComponent<AudioSource>();
    }

    public void PlayAttackHit() { Play(attackHit); }
    public void PlayPlayerHurt() { Play(playerHurt); }
    public void PlayParry() { Play(parrySuccess); }
    public void PlayUltimate() { Play(ultimateUse); }

    private void Play(AudioClip clip)
    {
        if (clip != null) source.PlayOneShot(clip, volume);
    }
}