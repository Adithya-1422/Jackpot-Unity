using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    [Header("Sound Effects")]
    [SerializeField] private AudioClip spinSound;
    [SerializeField] private AudioClip reelStopSound;
    [SerializeField] private AudioClip winSound;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
    }

    public void PlaySpin()
    {
        PlaySound(spinSound);
    }

    public void PlayReelStop()
    {
        PlaySound(reelStopSound);
    }

    public void PlayWin()
    {
        PlaySound(winSound);
    }

    // Safely play a sound without interrupting other effects.
    private void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}
